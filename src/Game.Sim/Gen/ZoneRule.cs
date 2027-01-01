// A zone of the world's shape, resolved for generation (BiomeRules.cs): where it begins and ends, in tiles from
// the centre, how many tiles before its end it closes, how many rounds its sectors go, the biomes that fill it
// with their shares, in the order of the table, and its own ways, if it has any.

using Game.Content;

namespace Game.Gen;

public sealed record ZoneRule(Zone Kind, int Inner, int Outer, int Closing, int Rounds, int[] Biomes, int[] Shares, Field? Ways)
{
    /// <summary>True if it goes on without end.</summary>
    public bool Endless => Outer == Zone.Endless;

    /// <summary>The shares of its biomes, added up.</summary>
    public int TotalShare { get; } = Shares.Sum();

    /// <summary>
    /// For an island (Zone.Island, decision 0160): its lands, the biomes of it that have rock, in the order of the table
    /// with their shares; the biome of its beach; and its sea from the shore out, each kind's biome and how many tiles
    /// from the shore it ends. All empty for a zone that is none.
    /// </summary>
    public int[] Lands { get; init; } = [];
    public int[] LandShares { get; init; } = [];
    public int Strand { get; init; } = -1;

    /// <summary>For an island: the biome of each of its far lands and of each of the isles out at sea, in the order of its shape's lists (decisions 0271 and 0272).</summary>
    public int[] Far { get; init; } = [];
    public int[] Isles { get; init; } = [];

    /// <summary>And of each far land the biomes of a shore of its own, its beach, its shallows and its shelf; -1 for one that has the island's (decision 0278). Whether any has.</summary>
    public (int Beach, int Shallows, int Shelf)[] FarShores { get; init; } = [];
    public bool AnyFarShore { get; init; }

    /// <summary>And the biome of the shallows round each isle: the sea's own, if it names none.</summary>
    public int[] IsleShallows { get; init; } = [];

    /// <summary>And which biome the beach of each is: the island's own, or one of the isle's.</summary>
    public int[] IsleStrands { get; init; } = [];
    public (int Biome, double To)[] Sea { get; init; } = [];

    /// <summary>For an island: the rock of its coast (IslandShape.Rock, decision 0163) and the ground under it (that rock's own), or none.</summary>
    public ushort CoastWall { get; init; }
    public ushort CoastGround { get; init; }
}
