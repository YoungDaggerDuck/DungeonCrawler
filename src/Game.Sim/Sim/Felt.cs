// The biome felt at a place (decision 0060): what the tiles round it make it feel like, by each biome's felt rule
// (BiomeKind.Felt, resolved as a Feeling). A rule sums its tiles' counts, each times its weight, over the 3 × 3 chunks
// round the place (Round) or its own chunk (Own), from the census; it is felt when that reaches its AtLeast. Of the
// biomes felt at once, the highest rank wins, then the strongest (its score against its AtLeast, compared in whole
// numbers), then the first in the table. Where none is felt, the generated map says (the plan's BiomeMap); in a world
// made by hand, with no plan, nothing does (-1).
//
// It is the same for every tile of a chunk, but where the map decides. It is a function of the tiles in the world now
// and of which chunks are in it, which a save keeps: a chunk not in the world counts nothing. It is worked out each
// time it is asked, from about a hundred numbers, keeps nothing and allocates nothing. What comes at a place (the spawn
// director), the place's name on the screen and, later, what is heard, read it; generation reads only the map.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class Felt
{
    readonly Census census;
    readonly BiomeRules rules;
    readonly Plan? plan;

    // The counts of the 3 × 3 chunks round the place asked of last, in reading order; the middle is the place's own.
    readonly int[]?[] window = new int[]?[9];

    /// <summary>The biome felt at places in a world: from its census, by the rules of its tables, falling back to its plan's map.</summary>
    public Felt(Census census, BiomeRules rules, Plan? plan)
    {
        this.census = census;
        this.rules = rules;
        this.plan = plan;
    }

    /// <summary>
    /// The biome felt at a tile, by its place in the tables: the felt one, or where none is, the map's. -1 if none is
    /// felt and there is no plan.
    /// </summary>
    public int At(int x, int y)
    {
        int felt = Strongest(x, y);
        if (felt >= 0) return felt;
        return plan == null ? -1 : plan.Map.At(x, y).Biome;
    }

    /// <summary>The biome felt at a tile by its tiles alone, by its place in the tables; -1 if none is felt there.</summary>
    public int Strongest(int x, int y)
    {
        Gather(x, y);
        int best = -1, bestScore = 0;
        Feeling? bestRule = null;
        for (int b = 0; b < rules.Biomes.Count; b++)
        {
            if (rules.Biomes[b].Felt is not { } rule) continue;
            int score = Score(rule);
            if (score < rule.AtLeast) continue;
            if (bestRule == null || rule.Rank > bestRule.Rank ||
                (rule.Rank == bestRule.Rank && (long)score * bestRule.AtLeast > (long)bestScore * rule.AtLeast))
                (best, bestScore, bestRule) = (b, score, rule);
        }
        return best;
    }

    /// <summary>How strongly a biome is felt at a tile: its felt rule's score there, against its AtLeast; 0 for one never felt.</summary>
    public int Score(int biome, int x, int y)
    {
        if (rules.Biomes[biome].Felt is not { } rule) return 0;
        Gather(x, y);
        return Score(rule);
    }

    /// <summary>How many of a tile a biome's felt rule counts at a place, over its window (its weight not taken).</summary>
    public int Counted(int biome, int x, int y, ushort tile)
    {
        if (rules.Biomes[biome].Felt is not { } rule) return 0;
        Gather(x, y);
        int total = 0;
        if (rule.Over == FeltOver.Own) return window[4] is { } own ? own[tile] : 0;
        foreach (int[]? counts in window)
            if (counts != null) total += counts[tile];
        return total;
    }

    void Gather(int x, int y)
    {
        int cx = Num.FloorDiv(x, Chunk.Size), cy = Num.FloorDiv(y, Chunk.Size);
        for (int j = 0; j < 3; j++)
            for (int i = 0; i < 3; i++)
                window[j * 3 + i] = census.Counted(cx + i - 1, cy + j - 1);
    }

    int Score(Feeling rule)
    {
        int score = 0;
        if (rule.Over == FeltOver.Own)
        {
            if (window[4] is { } own)
                for (int t = 0; t < rule.Tiles.Length; t++) score += own[rule.Tiles[t]] * rule.Weights[t];
            return score;
        }
        foreach (int[]? counts in window)
        {
            if (counts == null) continue;
            for (int t = 0; t < rule.Tiles.Length; t++) score += counts[rule.Tiles[t]] * rule.Weights[t];
        }
        return score;
    }
}
