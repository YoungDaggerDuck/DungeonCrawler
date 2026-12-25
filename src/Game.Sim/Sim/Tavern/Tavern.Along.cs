// Whoever walks with the player sits down when they do (Tavern.cs is the hub; decision 0148): on the free seat of the same company that is nearest to the player's, or on another near by. For as long as the player sits they are one of the guests again
// (Guest), served as everybody is and with what the player has ordered, and those at the table talk with them; Friend.Act says so (FriendAct.Sits). As the player gets up, so do they. Nobody sits down with the Stranger.

using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>How long after the player they sit down too, in seconds.</summary>
    public const double JoinsAfter = 0.6;

    // How far off a seat may be to be with the player, in pixels, and how long the way round to it, in steps of the map (ten to a tile); and how long a stay is that lasts until the player gets up.
    const double WithYou = 6.5 * TS;
    const int RoundTo = 130;
    const double UntilYouGo = 3600;

    void Along(TavernState st)
    {
        if (s.Company.With is not { } f) return;
        TavernVisit you = st.You;
        bool sits = Settled(st) && you.SleepsFor < 0 && you.Seat != DareSeat && s.Dare.State == null && AmberhollowPlan.Spots[you.Seat].Kind != TavernSpotKind.Bed;
        if (f.Act != FriendAct.Sits)
        {
            if (!sits || f.Act != FriendAct.Follows || f.After != 0 || you.SeatFor < Way(st) + JoinsAfter || s.TickNo % 15 != 0 || Find(f.Kind.Who) != null) return;
            double x = f.Body.X - st.X * TS, y = f.Body.Y + Company.HalfH - st.Y * TS;
            if (!TavernMap.WalksAt(x, y) || SeatBeside(st) is var seat && seat < 0) return;
            var comes = new Guest { Who = f.Kind.Who, X = x, Y = y, Way = SpotWay.South, GoalX = 0, GoalY = 0, BackX = x, BackY = y };
            st.People.Add(comes);
            GoTo(comes, seat, UntilYouGo);
            s.Company.SitsDown();
            return;
        }
        if (Find(f.Kind.Who) is not { } g)
        {
            s.Company.GetsUp(f.Body.X, f.Body.Y);
            return;
        }
        double wx = st.X * TS + g.X, wy = st.Y * TS + g.Y - Company.HalfH;
        if (sits)
        {
            f.StandAt(wx, wy);
            if (g.There && g.For == 0) s.Company.Settled();
        }
        else if (g.Step != GuestStep.Walks) (g.Step, g.Before, g.Lasts) = (GuestStep.Rises, TavernServed.None, 0);
        else
        {
            st.People.Remove(g);
            s.Company.GetsUp(wx, wy);
        }
    }

    // The seat for them; -1 if there is none.
    int SeatBeside(TavernState st)
    {
        TavernSpot[] spots = AmberhollowPlan.Spots;
        TavernSpot yours = spots[st.You.Seat];
        ushort[] far = map.From(yours.FromX, yours.FromY);
        int best = -1;
        double least = double.MaxValue;
        for (int k = 0; k < spots.Length; k++)
        {
            ref readonly TavernSpot spot = ref spots[k];
            if (!spot.Sits || spot.Kind is TavernSpotKind.Alone or TavernSpotKind.Dare or TavernSpotKind.Bard or TavernSpotKind.Piano or TavernSpotKind.Rest or TavernSpotKind.Bed || Taken(st, k)) continue;
            double dx = spot.X - yours.X, dy = spot.Y - yours.Y, off = Math.Sqrt(dx * dx + dy * dy);
            if (off > WithYou || far[spot.FromY * TavernMap.Wide + spot.FromX] > RoundTo) continue;
            double much = off + (spot.Group.Length > 0 && spot.Group == yours.Group ? 0 : 400);
            if (much < least) (least, best) = (much, k);
        }
        return best;
    }

    // What the player has ordered is brought for two.
    void ForTwo(TavernState st)
    {
        if (s.Company.With is { Act: FriendAct.Sits } f && Find(f.Kind.Who) is { There: true, Spot: >= 0 } g && AmberhollowPlan.Spots[g.Spot].Tabled && Wants(g)) Fill(st, g);
    }
}
