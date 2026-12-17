// A walk through every biome of the world and back (decisions 0048 and 0051): out from the start, straight through
// the band of rimstone as a gate's passage would go, then on open ground of the ring only, through mossdeep and
// over its border into cinderways, to a tile beside the great wall's face; saved as it goes, closed and opened
// again at the far end, and home the same way. Every chunk is what a fresh plan makes; no tick does more work
// than its bound; generation never makes a chunk past what its arithmetic says it can reach.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class WorldWalkTests
{
    const int TS = World.TS;

    /// <summary>How far from the centre, in tiles, generation can reach from the farthest open ground (decision 0048).</summary>
    public static double Reach(WorldTables tables) =>
        tables.Zones[^2].Outer + WorldShape.Warp + Math.Sqrt(2) * ((Generation.Around + 1) * Chunk.Size - 1);

    // A way on foot over open ground of the ring: from mossdeep near the ring's inner edge, over the ring's first
    // border into cinderways, to a tile beside the great wall's deeprock. Found by a search over the chunks a fresh
    // plan makes round the border; nothing is dug.
    static List<(int X, int Y)> RingWay(Plan plan)
    {
        int ring = plan.Rules.Zones.Count - 2, mossdeep = plan.Rules.IndexOf("mossdeep"), cinderways = plan.Rules.IndexOf("cinderways");
        ZoneRule zone = plan.Rules.Zones[ring];
        (int bx, int by) = Bearing.Point(plan.Map.TurnOf(ring), (zone.Inner + zone.Outer) / 2.0);
        int cx0 = Num.FloorDiv(bx, Chunk.Size) - 9, cy0 = Num.FloorDiv(by, Chunk.Size) - 9;
        var world = new World(plan.Seed);
        for (int cy = cy0; cy < cy0 + 18; cy++)
            for (int cx = cx0; cx < cx0 + 18; cx++)
                world.AddChunk(ChunkGen.Make(plan, cx, cy));
        bool Open(int x, int y) => world.ChunkAt(x, y) != null && (global::Game.Sim.Collision.At(world, x, y) & Layers.Feet) == 0;
        bool Near(int x, int y) => (long)x * x + (long)y * y < (long)(zone.Inner + 16) * (zone.Inner + 16);

        // Breadth first from every open tile of mossdeep near the ring's inner edge.
        var from = new Dictionary<(int, int), (int, int)>();
        var edge = new Queue<(int X, int Y)>();
        for (int y = cy0 * Chunk.Size; y < (cy0 + 18) * Chunk.Size; y++)
            for (int x = cx0 * Chunk.Size; x < (cx0 + 18) * Chunk.Size; x++)
                if (Open(x, y) && Near(x, y) && plan.Map.At(x, y).Biome == mossdeep)
                {
                    from[(x, y)] = (x, y);
                    edge.Enqueue((x, y));
                }
        while (edge.Count > 0)
        {
            (int x, int y) = edge.Dequeue();
            bool beside = new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Any(d => world.GetTile(TileLayer.Wall, x + d.Item1, y + d.Item2) == Tiles.DeeprockWall);
            if (beside && plan.Map.At(x, y).Biome == cinderways)
            {
                var way = new List<(int X, int Y)> { (x, y) };
                while (from[way[^1]] != way[^1]) way.Add(from[way[^1]]);
                way.Reverse();
                return way;
            }
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                if (Open(x + dx, y + dy) && from.TryAdd((x + dx, y + dy), (x, y))) edge.Enqueue((x + dx, y + dy));
        }
        return [];
    }

    [Test]
    public static void GenerationFromTheRingNeverReachesPast418()
    {
        // The farthest open ground is the ring's outer edge moved out by the warp; from there chunks are made out to
        // Generation.Around chunks each way, whose farthest tiles are (Around + 1)·16 − 1 along each axis.
        Check.Equal(328.0, WorldTables.Game.Zones[^2].Outer + WorldShape.Warp, "The farthest open ground is 328 tiles out.");
        Check.Equal(63, (Generation.Around + 1) * Chunk.Size - 1, "Generation reaches 63 tiles each way from the player's tile.");
        double reach = Reach(WorldTables.Game);
        Check.That(reach > 410 && reach <= 418, $"So it never makes a chunk past 418 tiles from the centre ({reach:0.0}): outer biomes past 440 would never have been made.");
        Check.That(WorldTables.Game.Biomes.Where(b => b.Zone == WorldTables.Game.Zones[^1].Name).All(b => b.Open == null), "The great wall never opens, so nothing past the ring is open ground.");
    }

    [Test]
    public static void WalkingThroughEveryBiomeAndBackSavesAndComesBackAsItWas()
    {
        using var temp = new TempFolder("walk");
        var storage = new Storage(temp.Folder);
        OpenedWorld opened = SavedGame.Begin(storage, 1, "walk");
        GameSession s = opened.Session;
        Saving saving = opened.Saving;
        var regions = (Regions)s.Keeping.Keeper;
        Plan plan = s.Generation.Plan!;
        List<(int X, int Y)> way = RingWay(plan);
        Check.That(way.Count > 50, $"There is a way on foot over the ring's open ground, from mossdeep over its border into cinderways and on to the great wall ({way.Count} tiles).");

        var ticks = new List<double>();
        var biomes = new HashSet<int>();
        int mostReads = 0, mostLoaded = 0, mostMade = 0, mostPlots = 0, saves = 0;
        var watch = new System.Diagnostics.Stopwatch();
        int tick = 0;
        void To(double tx, double ty)
        {
            double x0 = s.Player.Body.X, y0 = s.Player.Body.Y, dx = (tx + 0.5) * TS - x0, dy = (ty + 0.5) * TS - y0;
            int steps = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(dx * dx + dy * dy) / (Player.Speed * GameSession.Tick)));
            for (int i = 1; i <= steps; i++)
            {
                if (++tick % 240 == 0)
                {
                    // A save every four seconds of play, on the worker; the test plays faster than that, so it waits
                    // for the last to finish first, a wait that is no tick's work.
                    while (saving.Busy) Thread.Sleep(1);
                    if (saving.Begin()) saves++;
                }
                int readsBefore = regions.Reads, madeBefore = s.Generation.Made + s.Keeping.BroughtBack, plotsBefore = s.Generation.Plan!.Plots.Planned;
                watch.Restart();
                s.Player.StandAt(x0 + dx * i / steps, y0 + dy * i / steps);
                s.Input = default;
                s.Step();
                ticks.Add(watch.Elapsed.TotalMilliseconds);
                saving.Poll();
                mostReads = Math.Max(mostReads, regions.Reads - readsBefore);
                mostMade = Math.Max(mostMade, s.Generation.Made + s.Keeping.BroughtBack - madeBefore);
                mostPlots = Math.Max(mostPlots, s.Generation.Plan!.Plots.Planned - plotsBefore);
                mostLoaded = Math.Max(mostLoaded, s.World.ChunkCount);
                biomes.Add(plan.Map.At(Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS)).Biome);
            }
        }
        void Unchanged(GameSession session, string where)
        {
            var fresh = new Plan(1);
            foreach (Chunk chunk in session.World.Chunks)
            {
                Chunk made = ChunkGen.Make(fresh, chunk.Cx, chunk.Cy);
                for (int layer = 0; layer < Chunk.Layers; layer++)
                    if (!chunk.Tiles((TileLayer)layer).AsSpan().SequenceEqual(made.Tiles((TileLayer)layer)))
                        Check.That(false, $"{where}, the chunk ({chunk.Cx}, {chunk.Cy}) is what a fresh plan makes.");
            }
        }

        // Out: straight through the band, then the way over the ring.
        foreach ((int x, int y) in way) To(x, y);
        Check.That(new[] { "hollows", "rimstone", "mossdeep", "cinderways" }.All(b => biomes.Contains(plan.Rules.IndexOf(b))),
            $"The walk went through every biome that has ground or a band to cross ({biomes.Count}).");
        (int fx, int fy) = way[^1];
        Check.That(new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Any(d => s.World.GetTile(TileLayer.Wall, fx + d.Item1, fy + d.Item2) == Tiles.DeeprockWall),
            $"It ends beside the great wall's face ({fx}, {fy}).");
        Unchanged(s, "At the far end");
        double farthest = s.Generation.Farthest;
        SaveResult far = saving.SaveNow();
        Check.That(far.Done && saves >= 10, $"The world was saved as it went ({saves} saves) and at the far end: {far.Problem}");

        // Closed and opened again at the far end, then home the same way.
        opened.Dispose();
        opened = SavedGame.Open(storage, "walk", 2);
        (s, saving, regions) = (opened.Session, opened.Saving, (Regions)opened.Session.Keeping.Keeper);
        Check.Equal((fx, fy), (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS)), "Opened again, the player is where they were left.");
        for (int i = way.Count - 1; i >= 0; i--) To(way[i].X, way[i].Y);
        To(0, 0);
        Unchanged(s, "Back home");
        Check.That(saving.SaveNow().Done, "And saved on coming home.");
        farthest = Math.Max(farthest, s.Generation.Farthest);
        opened.Dispose();

        ticks.Sort();
        double mean = ticks.Average(), p99 = ticks[(int)(ticks.Count * 0.99)];
        Console.WriteLine($"  walking every biome: {ticks.Count} ticks, mean {mean:0.000} ms, 99% {p99:0.00} ms, most {ticks[^1]:0.00} ms; " +
            $"{mostMade} chunks made or brought back in a tick at most, {mostPlots} plots planned, {mostReads} region reads, {mostLoaded} loaded; farthest chunk made {farthest:0.0} tiles out");
        // The work is counted, which does not flake; the time has bounds far above what it takes, for a slow machine.
        int ring = (2 * Generation.AtOnce + 1) * (2 * Generation.AtOnce + 1);
        Check.That(mostMade <= ring + Generation.PerTick, $"No tick made or brought back more than the chunks next to the player and {Generation.PerTick} more ({mostMade}).");
        // One region file a tick, or two where the two chunks a tick brings back in their turn lie in two regions
        // neither yet read: coming home diagonally to the centre, where the four region files of the world inside the
        // great wall meet. Holding it to one would make when a chunk enters depend on what was read, which saved,
        // loaded and played on must not.
        Check.That(mostReads <= Generation.PerTick, $"No tick read more region files from the disk than the chunks it brings back in their turn ({mostReads}).");
        Check.That(mostPlots <= 4, $"No tick planned more than four plots ({mostPlots}): they are planned ahead of the chunks that need them.");
        Check.That(mostLoaded <= (2 * Keeping.Loaded + 1) * (2 * Keeping.Loaded + 1), $"The world held the ring round the player and no more ({mostLoaded} chunks).");
        Check.That(farthest <= Reach(WorldTables.Game), $"Generation never made a chunk past {Reach(WorldTables.Game):0} tiles from the centre ({farthest:0.0}).");
        // And the counter counts: standing at the far end, chunks were made at least Generation.Around chunks further
        // out, along the axis the end is furthest along (the review of milestone 12, M3).
        double end = Math.Sqrt((double)fx * fx + (double)fy * fy);
        Check.That(farthest >= end + Generation.Around * Chunk.Size,
            $"The farthest chunk counted ({farthest:0.0} tiles out) lies at least {Generation.Around * Chunk.Size} tiles past the walk's far end ({end:0.0}).");
        Check.That(mean < 3, $"A tick takes {mean:0.000} ms on the mean, walking every biome and saving.");
        Check.That(p99 < 25, $"And 99 ticks in 100 take under 25 ms ({p99:0.00} ms).");
    }
}
