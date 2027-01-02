// The days of the tavern (Tavern.cs is the hub): who travels there and how long they stay (the owner: "come and go, stay random time from 1-4 days"), who of those who live near comes on which evening, when each gets up and goes to bed, who is out for the day.
//
// A bed is written down as it is taken (TavernState.Stays): each day at noon somebody may take each that is free, somebody who has not been there for a while. All else is settled by the world's own number, the person and the day alone (Lot), so that it can be asked at
// any time and is always the same.

using Engine;
using Game.Content;

namespace Game.Sim;

public sealed partial class Tavern
{
    /// <summary>The shortest and the longest somebody stays, in days.</summary>
    public const int LeastDays = 1, MostDays = 4;

    /// <summary>How many days nobody comes back for who has just left.</summary>
    public const int AwayAtLeast = 2;

    /// <summary>From which hour of the day a neighbour is there who is wanted for an errand (decision 0156).</summary>
    public const double WantedFrom = 10.5;

    // The beds: those of the house, by who sleeps in each, and those that are let, the first of two where two share one.
    static readonly (Folk Who, int Spot)[] houseBeds = [(Folk.Holger, Beds("bed-10")), (Folk.Berit, Beds("bed-11")), (Folk.Liv, Beds("bed-12")), (Folk.Ebbe, Beds("bed-5"))];
    static readonly int[] let = [.. Enumerable.Range(0, AmberhollowPlan.Spots.Length).Where(static k => AmberhollowPlan.Spots[k].Kind == TavernSpotKind.Bed && k != Beds("bed-4") && !houseBeds.Any(b => b.Spot == k) && !(k > 0 && Together(k - 1, k)))];
    static readonly int road = First(TavernSpotKind.Road), straw = First(TavernSpotKind.Straw);

    static int Beds(string group) => Array.FindIndex(AmberhollowPlan.Spots, p => p.Group == group);
    static int First(TavernSpotKind kind) => Array.FindIndex(AmberhollowPlan.Spots, p => p.Kind == kind);
    static bool Together(int a, int b) => AmberhollowPlan.Spots[a].Kind == TavernSpotKind.Bed && AmberhollowPlan.Spots[a].Group == AmberhollowPlan.Spots[b].Group;

    /// <summary>True for a bed that two share.</summary>
    public static bool Double(int bed) => bed + 1 < AmberhollowPlan.Spots.Length && Together(bed, bed + 1);

    /// <summary>How many beds are let.</summary>
    public static int BedsLet => let.Length;

    /// <summary>A number from 0 up to 1 that is this person's on this day, for one question: the same every time it is asked.</summary>
    static double Lot(TavernState st, Folk who, int day, int question) => Hash.Hash2(day * 64 + question, (int)who * 131, unchecked((int)st.Seed));

    /// <summary>When somebody gets up on a day, and when they went to bed the evening before it, in hours since the first midnight.</summary>
    double UpAt(TavernState st, Folk who, int day) => day * 24 + Folks.Of(who).Up + 1.4 * (Lot(st, who, day, 1) - 0.5);
    double ToBedAt(TavernState st, Folk who, int day) => day * 24 + Folks.Of(who).ToBed + 1.6 * (Lot(st, who, day, 2) - 0.5);

    /// <summary>True while somebody who sleeps there sleeps.</summary>
    public bool Asleep(TavernState st, Folk who, double hours)
    {
        int day = (int)Math.Floor(hours / 24);
        return hours < UpAt(st, who, day) && hours >= ToBedAt(st, who, day - 1) || hours >= ToBedAt(st, who, day);
    }

    /// <summary>True while somebody ought to be there, unless they walk with the player: the house always, a neighbour on the evenings that are theirs, a traveller while they have a bed and are not out for the day.</summary>
    public bool Due(TavernState st, Folk who, double hours) => !Walks(who) && !s.Errands.IsOut(who) && Home(st, who, hours);

