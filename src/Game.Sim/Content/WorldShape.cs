// The world's shape (engine guide §8.8 [model], decisions 0047 and 0160): zones from the centre out, one line each, each
// filled by the biomes of the table that name it. The first zone is the first area, a disc of 96 tiles whose
// chambers and passages the plan lays out, its edge exact; then a band of rimstone to 116; and then the island and
// its sea, without end: its lands share it by a field and run into one another, sand lies along its shore, and the
// sea round it goes from shallows one wades to the dark where the world ends (IslandShape.cs). Every edge of the
// first two zones but the first area's
// is moved by a warp of noise, at most Warp tiles. In a zone of several biomes that is no island they share it in
// sectors that the seed turns, whose borders wander by Wobble tiles more, and across a border the cave's openness
// blends over Blend tiles: the tests' own tables are made so.
// Data only; Game.Gen's BiomeMap reads it.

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
        // The island: its own ways, narrow and winding, run through all its lands and over the borders between them.
        // The sea's kinds end so many tiles from the shore: near enough that from the shallows' edge the dark is seen
        // (a window shows 28 tiles); the shelf grows broad when there are isles to put on it (the plan's second stage).
        new()
        {
            Name = "ring", Ways = new NoiseRule(26, 2, 0.08) { Ridged = true },
            Island = new IslandShape
            {
                // Out past the two lands round home, three far ones, each as large as a tenth of the island or so (decision 0271).
                Far = [new() { Biome = "reedmere", Share = 0.11, Lies = FarLies.Shore, Masses = 34 }, new() { Biome = "whitefell", Share = 0.12, Lies = FarLies.End, Masses = 38, Shore = "rimestrand", Shallows = "rime-sea", Shelf = "rime-shelf" }, new() { Biome = "underglow", Share = 0.10, Lies = FarLies.Inland, Masses = 60 }],
                // And out at sea the isles, each a land of its own (decision 0272).
                Isles =
                [
                    new() { Biome = "isle-of-ruins", Across = 460, Beach = 5 }, new() { Biome = "isle-of-fire", Across = 400, Beach = 8, Strand = "cinderstrand", Shallows = "cinder-sea" },
                    new() { Biome = "palm-isle", Across = 380, Beach = 11, Shallows = "coral-shallows" }, new() { Biome = "quiet-isle", Across = 230, Count = 2, Beach = 7 },
                ],
                Strand = "strand", Rock = "saltstone-wall", Vales = new ValeShape(), Masses = new MassShape(),
                Sea = [("shallows", 10), ("shelf", 18), ("deep", 26), ("dusk", 30), ("dark", 34), ("night", IslandShape.Endless)],
            },
        },
    ];
}
