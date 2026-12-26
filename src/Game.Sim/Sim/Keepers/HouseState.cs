// The keepers' house while somebody is near it (decision 0126): how long since each thing there was set going. What has been done for good is in its tiles (the mirror's turns, a lid gone, a way dry, the flower opened), so a house
// nobody is at has no state, and one come back to is as it was left.

namespace Game.Sim;

public sealed class HouseState
{
    /// <summary>The tile of the middle of its flower.</summary>
    public required int HomeX { get; init; }
    public required int HomeY { get; init; }

    /// <summary>For how long the sand has run and the water has sunk; and for how long all three rooms have been awake.</summary>
    public double Runs { get; set; }
    public double Sinks { get; set; }
    public double Awake { get; set; }
}
