// What the player can use at the tavern from where they stand or sit (Tavern.cs is the hub; decision 0145). As in the Blushgrove everything that answers is offered here once, where its foot is, how far off it may be used from and how large it is seen: E uses
// the nearest, what one looks at before what is behind one's back; a click uses what it falls on. Whoever sits is offered what stands before them and whoever sits with them.

using Engine;
using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>How far off somebody may be talked to, across a counter, and at one table; from how far off one sits down, and how far off anything clicked on itself may be, in art pixels.</summary>
    public const double TalkReach = 33, CounterReach = 54, TableReach = 66, SeatReach = 25, ClickReach = Player.Reach * TS;

    /// <summary>The bed that is the player's when they take one: it is never let to anybody else.</summary>
    public static readonly int Bedside = Beds("bed-4");

    static readonly int notices = First(TavernSpotKind.Notices);

    /// <summary>What E would use now; nothing while there is nothing.</summary>
    public TavernUse Chosen { get; private set; }

    /// <summary>True while the player goes nowhere: they sit, sleep, or talk.</summary>
    public bool Holds => State is { } st && (st.You.Seat >= 0 || Talking);

    /// <summary>True while the player talks with somebody, or reads the board.</summary>
    public bool Talking => State is { } st && (st.You.With != Folk.None || st.You.Page == TavernPage.Board);

    // One look through all of it, for the nearest or for what a pointer is on.
    ref struct Search
    {
        public bool Pointed;
        public double AimX, AimY, PX, PY, FaceX, FaceY, Least;
        public TavernUse Best;

        // `after`: how much further off it counts than it is, so that somebody comes before the empty chair beside them.
        public void Offer(TavernThing thing, int index, double x, double y, double wide, double high, double reach, double after = 0)
        {
            double dx = x - PX, dy = y - PY, far = Math.Sqrt(dx * dx + dy * dy), much;
            if (Pointed)
            {
                if (far > Math.Max(ClickReach, reach) || Math.Abs(AimX - x) > wide / 2 || AimY > y + 4 || AimY < y - high) return;
                much = Math.Abs(AimX - x) + Math.Abs(AimY - (y - high / 2)) * 0.5 + after;
            }
            else
            {
                if (far > reach) return;
                much = far - 9 * (dx * FaceX + dy * FaceY) / Math.Max(1, far) + after;
            }
            if (much >= Least) return;
            (Least, Best) = (much, new TavernUse(thing, index, x, y, wide, high));
        }
    }

    void Offers(TavernState st, ref Search look)
    {
        TavernVisit you = st.You;
        double ox = st.X * TS, oy = st.Y * TS;
        TavernSpot[] spots = AmberhollowPlan.Spots;
        bool sits = you.Seat >= 0;
        foreach (Guest g in st.People)
        {
            if (g.Who == Folk.Stranger && !HeTalks(st) || g.Hide >= 0 || g.Going && g.Y > (AmberhollowPlan.High - 4) * TS || TavernTalk.With(g.Who) == null) continue;
            TavernSpotKind at = g.There && g.Spot >= 0 ? spots[g.Spot].Kind : TavernSpotKind.Road;
            // Not who is asleep. Whoever sits in a tub has all the time in the world, and may have something to ask.
            if (at == TavernSpotKind.Bed) continue;
            double reach = sits ? TableReach : at is TavernSpotKind.Tap or TavernSpotKind.Stall or TavernSpotKind.Alone or TavernSpotKind.Tub ? CounterReach : TalkReach;
            look.Offer(TavernThing.Person, (int)g.Who, ox + g.X, oy + g.Y, 18, 34, reach);
        }
        // Whoever walks with the player, once the two of them stand still, or the pointer is on them.
        if (s.Company.With is { Alive: true, After: 0 } friend && friend.Act is FriendAct.Follows or FriendAct.Waits && (look.Pointed || Rests(friend) && Rests(s.Player))) look.Offer(TavernThing.Person, (int)friend.Kind.Who, friend.Body.X, friend.Body.Y, 18, 34, TalkReach, 6);
        if (sits)
        {
            ref readonly TavernSpot spot = ref spots[you.Seat];
            if (you.Before is not (TavernServed.None or TavernServed.EmptyMug or TavernServed.EmptyPlate) && you.TakesFor < 0) look.Offer(TavernThing.Cup, 0, ox + spot.MugX, oy + spot.MugY, 14, 14, 60, -40);
            return;
        }
        for (int k = 0; k < spots.Length; k++)
        {
            ref readonly TavernSpot spot = ref spots[k];
            if (!spot.Sits || spot.Kind is TavernSpotKind.Alone or TavernSpotKind.Bard || Math.Abs(ox + spot.X - look.PX) > 120 || Taken(st, k)) continue;
            if (spot.Kind == TavernSpotKind.Dare)
            {
                if (Find(Folk.Stranger) is { There: true }) look.Offer(TavernThing.Dare, k, ox + spot.X, oy + spot.Y, 18, 18, SeatReach);
                continue;
            }
            // From right beside it one means the seat, not whoever sits next to it.
            look.Offer(TavernThing.Seat, k, ox + spot.X, oy + spot.Y, 16, 14, SeatReach, Math.Abs(look.PX - ox - (spot.FromX + 0.5) * TS) + Math.Abs(look.PY - oy - (spot.FromY + 0.5) * TS) < 14 ? -9 : 2);
        }
        look.Offer(TavernThing.Board, 0, ox + spots[notices].X, oy + spots[notices].Y - 14, 46, 44, 32);
        look.Offer(TavernThing.Mole, 0, ox + (AmberhollowPlan.Mole.X + 1) * TS, oy + (AmberhollowPlan.Mole.Y + 1) * TS, 46, 40, 40);
        if (Drowsy(st)) look.Offer(TavernThing.Bed, Bedside, ox + spots[Bedside].X, oy + spots[Bedside].Line, 28, 52, 54);
    }

    static bool Rests(Being being) => Math.Abs(being.Body.VX) + Math.Abs(being.Body.VY) < 6;

    // The one E would use, from where the player stands and as they look.
    TavernUse Nearest(TavernState st)
    {
        if (!Here || Talking || s.Dare.State != null || !s.Player.Alive || s.Giving.Now != null || st.You.OutFor >= 0 || st.You.SleepsFor >= 0 || st.You.Seat >= 0 && !Settled(st)) return default;
        Player player = s.Player;
        var look = new Search { PX = player.Body.X, PY = player.Body.Y, Least = double.MaxValue };
        (look.FaceX, look.FaceY) = player.Heading switch { Heading.North => (0.0, -1.0), Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), _ => (0.0, 1.0) };
        Offers(st, ref look);
        return look.Best;
    }

    /// <summary>What a pointer at a place in the world is on, of all that can be used now from where the player is; nothing if it is on none of it.</summary>
    public TavernUse? Pointed(double aimX, double aimY)
    {
        if (State is not { } st || Nearby(st) == false) return null;
        var look = new Search { Pointed = true, AimX = aimX, AimY = aimY, PX = s.Player.Body.X, PY = s.Player.Body.Y, Least = double.MaxValue };
        Offers(st, ref look);
        return look.Best.Thing == TavernThing.None ? null : look.Best;
    }

    // Whether anything there can be used at all just now.
    bool Nearby(TavernState st) => Here && !Talking && s.Dare.State == null && s.Player.Alive && s.Giving.Now == null && st.You.OutFor < 0 && st.You.SleepsFor < 0 && (st.You.Seat < 0 || Settled(st));

    /// <summary>Uses something, as Chosen or Pointed gave it. It says whether anything came of it.</summary>
    public bool Use(in TavernUse use)
    {
        if (State is not { } st || !Nearby(st)) return false;
        Player player = s.Player;
        if (st.You.Seat < 0) player.LookTo(use.X - player.Body.X, use.Y - player.Body.Y);
        switch (use.Thing)
        {
            case TavernThing.Person: return Talk(st, (Folk)use.Index);
            case TavernThing.Seat or TavernThing.Dare: return Sit(st, use.Index);
            case TavernThing.Cup: return Takes(st);
            case TavernThing.Board:
                (st.You.With, st.You.Page, st.You.Says, st.You.TalksFor, st.You.Stood) = (Folk.None, TavernPage.Board, "", 0, false);
                s.Sounds.At(Cues.NoteTaken, use.X, use.Y);
                return true;
            case TavernThing.Mole: return Pat(st);
            case TavernThing.Bed: return Lie(st);
            default: return false;
        }
    }

    /// <summary>True for a place somebody has, or is on their way to: the player too.</summary>
    bool Taken(TavernState st, int spot) => st.You.Seat == spot || At(spot) != null;

    // The mole is patted once a day: it hums, and there is a little luck in it.
    bool Pat(TavernState st)
    {
        double x = st.X * TS + (AmberhollowPlan.Mole.X + 1) * TS, y = st.Y * TS + (AmberhollowPlan.Mole.Y + 1) * TS;
        s.Sounds.At(Cues.MoleHums, x, y);
        Tell(TavernMoment.Pats, x, y);
        if (st.You.Patted == DayNo) return true;
        st.You.Patted = DayNo;
        s.Drops.Burst(Items.Coin, st.Chance.Between(1, 3), x, y);
        return true;
    }

    /// <summary>Something happened there that is to be seen: what, where in the world, and which of its kind. The client shows it; nothing in the simulation hears it.</summary>
    public event Action<TavernMoment, double, double, int>? Told;
    void Tell(TavernMoment moment, double x, double y, int index = 0) => Told?.Invoke(moment, x, y, index);
}
