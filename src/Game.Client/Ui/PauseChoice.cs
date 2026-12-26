// What a button of the pause menu does (PauseMenu.cs).

namespace Game.Ui;

public enum PauseChoice
{
    /// <summary>Back to the game.</summary>
    GoOn,

    /// <summary>The interface a step larger, and the setting saved.</summary>
    Larger,

    /// <summary>The interface a step smaller, and the setting saved.</summary>
    Smaller,

    /// <summary>The music's volume a step up (a step down with the right button), and the setting saved.</summary>
    Music,

    /// <summary>The sounds' volume the same.</summary>
    Sounds,

    /// <summary>The world saved and let go, and the title menu shown (Running).</summary>
    LeaveToTitle,

    /// <summary>The world saved, and the game closed.</summary>
    SaveAndQuit,
}
