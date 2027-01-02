// Creatures (engine guide §8.6): one system spawns them, steps them, moves them and removes them. A creature
// is its states: each state is a file with one function (States/), which says what the creature does this
// tick and gives back the state to be in next. What every creature does, whatever its state, is here.
//
// Only creatures near the player are stepped (Keeping.IsActive); the rest stand as they were. Those in a chunk
// put away go with it (TakeIn), and come back into the list when it is brought back or loaded (Resume).

using Engine;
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
            Body = new Body { X = x, Y = y, HalfW = half, HalfH = half, Crosses = kind.Haunts ? Layers.Feet : kind.Flies ? Layers.Edge | Layers.AnyWater | Layers.Low : Layers.None },
            Root = (x, y),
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

    /// <summary>The share of its health down to which one leaves the fighting to the others (CreatureKind.LetsOthers).</summary>
    public const double AsideUntil = 0.85;

    /// <summary>One tick: each creature's state says what it does, it looks where it looks (Gaze), then its body moves.</summary>
    public void Step(double dt)
    {
        // (First of all, so that whoever asks another of them in this tick is told what is so now.)
        for (int i = 0; i < all.Count; i++)
            if (all[i] is { Kind.LetsOthers: > 0 } leads) leads.StandsAside = leads.Camp > 0 && leads.Health > AsideUntil * leads.MaxHealth && s.Camps.OthersAfoot(leads) > leads.Kind.LetsOthers;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Mob mob = all[i];
            if (!s.Keeping.IsActive(mob.Body.X, mob.Body.Y)) continue;
            mob.BeginTick(dt);
            if (mob.Shoots.Length > 0 && Shots.Named(mob.Shoots) is { Returns: true }) mob.Blind = s.Flight.IsOut(mob);
            MobState next = mob.State switch
            {
                MobState.Idle or MobState.Chase when mob.Perched => s.Camps.Watches(mob, dt), // up in the goblins' tower
                MobState.Idle => Idle.Step(mob, mob.Kind, s, dt),
                MobState.Chase when mob.Camp > 0 && s.Camps.Runs(mob, dt) => MobState.Chase, // to the bell
                MobState.Chase => Chase.Step(mob, mob.Kind, s, dt),
                MobState.Attack => Attack.Step(mob, mob.Kind, s, dt),
                MobState.Stagger => Stagger.Step(mob, mob.Kind, s, dt),
                MobState.Hold => Hold.Step(mob, mob.Kind, s, dt),
                MobState.Bolt => Bolt.Step(mob, mob.Kind, s, dt),
                MobState.Fallen => Heap.Step(mob, mob.Kind, s, dt),
                MobState.Blinks => Blink.Step(mob, mob.Kind, s, dt),
                MobState.Flees => Flee.Step(mob, mob.Kind, s, dt),
                MobState.Digs => Tunnel.Step(mob, mob.Kind, s, dt),
                MobState.Climbs => Climb.Step(mob, mob.Kind, s, dt),
                MobState.Glides => Glide.Step(mob, mob.Kind, s, dt),
                MobState.Sinks => Sink.Step(mob, mob.Kind, s, dt),
                MobState.Calls => mob.Kind.CallsUp ? Calling.Step(mob, mob.Kind, s, dt) : mob.Kind.Musters.Length > 0 ? Mustering.Step(mob, mob.Kind, s, dt) : Helping.Step(mob, mob.Kind, s, dt),
                _ => Die.Step(mob, mob.Kind, s, dt),
            };
            Gaze.Step(mob, s);
            // Something a state did may have changed the state already: a blow can come back as a hit.
            if (next != mob.State && mob.Alive) mob.Enter(next);
            else mob.StateTime += dt;
            if (mob.Gone)
            {
                all.RemoveAt(i);
                continue;
            }
            if (mob.Kind.Rouses > 0) Rousing.Step(mob, s, dt);
            if (mob.Kind.Flutters > 0 && mob.State is MobState.Idle or MobState.Chase && !(mob.Kind.Hides && mob.State == MobState.Idle)) Flutter(mob);

            // (One that waits on its thread is up there until it comes down.)
            if (mob.Kind.Hangs && mob.State == MobState.Idle) mob.Soars(true);
            // (And in rock nothing reaches whoever goes through it: decision 0274.)
            else if (mob.Kind.Haunts) mob.Soars(s.World.IsWall(Num.FloorToInt(mob.Body.X / World.TS), Num.FloorToInt(mob.Body.Y / World.TS)));
            else if (mob.Airborne && mob.State is not (MobState.Attack or MobState.Blinks or MobState.Climbs or MobState.Glides or MobState.Sinks)) mob.Soars(false);
            if (mob.Kind.Skims) Skim.Steers(mob, s);
            if (mob.Kind.Scuttles > 0 && mob.State is MobState.Idle or MobState.Chase) Scuttle(mob);
            if (mob.Inside || mob.Perched)
            {
                (mob.PushX, mob.PushY, mob.Body.VX, mob.Body.VY) = (0, 0, 0, 0);
                if (mob.State == MobState.Dying && mob.StateTime >= mob.Kind.GoesIn) all.RemoveAt(i);
                continue;
            }
            Crowd.MakeRoom(mob, s);
            if (mob.Held > 0)
            {
                // Held fast: whatever its state asks for, it goes nowhere, and a hop it was in is over.
                mob.Hop = (-1, 0, 0);
                (mob.PushX, mob.PushY, mob.Body.VX, mob.Body.VY) = (0, 0, 0, 0);
            }
            else if (mob.Kind.Hops is { } hops) Hopping.Step(mob, hops, s, dt);
            // (What grows goes nowhere, whatever pushes it; and a head on a vine goes where that takes it: decision 0266.)
            if (mob.Kind.Rooted) (mob.PushX, mob.PushY, mob.Body.VX, mob.Body.VY) = (0, 0, 0, 0);
            else if (mob.Kind.Tether > 0 && !Charge.Running(mob)) mob.GoesHome(mob.Held > 0 ? 0 : dt);
            // (With silk round its legs it goes a third as far in the same time, however it goes: on its feet, in a charge, in a hop.)
            mob.BoundFor = Math.Max(0, mob.BoundFor - dt);
            mob.ChilledFor = Math.Max(0, mob.ChilledFor - dt);
            mob.Body.Step(s.World, mob.PushX, mob.PushY, Body.Drag, mob.BoundFor > 0 ? dt * (mob.Kind.Steady ? Mob.HeavyCrawls : Mob.Crawls) : mob.ChilledFor > 0 ? dt * Mob.ColdPace : dt);
            Traps.Steps(mob, s);
            if (mob.State == MobState.Dying && mob.StateTime >= mob.Kind.GoesIn || Heap.IsDust(mob)) all.RemoveAt(i);
        }
    }

    // One that flutters is thrown about as it goes (decision 0256): by the clock of the world and its own number, so that nothing of it need be kept.
    void Flutter(Mob mob)
    {
        double t = s.TickNo * GameSession.Tick + mob.Id * 2.39, much = mob.Kind.Flutters * Body.Drag;
        mob.PushX += much * (Engine.StableMath.Cos(t * 6.1) + 0.5 * Engine.StableMath.Sin(t * 13.7 + mob.Id));
        mob.PushY += much * (Engine.StableMath.Sin(t * 7.9) + 0.5 * Engine.StableMath.Cos(t * 11.3 - mob.Id));
    }

    // One that scuttles runs for a while and stops dead, and gets as far as if it had gone evenly (decision 0268): by the clock of the world and its own number, no two alike.
    void Scuttle(Mob mob)
    {
        double beat = 0.52 + 0.06 * (mob.Id % 4), at = (s.TickNo * GameSession.Tick + mob.Id * 0.37) % beat / beat, runs = mob.Kind.Scuttles, much = at < runs ? 1 / runs : 0;
        (mob.PushX, mob.PushY) = (mob.PushX * much, mob.PushY * much);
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
