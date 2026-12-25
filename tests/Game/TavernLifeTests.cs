// The life of the tavern (decision 0141), played alone: people come and go by the day, everybody gets where they are going, nobody shares a stool, whoever sits is served, lamps are lit as it grows dark, and a world saved and opened goes on as it would have.

using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TavernLifeTests
{
    /// <summary>The hollow alone, the player standing in its court.</summary>
    public static Play InTheCourt(int seed = 1, (int X, int Y)? at = null)
    {
        (World world, _) = TavernTests.Alone();
        return new Play(world, at ?? (37, 32), seed);
    }

    static (int Day, double Hour) Now(Play play) => (play.Session.Tavern.DayNo, play.Session.Tavern.Hour);

    [Test]
    public static void OfAnEveningTheHallIsFull()
    {
        var inside = new List<int>();
        var served = new List<double>();
        var where = new Dictionary<TavernSpotKind, int>();
        for (int seed = 1; seed <= 12; seed++)
        {
            Play play = InTheCourt(seed);
            play.Step(0.5);
            TavernState st = play.Session.Tavern.State!;
            for (int day = 0; day < 3; day++)
            {
                TavernViewTests.Turn(play.Session, 20 + day * 0.6);
                st.People.Clear();
                play.Step(60);
                (int x0, int y0, int x1, int y1) = AmberhollowPlan.Hall;
                inside.Add(st.People.Count(g => g.X >= x0 * 16 && g.X < (x1 + 1) * 16 && g.Y >= y0 * 16 && g.Y < (y1 + 1) * 16));
                Guest[] tabled = [.. st.People.Where(g => g.There && g.Spot >= 0 && AmberhollowPlan.Spots[g.Spot].Tabled && g.Who != Folk.Stranger)];
                served.Add(tabled.Count(g => g.Before != TavernServed.None) / Math.Max(1.0, tabled.Length));
                foreach (Guest g in st.People)
                    if (g.Spot >= 0) where[AmberhollowPlan.Spots[g.Spot].Kind] = where.GetValueOrDefault(AmberhollowPlan.Spots[g.Spot].Kind) + 1;
            }
        }
        Console.WriteLine($"  in the hall between eight and half past nine: {inside.Min()} to {inside.Max()}, {inside.Average():0.0} on the mean; {100 * served.Average():0} of 100 at tables have something before them");
        Console.WriteLine("  " + string.Join(", ", where.OrderByDescending(q => q.Value).Select(q => $"{q.Key} {q.Value / (double)inside.Count:0.0}")));
        Check.That(inside.Average() >= 13, $"Of an evening the hall is full ({inside.Average():0.0} on the mean).");
    }

    [Test]
    public static void PeopleLiveThere()
    {
        Play play = InTheCourt();
        Tavern tavern = play.Session.Tavern;
        play.Step(1);
        TavernState st = tavern.State!;
        Check.That(st != null, "Whoever comes near the tavern finds it.");
        var seen = new HashSet<Folk>();
        var stays = new HashSet<Stay>();
        double longest = 0;
        Folk lost = Folk.None;
        var walks = new Dictionary<Folk, double>();
        var count = new Dictionary<int, (int People, int Inside, int Seated, int Walking, int Served, int Tabled, int Times)>();
        var were = new Dictionary<Folk, (double X, double Y)>();
        int left = 0, came = 0;
        for (int second = 0; second < 2 * 1200; second++)
        {
            play.Step(1);
            int hour = (int)tavern.Hour, inside = 0, seated = 0, walking = 0, served = 0, tabled = 0;
            var at = new HashSet<int>();
            foreach (Stay stay in st!.Stays) stays.Add(stay);
            // Nobody but the Stranger is there all at once, or gone: they come up the road and go down it.
            foreach ((Folk who, (double x, double y)) in were)
                if (who != Folk.Stranger && tavern.Find(who) == null)
                {
                    left++;
                    Check.That(y > (AmberhollowPlan.High - 5) * 16, $"{who} goes down the road and does not vanish at {x / 16:0.0}, {y / 16:0.0} (day {tavern.DayNo}, {tavern.Hour:0.0}).");
                }
            foreach (Guest g in st.People)
                if (g.Who != Folk.Stranger && second > 0 && !were.ContainsKey(g.Who))
                {
                    came++;
                    Check.That(g.Y > (AmberhollowPlan.High - 5) * 16, $"{g.Who} comes up the road and is not there all at once at {g.X / 16:0.0}, {g.Y / 16:0.0}.");
                }
            were.Clear();
            foreach (Guest g in st.People) were[g.Who] = (g.X, g.Y);
            foreach (Guest g in st.People)
            {
                seen.Add(g.Who);
                if (g.Spot >= 0 && AmberhollowPlan.Spots[g.Spot].Kind != TavernSpotKind.Road) Check.That(at.Add(g.Spot), $"Nobody shares a place: {g.Who} at {AmberhollowPlan.Spots[Math.Max(0, g.Spot)].Kind}, day {tavern.DayNo}, {tavern.Hour:0.0}.");
                if (g.Step == GuestStep.Walks)
                {
                    walking++;
                    Check.That(TavernMap.WalksAt(g.X, g.Y), $"{g.Who} walks where feet go.");
                    walks[g.Who] = walks.GetValueOrDefault(g.Who) + 1;
                    if (walks[g.Who] > longest) (longest, lost) = (walks[g.Who], g.Who);
                    if (walks[g.Who] is 60) Console.WriteLine($"  {g.Who} still walks at {g.X / 16:0.0}, {g.Y / 16:0.0}, on the way to {g.GoalX}, {g.GoalY} ({(g.Spot < 0 ? "no place" : AmberhollowPlan.Spots[g.Spot].Kind.ToString())})");
                }
                else walks[g.Who] = 0;
                int tx = (int)(g.X / 16), ty = (int)(g.Y / 16);
                if (tx >= AmberhollowPlan.Hall.X0 && tx <= AmberhollowPlan.Hall.X1 && ty >= AmberhollowPlan.Hall.Y0 && ty <= AmberhollowPlan.Hall.Y1) inside++;
                if (g.There && g.Spot >= 0 && AmberhollowPlan.Spots[g.Spot].Sits) seated++;
                if (g.There && g.Spot >= 0 && AmberhollowPlan.Spots[g.Spot].Tabled && AmberhollowPlan.Spots[g.Spot].Kind != TavernSpotKind.Alone)
                {
                    tabled++;
                    if (g.Before != TavernServed.None) served++;
                }
            }
            var c = count.GetValueOrDefault(hour);
            count[hour] = (c.People + st.People.Count, c.Inside + inside, c.Seated + seated, c.Walking + walking, c.Served + served, c.Tabled + tabled, c.Times + 1);
        }
        foreach ((int hour, var c) in count.OrderBy(q => q.Key))
            Console.WriteLine($"  at {hour,2}: {(double)c.People / c.Times,5:0.0} there, {(double)c.Inside / c.Times,5:0.0} in the hall, {(double)c.Seated / c.Times,5:0.0} sit, {(double)c.Walking / c.Times,5:0.0} walk; {100.0 * c.Served / Math.Max(1, c.Tabled),4:0} of 100 at tables have something before them");
        Console.WriteLine($"  {seen.Count} different people in two days, {stays.Count} beds taken, {stays.Average(q => (q.Until - q.From) / 24):0.0} days on the mean; the longest walk took {longest} s ({lost}); {came} came up the road and {left} went down it");
        Check.That(longest < 90, $"Nobody walks for ever ({lost}, {longest} s).");
    }

    [Test]
    public static void WhoeverTradesLaysTheirThingsOutAndHasThemAwayBeforeDusk()
    {
        int laid = 0, hours = 0, manned = 0, times = 0, late = 0, shifts = 0;
        double last = 0;
        var who = new HashSet<Folk>();
        for (int seed = 1; seed <= 8; seed++)
        {
            Play play = InTheCourt(seed);
            Tavern tavern = play.Session.Tavern;
            play.Step(1);
            TavernState st = tavern.State!;
            Folk[] before = [.. st.Stalls];
            for (int second = 0; second < 2 * 1200; second++)
            {
                play.Step(1);
                double hour = tavern.Hour;
                for (int k = 0; k < Tavern.StallCount; k++)
                {
                    Folk keeps = tavern.Keeps(k);
                    if (hour is >= 10.5 and < 16)
                    {
                        hours++;
                        if (keeps != Folk.None) laid++;
                    }
                    if (keeps != before[k] && keeps != Folk.None && before[k] != Folk.None) Check.That(false, $"A stall is bare before the next lays theirs out ({before[k]}, {keeps}).");
                    if (keeps != before[k] && keeps != Folk.None) times++;
                    if (keeps != before[k] && keeps == Folk.None && hour is > 11 and < 15.4) shifts++;
                    before[k] = keeps;
                    if (keeps == Folk.None) continue;
                    who.Add(keeps);
                    if (hour is >= Tavern.StallsUntil or < Tavern.StallsFrom)
                    {
                        late++;
                        last = Math.Max(last, hour);
                    }
                    Check.That(Tavern.Sells(keeps) && tavern.Find(keeps) != null, $"What lies on a stall is somebody's who trades and is there ({keeps}, {hour:0.0}).");
                    Check.That(hour is >= Tavern.StallsFrom - 0.1 and < 19, $"What lies there is away before dusk ({keeps}, day {tavern.DayNo}, {hour:0.0}).");
                    if (tavern.At(FirstStall(k)) is { There: true } stands)
                    {
                        Check.That(stands.Who == keeps || stands.For < 3, $"Nobody stands behind another's things ({stands.Who}, {keeps}).");
                        if (hour is >= 10.5 and < 16) manned++;
                    }
                }
                Check.That(st.Stalls[0] == Folk.None || st.Stalls[0] != st.Stalls[1], "Nobody has both stalls.");
            }
        }
        Console.WriteLine($"  between half past ten and four a stall is laid out {100.0 * laid / hours:0} of 100, and somebody stands behind it {100.0 * manned / hours:0}; {times} times in 16 days, {shifts} packed up for the next, {who.Count} different traders; the last thing was away at {last:0.0}");
        Check.That(laid > hours * 0.6, "By day there is something to look at on the stalls.");
        Check.Equal(6, who.Count, "Each of the six who trade has had a stall.");
    }

    [Test]
    public static void WhereverOneSitsOneIsAskedAndServed()
    {
        TavernSpot[] spots = AmberhollowPlan.Spots;
        double longest = 0, asks = 0;
        int seats = 0, slow = 0;
        string worst = "", slowly = "";
        foreach (double hour in (double[])[13.5, 20.6])
            for (int seat = 0; seat < spots.Length; seat++)
            {
                TavernSpot spot = spots[seat];
                if (!spot.Sits || !spot.Tabled || spot.Kind is TavernSpotKind.Alone or TavernSpotKind.Dare) continue;
                Play play = InTheCourt(seat + 3);
                Tavern tavern = play.Session.Tavern;
                play.Step(0.2);
                TavernState st = tavern.State!;
                TavernViewTests.Turn(play.Session, hour);
                st.People.Clear();
                play.Step(2);
                st.People.RemoveAll(g => g.Spot == seat);
                play.Stand(spot.FromX + 0.5, spot.FromY + 0.5);
                play.Step(0.1);
                string what = $"{spot.Kind} in {spot.Group} at {spot.X / 16:0.0}, {spot.Y / 16:0.0}, {hour:0}h";
                Check.That(tavern.Use(new TavernUse(TavernThing.Seat, seat, spot.X, spot.Y, 16, 14)), $"One sits down there ({what}).");
                double asked = 0, waits = 0;
                for (; asked < 90 && st.You.AskedFor <= 0; asked += 0.25) play.Step(0.25);
                Check.That(st.You.AskedFor > 0, $"Somebody comes and asks ({what}).");
                st.You.Ordered = TavernServed.Stew;
                for (; waits < 90 && st.You.Before == TavernServed.None; waits += 0.25) play.Step(0.25);
                if (st.You.Before == TavernServed.None) Console.WriteLine($"  nothing comes: {what}");
                Check.That(st.You.Before != TavernServed.None, $"What was ordered comes ({what}).");
                seats++;
                if (waits > 40) slow++;
                if (waits > longest) (longest, worst) = (waits, what);
                if (asked > asks) (asks, slowly) = (asked, what);
            }
        Console.WriteLine($"  {seats} seats: asked after {asks:0} s at the most ({slowly}), served after {longest:0} s at the most ({worst}); {slow} had to wait longer than 40 s");
        Check.That(longest < 60, $"Nobody waits a minute for their stew ({longest:0} s, {worst}).");
    }

    [Test]
    public static void NobodyIsStuckHoweverThePlayerGetsInTheirWay()
    {
        int seeds = Environment.GetEnvironmentVariable("SANDBOX_MEASURE") == "1" ? 24 : 4;
        double longest = 0, still = 0;
        string worst = "", stillest = "";
        for (int seed = 1; seed <= seeds; seed++)
        {
            Play play = InTheCourt(seed + 40);
            Tavern tavern = play.Session.Tavern;
            play.Step(1);
            TavernState st = tavern.State!;
            var luck = new global::Engine.Mulberry32((uint)seed * 77);
            var walks = new Dictionary<Folk, double>();
            var stands = new Dictionary<Folk, (double X, double Y, double For)>();
            double next = 0;
            for (double t = 0; t < 1.5 * 1200; t += 0.5)
            {
                if (t >= next && st.You.Seat < 0)
                {
                    // Before somebody who is on their way, or anywhere at all; and now and then down on a seat.
                    next = t + luck.Between(2.0, 9.0);
                    Guest[] ways = [.. st.People.Where(static g => g.Step == GuestStep.Walks)];
                    Guest? way = ways.Length > 0 && luck.Chance(0.7) ? ways[luck.Below(ways.Length)] : null;
                    int seat = luck.Below(AmberhollowPlan.Spots.Length);
                    TavernSpot spot = AmberhollowPlan.Spots[seat];
                    if (way != null && TavernMap.WalksAt(way.X + 10, way.Y)) play.Player.StandAt(way.X + 10, way.Y);
                    else if (spot is { Sits: true, Kind: not (TavernSpotKind.Alone or TavernSpotKind.Dare or TavernSpotKind.Bed or TavernSpotKind.Bard) } && tavern.At(seat) == null)
                    {
                        play.Stand(spot.FromX + 0.5, spot.FromY + 0.5).Step(0.1);
                        tavern.Use(new TavernUse(TavernThing.Seat, seat, spot.X, spot.Y, 16, 14));
                    }
                    else
                    {
                        int x = luck.Below(AmberhollowPlan.Wide), y = luck.Below(AmberhollowPlan.High);
                        if (TavernMap.Walks(x, y)) play.Stand(x + 0.5, y + 0.5);
                    }
                }
                else if (st.You.Seat >= 0 && t >= next + 12)
                {
                    play.Walk(0, 1).Step(0.3);
                    play.Walk(0, 0);
                }
                play.Step(0.5);
                foreach (Guest g in st.People)
                {
                    walks[g.Who] = g.Step == GuestStep.Walks ? walks.GetValueOrDefault(g.Who) + 0.5 : 0;
                    if (walks[g.Who] > longest) (longest, worst) = (walks[g.Who], $"{g.Who} on the way to {(g.Spot < 0 ? "no place" : AmberhollowPlan.Spots[g.Spot].Kind.ToString())}, at {g.X / 16:0.0}, {g.Y / 16:0.0}, seed {seed}, {tavern.Hour:0.0}h");
                    (double sx, double sy, double sf) = stands.GetValueOrDefault(g.Who);
                    bool same = g.Step == GuestStep.Walks && Math.Abs(g.X - sx) + Math.Abs(g.Y - sy) < 6;
                    stands[g.Who] = same ? (sx, sy, sf + 0.5) : (g.X, g.Y, 0);
                    if (same && sf + 0.5 > still) (still, stillest) = (sf + 0.5, $"{g.Who} at {g.X / 16:0.0}, {g.Y / 16:0.0}, seed {seed}, {tavern.Hour:0.0}h");
                }
            }
        }
        Console.WriteLine($"  the longest way took {longest:0.0} s ({worst}); the longest anybody got nowhere was {still:0.0} s ({stillest})");
        Check.That(still < 4 && longest < 80, $"Nobody is stuck ({still:0.0} s, {stillest}; {longest:0.0} s, {worst}).");
    }

    static int FirstStall(int k) => Array.FindIndex(AmberhollowPlan.Spots, p => p.Kind == TavernSpotKind.Stall && p.Group == $"stall-{k}");
}