    // The same, whether or not they walk with the player.
    bool Home(TavernState st, Folk who, double hours)
    {
        FolkKind kind = Folks.Of(who);
        int day = (int)Math.Floor(hours / 24);
        switch (kind.Sort)
        {
            case FolkSort.House: return true;
            case FolkSort.Stranger: return hours >= st.StrangerBack || hours < st.StrangerStays;
            case FolkSort.Regular:
                // Somebody who has something to ask, or waits for something, is there from the late morning on, every day.
                if (hours >= day * 24 + WantedFrom && hours < day * 24 + kind.Leaves && s.Errands.Wanted(who)) return true;
                for (int d = day - 1; d <= day; d++)
                    if (Lot(st, who, d, 3) * 10 < kind.Evenings && hours >= d * 24 + kind.Comes + 1.2 * (Lot(st, who, d, 4) - 0.5) && hours < d * 24 + kind.Leaves + 1.4 * (Lot(st, who, d, 5) - 0.5)) return true;
                return false;
            default:
                // (Whoever sits in a cage of the raven thieves' is not here: decision 0216.)
                if (s.Camps.Holds(who)) return false;
                if (Bed(st, who) is not { } stay || hours < stay.From || hours >= stay.Until) return false;
                // Those who travel together are out together.
                Folk asks = kind.With != Folk.None && kind.With < who ? kind.With : who;
                bool free = day * 24 + 9 > stay.From && (day + 1) * 24 < stay.Until && !s.Errands.Wanted(who);
                return !(free && Lot(st, asks, day, 6) * 10 < kind.Out && hours >= day * 24 + 9.4 + 1.2 * Lot(st, asks, day, 7) && hours < day * 24 + 15.8 + 2.2 * Lot(st, asks, day, 8));
        }
    }

    /// <summary>The bed somebody has taken; nothing if none.</summary>
    public static Stay? Bed(TavernState st, Folk who)
    {
        foreach (Stay stay in st.Stays)
            if (stay.Who == who) return stay;
        return null;
    }

    // Where somebody sleeps: their bed, the straw, nowhere.
    static int Sleeps(TavernState st, Folk who)
    {
        foreach ((Folk of, int spot) in houseBeds)
            if (of == who) return spot;
        return who == Folk.Nils ? straw : Bed(st, who)?.Bed ?? -1;
    }

    // Day by day until now: who has left, and who takes the beds that are free.
    void Days(TavernState st)
    {
        double hours = Hours;
        int day = (int)Math.Floor((hours - 12) / 24);
        if (st.Day == TavernState.Never || day - st.Day > 12)
        {
            // Nobody has looked in for long: the house as it would be on any day, everybody in it since some time.
            st.Stays.Clear();
            for (int k = 0; k < let.Length; k++) Take(st, let[k], hours, true);
            st.Day = day;
        }
        while (st.Day < day)
        {
            st.Day++;
            double noon = st.Day * 24 + 12;
            for (int k = 0; k < let.Length; k++)
                if (Free(st, let[k], noon) && st.Chance.Chance(0.96)) Take(st, let[k], noon, false);
        }
        if (s.TickNo % 30 == 0 || st.People.Count == 0)
        {
            Lodge(st, hours);
            Arrive(st, hours);
        }
    }

    // A traveller whose errand has begun, or could, is not to be waited for: they have a bed, and keep it for as long as they are wanted. If all are taken, whoever leaves first leaves today.
    void Lodge(TavernState st, double hours)
    {
        foreach (ErrandState line in s.Errands.Each)
        {
            Folk who = line.Line.Who;
            if (Folks.Of(who).Sort != FolkSort.Traveller || Walks(who) || !s.Errands.Wanted(who)) continue;
            int at = st.Stays.FindIndex(stay => stay.Who == who);
            if (at >= 0 && st.Stays[at].From <= hours && st.Stays[at].Until > hours + 6) continue;
            if (at >= 0 && st.Stays[at].Until > hours)
            {
                st.Stays[at] = st.Stays[at] with { From = Math.Min(st.Stays[at].From, hours), Until = Math.Max(st.Stays[at].Until, hours + 30) };
                continue;
            }
            int bed = -1, soonest = -1;
            for (int k = 0; k < let.Length && bed < 0; k++)
                if (!Double(let[k]) && Free(st, let[k], hours)) bed = let[k];
            for (int k = 0; k < st.Stays.Count && bed < 0; k++)
                if (!Double(st.Stays[k].Bed) && Folks.Of(st.Stays[k].Who).With == Folk.None && !s.Errands.Wanted(st.Stays[k].Who) && !Walks(st.Stays[k].Who) && (soonest < 0 || st.Stays[k].Until < st.Stays[soonest].Until)) soonest = k;
            if (bed < 0 && soonest < 0) continue;
            if (bed < 0)
            {
                bed = st.Stays[soonest].Bed;
                st.Stays[soonest] = st.Stays[soonest] with { Until = Math.Min(st.Stays[soonest].Until, hours) };
            }
            st.Stays.RemoveAll(stay => stay.Who == who);
            st.Stays.Add(new Stay(who, hours, hours + 30, bed));
        }
    }

