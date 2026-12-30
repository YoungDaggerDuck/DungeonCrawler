// How a ringed place grows (decision 0070; Game.Gen's Forms/Ringed.cs): a natural place, a pond or a meadow, as a line of
// the structure table. Its shape is a few round lobes in a row, each of a radius drawn between two numbers, their
// middles a set step apart and strayed a little; its bands run from the outline inwards, each so many tiles deep, the
// last filling the middle; things are strewn over a band by rule; and it has a door or two on its edge, with the place
// the console stands the player just inside the first. Everything it lays is a letter of its kind's legend or of the
// table, so a new place is a definition from its first tile to its last. Data only.

namespace Game.Content;

public sealed record RingedRule
{
    /// <summary>How many round lobes lie in a row; 1 is nearly a disc.</summary>
    public int Lobes { get; init; } = 3;

    /// <summary>A lobe's radius, in tiles, drawn from Smallest to Largest.</summary>
    public int Smallest { get; init; } = 4;
    public int Largest { get; init; } = 5;

    /// <summary>How far apart the lobes' middles stand along the row, in tiles.</summary>
    public int Step { get; init; } = 3;

    /// <summary>How far a lobe's middle is moved from its station, along the row and across it, at most.</summary>
    public int Strays { get; init; } = 1;

    /// <summary>Which way the row runs.</summary>
    public RingLies Lies { get; init; } = RingLies.Either;

    /// <summary>For a hollow in the rock (decision 0181): the shape of its room, in place of the lobes above. Null for a place of lobes.</summary>
    public RoomShape? Room { get; init; }

    /// <summary>The bands, from the outline inwards; the last, 0 deep, fills the middle.</summary>
    public required RingBand[] Bands { get; init; }

    /// <summary>What is strewn, in this order.</summary>
    public RingStrewn[] Strewn { get; init; } = [];

    /// <summary>How many doors it has on its edge: 1 or 2, each on a side of its own; none for a room in the rock.</summary>
    public int Doors { get; init; } = 1;

    /// <summary>A pool of water inside one of its bands (decision 0081), or none.</summary>
    public RingPool? Pool { get; init; }

    /// <summary>
    /// Patches of another ground laid after the pool and before anything is strewn (decision 0095), each in a shape as a
    /// pool's, so many of each as its ManyLeast to ManyMost, each line from a generator of its own: the meadow's darker
    /// grass and its bare earth. A patch's ground stands, so it parts no walk.
    /// </summary>
    public RingPool[] Patches { get; init; } = [];

    /// <summary>A way over its water to the island in it (decision 0230), laid after all that is strewn, from a generator of its own.</summary>
    public RingCrossing? Crossing { get; init; }
}
