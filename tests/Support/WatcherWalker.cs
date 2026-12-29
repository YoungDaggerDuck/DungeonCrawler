// Somebody who goes through the hall of the watchers (Game.Sim's Watchers, decision 0219) as a player does: they walk, and look round at whichever of the figures is nearest and not looked at. How often they look round says how good they are.

using Game.Sim;
using Game.Worlds;

namespace Tests.Support;

public sealed class WatcherWalker(double every)
{
    const int TS = World.TS;

    double since = 99;
    (double X, double Y) at;

    /// <summary>Where they look in a tick: at the one that is nearest just now, and at that for so long.</summary>
    public (double X, double Y) Looks(GameSession s, WatchHall hall, double dt)
    {
        since += dt;
        if (since < every && at != default) return at;
        since = 0;
        Watcher near = hall.Folk.MinBy(w => (w.Seen ? 60 : 0) + Math.Abs(w.AtX - s.Player.Body.X) + Math.Abs(w.AtY - s.Player.Body.Y))!;
        return at = (near.AtX, near.AtY);
    }

    /// <summary>The way they go in a tick, to a place, in art pixels.</summary>
    public static (double X, double Y) Goes(GameSession s, double x, double y)
    {
        double dx = x - s.Player.Body.X, dy = y - s.Player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 3) return (0, 0);
        int fx = (int)Math.Floor(s.Player.Body.X / TS), fy = (int)Math.Floor(s.Player.Body.Y / TS), tx = (int)Math.Floor(x / TS), ty = (int)Math.Floor(y / TS);
        if ((fx, fy) != (tx, ty) && s.Wayfinding.Next(fx, fy, tx, ty, out (int X, int Y) to)) (dx, dy) = ((to.X + 0.5) * TS - s.Player.Body.X, (to.Y + 0.5) * TS - s.Player.Body.Y);
        double n = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        return (dx / n, dy / n);
    }
}
