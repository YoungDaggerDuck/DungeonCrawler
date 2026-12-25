// The two stalls in the yard (Tavern.cs is the hub): whoever has something to sell lays it out there of a morning, stands by it, goes to stretch their legs while it lies there, and has packed it up before dusk. Often there are more who trade than stalls: then
// whoever has stood by theirs for a while packs it up for the next.
//
// Whose things lie on a stall is kept (TavernState.Stalls), and so is what a trader is at: a stay at a stall as short as Packs is for putting things away, and any other for selling them.

using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>From when until when anybody sells, in hours of the day.</summary>
    public const double StallsFrom = 9.8, StallsUntil = 16.6;

    /// <summary>How long it takes to put everything away; how long after coming to a stall the first thing is laid on it, or taken off it.</summary>
    public const double Packs = 3.4, LaysAfter = 1.2;

    // The place behind the first stall; the other's is found by its group.
    static readonly int[] stalls = [.. Enumerable.Range(0, AmberhollowPlan.Spots.Length).Where(static k => AmberhollowPlan.Spots[k].Kind == TavernSpotKind.Stall)];

    /// <summary>True for one of the travellers who has something to sell and stands at a stall with it.</summary>
    public static bool Sells(Folk who) => who is Folk.Mikkel or Folk.Pernille or Folk.Yrsa or Folk.Torben or Folk.Osvald or Folk.Kaj;

    /// <summary>How many stalls there are.</summary>
    public static int StallCount => stalls.Length;

    /// <summary>Whose things lie on a stall; nobody's while it is bare.</summary>
    public Folk Keeps(int stall) => State?.Stalls[stall] ?? Folk.None;

    /// <summary>The stall a place belongs to, behind it or before it; -1 for any other place.</summary>
    static int StallOf(int spot)
    {
        for (int k = 0; k < stalls.Length; k++)
            if (AmberhollowPlan.Spots[stalls[k]].Group == AmberhollowPlan.Spots[spot].Group) return k;
        return -1;
    }

    // Whoever has things on a stall and has no more business there puts them away before anything else.
    bool PacksUp(TavernState st, Guest g)
    {
        int own = Array.IndexOf(st.Stalls, g.Who);
        if (own < 0 || !(g.Going || Hour is < StallsFrom or >= StallsUntil || g.Last == TavernSpotKind.Stall && Wanted(st))) return false;
        ToStall(g, own, Packs);
        return true;
    }

    // Whoever has something to sell goes to their stall, or to a bare one.
    bool Sets(TavernState st, Guest g)
    {
        if (!Sells(g.Who) || g.Last == TavernSpotKind.Stall || Hour is < StallsFrom or >= StallsUntil - 0.7 || Leaves(st, g.Who)) return false;
        int stall = Array.IndexOf(st.Stalls, g.Who);
        for (int k = 0; k < stalls.Length && stall < 0; k++)
            if (st.Stalls[k] == Folk.None && At(stalls[k]) == null) stall = k;
        if (stall < 0) return false;
        ToStall(g, stall, Math.Max(Packs + 12, Math.Min(st.Chance.Between(110.0, 240.0), Calendar.SecondsAt(StallsUntil) - Calendar.SecondsAt(Hour))));
        return true;
    }

    // Nobody lays anything out who goes on that same morning.
    bool Leaves(TavernState st, Folk who) => Bed(st, who) is { } stay && stay.Until < Hours + 4;

    void ToStall(Guest g, int stall, double stays)
    {
        if (g.Spot == stalls[stall]) (g.For, g.Stays) = (0, stays);
        else GoTo(g, stalls[stall], stays);
    }

    // True while somebody would sell and has no stall to do it at.
    bool Wanted(TavernState st)
    {
        if (Hour >= StallsUntil - 1.2 || Array.IndexOf(st.Stalls, Folk.None) >= 0) return false;
        foreach (Guest g in st.People)
            if (Sells(g.Who) && !g.Going && Array.IndexOf(st.Stalls, g.Who) < 0 && !Leaves(st, g.Who)) return true;
        return false;
    }

    // A moment after they have come to it, their things lie there, or are away.
    void AtStall(TavernState st, Guest g)
    {
        int stall = StallOf(g.Spot);
        Folk now = g.Stays <= Packs ? Folk.None : g.Who;
        if (stall < 0 || st.Stalls[stall] == now) return;
        st.Stalls[stall] = now;
        s.Sounds.At(Cues.CupSet, st.X * TS + g.X, st.Y * TS + g.Y);
    }

    // Now and then: nothing lies there of somebody who has gone, and whoever is elsewhere when the day's selling is over is soon done with what they are at.
    void Stalls(TavernState st, bool fresh)
    {
        bool sells = Hour is >= StallsFrom and < StallsUntil;
        for (int k = 0; k < stalls.Length; k++)
        {
            if (fresh) st.Stalls[k] = At(stalls[k])?.Who ?? Folk.None;
            else if (st.Stalls[k] != Folk.None && Find(st.Stalls[k]) is var keeper)
            {
                if (keeper == null) st.Stalls[k] = Folk.None;
                else if (!sells && keeper is { There: true } && keeper.Spot != stalls[k] && keeper.For > 4) keeper.Stays = Math.Min(keeper.Stays, keeper.For + st.Chance.Between(1.0, 8.0));
            }
        }
        if (!sells) return;
        // While a stall is bare, whoever has something to sell does not sit long over their breakfast. If the player has only just come near, they have had it since the morning.
        foreach (Guest g in st.People)
        {
            if (!Sells(g.Who) || g.Going || Leaves(st, g.Who) || Array.IndexOf(st.Stalls, g.Who) >= 0 || Array.IndexOf(st.Stalls, Folk.None) is not (>= 0 and var bare)) continue;
            if (fresh) st.Stalls[bare] = g.Who;
            else if (g.There && g.For > 4 && Hour < StallsUntil - 1.5 && (g.Spot < 0 || StallOf(g.Spot) < 0)) g.Stays = Math.Min(g.Stays, g.For + st.Chance.Between(1.0, 8.0));
        }
    }
}
