// The tables a world is generated from (decision 0046): the zones of its shape and the biomes that fill them.
// The game's own are Game; a test makes a world from tables of its own (a biome added from its definition
// alone) by handing others to the plan (Game.Gen's Plan).

namespace Game.Content;

public sealed record WorldTables
{
    public required IReadOnlyList<Zone> Zones { get; init; }
    public required IReadOnlyList<BiomeKind> Biomes { get; init; }

    /// <summary>The game's own tables.</summary>
    public static readonly WorldTables Game = new() { Zones = WorldShape.Zones, Biomes = global::Game.Content.Biomes.All };
}
