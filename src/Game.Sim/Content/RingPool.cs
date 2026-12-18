// A pool of water inside a band of a ringed place (decision 0081): the meadow's pond, wide and shallow, a part of its
// place and not a place of its own. RingedRule holds one or none; Gen/Forms/Ringed.cs lays it after the doors and
// before anything is strewn, from a generator of its own.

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

    /// <summary>How many lobes in a row, west to east, from LobesLeast to LobesMost.</summary>
    public int LobesLeast { get; init; } = 1;
    public int LobesMost { get; init; } = 1;

    /// <summary>A lobe's radius across, from Smallest to Largest.</summary>
    public int Smallest { get; init; } = 3;
    public int Largest { get; init; } = 4;

    /// <summary>How far apart two lobes' middles stand, from StepLeast to StepMost.</summary>
    public int StepLeast { get; init; } = 2;
    public int StepMost { get; init; } = 3;

    /// <summary>
    /// How much shallower than wide a lobe is, in halves: a tile is in a lobe of radius r if (2dx)² + (Squash · dy)² is
    /// under (2r + 1)². 2 is a disc; 4 is half as deep as it is wide; 5 gives a lobe three tiles deep whose top and
    /// bottom rows are a tile shorter at each end, whatever its radius from 3 to 5.
    /// </summary>
    public int Squash { get; init; } = 5;

    /// <summary>
    /// Each lobe's squashed disc is laid again so many times, each a tile further down. With 1 a lobe has an even number
    /// of rows, so its end is two tiles high and never a tip a tile wide (a lobe of three rows, 7, 9 and 7 long, ends in
    /// a spike of water at each end of its middle row).
    /// </summary>
    public int Deepened { get; init; } = 1;

    /// <summary>How far up or down a lobe after the first may lie from the first, at most.</summary>
    public int Strays { get; init; }

    /// <summary>At least so many tiles of its band between it and the band's outer edge, on every side.</summary>
    public int Inset { get; init; } = 5;
}
