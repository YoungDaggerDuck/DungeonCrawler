// What lights a natural place besides the day, and what falls in it (decision 0076): a pale lily lies flat on the water
// and is a light, listed with the chunk's lights and in no list of what stands, its glow in the air over it; a blossom
// tree sheds petals that fall in front of what is north of where they land and behind what is south, three a tree at
// the most, with nothing made a frame.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class PlaceLightTests
{
    const int TS = World.TS;

    static PixelCanvas Render(Renderer2D renderer, WorldRenderer worldRenderer, in View view, double clock = 0)
    {
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        renderer.Begin(canvas);
        worldRenderer.Draw(view, clock, []);
        renderer.End();
        return canvas.Read();
    }

    [GpuTest]
    public static void ALilyLightsItsPondAndStandsOnIt(Renderer2D renderer)
    {
        // A pond in the dark: still water in a bank of silt, a pale lily on it, nothing else that gives light.
        var rows = new string[14];
        for (int y = 0; y < rows.Length; y++) rows[y] = y is 0 or 13 ? new string('_', 20) : "_" + new string('~', 18) + "_";
        World world = new TextMap(rows).ToWorld();
        world.SetTile(TileLayer.Object, 6, 6, Tiles.PaleLily);
        var baked = new BakedChunk(0, 0);
        ChunkBaker.Bake(world, baked);
        Check.That(baked.Lights.Any(l => l.Kind == Tiles.PaleLily && (l.X, l.Y) == (6, 6)), "The lily is listed with the chunk's lights.");
        Check.That(baked.Objects.Count(o => o.Kind == Tiles.PaleLily) == 1, "It stands on the water (decision 0134).");

        var art = new ArtLibrary();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        var view = new View(20 * TS, 14 * TS, 1, 0, 0);
        PixelCanvas lit = Render(renderer, worldRenderer, view);
        Repo.SaveShot("places/lily.png", Pixels.Enlarged(lit, 4));
        Rgba beside = worldRenderer.Light.ShownAt(7.5, 6.5), far = worldRenderer.Light.ShownAt(16.5, 11.5);
        Console.WriteLine($"    the light beside the lily {beside}, far from it {far}");
        Check.That(beside.G > 60 && beside.G > beside.R, $"The water beside the lily is lit by it, in its pale blue-green ({beside}).");
        Check.That(far.G < 12, $"The water far from it is dark ({far}).");
        Check.Equal(1, worldRenderer.HalosDrawn, "Its glow is in the air over it: one halo.");
        Picture picture = art.Object(Tiles.PaleLily);
        (int sx, int sy) = (TS / 2 - picture.OriginX, TS - picture.OriginY);
        (int gx, int gy) = picture.GlowCentre!.Value;
        Rgba overFlower = lit.GetPixel(6 * TS + sx + gx, 6 * TS + sy + gy - 3), overWater = lit.GetPixel(6 * TS + sx + gx, 6 * TS + sy + gy - 3 - 12);
        Check.That(overFlower.G >= overWater.G, $"The halo is brightest over the flower ({overFlower} against {overWater} further off).");
    }

    [GpuTest]
    public static void PetalsFallInTheStandingPassAndMakeNothing(Renderer2D renderer)
    {
        // A grove of three trees under the sky; a figure north of a tree's foot and one south of it.
        var rows = new string[12];
        for (int y = 0; y < rows.Length; y++) rows[y] = new string('^', 16);
        World world = new TextMap(rows).ToWorld();
        foreach ((int x, int y) in new[] { (4, 5), (9, 6), (13, 4) }) world.SetTile(TileLayer.Object, x, y, Tiles.BlossomTree);
        var art = new ArtLibrary();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        var view = new View(16 * TS, 12 * TS, 1, 0, 0);

        // At most three a tree, each landing near its tree's foot, falling, then gone a while; across many moments, all.
        int most = 0, shownAtAll = 0;
        for (double clock = 0; clock < 12; clock += 0.25)
        {
            Render(renderer, worldRenderer, view, clock);
            most = Math.Max(most, worldRenderer.PetalsDrawn);
            for (int p = 0; p < ObjectArt.Sheds(Tiles.BlossomTree); p++)
            {
                (double across, double lands, double height, bool shown) = ObjectArt.PetalAt(9, 6, p, clock);
                if (!shown) continue;
                shownAtAll++;
                Check.That(Math.Abs(across) <= 26 && lands is >= -4 and <= 12 && height is >= 0 and <= 40,
                    $"A petal falls from the crown to near its tree's foot ({across}, {lands}, {height} high).");
                (_, _, double later, bool still) = ObjectArt.PetalAt(9, 6, p, clock + 0.1);
                if (still && later > height + 0.5 && height > 0) Check.That(false, $"A petal falls and never rises ({height} then {later}).");
            }
        }
        Check.That(most <= 3 * 3 && most > 0, $"Three petals a tree in view at the most ({most} for three trees).");
        Check.That(shownAtAll > 40, $"A tree's petals are in the air most of the time ({shownAtAll} sightings).");
        Repo.SaveShot("places/petals.png", Pixels.Enlarged(Render(renderer, worldRenderer, view, 2.6), 3));

        // Nothing is made a frame, the petals and the sway and the day all moving.
        using var canvas = new GpuCanvas(renderer, view.Width, view.Height, depth: true);
        for (int i = 0; i < 3; i++)
        {
            renderer.Begin(canvas);
            worldRenderer.Draw(view, i / 60.0, []);
            renderer.End();
        }
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 240; i++)
        {
            renderer.Begin(canvas);
            worldRenderer.Draw(view, 1 + i / 60.0, []);
            renderer.End();
        }
        Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, "240 frames of a grove, petals falling and crowns swaying, make nothing new.");
    }
}
