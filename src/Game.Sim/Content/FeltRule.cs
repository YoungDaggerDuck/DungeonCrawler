// How a biome is felt (decision 0060): a line of a biome in the table (BiomeKind.Felt), naming the tiles that make
// it, by string, each with a weight. A place feels like the biome when the tiles counted round it, each count times
// its weight, reach AtLeast; among biomes felt at once, the higher Rank wins. A rule may be gated by the ground
// underfoot (decision 0073): it is felt only where the tile's own ground is one it names, so a natural place is felt
// on its own ground and nowhere else. Data only: Game.Gen's BiomeRules resolves it, and Game.Sim's Felt reads what
// the census counts, or, for a rule counted near, the tiles round the place.

namespace Game.Content;

public sealed record FeltRule
{
    /// <summary>The tiles that make the biome, by name, each count times its weight. Tiles of every layer count: a wall's ground under it too.</summary>
    public required (string Tile, int Weight)[] Counts { get; init; }

    /// <summary>The score that makes the biome felt.</summary>
    public required int AtLeast { get; init; }

    /// <summary>Among biomes felt at once, the higher rank wins; then the stronger, by its score against its AtLeast; then the first in the table.</summary>
    public int Rank { get; init; }

    /// <summary>What is counted: the 3 × 3 chunks round the place (Round), its own chunk alone (Own), or the tiles near (Near).</summary>
    public FeltOver Over { get; init; } = FeltOver.Round;

    /// <summary>For a rule counted near: how many tiles round the place, across or down, from 1 to 15.</summary>
    public int Reach { get; init; }

    /// <summary>The grounds, by name, it is felt on; none for any ground. A biome of places has some (decision 0073).</summary>
    public string[] Underfoot { get; init; } = [];

    /// <summary>A biome of the map, by name, where this one is not felt though its tiles are there: the band of rimstone round home is no mass of rimstone (decision 0182). Empty for none.</summary>
    public string Unless { get; init; } = "";
}
