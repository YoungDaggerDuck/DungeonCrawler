// What the interface took of a frame's input (engine guide §9: the interface acts on input first, and what it
// does not take goes to the world). The controls (Game.Client's Input/Controls.cs) leave alone what is taken.

namespace Game.Ui;

[Flags]
public enum Taken
{
    None = 0,

    /// <summary>The mouse's buttons: a press that began over the interface, or any while a window is open. The aim still follows the pointer.</summary>
    Pointer = 1,

    /// <summary>Every key: the chat is being typed into. The player stands still.</summary>
    Keyboard = 2,

    /// <summary>The number keys: one pressed over a slot of the bag swaps it with the hotbar.</summary>
    Numbers = 4,

    /// <summary>The wheel: turned over a window.</summary>
    Wheel = 8,

    /// <summary>The gamepad's buttons for use and the hotbar: a window is open, and the pad works it. The sticks still walk and aim.</summary>
    Pad = 16,

    /// <summary>The sticks: the chat is typed into, and the player stands still.</summary>
    Sticks = 32,

    /// <summary>The right trigger: it was held as a window opened or the game paused, and is not the world's until let go.</summary>
    Trigger = 64,

    /// <summary>The left mouse button alone: its press began over the interface, or it was held as a window opened or shut.</summary>
    LeftButton = 128,

    /// <summary>The right mouse button alone, the same.</summary>
    RightButton = 256,

    /// <summary>The press of E (or the pad's A) that opened a station's window: it is not the player's to interact with.</summary>
    Interact = 512,
}
