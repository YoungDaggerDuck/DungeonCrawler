// The tables a world is generated from (decisions 0046, 0052 and 0054): the zones of its shape, the biomes that fill
// them, the structures that stand in them, and its key places; what comes in it of itself (decision 0062); and what
// changes in it with time (decision 0065). The game's own are Game; a test makes a world from tables of its own (a
// biome or a structure added from its definition alone, a spawn line that comes at once, a growth of seconds) by
// handing others to the plan (Game.Gen's Plan), or to a session in a world made by hand.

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

    /// <summary>What changes with time, a line each (decision 0065). None: nothing grows or comes back.</summary>
    public IReadOnlyList<GrowthRule> Growths { get; init; } = [];

    /// <summary>The kinds of valley its biomes name (decision 0165). None: no biome names one.</summary>
    public IReadOnlyList<ValeKind> Vales { get; init; } = [];

    /// <summary>What the borders of the island's lands have of their own (decision 0173). None: its lands lie strewn in each other, and nothing more.</summary>
    public IReadOnlyList<BorderKind> Borders { get; init; } = [];

    /// <summary>What the masses of harder rock in the island's land are made of (decision 0181). None: there are none.</summary>
    public IReadOnlyList<MassKind> Masses { get; init; } = [];

    /// <summary>Where there is ore, a line for each rock that has some (decision 0187). None: there is no ore.</summary>
    public IReadOnlyList<OreKind> Ores { get; init; } = [];

    /// <summary>Where chests lie about in its caves, a line for each biome that has some (decision 0212). None: there are none.</summary>
    public IReadOnlyList<ChestLies> Chests { get; init; } = [];

    /// <summary>The game's own tables.</summary>
    public static readonly WorldTables Game = new()
    {
        Zones = WorldShape.Zones, Biomes = global::Game.Content.Biomes.All, Structures = global::Game.Content.Structures.All,
        Keys = global::Game.Content.Structures.Keys, Spawns = global::Game.Content.Spawns.All,
        Growths = global::Game.Content.Growths.All, Vales = ValeKinds.All, Borders = global::Game.Content.Borders.All, Masses = MassKinds.All, Ores = global::Game.Content.Ores.All, Chests = ChestLies.All,
    };
}
