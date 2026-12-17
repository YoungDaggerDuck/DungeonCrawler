// How a biome is felt (decision 0060): a line of a biome in the table (BiomeKind.Felt), naming the tiles that make
// it, by string, each with a weight. A place feels like the biome when the tiles counted round it, each count times
// its weight, reach AtLeast; among biomes felt at once, the higher Rank wins. Data only: Game.Gen's BiomeRules
// resolves it, and Game.Sim's Felt reads what the census counts.

namespace Game.Content;

public sealed record FeltRule
{
    /// <summary>The tiles that make the biome, by name, each count times its weight. Tiles of every layer count: a wall's ground under it too.</summary>
    public required (string Tile, int Weight)[] Counts { get; init; }

    /// <summary>The score that makes the biome felt.</summary>
    public required int AtLeast { get; init; }

    /// <summary>Among biomes felt at once, the higher rank wins; then the stronger, by its score against its AtLeast; then the first in the table.</summary>
    public int Rank { get; init; }

    /// <summary>What is counted: the 3 × 3 chunks round the place (Round), or its own chunk alone (Own).</summary>
    public FeltOver Over { get; init; } = FeltOver.Round;
}
