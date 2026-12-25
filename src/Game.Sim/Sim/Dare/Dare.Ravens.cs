// The Stranger as ravens (Dare.cs is the hub; decision 0149). Each time a third of him is gone his wings close about him, and what comes out from between them is a flock. It goes round the hall, and now one and now another hangs in the air for a moment, looks at somebody, and dives at where they stand. Any blow sends
// one of them to feathers. One of them has his eyes: it never dives, it keeps to the side of the room where the player is not, and it is a little larger; and from the second time on it shuts its eyes now and then. Struck, all of them tumble together to where it was, and he sits on the floor, open to anything for a while.
// Whoever does not find it before they tire finds him as he was, and with a handful of feathers ready.

using Engine;

namespace Game.Sim;

public sealed partial class Dare
{
    /// <summary>How long his wings take to close; how many ravens there are, by how many times he has come apart; for how long they stay ravens; and how long they take to come together.</summary>
    public const double FoldsFor = 0.7, FlocksFor = 15, FallsFor = 0.42, MendsFor = 0.7;
    static readonly int[] flock = [9, 13];

    /// <summary>How far round the middle of the hall they go, across and down; how long a round takes; and how fast one can fly.</summary>
    public const double RingWide = 122, RingHigh = 60, RoundTakes = 7.5, RavenPace = 175;

    /// <summary>How long from one dive to the next, by how many times he has come apart; how long one looks before it dives, how fast it comes and for how long; and what it does.</summary>
    static readonly double[] divesEvery = [1.25, 0.95];
    public const double TurnsFor = 0.55, DivePace = 265, DivesFor = 0.72, DiveReach = 6, DiveHarm = 18, DivePush = 130;

    /// <summary>How near something must come to strike a raven, and the one with his eyes; and for how long none of them can be struck as they burst out of him.</summary>
    public const double RavenHurt = 10, EyesHurt = 13, SafeAtFirst = 1.3;

    /// <summary>How often the one with his eyes shuts them from the second time on, and for how long, in seconds.</summary>
    public const double ShutsEvery = 2.6, ShutsFor = 0.9;

    /// <summary>True while the eyes of the one that has them can be seen.</summary>
    public static bool EyesShown(DareState st) => st.Part < 2 || st.For % ShutsEvery >= ShutsFor;

    // His wings about him, in the middle of whatever he was at.
    void Fold(DareState st, double dt)
    {
        if (st.For <= dt + 1e-9)
        {
            st.Quills.Clear();
            st.Ravens.Clear();
        }
        Hang(st, dt);
        st.Him.Face(Heading.South);
        if (st.For < FoldsFor) return;
        double x = st.Him.Body.X, y = st.Him.Body.Y;
        int many = flock[Math.Min(st.Part, flock.Length - 1)];
        st.Part++;
        st.Turn = 0;
        // Which of them is him, nobody can tell from where it is.
        int him = s.Tavern.State!.Chance.Below(many);
        for (int k = 0; k < many; k++)
        {
            double turn = 2 * Math.PI * k / many;
            var raven = new Raven
            {
                Id = -10 - k, Number = k, Eyes = k == him, Side = Side.Wild, Health = 1, MaxHealth = 1, HurtRadius = k == him ? EyesHurt : RavenHurt, SafeFor = SafeAtFirst,
                Body = new Body { X = x, Y = y - 14, VX = 230 * StableMath.Cos(turn), VY = 170 * StableMath.Sin(turn), HalfW = 3, HalfH = 3 },
            };
            raven.StandAt(raven.Body.X, raven.Body.Y);
            st.Ravens.Add(raven);
        }
        st.Dives = 1.6;
        Tell(DareMoment.Bursts, x, y);
        Do(st, DareAct.Flocks);
    }

