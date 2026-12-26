// What the Stranger does with his wings and his feathers (Dare.cs is the hub; decision 0149). In each part of the fight his tricks come in a row that is always the same, so that it can be learned; each is told by how he holds his wings, and each leaves him open for a moment afterwards.
//
//   sweep    he draws his wings back, looks at whom he is after, and goes through where they stood when he stopped looking. Then there is nothing in his wings for half a second. From the second part on he turns and does it again at once.
//   throw    he glides back and lets go of a fan of feathers. They stand in the floor, tremble, and fly home to him the shortest way. Until then he does nothing at all, and right under him is where they all meet.
//   ring     the same, all round, in the last part
//   beat     whoever stands under him too long is blown away, and their arrows with them; and feathers follow at once
//
// The others have files of their own: Dare.Lines.cs, Dare.Shadow.cs, Dare.Whirl.cs, Dare.Ink.cs, Dare.Sky.cs, Dare.Three.cs.
//
// What each does to whoever it meets was doubled in both his forms at the owner's asking ("increase damage of all attacks in both phases by 100%", 25 December 2026; decision 0153).

namespace Game.Sim;

public sealed partial class Dare
{
    // What he may do next.
    enum Trick : byte { Sweep, Throw, Ring, Beat, Line, Shadow, Whirl, Write, Rain, Three }

    static readonly Trick[][] rows =
    [
        [Trick.Throw, Trick.Sweep, Trick.Sweep, Trick.Throw, Trick.Beat, Trick.Sweep],
        [Trick.Sweep, Trick.Throw, Trick.Line, Trick.Sweep, Trick.Beat, Trick.Sweep, Trick.Throw],
        [Trick.Ring, Trick.Sweep, Trick.Shadow, Trick.Throw, Trick.Line, Trick.Sweep, Trick.Ring, Trick.Beat],
        [Trick.Whirl, Trick.Write, Trick.Shadow, Trick.Whirl, Trick.Line, Trick.Ring, Trick.Write, Trick.Sweep],
        [Trick.Three, Trick.Write, Trick.Whirl, Trick.Rain, Trick.Shadow, Trick.Whirl, Trick.Line, Trick.Three, Trick.Ring],
    ];

    /// <summary>How many sweeps come in one breath, by the part; how long he draws back for the first and for those that follow; when before it he stops looking; how long it takes, how far it carries at the least and at the most; and how long there is nothing in his wings afterwards.</summary>
    static readonly int[] sweepsIn = [1, 2, 3, 3, 3];
    static readonly double[] drawsFor = [0.72, 0.62, 0.55, 0.55, 0.52], spentFor = [0.85, 0.75, 0.70, 0.75, 0.70];
    public const double DrawsAgain = 0.54, SpentAgain = 0.20, StopsLooking = 0.34, SweepsFor = 0.30, SweepsLeast = 54, SweepsMost = 108, SweepReach = 14.5, SweepHarm = 30, SweepPush = 250;

    /// <summary>How many feathers there are in a fan, by the part, and in a ring; how far apart they fly, in turns; how fast, and how far; how long they stand, and tremble at the end of it; how fast they come home; and what one does.</summary>
    static readonly int[] fan = [5, 7, 7, 9, 9];
    public const int InRing = 12;
    public const double FanApart = 23.0 / 360, QuillPace = 178, QuillFar = 128, QuillStands = 1.55, QuillTrembles = 0.5, QuillHome = 330, QuillHarm = 20, QuillPush = 90, QuillReach = 4;

    /// <summary>How long he aims, and hangs there with his wings thrown forward; and how far off he keeps to throw.</summary>
    public const double AimsFor = 0.75, LoosesFor = 0.38, ThrowsFrom = 86;

    /// <summary>How near is too near, and for how long; how long his wings are up before they beat; how far that is felt, and how hard; and for how long he is still with it.</summary>
    public const double TooNear = 36, NearFor = 1.5, GathersFor = 0.5, BeatsFor = 0.45, BeatReach = 96, BeatPush = 520;

    /// <summary>How far off he keeps while he hovers, how fast he goes about it, and for how long he does, by the part.</summary>
    public const double KeepsOff = 60, HoverPace = 92;
    static readonly double[] restsFor = [1.15, 0.85, 0.65, 0.70, 0.50];

    /// <summary>How much quicker he is for each time he has been beaten, at the most half as quick again.</summary>
    static double Pace(DareState st) => Math.Min(1.5, 1 + 0.08 * st.Times);

    // ---- in the air ----

