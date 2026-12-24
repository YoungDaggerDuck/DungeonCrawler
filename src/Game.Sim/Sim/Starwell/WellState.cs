// One Starwell while somebody is near it (decision 0125): what the whale does and where she is. What has been done there for good is in its tiles: a star that is awake is another kind of tile, and a gift given is the
// middle's own kind. So a well nobody is at has no state.

namespace Game.Sim;

public sealed class WellState
{
    /// <summary>The tile of its middle.</summary>
    public required int HomeX { get; init; }
    public required int HomeY { get; init; }

    public WellAct Act { get; set; }

    /// <summary>For how long she has done it. While she sleeps, for how long somebody has walked on the water; standing still counts for more.</summary>
    public double For { get; set; }

    /// <summary>Her nose, in art pixels, where it was a tick ago, and which way she goes: a length of 1.</summary>
    public double X { get; set; }
    public double Y { get; set; }
    public double PreviousX { get; set; }
    public double PreviousY { get; set; }
    public double DirX { get; set; } = 1;
    public double DirY { get; set; }

    /// <summary>How fast she swims, in art pixels a second: it changes slowly.</summary>
    public double Speed { get; set; }

    /// <summary>For how long yet the last step that was heard draws her.</summary>
    public double Hears { get; set; }

    /// <summary>Whether its gift has been given, and her calf is with her.</summary>
    public bool Given { get; set; }
}
