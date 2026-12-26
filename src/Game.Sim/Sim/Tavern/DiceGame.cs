// A game of dice under way at the tavern (Tavern.Dice.cs; decision 0150): what is played for, how much each has, and how the throw stands. One at a time, in TavernVisit. Saved (Saves/TavernVisitJson.cs) and hashed (Tavern.Mixed): a new field goes into both.

namespace Game.Sim;

public sealed class DiceGame
{
    /// <summary>How many coins each has put on the table; 0 for nothing.</summary>
    public required int Stake { get; init; }

    /// <summary>What the player has kept, what the other has, and what has been thrown this turn and is not kept yet.</summary>
    public int Yours { get; set; }
    public int Theirs { get; set; }
    public int Pot { get; set; }

    /// <summary>True in the player's turn.</summary>
    public bool Mine { get; set; } = true;

    /// <summary>The side the die shows, or will show once it lies; 0 before the first throw. And what was thrown before it this turn, three bits each, the last of it lowest.</summary>
    public int Face { get; set; }
    public uint Before { get; set; }

    public DiceStep Step { get; set; }

    /// <summary>For how long it has been so, in seconds; and how long the other thinks this time.</summary>
    public double For { get; set; }
    public double Thinks { get; set; }

    /// <summary>True once the player has twenty; false while nobody has, or the other.</summary>
    public bool Won => Step == DiceStep.Over && Yours >= Content.TavernDice.Wins;
}
