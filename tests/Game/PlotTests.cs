// Plots (decision 0053): past the first area the world is planned in squares of 64 tiles, each from the seed and its
// place alone, kept as a cache that decides nothing. A plot is the same whichever order plots are asked in, by
// whichever plan; neighbours agree on the doors of their shared edges; nothing a plot plans reaches past its edge by
// more than Plots.Reach; everything it plans is joined; and planning plots ahead, or forgetting them, never changes
// what happens. A tick while walking plans at most four plots (WorldWalkTests), and no plot takes long.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class PlotTests
{
    const int TS = World.TS;

    // The plots that hold the ring and its edges: out to 384 tiles each way.
    static IEnumerable<(int Px, int Py)> RingPlots()
    {
        for (int py = -6; py < 6; py++)
            for (int px = -6; px < 6; px++)
                yield return (px, py);
    }

    // A plot as text, to compare two plans of it.
    static string Said(Plot plot) =>
        $"{string.Join(";", plot.Doors)}|{string.Join(";", plot.Hollows)}|{string.Join(";", plot.Passages)}|{string.Join(";", plot.Clearings)}" +
        string.Concat(plot.Placed.Select(l => $"|{l.Kind} {l.X} {l.Y} {string.Join("/", l.Rows)}"));

    [Test]
    public static void PlotsAreTheSeedAlone()
    {
        foreach (int seed in new[] { 1, 42 })
        {
            var one = new Plan(seed);
            var said = RingPlots().ToDictionary(p => p, p => Said(one.Plots.At(p.Px, p.Py)));
            List<(int Px, int Py)> shuffled = [.. RingPlots()];
            var random = new Mulberry32(7);
            for (int i = shuffled.Count - 1; i > 0; i--)
            {
                int j = random.Below(i + 1);
                (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
            }
            var other = new Plan(seed);
            foreach ((int px, int py) in shuffled)
                Check.Equal(said[(px, py)], Said(other.Plots.At(px, py)), $"Seed {seed}: the plot ({px}, {py}) asked in another order of another plan is the same plot.");
            Check.That(said.Values.Count(s => s != "||") > 40, $"Seed {seed}: the plots of the ring plan something ({said.Values.Count(s => s != "||")}).");

            // Neighbours agree on the doors of the edges they share: one on each side, or none on either.
            foreach ((int px, int py) in RingPlots())
            {
                Plot plot = one.Plots.At(px, py), east = one.Plots.At(px + 1, py), south = one.Plots.At(px, py + 1);
                foreach ((int x, int y) in plot.Doors.Where(d => d.X == plot.X + Plots.Size - 1))
                    Check.That(east.Doors.Contains((x + 1, y)), $"Seed {seed}: the door ({x}, {y}) of the plot ({px}, {py}) meets one of the plot east of it.");
                foreach ((int x, int y) in east.Doors.Where(d => d.X == east.X))
                    Check.That(plot.Doors.Contains((x - 1, y)), $"Seed {seed}: the door ({x}, {y}) of the plot ({px + 1}, {py}) meets one of the plot west of it.");
                foreach ((int x, int y) in plot.Doors.Where(d => d.Y == plot.Y + Plots.Size - 1))
                    Check.That(south.Doors.Contains((x, y + 1)), $"Seed {seed}: the door ({x}, {y}) of the plot ({px}, {py}) meets one of the plot south of it.");
                foreach ((int x, int y) in south.Doors.Where(d => d.Y == south.Y))
                    Check.That(plot.Doors.Contains((x, y - 1)), $"Seed {seed}: the door ({x}, {y}) of the plot ({px}, {py + 1}) meets one of the plot north of it.");
            }
        }
        Check.That(Said(new Plan(1).Plots.At(3, 0)) != Said(new Plan(2).Plots.At(3, 0)), "Another seed plans another plot.");
    }

    [Test]
    public static void WhatAPlotPlansKeepsToIt()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            var plan = new Plan(seed);
            foreach ((int px, int py) in RingPlots())
            {
                Plot plot = plan.Plots.At(px, py);
                string name = $"Seed {seed}: the plot ({px}, {py})";
                Check.That(plot.Overreach <= Plots.Reach, $"{name} opens nothing more than {Plots.Reach} tiles past its edge ({plot.Overreach}).");
                foreach (Chamber hollow in plot.Hollows)
                    Check.That(plot.Inside(hollow.X - hollow.Radius - 2, hollow.Y - hollow.Radius - 2) && plot.Inside(hollow.X + hollow.Radius + 2, hollow.Y + hollow.Radius + 2) && Plot.Ground(plan, hollow.X, hollow.Y),
                        $"{name}: its hollow at ({hollow.X}, {hollow.Y}) lies wholly inside it, round ground a plot plans.");
                foreach (Passage p in plot.Passages)
                    Check.That(plot.Inside(p.X0, p.Y0) && plot.Inside(p.BendX, p.BendY) && plot.Inside(p.X1, p.Y1), $"{name}: its passage from ({p.X0}, {p.Y0}) bends and ends inside it.");
                foreach (Laid laid in plot.Placed)
                {
                    // One broader than a plot lies inside the two it is laid over, by as much (decision 0137), and both hold it.
                    int first = laid.X - Plots.Reach, last = laid.X + laid.Width - 1 + Plots.Reach, across = plan.Structures.All[laid.Kind].Kind.PlotsAcross;
                    Check.That(plot.Inside(Math.Clamp(first, plot.X, plot.X + Plots.Size - 1), laid.Y - Plots.Reach) && plot.Inside(plot.X, laid.Y + laid.Height - 1 + Plots.Reach) && Plots.Of(last) - Plots.Of(first) < across,
                        $"{name}: its structure at ({laid.X}, {laid.Y}) lies inside it by {Plots.Reach} tiles.");
                    for (int at = Plots.Of(first); at <= Plots.Of(last); at++) Check.That(plan.Plots.At(at, py).Placed.Contains(laid), $"{name}: every plot its structure at ({laid.X}, {laid.Y}) lies over holds it.");
                }
                foreach ((int x, int y) in plot.Doors)
                {
                    bool edge = x == plot.X || y == plot.Y || x == plot.X + Plots.Size - 1 || y == plot.Y + Plots.Size - 1;
                    Check.That(edge && plot.Inside(x, y) && Plot.Ground(plan, x, y), $"{name}: its door ({x}, {y}) is on its edge, on ground a plot plans.");
                }
            }
            // Plots of the first area and of the open sea plan nothing: those past the last of the island's land (decision 0160).
            int past = Plots.Of(plan.Map.Island!.Reach) + 2;
            foreach ((int px, int py) in new[] { (0, 0), (-1, -1), (past, 0), (-past - 1, past - 2), (past + 2, past + 2) })
            {
                Plot plot = plan.Plots.At(px, py);
                Check.That(plot.Doors.Count == 0 && plot.Hollows.Count == 0 && plot.Passages.Count == 0, $"Seed {seed}: the plot ({px}, {py}), off the island's land, plans nothing.");
            }
        }

        // A chunk, with its apron, asks at most four plots.
        for (int cy = -25; cy < 25; cy++)
            for (int cx = -25; cx < 25; cx++)
            {
                (int px0, int py0, int px1, int py1) = Plots.For(cx, cy);
                Check.That((px1 - px0 + 1) * (py1 - py0 + 1) <= 4, $"The chunk ({cx}, {cy}) asks at most four plots.");
            }

        // A tile past the first area never consults its chambers and passages; one of it does.
        var counted = new Plan(1);
        int before = counted.CentreConsulted;
        foreach ((int cx, int cy) in new[] { (7, 0), (-8, 3), (10, 10), (-19, -2), (0, 18) }) ChunkGen.Make(counted, cx, cy);
        Check.Equal(before, counted.CentreConsulted, "Chunks of the band, the ring and the great wall consult none of the first area's chambers and passages.");
        ChunkGen.Make(counted, 0, 0);
        Check.That(counted.CentreConsulted > before, "A chunk of the first area does.");
    }

    // In the middle of a biome nothing stands in a passage's way but a structure, which a passage goes round, so a plot
    // there joins everything it plans; where a band or the great wall stands in the way, a place may be left for the
    // pick (decision 0053), and ReachTests says it is reached.
    [Test]
    public static void EverythingAPlotPlansIsJoined()
    {
        foreach (int seed in new[] { 1, 42 })
        {
            var plan = new Plan(seed);
            foreach (string biome in new[] { "mossdeep", "cinderways" })
            {
                // A place that lies over several plots is walked through from another of them (ReachTests walks whole worlds): here one that has none.
                // (Nor a mass of harder rock near it, which may part a plot in two that one walks round: decision 0181.)
                int land = plan.Rules.IndexOf(biome);
                (int mx, int my) = plan.Map.MiddleOf(land);
                Plot plot = (from py in Enumerable.Range(Plots.Of(my) - 5, 11) from px in Enumerable.Range(Plots.Of(mx) - 5, 11) orderby (px - Plots.Of(mx)) * (px - Plots.Of(mx)) + (py - Plots.Of(my)) * (py - Plots.Of(my)), px, py select plan.Plots.At(px, py))
                    .First(p => p.Biome == land && !plan.Masses!.Touches(p.X - 1, p.Y - 1, p.X + Plots.Size, p.Y + Plots.Size, 0) && p.Placed.All(l => plan.Structures.All[l.Kind].Kind.PlotsAcross == 1));
                List<(int X, int Y)> places = [.. plot.Doors, .. plot.Hollows.Select(h => (h.X, h.Y))];
                Check.That(places.Count >= 3, $"Seed {seed}: the plot at the middle of {biome} has doors and hollows ({places.Count}).");

                // Made with a chunk round it, and walked from its first place.
                var world = new World(seed);
                int cx0 = Num.FloorDiv(plot.X, Chunk.Size) - 1, cy0 = Num.FloorDiv(plot.Y, Chunk.Size) - 1;
                for (int cy = cy0; cy < cy0 + Plots.Size / Chunk.Size + 2; cy++)
                    for (int cx = cx0; cx < cx0 + Plots.Size / Chunk.Size + 2; cx++)
                        world.AddChunk(ChunkGen.Make(plan, cx, cy));
                var reached = new Reach(world, (cx0 * Chunk.Size, cy0 * Chunk.Size, (cx0 + Plots.Size / Chunk.Size + 2) * Chunk.Size - 1, (cy0 + Plots.Size / Chunk.Size + 2) * Chunk.Size - 1), digs: false, places[0]);
                foreach ((int x, int y) in places)
                    Check.That(reached.Reached((x, y)), $"Seed {seed}: in the plot at the middle of {biome}, ({x}, {y}) can be walked to from ({places[0].X}, {places[0].Y}).");
            }
        }
    }

    [Test]
    public static void PlanningAheadNeverChangesWhatHappens()
    {
        // Two games of one seed walk out into the ring the same way; one forgets every plot it planned before every
        // tick, so each chunk it makes plans its plots again then. They are the same game, tick for tick.
        GameSession kept = NewGame.Start(1), forgetting = NewGame.Start(1);
        var plan = kept.Generation.Plan!;
        (int tx, int ty) = plan.Map.MiddleOf(plan.Rules.IndexOf("mossdeep"));
        int steps = (int)(Math.Sqrt((double)tx * tx + (double)ty * ty) * TS / (Player.Speed * GameSession.Tick));
        for (int i = 1; i <= steps; i++)
        {
            foreach (GameSession s in new[] { kept, forgetting })
            {
                s.Player.StandAt((tx + 0.5) * TS * i / steps, (ty + 0.5) * TS * i / steps);
                s.Input = default;
            }
            forgetting.Generation.Plan!.ForgetPlots();
            kept.Step();
            forgetting.Step();
            if (kept.Hash() != forgetting.Hash())
            {
                Check.That(false, $"Tick {i}: a game that forgets its plots every tick is the game that keeps them.");
                return;
            }
        }
        Check.That(kept.Generation.Made > 100, $"The walk made the world as it went ({kept.Generation.Made} chunks).");
        Check.That(forgetting.Generation.Plan!.Plots.Planned > kept.Generation.Plan!.Plots.Planned, "And the one that forgot planned its plots again.");
    }

    [Test]
    public static void NoPlotDoesMuchWork()
    {
        // The work a plot does, counted, which does not flake: the tiles it asks of the biome map, and the tiles its
        // joining tests for a passage, over 2,000 plots of the ring of many seeds. (How long they take is printed for
        // the eye; a slow or busy machine changes that, never the counts.)
        var asked = new List<long>();
        var chosen = new List<long>();
        var laid = new List<long>();
        var tested = new List<int>();
        var watch = System.Diagnostics.Stopwatch.StartNew();
        int seed = 1;
        while (asked.Count < 2000)
        {
            var plan = new Plan(seed++);
            // What a world has a set number of is chosen once for the whole of it, when its first plot is planned (Landmarks):
            // that is the world's work, counted on its own, and no plot's.
            long first = plan.Map.Asked;
            plan.Landmarks.Everywhere();
            chosen.Add(plan.Map.Asked - first);
            // So are the masses of harder rock round home, with the broad places they keep off (decision 0181).
            first = plan.Map.Asked;
            plan.Masses!.At(200, 0);
            laid.Add(plan.Map.Asked - first);
            foreach ((int px, int py) in RingPlots())
            {
                if (asked.Count == 2000) break;
                long before = plan.Map.Asked;
                Plot plot = plan.Plots.At(px, py);
                asked.Add(plan.Map.Asked - before);
                tested.Add(plot.TilesTested);
            }
        }
        Console.WriteLine($"  planning a plot: {asked.Average():0} tiles of the map asked on the mean, {asked.Max()} at most; " +
            $"{tested.Average():0} tiles tested for passages on the mean, {tested.Max()} at most; {watch.Elapsed.TotalMilliseconds / 2000:0.000} ms a plot (not held)");
        Console.WriteLine($"  choosing what a world has a set number of: {chosen.Average():0} tiles of the map asked on the mean, {chosen.Max()} at most, once a world");
        Console.WriteLine($"  laying the masses round home: {laid.Average():0} tiles of the map asked on the mean, {laid.Max()} at most, once a world");
        Check.That(asked.Average() <= MeanAsked && asked.Max() <= MostAsked, $"A plot asks the biome map for at most {MeanAsked} tiles on the mean and {MostAsked} at most ({asked.Average():0}, {asked.Max()}).");
        Check.That(chosen.Max() <= MostChosen, $"Choosing what a world has a set number of asks the biome map for at most {MostChosen} tiles, once ({chosen.Max()}).");
        Check.That(tested.Average() <= MeanTested && tested.Max() <= MostTested, $"A plot's joining tests at most {MeanTested} tiles on the mean and {MostTested} at most ({tested.Average():0}, {tested.Max()}).");
    }

    // About twice what these 2,000 plots do (asked 476 on the mean and 2,945 at most, tested 394 and 2,439, generation 200: every plot
    // of them is land now, where a third lay in the great wall; before, asked 175 on the mean and 919 at most, tested 195 and 1,081; generation 29),
    // so that a change that doubles a plot's work is seen, and raised on purpose with generation when it must be (the great places of milestone 20 asked up to 7,171
    // in the plot that came first, when what a world has a set number of was counted with it; chosen on their own, the broadest first, they ask 9,237 on the mean and 12,206 at most, once a world): each
    // tile at most once for ground (the joining's memo), its doors' edges, each structure's tries and clearings; and a
    // few places, each joined by the first bend from the nearest place that goes clear, mostly the first tried.
    // Generation 61 (natural places, decision 0070): asked 233 on the mean and 2,046 at most (a plot that rolls a meadow,
    // a grove and a pond asks the edges of their broad rectangles on every try), tested 203 and 983; the most asked raised
    // on purpose to about twice that.
    // (The sites of milestone 29, decision 0213, which any plot may draw, ask some more: 1,016 on the mean and 12,894 at most, generation 301.)
    const int MeanAsked = 1_300, MostAsked = 16_000 /* one that lays a place on the border, which leans to either land tile by tile (decision 0175) */, MeanTested = 700, MostTested = 5_000, MostChosen = 600_000 /* with the masses of harder rock, which are laid between the great places and the small ones now (decision 0213) */;
}