    static bool Free(TavernState st, int bed, double hours)
    {
        foreach (Stay stay in st.Stays)
            if (stay.Bed == bed && stay.Until > hours) return false;
        return true;
    }

    // A bed is taken by somebody who has not been there these last days: they come of an afternoon and go of a morning.
    void Take(TavernState st, int bed, double hours, bool since)
    {
        int n = 0;
        Folk who = Folk.None;
        bool trades = st.Stays.Exists(static stay => Sells(stay.Who));
        foreach (FolkKind kind in Folks.All)
        {
            if (kind.Sort != FolkSort.Traveller || kind.With != Folk.None && (kind.With < kind.Who || !Double(bed)) || Bed(st, kind.Who) is { } had && hours < had.Until + AwayAtLeast * 24) continue;
            // Two who travel together take a bed for two whenever there is one; and somebody who trades comes sooner when nobody does.
            int much = kind.With != Folk.None || !trades && Sells(kind.Who) ? 6 : 1;
            for (int k = 0; k < much; k++)
                if (st.Chance.Below(++n) == 0) who = kind.Who;
        }
        if (who == Folk.None) return;
        int day = (int)Math.Floor(hours / 24), days = st.Chance.Between(LeastDays, MostDays), gone = since ? st.Chance.Below(days) : 0;
        double from = since ? (day - gone) * 24 - 6 : day * 24 + st.Chance.Between(13.0, 20.0), until = (day - gone + days) * 24 + st.Chance.Between(8.0, 11.0);
        foreach (Folk one in (ReadOnlySpan<Folk>)[who, Folks.Of(who).With])
        {
            if (one == Folk.None) continue;
            for (int k = st.Stays.Count - 1; k >= 0; k--)
                if (st.Stays[k].Who == one || st.Stays[k].Bed == bed && one == who) st.Stays.RemoveAt(k);
            st.Stays.Add(new Stay(one, from, until, one == who ? bed : bed + 1));
        }
    }

    // Whoever ought to be there and is not comes up the road, and whoever has stayed long enough goes down it; or, if the player has only just come near, all of them are where they would be by now.
    void Arrive(TavernState st, double hours)
    {
        bool fresh = st.People.Count == 0;
        if (fresh)
        {
            Lamps(st);
            Array.Clear(st.Stalls);
        }
        foreach (FolkKind kind in Folks.All)
        {
            if (Walks(kind.Who)) continue;
            bool due = Due(st, kind.Who, hours);
            if (kind.Who == Folk.Stranger)
            {
                ComesOrGoes(st, due, fresh);
                continue;
            }
            Guest? there = Find(kind.Who);
            if (due && there == null)
            {
                TavernSpot foot = AmberhollowPlan.Spots[road];
                var g = new Guest { Who = kind.Who, X = foot.X + st.Chance.Between(-7.0, 7.0), Y = foot.Y, Way = SpotWay.North, GoalX = foot.FromX, GoalY = foot.FromY, BackX = foot.X, BackY = foot.Y - 8 };
                st.People.Add(g);
                Next(st, g);
                if (fresh) Put(st, g);
            }
            else if (!due && there is { Going: false })
            {
                there.Going = true;
                if (there.There && there.For > 4) there.Stays = Math.Min(there.Stays, there.For + st.Chance.Between(1.0, 8.0));
            }
        }
        Stalls(st, fresh);
    }

    // Somebody is at once where they were on their way to, and has been for a while.
    void Put(TavernState st, Guest g)
    {
        (g.X, g.Y, g.Way, g.Step) = (g.ToX, g.ToY, g.ToWay, GuestStep.There);
        g.For = st.Chance.Between(0.0, 0.7) * g.Stays;
        if (g.Spot < 0) return;
        TavernSpot spot = AmberhollowPlan.Spots[g.Spot];
        (g.BackX, g.BackY) = ((spot.FromX + 0.5) * TS, (spot.FromY + 0.5) * TS);
        if (spot.Tabled && spot.Kind != TavernSpotKind.Alone) Fill(st, g);
    }
}
