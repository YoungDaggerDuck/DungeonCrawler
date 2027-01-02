// Glides: having struck, it is off through the air on two small wings (decision 0269; the card the owner chose it by: "Zigzags, kicks, and glides off. Strike as it lands."): over the head of whoever it kicked, or away to a side, over water and fences too. Nobody reaches it up there. It comes down flat on its
// belly, and lies there for a moment with its head going round.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Glide
{
    /// <summary>How long it is in the air, in seconds, and for how long it lies where it came down.</summary>
    public const double Air = 0.78, Lies = 0.95;

    /// <summary>How high it is at the top of it, in art pixels.</summary>
    public const double High = 26;

    /// <summary>It picks a way with room at the end of it, and is off. False if there is none: it stays.</summary>
    internal static bool Begins(Mob mob, CreatureKind kind, GameSession s)
    {
        if (kind.Glides <= 0 || mob.BoundFor > 0) return false;
        Body to = s.Company.QuarryOf(mob, out _).Body;
        double dx = to.X - mob.Body.X, dy = to.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        (dx, dy) = far < 1e-6 ? (0, 1) : (dx / far, dy / far);
        int over = s.Random.Chance(0.5) ? 1 : -1, side = mob.Mind.Way;
        // (Over their head or back the way it came; else to a side; each less far if there is no room so far.)
        foreach ((double on, double aside) in (ReadOnlySpan<(double, double)>)[(0.92 * over, 0.38 * side), (0.92 * over, -0.38 * side), (-0.92 * over, 0.38 * side), (-0.92 * over, -0.38 * side), (0.2, side), (0.2, -side)])
            foreach (double share in (ReadOnlySpan<double>)[1, 0.7])
            {
                double wx = (dx * on - dy * aside) * kind.Glides * share, wy = (dy * on + dx * aside) * kind.Glides * share, x = mob.Body.X + wx * World.TS, y = mob.Body.Y + wy * World.TS;
                if (mob.Body.Overlaps(s.World, x, y) || Collision.FirstTile(s.World, mob.Body.X, mob.Body.Y, x, y, Layers.Terrain) != null) continue;
                mob.Strike = (wx, wy, false, false);
                return true;
            }
        return false;
    }

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        double t = mob.StateTime;
        if (t == 0) s.Sounds.At(Cues.HareGlides, mob.Body.X, mob.Body.Y);
        if (t < Air)
        {
            mob.Soars(true);
            mob.Body.Crosses = Layers.Low | Layers.Edge | Layers.AnyWater;
            (mob.Body.VX, mob.Body.VY) = (mob.Strike.X * World.TS / Air, mob.Strike.Y * World.TS / Air);
            (mob.PushX, mob.PushY) = (mob.Body.VX * Body.Drag, mob.Body.VY * Body.Drag);
            return MobState.Glides;
        }
        // Down, flat on its belly.
        mob.Soars(false);
        (mob.Body.Crosses, mob.Body.VX, mob.Body.VY) = (Layers.None, 0, 0);
        s.Sounds.At(Cues.HareFlops, mob.Body.X, mob.Body.Y);
        (mob.Mind, mob.Rest) = ((Ploy.Dazed, Lies, -mob.Mind.Way, 0), Math.Max(mob.Rest, Lies + 0.25));
        return MobState.Chase;
    }
}
