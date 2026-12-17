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

    /// <summary>How many times one biome's median chunk may cost another's.</summary>
    const double MostApart = 3;

    [Test]
    public static void AChunkCostsAboutTheSameInEveryBiome()
    {
        var plan = new Plan(1);
        int biomes = plan.Rules.Biomes.Count;
        var corners = new (int Cx, int Cy)[biomes];
        for (int b = 0; b < biomes; b++)
        {
            (int x, int y) = plan.Map.MiddleOf(b);
            corners[b] = (Num.FloorDiv(x, Chunk.Size) - 5, Num.FloorDiv(y, Chunk.Size) - 5);
        }
        // Each biome's 100 chunks round its middle, made in turn with every other biome's, a chunk of each at a time,
        // twice, and timed the second time: so no biome pays for the JIT or its tiers more than another (the review
        // of milestone 12, S4).
        var times = new List<double>[biomes];
        var watch = new System.Diagnostics.Stopwatch();
        for (int pass = 0; pass < 2; pass++)
        {
            for (int b = 0; b < biomes; b++) times[b] = [];
            for (int i = 0; i < 100; i++)
                for (int b = 0; b < biomes; b++)
                {
                    watch.Restart();
                    ChunkGen.Make(plan, corners[b].Cx + i % 10, corners[b].Cy + i / 10);
                    times[b].Add(watch.Elapsed.TotalMilliseconds);
                }
        }
        var said = new List<string>();
        var open = new List<double>();
        for (int b = 0; b < biomes; b++)
        {
            times[b].Sort();
            double median = times[b][times[b].Count / 2];
            string name = plan.Rules.Biomes[b].Kind.Name;
            said.Add($"{name} {median:0.000} ms");
            if (plan.Rules.Biomes[b].Open != null) open.Add(median);
            Check.That(median <= MostMedian, $"The median of 100 chunks of {name} is made in {MostMedian} ms at most ({median:0.00} ms).");
        }
        Console.WriteLine($"  a chunk's median cost: {string.Join(", ", said)}");
        // About the same in every biome that has caves (a band of solid rock is cheaper): none more than a few times another.
        Check.That(open.Max() <= MostApart * open.Min(), $"No biome with caves costs more than {MostApart} times another a chunk ({string.Join(", ", said)}).");
    }
}
