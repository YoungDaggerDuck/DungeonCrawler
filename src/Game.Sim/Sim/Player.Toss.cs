// The player in the air (Player.cs is the hub): thrown by something very large (Gulps.Loose.cs), or carried off by water (Drowned.cs, Player.Draughts.cs), over whatever is lower than a wall, across a hole as far as the first ground beyond it. Nothing can hit them up there, and nothing else moves
// them until they are where they land.

using Engine;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Player
{
    /// <summary>How far they are thrown, and how far at the most where there is no ground sooner, in art pixels; how high; and how long that takes, and one in place, in seconds.</summary>
    public const double TossFar = 3.4 * World.TS, TossGap = 6.6 * World.TS, TossLeast = 1.6 * World.TS, TossHigh = 30, TossFor = 0.62, HopFor = 0.46, HopHigh = 17;

    /// <summary>How high they are off the ground, in art pixels: thrown, or pulled by a hook.</summary>
    public double High => Going.Kind switch
    {
        GoingKind.Hauled => 3,
        GoingKind.Tossed => 4 * (Going.FromX == Going.ToX && Going.FromY == Going.ToY ? HopHigh : Going.Lasts <= AsideFor ? AsideHigh : TossHigh) * Going.Part * (1 - Going.Part),
        _ => 0,
    };

    /// <summary>Thrown that way; straight up for (0, 0), or where there is no ground that way. It says whether they were.</summary>
    internal bool Toss(double wayX, double wayY)
    {
        if (IsGoing || IsRavens || SwallowedBy != 0) return false;
        double length = Math.Sqrt(wayX * wayX + wayY * wayY);
        (double X, double Y)? there = length < 0.1 ? null : LandsAt(wayX, wayY, TossFar, TossLeast) ?? Beyond(wayX / length, wayY / length);
        Going = new Going(GoingKind.Tossed, 0, there == null ? HopFor : TossFor, Body.X, Body.Y, there?.X ?? Body.X, there?.Y ?? Body.Y, 0, 0);
        Airborne = true;
        if (length >= 0.1) LookTo(wayX, wayY);
        return true;
    }

    /// <summary>How far a hop out of something's way goes, in art pixels, how high, and how long it takes, in seconds (decision 0284).</summary>
    const double AsideFar = 1.35 * World.TS, AsideLeast = 0.75 * World.TS, AsideHigh = 9, AsideFor = 0.24;

    /// <summary>A hop aside, out of something's way, if there is ground there. They go on looking where they looked.</summary>
    internal bool HopsAside(double wayX, double wayY)
    {
        if (IsGoing || IsRavens || SwallowedBy != 0 || LandsAt(wayX, wayY, AsideFar, AsideLeast) is not { } there) return false;
        Going = new Going(GoingKind.Tossed, 0, AsideFor, Body.X, Body.Y, there.X, there.Y, 0, 0);
        Airborne = true;
        return true;
    }

    /// <summary>Up on the back of something as large as a house, where nobody reaches them, or down again (OldShells.cs).</summary>
    internal void CarriedUp(bool up) => Airborne = up;

    /// <summary>Carried off by water, to a place on dry ground. It says whether they were.</summary>
    internal bool Washed(double x, double y)
    {
        if (IsGoing || IsRavens || SwallowedBy != 0) return false;
        Going = new Going(GoingKind.Tossed, 0, TossFor + 0.1, Body.X, Body.Y, x, y, 0, 0);
        Airborne = true;
        LookTo(x - Body.X, y - Body.Y);
        return true;
    }

    // The first ground that way beyond what they were not carried over: a hole, or water.
    (double X, double Y)? Beyond(double dx, double dy)
    {
        for (double far = TossFar; far <= TossGap; far += 3)
        {
            double x = Body.X + dx * far, y = Body.Y + dy * far;
            if (Collision.FirstTile(s.World, Body.X, Body.Y, x, y, Layers.Terrain) != null) return null;
            // (A little further in than its very edge.)
            if (!Body.Overlaps(s.World, x, y)) return !Body.Overlaps(s.World, x + dx * 5, y + dy * 5) ? (x + dx * 5, y + dy * 5) : (x, y);
        }
        return null;
    }

    // A tick in the air; it says whether it was one.
    bool Tosses(double dt)
    {
        if (Going.Kind != GoingKind.Tossed) return false;
        Going = Going with { Since = Going.Since + dt };
        (Body.VX, Body.VY) = (0, 0);
        double u = Going.Part;
        (Body.X, Body.Y) = (Going.FromX + (Going.ToX - Going.FromX) * u, Going.FromY + (Going.ToY - Going.FromY) * u);
        if (u < 1) return true;
        (Going, Airborne) = (default, false);
        SafeFor = Math.Max(SafeFor, 0.12);
        return true;
    }
}
