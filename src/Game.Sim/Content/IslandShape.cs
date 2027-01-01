// The shape of the island a world is (decision 0160; the owner, 26 December 2026, of three shapes a world could have: "I like A
// most": one great island with every land on it, the sea its rim). Numbers only; Game.Gen's Island reads them and makes
// the shore of a seed from them.
//
// An island is a few round lobes run together, the first round the world's centre so that home lies well inland, their
// outline moved by fields of noise at three sizes: the largest gives it bays and capes, the smallest the small turns of a
// shore. Round it the land ends in bands by how far a tile lies from the water: sand where the shore is a beach, none
// where rock stands in the sea (a cape, or a rocky stretch of a straight shore), but for a pocket of sand here and
// there among the rock; then the sea, each kind a biome of its own, out to where the world ends in the dark. Nothing of
// it is high: the rock at the water is the cave's own, a tile high as everywhere (the owner, 27 December 2026: "No
// higher cliffs needed. Would mess up mining etc.").

namespace Game.Content;

public sealed record IslandShape
{
    /// <summary>About how many tiles across it is, shore to shore: a seed's island is some tenths more or less.</summary>
    public int Across { get; init; } = 2000;

    /// <summary>
    /// Within this many tiles of the centre there is land whatever the seed, and no shore within some screens more: home
    /// lies well inland. What a world has a set number of stands within it (Landmarks), near home, as it did when the
    /// world was a ring; and a plan that looks no further never asks where the shore is.
    /// </summary>
    public int HomeLand { get; init; } = 380;

    /// <summary>How many lobes besides the one round the centre, at the least and at the most.</summary>
    public int FewestLobes { get; init; } = 3;
    public int MostLobes { get; init; } = 5;

    /// <summary>
    /// How deeply its shore is cut: 1 for bays and capes, 2 for long inlets and necks of land. The owner, 27 December 2026:
    /// "Some B some C maybe?": so it is between the two, and a field says where it is cut the deeper.
    /// </summary>
    public double Ragged { get; init; } = 1.0;
    public double MoreRagged { get; init; } = 1.1;

    /// <summary>How broad a beach is on a straight shore, in tiles, and how much broader in a bay; at a cape there is none.</summary>
    public double Beach { get; init; } = 8;
    public double BayBeach { get; init; } = 34;

    /// <summary>
    /// Where rock stands in the sea along a shore that is no cape: where a field of its own is under this. A field of two
    /// octaves is under 0.41 over three tenths of the ground, under 0.35 over two, under 0.45 over four. With its capes,
    /// which are a twelfth of a shore, and its deep bays, a quarter of it and sand all along, 0.45 leaves about a third
    /// of a shore to rock and its pockets of sand.
    /// </summary>
    public double Rocky { get; init; } = 0.45;

    /// <summary>
    /// Pockets of sand among the rock, on a cape or a rocky stretch (the owner, 27 December 2026: "love the rocks and
    /// pickets of sand"): where a finer field is over this, along about a third of such a shore; and how broad one is at
    /// its middle, in tiles: it runs out to nothing at its ends.
    /// </summary>
    public double SandPockets { get; init; } = 0.58;
    public double PocketBeach { get; init; } = 6;

    /// <summary>
    /// The rock of its coast, by name ("" for none; decision 0163): within some tiles of the water, or of a beach's back, the land's rock is this
    /// one, weathered pale by the sea, in place of the land's own. How many tiles in it goes, at the least and at the most (a field
    /// says where between); and off a shore with no beach it stands in the shallows too, here and there, as far out as so many
    /// tiles (the owner, 27 December 2026: "love the rocks and pickets of sand").
    /// </summary>
    public string Rock { get; init; } = "";
    public double RockLeast { get; init; } = 3;
    public double RockMost { get; init; } = 9;
    public double RockOut { get; init; } = 7;

    /// <summary>
    /// The share of that depth, from the water in, over which the coast's rock stands under the open sky, on the beach's own sand: the rock at the water is in the day, and where a cave comes out through it there is
    /// a pocket of sand in the sun. Past it the rock and the sand under it lie under the land's roof.
    /// </summary>
    public double RockOpen { get; init; } = 0.5;

    /// <summary>
    /// Toward a shore with no beach the land's caves close, within so many tiles of it: rock stands at the water there, and only
    /// a way that was planned comes out through it. (Toward a beach a cave is as anywhere: a mouth here, rock there.)
    /// </summary>
    public double RockyCloses { get; init; } = 7;

    /// <summary>How far from the shore a kind of sea ends that goes on without end.</summary>
    public const double Endless = 1e12;

    /// <summary>The biome of its beach, by name.</summary>
    public required string Strand { get; init; }

    /// <summary>
    /// The sea, from the shore out: each kind's biome by name, and how many tiles from the shore it ends. The first, the
    /// shallows, is broader in a bay by so much, and each edge wanders by a tile or two. The last goes on without end.
    /// </summary>
    public required (string Biome, double To)[] Sea { get; init; }
    public double BayShallows { get; init; } = 22;

    /// <summary>
    /// How its lands share it: side by side across the island's own way from its wet side to its dry one, each to a side
    /// of a border that goes by the centre, so that every land lies within reach of home. The border wanders: by so many
    /// tiles for the whole of a field of this scale, which folds it into great lobes and leaves pieces of one land in the
    /// other (the owner, 26 December 2026, of the lands: "not as cut off biome by biome"); by so many more for a finer
    /// one; and by a few tiles from rock to rock, so that it is nowhere a line. Within some screens of the centre it
    /// wanders less, the nearer the less, so that each land has its part of what lies round home.
    /// </summary>
    public NoiseRule Lands { get; init; } = new(760, 1, 0.5);
    public double LandsWander { get; init; } = 1600;
    public double LandsTurns { get; init; } = 400;
    public double LandsRagged { get; init; } = 9;

    /// <summary>
    /// And by so many tiles for the whole of a field about a hundred tiles across, near home as anywhere (decision 0173): enough that the border doubles back on itself, so that tongues of the one land lie in the other, and whole pieces of it, one or two
    /// screens across, some way off.
    /// </summary>
    public double LandsFolds { get; init; } = 420;

    /// <summary>
    /// How broad the belt along that border is, in tiles, at the least and at the most, in which the two lands lie strewn in each other (decision 0173,
    /// Game.Gen's Meeting; the plan: "for 20 to 60 tiles"), and over which their caves blend. About a pocket it is as broad as the pocket has room for.
    /// </summary>
    public double BeltLeast { get; init; } = 20;
    public double BeltMost { get; init; } = 60;

    /// <summary>
    /// The far lands (decision 0271): each one great piece of the island out past the lands that share the rest, no nearer to the middle of the world than so many tiles, and so many tiles of those lands between any two. None: an island of its lands alone.
    /// </summary>
    public FarLand[] Far { get; init; } = [];
    public int FarFrom { get; init; } = 470;
    public int FarApart { get; init; } = 120;

    /// <summary>The islands out at sea, each a land of its own (decision 0272). None: nothing but sea past the shore.</summary>
    public IsleShape[] Isles { get; init; } = [];

    /// <summary>Its valleys: ways nobody built, open to the sky (decision 0165). None: an island of caves alone.</summary>
    public ValeShape? Vales { get; init; }

    /// <summary>Its masses of harder rock, in layers (decision 0181). None: an island of the lands' own rock alone.</summary>
    public MassShape? Masses { get; init; }
}
