// What a natural place costs to show (milestone 17, plan §8; decision 0051's way: counted where it can be, timed with
// bounds far above what it takes, and the figures printed). Painting a chunk of meadow is here from review 1 (S4), so
// that every round of art after it holds the bound; what a screen of meadow draws joins it as the meadow fills; and,
// gathered at step 17, what a frame draws walking through a whole meadow, the light's quads, the pictures it keeps and
// the atlas they go on. Laying a place is timed in PlaceTests.LayingAPlaceVisitsABoundedNumberOfTiles.

using System.Diagnostics;
using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Worlds;

namespace Tests.Game;

public static class PlaceCostTests
{
    const int TS = World.TS;

    // The time, in milliseconds, of painting a chunk of 16 by 16 tiles of one ground at a place of its own by its number.
    static double Painting(char letter, int i)
    {
        string[] rows = [.. Enumerable.Repeat(new string(letter, 16), 16)];
        var ground = new PixelCanvas(16 * TS, 16 * TS);
        int tx = i * 48 - 300, ty = i * 16 + 200;
        World world = new TextMap(rows).ToWorld(tx, ty);
        long start = Stopwatch.GetTimestamp();
        TerrainPainter.PaintGround(world, ground, tx, ty, tx, ty, tx + 15, ty + 15);
        return Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    }

    [Test]
    public static void AMeadowsChunkIsPaintedInBounds()
    {
        // Grass has more to a pixel than any other ground: swaths, blotches, the lie of the land, the clover's drift
        // and its cells, bare earth, blades. It is held to five times a chunk of clay and far under a frame's worth: at
        // 1b89167 it took six times loam's, half of that in asking after patches of earth that were not there (review 1,
        // S4). The three grounds are painted turn and turn about, thirty rounds, so each one's least is taken over the
        // same stretch of time and another program's load falls on all three alike (review 3, S3).
        for (int i = 0; i < 4; i++) (_, _, _) = (Painting('.', i), Painting('"', i), Painting('^', i));
        var clays = new List<double>();
        var grasses = new List<double>();
        var skies = new List<double>();
        for (int i = 0; i < 30; i++)
        {
            clays.Add(Painting('.', i));
            grasses.Add(Painting('"', i));
            skies.Add(Painting('^', i));
        }
        clays.Sort();
        grasses.Sort();
        skies.Sort();
        (double clay, double clayMedian, double grass, double grassMedian, double sky, double skyMedian) = (clays[0], clays[15], grasses[0], grasses[15], skies[0], skies[15]);
        Console.WriteLine($"    painting a chunk: clay {clay:F1} ms at the least ({clayMedian:F1} the median), grass {grass:F1} ({grassMedian:F1}), grass under the sky {sky:F1} ({skyMedian:F1})");
        Check.That(grass < 40 && sky < 40, $"A chunk of grass is painted in under 40 ms ({grass:F1} and {sky:F1}).");
        // (Five times, not three, since the lie of the land, the broad light and hollow the grass was asked to have: a lattice more
        // to a pixel. At review 1 the bound was three times, and grass took four with nothing to show for a third of it.)
        // By the least of thirty, which another program on the machine does not move as it moves a median or a most
        // (review 2, S2); with no milliseconds added.
        Check.That(grass < 5 * clay && sky < 5 * clay, $"And in under five times a chunk of clay's, at the least of thirty ({grass:F1} and {sky:F1} against {clay:F1}).");
    }

