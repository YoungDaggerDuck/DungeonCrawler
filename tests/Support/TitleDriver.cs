// Running (Game.Client's Program) driven as the window drives it, with frames of plain input a tick's length
// each, in a window of 1280 × 720: for tests of the title and of the moves between it and a world (TitleTests,
// VersionTests). A test of play inside a world uses Hands over a Playing instead.

using Engine;
using Engine.Input;
using Game.Client;
using Microsoft.Xna.Framework.Input;

namespace Tests;

public sealed class TitleDriver(Running running)
{
    /// <summary>The window's size.</summary>
    public const int W = 1280, H = 720;

    readonly InputState input = new();
    (int X, int Y) mouse = (W / 2, H / 2);

    public Running Running => running;

    /// <summary>What a paste finds on the clipboard.</summary>
    public string Clipboard { get; set; } = "";

    /// <summary>
    /// The game as the window starts it, with a data folder of the test's own; newSeed is the seed a new world gets, and
    /// `cont` and `seed` the command line's --continue and --seed; always --exact, so that a world opened is the world
    /// saved and a world begun plays the same every run, its luck not stirred (decision 0064, TestLuck). A test of
    /// stirring builds its own Running, as LuckTests does.
    /// </summary>
    public static TitleDriver Start(TempFolder temp, int newSeed = 7, bool cont = false, int? seed = null) =>
        new(new Running(new Options { DataFolder = temp.Folder, Continue = cont, Seed = seed, Exact = true }, new global::Game.Art.ArtLibrary(), W, H, TestLuck.Never, () => newSeed));

    public TitleDriver Frame(HashSet<Keys>? keys = null, bool left = false, Buttons pad = 0, string typed = "")
    {
        input.Feed(new InputFrame { Keys = keys ?? [], MouseX = mouse.X, MouseY = mouse.Y, LeftButton = left, PadConnected = true, PadButtons = pad, Typed = typed }, 1.0 / 60);
        running.Update(input, 1.0 / 60, W, H, () => Clipboard);
        return this;
    }

    /// <summary>The left button pressed over a place and held there for some frames, then let go.</summary>
    public TitleDriver HoldOn(Rect at, int frames)
    {
        mouse = ((int)at.CenterX, (int)at.CenterY);
        Frame();
        for (int i = 0; i < frames; i++) Frame(left: true);
        return Frame();
    }

    public TitleDriver Click(Rect at)
    {
        mouse = ((int)at.CenterX, (int)at.CenterY);
        return Frame().Frame(left: true).Frame();
    }

    public TitleDriver Tap(Keys key) => Frame().Frame(keys: [key]).Frame();

    public TitleDriver Press(Buttons button) => Frame().Frame(pad: button).Frame();

    public TitleDriver Type(string text) => Frame(typed: text);

    public TitleDriver For(double seconds)
    {
        for (int i = 0; i < (int)Math.Round(seconds * 60); i++) Frame();
        return this;
    }
}
