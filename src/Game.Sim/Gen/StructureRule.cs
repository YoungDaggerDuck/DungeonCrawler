// A kind of structure, resolved for generation (StructureRules.cs): its line of the table, its place in it, and its
// sites with their biomes by their places in the tables, worked out once from its StructureKind.

using Game.Content;

namespace Game.Gen;

public sealed record StructureRule
{
    public required StructureKind Kind { get; init; }

    /// <summary>Its place in the table of structures.</summary>
    public required int Index { get; init; }

    /// <summary>Where it stands: a biome by its place in the tables, how many in the first area, one plot in how many elsewhere.</summary>
    public required (int Biome, int Count, int OneIn)[] Sites { get; init; }

    /// <summary>True if it may stand in a biome, by the biome's place in the tables.</summary>
    public bool StandsIn(int biome)
    {
        foreach ((int b, _, _) in Sites)
            if (b == biome) return true;
        return false;
    }
}
