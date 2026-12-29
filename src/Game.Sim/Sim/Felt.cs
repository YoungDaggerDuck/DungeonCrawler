// The biome felt at a place (decision 0060): what the tiles round it make it feel like, by each biome's felt rule
// (BiomeKind.Felt, resolved as a Feeling). A rule sums its tiles' counts, each times its weight, over the 3 × 3 chunks
// round the place (Round) or its own chunk (Own), from the census; it is felt when that reaches its AtLeast. Of the
// biomes felt at once, the highest rank wins, then the strongest (its score against its AtLeast, compared in whole
// numbers), then the first in the table. Where none is felt, the generated map says (the plan's BiomeMap); in a world
// made by hand, with no plan, nothing does (-1).
//
// A rule may be gated by the ground underfoot (decision 0073): it is felt at a tile only if the tile's own ground is one
// it names, one read of the world. A rule counted near (FeltOver.Near) counts the tiles within its reach of the tile,
// read from the world chunk by chunk, once for every gated rule that passed: so a natural place is felt on its own
// ground, its border its own outline, and a felt border is where the light changes. Off a place no gate passes, and it
// costs a read. The spawn director, which reads chunks' corners, asks without the gated rules (Strongest's `gated`).
//
// Without its gated rules it is the same for every tile of a chunk, but where the map decides. It is a function of the
// tiles in the world now and of which chunks are in it, which a save keeps: a chunk not in the world counts nothing. It
// is worked out each time it is asked, from about a hundred numbers and, on a place, a square of tiles; it keeps nothing
// and allocates nothing. What comes at a place (the spawn director), the place's name on the screen, its song and what
// is heard read it; generation reads only the map.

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

    // The counts by tile id of the tiles within reach of the place asked of last, for the rules counted near: worked out
    // once a gate has passed, for every tile a gated rule names (named), cleared after.
    readonly int[] nearCounts = new int[Tiles.Count];
    readonly bool[] named = new bool[Tiles.Count];
    readonly int nearReach;

    /// <summary>The biome felt at places in a world: from its census, by the rules of its tables, falling back to its plan's map.</summary>
    public Felt(Census census, BiomeRules rules, Plan? plan)
    {
        this.census = census;
        this.rules = rules;
        this.plan = plan;
        foreach (BiomeRule biome in rules.Biomes)
        {
            if (biome.Felt is not { Over: FeltOver.Near } rule) continue;
            foreach (ushort tile in rule.Tiles) named[tile] = true;
            nearReach = Math.Max(nearReach, rule.Reach);
        }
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

    /// <summary>
    /// The biome felt at a tile by its tiles alone, by its place in the tables; -1 if none is felt there. Without `gated`,
    /// the rules gated by the ground underfoot are left out: what a chunk's corner says of its chunk (the spawn director's
    /// FeltNear).
    /// </summary>
    public int Strongest(int x, int y, bool gated = true)
    {
        Gather(x, y);
        bool counted = false;
        int best = -1, bestScore = 0;
        Feeling? bestRule = null;
        for (int b = 0; b < rules.Biomes.Count; b++)
        {
            if (rules.Biomes[b].Felt is not { } rule) continue;
            if (rule.Underfoot != null && (!gated || !Underfoot(rule, x, y)) || Shut(rule, x, y)) continue;
            if (rule.Over == FeltOver.Near && !counted)
            {
                CountNear(x, y);
                counted = true;
            }
            int score = Score(rule);
            if (score < rule.AtLeast) continue;
            if (bestRule == null || rule.Rank > bestRule.Rank ||
                (rule.Rank == bestRule.Rank && (long)score * bestRule.AtLeast > (long)bestScore * rule.AtLeast))
                (best, bestScore, bestRule) = (b, score, rule);
        }
        if (counted) ClearNear();
        return best;
    }

    // True if a gated rule's gate is open at a tile: the tile's own ground is one it is felt on.
    bool Underfoot(Feeling rule, int x, int y) => rule.Underfoot![census.World.GetTile(TileLayer.Ground, x, y)];

    // True where the map says what a rule is not felt in.
    bool Shut(Feeling rule, int x, int y) => rule.Unless >= 0 && plan != null && plan.Map.At(x, y).Biome == rule.Unless;

    // The tiles named by the rules counted near, counted in every layer within their reach of the place (one reach for
    // every such rule of the tables, BiomeRules holds), chunk by chunk, so a chunk not in the world counts nothing.
    void CountNear(int x, int y)
    {
        World world = census.World;
        int r = nearReach;
        for (int ty = y - r; ty <= y + r; ty++)
        {
            Chunk? chunk = null;
            for (int tx = x - r; tx <= x + r; tx++)
            {
                if (chunk == null || (tx & (Chunk.Size - 1)) == 0) chunk = world.ChunkAt(tx, ty);
                if (chunk == null) continue;
                int at = Chunk.Index(tx & (Chunk.Size - 1), ty & (Chunk.Size - 1));
                for (int layer = 0; layer < Chunk.Layers; layer++)
                {
                    ushort tile = chunk.Tiles((TileLayer)layer)[at];
                    if (named[tile]) nearCounts[tile]++;
                }
            }
        }
    }

    void ClearNear()
    {
        for (int t = 0; t < nearCounts.Length; t++) nearCounts[t] = 0;
    }

    /// <summary>
    /// How strongly a biome is felt at a tile: its felt rule's score there, against its AtLeast; 0 for one never felt, and
    /// for a rule gated by the ground underfoot where its gate is shut.
    /// </summary>
    public int Score(int biome, int x, int y)
    {
        if (rules.Biomes[biome].Felt is not { } rule) return 0;
        if (rule.Underfoot != null && !Underfoot(rule, x, y) || Shut(rule, x, y)) return 0;
        Gather(x, y);
        if (rule.Over != FeltOver.Near) return Score(rule);
        CountNear(x, y);
        int score = Score(rule);
        ClearNear();
        return score;
    }

    /// <summary>How many of a tile a biome's felt rule counts at a place, over its window or its reach (its weight not taken).</summary>
    public int Counted(int biome, int x, int y, ushort tile)
    {
        if (rules.Biomes[biome].Felt is not { } rule) return 0;
        if (rule.Over == FeltOver.Near)
        {
            CountNear(x, y);
            int near = nearCounts[tile];
            ClearNear();
            return near;
        }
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
        if (rule.Over == FeltOver.Near)
        {
            for (int t = 0; t < rule.Tiles.Length; t++) score += nearCounts[rule.Tiles[t]] * rule.Weights[t];
            return score;
        }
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
