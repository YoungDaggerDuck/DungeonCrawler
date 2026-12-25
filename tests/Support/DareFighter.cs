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
        // While he is in the floor or under the roof there is nothing to go for; one keeps to the middle of the hall, and moves.
        bool gone = st.Act is DareAct.Sinks or DareAct.Creeps or DareAct.Boils or DareAct.Soars or DareAct.Rains or DareAct.Plunges or DareAct.Splits or DareAct.Falters or DareAct.Crowns;
        if (gone) (tx, ty) = (s.Tavern.State!.X * 16 + 500, s.Tavern.State.Y * 16 + 236);
        bool open = st.Act is DareAct.Dazed or DareAct.Spent or DareAct.Erupts || st.Act is DareAct.Waits or DareAct.Looses && st.Quills.TrueForAll(static q => q.Act != QuillAct.Comes && q.For < 0.9);
        double wants = gone ? 24 : shoots ? 74 : st.Act == DareAct.Flocks ? 20 : open ? 22 : 46;
        double gap = Gap(st);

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
            much += Math.Abs(off - wants) * (gone ? 0.012 : 0.05);
            // Where a row of ravens is open.
            if (!double.IsNaN(gap)) much += Math.Max(0, Math.Abs(y - gap) - 8) * 0.16;
            // And where no feathers come down.
            if (st.Shower >= 0 && st.ShowerFor > notices) much += Dry(st, x, y) * 0.35;
            // Beside him rather than before him, and round the tables rather than against them.
            if (foe != null && !open && !gone) much += 0.012 * Math.Abs((x - tx) * st.WayX + (y - ty) * st.WayY);
            if (k >= 0 && Far(x, y, Px, Py) < 12) much += 0.8;
            much += 0.10 * ((k + 32 + 4 * side) % 16) / 16;
            if (much < least) (least, best) = (much, (wx, wy));
        }
        double far = Far(Px, Py, tx, ty), reach = shoots ? 170 : 0.7 * 16 + 12 + (st.Act == DareAct.Flocks ? Dare.EyesHurt : Dare.HurtRadius) - 3;
        bool use = far < reach && st.Act is not (DareAct.Stares or DareAct.Rises or DareAct.Folds or DareAct.Falls or DareAct.Yields or DareAct.Leaves or DareAct.Mends) && !gone && (st.Act != DareAct.Flocks || eyes != null);
        return new Wish(best.X, best.Y, tx, ty, use);
    }

    // Where the row of ravens that comes next is open, once it has been seen; nothing if none comes.
    double Gap(DareState st)
    {
        double soonest = double.MaxValue, gap = double.NaN;
        for (int n = 0; n < 2; n++)
        {
            double low = double.MinValue, best = 0, middle = double.NaN, at = 0, way = 0, seen = 0;
            foreach (Raven r in st.Ravens)
            {
                if (r.Act is not (RavenAct.Abreast or RavenAct.Rushes) || r.Number / 16 != n) continue;
                (at, way, seen) = (r.Body.X, r.WayX, r.Act == RavenAct.Rushes ? 9 : r.For);
                if (low > double.MinValue && r.Body.Y - low > Math.Max(best, 20)) (best, middle) = (r.Body.Y - low, (r.Body.Y + low) / 2);
                low = r.Body.Y;
            }
            double far = (Px - at) * way;
            if (double.IsNaN(middle) || seen < notices || far < -14 || far >= soonest) continue;
            (soonest, gap) = (far, middle);
        }
        return gap;
    }

    // How far a place is from one where no feathers come down: 0 in a lane, some tiles at the most.
    double Dry(DareState st, double x, double y)
    {
        double left = s.Tavern.State!.X * 16, top = s.Tavern.State.Y * 16, best = 48;
        int tx = (int)Math.Floor((x - left) / 16), ty = (int)Math.Floor((y - top) / 16);
        if (!Dare.Falls(st.Shower, tx, ty)) return 0;
        for (int j = -3; j <= 3; j++)
            for (int i = -3; i <= 3; i++)
                if (!Dare.Falls(st.Shower, tx + i, ty + j) && TavernMap.Walks(tx + i, ty + j)) best = Math.Min(best, Far(x - left, y - top, (tx + i + 0.5) * 16, (ty + j + 0.5) * 16) - 6);
        return Math.Max(0, best);
    }

    // How bad it would be to stand somewhere in a moment.
    double Danger(DareState st, double x, double y)
    {
        // Out of the hall there is nobody to fight.
        double much = s.Tavern.InHall(x, y, -6) ? 0 : 6;
        // Nor is there any room behind the bar.
        if (y < s.Tavern.State!.Y * 16 + 150) much += 1.1;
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
        // Before him while the quill is up, and as it goes round.
        if (st.Act == DareAct.Raises && st.For >= notices || st.Act == DareAct.Reaps)
        {
            double dx = x - him.X, dy = y - him.Y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), front = (dx * st.WayX + dy * st.WayY) / far;
            if (front > Dare.ReapRound - 0.25) Near(far, Dare.ReapReach + 12, 8);
        }
        // Where he will write, and what is written.
        if (st.Act == DareAct.Dips && st.For >= notices && !Dare.Plans(st)) Near(Off(x, y, him.X, him.Y, st.ToX, st.ToY), 24, 5);
        if (Dare.Plans(st))
        {
            Stroke plan = s.Dare.Planned(st);
            for (int n = 0; n <= 14; n++) much += plan.At(n / 14.0) is var (kx, ky) && Far(x, y, kx, ky) < 23 ? 1.5 : 0;
        }
        foreach (Stroke k in st.Strokes)
        {
            bool writes = st.Act == DareAct.Writes && k == st.Strokes[^1];
            for (int n = 0; n <= 14; n++)
            {
                double u = n / 14.0;
                (double kx, double ky) = k.At(u);
                bool ahead = writes && u >= k.Written, burns = k.Burns(u) || !writes && k.For > Dare.WritesFor + Dare.InkDries * 0.45 && k.For < Dare.WritesFor + Dare.InkDries + Dare.InkRuns * u;
                if (ahead) much += Far(x, y, kx, ky) < 24 ? 1.2 : 0;
                else if (burns) much += Far(x, y, kx, ky) < 13 ? 1.6 : 0;
            }
        }
        // The pool, and where he comes down.
        if (st.Act == DareAct.Creeps) Near(Far(x, y, him.X, him.Y), 44, 5);
        if (st.Act == DareAct.Boils && st.For > notices * 0.5) Near(Far(x, y, him.X, him.Y), Dare.BurstReach + 12, 12);
        if (st.Act == DareAct.Plunges && st.For > notices) Near(Far(x, y, him.X, him.Y), Dare.PlungeReach + 14, 9);
        // Each of the three, from when it has stopped looking.
        foreach (Shade e in st.Shades)
        {
            double goes = Dare.ThriceWaits + Dare.ThriceEvery * e.Number - Dare.ThriceStops;
            if (!e.Gone && st.For >= goes + Math.Min(notices, 0.2) - 0.12) Near(Off(x, y, e.X, e.Y, e.ToX, e.ToY), 30, 9);
        }
        foreach (Raven r in st.Ravens)
            if (r.Act == RavenAct.Rushes) Near(Off(x, y, r.Body.X, r.Body.Y, r.Body.X + r.WayX * 46, r.Body.Y), 13, 4);
        if (st.Shower >= 0 && st.ShowerFor > Dare.ShowerFalls - 0.45 && Dare.Falls(st.Shower, (int)Math.Floor((x - s.Tavern.State!.X * 16) / 16), (int)Math.Floor((y - s.Tavern.State.Y * 16) / 16))) much += 3;
        if (st.Mug is { For: >= Dare.MugFlies } mug && s.Player.Health < s.Player.MaxHealth * 0.8) much -= 1.6 * Math.Max(0, 1 - Far(x, y, mug.X, mug.Y) / 60);
        return much;
    }
}
