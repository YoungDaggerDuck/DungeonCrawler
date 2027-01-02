// The meadow's light (decision 0085; milestone 17, step 13), after the owner's study: the day lies in pools that pass,
// its shade at the rim is a deep green and not a blue, a tree's shade is dappled with flecks of sun that stir, rays
// are long shafts that land in warm pools with a few motes drifting in them, and amber caps glow warm on the dim grass
// round the sky. (That a crown is lit along its top is MeadowArtTests'.)

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class MeadowLightTests
{
    const int TS = World.TS;

    static TextMap Field(int width, int height, Func<int, int, char> at)
    {
        var rows = new string[height];
        for (int y = 0; y < height; y++)
            rows[y] = new string([.. Enumerable.Range(0, width).Select(x => (x, y) == (1, 1) ? '@' : at(x, y))]);
        return new TextMap(rows);
    }

    static double Brightness(double r, double g, double b) => 0.299 * r + 0.587 * g + 0.114 * b;

    [Test]
    public static void AMeadowsLightLiesInPools()
    {
        // A screen of open grass under full day, the ground as painted times the day at each tile, at four moments.
        // Measured from the owner's pictures before anything was painted (progress.md): the lit ground's brightness at
        // its 90th centile over its 10th is 1.91 to 2.50 (A's middle 2.04 and 1.91, B's screen 2.50, the study 2.29).
        // Since art round 25 that span is the whole screen's, trees and their dappled shade with it (ArtLabTests holds the
        // lab's lit meadow inside the owner's): shade over bare grass, at round 24's strength, read as bands cast by
        // nothing. So bare grass is only gently uneven, by the standing shade and the passing cloud (Daylight.Dapple,
        // Drift), never past the owner's most, and still more so than with neither: the day lies in pools.
        const int Wide = 30, High = 17;
        World world = Field(Wide, High, (_, _) => '^').ToWorld();
        var ground = new PixelCanvas(Wide * TS, High * TS);
        TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, Wide - 1, High - 1);
        // Over blocks of eight by eight, as the lab measures (decision 0094): a pool of light is broader than a blade, and
        // grass woven of bright and dark blades would read as uneven light pixel by pixel.
        double Ratio(bool clouds, double clock)
        {
            var seen = new List<double>();
            for (int by = 0; by < High * TS; by += 8)
                for (int bx = 0; bx < Wide * TS; bx += 8)
                {
                    double sum = 0;
                    for (int y = by; y < by + 8; y++)
                        for (int x = bx; x < bx + 8; x++)
                        {
                            Rgba c = ground.GetPixel(x, y);
                            (float r, float g, float b) = clouds ? Daylight.At(Daylight.Deep, x / TS, y / TS, clock) : (Daylight.Sun.R / 255f, Daylight.Sun.G / 255f, Daylight.Sun.B / 255f);
                            sum += Brightness(c.R * r, c.G * g, c.B * b);
                        }
                    seen.Add(sum / 64);
                }
            seen.Sort();
            return seen[seen.Count * 9 / 10] / seen[seen.Count / 10];
        }
        double flat = Ratio(false, 0), least = double.MaxValue, most = 0;
        foreach (double clock in new[] { 0.0, 7, 19, 40 })
        {
            double ratio = Ratio(true, clock);
            (least, most) = (Math.Min(least, ratio), Math.Max(most, ratio));
        }
        Console.WriteLine($"    lit bare grass, 90th centile over 10th: {least:F2} to {most:F2} with clouds passing, {flat:F2} with none (the owner's whole screens: 1.91 to 2.50)");
        Check.That(most <= 2.50, $"A meadow's bare lit grass is never more uneven than the owner's lit ground ({least:F2} to {most:F2} against 1.91 to 2.50).");
        Check.That(least > flat * 1.04, $"And more uneven than with no cloud passing ({least:F2} against {flat:F2}): the day lies in pools.");
    }

    [Test]
    public static void TheShadeAtTheRimIsGreen()
    {
        // Under the rim the day dims towards a deep green, the sun's own colour dimmed most in its red and blue; never
        // towards a blue, as it did. A third of full day, as before.
        Rgba shade = Daylight.Shade, sun = Daylight.Sun;
        Check.That(shade.G > shade.R && shade.G > shade.B, $"The shade is green: its green over its red and its blue ({shade}).");
        Check.That(shade.B <= shade.R, $"It is not bluer than it is red ({shade}).");
        double r = shade.R / (double)sun.R, g = shade.G / (double)sun.G, b = shade.B / (double)sun.B;
        Check.That(r is > 0.2 and < 0.32 && g is > 0.3 and < 0.4 && b is > 0.2 and < 0.32 && g > r + 0.05, $"It is the sun times about a quarter, its green a third ({r:F2}, {g:F2}, {b:F2}).");
        (float R, float G, float B) rim = Daylight.At(1, 5, 5, 0), open = Daylight.At(Daylight.Deep, 5, 5, 0);
        Check.That(rim.G > rim.B && rim.G > rim.R && Brightness(rim.R, rim.G, rim.B) < 0.5 * Brightness(open.R, open.G, open.B), "A tile under the rim is lit green, under half as bright as the open.");
    }

    // The owner, 29 December 2026, of the flecked shade with its checked edge and the patch of dark leaves round a tree's foot: "Some weird shadows with sharp pixels etc. under trees? They should go" (decision 0194).
    [Test]
    public static void ATreesShadeIsOnePlainRound()
    {
        const int TS = Look.TS, across = 9, down = 7;
        PixelCanvas Painted(params (int X, int Y, ushort Tree)[] trees)
        {
            World world = new TextMap([.. Enumerable.Repeat(new string('^', across), down)]).ToWorld();
            foreach ((int x, int y, ushort tree) in trees) world.SetTile(TileLayer.Object, x, y, tree);
            var ground = new PixelCanvas(across * TS, down * TS);
            TerrainPainter.PaintGround(world, ground, 0, 0, 0, 0, across - 1, down - 1);
            return ground;
        }
        PixelCanvas bare = Painted();
        double Left(PixelCanvas of, int x, int y) => (of.GetPixel(x, y).R + of.GetPixel(x, y).G) / (double)(bare.GetPixel(x, y).R + bare.GetPixel(x, y).G);
        var art = new ArtLibrary();
        foreach (ushort tree in new[] { Tiles.LeafTree, Tiles.DeepTree, Tiles.Birch, Tiles.GoldenBirch, Tiles.GoldTree, Tiles.Spruce, Tiles.YoungTree, Tiles.YoungSpruce, Tiles.BlossomTree })
        {
            string name = Tiles.Of(tree).Name;
            (int wide, int high) = ObjectArt.CrownShade(tree);
            PixelCanvas one = Painted((4, 3, tree));
            double inner = Left(one, 4 * TS + 10, 4 * TS - 4);
            Check.That(inner is > 0.6 and < 0.9, $"Under a {name} the grass has less light on it ({inner:0.00} of what it had).");
            for (int y = 0; y < down * TS; y++)
            {
                // Along each row the shade begins once, is whole, and ends: no hole in it, no fleck, no checked edge.
                int turns = 0, darkest = 0;
                double was = 1;
                for (int x = 0; x < across * TS; x++)
                {
                    double now = Left(one, x, y);
                    if (Math.Abs(now - was) > 0.045) turns++;
                    if (now < inner + 0.02) darkest++;
                    was = now;
                    Check.That(now <= 1.001 && now > inner - 0.03, $"Nowhere is it darker than in its middle ({x}, {y}: {now:0.00}).");
                    double u = (x + 0.5 - (4 * TS + 10.5)) / wide, v = (y + 0.5 - (4 * TS - 3.5)) / high;
                    if (u * u + v * v < 0.66) Check.That(now < inner + 0.03, $"All of a {name}'s shade is there ({x}, {y}: {now:0.00}).");
                    if (u * u + v * v > 1.02) Check.Equal(bare.GetPacked(x, y), one.GetPacked(x, y), $"Beyond the shade of a {name} the grass is as it was.");
                }
                Check.That(turns <= 6, $"In the row {y} the shade of a {name} goes from light to dark and back once ({turns} steps).");
            }
            if (tree != Tiles.BlossomTree) Check.That(art.Object(tree, 0).Ground == null, $"A {name} brings no patch of its own.");
        }
        // Two that stand close have one shade, and where the two meet it is no darker.
        PixelCanvas both = Painted((3, 3, Tiles.LeafTree), (5, 3, Tiles.LeafTree));
        double least = 1;
        for (int y = 0; y < down * TS; y++)
            for (int x = 0; x < across * TS; x++) least = Math.Min(least, Left(both, x, y));
        Check.That(least > Left(both, 3 * TS + 6, 4 * TS - 4) - 0.03, $"Nowhere is the shade of two trees darker than that of one ({least:0.00}).");
    }

    [Test]
    public static void AmberCapsLightTheFringeForTheSimulationToo()
    {
        // Grass with no sky over it is dark to the simulation; within the lit share of an amber cap's reach it counts
        // lit, and further off it does not. So a cap only ever keeps the cave's creatures, which come in the dark, a
        // little further from a meadow's edge; none of their lines names grass.
        var play = new Play(Field(24, 9, (_, _) => '"'));
        Check.That(!play.Session.Census.Lit(12, 4), "Grass under no sky, with no light near, is dark.");
        play.World.SetTile(TileLayer.Object, 12, 4, Tiles.AmberCaps);
        play.Step(GameSession.Tick);
        Check.That(play.Session.Census.Lit(12, 4) && play.Session.Census.Lit(13, 4), "By amber caps the grass is lit.");
        Check.That(!play.Session.Census.Lit(20, 4), "Eight tiles from them it is dark as before.");
        // (Fireflies and the like are harmless, and grass in the dark is where they belong.)
        foreach (SpawnRule rule in Spawns.All.Where(r => r.Light == SpawnLight.Dark && !Creatures.All.First(c => c.Name == r.Creature).Critter))
            Check.That(!rule.On.Contains("grass") && !rule.On.Contains("sky-grass"), $"No creature of the dark ('{rule.Creature}') comes onto grass, lit or not.");
    }

    static void Draw(Renderer2D renderer, WorldRenderer worldRenderer, GpuCanvas canvas, in View view, double clock)
    {
        renderer.Begin(canvas);
        worldRenderer.Draw(view, clock, []);
        renderer.End();
    }

    [GpuTest]
    public static void MotesAreFewAndMakeNothing(Renderer2D renderer)
    {
        // A field of sky in grass. At its north rim rays fall, each into a pool of light, and motes drift in them: some,
        // never more than twenty a screen, moving with the clock. A screen at its middle, with no rim, has none.
        World world = Field(64, 40, (x, y) => x is >= 22 and < 36 && y is >= 8 and < 34 ? '^' : '"').ToWorld();
        var art = new ArtLibrary();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        using var canvas = new GpuCanvas(renderer, 480, 270, depth: true);
        var rim = new View(480, 270, 1, 14 * TS, 1 * TS);
        int least = int.MaxValue, most = 0;
        var counts = new HashSet<int>();
        for (int i = 0; i < 120; i++)
        {
            Draw(renderer, worldRenderer, canvas, rim, i / 4.0);
            (least, most) = (Math.Min(least, worldRenderer.MotesDrawn), Math.Max(most, worldRenderer.MotesDrawn));
            counts.Add(worldRenderer.MotesDrawn);
        }
        Console.WriteLine($"    at a rim: {worldRenderer.RaysDrawn} rays, {worldRenderer.HalosDrawn} halos (a ray and its pool each), {least} to {most} motes over 30 seconds");
        Check.That(worldRenderer.RaysDrawn >= 5, $"Rays fall at the rim ({worldRenderer.RaysDrawn}).");
        Check.Equal(2 * worldRenderer.RaysDrawn, worldRenderer.HalosDrawn, "Each ray lands in a pool of light: two quads a ray, and no other halo.");
        Check.That(most >= 1 && most <= WorldRenderer.MostMotes, $"Motes drift in the rays, two a ray at the most ({least} to {most}).");
        Check.That(counts.Count > 1, "They come and go with the clock.");
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 240; i++) Draw(renderer, worldRenderer, canvas, rim, 40 + i / 60.0);
        Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, "240 frames of rays, pools and motes make nothing new.");
        Repo.SaveShot("places/light-rim.png", Pixels.Enlarged(canvas.Read(), 2));

        var middle = new View(480, 270, 1, 14 * TS, 13 * TS);
        Draw(renderer, worldRenderer, canvas, middle, 3);
        Check.That(worldRenderer.RaysDrawn == 0 && worldRenderer.MotesDrawn == 0, "A screen with no rim in it has no ray and no mote.");

        using var still = new WorldRenderer(world, renderer, art) { Motes = false };
        Draw(renderer, still, canvas, rim, 3);
        Check.That(still.RaysDrawn > 0 && still.MotesDrawn == 0, "With motes off the rays stand and nothing drifts.");
    }

    [GpuTest]
    public static void AmberCapsPoolWarmLight(Renderer2D renderer)
    {
        // Grass in the dark, with no sky over it, and amber caps on it: they lie flat, are a light of the chunk and stand
        // in no list; the ground beside them is lit warm, redder than it is blue; and a warm halo stands over them.
        World world = Field(20, 14, (_, _) => '"').ToWorld();
        world.SetTile(TileLayer.Object, 9, 7, Tiles.AmberCaps);
        var baked = new BakedChunk(0, 0);
        ChunkBaker.Bake(world, baked);
        Check.That(baked.Lights.Any(l => l.Kind == Tiles.AmberCaps && (l.X, l.Y) == (9, 7)), "Amber caps are listed with the chunk's lights.");
        Check.That(baked.Objects.Count(o => o.Kind == Tiles.AmberCaps) == 1, "They stand (decision 0134), though they are walked over as what lies flat is.");
        TileKind kind = Tiles.Of(Tiles.AmberCaps);
        Check.That(kind.Flat && kind.Light is { Reach: 3 } && kind.Light.Colour.R > kind.Light.Colour.B * 2, "Their light is warm and reaches three tiles.");

        var art = new ArtLibrary();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        using var canvas = new GpuCanvas(renderer, 20 * TS, 14 * TS, depth: true);
        var view = new View(20 * TS, 14 * TS, 1, 0, 0);
        Draw(renderer, worldRenderer, canvas, view, 0);
        Repo.SaveShot("places/amber-caps.png", Pixels.Enlarged(canvas.Read(), 4));
        Rgba beside = worldRenderer.Light.ShownAt(10.5, 7.5), far = worldRenderer.Light.ShownAt(17.5, 2.5);
        Console.WriteLine($"    the light beside amber caps {beside}, far from them {far}");
        Check.That(beside.R > 60 && beside.R > beside.B * 2, $"The ground a tile from them is lit warm, redder than it is blue ({beside}).");
        Check.That(far.R < 12, $"Far from them it is dark ({far}).");
        Check.Equal(1, worldRenderer.HalosDrawn, "Their glow is in the air over them: one halo.");
        Check.That(art.Object(Tiles.AmberCaps, 0).Glow != null, "Their caps are their glow.");
    }
}
