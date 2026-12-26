// What happens in a game of dice that somebody has something to say to (TavernDice.Says; decision 0150).

namespace Game.Content;

public enum DiceMoment
{
    /// <summary>A game begins.</summary>
    Begins,

    /// <summary>The mole has eaten what the player had thrown; or what they had.</summary>
    EatsYours, EatsTheirs,

    /// <summary>They keep what they have thrown; the player does.</summary>
    TheyKeep, YouKeep,

    /// <summary>The player has twenty; or they have.</summary>
    YouWin, TheyWin,
}
