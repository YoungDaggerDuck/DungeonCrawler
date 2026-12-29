// What rock is like that dripping water has left: rimstone (decision 0190). The owner, 28 December 2026: "something like 1, but let's make it better! More natural shapes etc." TerrainPainter.Drips.cs carves it.
//
// Nothing in it is set in line. Along a wall it goes from one thing to another, some twenty pixels each: a great drip with small ones about it and a stub grown up under it; a fall of stone that ran down the wall and froze, in folds and
// tiers; or an open place, dark, with a thin drip or two. All of it hangs from one lip along the brim, and is paler where it is youngest: at the tips, along the edges of the tiers, on the heads of the stubs. Lengths are in art pixels,
// or shares of a front's height.

namespace Game.Art.Terrain;

public sealed record DripLook
{
    /// <summary>How long each thing is along the wall; and the share of them that are falls, and open places.</summary>
    public required float Pitch { get; init; }
    public required float Falls { get; init; }
    public required float Opens { get; init; }

    /// <summary>A great drip: how broad to each side, and how long, from and to; and how much it bends.</summary>
    public required (float From, float To) Half { get; init; }
    public required (float From, float To) Long { get; init; }
    public required float Bend { get; init; }

    /// <summary>How deep the lip along the brim is, how broad a fall is to each side, and the share of drips and stubs with a wet light on them.</summary>
    public required float Lip { get; init; }
    public required float Fall { get; init; }
    public required float Wet { get; init; }

    /// <summary>How uneven its brim is, and its foot.</summary>
    public required float Tall { get; init; }
    public required float Foot { get; init; }

    public static readonly DripLook Rimstone = new()
    {
        Pitch = 19, Falls = 0.26f, Opens = 0.08f, Half = (4.4f, 7.0f), Long = (0.50f, 0.80f), Bend = 1.6f, Lip = 4.0f, Fall = 8.5f, Wet = 0.42f, Tall = 2.0f, Foot = 2.2f,
    };
}
