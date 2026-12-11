// What kind of thing is under a point of the window (Spot.cs, Layout.At).

namespace Game.Ui;

public enum SpotKind
{
    /// <summary>Nothing of the interface: the world.</summary>
    World,

    /// <summary>A window's background: a click there is the interface's and does nothing.</summary>
    Panel,

    /// <summary>A slot of the bag, by its number (0 to 39; the hotbar is 0 to 9).</summary>
    Slot,

    /// <summary>A button of the pause menu, by its place in the menu.</summary>
    PauseButton,

    /// <summary>The line of the chat being typed into.</summary>
    ChatField,

    /// <summary>A tab of the page above the bag: 0 the gear, 1 the skills. A click shows that page.</summary>
    Tab,
}
