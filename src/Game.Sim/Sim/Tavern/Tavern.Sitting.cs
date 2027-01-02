// The player at the tables of the tavern, and in their bed (Tavern.cs is the hub; decision 0145; the owner: "Player should be able to sit at benches and table!"). They sit down on any seat that nobody has, are led there and back again to where they stood, and get up as
// soon as they mean to go. At a table somebody of the house comes and asks what it is to be, and brings what was ordered; with E they take of it, three times, and each gives health back; good food goes on for a while after. Who sits rests besides. A bed that is
// paid for is lain down in of an evening, and it is morning.

using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>How fast one goes to a seat, in pixels a second; how long one takes of a mug or a plate; how often a heart comes back to whoever sits, and to whoever has eaten well, in seconds.</summary>
    public const double SeatPace = 58, TakeLasts = 1.25, RestMends = 5, FedMends = 20;

    /// <summary>How long one sits with nothing before somebody comes and asks, and for how long after nobody does again.</summary>
    const double AsksAfter = 3, AsksAgain = 100;

    /// <summary>When one may lie down, and when it is morning, in hours of the day; how long it takes to fall asleep, and until one gets up, in seconds.</summary>
    public const double DrowsyFrom = 19.5, DrowsyUntil = 5, WakesAt = 7.6, FallsAsleep = 1.7, GetsUp = 3.4;

    /// <summary>True once the player sits, or lies, where they went to.</summary>
    public bool Settled(TavernState st) => st.You.Seat >= 0 && st.You.OutFor < 0 && st.You.SeatFor >= Way(st);

    // How long the way to their seat takes, and where in the world it is.
    double Way(TavernState st)
    {
        (double x, double y) = SeatAt(st);
        double dx = x - st.You.FromX, dy = y - st.You.FromY;
        return Math.Max(GameSession.Tick, Math.Sqrt(dx * dx + dy * dy) / SeatPace);
    }

    static (double X, double Y) SeatAt(TavernState st)
    {
        TavernSpot spot = AmberhollowPlan.Spots[st.You.Seat];
        // In a bed they lie down from its foot.
        return (st.X * TS + spot.X, st.Y * TS + (spot.Kind == TavernSpotKind.Bed ? spot.Line - 6 : spot.Y));
    }

    bool Sit(TavernState st, int spot)
    {
        if (Taken(st, spot)) return false;
        TavernVisit you = st.You;
        (you.Seat, you.SeatFor, you.OutFor, you.FromX, you.FromY) = (spot, 0, -1, s.Player.Body.X, s.Player.Body.Y);
        (you.Before, you.Left, you.TakesFor, you.Waits) = (TavernServed.None, 0, -1, 0);
        s.Sounds.At(Cues.SitsDown, s.Player.Body.X, s.Player.Body.Y);
        Tell(TavernMoment.SitsDown, s.Player.Body.X, s.Player.Body.Y, spot);
        return true;
    }

    // One tick of a player who sits: led there, resting, eating, and led back again.
    void Sitting(TavernState st, in PlayerInput input, double dt)
    {
        TavernVisit you = st.You;
        if (you.AskedFor > 0) you.AskedFor -= dt;
        if (you.Seat < 0) return;
        Player player = s.Player;
        if (!player.Alive)
        {
            Empty(you);
            return;
        }
        TavernSpot spot = AmberhollowPlan.Spots[you.Seat];
        (double x, double y) = SeatAt(st);
        double dx = x - you.FromX, dy = y - you.FromY, takes = Way(st);
        if (you.OutFor >= 0)
        {
            you.OutFor += dt;
            double u = Math.Min(1, you.OutFor / takes);
            player.Lead(x - dx * u, y - dy * u);
            if (u >= 1) Empty(you);
            return;
        }
        you.SeatFor += dt;
        double v = Math.Min(1, you.SeatFor / takes);
        player.Lead(you.FromX + dx * v, you.FromY + dy * v);
        if (v < 1) return;
        (double lx, double ly) = spot.Way switch { SpotWay.North => (0.0, -1.0), SpotWay.East => (1.0, 0.0), SpotWay.West => (-1.0, 0.0), _ => (0.0, 1.0) };
        player.LookTo(lx, ly);
        if (you.SleepsFor >= 0)
        {
            Sleep(st, dt);
            return;
        }
        // Who sits, rests: a heart now and then.
        double before = you.SeatFor - dt - takes, now = you.SeatFor - takes;
        if (before >= 0 && Math.Floor(before / RestMends) < Math.Floor(now / RestMends)) player.Mend(Player.PerHeart);
        if (you.TakesFor >= 0 && (you.TakesFor += dt) >= TakeLasts) you.TakesFor = -1;
        you.Waits = you.Ordered == TavernServed.None && Nothing(you.Before) && spot.Tabled ? you.Waits + dt : 0;
        // Whom the Stranger has made up his mind about does not get up any more.
        if (!Talking && !s.Dare.Holds && now > 0.35 && Math.Abs(input.MoveX) + Math.Abs(input.MoveY) > 0.3) Rise(st);
    }

    void Rise(TavernState st)
    {
        st.You.OutFor = 0;
        s.Sounds.At(Cues.GetsUp, s.Player.Body.X, s.Player.Body.Y);
        Tell(TavernMoment.GetsUp, s.Player.Body.X, s.Player.Body.Y);
    }

    // They sit nowhere any more. What they ordered is still theirs, and is brought when they sit again.
    static void Empty(TavernVisit you) => (you.Seat, you.SeatFor, you.OutFor, you.Before, you.Left, you.TakesFor, you.Waits, you.SleepsFor) = (-1, 0, -1, TavernServed.None, 0, -1, 0, -1);

    static bool Nothing(TavernServed before) => before is TavernServed.None or TavernServed.EmptyMug or TavernServed.EmptyPlate;

    /// <summary>True from the evening on which Berit has put perch in her soup.</summary>
    public bool Soup => s.Errands["birger"].Past("soup");

    // They take of what stands before them.
    bool Takes(TavernState st)
    {
        TavernVisit you = st.You;
        if (you.Seat < 0 || you.TakesFor >= 0 || Nothing(you.Before)) return false;
        TavernDish? dish = TavernDish.Of(you.Before == TavernServed.HalfMug ? TavernServed.Mug : you.Before, Soup);
        you.TakesFor = 0;
        you.Left--;
        s.Player.Mend((dish?.Health ?? 10) / TavernDish.Times);
        bool drinks = you.Before is TavernServed.Mug or TavernServed.HalfMug or TavernServed.Tea;
        s.Sounds.At(drinks ? Cues.Drinks : Cues.Eats, s.Player.Body.X, s.Player.Body.Y);
        Tell(TavernMoment.Takes, s.Player.Body.X, s.Player.Body.Y);
        if (you.Left > 0)
        {
            if (you.Before == TavernServed.Mug && you.Left == 1) you.Before = TavernServed.HalfMug;
            return true;
        }
        s.Player.Feed(dish?.Fed ?? 0);
        you.Before = drinks ? TavernServed.EmptyMug : TavernServed.EmptyPlate;
        Tell(TavernMoment.Empties, s.Player.Body.X, s.Player.Body.Y);
        return true;
    }

    // Whoever serves sees to the player before anybody else: they bring what was ordered, or come and ask. It says whether they have set out.
    bool SeesToYou(TavernState st, Guest g, bool bar)
    {
        TavernVisit you = st.You;
        if (!Settled(st) || you.SleepsFor >= 0) return false;
        TavernSpot spot = AmberhollowPlan.Spots[you.Seat];
        if (!spot.Tabled || spot.Kind == TavernSpotKind.Bar != bar) return false;
        bool brings = you.Ordered != TavernServed.None, asks = !brings && you.Waits > AsksAfter && you.AskedFor <= 0;
        if (!brings && !asks) return false;
        foreach (Guest other in st.People)
            if (other != g && other.ForYou) return false;
        if (bar)
        {
            int tap = Nearest(TavernSpotKind.Tap, spot.X, spot.Y, g);
            if (tap == g.Spot) (g.For, g.Stays) = (0, asks ? 7 : 1.6);
            else GoTo(g, tap, asks ? 7 : 1.6);
        }
        else
        {
            if (brings && g.Carries <= 0)
            {
                GoTo(g, fetch, 2.4);
                return true;
            }
            double x = (spot.FromX + 0.5) * TS, y = (spot.FromY + 0.5) * TS;
            GoTo(g, spot.FromX, spot.FromY, x, y, Math.Abs(spot.X - x) > Math.Abs(spot.Y - y) ? spot.X < x ? SpotWay.West : SpotWay.East : spot.Y < y ? SpotWay.North : SpotWay.South, asks ? 8 : 1.4);
        }
        g.ForYou = true;
        return true;
    }

    // They are there: what was ordered is set down, or the question is asked.
    void Serve(TavernState st, Guest g)
    {
        TavernVisit you = st.You;
        if (you.Ordered == TavernServed.None)
        {
            you.AskedFor = AsksAgain;
            return;
        }
        if (!Settled(st)) return;
        (you.Before, you.Left, you.Ordered) = (you.Ordered, TavernDish.Times, TavernServed.None);
        if (g.Who == Folk.Liv) g.Carries = Math.Max(0, g.Carries - 1);
        TavernSpot spot = AmberhollowPlan.Spots[you.Seat];
        s.Sounds.At(Cues.CupSet, st.X * TS + spot.MugX, st.Y * TS + spot.MugY);
        Tell(TavernMoment.Served, st.X * TS + spot.MugX, st.Y * TS + spot.MugY, (int)you.Before);
        ForTwo(st);
    }

    // ---- the bed ----

    /// <summary>True while a bed is paid for, and it is late enough to lie down in it.</summary>
    public bool Drowsy(TavernState st) => st.You.RoomUntil > Hours && Hour is >= DrowsyFrom or < DrowsyUntil;

    bool Lie(TavernState st)
    {
        if (!Drowsy(st) || !Sit(st, Bedside)) return false;
        st.You.SleepsFor = 0;
        return true;
    }

    // Asleep: the light goes, the night is over at once, everybody is where they are of a morning, and they get up whole.
    void Sleep(TavernState st, double dt)
    {
        TavernVisit you = st.You;
        double before = you.SleepsFor;
        you.SleepsFor += dt;
        if (before == 0) Tell(TavernMoment.LiesDown, s.Player.Body.X, s.Player.Body.Y);
        if (before < FallsAsleep && you.SleepsFor >= FallsAsleep)
        {
            double hours = Hours, day = Math.Floor(hours / 24), wakes = (hours - day * 24 < WakesAt ? day : day + 1) * 24 + WakesAt;
            st.Slept += Calendar.PlayedAt(wakes) - Calendar.PlayedAt(hours);
            st.People.Clear();
            (st.Plays, st.PlaysFor) = (false, 0);
            s.Player.Mend(s.Player.MaxHealth);
            s.Player.Glow = GlowStore.Most;
            Tell(TavernMoment.Morning, s.Player.Body.X, s.Player.Body.Y);
        }
        if (you.SleepsFor < GetsUp) return;
        you.SleepsFor = -1;
        Rise(st);
    }
}
