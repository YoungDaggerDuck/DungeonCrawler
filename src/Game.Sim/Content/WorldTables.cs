// The tables a world is generated from (decisions 0046, 0052 and 0054): the zones of its shape, the biomes that fill
// them, the structures that stand in them, and its key places; and what comes in it of itself (decision 0062). The
// game's own are Game; a test makes a world from tables of its own (a biome or a structure added from its definition
// alone, a spawn line that comes at once) by handing others to the plan (Game.Gen's Plan), or to a session in a world
// made by hand.

namespace Game.Content;

public sealed record WorldTables
{
    public required IReadOnlyList<Zone> Zones { get; init; }
    public required IReadOnlyList<BiomeKind> Biomes { get; init; }

    /// <summary>The structures that stand in its biomes. None: a world of caves alone.</summary>
    public IReadOnlyList<StructureKind> Structures { get; init; } = [];

    /// <summary>Its key places, fixed when it is made (decision 0054). None: no way out of the first area but by digging.</summary>
    public IReadOnlyList<KeyPlace> Keys { get; init; } = [];

    /// <summary>What comes of itself, a line each (decision 0062). None: nothing comes.</summary>
    public IReadOnlyList<SpawnRule> Spawns { get; init; } = [];

    /// <summary>The game's own tables.</summary>
    public static readonly WorldTables Game = new()
    {
        Zones = WorldShape.Zones, Biomes = global::Game.Content.Biomes.All, Structures = global::Game.Content.Structures.All,
        Keys = global::Game.Content.Structures.Keys, Spawns = global::Game.Content.Spawns.All,
    };
}
