// A pool of water inside a band of a ringed place (decision 0081): the meadow's pond, wide and shallow, a part of its
// place and not a place of its own. RingedRule holds one or none; Gen/Forms/Ringed.cs lays it after the doors and
// before anything is strewn, from a generator of its own.
//
// Its shape is a run of blobs (decision 0089, after the way a cave sandbox lays its splotches of tiles: one blob after
// another along a path whose heading wanders), so no two pools are alike: each blob a squashed disc of its own breadth
// and depth, the next a step or so along, the path turning up or down a tile now and then. Then the shape is made one
// that reads as water: no tile of it without three others making a square with it, no bay of land a tile wide, no hole.
// The same shape lays a place's patches of another ground (RingedRule.Patches, decision 0095): the meadow's darker grass
// and its bare earth, so many of each as ManyLeast to ManyMost say.

namespace Game.Content;

public sealed record RingPool
{
    /// <summary>The letter its tiles take: of the place's legend, a ground that is an edge (water), under the sky as its band is.</summary>
    public required char Letter { get; init; }

    /// <summary>In the band of this letter.</summary>
    public required char On { get; init; }

    /// <summary>In so many places of Of there is one: 2 of 3 is two places in three.</summary>
    public int In { get; init; } = 1;
    public int Of { get; init; } = 1;

    /// <summary>How many blobs the path lays, from BlobsLeast to BlobsMost.</summary>
    public int BlobsLeast { get; init; } = 2;
    public int BlobsMost { get; init; } = 4;

    /// <summary>A blob's half breadth, west to east, from AcrossLeast to AcrossMost: a blob of 3 is 7 tiles across.</summary>
    public int AcrossLeast { get; init; } = 2;
    public int AcrossMost { get; init; } = 3;

    /// <summary>A blob's half depth, north to south, from DownLeast to DownMost: a blob of 1 is 3 tiles down.</summary>
    public int DownLeast { get; init; } = 1;
    public int DownMost { get; init; } = 2;

    /// <summary>How far east the path goes from one blob to the next, from StepLeast to StepMost: never more than a blob's half breadth, so they overlap.</summary>
    public int StepLeast { get; init; } = 1;
    public int StepMost { get; init; } = 2;

    /// <summary>How far up or down the path may wander from where it began, at most. Its heading turns by a tile a step at most.</summary>
    public int Strays { get; init; } = 1;

    /// <summary>A pool of fewer tiles than this, once its shape is made one that reads as water, is no pool.</summary>
    public int Least { get; init; } = 10;

    /// <summary>At least so many tiles of its band between it and the band's outer edge, on every side.</summary>
    public int Inset { get; init; } = 5;

    /// <summary>No tile of it deeper in its band than this, for what lies along the edge of a place (the bare stone by an oasis' walls); 0 for no bound.</summary>
    public int NoDeeper { get; init; }

    /// <summary>True for a pool whose middle is among the deepest tiles of its band, within two of the deepest: the skywell's spring in the middle of its sand (decision 0108).</summary>
    public bool Middle { get; init; }

    /// <summary>True for a pool its place is nothing without (a lagoon, an oasis): where one does not fit, others are drawn until one does.</summary>
    public bool Always { get; init; }

    /// <summary>For a patch (RingedRule.Patches): how many are laid, from ManyLeast to ManyMost, each a shape of its own.</summary>
    public int ManyLeast { get; init; } = 1;
    public int ManyMost { get; init; } = 1;
}
