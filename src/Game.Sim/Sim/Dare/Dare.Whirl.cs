// The Stranger is a whirlwind (Dare.cs is the hub; decision 0153; the owner, 25 December 2026: "please remove the big white feather from the boss in last phase - and it's slash attack - replace this with another"). He folds his four wings about himself and begins to turn, slowly and then faster. Then he flings them open, and is a whirlwind of feathers, with
// whatever in the hall was loose going round in it. It comes after somebody and draws them in, and feathers fly out of it in arms that go round: walk away from it, and between two of the arms. Nothing strikes him in there, and arrows are blown back. When it lets go of him he does not know which way is up; that is when to strike.

using Engine;

namespace Game.Sim;

public sealed partial class Dare
{
    /// <summary>How long he winds himself up, and how long he whirls, by how many parts he is into his second form; how near he comes first, and how fast; how long it is before he goes as fast as he can; how far it is felt from his middle, what it does and how far it throws; and how fast it goes after somebody.</summary>
    static readonly double[] windsFor = [0.95, 0.82], whirlsFor = [2.7, 3.3];
    public const double WindsFrom = 62, WindsPace = 90, WhirlSwings = 0.5, WhirlReach = 26, WhirlHarm = 34, WhirlPush = 300, WhirlPace = 38;

    /// <summary>From how far off the wind of it draws, and how fast right beside it, in art pixels a second; and how much of that goes round with it rather than in.</summary>
    public const double WindFar = 120, WindDraws = 26, WindRound = 0.45;

    /// <summary>In how many arms feathers fly out of it; when the first go, and how long from one of an arm to the next; how far round the arms go in a second, in turns; how fast a feather goes, and how far.</summary>
    static readonly int[] armsOf = [2, 3];
    public const double FlingsFrom = 0.35, FlingsEvery = 0.27, ArmsTurn = 0.30, FlungPace = 112, FlungFar = 156;

    /// <summary>How long he is giddy when it is over; and how often it is heard.</summary>
    public const double ReelsFor = 1.5, WhirlHeard = 0.72;

    /// <summary>How long he winds himself up before this one, and how long it lasts.</summary>
    public static double WindsFor(DareState st) => windsFor[Into(st)] / Pace(st);
    public static double WhirlsFor(DareState st) => whirlsFor[Into(st)];

    void WindUp(DareState st, double dt)
    {
        Being quarry = Quarry(st);
        double dx = quarry.Body.X - st.Him.Body.X, dy = quarry.Body.Y - st.Him.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far > 0.5) (st.WayX, st.WayY) = (dx / far, dy / far);
        if (far > WindsFrom) Towards(st, quarry.Body.X - st.WayX * WindsFrom, quarry.Body.Y - st.WayY * WindsFrom, WindsPace, dt);
        else Hang(st, dt);
        if (st.For < WindsFor(st)) return;
        // Now this way round, now that.
        st.Side = -st.Side;
        st.Landed = false;
        Tell(DareMoment.Whirls, st.Him.Body.X, st.Him.Body.Y);
        Do(st, DareAct.Whirls);
    }

    void Whirl(DareState st, double dt)
    {
        Being quarry = Quarry(st);
        // Once it has met somebody it goes back to the middle of the hall, and leaves them where it has thrown them.
        (double gx, double gy) = st.Landed ? (s.Tavern.State!.X * TS + 496, s.Tavern.State.Y * TS + 236) : (quarry.Body.X, quarry.Body.Y);
        Towards(st, gx, gy, WhirlPace * Math.Min(1, st.For / WhirlSwings), dt);
        double x = st.Him.Body.X, y = st.Him.Body.Y;
        bool met = s.Player.Alive && Blows(s.Player);
        if (s.Company.Fights) met |= Blows(s.Company.With!);
        if (met)
        {
            st.Landed = true;
            Tell(DareMoment.Strikes, x, y);
        }
        s.Flight.BlowBack(x, y, WhirlReach + 16);
        // Its arms: a feather out of each, the arms a little further round every time. The first go to either side of whoever it is after.
        int before = (int)Math.Floor((st.For - dt - FlingsFrom) / FlingsEvery), now = (int)Math.Floor((st.For - FlingsFrom) / FlingsEvery), arms = armsOf[Into(st)];
        if (now > before && now >= 0)
            for (int k = 0; k < arms; k++)
            {
                double turn = 2 * Math.PI * (st.Side * ArmsTurn * FlingsEvery * now + (k + 0.5) / arms), c = StableMath.Cos(turn), n = StableMath.Sin(turn), wx = st.WayX * c - st.WayY * n, wy = st.WayX * n + st.WayY * c;
                st.Quills.Add(new Quill { X = x + wx * 14, Y = y + wy * 11, PreviousX = x + wx * 10, PreviousY = y + wy * 8, WayX = wx, WayY = wy, Left = FlungFar, Flung = true });
            }
        if (Math.Floor(st.For / WhirlHeard) > Math.Floor((st.For - dt) / WhirlHeard)) Tell(DareMoment.Whirls, x, y);
        if (st.For < WhirlsFor(st)) return;
        Tell(DareMoment.Reels, x, y);
        Do(st, DareAct.Reels);

        // Whoever is in it is struck and thrown out; whoever is near is drawn in, and round.
        bool Blows(Being being)
        {
            double dx = x - being.Body.X, dy = y - being.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far >= WindFar) return false;
            if (far < 0.5) (dx, dy, far) = (0, -1, 1);
            (dx, dy) = (dx / far, dy / far);
            if (far <= WhirlReach + being.HurtRadius) return Lands(st, being, WhirlHarm, -dx * WhirlPush, -dy * WhirlPush);
            if (st.Landed) return false;
            double draws = WindDraws * (1 - far / WindFar) * Math.Min(1, st.For / WhirlSwings) * dt, round = WindRound * st.Side;
            being.Body.Move(s.World, (dx + dy * round) * draws, (dy - dx * round) * draws);
            return false;
        }
    }

    // There is nothing left in his wings, and the hall goes round.
    void Reel(DareState st, double dt)
    {
        Hang(st, dt);
        st.Him.Face(Heading.South);
        if (st.For >= ReelsFor / Pace(st)) Rested(st, 0.7);
    }
}
