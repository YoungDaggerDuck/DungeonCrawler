// The tables a world is generated from (decisions 0046, 0052 and 0054): the zones of its shape, the biomes that fill
// them, the structures that stand in them, and its key places. The game's own are Game; a test makes a world from tables of its own (a
// biome or a structure added from its definition alone) by handing others to the plan (Game.Gen's Plan).

namespace Game.Content;

public sealed record WorldTables
{
    public required IReadOnlyList<Zone> Zones { get; init; }
    public required IReadOnlyList<BiomeKind> Biomes { get; init; }

    /// <summary>The structures that stand in its biomes. None: a world of caves alone.</summary>
    public IReadOnlyList<StructureKind> Structures { get; init; } = [];

    /// <summary>Its key places, fixed when it is made (decision 0054). None: no way out of the first area but by digging.</summary>
    public IReadOnlyList<KeyPlace> Keys { get; init; } = [];

    /// <summary>The game's own tables.</summary>
    public static readonly WorldTables Game = new()
    {
        Zones = WorldShape.Zones, Biomes = global::Game.Content.Biomes.All, Structures = global::Game.Content.Structures.All,
        Keys = global::Game.Content.Structures.Keys,
    };
}
