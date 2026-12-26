// The sounds the interface makes (engine guide §10): a click on what it takes, a window opening and shutting.
// Names are the sound library's (Game.Audio). The interface raises them (Interface.Cue) and knows nothing of
// what plays them.

namespace Game.Ui;

public static class UiSounds
{
    public const string Click = "ui.click";
    public const string Open = "ui.open";
    public const string Shut = "ui.shut";

    /// <summary>A sheet of paper taken out or put away: the map.</summary>
    public const string Paper = "ui.paper";

    public static IEnumerable<string> Names => [Click, Open, Shut, Paper];
}
