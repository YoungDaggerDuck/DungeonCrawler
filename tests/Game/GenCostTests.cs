// What generation costs (decision 0051): a chunk is made on the main thread, so it must cost about the same,
// and little, in every biome. Time has bounds far above what it takes, for a slow machine; the medians are
// printed, to be read.

using Engine;
using Engine.Testing;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class GenCostTests
{
    /// <summary>The most the median chunk of a biome may take to make, in milliseconds.</summary>
    const double MostMedian = 2;

    [Test]
    public static void AChunkCostsAboutTheSameInEveryBiome()
    {
        var plan = new Plan(1);
        // Warm up the code once, so the first biome does not pay for the JIT.
        for (int i = 0; i < 20; i++) ChunkGen.Make(plan, i, 3);
        var said = new List<string>();
        var watch = new System.Diagnostics.Stopwatch();
        for (int b = 0; b < plan.Rules.Biomes.Count; b++)
        {
            (int x, int y) = plan.Map.MiddleOf(b);
            int cx0 = Num.FloorDiv(x, Chunk.Size) - 5, cy0 = Num.FloorDiv(y, Chunk.Size) - 5;
            var times = new List<double>();
            for (int cy = cy0; cy < cy0 + 10; cy++)
                for (int cx = cx0; cx < cx0 + 10; cx++)
                {
                    watch.Restart();
                    ChunkGen.Make(plan, cx, cy);
                    times.Add(watch.Elapsed.TotalMilliseconds);
                }
            times.Sort();
            double median = times[times.Count / 2];
            string name = plan.Rules.Biomes[b].Kind.Name;
            said.Add($"{name} {median:0.00} ms");
            Check.That(median <= MostMedian, $"The median of 100 chunks of {name} is made in {MostMedian} ms at most ({median:0.00} ms).");
        }
        Console.WriteLine($"  a chunk's median cost: {string.Join(", ", said)}");
    }
}
