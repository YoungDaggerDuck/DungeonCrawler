// Which of the interface's windows are open (Interface.cs): the bag, with all that stands round it, the chat,
// the pause menu, and the window for talking with somebody. The layout (Layout.cs) places what is shown for each, and what is under the pointer depends
// on what is open.

namespace Game.Ui;

[Flags]
public enum Open
{
    None = 0,
    Bag = 1,
    Chat = 2,
    Paused = 4,

    /// <summary>With the bag open, the page beside it shows the skills, not the gear.</summary>
    Skills = 8,

    /// <summary>The window for talking with somebody of the tavern (decision 0145): open for as long as the session says that they talk.</summary>
    Talk = 32,

    /// <summary>The window for trading with them (decision 0146), with the bag's own under it.</summary>
    Trade = 64,

    /// <summary>The tavern's notice board (decision 0147).</summary>
    Board = 128,

    /// <summary>The player's map (decision 0155), over the whole window: the world stands still behind it.</summary>
    Map = 256,

    /// <summary>With the bag open, the window of a chest over it (decision 0169), in place of the page: open for as long as the chest is.</summary>
    Chest = 512,
}
