// What a natural place costs to show (milestone 17, plan §8; decision 0051's way: counted where it can be, timed with
// bounds far above what it takes, and the figures printed). Painting a chunk of meadow is here from review 1 (S4), so
// that every round of art after it holds the bound; what a screen of meadow draws joins it as the meadow fills.

using System.Diagnostics;
using Engine.Graphics;
using Engine.Testing;
using Game.Art.Terrain;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class PlaceCostTests
{
    const int TS = World.TS;

    // The least time, in milliseconds, of painting a chunk of 16 by 16 tiles of one ground, of so many chunks at places of their own.
    static (double Least, double Median) Painting(char letter, int chunks)
    {
        string[] rows = [.. Enumerable.Repeat(new string(letter, 16), 16)];
        var times = new List<double>();
        var ground = new PixelCanvas(16 * TS, 16 * TS);
        for (int i = 0; i < chunks; i++)
        {
            int tx = i * 48 - 300, ty = i * 16 + 200;
            World world = new TextMap(rows).ToWorld(tx, ty);
            long start = Stopwatch.GetTimestamp();
            TerrainPainter.PaintGround(world, ground, tx, ty, tx, ty, tx + 15, ty + 15);
            times.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
        }
        times.Sort();
        return (times[0], times[times.Count / 2]);
    }

    [Test]
    public static void AMeadowsChunkIsPaintedInBounds()
    {
        // Grass has more to a pixel than any other ground: swaths, blotches, the clover's drift and its cells, bare
        // earth, blades. It is held to three times a chunk of clay and far under a frame's worth: at 1b89167 it took six
        // times loam's, half of that in asking after patches of earth that were not there (review 1, S4).
        Painting('"', 4);
        Painting('.', 4);
        (double clay, double clayMedian) = Painting('.', 30);
        (double grass, double grassMedian) = Painting('"', 30);
        (double sky, double skyMedian) = Painting('^', 30);
        Console.WriteLine($"    painting a chunk: clay {clay:F1} ms at the least ({clayMedian:F1} the median), grass {grass:F1} ({grassMedian:F1}), grass under the sky {sky:F1} ({skyMedian:F1})");
        Check.That(grass < 40 && sky < 40, $"A chunk of grass is painted in under 40 ms ({grass:F1} and {sky:F1}).");
        // (Five times since the lie of the land, the broad light and hollow the grass was asked to have: a lattice more
        // to a pixel. At review 1 the bound was three times, and grass took four with nothing to show for a third of it.)
        // By the least of thirty, which another program on the machine does not move as it moves a median or a most
        // (review 2, S2); with no milliseconds added.
        Check.That(grass < 5 * clay && sky < 5 * clay, $"And in under five times a chunk of clay's, at the least of thirty ({grass:F1} and {sky:F1} against {clay:F1}).");
    }
}
