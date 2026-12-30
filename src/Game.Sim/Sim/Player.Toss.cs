// The player in the air, thrown there by a bounce cap (Player.cs is the hub; Sites.Bounce.cs says what throws them; decision 0222): so far that way as it carries, over whatever is lower than a wall; across a hole or water as far as the first ground beyond it. Or up on top of a great glowcap, where they stand until they walk, and then they are
// down again. Nothing can hit them up there, and nothing else moves them until they are where they land.

using Engine;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Player
{
    /// <summary>How far a bounce cap throws one, and how far at the most where there is no ground sooner, in art pixels; how high; and how long that takes, and one in place, in seconds.</summary>
    public const double TossFar = 3.4 * World.TS, TossGap = 6.6 * World.TS, TossLeast = 1.6 * World.TS, TossHigh = 30, TossFor = 0.62, HopFor = 0.46, HopHigh = 17;

    /// <summary>How high the top of a great glowcap is, in art pixels, and how far from its foot one lands who walks off it.</summary>
    public const double PerchHigh = 86, PerchDown = 2.5 * World.TS;

    /// <summary>How high they are off the ground, in art pixels: thrown, pulled by a hook, or on top of something.</summary>
    public double High => Going.Kind switch
    {
        GoingKind.Hauled => 3,
        GoingKind.Tossed => 4 * (Going.FromX == Going.ToX && Going.FromY == Going.ToY ? HopHigh : TossHigh) * Going.Part * (1 - Going.Part),
        GoingKind.TossedUp => PerchHigh * Going.Part + 4 * 26 * Going.Part * (1 - Going.Part),
        GoingKind.Perched => PerchHigh,
        GoingKind.TossedDown => PerchHigh * (1 - Going.Part) + 4 * 20 * Going.Part * (1 - Going.Part),
        _ => 0,
    };

    /// <summary>Thrown that way (0, 0 for straight up), or on top of a great glowcap, by its tile, or onto the next bounce cap. It says whether they were.</summary>
    internal bool Toss(double wayX, double wayY, (int X, int Y)? perch, (int X, int Y)? next)
    {
        if (IsGoing || IsRavens || SwallowedBy != 0) return false;
        if (perch is { } cap)
        {
            Going = new Going(GoingKind.TossedUp, 0, TossFor + 0.12, Body.X, Body.Y, (cap.X + 0.5) * World.TS, (cap.Y + 1) * World.TS + 2 - Body.HalfH, cap.X, cap.Y);
            Airborne = true;
            LookTo(Going.ToX - Body.X, Going.ToY - Body.Y);
            return true;
        }
        double length = Math.Sqrt(wayX * wayX + wayY * wayY);
        (double X, double Y)? there = length < 0.1 ? null : next is { } cap2 ? ((cap2.X + 0.5) * World.TS, (cap2.Y + 0.5) * World.TS) : LandsAt(wayX, wayY, TossFar, TossLeast) ?? Beyond(wayX / length, wayY / length);
        Going = new Going(GoingKind.Tossed, 0, there == null ? HopFor : TossFor, Body.X, Body.Y, there?.X ?? Body.X, there?.Y ?? Body.Y, 0, 0);
        Airborne = true;
        if (length >= 0.1) LookTo(wayX, wayY);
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

    // Up there: until they walk.
    void Perches(double wayX, double wayY)
    {
        double length = Math.Sqrt(wayX * wayX + wayY * wayY);
        if (length < 0.3 || Going.Since < 0.35) return;
        double footX = (Going.AtX + 0.5) * World.TS, footY = (Going.AtY + 0.5) * World.TS;
        // Down that way, or whichever way there is room.
        for (int turn = 0; turn < 8; turn++)
        {
            double a = (turn + 1) / 2 * (turn % 2 == 0 ? 0.785398 : -0.785398), cos = StableMath.Cos(a), sin = StableMath.Sin(a), dx = (wayX * cos - wayY * sin) / length, dy = (wayX * sin + wayY * cos) / length;
            for (double far = PerchDown; far > World.TS; far -= 4)
            {
                if (Body.Overlaps(s.World, footX + dx * far, footY + dy * far)) continue;
                Going = new Going(GoingKind.TossedDown, 0, 0.5, Body.X, Body.Y, footX + dx * far, footY + dy * far, Going.AtX, Going.AtY);
                LookTo(dx, dy);
                return;
            }
        }
    }

    // A tick in the air, or up there; it says whether it was one.
    bool Tosses(double wayX, double wayY, double dt)
    {
        if (Going.Kind is not (GoingKind.Tossed or GoingKind.TossedUp or GoingKind.Perched or GoingKind.TossedDown)) return false;
        Going = Going with { Since = Going.Since + dt };
        (Body.VX, Body.VY) = (0, 0);
        if (Going.Kind == GoingKind.Perched)
        {
            Perches(wayX, wayY);
            return true;
        }
        double u = Going.Part;
        (Body.X, Body.Y) = (Going.FromX + (Going.ToX - Going.FromX) * u, Going.FromY + (Going.ToY - Going.FromY) * u);
        if (u < 1) return true;
        if (Going.Kind == GoingKind.TossedUp)
        {
            (int x, int y) = ((int)Going.AtX, (int)Going.AtY);
            Going = Going with { Kind = GoingKind.Perched, Since = 0, Lasts = 0 };
            s.Sites.Perched(x, y);
            return true;
        }
        (Going, Airborne) = (default, false);
        SafeFor = Math.Max(SafeFor, 0.12);
        s.Sites.Landed(Body.X, Body.Y + Body.HalfH);
        return true;
    }
}
