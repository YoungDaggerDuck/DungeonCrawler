// What a line in the water is at (Angling.cs; decision 0157).

namespace Game.Sim;

public enum AngleAct
{
    /// <summary>The rod goes back and over; and the float is in the air.</summary>
    Swings, Flies,

    /// <summary>The float lies there; something nibbles at it; something has taken it under.</summary>
    Waits, Nibbles, Bites,

    /// <summary>Something is on the line.</summary>
    Fights,

    /// <summary>It comes out of the water and into the hand; and an empty line comes in.</summary>
    Lands, ComesIn,
}