    // He goes towards a place, so fast at the most, easing into it.
    static void Towards(DareState st, double x, double y, double fast, double dt)
    {
        ref Body b = ref st.Him.Body;
        double dx = (x - b.X) * 3.2, dy = (y - b.Y) * 3.2, far = Math.Sqrt(dx * dx + dy * dy), keep = Engine.StableMath.Exp(-5.5 * dt);
        if (far > fast) (dx, dy) = (dx / far * fast, dy / far * fast);
        (b.VX, b.VY) = (dx + (b.VX - dx) * keep, dy + (b.VY - dy) * keep);
    }

    static void Hang(DareState st, double dt)
    {
        double keep = Engine.StableMath.Exp(-7 * dt);
        (st.Him.Body.VX, st.Him.Body.VY) = (st.Him.Body.VX * keep, st.Him.Body.VY * keep);
    }

    // He moves as he is moving, and never out of the hall: he is over the tables, and nothing there is in his way.
    void Fly(DareState st, double dt)
    {
        if (s.Tavern.State is not { } tavern || st.Act is DareAct.Stares or DareAct.Rises or DareAct.Sweeps or DareAct.Flocks or DareAct.Falls or DareAct.Leaves or DareAct.Writes or DareAct.Splits or DareAct.Rains) return;
        ref Body b = ref st.Him.Body;
        double left = tavern.X * TS, top = tavern.Y * TS;
        (b.X, b.Y) = (Math.Clamp(b.X + b.VX * dt, left + West, left + East), Math.Clamp(b.Y + b.VY * dt, top + North, top + South));
    }

