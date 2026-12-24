// The Sleepy Mole as it stands (decision 0141): who has a bed there and for how long, who is there just now, and what of it the player has a part in. There is one in a world, made when somebody first comes to it.
// It is saved (Saves/TavernJson.cs) and hashed (Tavern.Mixed): a new field goes into both.

using Engine;

namespace Game.Sim;

public sealed class TavernState
{
    /// <summary>The north-west corner of its hollow, in tiles: every place in AmberhollowPlan is counted from there.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>How many seconds of the calendar were slept away, or sat away by the fire, beside those that were played.</summary>
    public double Slept { get; set; }

    /// <summary>What decides everything there that chance decides: its own, so that nobody's luck elsewhere turns on what is ordered at a bar.</summary>
    public required Mulberry32 Chance { get; init; }

    /// <summary>A number of this world's own, by which it is settled who comes on which evening and when: the same however often it is asked.</summary>
    public required uint Seed { get; init; }

    /// <summary>The last noon at which beds were let (the first day's is 0; Never before any was), and every bed that is taken or spoken for.</summary>
    public int Day { get; set; } = Never;
    public const int Never = -9;
    public List<Stay> Stays { get; } = [];

    /// <summary>Whoever is there now, while the player is near enough to see any of them.</summary>
    public List<Guest> People { get; } = [];

    /// <summary>True while Ebbe plays; and how long this song has lasted, or this rest between two.</summary>
    public bool Plays { get; set; }
    public double PlaysFor { get; set; }

    /// <summary>When the Stranger is back at his table, in hours since the first midnight; 0 while he is there.</summary>
    public double StrangerBack { get; set; }
}
