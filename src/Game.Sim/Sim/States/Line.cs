// Line: those that go one behind the other (decision 0266; the stoolies: "fine as they walk in that line! Getting too close and they release shroom spores"). Whoever has the lowest number leads, and ambles as anybody does; each of the others goes after the one just before it, a little less than a tile behind, and stands when that stands. They are after nobody. Somebody who comes too near makes them stop, one after another, swell, and let go of what they have; and then they walk on.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Line
{
    /// <summary>How far behind the one before it each goes, from how far off it still finds them, and how far off somebody must be before they are forgotten, in tiles.</summary>
    public const double Apart = 0.95, Finds = 9, Forgets = 5;

    /// <summary>Whom it goes behind: of its family the one with the next lower number, if it is about. Nobody for the one that leads.</summary>
    public static Mob? Before(Mob mob, GameSession s)
    {
        Mob? before = null;
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
            if (all[i] is { Alive: true } o && o.Id < mob.Id && o.Kind.Family == mob.Kind.Family && (before == null || o.Id > before.Id) && Crowd.Far2(o, mob) < Finds * World.TS * Finds * World.TS) before = o;
        return before;
    }

    /// <summary>A tick of its way behind the one before it; false for the one that leads, who goes their own.</summary>
    internal static bool Goes(Mob mob, GameSession s)
    {
        if (Before(mob, s) is not { } before) return false;
        double dx = before.Body.X - mob.Body.X, dy = before.Body.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy), near = Apart * World.TS;
        mob.Wander = (0, 0, 0.3);
        if (far <= near) return true;
        // (The farther it has fallen behind the more it hurries.)
        double fast = mob.Kind.Speed * 0.4 * Math.Clamp(0.8 + 1.1 * (far - near) / World.TS, 0.8, 2.2) * Body.Drag;
        (mob.PushX, mob.PushY) = (dx / far * fast, dy / far * fast);
        mob.Looks = (dx, dy);
        mob.Turn(dx, dy);
        return true;
    }

    // One of them beside it is at it already: one after another they let go, or nobody would see for spores.
    static bool Another(Mob mob, GameSession s)
    {
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
            if (all[i] is { State: MobState.Attack } o && o != mob && o.Kind.Family == mob.Kind.Family && Crowd.Far2(o, mob) < 4 * World.TS * 4 * World.TS) return true;
        return false;
    }

    /// <summary>Somebody is near them: too near, and it lets go; else it walks on as it did.</summary>
    internal static MobState Minds(Mob mob, CreatureKind kind, GameSession s, Body who, bool sees, double dt)
    {
        double dx = who.X - mob.Body.X, dy = who.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (!sees || far > Forgets * World.TS) return MobState.Idle;
        if (mob.Rest <= 0 && far <= mob.StrikesWithin * World.TS && mob.BoundFor <= 0 && !Another(mob, s))
        {
            mob.Strike = far > 1e-6 ? (dx / far, dy / far, false, false) : (0, 1, false, false);
            return MobState.Attack;
        }
        if (!Goes(mob, s)) Idle.Ambles(mob, kind, s, dt);
        return MobState.Chase;
    }
}
