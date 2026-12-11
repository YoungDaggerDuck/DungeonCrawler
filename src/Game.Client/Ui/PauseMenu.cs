// The pause menu's buttons (engine guide §7: while paused, the simulation is not stepped and the interface
// still is). Escape with nothing open, or a gamepad's Start, pauses; the game is saved once as it pauses. The
// interface (Interface.cs) keeps which button the gamepad's focus is on and says what was chosen; the window
// (App) carries out quitting, and the interface's size goes into the settings.

namespace Game.Ui;

public static class PauseMenu
{
    /// <summary>The panel's title.</summary>
    public const string Title = "Paused";

    /// <summary>The buttons, top to bottom, each with its words.</summary>
    public static readonly (PauseChoice Choice, string Words)[] Choices =
    [
        (PauseChoice.GoOn, "Go on"),
        (PauseChoice.Larger, "Interface larger"),
        (PauseChoice.Smaller, "Interface smaller"),
        (PauseChoice.LeaveToTitle, "Save, go to title"),
        (PauseChoice.SaveAndQuit, "Save and quit"),
    ];
}
