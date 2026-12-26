// How whoever walks with the player keeps up with them (Company.cs is the hub; decision 0148): straight at them while the way is clear, else along the very steps the player took, which one can always walk. Whoever is left behind for good (the player woke somewhere else, or went through a wall that has closed again) is there
// again a moment later, beside them. On the way home they go back over their own steps until nobody sees them.

using Engine;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Company
{
    /// <summary>How fast they walk beside somebody who walks, in art pixels a second, and when they have fallen behind; how near they come, how far off the player must be again for them to set out, and how far to a side of the player they stand, in art pixels.</summary>
    public const double Pace = Player.Speed * 1.02, Hurries = Player.Speed * 1.5, Stands = 25, SetsOut = 36, BesideFrom = 17;

    /// <summary>How far off, in tiles, and for how long they get nowhere, in seconds, before they give up walking and are simply there.</summary>
    public const double LostBeyond = 22, LostAfter = 2.5;

    /// <summary>How far apart the steps are that are kept, in art pixels, and how many of them; and how many of their own for the way home.</summary>
    public const double StepsApart = 9;
    public const int StepsKept = 220, BackKept = 90;

    void Follow(Friend f, double dt)
    {
        Body player = s.Player.Body;
        double dx = player.X - f.Body.X, dy = player.Y - f.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (!s.Player.Alive)
        {
            Halt(f, dt);
            return;
        }
        if (far > LostBeyond * TS || f.Stuck > LostAfter)
        {
            Beside(f);
            Tell(FriendMoment.Appears, f.Body.X, f.Body.Y);
            return;
        }
        // Where the player goes is kept while they are not beside them, and forgotten as soon as they are.
        bool clear = Clear(f.Body, player.X, player.Y);
        if (clear) f.Trail.Clear();
        else if (f.Trail.Count == 0 || Far2(f.Trail[^1], player.X, player.Y) >= StepsApart * StepsApart)
        {
            f.Trail.Add(((int)Math.Round(player.X), (int)Math.Round(player.Y)));
            if (f.Trail.Count > StepsKept) f.Trail.RemoveAt(0);
        }
        bool walks = Math.Sqrt(f.Body.VX * f.Body.VX + f.Body.VY * f.Body.VY) > 14;
        if (clear && far < (walks ? Stands : SetsOut))
        {
            f.Stuck = 0;
            // Once the player stands still nobody stays standing before them, where they would hide them: a step or two to a side.
            if (Hides(f, dx, dy) && Aside(f) is { } side) Walk(f, side.X, side.Y, Pace * 0.7, dt);
            else Halt(f, dt);
            return;
        }
        double tx = player.X, ty = player.Y;
        if (!clear)
        {
            // Past every step that can be gone to straight, to the furthest of them.
            while (f.Trail.Count > 1 && (Far2(f.Trail[0], f.Body.X, f.Body.Y) < 64 || Clear(f.Body, f.Trail[1].X, f.Trail[1].Y))) f.Trail.RemoveAt(0);
            (tx, ty) = f.Trail[0];
        }
        Walk(f, tx, ty, far > 5 * TS ? Hurries : far > 3 * TS ? Pace * 1.2 : Pace, dt);
    }

    // Whether they stand right before the player, who stands still: south of them, and hardly to a side.
    bool Hides(Friend f, double dx, double dy) => dy < -1 && Math.Abs(dx) < BesideFrom && Math.Abs(s.Player.Body.VX) + Math.Abs(s.Player.Body.VY) < 6;

    // A place at the player's side, on whichever side they are already unless that is closed; nothing if both are.
    (double X, double Y)? Aside(Friend f)
    {
        Body player = s.Player.Body;
        double way = f.Body.X >= player.X ? 1 : -1;
        for (int k = 0; k < 2; k++, way = -way)
        {
            double x = player.X + way * (BesideFrom + 3), y = player.Y + 1;
            if (!f.Body.Overlaps(s.World, x, y) && Clear(f.Body, x, y)) return (x, y);
        }
        return null;
    }

    // A step towards a place. It keeps count of the way, and of getting nowhere.
    void Walk(Friend f, double tx, double ty, double fast, double dt)
    {
        double dx = tx - f.Body.X, dy = ty - f.Body.Y, far = Math.Sqrt(dx * dx + dy * dy), x = f.Body.X, y = f.Body.Y;
        if (far < 1e-6)
        {
            Halt(f, dt);
            return;
        }
        f.LookTo(dx, dy);
        f.Body.Step(s.World, dx / far * fast * Body.Drag, dy / far * fast * Body.Drag, Body.Drag, dt);
        double went = Math.Sqrt((f.Body.X - x) * (f.Body.X - x) + (f.Body.Y - y) * (f.Body.Y - y));
        f.Walked += went;
        f.Stuck = went < fast * dt * 0.25 ? f.Stuck + dt : Math.Max(0, f.Stuck - dt * 2);
        if (f.Back.Count == 0 || Far2(f.Back[^1], f.Body.X, f.Body.Y) >= 12 * 12)
        {
            f.Back.Add(((int)Math.Round(f.Body.X), (int)Math.Round(f.Body.Y)));
            if (f.Back.Count > BackKept) f.Back.RemoveAt(0);
        }
    }

    // Home: a moment to wave, then back over their own steps. It says whether they are gone.
    bool Away(Friend f, double dt)
    {
        if (f.For < 1.5)
        {
            f.LookTo(s.Player.Body.X - f.Body.X, s.Player.Body.Y - f.Body.Y);
            Halt(f, dt);
            return false;
        }
        double px = f.Body.X - s.Player.Body.X, py = f.Body.Y - s.Player.Body.Y;
        bool unseen = Math.Abs(px) > 15 * TS || Math.Abs(py) > 9.5 * TS;
        while (f.Back.Count > 0 && Far2(f.Back[^1], f.Body.X, f.Body.Y) < 100) f.Back.RemoveAt(f.Back.Count - 1);
        if (unseen || f.Back.Count == 0 || f.For > 14 || f.Stuck > 1)
        {
            if (!unseen) Tell(FriendMoment.Goes, f.Body.X, f.Body.Y);
            return true;
        }
        (int bx, int by) = f.Back[^1];
        double dx = bx - f.Body.X, dy = by - f.Body.Y, far = Math.Max(1e-6, Math.Sqrt(dx * dx + dy * dy)), x = f.Body.X, y = f.Body.Y;
        f.LookTo(dx, dy);
        f.Body.Step(s.World, dx / far * Pace * Body.Drag, dy / far * Pace * Body.Drag, Body.Drag, dt);
        double went = Math.Sqrt((f.Body.X - x) * (f.Body.X - x) + (f.Body.Y - y) * (f.Body.Y - y));
        f.Walked += went;
        f.Stuck = went < Pace * dt * 0.25 ? f.Stuck + dt : 0;
        return false;
    }

    // Puts them at the player's side: on whichever of the places round them is open, or where the player stands.
    void Beside(Friend f)
    {
        Body player = s.Player.Body;
        (f.Stuck, f.After) = (0, 0);
        f.Trail.Clear();
        foreach ((double dx, double dy) in Sides_)
        {
            double x = player.X + dx * 20, y = player.Y + dy * 20;
            if (f.Body.Overlaps(s.World, x, y) || !Clear(f.Body with { X = x, Y = y }, player.X, player.Y)) continue;
            f.StandAt(x, y);
            f.Back.Clear();
            return;
        }
        f.StandAt(player.X, player.Y);
        f.Back.Clear();
    }

    static readonly IReadOnlyList<(double X, double Y)> Sides_ = [(-1, 0), (1, 0), (0, 1), (0, -1), (-0.8, 0.8), (0.8, 0.8), (-0.8, -0.8), (0.8, -0.8)];

    // Whether a body can go straight to a place: its middle and both its sides.
    bool Clear(in Body body, double x, double y)
    {
        double dx = x - body.X, dy = y - body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1) return true;
        double ox = -dy / far * (body.HalfW + 0.5), oy = dx / far * (body.HalfW + 0.5);
        return Collision.Clear(s.World, body.X, body.Y, x, y, Layers.Feet) && Collision.Clear(s.World, body.X + ox, body.Y + oy, x + ox, y + oy, Layers.Feet) && Collision.Clear(s.World, body.X - ox, body.Y - oy, x - ox, y - oy, Layers.Feet);
    }

    static double Far2((int X, int Y) step, double x, double y) => (step.X - x) * (step.X - x) + (step.Y - y) * (step.Y - y);
}
