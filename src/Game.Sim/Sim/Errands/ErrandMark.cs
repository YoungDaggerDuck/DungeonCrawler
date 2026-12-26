// What is seen over the head of somebody of the tavern who has something to do with an errand (decision 0156).

namespace Game.Sim;

public enum ErrandMark
{
    None,

    /// <summary>They have something to ask.</summary>
    Asks,

    /// <summary>They are waiting for what the player has with them, or has done.</summary>
    Takes,
}
