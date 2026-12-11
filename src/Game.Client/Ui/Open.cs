// Which of the interface's windows are open (Interface.cs): the bag, the chat, the pause menu. The layout
// (Layout.cs) places what is shown for each, and what is under the pointer depends on what is open.

namespace Game.Ui;

[Flags]
public enum Open
{
    None = 0,
    Bag = 1,
    Chat = 2,
    Paused = 4,

    /// <summary>With the bag open, the page above it shows the skills, not the gear.</summary>
    Skills = 8,
}
