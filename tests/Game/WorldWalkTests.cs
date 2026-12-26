// A walk through every biome of the world and every kind of structure, and back (decisions 0048, 0051 and 0052 to
// 0054): out from the start by a shrine to a gate, through its seal, broken as the next pick will break it, along its
// way through the band of rimstone into the ring, on open ground of the ring only by its nearest shrine, barrow and
// warren, to a tile of cinderways beside the great wall's face; saved as it goes, closed and opened again at the far
// end, and home the same way. Every chunk is what a fresh plan makes; no tick does more work
// than its bound; generation never makes a chunk past what its arithmetic says it can reach. The spawn director runs
// with the game's own lines (decision 0062): every creature it brings comes in the band round the player, and how
// many come a minute in each felt biome is printed for the owner, asserting nothing of it.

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

    // The walk's way on foot: from the start to the nearest shrine of the first area; to the nearest gate's hall; through
    // its seal, broken as the next pick will break it, and out along its way through the band into the ring; to the
    // nearest shrine, barrow and warren of the ring in turn, each the nearest of those left; and on to a tile of
    // cinderways beside the great wall's deeprock. Found by searches over the whole world a fresh plan makes inside
    // the great wall, its seal broken; nothing else is dug. Gives the way, the seal, and the structures it goes into.
    static (List<(int X, int Y)> Way, (int X, int Y) Seal, List<Laid> Visits) Route(Plan plan)
    {
        int far = plan.Rules.Zones[^1].Inner + (int)WorldShape.Warp + Chunk.Size, chunks = far / Chunk.Size + 1;
        var world = new World(plan.Seed);
        for (int cy = -chunks; cy < chunks; cy++)
            for (int cx = -chunks; cx < chunks; cx++)
                world.AddChunk(ChunkGen.Make(plan, cx, cy));
        var way = new List<(int X, int Y)>();
        var visits = new List<Laid>();
        (int X, int Y) at = plan.Start;
        void To((int X, int Y) to)
        {
            way.AddRange(Hands.WayTo(world, at, (x, y) => (x, y) == to, furthest: 4000) ?? throw new InvalidOperationException($"No way on foot from ({at.X}, {at.Y}) to ({to.X}, {to.Y})."));
            at = to;
        }
        Laid Nearest(IEnumerable<Laid> placed) => placed.OrderBy(l => global::Engine.Nearest.Far(l.Go.X, l.Go.Y, at.X, at.Y)).First();

        int shrine = plan.Structures.IndexOf("shrine");
        visits.Add(Nearest(plan.Placed.Where(l => l.Kind == shrine)));
        To(visits[^1].Go);
        Key gate = plan.Keys.OrderBy(k => global::Engine.Nearest.Far(k.Laid.Go.X, k.Laid.Go.Y, at.X, at.Y)).First();
        visits.Add(gate.Laid);
        To(gate.Laid.Go);
        (int X, int Y) seal = (gate.Outer.X, gate.Outer.Y);
        for (int k = 1; gate.Laid.At(seal.X, seal.Y) is not { Wall: Tiles.RimstoneWall }; k++) seal = (gate.Outer.X - gate.Outer.Dx * k, gate.Outer.Y - gate.Outer.Dy * k);
        world.SetTile(TileLayer.Wall, seal.X, seal.Y, Tiles.None);
        To(gate.End);

        List<Laid> ring = plan.PlacedIn(-far, -far, far, far).Where(l => plan.Map.At(l.Go.X, l.Go.Y).Zone != 0).ToList();
        var left = new HashSet<int> { shrine, plan.Structures.IndexOf("barrow"), plan.Structures.IndexOf("warren") };
        while (left.Count > 0)
        {
            Laid next = Nearest(ring.Where(l => left.Contains(l.Kind)));
            left.Remove(next.Kind);
            visits.Add(next);
            To(next.Go);
        }
        int cinderways = plan.Rules.IndexOf("cinderways");
        way.AddRange(Hands.WayTo(world, at, (x, y) => plan.Map.At(x, y).Biome == cinderways &&
            new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Any(d => world.GetTile(TileLayer.Wall, x + d.Item1, y + d.Item2) == Tiles.DeeprockWall), furthest: 4000)
            ?? throw new InvalidOperationException("No way on foot to the great wall's face in cinderways."));
        return (way, seal, visits);
    }

    [Test]
    public static void GenerationFromTheRingNeverReachesPast440()
    {
        // The farthest open ground is the ring's outer edge moved out by the warp; from there chunks are made out to
        // Generation.Around chunks each way, whose farthest tiles are (Around + 1)·16 − 1 along each axis.
        Check.Equal(328.0, WorldTables.Game.Zones[^2].Outer + WorldShape.Warp, "The farthest open ground is 328 tiles out.");
        Check.Equal(79, (Generation.Around + 1) * Chunk.Size - 1, "Generation reaches 79 tiles each way from the player's tile (a chunk more since decision 0151).");
        double reach = Reach(WorldTables.Game);
        Check.That(reach > 430 && reach <= 440, $"So it never makes a chunk past 440 tiles from the centre ({reach:0.0}): outer biomes past 440 would never have been made.");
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
        // The way is found with a plan of its own, so that the session's plots are planned as the walk comes to them.
        (List<(int X, int Y)> way, (int X, int Y) seal, List<Laid> visits) = Route(new Plan(plan.Seed));
        Check.That(way.Count > 300, $"There is a way on foot from the start through a gate to a shrine, a barrow and a warren of the ring and on to the great wall ({way.Count} tiles).");
        Check.Equal(4, visits.Select(l => l.Kind).Distinct().Count(), $"It goes into a structure of every kind ({string.Join(", ", visits.Select(l => plan.Structures.All[l.Kind].Kind.Name))}).");

        var ticks = new List<double>();
        var biomes = new HashSet<int>();
        int mostReads = 0, mostLoaded = 0, mostMade = 0, mostPlots = 0, saves = 0, inTurn = 0, plotsPlanned = 0;
        // Ticks the player spent where each biome is felt, and creatures brought where each is felt.
        var feltTicks = new Dictionary<int, int>();
        var cameIn = new Dictionary<int, int>();
        int came = 0;
        var watch = new System.Diagnostics.Stopwatch();
        int tick = 0;
        void To(double tx, double ty)
        {
            // The gate's seal is broken as the player comes to it, as the next pick will break it.
            if ((tx, ty) == seal && s.World.GetTile(TileLayer.Wall, seal.X, seal.Y) == Tiles.RimstoneWall) s.World.SetTile(TileLayer.Wall, seal.X, seal.Y, Tiles.None);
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
                int readsBefore = regions.Reads, madeBefore = s.Generation.Made + s.Keeping.BroughtBack, plotsBefore = s.Generation.Plan!.Plots.Planned, turnBefore = s.Generation.PlannedInTurn;
                int nextMob = s.Mobs.NextId;
                watch.Restart();
                s.Player.StandAt(x0 + dx * i / steps, y0 + dy * i / steps);
                s.Input = default;
                s.Step();
                ticks.Add(watch.Elapsed.TotalMilliseconds);
                (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
                int here = s.Felt.At(px, py);
                feltTicks[here] = feltTicks.GetValueOrDefault(here) + 1;
                for (int m = s.Mobs.All.Count - 1; m >= 0 && s.Mobs.All[m].Id >= nextMob; m--)
                {
                    Mob mob = s.Mobs.All[m];
                    if (!mob.Roaming) continue;
                    (int mx, int my) = (Num.FloorToInt(mob.Body.X / TS), Num.FloorToInt(mob.Body.Y / TS));
                    int apart = Math.Max(Math.Abs(mx - px), Math.Abs(my - py));
                    if (apart < Spawning.Near || apart > Spawning.Far)
                        Check.That(false, $"A {mob.Kind.Name} came at ({mx}, {my}), {apart} tiles from the player: in the band of {Spawning.Near} to {Spawning.Far}.");
                    cameIn[here] = cameIn.GetValueOrDefault(here) + 1;
                    came++;
                }
                saving.Poll();
                mostReads = Math.Max(mostReads, regions.Reads - readsBefore);
                mostMade = Math.Max(mostMade, s.Generation.Made + s.Keeping.BroughtBack - madeBefore);
                mostPlots = Math.Max(mostPlots, s.Generation.Plan!.Plots.Planned - plotsBefore);
                plotsPlanned += s.Generation.Plan!.Plots.Planned - plotsBefore;
                inTurn += s.Generation.PlannedInTurn - turnBefore;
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
                // But for the gate's seal, which the walk broke.
                if (chunk.Cx == Num.FloorDiv(seal.X, Chunk.Size) && chunk.Cy == Num.FloorDiv(seal.Y, Chunk.Size))
                    made.Tiles(TileLayer.Wall)[Chunk.Index(seal.X - chunk.TileX, seal.Y - chunk.TileY)] = Tiles.None;
                for (int layer = 0; layer < Chunk.Layers; layer++)
                    if (!chunk.Tiles((TileLayer)layer).AsSpan().SequenceEqual(made.Tiles((TileLayer)layer)))
                        Check.That(false, $"{where}, the chunk ({chunk.Cx}, {chunk.Cy}) is what a fresh plan makes.");
            }
        }

        // Out: by a shrine and through a gate, then over the ring by its structures to the great wall.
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
        // For the owner: how many came a minute while the player stood where each biome is felt.
        string Name(int b) => b < 0 ? "none" : plan.Rules.Biomes[b].Kind.Name;
        Console.WriteLine($"  walking every biome, the director on: {came} creatures came; " + string.Join(", ", feltTicks.OrderBy(kv => kv.Key).Select(kv =>
            $"{Name(kv.Key)} {kv.Value / 3600.0:0.0} min, {cameIn.GetValueOrDefault(kv.Key)} came ({cameIn.GetValueOrDefault(kv.Key) / (kv.Value / 3600.0):0.0} a minute)")));
        Check.That(came > 0, $"Creatures came of themselves on the walk ({came}).");
        Console.WriteLine($"  walking every biome: {ticks.Count} ticks, mean {mean:0.000} ms, 99% {p99:0.00} ms, most {ticks[^1]:0.00} ms; " +
            $"{mostMade} chunks made or brought back in a tick at most, {mostPlots} plots planned ({plotsPlanned} in all, {inTurn} by a chunk in its turn), {mostReads} region reads, {mostLoaded} loaded; farthest chunk made {farthest:0.0} tiles out");
        // The work is counted, which does not flake; the time has bounds far above what it takes, for a slow machine.
        int ring = (2 * Generation.AtOnce + 1) * (2 * Generation.AtOnce + 1);
        Check.That(mostMade <= ring + Generation.PerTick, $"No tick made or brought back more than the chunks next to the player and {Generation.PerTick} more ({mostMade}).");
        // One region file a tick, or two where the two chunks a tick brings back in their turn lie in two regions
        // neither yet read: coming home diagonally to the centre, where the four region files of the world inside the
        // great wall meet. Holding it to one would make when a chunk enters depend on what was read, which saved,
        // loaded and played on must not.
        Check.That(mostReads <= Generation.PerTick, $"No tick read more region files from the disk than the chunks it brings back in their turn ({mostReads}).");
        Check.Equal(0, inTurn, "Every plot a chunk made on the walk needed was planned ahead of it, none by the chunk in its turn.");
        Check.That(plotsPlanned >= 50, $"The walk planned the plots it came to as it went ({plotsPlanned}).");
        Check.That(mostPlots <= Generation.PlotsPerTick, $"No tick planned more than {Generation.PlotsPerTick} plots ({mostPlots}).");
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
