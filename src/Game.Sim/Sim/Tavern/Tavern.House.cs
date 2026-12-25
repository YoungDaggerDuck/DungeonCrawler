// The house at work (Tavern.cs is the hub): Holger pours for whoever sits at his bar, Berit goes between stove and table, Liv carries what Holger has poured to whoever has waited longest, Nils lights the lamps as it grows dark and puts them out again, Ebbe plays of an
// evening and rests between two songs. Who sells at the stalls: Tavern.Stalls.cs.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>When the lamps are lit and when they are put out, in hours of the day; from when until when Ebbe plays.</summary>
    public const double LampsFrom = 17.0, LampsUntil = 6.4, SongsFrom = 18.3, SongsUntil = 23.4;

    /// <summary>How many mugs Liv carries at once; how long one waits for her before she sees it.</summary>
    public const int OnTheTray = 4;
    const double SeenAfter = 2.5;

    static readonly int bard = First(TavernSpotKind.Bard), fetch = First(TavernSpotKind.Fetch);
    static readonly TavernSpotKind[] kitchen = [TavernSpotKind.Cook, TavernSpotKind.Stove, TavernSpotKind.Oven, TavernSpotKind.Dresser, TavernSpotKind.Pantry, TavernSpotKind.Carve],
        stable = [TavernSpotKind.Trough, TavernSpotKind.Grain, TavernSpotKind.Rake, TavernSpotKind.Chop, TavernSpotKind.Garden, TavernSpotKind.Donkey, TavernSpotKind.Well];

    // Whether somebody has work now: then they set out for it.
    bool Works(TavernState st, Guest g)
    {
        double hour = Hour;
        switch (g.Who)
        {
            case Folk.Holger:
            {
                if (SeesToYou(st, g, true)) return true;
                if (Waiting(st, true) is { } thirsty)
                {
                    int tap = Nearest(TavernSpotKind.Tap, AmberhollowPlan.Spots[thirsty.Spot].X, AmberhollowPlan.Spots[thirsty.Spot].Y, g);
                    if (tap == g.Spot) (g.For, g.Stays) = (0, 1.6);
                    else GoTo(g, tap, 1.6);
                    g.Serves = thirsty.Who;
                }
                else if (st.Chance.Chance(0.45)) GoTo(g, Any(st, TavernSpotKind.Tap, g), st.Chance.Between(5.0, 12.0));
                else (g.For, g.Stays) = (0, st.Chance.Between(3.0, 6.0));
                if (g.Spot < 0) GoTo(g, Any(st, TavernSpotKind.Tap, g), 4);
                return true;
            }
            case Folk.Berit:
                if (Any(st, kitchen[st.Chance.Below(kitchen.Length)], g) is >= 0 and var place) GoTo(g, place, st.Chance.Between(12.0, 30.0));
                else (g.For, g.Stays) = (0, 4);
                return true;
            case Folk.Liv:
                if (SeesToYou(st, g, false)) return true;
                if (g.Carries <= 0)
                {
                    GoTo(g, fetch, 2.4);
                    return true;
                }
                if (Waiting(st, false) is { } customer)
                {
                    TavernSpot at = AmberhollowPlan.Spots[customer.Spot];
                    (int tx, int ty) = Before(g, at);
                    double x = (tx + 0.5) * TS, y = (ty + 0.5) * TS;
                    GoTo(g, tx, ty, x, y, Math.Abs(at.X - x) > Math.Abs(at.Y - y) ? at.X < x ? SpotWay.West : SpotWay.East : at.Y < y ? SpotWay.North : SpotWay.South, 1.4);
                    g.Serves = customer.Who;
                    return true;
                }
                // Nobody wants anything: she looks round from the bar's end, or from by the fire.
                if (g.Spot == fetch || !st.Chance.Chance(0.3)) (g.For, g.Stays) = (0, 1.5);
                else GoTo(g, fetch, 2);
                return true;
            case Folk.Nils:
            {
                bool light = hour >= LampsFrom && hour < 21, dark = hour >= LampsUntil && hour < 9;
                if (light || dark)
                {
                    int lamp = -1;
                    double least = double.MaxValue;
                    for (int k = 0; k < AmberhollowPlan.Lamps.Length; k++)
                    {
                        if (Burns(st, k) == light) continue;
                        int spot = lampsAt + k;
                        double far = Math.Abs(AmberhollowPlan.Spots[spot].X - g.X) + Math.Abs(AmberhollowPlan.Spots[spot].Y - g.Y);
                        if (far < least) (least, lamp) = (far, spot);
                    }
                    if (lamp >= 0)
                    {
                        GoTo(g, lamp, 1.8);
                        return true;
                    }
                }
                if (hour >= 18.6) return false;
                if (Any(st, stable[st.Chance.Below(stable.Length)], g) is >= 0 and var job) GoTo(g, job, st.Chance.Between(16.0, 40.0));
                else (g.For, g.Stays) = (0, 4);
                return true;
            }
            case Folk.Ebbe when hour >= SongsFrom && hour < SongsUntil && g.Last != TavernSpotKind.Bard:
                GoTo(g, bard, st.Chance.Between(150.0, 240.0));
                return true;
        }
        return Sets(st, g);
    }

    // Where one stands to serve somebody: on the tile they came to their seat from; or, if they stand on it themselves, on the nearest beside it.
    (int X, int Y) Before(Guest g, in TavernSpot at)
    {
        if (at.Sits) return (at.FromX, at.FromY);
        (int X, int Y) best = (at.FromX, at.FromY);
        double least = double.MaxValue;
        foreach ((int dx, int dy) in Beside)
        {
            int x = at.FromX + dx, y = at.FromY + dy;
            if (!TavernMap.Walks(x, y)) continue;
            double much = Math.Abs((x + 0.5) * TS - g.X) + Math.Abs((y + 0.5) * TS - g.Y);
            if (much < least) (least, best) = (much, (x, y));
        }
        return best;
    }

    static readonly IReadOnlyList<(int X, int Y)> Beside = [(-1, 0), (1, 0), (0, 1), (0, -1)];

    static readonly int lampsAt = First(TavernSpotKind.Lamp);

    // What comes of somebody's work while they are at it.
    void Work(TavernState st, Guest g, double before)
    {
        bool Reaches(double at) => before < at && g.For >= at;
        switch (g.Who)
        {
            case Folk.Liv when g.Spot == fetch && g.Carries <= 0 && Reaches(1.6):
                g.Carries = OnTheTray;
                break;
            case Folk.Liv or Folk.Holger when g.ForYou && Reaches(0.7):
                Serve(st, g);
                break;
            case Folk.Liv or Folk.Holger when g.Serves != Folk.None && Reaches(0.7):
                if (Find(g.Serves) is { There: true, Spot: >= 0 } guest && AmberhollowPlan.Spots[guest.Spot].Tabled && Wants(guest))
                {
                    Fill(st, guest);
                    s.Sounds.At(Cues.CupSet, st.X * TS + guest.X, st.Y * TS + guest.Y);
                    if (g.Who == Folk.Liv) g.Carries--;
                }
                g.Serves = Folk.None;
                break;
            case Folk.Nils when g.Spot >= lampsAt && g.Spot < lampsAt + AmberhollowPlan.Lamps.Length && Reaches(1.0):
                Lamp(st, g.Spot - lampsAt, Hour >= 12);
                break;
            case var who when Sells(who) && g.Spot >= 0 && AmberhollowPlan.Spots[g.Spot].Kind == TavernSpotKind.Stall && Reaches(LaysAfter):
                AtStall(st, g);
                break;
        }
    }

    static bool Wants(Guest g) => g.Before is TavernServed.None or TavernServed.EmptyMug or TavernServed.EmptyPlate;

    // Who has waited longest for something: at the bar, or anywhere else.
    Guest? Waiting(TavernState st, bool bar)
    {
        Guest? longest = null;
        double least = SeenAfter;
        foreach (Guest g in st.People)
        {
            if (!g.There || g.Spot < 0 || g.Going || !Wants(g) || g.Waits <= least || g.Stays - g.For < 12) continue;
            TavernSpot spot = AmberhollowPlan.Spots[g.Spot];
            if (!spot.Tabled || spot.Kind == TavernSpotKind.Bar != bar || spot.Kind == TavernSpotKind.Alone) continue;
            // Nobody is sent for by both.
            bool served = false;
            foreach (Guest other in st.People) served |= other.Serves == g.Who;
            if (!served) (longest, least) = (g, g.Waits);
        }
        return longest;
    }

    // Something is set down before a guest: supper at supper time, bread of a morning, tea for whoever takes tea, else a mug.
    void Fill(TavernState st, Guest g)
    {
        double hour = Hour, lot = st.Chance.Next();
        bool tea = Folks.Of(g.Who).Tea, ate = g.Before == TavernServed.EmptyPlate;
        g.Before = ate ? tea ? TavernServed.Tea : TavernServed.Mug
            : hour >= 17 && hour < 20.5 && lot < 0.5 ? lot < 0.26 ? TavernServed.Stew : lot < 0.4 ? TavernServed.Pie : TavernServed.Bread
            : hour < 10.5 && lot < 0.6 ? TavernServed.Bread
            : tea || hour < 10.5 ? TavernServed.Tea : TavernServed.Mug;
        (g.Lasts, g.Waits) = (st.Chance.Between(26.0, 46.0), 0);
    }

    // A place of a kind that is free, any of them; −1 if none is.
    int Any(TavernState st, TavernSpotKind kind, Guest g)
    {
        int n = 0, chosen = -1;
        for (int k = 0; k < AmberhollowPlan.Spots.Length; k++)
            if (AmberhollowPlan.Spots[k].Kind == kind && k != g.Spot && !Taken(st, k) && st.Chance.Below(++n) == 0) chosen = k;
        return chosen;
    }

    // The one nearest to a place, whether or not they are at it already.
    int Nearest(TavernSpotKind kind, double x, double y, Guest g)
    {
        int nearest = -1;
        double least = double.MaxValue;
        for (int k = 0; k < AmberhollowPlan.Spots.Length; k++)
        {
            if (AmberhollowPlan.Spots[k].Kind != kind || At(k) is { } there && there != g) continue;
            double far = Math.Abs(AmberhollowPlan.Spots[k].X - x) + Math.Abs(AmberhollowPlan.Spots[k].Y - y);
            if (far < least) (least, nearest) = (far, k);
        }
        return nearest;
    }

    // ---- the lamps ----

    /// <summary>True for a lamp of the plan's list that burns.</summary>
    public bool Burns(TavernState st, int lamp) => s.World.GetTile(TileLayer.Object, st.X + AmberhollowPlan.Lamps[lamp].X, st.Y + AmberhollowPlan.Lamps[lamp].Y) == Tiles.TavernLampLit;

    void Lamp(TavernState st, int lamp, bool lit)
    {
        (int x, int y) = (st.X + AmberhollowPlan.Lamps[lamp].X, st.Y + AmberhollowPlan.Lamps[lamp].Y);
        ushort kind = s.World.GetTile(TileLayer.Object, x, y);
        if (kind is Tiles.TavernLamp or Tiles.TavernLampLit) s.World.SetTile(TileLayer.Object, x, y, lit ? Tiles.TavernLampLit : Tiles.TavernLamp, s.World.GetState(TileLayer.Object, x, y));
    }

    // All of them, as they would be at this hour.
    void Lamps(TavernState st)
    {
        double hour = Hour;
        for (int k = 0; k < AmberhollowPlan.Lamps.Length; k++) Lamp(st, k, hour >= LampsFrom + 1.6 || hour < LampsUntil);
    }

    // Ebbe's evening: he plays while he sits there with his lute.
    void Music(TavernState st, double dt)
    {
        bool plays = Find(Folk.Ebbe) is { There: true } ebbe && ebbe.Spot == bard;
        st.PlaysFor = plays == st.Plays ? st.PlaysFor + dt : 0;
        st.Plays = plays;
    }
}
