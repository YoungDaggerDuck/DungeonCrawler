// The player as ravens (Player.cs is the hub; decision 0149): whoever wears the Stranger's cloak and goes one way twice, quickly, comes apart into ravens, and is whole again a few tiles further that way. Nothing meets them meanwhile. They go over whatever is low (a fence, a table, a boulder), over water and over a pit, never through a wall,
// a tree or a door, and only to where one can stand; with no such place they stay where they are. It takes a little Glow, and a moment before it can be done again.
//
// That it was twice, and quickly, is the client's to say (PlayerInput.Dashes; Input/Controls.cs); the way is the one they walk.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Player
{
    /// <summary>How far they go at the most and at the least, in art pixels; how long it takes; how long until it can be done again, in seconds; and what it takes of Glow.</summary>
    public const double RavensFar = 4.25 * World.TS, RavensLeast = 14, RavensFor = 0.22, RavensAgain = 0.55, RavensGlow = 7;

    /// <summary>For how long they have been ravens; −1 while they are not. And from where to where they go.</summary>
    public double RavensSince { get; private set; } = -1;
    public (double X, double Y) RavensFrom { get; private set; }
    public (double X, double Y) RavensTo { get; private set; }

    // How long until they can again.
    double ravensRest;

    /// <summary>True while they are ravens.</summary>
    public bool IsRavens => RavensSince >= 0;

    // One tick of it: they come apart, if they mean to and can; or are on their way; or are there. True while they are ravens, and then nothing else moves them.
    bool AsRavens(in PlayerInput input, double wayX, double wayY, double dt)
    {
        if (!IsRavens)
        {
            if (ravensRest > 0) ravensRest = Math.Max(0, ravensRest - dt);
            if (!input.Dashes || ravensRest > 0 || Glow < RavensGlow || !Bag.Ravens || SwallowedBy != 0 || LandsAt(wayX, wayY, RavensFar, RavensLeast) is not { } there) return false;
            (RavensSince, RavensFrom, RavensTo) = (0, (Body.X, Body.Y), there);
            Glow -= RavensGlow;
            Airborne = true;
            LookTo(wayX, wayY);
            s.Sounds.At(Cues.RavensBurst, Body.X, Body.Y, 0.6);
        }
        RavensSince += dt;
        double u = Math.Min(1, RavensSince / RavensFor);
        (Body.X, Body.Y) = (RavensFrom.X + (RavensTo.X - RavensFrom.X) * u, RavensFrom.Y + (RavensTo.Y - RavensFrom.Y) * u);
        (Body.VX, Body.VY) = (0, 0);
        if (u < 1) return true;
        (RavensSince, ravensRest, Airborne) = (-1, RavensAgain, false);
        SafeFor = Math.Max(SafeFor, 0.12);
        return true;
    }

    // The furthest place that way at which one can stand, so far off at the most and before any wall; nothing if there is none far enough off to be worth it.
    (double X, double Y)? LandsAt(double wayX, double wayY, double most, double least)
    {
        double length = Math.Sqrt(wayX * wayX + wayY * wayY);
        if (length < 0.1) return null;
        (double dx, double dy) = (wayX / length, wayY / length);
        double far = most;
        // Both sides of the body keep clear of what cannot be gone over.
        for (int side = -1; side <= 1; side++)
        {
            double ox = -dy * side * (Body.HalfW - 0.5), oy = dx * side * (Body.HalfH - 0.5);
            if (Collision.FirstTile(s.World, Body.X + ox, Body.Y + oy, Body.X + ox + dx * most, Body.Y + oy + dy * most, Layers.Terrain) is { } wall) far = Math.Min(far, wall.T * most - 3);
        }
        for (; far >= least; far -= 2)
            if (!Body.Overlaps(s.World, Body.X + dx * far, Body.Y + dy * far)) return (Body.X + dx * far, Body.Y + dy * far);
        return null;
    }
}
