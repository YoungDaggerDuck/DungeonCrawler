// Creatures (engine guide §8.6): one system spawns them, steps them, moves them and removes them. A creature
// is its states: each state is a file with one function (States/), which says what the creature does this
// tick and gives back the state to be in next. What every creature does, whatever its state, is here.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Mobs(GameSession s)
{
    readonly List<Mob> all = [];
    int nextId = 1;

    public IReadOnlyList<Mob> All => all;

    /// <summary>Puts a creature of a kind into the world at a place given in art pixels.</summary>
    public Mob Spawn(ushort kindId, double x, double y)
    {
        CreatureKind kind = Creatures.Of(kindId);
        double half = kind.Radius * World.TS - 1;
        var mob = new Mob
        {
            Id = nextId++, Kind = kind, Side = Side.Wild, Health = kind.Health, MaxHealth = kind.Health, Armour = kind.Armour,
            HurtRadius = kind.Radius * World.TS,
            Body = new Body { X = x, Y = y, HalfW = half, HalfH = half },
        };
        mob.BeginTick(0);
        all.Add(mob);
        return mob;
    }

    /// <summary>One tick: each creature's state says what it does, then its body moves.</summary>
    public void Step(double dt)
    {
        for (int i = all.Count - 1; i >= 0; i--)
        {
            Mob mob = all[i];
            mob.BeginTick(dt);
            MobState next = mob.State switch
            {
                MobState.Idle => Idle.Step(mob, mob.Kind, s, dt),
                MobState.Chase => Chase.Step(mob, mob.Kind, s, dt),
                MobState.Attack => Attack.Step(mob, mob.Kind, s, dt),
                MobState.Stagger => Stagger.Step(mob, mob.Kind, s, dt),
                _ => Die.Step(mob, mob.Kind, s, dt),
            };
            // Something a state did may have changed the state already: a blow can come back as a hit.
            if (next != mob.State && mob.Alive) mob.Enter(next);
            else mob.StateTime += dt;

            mob.Body.Step(s.World, mob.PushX, mob.PushY, Body.Drag, dt);
            if (mob.State == MobState.Dying && mob.StateTime >= Die.Lasts) all.RemoveAt(i);
        }
    }

    /// <summary>True if a creature can see the player: alive, within the distance it notices at, with nothing solid between.</summary>
    public static bool Sees(Mob mob, GameSession s)
    {
        Player player = s.Player;
        if (!player.Alive) return false;
        double dx = player.Body.X - mob.Body.X, dy = player.Body.Y - mob.Body.Y, far = mob.Kind.Notices * World.TS;
        return dx * dx + dy * dy <= far * far && Collision.Clear(s.World, mob.Body.X, mob.Body.Y, player.Body.X, player.Body.Y);
    }
}
