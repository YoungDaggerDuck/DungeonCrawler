// What rock is like that is boulders in rows, each row standing out farther than the one over it (decision 0190): the cobbles under turf, one of the three the owner had ("FUCKING LOVE all 3"). TerrainPainter.Cobbles.cs carves it.
// Lengths are in art pixels; a share is of 1.

namespace Game.Art.Terrain;

public sealed record CobbleLook
{
    /// <summary>How many rows there are, how broad a boulder is and how much that varies.</summary>
    public required int Rows { get; init; }
    public required float Pitch { get; init; }
    public required float Stray { get; init; }

    /// <summary>How much of the upper side of a lower row is seen, how uneven the rows lie, and how far a boulder's upper edge bulges.</summary>
    public required float Ledge { get; init; }
    public required float Uneven { get; init; }
    public required float Arc { get; init; }

    /// <summary>How broad the sides are that turn away, how much they turn, and how much the whole of it does.</summary>
    public required float Side { get; init; }
    public required float Turn { get; init; }
    public required float Round { get; init; }

    /// <summary>How uneven its brim is and its foot, and how far under a boulder's edge it is dark.</summary>
    public required float Tall { get; init; }
    public required float Foot { get; init; }
    public required float Under { get; init; }

    public static readonly CobbleLook Turf = new()
    {
        Rows = 2, Pitch = 11, Stray = 0.24f, Ledge = 1.4f, Uneven = 1.3f, Arc = 1.0f, Side = 1.8f, Turn = 0.85f, Round = 0.95f, Tall = 2.0f, Foot = 2.4f, Under = 1.5f,
    };
}
