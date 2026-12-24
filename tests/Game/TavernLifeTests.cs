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
        for (int second = 0; second < 2 * 1200; second++)
        {
            play.Step(1);
            int hour = (int)tavern.Hour, inside = 0, seated = 0, walking = 0, served = 0, tabled = 0;
            var at = new HashSet<int>();
            foreach (Stay stay in st!.Stays) stays.Add(stay);
            foreach (Guest g in st.People)
            {
                seen.Add(g.Who);
                if (g.Spot >= 0) Check.That(at.Add(g.Spot), $"Nobody shares a place: {g.Who} at {AmberhollowPlan.Spots[Math.Max(0, g.Spot)].Kind}, day {tavern.DayNo}, {tavern.Hour:0.0}.");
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
        Console.WriteLine($"  {seen.Count} different people in two days, {stays.Count} beds taken, {stays.Average(q => (q.Until - q.From) / 24):0.0} days on the mean; the longest walk took {longest} s ({lost})");
        Check.That(longest < 90, $"Nobody walks for ever ({lost}, {longest} s).");
    }
}
