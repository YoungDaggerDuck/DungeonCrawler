// What the Stranger does with his quill once he is crowned (Dare.cs is the hub; decision 0152).
//
//   he strikes   it goes up over his shoulder, and then across all that is before him, and back again: get behind him, or out of its reach
//   he writes    its nib goes to the floor, and he flies with it, through where somebody stood and round beyond them. The ink lies there for a moment. Then it burns, from its beginning to its end, and nobody goes over it until it is out
//
// Both can come several times in one breath.

namespace Game.Sim;

public sealed partial class Dare
{
    /// <summary>How long the quill is up before the first stroke and before those that follow, by how many parts he is into his second form; when before it he stops turning; how near he comes, and how fast; how long a stroke takes, how far it reaches from his middle, how far round (the cosine of half of it), and what it does.</summary>
    static readonly double[] raisesFor = [0.70, 0.60];
    public const double RaisesAgain = 0.56, StopsTurning = 0.34, RaisesFrom = 35, RaisesPace = 118, ReapsFor = 0.22, ReapReach = 43, ReapRound = -0.26, ReapHarm = 17, ReapPush = 260, ReapSpent = 0.95;
    static readonly int[] reapsIn = [2, 3];

    /// <summary>How long he sets its nib to the floor, and when before he goes he stops looking; how long a stroke is written, how long it lies there, how long the fire runs along it, and how long a place on it burns; how broad it is, and what it does.</summary>
    static readonly double[] dipsFor = [0.62, 0.52];
    public const double DipsAgain = 0.40, StopsReading = 0.28, WritesFor = 0.55, InkDries = 0.55, InkRuns = 0.40, InkBurns = 1.7, InkBroad = 5, InkHarm = 12, InkPush = 70, WriteReach = 12, WriteHarm = 14, WritePush = 220;
    static readonly int[] strokesIn = [2, 3];

    /// <summary>How many places of a stroke are asked whether somebody stands there.</summary>
    const int Along = 28;

    static int Into(DareState st) => Math.Clamp(st.Part - Crowned, 0, 1);

    // ---- he strikes ----

    /// <summary>Which stroke of the quill it is, counted from 0, while he raises it or swings; and how long it is up before that one.</summary>
    public static int SwingOf(DareState st) => Math.Max(0, reapsIn[Into(st)] - st.Again);
    public static double RaisesFor(DareState st) => (SwingOf(st) == 0 ? raisesFor[Into(st)] : RaisesAgain) / Pace(st);

