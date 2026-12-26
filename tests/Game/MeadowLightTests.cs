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

    [Test]
    public static void ATreesShadeIsDappled()
    {
        // Every tree's shadow is its dappled shade: a deep green at two strengths, lumpy at its edge, with flecks of sun
        // in it, a tenth to a quarter of its cells; and the flecks of two stirrings differ, so the shade stirs.
        var art = new ArtLibrary();
        int allCells = 0, allHoles = 0;
        foreach (ushort tree in new[] { Tiles.LeafTree, Tiles.Birch, Tiles.GoldenBirch, Tiles.Spruce, Tiles.YoungTree, Tiles.YoungSpruce })
        {
            Picture picture = art.Object(tree, 1);
            Check.That(picture.Dappled && picture.ShadowWidth > 0, $"A {Tiles.Of(tree).Name} casts a dappled shade.");
            PixelCanvas[] stirs = [.. Enumerable.Range(0, WorldRenderer.ShadeStirs).Select(i => art.Shade(picture.ShadowWidth, picture.ShadowHigh, i))];
            PixelCanvas shade = stirs[0];
            int cells = 0, holes = 0, strong = 0, weak = 0;
            double cx = shade.Width / 2.0, cy = shade.Height / 2.0;
            for (int fy = 0; fy * ArtLibrary.FleckHigh + 1 < shade.Height; fy++)
                for (int fx = 0; fx * ArtLibrary.FleckWide + 2 < shade.Width; fx++)
                {
                    // A cell well inside the shade: its middle within seven tenths of the way out.
                    double dx = (fx * ArtLibrary.FleckWide + 1.5 - cx) / cx, dy = (fy * ArtLibrary.FleckHigh + 1 - cy) / cy;
                    if (dx * dx + dy * dy > 0.5) continue;
                    cells++;
                    if (shade.GetPixel(fx * ArtLibrary.FleckWide + 1, fy * ArtLibrary.FleckHigh).A == 0) holes++;
                }
            for (int at = 0; at < shade.Width * shade.Height; at++)
            {
                Rgba c = shade.GetPixel(at % shade.Width, at / shade.Width);
                if (c.A == 0) continue;
                Check.That(c.G > c.R && c.G > c.B, $"The shade is a deep green, and nothing else ({c}).");
                if (c.A > (ArtLibrary.ShadeDeep + ArtLibrary.ShadeLight) / 2) strong++;
                else weak++;
            }
            Console.WriteLine($"    the shade of a {Tiles.Of(tree).Name}: {shade.Width} by {shade.Height}, {100.0 * holes / cells:F0} % of its cells flecks of sun");
            // (A small shade has few cells, so its share is rough: every shade has a fleck, and all of them together are held.)
            Check.That(holes > 0, $"The shade of a {Tiles.Of(tree).Name} has a fleck of sun in it.");
            (allCells, allHoles) = (allCells + cells, allHoles + holes);
            Check.That(strong > 0 && weak > 0, "It is deeper at its middle than at its edge.");
            Check.That(!stirs[0].Pixels.SequenceEqual(stirs[1].Pixels) && !stirs[1].Pixels.SequenceEqual(stirs[2].Pixels), "The flecks of one stirring are not another's.");
        }
        Check.That(allHoles * 100 >= allCells * 8 && allHoles * 100 <= allCells * 25, $"Of the cells of the trees' shades, 8 to 25 in a hundred are flecks of sun ({allHoles} of {allCells}).");
        Check.That(!art.Object(Tiles.Boulder, 0).Dappled && !art.Object(Tiles.Bush, 0).Dappled, "A boulder's shadow and a bush's are plain.");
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
        foreach (SpawnRule rule in Spawns.All.Where(r => r.Light == SpawnLight.Dark))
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
        Check.That(most >= 1 && most <= WorldRenderer.MostMotes, $"Motes drift in the rays, twenty a screen at the most ({least} to {most}).");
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
