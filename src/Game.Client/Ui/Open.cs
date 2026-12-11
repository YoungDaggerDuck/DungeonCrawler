// Which of the interface's windows are open (Interface.cs): the bag, the crafting window beside it, the chat,
// the pause menu. The layout (Layout.cs) places what is shown for each, and what is under the pointer depends
// on what is open. The crafting window is never open without the bag.

namespace Game.Ui;

[Flags]
public enum Open
{
    None = 0,
    Bag = 1,
    Chat = 2,
    Paused = 4,
    Crafting = 8,
}
