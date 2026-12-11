// The tables a world is generated from (decisions 0046 and 0052): the zones of its shape, the biomes that fill them,
// and the structures that stand in them. The game's own are Game; a test makes a world from tables of its own (a
// biome or a structure added from its definition alone) by handing others to the plan (Game.Gen's Plan).

namespace Game.Content;

public sealed record WorldTables
{
    public required IReadOnlyList<Zone> Zones { get; init; }
    public required IReadOnlyList<BiomeKind> Biomes { get; init; }

    /// <summary>The structures that stand in its biomes. None: a world of caves alone.</summary>
    public IReadOnlyList<StructureKind> Structures { get; init; } = [];

    /// <summary>The game's own tables.</summary>
    public static readonly WorldTables Game = new()
    {
        Zones = WorldShape.Zones, Biomes = global::Game.Content.Biomes.All, Structures = global::Game.Content.Structures.All,
    };
}
