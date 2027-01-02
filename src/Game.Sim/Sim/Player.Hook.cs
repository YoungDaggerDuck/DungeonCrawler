// The player on a magpie's hook (Player.cs is the hub; decision 0211). Thrown from the hand at whatever stands as high as a wall, it bites, and they are pulled to it along a straight line, over holes, water, fences and beasts, to where they can stand before it.
// Nothing can hit them while they are off the ground, and nothing else moves them until they are there. Where it meets nothing it comes back.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Player
{
    /// <summary>How far the hook is thrown, in art pixels; how fast it flies and how fast it pulls, in art pixels a second; and how long until it is thrown again.</summary>
    public const double HookFar = 9 * World.TS, HookFlies = 30 * World.TS, HookPulls = 17 * World.TS, HookAgain = 0.35, HookLeast = 14;

    /// <summary>How they are on their way, if not by their own feet.</summary>
    public Going Going { get; private set; }

    /// <summary>The second line of a grapnel, thrown while the first still pulls (decision 0286); nothing while there is none in the air.</summary>
    public Going Second { get; private set; }

    // How long until the next throw.
    double goingRest;

    /// <summary>True while something other than their feet has hold of them.</summary>
    public bool IsGoing => Going.Kind != GoingKind.None;

    /// <summary>The hook is thrown towards a place: from where they stand, or, with a second line, while the first has them in the air. It says whether it was.</summary>
    internal bool ThrowsHook(double aimX, double aimY)
    {
        ItemKind hook = Held.IsEmpty ? Items.Of(Items.None) : Items.Of(Held.Item);
        double dx = aimX - Body.X, dy = aimY - Body.Y, length = Math.Sqrt(dx * dx + dy * dy), reaches = hook.HookFar > 0 ? hook.HookFar * World.TS : HookFar;
        bool again = hook.Lines > 1 && Going.Kind == GoingKind.Hauled && Second.Kind == GoingKind.None;
        if (IsGoing && !again || goingRest > 0 && !again || length < 1) return false;
        (dx, dy) = (dx / length, dy / length);
        (double toX, double toY) = (Body.X + dx * reaches, Body.Y + dy * reaches);
        bool bites = false;
        if (Collision.FirstTile(s.World, Body.X, Body.Y, toX, toY, Layers.Terrain) is { } wall)
            (toX, toY, bites) = (Body.X + dx * reaches * wall.T, Body.Y + dy * reaches * wall.T, true);
        if (again)
        {
            // (Where they come down by it is worked out as it bites: they are somewhere else by then. They turn after it.)
            LookTo(dx, dy);
            Second = new Going(GoingKind.Throws, 0, Math.Sqrt((toX - Body.X) * (toX - Body.X) + (toY - Body.Y) * (toY - Body.Y)) / HookFlies, Body.X, Body.Y, bites ? toX : Body.X, bites ? toY : Body.Y, toX, toY);
            s.Trinkets.Tell(TrinketMoment.Thrown, Body.X, Body.Y);
            return true;
        }
        double far = Math.Sqrt((toX - Body.X) * (toX - Body.X) + (toY - Body.Y) * (toY - Body.Y));
        // Pulled there they stand before it: as far along that way as there is room for them.
        (double X, double Y)? there = bites ? LandsAt(dx, dy, far, HookLeast) : null;
        Going = new Going(GoingKind.Throws, 0, far / HookFlies, Body.X, Body.Y, there?.X ?? Body.X, there?.Y ?? Body.Y, toX, toY);
        s.Trinkets.Tell(TrinketMoment.Thrown, Body.X, Body.Y);
        return true;
    }

    // One tick of it.
    void Goes(double dt)
    {
        Going = Going with { Since = Going.Since + dt };
        (Body.VX, Body.VY) = (0, 0);
        double u = Going.Part;
        if (Going.Kind == GoingKind.Hauled)
            (Body.X, Body.Y) = (Going.FromX + (Going.ToX - Going.FromX) * u, Going.FromY + (Going.ToY - Going.FromY) * u);
        if (Second.Kind != GoingKind.None && Changes(dt)) return;
        if (u < 1) return;
        switch (Going.Kind)
        {
            case GoingKind.Throws when Going.ToX != Going.FromX || Going.ToY != Going.FromY:
                double far = Math.Sqrt((Going.ToX - Going.FromX) * (Going.ToX - Going.FromX) + (Going.ToY - Going.FromY) * (Going.ToY - Going.FromY));
                Going = Going with { Kind = GoingKind.Hauled, Since = 0, Lasts = far / HookPulls };
                Airborne = true;
                s.Trinkets.Tell(TrinketMoment.Bites, Going.AtX, Going.AtY);
                return;
            case GoingKind.Throws:
                Going = Going with { Kind = GoingKind.Slips, Since = 0 };
                s.Trinkets.Tell(TrinketMoment.Slips, Going.AtX, Going.AtY);
                return;
        }
        bool hauled = Going.Kind == GoingKind.Hauled;
        (goingRest, Going, Second, Airborne) = (HookAgain, default, default, false);
        if (!hauled) return;
        SafeFor = Math.Max(SafeFor, 0.12);
        s.Trinkets.Tell(TrinketMoment.Hauled, Body.X, Body.Y);
    }

    // The second line on its way: true in the tick in which it bites and has them, the first let go of.
    bool Changes(double dt)
    {
        Second = Second with { Since = Second.Since + dt };
        if (Second.Part < 1) return false;
        Going line = Second;
        Second = default;
        if (line.Kind != GoingKind.Throws) return false;
        if (line.ToX == line.FromX && line.ToY == line.FromY)
        {
            Second = line with { Kind = GoingKind.Slips, Since = 0 };
            s.Trinkets.Tell(TrinketMoment.Slips, line.AtX, line.AtY);
            return false;
        }
        double dx = line.AtX - Body.X, dy = line.AtY - Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1 || LandsAt(dx / far, dy / far, far, HookLeast) is not { } there)
        {
            s.Trinkets.Tell(TrinketMoment.Slips, line.AtX, line.AtY);
            return false;
        }
        double way = Math.Sqrt((there.X - Body.X) * (there.X - Body.X) + (there.Y - Body.Y) * (there.Y - Body.Y));
        Going = new Going(GoingKind.Hauled, 0, way / HookPulls, Body.X, Body.Y, there.X, there.Y, line.AtX, line.AtY);
        Airborne = true;
        s.Trinkets.Tell(TrinketMoment.Bites, line.AtX, line.AtY);
        return true;
    }
}
