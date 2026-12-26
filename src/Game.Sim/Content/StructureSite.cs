// Where a kind of structure stands, and how often (decision 0053): a line of its Sites, naming a biome by string. In
// the first area, whose ground the plan lays out, the plan places Count of them; in a zone planned by plots (the
// ring), a plot whose middle is in the biome has one as a candidate one time in OneIn. Every tile of a structure's
// edge must be in a biome it names. Data only; Game.Gen's StructureRules reads it.

namespace Game.Content;

public sealed record StructureSite
{
    /// <summary>The biome it may stand in, by name (Biomes.cs).</summary>
    public required string Biome { get; init; }

    /// <summary>In the first area: how many the plan places.</summary>
    public int Count { get; init; }

    /// <summary>In a zone planned by plots: a candidate in one plot in so many whose middle is in the biome. 0: none.</summary>
    public int OneIn { get; init; }
}
