// Creatures (engine guide §8.6): one system spawns them, steps them, moves them and removes them. A creature
// is its states: each state is a file with one function (States/), which says what the creature does this
// tick and gives back the state to be in next. What every creature does, whatever its state, is here.
//
// Only creatures near the player are stepped (Keeping.IsActive); the rest stand as they were. Those in a chunk
// put away go with it (TakeIn), and come back into the list when it is brought back or loaded (Resume).

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Mobs(GameSession s)
{
    readonly List<Mob> all = [];

    public IReadOnlyList<Mob> All => all;

    /// <summary>The number the next creature will have. A save carries it.</summary>
    public int NextId { get; internal set; } = 1;

    /// <summary>
    /// Puts a creature of a kind into the world at a place given in art pixels: one that roams (the spawn director's,
    /// let go far away), or one that stays with its chunk (generation's guardians, the console's).
    /// </summary>
    public Mob Spawn(ushort kindId, double x, double y, bool roaming = false)
    {
        Mob mob = Make(NextId++, Creatures.Of(kindId), x, y);
        mob.Roaming = roaming;
        mob.BeginTick(0);
        all.Add(mob);
        return mob;
    }

    /// <summary>A creature of a kind with its kind's numbers, standing at a place, not yet in the world.</summary>
    internal static Mob Make(int id, CreatureKind kind, double x, double y)
    {
        double half = kind.Radius * World.TS - 1;
        return new Mob
        {
            Id = id, Kind = kind, Side = kind.Critter ? Side.Critter : Side.Wild, Health = kind.Health, MaxHealth = kind.Health, Armour = kind.Armour,
            HurtRadius = kind.Radius * World.TS,
            // A creature that flies crosses what stops only feet: still water and pits, fences (decision 0074).
            Body = new Body { X = x, Y = y, HalfW = half, HalfH = half, Crosses = kind.Flies ? Layers.Edge | Layers.Water | Layers.Low : Layers.None },
        };
    }

    /// <summary>Takes a creature out of the world, leaving nothing: no drop, no sound. Gives back whether it was in it.</summary>
    public bool LetGo(Mob mob) => all.Remove(mob);

    /// <summary>Puts a creature that was kept back into the world, last in the order they are stepped in.</summary>
    internal void Resume(Mob mob) => all.Add(mob);

    /// <summary>Takes out every creature standing in a chunk, in the order they are stepped in, and gives them back.</summary>
    internal List<Mob> TakeIn(int cx, int cy)
    {
        var taken = new List<Mob>();
        all.RemoveAll(mob =>
        {
            if (Keeping.ChunkOf(mob.Body.X, mob.Body.Y) != (cx, cy)) return false;
            taken.Add(mob);
            return true;
        });
        return taken;
    }

    /// <summary>To what share of its pace something is slowed (ShotKind.Slows).</summary>
    public const double SlowedTo = 0.5;

    /// <summary>One tick: each creature's state says what it does, then its body moves.</summary>
    public void Step(double dt)
    {
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Mob mob = all[i];
            if (!s.Keeping.IsActive(mob.Body.X, mob.Body.Y)) continue;
            mob.BeginTick(dt);
            if (mob.Kind.Shoots.Length > 0 && Shots.Named(mob.Kind.Shoots) is { Returns: true }) mob.Blind = s.Flight.IsOut(mob);
            MobState next = mob.State switch
            {
                MobState.Idle => Idle.Step(mob, mob.Kind, s, dt),
                MobState.Chase when mob.Camp > 0 && s.Camps.Runs(mob, dt) => MobState.Chase, // to the bell
                MobState.Chase => Chase.Step(mob, mob.Kind, s, dt),
                MobState.Attack => Attack.Step(mob, mob.Kind, s, dt),
                MobState.Stagger => Stagger.Step(mob, mob.Kind, s, dt),
                MobState.Hold => Hold.Step(mob, mob.Kind, s, dt),
                MobState.Bolt => Bolt.Step(mob, mob.Kind, s, dt),
                _ => Die.Step(mob, mob.Kind, s, dt),
            };
            // Something a state did may have changed the state already: a blow can come back as a hit.
            if (next != mob.State && mob.Alive) mob.Enter(next);
            else mob.StateTime += dt;

            Crowd.MakeRoom(mob, s);
            if (mob.Held > 0)
            {
                // Held fast: whatever its state asks for, it goes nowhere, and a hop it was in is over.
                mob.Hop = (-1, 0, 0);
                (mob.PushX, mob.PushY, mob.Body.VX, mob.Body.VY) = (0, 0, 0, 0);
            }
            else if (mob.Kind.Hops is { } hops) Hopping.Step(mob, hops, s, dt);
            // (What is slowed goes half as far in the same time, however it goes: on its feet, in a charge, in a hop.)
            mob.Body.Step(s.World, mob.PushX, mob.PushY, Body.Drag, mob.Slow > 0 ? dt * SlowedTo : dt);
            if (mob.State == MobState.Dying && mob.StateTime >= Die.Lasts) all.RemoveAt(i);
        }
    }

    /// <summary>The creature that has the player inside it, by its number, or nothing if it no longer has.</summary>
    public Mob? Holding(int id)
    {
        foreach (Mob mob in all)
            if (mob.Id == id) return mob.State == MobState.Hold && mob.Alive ? mob : null;
        return null;
    }

    /// <summary>True if a creature can see the player, or whoever walks with them (decision 0148): alive, within the distance it notices at, with nothing solid between.</summary>
    public static bool Sees(Mob mob, GameSession s)
    {
        if (!s.Player.Alive || mob.Camp > 0 && !s.Camps.Minds(mob)) return false;
        s.Company.QuarryOf(mob, out bool sees);
        return sees;
    }
}
