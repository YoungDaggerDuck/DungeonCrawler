// What a natural place costs to show (milestone 17, plan §8; decision 0051's way: counted where it can be, timed with
// bounds far above what it takes, and the figures printed). Painting a chunk of meadow is here from review 1 (S4), so
// that every round of art after it holds the bound; what a screen of meadow draws joins it as the meadow fills.

using System.Diagnostics;
using Engine.Graphics;
using Engine.Testing;
using Game.Art.Terrain;
using Game.Content;
using Game.Gen;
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
}