    [Test]
    public static void AMeadowsScreenDrawsABoundedNumberOfThings()
    {
        // What stands is drawn a quad a thing, each frame; what lies flat (flowers, mushrooms, pebbles, leaf clumps,
        // stubble) is baked with the ground and costs a frame nothing. A screen with its margins gathers 36 by 25 tiles
        // (WorldRenderer's side, north and south margins). Over every such window of forty meadows, wherever it lies,
        // what stands is at most 220 things.
        const int Wide = 36, High = 25;
        int meadows = 0, most = 0, atMiddle = 0, flatMost = 0;
        for (int seed = 1; meadows < 40; seed++)
        {
            var plan = new Plan(seed);
            int kind = plan.Structures.IndexOf("meadow");
            foreach (Laid meadow in plan.PlacedIn(-400, -400, 399, 399).Where(l => l.Kind == kind))
            {
                meadows++;
                int x0 = meadow.X - 8, y0 = meadow.Y - 8, width = meadow.Width + 16, height = meadow.Height + 16;
                // Sums over rectangles from a table of running sums: standing[y, x] counts what stands north-west of it.
                var standing = new int[height + 1, width + 1];
                var flat = new int[height + 1, width + 1];
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        (_, _, ushort obj) = ChunkGen.Tile(plan, x0 + x, y0 + y);
                        int stands = obj != Tiles.None && !Tiles.Of(obj).Flat ? 1 : 0, lies = obj != Tiles.None && Tiles.Of(obj).Flat ? 1 : 0;
                        standing[y + 1, x + 1] = stands + standing[y, x + 1] + standing[y + 1, x] - standing[y, x];
                        flat[y + 1, x + 1] = lies + flat[y, x + 1] + flat[y + 1, x] - flat[y, x];
                    }
                int In(int[,] sums, int x, int y) => sums[y + High, x + Wide] - sums[y, x + Wide] - sums[y + High, x] + sums[y, x];
                for (int y = 0; y + High <= height; y++)
                    for (int x = 0; x + Wide <= width; x++)
                    {
                        most = Math.Max(most, In(standing, x, y));
                        flatMost = Math.Max(flatMost, In(flat, x, y));
                    }
                (int mx, int my) = meadow.Middle;
                int ax = Math.Clamp(mx - Wide / 2 - x0, 0, width - Wide), ay = Math.Clamp(my - High / 2 - y0, 0, height - High);
                atMiddle = Math.Max(atMiddle, In(standing, ax, ay));
            }
        }
        Console.WriteLine($"    {meadows} meadows: a screen with its margins holds at most {most} things that stand ({atMiddle} at a middle) and {flatMost} that lie flat, baked with the ground");
        Check.That(most <= 220, $"A screen of a meadow, wherever it lies, draws 220 standing things at most ({most}).");
        Check.That(most >= 30, $"And a meadow is not bare ({most}).");
    }

    [GpuTest]
    public static void AFrameInAMeadowIsBoundedAndKeepsWhatItPaints(Renderer2D renderer)
    {
        // A whole meadow, its chunks made as the game makes them, walked through by a screen of the game's size from its
        // north rim to its south, then across, at a pixel a frame and the clock running (plan §8, step 17). Each frame
        // draws at most 220 standing things and at most 60 quads of light (a ray and its pool, two a ray; a halo an amber
        // cap; twenty motes at the most). The second walk paints nothing new, makes nothing new and never starts the atlas
        // over; every picture a meadow shows is painted once, under 400 of them in all, each small enough for the atlas.
        Plan plan = null!;
        Laid meadow = null!;
        for (int seed = 1; meadow == null; seed++)
        {
            plan = new Plan(seed);
            int index = plan.Structures.IndexOf("meadow");
            meadow = plan.PlacedIn(-320, -320, 319, 319).Where(l => l.Kind == index).MinBy(l => Math.Abs(l.X) + Math.Abs(l.Y))!;
        }
        var world = new World(plan.Seed);
        for (int cy = Num.FloorDiv(meadow.Y - 24, Chunk.Size); cy <= Num.FloorDiv(meadow.Y + meadow.Height + 24, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(meadow.X - 36, Chunk.Size); cx <= Num.FloorDiv(meadow.X + meadow.Width + 36, Chunk.Size); cx++)
                world.AddChunk(ChunkGen.Make(plan, cx, cy));
        var art = new ArtLibrary();
        using var worldRenderer = new WorldRenderer(world, renderer, art);
        using var canvas = new GpuCanvas(renderer, 480, 270, depth: true);
        (int mx, int my) = meadow.Middle;
        int north = (meadow.Y - 4) * TS, south = (meadow.Y + meadow.Height + 4) * TS - 270, west = (meadow.X - 4) * TS, east = (meadow.X + meadow.Width + 4) * TS - 480;
        int frames = 0, standing = 0, light = 0, motes = 0, rays = 0, shades = 0;
        double clock = 0;
        void Down(bool count) { for (int y = north; y <= south; y += 2) Frame(mx * TS - 240, y, count); }
        void Across(bool count) { for (int x = west; x <= east; x += 2) Frame(x, my * TS - 135, count); }
        void Frame(int camX, int camY, bool count)
        {
            renderer.Begin(canvas);
            worldRenderer.Draw(new View(480, 270, 1, camX, camY), clock += 1 / 60.0, []);
            renderer.End();
            if (!count) return;
            frames++;
            standing = Math.Max(standing, worldRenderer.StandingDrawn);
            light = Math.Max(light, worldRenderer.HalosDrawn + worldRenderer.MotesDrawn);
            (motes, rays, shades) = (Math.Max(motes, worldRenderer.MotesDrawn), Math.Max(rays, worldRenderer.RaysDrawn), Math.Max(shades, worldRenderer.ShadesDrawn));
        }
        // Once across and down to see it all and count, once down again to have its chunks baked, and once more to measure:
        // a screen's chunks and the ring round them are kept, so walking down a meadow again bakes nothing.
        Across(count: true);
        Down(count: true);
        Down(count: false);
        int painted = art.Painted, restarts = renderer.Images.Restarts;
        long before = GC.GetAllocatedBytesForCurrentThread();
        Down(count: false);
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Console.WriteLine($"    walking a meadow ({meadow.Width} by {meadow.Height}, seed {plan.Seed}), {frames} frames: at most {standing} standing things a frame, {shades} shades, " +
            $"{rays} rays, {light} quads of light ({motes} motes); {painted} pictures painted; {made} bytes made; the atlas started over {renderer.Images.Restarts - restarts} times");
        Check.That(standing <= 220, $"A frame in a meadow draws 220 standing things at most ({standing}).");
        // (The plan guessed 60, counting a ray to three rim tiles and none of the cave's own lights. Rays stand on one rim
        // tile in two since decision 0085, up to 20 along a rim that runs straight across with the side margins, a few more
        // where it turns in the view (22 in the meadow nearest the start of seed 1 since generation 200), and the glowcaps of
        // the cave past the rim have halos of their own: 98 quads in all at that meadow, 110 at the one that is nearest since generation 203, which has more glowcaps round it.)
        Check.That(rays <= 26 && motes <= WorldRenderer.MostMotes, $"Rays stand on a rim tile in two, 26 at most, and motes are two a ray at most ({rays}, {motes}).");
        Check.That(light <= 130, $"So a frame draws 130 quads of light at most: rays and their pools, halos and motes ({light}).");
        Check.That(rays > 0 && motes > 0, $"The walk passes under the rim, where rays fall and motes drift ({rays}, {motes}).");
        Check.Equal(painted, art.Painted, "Walked again, no picture is painted a second time.");
        Check.That(painted < 400, $"A meadow's pictures, every kind and frame and the light's, are under 400 ({painted}).");
        Check.Equal(0L, made, "Walking down a meadow already seen makes nothing new.");
        Check.Equal(restarts, renderer.Images.Restarts, "And never starts the atlas over.");
        // Every thing that stands or lies in it, each of its frames, fits the atlas's pages.
        var kinds = new HashSet<ushort>();
        for (int y = meadow.Y; y < meadow.Y + meadow.Height; y++)
            for (int x = meadow.X; x < meadow.X + meadow.Width; x++)
                if (world.GetTile(TileLayer.Object, x, y) is var kind and not Tiles.None) kinds.Add(kind);
        (int Wide, int High, string Kind) largest = (0, 0, "");
        foreach (ushort kind in kinds)
            for (int f = 0; f < ObjectArt.Pictures(kind); f++)
                if (art.Object(kind, f) is { } picture && picture.Width * picture.Height > largest.Wide * largest.High)
                    largest = (picture.Width, picture.Height, Tiles.Of(kind).Name);
        Console.WriteLine($"    {kinds.Count} kinds stand or lie in it; the largest picture is a {largest.Kind}'s, {largest.Wide} by {largest.High}");
        Check.That(largest.Wide <= 96 && largest.High <= 96, $"The largest of a meadow's pictures fits a page of the atlas many times over ({largest.Kind}, {largest.Wide} by {largest.High}).");
    }
}
