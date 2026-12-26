// How far a throw of a game of dice has come (DiceGame.Step; decision 0150).

namespace Game.Sim;

public enum DiceStep
{
    /// <summary>It is the player's to say: throw again, or keep it.</summary>
    Waits,

    /// <summary>The other thinks for a moment.</summary>
    Thinks,

    /// <summary>The die is on its way.</summary>
    Rolls,

    /// <summary>It lies there, and both look at it.</summary>
    Lies,

    /// <summary>Somebody has twenty.</summary>
    Over,
}
