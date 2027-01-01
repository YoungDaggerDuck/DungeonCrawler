// What the spawn director may cost (decisions 0051, 0062 and 0074): a beat tries at most three places and one aimed at
// a natural place, and floods at most once, and nothing is tried between beats, counted, which does not flake; the slowest beat is printed. Beats just after
// an opening, when the plots a structure's line asks are not yet planned, are counted too. Asking which structure a
// tile is in allocates nothing.

using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SpawnCostTests
{
    // A line that comes only inside a barrow, then the game's lines, all with rolls of 1 and no wait: a beat that does all
    // it can, asking which structure each place is in.
    static readonly WorldTables Eager = WorldTables.Game with
    {
        Spawns = [new() { Creature = "mossback", Biome = "", Structure = "barrow", GroupMost = 3, OneIn = 1, Cap = 8, Crowd = 8 },
            .. Spawns.All.Select(r => r with { OneIn = 1, After = 0 })],
    };

    // Steps a session, holding each beat to its counts, and lets go what came so that every beat has work; gives back the
    // beats, the slowest beat's tick and the mean of the rest, in ms.
    static (int Beats, double Slowest, double Mean) Measure(GameSession s, int ticks)
    {
        var watch = new System.Diagnostics.Stopwatch();
        double slowest = 0, others = 0;
        int beats = 0;
        for (int t = 0; t < ticks; t++)
        {
            int tried = s.Spawning.Tried, flooded = s.Spawning.Flooded, aimed = s.Spawning.Aimed;
            watch.Restart();
            s.Step();
            double ms = watch.Elapsed.TotalMilliseconds;
            bool beat = s.TickNo % Spawning.Every == Spawning.Offset;
            int triedNow = s.Spawning.Tried - tried, floodedNow = s.Spawning.Flooded - flooded, aimedNow = s.Spawning.Aimed - aimed;
            if (beat)
            {
                beats++;
                slowest = Math.Max(slowest, ms);
                if (triedNow > Spawning.Tries || aimedNow > 1 || floodedNow > 1)
                    Check.That(false, $"A beat tries at most {Spawning.Tries} places ({triedNow}) and one aimed ({aimedNow}), and floods at most once ({floodedNow}).");
            }
            else if (s.TickNo % Spawning.Every == (Spawning.Offset + Spawning.Every / 2) % Spawning.Every)
            {
                // The round of the insects and small animals (decision 0270), halfway between two beats.
                others += ms;
                if (triedNow != 0 || aimedNow != 0 || floodedNow > Spawning.SmallAimed + Spawning.SmallTries) Check.That(false, $"The small ones' round floods no more than once a try ({floodedNow}).");
            }
            else
            {
                others += ms;
                if (triedNow != 0 || floodedNow != 0 || aimedNow != 0) Check.That(false, "Nothing is tried between beats.");
            }
            foreach (Mob mob in s.Mobs.All.Where(m => m.Roaming).ToList()) s.Mobs.LetGo(mob);
        }
        return (beats, slowest, others / Math.Max(1, ticks - beats));
    }

    [Test]
    public static void ABeatTriesAtMostThreePlacesAndOneAimedAndFloodsAtMostOnce()
    {
        using var temp = new TempFolder("spawn-cost");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "cost", tables: Eager);
        GameSession s = first.Session;
        Plan plan = s.Generation.Plan!;
        Laid barrow = plan.PlacedIn(-400, -400, 400, 400).First(l => l.Kind == plan.Structures.IndexOf("barrow"));
        s.Player.StandAt((barrow.Go.X - 36 + 0.5) * World.TS, (barrow.Go.Y + 0.5) * World.TS);
        s.Step();
        while (s.Generation.Waiting > 0) s.Step();
        (int beats, double slowest, double mean) = Measure(s, 3_000);
        Console.WriteLine($"  spawning: {beats} beats beside a barrow in mossdeep; the slowest beat's tick {slowest:0.00} ms, other ticks {mean:0.000} ms on the mean; " +
            $"{s.Spawning.Tried} tried, {s.Spawning.Aimed} aimed at a place, {s.Spawning.Flooded} flooded, {s.Spawning.Came} came");
        Check.That(s.Spawning.Came > 0 && s.Spawning.Flooded > 0, "Creatures came, and places were flooded.");
        Check.That(first.Saving.SaveNow().Done, "It is saved.");
        first.Dispose();

        // A world opened again has the plots round the player planned as it opens (Generation.PlanAround): no beat after it has to.
        using OpenedWorld again = SavedGame.Open(storage, "cost", 2, Eager);
        GameSession o = again.Session;
        int plannedAtOpening = o.Generation.Plan!.Plots.Planned;
        (beats, slowest, mean) = Measure(o, 600);
        Console.WriteLine($"  spawning: {beats} beats just after an opening ({plannedAtOpening} plots planned at opening, {o.Generation.Plan.Plots.Planned} after); " +
            $"the slowest beat's tick {slowest:0.00} ms, other ticks {mean:0.000} ms on the mean");
        Check.That(plannedAtOpening > 0, "Plots are planned as the world opens.");
        Check.Equal(plannedAtOpening, o.Generation.Plan.Plots.Planned - o.Generation.PlannedAhead, "The plots a structure's line asks of are planned as the world opens, and none in a beat: what more there are, the world's making planned ahead.");

        // Which structure a tile is in, asked again of a plot planned, makes nothing.
        Plan p = o.Generation.Plan;
        int kind = p.StructureAt(barrow.Go.X, barrow.Go.Y);
        Check.Equal(p.Structures.IndexOf("barrow"), kind, "The barrow's own tile is in the barrow.");
        Check.Equal(-1, p.StructureAt(barrow.X - 3, barrow.Y - 3), "A tile outside every structure is in none.");
        long before = GC.GetAllocatedBytesForCurrentThread();
        int found = 0;
        for (int i = 0; i < 1000; i++) found += p.StructureAt(barrow.Go.X + i % 5, barrow.Go.Y) >= 0 ? 1 : 0;
        Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, "Asking which structure a tile is in allocates nothing.");
        Check.That(found > 0, "(And it was asked.)");
    }
}
