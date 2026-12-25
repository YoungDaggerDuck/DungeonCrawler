// How somebody at the tavern gets from one place to another (Tavern.cs is the hub): up from their seat to the tile they came to it from, along the shortest way to the tile before the next (TavernMap), cutting its corners where the floor is clear, and up to the place itself.
// They look the way they walk: up, down or to a side, as all figures of the game do. Two who meet step aside, each to their own right; whoever stands nose to nose with somebody for too long goes past them all the same.

using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    // How near another may come before one steps aside, how fast one gets up and sits down, in pixels; after how long without a step nearer to where they are going one goes on regardless, and for how long; and after how long on the way one steps aside for nobody.
    const double Elbow = 11, SettlePace = 34, Patience = 1.6, Regardless = 1.4, Weary = 40;

    // How many tiles ahead on the way one looks for the farthest that can be walked to straight.
    const int Ahead = 7;

    void Walk(TavernState st, Guest g, double dt)
    {
        FolkKind kind = Folks.Of(g.Who);
        switch (g.Step)
        {
            case GuestStep.Rises:
                if (Slide(g, g.BackX, g.BackY, g.Hide >= 0 ? dt * Runs : dt)) (g.Step, g.Pushes) = (GuestStep.Walks, 0);
                return;
            case GuestStep.Settles:
                if (!Slide(g, g.ToX, g.ToY, g.Hide >= 0 ? dt * Runs : dt)) return;
                (g.Step, g.Way, g.For, g.Waits) = (GuestStep.There, g.ToWay, 0, 0);
                return;
        }
        ushort[] far = map.From(g.GoalX, g.GoalY);
        int tx = (int)Math.Floor(g.X / TS), ty = (int)Math.Floor(g.Y / TS);
        // At the tile, or beside it where something stands on it: from there to the place itself, and back here when they leave it.
        bool open = TavernMap.Walks(g.GoalX, g.GoalY);
        if (tx == g.GoalX && ty == g.GoalY || far[ty * TavernMap.Wide + tx] is var left && (left == TavernMap.Never || !open && left <= 14))
        {
            (g.BackX, g.BackY, g.Step) = open ? ((g.GoalX + 0.5) * TS, (g.GoalY + 0.5) * TS, GuestStep.Settles) : (g.X, g.Y, GuestStep.Settles);
            return;
        }

        // The farthest tile of the way ahead that one can go straight to; everybody keeps a little to a side of their own.
        double aimX = g.X, aimY = g.Y, off = ((int)g.Who * 7 % 7 - 3) * 1.1;
        for (int k = 0, x = tx, y = ty; k < Ahead; k++)
        {
            int least = far[y * TavernMap.Wide + x], bx = x, by = y;
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                {
                    if (!TavernMap.Walks(x + i, y + j) || i != 0 && j != 0 && (!TavernMap.Walks(x + i, y) || !TavernMap.Walks(x, y + j))) continue;
                    int there = far[(y + j) * TavernMap.Wide + x + i];
                    if (there < least) (least, bx, by) = (there, x + i, y + j);
                }
            if (bx == x && by == y) break;
            double cx = (bx + 0.5) * TS + (least == 0 ? 0 : off), cy = (by + 0.5) * TS + (least == 0 ? 0 : off * 0.6);
            if (k > 0 && !TavernMap.Straight(g.X, g.Y, cx, cy)) break;
            (aimX, aimY, x, y) = (cx, cy, bx, by);
        }
        double dx = aimX - g.X, dy = aimY - g.Y, length = Math.Sqrt(dx * dx + dy * dy);
        if (length < 0.01) return;
        (dx, dy) = (dx / length, dy / length);
        double pace = kind.Pace * (g.Hide >= 0 ? Runs : g.Going && Hour < 12 ? 1.1 : 1), vx = dx * pace, vy = dy * pace;

        // Whoever is in the way: a step to one's own right, and slower. Nobody who runs for their life minds, nor does whoever has been on their way for too long. Who sits is in nobody's way: they are come to.
        if (g.Hide >= 0 || g.For > Weary) g.Pushes = 0;
        else if (g.Pushes <= 0)
        {
            foreach (Guest other in st.People)
                if (other != g && (other.Step == GuestStep.Walks || other.There && AmberhollowPlan.Spots[Math.Max(0, other.Spot)] is { Sits: false })) Aside(other.X, other.Y);
            if (s.Player.Alive && st.You.Seat < 0) Aside(s.Player.Body.X - State!.X * TS, s.Player.Body.Y - State.Y * TS);
        }
        else g.Pushes -= dt;

        void Aside(double x, double y)
        {
            double ox = x - g.X, oy = (y - g.Y) * 1.25, near = Math.Sqrt(ox * ox + oy * oy);
            if (near >= Elbow + 5 || ox * dx + oy * dy <= 0) return;
            double much = Math.Min(1, (Elbow + 5 - near) / 8), side = pace * much * (ox * dy - oy * dx > 2 ? 1 : -1);
            (vx, vy) = (vx * (1 - 0.72 * much) + dy * side, vy * (1 - 0.72 * much) - dx * side);
        }

        double nx = g.X + vx * dt, ny = g.Y + vy * dt;
        if (!TavernMap.WalksAt(nx, ny)) (nx, ny) = TavernMap.WalksAt(nx, g.Y) ? (nx, g.Y) : TavernMap.WalksAt(g.X, ny) ? (g.X, ny) : (g.X, g.Y);
        double gone = Math.Sqrt((nx - g.X) * (nx - g.X) + (ny - g.Y) * (ny - g.Y));
        // No tile nearer in a while, for all they turn this way and that: past whoever it is.
        int now = far[(int)Math.Floor(ny / TS) * TavernMap.Wide + (int)Math.Floor(nx / TS)];
        (g.Nearest, g.Waits) = now < g.Nearest ? (now, 0) : (g.Nearest, g.Waits + dt);
        if (g.Waits > Patience) (g.Pushes, g.Waits) = (Regardless, 0);
        g.Walked += gone;
        Turn(g, nx - g.X, ny - g.Y);
        (g.X, g.Y) = (nx, ny);
    }

    // Straight to a place nearby, over a bench if need be. It says whether they are there.
    static bool Slide(Guest g, double x, double y, double dt)
    {
        double dx = x - g.X, dy = y - g.Y, far = Math.Sqrt(dx * dx + dy * dy), step = SettlePace * dt;
        if (far <= step)
        {
            (g.X, g.Y) = (x, y);
            return true;
        }
        (g.X, g.Y, g.Walked) = (g.X + dx / far * step, g.Y + dy / far * step, g.Walked + step);
        if (far > 3) Turn(g, dx, dy);
        return false;
    }

    // They look the way they go; one who goes aslant keeps to the side they looked to already.
    static void Turn(Guest g, double dx, double dy)
    {
        double ax = Math.Abs(dx), ay = Math.Abs(dy);
        if (ax + ay < 1e-6) return;
        bool aside = g.Way is SpotWay.East or SpotWay.West ? ax > ay * 0.72 : ax > ay * 1.3;
        g.Way = aside ? dx < 0 ? SpotWay.West : SpotWay.East : dy < 0 ? SpotWay.North : SpotWay.South;
    }
}
