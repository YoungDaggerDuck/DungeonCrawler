// A mug that somebody behind the bar has thrown to the player in the fight with the Stranger (decision 0149): through the air for a moment, and then it stands there until it is drunk or nobody has wanted it. Saved (Saves/DareJson.cs) and hashed (Dare.Mixed): a new field goes into both.

namespace Game.Sim;

public sealed class ThrownMug
{
    /// <summary>Where it was thrown from, and where it comes down, in art pixels; and how long ago it was thrown.</summary>
    public required double FromX { get; init; }
    public required double FromY { get; init; }
    public required double X { get; init; }
    public required double Y { get; init; }
    public double For { get; set; }
}
