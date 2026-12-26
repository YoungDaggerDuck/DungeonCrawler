// One place in Amberhollow for somebody to be (decision 0140; AmberhollowPlan.Spots, written from the mock-up): where they sit or stand, in pixels from the hollow's north-west corner, which way they look, how high they sit (0: they stand, or lie),
// the line they are drawn on, the company it belongs to (those of one company talk with one another; "" for none), the tile one comes to it from, and where on a table a mug of theirs stands: its place and the line that is drawn on (0, 0, 0: nowhere).

namespace Game.Content;

public readonly record struct TavernSpot(TavernSpotKind Kind, double X, double Y, SpotWay Way, double Seat, double Line, string Group, int FromX, int FromY, double MugX = 0, double MugY = 0, double MugLine = 0)
{
    /// <summary>True for one that somebody sits on.</summary>
    public bool Sits => Seat > 0;

    /// <summary>True where there is a table for a mug.</summary>
    public bool Tabled => MugLine > 0;
}