    void Flock(DareState st)
    {
        const double dt = GameSession.Tick;
        TavernState tavern = s.Tavern.State!;
        Player player = s.Player;
        // Round the middle of the hall, and a little to where the player is.
        double cx = tavern.X * TS + 496 + 0.3 * (player.Body.X - tavern.X * TS - 496), cy = tavern.Y * TS + 224 + 0.3 * (player.Body.Y - tavern.Y * TS - 224), round = st.For / RoundTakes * (st.Part % 2 == 0 ? -1 : 1);
        Raven? found = null;
        for (int k = st.Ravens.Count - 1; k >= 0; k--)
        {
            Raven r = st.Ravens[k];
            if (!r.Alive)
            {
                if (r.Eyes) found = r;
                else
                {
                    Tell(DareMoment.Scatters, r.Body.X, r.Body.Y);
                    st.Ravens.RemoveAt(k);
                }
                continue;
            }
            r.For += dt;
            switch (r.Act)
            {
                case RavenAct.Turns:
                    Eases(r, 0, 0, 9);
                    Being at = s.Company.Drawn(r.Body.X, r.Body.Y);
                    if (r.For < TurnsFor - 0.12)
                    {
                        double dx = at.Body.X - r.Body.X, dy = at.Body.Y - 4 - r.Body.Y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
                        (r.WayX, r.WayY) = (dx / far, dy / far);
                    }
                    if (r.For >= TurnsFor) (r.Act, r.For, r.Landed) = (RavenAct.Dives, 0, false);
                    break;
                case RavenAct.Dives:
                    (r.Body.VX, r.Body.VY) = (r.WayX * DivePace, r.WayY * DivePace);
                    if (!r.Landed) r.Landed = Harm(st, r.Body.X, r.Body.Y + 4, DiveReach, DiveHarm, r.WayX * DivePush, r.WayY * DivePush);
                    if (r.For >= DivesFor) (r.Act, r.For) = (RavenAct.Climbs, 0);
                    break;
                default:
                    // Its place in the round; the one with his eyes has the place across from the player.
                    double turn = 2 * Math.PI * ((double)r.Number / flock[Math.Min(st.Part - 1, flock.Length - 1)] + round), wide = RingWide * (0.86 + 0.07 * (r.Number * 5 % 4)), high = RingHigh * (0.8 + 0.12 * (r.Number * 3 % 4));
                    double wx = cx + wide * StableMath.Cos(turn), wy = cy + high * StableMath.Sin(turn);
                    if (r.Eyes)
                    {
                        double ax = cx - player.Body.X, ay = (cy - player.Body.Y) * 1.6, off = Math.Sqrt(ax * ax + ay * ay), sways = 0.7 * StableMath.Sin(st.For * 1.1);
                        (ax, ay) = off < 8 ? (StableMath.Cos(turn), StableMath.Sin(turn)) : (ax / off, ay / off);
                        double c = StableMath.Cos(sways), n = StableMath.Sin(sways);
                        (wx, wy) = (cx + RingWide * 0.96 * (ax * c - ay * n), cy + RingHigh * 1.05 * (ax * n + ay * c));
                    }
                    double tx = (wx - r.Body.X) * 3.4, ty = (wy - r.Body.Y) * 3.4, fast = Math.Sqrt(tx * tx + ty * ty), most = r.Eyes ? 118 : RavenPace;
                    if (fast > most) (tx, ty) = (tx / fast * most, ty / fast * most);
                    Eases(r, tx, ty, 4.2);
                    if (r.Act == RavenAct.Climbs && r.For > 0.8) (r.Act, r.For) = (RavenAct.Rounds, 0);
                    break;
            }
            (r.Body.X, r.Body.Y) = (Math.Clamp(r.Body.X + r.Body.VX * dt, tavern.X * TS + West - 14, tavern.X * TS + East + 14), Math.Clamp(r.Body.Y + r.Body.VY * dt, tavern.Y * TS + North - 42, tavern.Y * TS + South + 6));
        }
        if (found != null)
        {
            Tell(DareMoment.Found, found.Body.X, found.Body.Y);
            double left = tavern.X * TS, top = tavern.Y * TS;
            (st.ToX, st.ToY) = (Math.Clamp(found.Body.X, left + West, left + East), Math.Clamp(found.Body.Y + 10, top + North, top + South));
            foreach (Raven r in st.Ravens) (r.Health, r.WayX, r.WayY) = (1, r.Body.X, r.Body.Y);
            Do(st, DareAct.Falls);
            return;
        }
        // One after the other they look, and dive.
        st.Dives -= dt * Pace(st);
        if (st.Dives <= 0)
        {
            Raven? next = null;
            int n = 0;
            foreach (Raven r in st.Ravens)
                if (!r.Eyes && r.Act == RavenAct.Rounds && tavern.Chance.Below(++n) == 0) next = r;
            if (next != null)
            {
                (next.Act, next.For) = (RavenAct.Turns, 0);
                Tell(DareMoment.Caws, next.Body.X, next.Body.Y, 0.7);
            }
            st.Dives = divesEvery[Math.Min(st.Part - 1, divesEvery.Length - 1)];
        }
        if (st.For < FlocksFor) return;
        // They tire of it, and he is as he was.
        foreach (Raven r in st.Ravens)
        {
            (r.WayX, r.WayY) = (r.Body.X, r.Body.Y);
            if (r.Eyes) (st.ToX, st.ToY) = (Math.Clamp(r.Body.X, tavern.X * TS + West, tavern.X * TS + East), Math.Clamp(r.Body.Y + 10, tavern.Y * TS + North, tavern.Y * TS + South));
        }
        Tell(DareMoment.Joins, st.ToX, st.ToY);
        Do(st, DareAct.Mends);

        static void Eases(Raven r, double vx, double vy, double drag)
        {
            double keep = StableMath.Exp(-drag * dt);
            (r.Body.VX, r.Body.VY) = (vx + (r.Body.VX - vx) * keep, vy + (r.Body.VY - vy) * keep);
        }
    }

    // All of them to one place: from where each was (its Way, while it falls), so far of the way there.
    static void Together(DareState st, double u)
    {
        foreach (Raven r in st.Ravens) (r.Body.X, r.Body.Y) = (r.WayX + (st.ToX - r.WayX) * u * u, r.WayY + (st.ToY - 12 - r.WayY) * u * u);
        (st.Him.Body.X, st.Him.Body.Y) = (st.ToX, st.ToY);
    }

    void Fall(DareState st)
    {
        Together(st, Math.Min(1, st.For / FallsFor));
        if (st.For < FallsFor) return;
        Whole(st);
        Tell(DareMoment.Drops, st.ToX, st.ToY);
        Do(st, DareAct.Dazed);
    }

    // He is one again, where they met, with what is left of him for this part.
    static void Whole(DareState st)
    {
        st.Ravens.Clear();
        st.Him.StandAt(st.ToX, st.ToY);
        st.Him.Face(Heading.South);
        (st.Him.Line, st.Him.SafeFor) = (LeftAfter(st.Part), 0);
    }

    // He sits on the floor with his wings anyhow, until he knows again where he is.
    void Daze(DareState st)
    {
        if (st.For < dazedFor[Math.Min(st.Part - 1, dazedFor.Length - 1)]) return;
        Tell(DareMoment.Wakes, st.Him.Body.X, st.Him.Body.Y);
        Rested(st, 1.2);
    }

    // Nobody has found him: he is there again, and throws at once.
    void Mend(DareState st, double dt)
    {
        Together(st, Math.Min(1, st.For / MendsFor));
        if (st.For < MendsFor) return;
        Whole(st);
        st.Again = -1;
        Do(st, DareAct.Aims);
    }
}
