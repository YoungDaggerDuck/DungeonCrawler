// Somebody who knows how the Stranger is beaten (decision 0149): asked each tick, it says where to go, where to aim and whether to strike, from what a player sees: how he holds his wings, the feathers in the air and in the floor, which raven has eyes. DareTests plays the whole fight with it by intents, to hold that it can be won with a stone
// sword and lost by whoever does not look; the film of it plays the same with keys in the window.
//
// It looks a moment ahead along each of sixteen ways and takes the best: out of the way of whatever is coming, and as near as it can come to what it goes for. Told how late it notices a sign, it is as slow as anybody.

using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests;

public sealed class DareFighter(GameSession s, double notices = 0.25, bool shoots = false)
{
    /// <summary>What it wants of this tick: a push either way, a place to aim at, and whether to use what it holds.</summary>
    public record struct Wish(double X, double Y, double AimX, double AimY, bool Use);

    int side = 1;
    double changes, looked;
    (double X, double Y)? eyes;

    double Px => s.Player.Body.X;
    double Py => s.Player.Body.Y;

    static double Far(double ax, double ay, double bx, double by) => Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));

    // How far a place is from the line between two others.
    static double Off(double x, double y, double ax, double ay, double bx, double by)
    {
        double dx = bx - ax, dy = by - ay, u = Math.Clamp(((x - ax) * dx + (y - ay) * dy) / Math.Max(1e-6, dx * dx + dy * dy), 0, 1);
        return Far(x, y, ax + dx * u, ay + dy * u);
    }

    public Wish Next()
    {
        if (s.Dare.State is not { } st) return new Wish(0, 0, Px, Py - 20, false);
        changes -= GameSession.Tick;
        if (changes <= 0) (side, changes) = (-side, 1.7);
        // Which raven has his eyes is seen when they are open, and lost sight of now and then.
        if (st.Act == DareAct.Flocks)
        {
            looked += GameSession.Tick;
            if (looked > 0.9 && Dare.EyesShown(st) && st.Ravens.Find(static r => r.Eyes) is { } him) eyes = (him.Body.X, him.Body.Y);
        }
        else (eyes, looked) = (null, 0);

        Being? foe = st.Act == DareAct.Flocks ? null : st.Him;
        (double tx, double ty) = st.Act == DareAct.Flocks ? eyes is var (ex, ey) ? (ex, ey) : (s.Tavern.State!.X * 16 + 500, s.Tavern.State.Y * 16 + 236) : (st.Him.Body.X, st.Him.Body.Y);
        bool open = st.Act is DareAct.Dazed or DareAct.Spent || st.Act is DareAct.Waits or DareAct.Looses && st.Quills.TrueForAll(static q => q.Act != QuillAct.Comes && q.For < 0.9);
        double wants = shoots ? 74 : st.Act == DareAct.Flocks ? 20 : open ? 22 : 46;

        // The best of sixteen ways, and of standing still.
        (double X, double Y) best = (0, 0);
        double least = double.MaxValue;
        Body body = s.Player.Body;
        for (int k = -1; k < 16; k++)
        {
            (double wx, double wy) = k < 0 ? (0.0, 0.0) : (Math.Cos(k * Math.PI / 8), Math.Sin(k * Math.PI / 8));
            double x = Px, y = Py, much = 0;
            for (int step = 1; step <= 6; step++)
            {
                double nx = x + wx * 5, ny = y + wy * 5;
                if (!body.Overlaps(s.World, nx, y)) x = nx;
                if (!body.Overlaps(s.World, x, ny)) y = ny;
                much += Danger(st, x, y) * (step <= 3 ? 1 : 0.6);
            }
            double off = Far(x, y, tx, ty);
            much += Math.Abs(off - wants) * 0.05;
            // Beside him rather than before him, and round the tables rather than against them.
            if (foe != null && !open) much += 0.012 * Math.Abs((x - tx) * st.WayX + (y - ty) * st.WayY);
            if (k >= 0 && Far(x, y, Px, Py) < 12) much += 0.8;
            much += 0.10 * ((k + 32 + 4 * side) % 16) / 16;
            if (much < least) (least, best) = (much, (wx, wy));
        }
        double far = Far(Px, Py, tx, ty), reach = shoots ? 170 : 0.7 * 16 + 12 + (st.Act == DareAct.Flocks ? Dare.EyesHurt : Dare.HurtRadius) - 3;
        bool use = far < reach && st.Act is not (DareAct.Stares or DareAct.Rises or DareAct.Folds or DareAct.Falls or DareAct.Yields or DareAct.Leaves or DareAct.Mends) && (st.Act != DareAct.Flocks || eyes != null);
        return new Wish(best.X, best.Y, tx, ty, use);
    }

    // How bad it would be to stand somewhere in a moment.
    double Danger(DareState st, double x, double y)
    {
        // Out of the hall there is nobody to fight.
        double much = s.Tavern.InHall(x, y, -6) ? 0 : 6;
        void Near(double off, double within, double bad) => much += off < within ? bad * (1 - off / within) + bad * 0.4 : 0;
        Body him = st.Him.Body;
        if (st.Act == DareAct.Draws && st.For >= notices) Near(Off(x, y, him.X, him.Y, him.X + st.WayX * 110, him.Y + st.WayY * 110), 30, 9);
        if (st.Act == DareAct.Sweeps) Near(Off(x, y, him.X, him.Y, st.ToX, st.ToY), 30, 9);
        // The middle feather goes where he looks.
        if (st.Act == DareAct.Aims && st.For >= notices + 0.25)
            for (int k = -1; k <= 1; k++)
            {
                double turn = k * 2 * Math.PI * Dare.FanApart, c = Math.Cos(turn), n = Math.Sin(turn);
                Near(Off(x, y, him.X, him.Y, him.X + 140 * (st.WayX * c - st.WayY * n), him.Y + 140 * (st.WayX * n + st.WayY * c)), 13, 3);
            }
        foreach (Quill q in st.Quills)
        {
            if (q.Act == QuillAct.Flies && q.For > notices * 0.5) Near(Off(x, y, q.X, q.Y, q.X + q.WayX * 60, q.Y + q.WayY * 60), 14, 6);
            else if (q.Act == QuillAct.Stands && q.For > Dare.QuillStands - Dare.QuillTrembles + notices * 0.6 || q.Act == QuillAct.Comes) Near(Off(x, y, q.X, q.Y, him.X, him.Y), 15, 5);
        }
        foreach (Raven r in st.Ravens)
            if (r.Act == RavenAct.Turns && r.For > notices || r.Act == RavenAct.Dives) Near(Off(x, y, r.Body.X, r.Body.Y, r.Body.X + r.WayX * 120, r.Body.Y + r.WayY * 120), 17, 4);
        if (st.Mug is { For: >= Dare.MugFlies } mug && s.Player.Health < s.Player.MaxHealth * 0.8) much -= 1.6 * Math.Max(0, 1 - Far(x, y, mug.X, mug.Y) / 60);
        return much;
    }
}