    // Before them, on the side he is on, and slowly round them.
    void Circle(DareState st, double off, double fast, double dt)
    {
        Being quarry = Quarry(st);
        double dx = st.Him.Body.X - quarry.Body.X, dy = st.Him.Body.Y - quarry.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1) (dx, dy, far) = (0, -1, 1);
        (dx, dy) = (dx / far, dy / far);
        // Rather on the side of them where the middle of the hall is: so neither of them ends up with their back to a wall.
        double mx = s.Tavern.State!.X * TS + 500 - quarry.Body.X, my = s.Tavern.State.Y * TS + 238 - quarry.Body.Y, off2 = Math.Sqrt(mx * mx + my * my);
        if (off2 > 24)
        {
            (dx, dy) = (dx + 0.75 * mx / off2, dy + 0.75 * my / off2);
            double length = Math.Max(0.2, Math.Sqrt(dx * dx + dy * dy));
            (dx, dy) = (dx / length, dy / length);
        }
        Towards(st, quarry.Body.X + dx * off - dy * st.Side * 30, quarry.Body.Y + dy * off * 0.8 + dx * st.Side * 30, fast, dt);
        st.Him.LookTo(quarry.Body.X - st.Him.Body.X, quarry.Body.Y - st.Him.Body.Y);
    }

    void Hover(DareState st, double dt)
    {
        Circle(st, KeepsOff, HoverPace, dt);
        // For how long somebody has been right under him.
        Being quarry = Quarry(st);
        double dx = st.Him.Body.X - quarry.Body.X, dy = st.Him.Body.Y - quarry.Body.Y;
        st.Near = dx * dx + dy * dy < TooNear * TooNear ? st.Near + dt : Math.Max(0, st.Near - dt);
        if (st.Near > NearFor) Begin(st, Trick.Beat);
        else if (st.For >= st.Rest / Pace(st)) Begin(st, rows[st.Part][st.Turn++ % rows[st.Part].Length]);
    }

    void Begin(DareState st, Trick trick)
    {
        // Where his wings do not reach (behind the bar, in a doorway) his feathers do.
        // And in his second form he goes up, and what comes down comes down behind the bar as well.
        if (trick is Trick.Sweep or Trick.Whirl or Trick.Write or Trick.Shadow or Trick.Three && !WithinReach(st)) trick = st.Part >= Crowned && st.Turn % 2 == 0 ? Trick.Rain : Trick.Throw;
        st.Near = 0;
        switch (trick)
        {
            case Trick.Sweep:
                st.Again = sweepsIn[st.Part];
                Do(st, DareAct.Draws);
                break;
            case Trick.Beat:
                Do(st, DareAct.Gathers);
                break;
            case Trick.Line:
                st.Again = st.Part < Crowned ? 1 : 2;
                Do(st, DareAct.Calls);
                break;
            case Trick.Shadow:
                st.Again = st.Part == Parts - 1 ? 2 : 1;
                Tell(DareMoment.Sinks, st.Him.Body.X, st.Him.Body.Y);
                Do(st, DareAct.Sinks);
                break;
            case Trick.Whirl:
                Tell(DareMoment.Winds, st.Him.Body.X, st.Him.Body.Y);
                Do(st, DareAct.Winds);
                break;
            case Trick.Write:
                st.Again = strokesIn[Into(st)];
                Do(st, DareAct.Dips);
                break;
            case Trick.Rain:
                (st.Again, st.Storm) = (Showers, false);
                Tell(DareMoment.Soars, st.Him.Body.X, st.Him.Body.Y);
                Do(st, DareAct.Soars);
                break;
            case Trick.Three:
                Split(st);
                break;
            default:
                // How many are to come tells the one from the other: none in one breath, but all round.
                st.Again = trick == Trick.Ring ? -1 : 0;
                Do(st, DareAct.Aims);
                break;
        }
    }

    bool WithinReach(DareState st)
    {
        Being quarry = Quarry(st);
        double left = s.Tavern.State!.X * TS, top = s.Tavern.State.Y * TS, x = quarry.Body.X, y = quarry.Body.Y;
        return x > left + West - 14 && x < left + East + 14 && y > top + North - 14 && y < top + South + 14;
    }

    // Back to hovering, for as long as he does in this part.
    static void Rested(DareState st, double much = 1)
    {
        st.Rest = restsFor[st.Part] * much;
        st.Side = -st.Side;
        Do(st, DareAct.Hovers);
    }

    // ---- the sweep ----

    void Draw(DareState st, double dt)
    {
        bool first = st.Again == sweepsIn[st.Part];
        double lasts = (first ? drawsFor[st.Part] : DrawsAgain) / Pace(st);
        if (st.For < lasts - StopsLooking)
        {
            // He looks at them, and keeps so far off that he can go through them.
            Being quarry = Quarry(st);
            double dx = quarry.Body.X - st.Him.Body.X, dy = quarry.Body.Y - st.Him.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > 0.5) (st.WayX, st.WayY) = (dx / far, dy / far);
            st.Him.LookTo(st.WayX, st.WayY);
            Circle(st, 64, 60, dt);
        }
        else Hang(st, dt);
        if (st.For < lasts) return;
        Being them = Quarry(st);
        double left = s.Tavern.State!.X * TS, top = s.Tavern.State.Y * TS, off = Math.Sqrt((them.Body.X - st.Him.Body.X) * (them.Body.X - st.Him.Body.X) + (them.Body.Y - st.Him.Body.Y) * (them.Body.Y - st.Him.Body.Y)), goes = Math.Clamp(off + 26, SweepsLeast, SweepsMost);
        (st.FromX, st.FromY) = (st.Him.Body.X, st.Him.Body.Y);
        (st.ToX, st.ToY) = (Math.Clamp(st.FromX + st.WayX * goes, left + West, left + East), Math.Clamp(st.FromY + st.WayY * goes, top + North, top + South));
        st.Landed = false;
        Tell(DareMoment.Sweeps, st.FromX, st.FromY);
        Do(st, DareAct.Sweeps);
    }

    void Sweep(DareState st)
    {
        double u = Math.Min(1, st.For / SweepsFor), eased = 1 - (1 - u) * (1 - u);
        (st.Him.Body.X, st.Him.Body.Y) = (st.FromX + (st.ToX - st.FromX) * eased, st.FromY + (st.ToY - st.FromY) * eased);
        if (!st.Landed && Harm(st, st.Him.Body.X + st.WayX * 8, st.Him.Body.Y + st.WayY * 6, SweepReach, SweepHarm, st.WayX * SweepPush, st.WayY * SweepPush))
        {
            st.Landed = true;
            Tell(DareMoment.Strikes, st.Him.Body.X, st.Him.Body.Y);
        }
        if (u < 1) return;
        st.Again--;
        (st.Him.Body.VX, st.Him.Body.VY) = (st.WayX * 40, st.WayY * 40);
        Spends(st, st.Again > 0 ? SpentAgain : spentFor[st.Part]);
    }

    // There is nothing left in his wings, for so long.
    static void Spends(DareState st, double lasts)
    {
        st.Rest = lasts;
        Do(st, DareAct.Spent);
    }

    void Rests(DareState st, double dt)
    {
        Hang(st, dt);
        if (st.Again > 0 && !WithinReach(st)) st.Again = 0;
        if (st.For < st.Rest / Pace(st)) return;
        if (st.Again > 0) Do(st, DareAct.Draws);
        else Rested(st);
    }

    // ---- the feathers ----

    void Aim(DareState st, double dt)
    {
        double lasts = AimsFor / Pace(st);
        Being quarry = Quarry(st);
        if (st.For < lasts - 0.14)
        {
            double dx = quarry.Body.X - st.Him.Body.X, dy = quarry.Body.Y - st.Him.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > 0.5) (st.WayX, st.WayY) = (dx / far, dy / far);
            Circle(st, ThrowsFrom, 130, dt);
        }
        else Hang(st, dt);
        if (st.For < lasts) return;
        bool ring = st.Again < 0;
        int many = ring ? InRing : fan[st.Part];
        double x = st.Him.Body.X, y = st.Him.Body.Y;
        for (int k = 0; k < many; k++)
        {
            // In a fan the middle one goes where they stand; all round they stand between two.
            double turn = 2 * Math.PI * (ring ? (k + 0.5) / InRing : (k - (many - 1) / 2.0) * FanApart), c = Engine.StableMath.Cos(turn), n = Engine.StableMath.Sin(turn), wx = st.WayX * c - st.WayY * n, wy = st.WayX * n + st.WayY * c;
            st.Quills.Add(new Quill { X = x + wx * 8, Y = y + wy * 6, PreviousX = x, PreviousY = y, WayX = wx, WayY = wy, Left = QuillFar + 9 * (k * 5 % 4) });
        }
        Tell(DareMoment.Looses, x, y);
        Do(st, DareAct.Looses);
    }

    void Loose(DareState st, double dt)
    {
        Hang(st, dt);
        if (st.For < LoosesFor) return;
        // From the third part on he does not wait for them.
        if (st.Part >= 2) Rested(st, 0.7);
        else Do(st, DareAct.Waits);
    }

    // Until the last of them is home he does nothing but hang there.
    void Await(DareState st, double dt)
    {
        Circle(st, KeepsOff, 46, dt);
        if (st.Quills.Count == 0) Rested(st, 0.6);
    }

    void Quills(DareState st, double dt)
    {
        if (st.Quills.Count == 0 || s.Tavern.State is not { } tavern) return;
        double left = tavern.X * TS, top = tavern.Y * TS;
        bool called = false;
        for (int k = st.Quills.Count - 1; k >= 0; k--)
        {
            Quill q = st.Quills[k];
            (q.PreviousX, q.PreviousY) = (q.X, q.Y);
            q.For += dt;
            switch (q.Act)
            {
                case QuillAct.Flies:
                    double step = Math.Min(q.Left, (q.Flung ? FlungPace : QuillPace) * dt);
                    (q.X, q.Y, q.Left) = (q.X + q.WayX * step, q.Y + q.WayY * step, q.Left - step);
                    if (!q.Landed) q.Landed = Harm(st, q.X, q.Y, QuillReach, QuillHarm, q.WayX * QuillPush, q.WayY * QuillPush);
                    // One that would go into a wall stands before it.
                    bool out_ = q.X < left + West - 16 || q.X > left + East + 16 || q.Y < top + North - 20 || q.Y > top + South + 10;
                    if (q.Left > 0 && !out_) break;
                    // One out of the whirlwind is spent there.
                    if (q.Flung)
                    {
                        st.Quills.RemoveAt(k);
                        break;
                    }
                    (q.Act, q.For) = (QuillAct.Stands, 0);
                    Tell(DareMoment.Stands, q.X, q.Y, 0.5);
                    break;
                case QuillAct.Stands:
                    if (q.For < QuillStands) break;
                    (q.Act, q.For, q.Landed) = (QuillAct.Comes, 0, false);
                    called = true;
                    break;
                default:
                    double dx = st.Him.Body.X - q.X, dy = st.Him.Body.Y - q.Y, far = Math.Sqrt(dx * dx + dy * dy), goes = Math.Min(QuillHome, 70 + 620 * q.For) * dt;
                    if (far <= goes + 5)
                    {
                        Tell(DareMoment.Home, st.Him.Body.X, st.Him.Body.Y);
                        st.Quills.RemoveAt(k);
                        break;
                    }
                    (q.WayX, q.WayY) = (dx / far, dy / far);
                    (q.X, q.Y) = (q.X + q.WayX * goes, q.Y + q.WayY * goes);
                    if (!q.Landed) q.Landed = Harm(st, q.X, q.Y, QuillReach, QuillHarm, q.WayX * QuillPush, q.WayY * QuillPush);
                    break;
            }
        }
        if (called) Tell(DareMoment.Calls, st.Him.Body.X, st.Him.Body.Y);
    }

    // ---- the beat ----

    void Gather(DareState st, double dt)
    {
        Hang(st, dt);
        Being quarry = Quarry(st);
        st.Him.LookTo(quarry.Body.X - st.Him.Body.X, quarry.Body.Y - st.Him.Body.Y);
        if (st.For < GathersFor / Pace(st)) return;
        double x = st.Him.Body.X, y = st.Him.Body.Y;
        Blast(x, y, BeatReach, BeatPush);
        Tell(DareMoment.Beats, x, y);
        Do(st, DareAct.Beats);
    }

    void Beat(DareState st, double dt)
    {
        Hang(st, dt);
        if (st.For < BeatsFor) return;
        // And feathers after them.
        st.Again = 0;
        Do(st, DareAct.Aims);
    }
}
