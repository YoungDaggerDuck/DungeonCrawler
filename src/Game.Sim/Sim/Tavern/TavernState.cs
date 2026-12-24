// The Sleepy Mole as it stands (decision 0141): who is there, who is on their way, what is on its tables, what is being said, and what of it the player has a part in. There is one in a world, made when somebody first comes to it.
// It is saved (Saves/TavernJson.cs) and hashed (Tavern.Mixed): a new field goes into both.

namespace Game.Sim;

public sealed class TavernState
{
    /// <summary>The north-west corner of its hollow, in tiles: every place in AmberhollowPlan is counted from there.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>How many seconds of the calendar were slept away, or sat away by the fire, beside those that were played.</summary>
    public double Slept { get; set; }
}
