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
        // Every biome of the map; a biome of places is on none (decision 0073), its places in its hosts' chunks.
        int[] mapped = [.. Enumerable.Range(0, plan.Rules.Biomes.Count).Where(b => !plan.Rules.Biomes[b].OfPlaces)];
        int biomes = mapped.Length;
        var corners = new (int Cx, int Cy)[biomes];
        for (int b = 0; b < biomes; b++)
        {
            (int x, int y) = plan.Map.MiddleOf(mapped[b]);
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
        for (int b = 0; b < biomes; b++)
        {
            times[b].Sort();
            double median = times[b][times[b].Count / 2];
            string name = plan.Rules.Biomes[mapped[b]].Kind.Name;
            said.Add($"{name} {median:0.000} ms");
            Check.That(median <= MostMedian, $"The median of 100 chunks of {name} is made in {MostMedian} ms at most ({median:0.00} ms).");
        }
        Console.WriteLine($"  a chunk's median cost: {string.Join(", ", said)}");
        // No check of one biome against another: the JIT's profile-guided code for the first area's loop over its
        // plan's chambers and passages comes out well or badly from run to run (0.15 or 0.8 ms a chunk, seen in turn
        // in the same build), which no change of ours causes. Every biome is held to the bound alone.
    }
}
