// What one of the waking stone's hands is doing (Waking.Hands.cs; decision 0122), its seconds counted in StoneHand.For.

namespace Game.Sim;

public enum HandAct : byte
{
    /// <summary>On the floor beside it.</summary>
    Rests,

    /// <summary>Up, and over to whoever it is after.</summary>
    Lifts,

    /// <summary>Over them, going where they go.</summary>
    Hovers,

    /// <summary>It has chosen its tile, and goes nowhere else.</summary>
    Aims,

    /// <summary>On its way down.</summary>
    Falls,

    /// <summary>Stuck in the floor where it fell: its cuff is in reach of a pick.</summary>
    Sticks,

    /// <summary>Back to where it rests.</summary>
    Returns,
}
