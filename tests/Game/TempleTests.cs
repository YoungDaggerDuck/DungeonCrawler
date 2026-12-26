// The temple as generation lays it (milestone 19, decision 0120): that its three maps agree, and that it stands in the world as they say. What it looks like is saved to
// build/shots/temple/. Its moss is held by MossTests, the stone that wakes in it by WakingTests.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TempleTests
{
    const int TS = World.TS;

    /// <summary>The temple laid alone in a world of mossrock, its first tile at (0, 0).</summary>
    public static (World World, Laid Laid) Alone(int seed = 7)
    {
        var plan = new Plan(1);
        int biome = plan.Rules.IndexOf("mossdeep");
        StructureRule rule = plan.Structures.All[plan.Structures.IndexOf("temple")];
        var laid = new Laid(rule, rule.Kind.Rows, 0, 0, biome, plan.Rules.Biomes[biome], seed);
        const int past = 16;
        string[] rock = [.. Enumerable.Repeat(new string('k', laid.Width + 2 * past), laid.Height + 2 * past)];
        World world = new TextMap(rock).ToWorld(-past, -past);
        for (int y = 0; y < laid.Height; y++)
            for (int x = 0; x < laid.Width; x++)
            {
                if (laid.At(x, y) is not { } tile) continue;
                (ushort over, byte groundState, byte objState, byte overState) = laid.DetailAt(x, y);
                world.SetTile(TileLayer.Ground, x, y, tile.Ground, groundState);
                world.SetTile(TileLayer.Wall, x, y, tile.Wall);
                world.SetTile(TileLayer.Object, x, y, tile.Object, objState);
                world.SetTile(TileLayer.Floor, x, y, over, overState);
            }
        return (world, laid);
    }

    [Test]
    public static void TheTempleIsPainted()
    {
        (World world, Laid laid) = Alone();
        PixelCanvas picture = Overview.Paint(world, new ArtLibrary(), 0, 0, laid.Width, laid.Height);
        Repo.SaveShot("temple/plain.png", picture);
        Repo.SaveShot("temple/lit.png", ArtLab.Subjects.Lit(world, picture, 0, 0, laid.Width, laid.Height));
        Check.That(laid.Find(Tiles.TempleAltar) != null, "The temple has an altar.");
    }

    [Test]
    public static void TheTempleStandsInTheWorldAsItsMapsSay()
    {
        // Every tile of a temple of three worlds, as its chunks are made, on every layer and with its state.
        for (int seed = 1; seed <= 3; seed++)
        {
            var plan = new Plan(seed);
            Laid laid = plan.Landmarks.Everywhere().First(l => l.Kind == plan.Structures.IndexOf("temple"));
            var chunks = new Dictionary<(int, int), Chunk>();
            int moss = 0, slabs = 0;
            for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                for (int x = laid.X; x < laid.X + laid.Width; x++)
                {
                    if (laid.At(x, y) is not { } tile) continue;
                    (int cx, int cy) = (Num.FloorDiv(x, Chunk.Size), Num.FloorDiv(y, Chunk.Size));
                    if (!chunks.TryGetValue((cx, cy), out Chunk? chunk)) chunks[(cx, cy)] = chunk = ChunkGen.Make(plan, cx, cy);
                    int at = (y - chunk.TileY) * Chunk.Size + x - chunk.TileX;
                    (ushort over, byte groundState, byte objState, byte overState) = laid.DetailAt(x, y);
                    bool same = chunk.Tiles(TileLayer.Ground)[at] == tile.Ground && chunk.Tiles(TileLayer.Wall)[at] == tile.Wall && chunk.Tiles(TileLayer.Object)[at] == tile.Object && chunk.Tiles(TileLayer.Floor)[at] == over &&
                        chunk.States(TileLayer.Ground)[at] == groundState && chunk.States(TileLayer.Object)[at] == objState && chunk.States(TileLayer.Floor)[at] == overState;
                    if (!same) Check.That(false, $"World {seed}: the temple's tile ({x - laid.X}, {y - laid.Y}) is as its maps say.");
                    if (over == Tiles.MossCarpet) moss++;
                    if (Tiles.IsTempleFloor(tile.Ground)) slabs++;
                }
            foreach (ushort kind in new[] { Tiles.TempleAltar, Tiles.TempleCoffer, Tiles.WakingStone, Tiles.FailingLamp, Tiles.DeadLamp, Tiles.PotOfTorches })
                Check.That(laid.Find(kind) != null, $"World {seed}: the temple has its {Tiles.Of(kind).Title.ToLowerInvariant()}.");
            Check.That(slabs > 250 && moss > 150, $"World {seed}: it has its floor ({slabs} tiles) and its moss ({moss}).");
        }
    }

    [GpuTest]
    public static void ACrownOfGlowcapsLightsTheDark(Renderer2D renderer)
    {
        // The same place in the dark of the cave, bareheaded and with the crown on: the light is broader for it.
        var art = new ArtLibrary();
        var pictures = new List<PixelCanvas>();
        foreach (bool crowned in new[] { false, true })
        {
            GameSession s = Dark();
            if (crowned) s.Player.Bag.Put(Bag.FirstGear, new ItemStack(Items.GlowcapCrown, 1));
            var h = new Hands(s, art);
            using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "temple"));
            h.For(0.4);
            pictures.Add(window.Draw(pointer: false));
        }
        double Bright(PixelCanvas p, double from, double to)
        {
            // How bright the frame is between two distances from its middle, in tiles of 48 window pixels.
            double sum = 0;
            int many = 0;
            for (int y = 0; y < p.Height; y += 3)
                for (int x = 0; x < p.Width; x += 3)
                {
                    double far = Math.Sqrt((x - p.Width / 2.0) * (x - p.Width / 2.0) + (y - p.Height / 2.0) * (y - p.Height / 2.0)) / 48;
                    if (far < from || far > to) continue;
                    Rgba c = p.GetPixel(x, y);
                    (sum, many) = (sum + c.R + c.G + c.B, many + 1);
                }
            return sum / many / 3;
        }
        (double near, double nearCrowned) = (Bright(pictures[0], 0.8, 2), Bright(pictures[1], 0.8, 2));
        (double far, double farCrowned) = (Bright(pictures[0], 4, 5.5), Bright(pictures[1], 4, 5.5));
        var both = new PixelCanvas(pictures[0].Width * 2 + 6, pictures[0].Height);
        for (int k = 0; k < 2; k++)
            for (int y = 0; y < both.Height; y++)
                for (int x = 0; x < pictures[k].Width; x++) both.SetPixel(k * (pictures[0].Width + 6) + x, y, pictures[k].GetPixel(x, y));
        Repo.SaveShot("temple/crown.png", both);
        Check.That(farCrowned > far + 6, $"Four tiles off it is brighter with the crown on ({far:0.0} without, {farCrowned:0.0} with).");
        Check.That(nearCrowned > near * 0.85, $"And no darker near by ({near:0.0} without, {nearCrowned:0.0} with).");

        // Mossdeep's caves a little way from the temple, with no light of their own.
        static GameSession Dark()
        {
            string[] rows = [.. Enumerable.Range(0, 24).Select(y => string.Concat(Enumerable.Range(0, 40).Select(x => x is 0 or 39 || y is 0 or 23 || Hash.Below(x / 3, y / 2, 5, 100) < 16 && (Math.Abs(x - 20) > 4 || Math.Abs(y - 12) > 3) ? 'k' : 'j')))];
            var s = new GameSession(new TextMap(rows).ToWorld(0, 0), new Mulberry32(3), 20.5 * TS, 12.5 * TS);
            s.Spawning.Quiet = true;
            return s;
        }
    }

    [Test]
    public static void EveryWorldHasItsTemples()
    {
        int structure = -1;
        var many = new int[4];
        double slowest = 0, nearest = double.MaxValue, farthest = 0;
        for (int seed = 1; seed <= 60; seed++)
        {
            var plan = new Plan(seed);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            IReadOnlyList<Laid> chosen = plan.Landmarks.Everywhere();
            slowest = Math.Max(slowest, watch.Elapsed.TotalMilliseconds);
            if (structure < 0) structure = plan.Structures.IndexOf("temple");
            List<Laid> all = [.. chosen.Where(l => l.Kind == structure)];
            many[all.Count]++;
            Check.That(all.Count >= 1, $"World {seed} has a temple.");
            double first = double.MaxValue;
            foreach (Laid laid in all)
            {
                Check.That(plan.Plots.At(Plots.Of(laid.X), Plots.Of(laid.Y)).Placed.Contains(laid), $"World {seed}: its plot has it.");
                first = Math.Min(first, Math.Sqrt((double)laid.Middle.X * laid.Middle.X + (double)laid.Middle.Y * laid.Middle.Y));
            }
            (nearest, farthest) = (Math.Min(nearest, first), Math.Max(farthest, first));
        }
        Console.WriteLine($"temples: {many[3]} worlds of 60 with three, {many[2]} with two, {many[1]} with one; the nearest {nearest:0} to {farthest:0} tiles from the start; choosing them took {slowest:0.0} ms at the most");
    }
}