    void Raise(DareState st, double dt)
    {
        double lasts = RaisesFor(st);
        Being quarry = Quarry(st);
        if (st.For < lasts - StopsTurning)
        {
            double dx = quarry.Body.X - st.Him.Body.X, dy = quarry.Body.Y - st.Him.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > 0.5) (st.WayX, st.WayY) = (dx / far, dy / far);
            st.Him.LookTo(st.WayX, st.WayY);
            // Up to them, until he is as near as the quill wants it.
            if (far > RaisesFrom) Towards(st, quarry.Body.X - st.WayX * RaisesFrom, quarry.Body.Y - st.WayY * RaisesFrom, RaisesPace, dt);
            else Hang(st, dt);
        }
        else Hang(st, dt);
        if (st.For < lasts) return;
        st.Landed = false;
        Tell(DareMoment.Reaps, st.Him.Body.X, st.Him.Body.Y);
        Do(st, DareAct.Reaps);
    }

    void Reap(DareState st, double dt)
    {
        Hang(st, dt);
        if (!st.Landed && st.For >= ReapsFor * 0.3)
        {
            double x = st.Him.Body.X, y = st.Him.Body.Y;
            bool met = Meets(s.Player);
            if (s.Company.Fights) met |= Meets(s.Company.With!);
            if (met)
            {
                st.Landed = true;
                Tell(DareMoment.Strikes, s.Player.Body.X, s.Player.Body.Y);
            }

            bool Meets(Being being)
            {
                double dx = being.Body.X - x, dy = being.Body.Y - y, far = Math.Sqrt(dx * dx + dy * dy), reach = ReapReach + being.HurtRadius;
                if (far > reach || far > 6 && (dx * st.WayX + dy * st.WayY) / far < ReapRound) return false;
                if (far < 0.5) (dx, dy, far) = (st.WayX, st.WayY, 1);
                return Lands(st, being, ReapHarm, dx / far * ReapPush, dy / far * ReapPush);
            }
        }
        if (st.For < ReapsFor) return;
        st.Again--;
        if (st.Again > 0 && !WithinReach(st)) st.Again = 0;
        if (st.Again > 0) Do(st, DareAct.Raises);
        else Spends(st, ReapSpent);
    }

    // ---- he writes ----

    void Dip(DareState st, double dt)
    {
        bool first = st.Again == strokesIn[Into(st)];
        double lasts = (first ? dipsFor[Into(st)] : DipsAgain) / Pace(st);
        Being quarry = Quarry(st);
        if (st.For < lasts - StopsReading)
        {
            double dx = quarry.Body.X - st.Him.Body.X, dy = quarry.Body.Y - st.Him.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > 0.5) (st.WayX, st.WayY) = (dx / far, dy / far);
            (st.ToX, st.ToY) = (quarry.Body.X, quarry.Body.Y);
            st.Him.LookTo(st.WayX, st.WayY);
            Circle(st, 70, 80, dt);
        }
        else Hang(st, dt);
        if (st.For < lasts) return;
        st.Strokes.Add(Planned(st));
        st.Side = -st.Side;
        st.Landed = false;
        Tell(DareMoment.Writes, st.Him.Body.X, st.Him.Body.Y);
        Do(st, DareAct.Writes);
    }

    /// <summary>True once he has stopped looking, with the nib on the floor: what he is about to write is seen there as a line of light.</summary>
    public static bool Plans(DareState st) => st.Act == DareAct.Dips && st.For >= (st.Again == strokesIn[Into(st)] ? dipsFor[Into(st)] : DipsAgain) / Pace(st) - StopsReading;

    /// <summary>The stroke he would write from where he is: through where they stood as he stopped looking, and on beyond them, bending to one side, as in somebody's name.</summary>
    public Stroke Planned(DareState st)
    {
        double left = s.Tavern.State!.X * TS, top = s.Tavern.State.Y * TS, x = st.Him.Body.X, y = st.Him.Body.Y, c = 0.62, n = 0.78 * st.Side;
        double wx = st.WayX * c - st.WayY * n, wy = st.WayX * n + st.WayY * c;
        double ex = Math.Clamp(st.ToX + wx * 84, left + West, left + East), ey = Math.Clamp(st.ToY + wy * 72, top + North, top + South);
        return new Stroke { FromX = x, FromY = y, BendX = 2 * st.ToX - (x + ex) / 2, BendY = 2 * st.ToY - (y + ey) / 2, ToX = ex, ToY = ey };
    }

    void Write(DareState st)
    {
        Stroke stroke = st.Strokes[^1];
        double u = Math.Min(1, st.For / WritesFor), before = Math.Max(0, u - 0.05);
        (double x, double y) = stroke.At(u);
        (double bx, double by) = stroke.At(before);
        double left = s.Tavern.State!.X * TS, top = s.Tavern.State.Y * TS, dx = x - bx, dy = y - by, far = Math.Sqrt(dx * dx + dy * dy);
        if (far > 0.01) (st.WayX, st.WayY) = (dx / far, dy / far);
        (st.Him.Body.X, st.Him.Body.Y) = (Math.Clamp(x, left + West - 8, left + East + 8), Math.Clamp(y, top + North - 8, top + South + 4));
        st.Him.LookTo(st.WayX, st.WayY);
        if (!st.Landed && Harm(st, st.Him.Body.X, st.Him.Body.Y, WriteReach, WriteHarm, st.WayX * WritePush, st.WayY * WritePush))
        {
            st.Landed = true;
            Tell(DareMoment.Strikes, st.Him.Body.X, st.Him.Body.Y);
        }
        if (u < 1) return;
        st.Again--;
        (st.Him.Body.VX, st.Him.Body.VY) = (st.WayX * 50, st.WayY * 50);
        if (st.Again > 0 && WithinReach(st)) Do(st, DareAct.Dips);
        else Rested(st, 0.7);
    }

    // What is written lies there, burns, and is gone.
    void Burn(DareState st, double dt)
    {
        for (int k = st.Strokes.Count - 1; k >= 0; k--)
        {
            Stroke stroke = st.Strokes[k];
            // The one he is at has as much of it as he has flown.
            bool writes = st.Act == DareAct.Writes && k == st.Strokes.Count - 1;
            double before = stroke.For;
            stroke.For = writes ? Math.Min(st.For, WritesFor) : stroke.For + dt;
            if (stroke.Out)
            {
                st.Strokes.RemoveAt(k);
                continue;
            }
            const double begins = WritesFor + InkDries;
            if (stroke.For < begins) continue;
            if (before < begins) Tell(DareMoment.Burns, stroke.FromX, stroke.FromY);
            // The nearest place of it that burns, for whoever is about.
            Scorch(s.Player);
            if (s.Company.Fights) Scorch(s.Company.With!);

            void Scorch(Being being)
            {
                double least = InkBroad + being.HurtRadius * 0.6, bx = 0, by = 0;
                bool on = false;
                for (int n = 0; n <= Along; n++)
                {
                    double u = (double)n / Along;
                    if (!stroke.Burns(u)) continue;
                    (double x, double y) = stroke.At(u);
                    double dx = being.Body.X - x, dy = being.Body.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
                    if (far < least) (least, bx, by, on) = (far, dx, dy, true);
                }
                if (!on) return;
                double length = Math.Max(0.5, Math.Sqrt(bx * bx + by * by));
                Lands(st, being, InkHarm, bx / length * InkPush, by / length * InkPush);
            }
        }
    }
}
