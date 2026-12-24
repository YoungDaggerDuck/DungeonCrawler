// How somebody of the tavern hides (TavernHide.cs; decision 0149).

namespace Game.Content;

public enum TavernHideKind
{
    /// <summary>Under a table: only their eyes are seen.</summary>
    Under,

    /// <summary>Behind the bar: so low that only the top of them is over it.</summary>
    Behind,

    /// <summary>In a corner or a doorway, their hands over their head.</summary>
    Corner,
}
