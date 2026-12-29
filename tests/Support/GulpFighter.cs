// Somebody who fights the slime that ate a chest (Game.Sim's Gulps, decision 0218) by what there is to be seen: the round on the floor where something is coming down, and that it draws itself up. How late they notice either is how good they are.

using Game.Sim;
using Game.Worlds;

namespace Tests.Support;

public sealed class GulpFighter(double late)
{
    const int TS = World.TS;

    // For how long what is to be got away from has been seen; which side they step to; and for how long they have been at it.
    double seen, side = 1, near;
    bool away;

    /// <summary>What they do in a tick: which way they go, where they aim, and whether they strike.</summary>
    public (double X, double Y, double AimX, double AimY, bool Strikes) Tick(GameSession s, double dt)
    {
        Body body = s.Player.Body;
        if (s.Mobs.All.Where(m => m.Alive).MinBy(m => Far(m.Body.X - body.X, m.Body.Y - body.Y)) is { } small && Far(small.Body.X - body.X, small.Body.Y - body.Y) < 30 && s.Gulps.State is not { Act: GulpAct.Rears })
            return (0, 0, small.Body.X, small.Body.Y, true);
        if (s.Gulps.State is not { } st)
        {
            // After whatever is left of it.
            if (s.Mobs.All.Where(m => m.Alive).MinBy(m => Far(m.Body.X - body.X, m.Body.Y - body.Y)) is not { } last) return (0, 0, body.X, body.Y + 20, false);
            double lx = last.Body.X - body.X, ly = last.Body.Y - body.Y, l = Math.Max(1, Far(lx, ly));
            return (lx / l, ly / l, last.Body.X, last.Body.Y, l < 34);
        }
        (double x, double y) = Gulps.Middle(st.X, st.Y);
        double dx = body.X - x, dy = body.Y - y, far = Math.Max(1, Far(dx, dy));
        double edge = (Math.Sqrt(dx * dx / (Gulps.HalfAcross * Gulps.HalfAcross) + (dy + 6) * (dy + 6) / (Gulps.HalfDown * Gulps.HalfDown)) - 1) * Gulps.HalfDown;
        Spat? comes = st.InAir.FirstOrDefault(k => Far(body.X - k.ToX, body.Y + body.HalfH - k.ToY) < Gulps.SpatReach + 5);
        bool rears = st.Act == GulpAct.Rears;
        seen = comes != null || rears ? seen + dt : 0;
        near = edge < Gulps.Close ? near + dt : Math.Max(0, near - 2 * dt);
        if (seen > late)
        {
            // Out of the way: straight away from it, or to one side of where it comes down.
            if (rears) return (dx / far, dy / far, x, y, edge < 38);
            if (body.X < x - 60) side = 1;
            if (body.X > x + 60) side = -1;
            return (side, 0.35, x, y, true);
        }
        // In and out again, before it has had enough of them.
        if (near > 0.8 + late * 0.3) away = true;
        if (near < 0.1) away = false;
        if (away) return (dx / far * 0.8, dy / far * 0.8, x, y, true);
        double toX = x + Math.Clamp(dx, -26, 26), toY = y + 34, gx = toX - body.X, gy = toY - body.Y, g = Far(gx, gy);
        return g < 3 ? (0, 0, x, y, true) : (gx / g, gy / g, x, y, true);
    }

    static double Far(double x, double y) => Math.Sqrt(x * x + y * y);
}
