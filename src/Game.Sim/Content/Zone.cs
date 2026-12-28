// A zone of the world's shape (WorldShape.cs, decision 0047): a disc or a ring round the centre, out to so many
// tiles, filled by the biomes of the table that name it. The first zone begins at the centre; each other begins
// where the one before it ends. Data only. ("Zone", not "layer": TileLayer and the collision Layers have that.)

namespace Game.Content;

public sealed record Zone
{
    /// <summary>A zone that goes on without end.</summary>
    public const int Endless = int.MaxValue;

    /// <summary>The name biomes give to say they are in it.</summary>
    public required string Name { get; init; }

    /// <summary>How many tiles from the centre it ends; Endless for none.</summary>
    public int Outer { get; init; } = Endless;

    /// <summary>How many times round its biomes' sectors go: with two biomes and 2 rounds, four sectors A B A B.</summary>
    public int Rounds { get; init; } = 1;

    /// <summary>How many tiles before its outer edge the rock closes in, so that nothing open touches what is beyond.</summary>
    public int Closing { get; init; }

    /// <summary>
    /// Ways of its own, shared by all its biomes: open where the rule's field is under its threshold (a ridged
    /// field, for narrow winding ways). Being one field across the zone, a way runs on over a border between its
    /// biomes, and joins their caves; no pit is dug in one. None: no ways but its biomes' own caves.
    /// </summary>
    public NoiseRule? Ways { get; init; }

    /// <summary>
    /// For a zone that is an island and its sea (decision 0160): its shape. Its biomes with rock share its land by a field,
    /// not in sectors; those without (BiomeKind.Flat) are its beach and its sea, by how far a tile lies from the shore.
    /// </summary>
    public IslandShape? Island { get; init; }
}
