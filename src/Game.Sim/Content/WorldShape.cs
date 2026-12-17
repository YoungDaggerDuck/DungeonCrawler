// The world's shape (engine guide §8.8 [model], decision 0047): zones from the centre out, one line each, each
// filled by the biomes of the table that name it. The first zone is the first area, a disc of 96 tiles whose
// chambers and passages the plan lays out, its edge exact; then a band of rimstone to 116; a ring to 320, shared
// by two biomes in four sectors; and the great wall, without end (decision 0048). The model's radii (140, 450,
// 520) are scaled by about 0.7 from the first area's 96. Every other edge
// is moved by a warp of noise, at most Warp tiles; within a zone of several biomes they share it in sectors that
// the seed turns, whose borders wander by Wobble tiles more, and across a border the cave's openness blends over
// Blend tiles. Data only; Game.Gen's BiomeMap reads it.

namespace Game.Content;

public static class WorldShape
{
    /// <summary>The first area is a disc of this many tiles round the centre (decision 0019).</summary>
    public const int Centre = 96;

    /// <summary>How far, in tiles, the warp moves an edge of a zone, at most, in any direction.</summary>
    public const double Warp = 8;

    /// <summary>The warp's wavelength, in tiles: how far apart its bends are.</summary>
    public const double WarpWavelength = 64;

    /// <summary>How far, in tiles across, a border between two biomes of a zone wanders, at most, besides the warp.</summary>
    public const double Wobble = 16;

    /// <summary>The wobble's wavelength, in tiles.</summary>
    public const double WobbleWavelength = 64;

    /// <summary>How far, in tiles, on either side of a border between biomes the cave's openness blends from one to the other.</summary>
    public const double Blend = 10;

    public static readonly Zone[] Zones =
    [
        new() { Name = "centre", Outer = Centre, Closing = 3 },
        new() { Name = "rimstone", Outer = 116 },
        // The ring's own ways, narrow and winding, run through both its biomes and over the borders between them.
        new() { Name = "ring", Outer = 320, Rounds = 2, Ways = new NoiseRule(26, 2, 0.08) { Ridged = true } },
        new() { Name = "great-wall" },
    ];
}
