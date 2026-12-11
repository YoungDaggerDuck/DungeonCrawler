// The pause menu's buttons (engine guide §7: while paused, the simulation is not stepped and the interface
// still is). Escape with nothing open, or a gamepad's Start, pauses; the game is saved once as it pauses. The
// interface (Interface.cs) keeps which button the gamepad's focus is on and says what was chosen; the window
// (App) carries out quitting, and the interface's size and the volumes go into the settings. A volume is a
// level from 0 to 10, each a tenth (Volume); its button says it ("Music 50%"), from words made once.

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
        (PauseChoice.Music, "Music"),
        (PauseChoice.Sounds, "Sounds"),
        (PauseChoice.LeaveToTitle, "Save, go to title"),
        (PauseChoice.SaveAndQuit, "Save and quit"),
    ];

    /// <summary>The highest level of a volume: ten tenths.</summary>
    public const int Loudest = 10;

    /// <summary>The volumes' levels until the player changes them: the music under the sounds (decision 0043).</summary>
    public const int DefaultMusic = 6, DefaultSounds = 8;

    static readonly string[] MusicWords = [.. Enumerable.Range(0, Loudest + 1).Select(l => $"Music {l * 10}%")];
    static readonly string[] SoundWords = [.. Enumerable.Range(0, Loudest + 1).Select(l => $"Sounds {l * 10}%")];

    /// <summary>A button's words, with a volume's level where it has one: made once, so a frame makes nothing.</summary>
    public static string Words(int button, int music, int sounds) => Choices[button].Choice switch
    {
        PauseChoice.Music => MusicWords[Math.Clamp(music, 0, Loudest)],
        PauseChoice.Sounds => SoundWords[Math.Clamp(sounds, 0, Loudest)],
        _ => Choices[button].Words,
    };
}
