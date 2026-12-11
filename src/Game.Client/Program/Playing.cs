// A game being played, without its window: the session, and what turns a frame's input into its ticks and
// then into where everything is drawn. App.cs owns one and adds the window, the GPU and the drawing. Tests own
// one too and feed it frames of input as plain data (tests/Support/Hands.cs), so that a test plays through
// the very code the window plays through.
//
// A frame is the engine guide's (§7): the interface acts first, and what is left of the input becomes the
// player's intents; the session steps in fixed ticks; then everything that moves is placed between its last
// two ticks, and the camera eases after the player as they are drawn, so it never steps when they do not.
//
// A world that is saved (Game.Saves) is saved as it is played: every 45 s of play, on Close, and whenever
// Save is asked for (pausing will). What the player should be told goes into Notices.

using Engine.Input;
using Game.Art;
using Game.Input;
using Game.Rendering;
using Game.Saves;
using Game.Sim;
using Game.Ui;

namespace Game.Client;

public sealed class Playing
{
    public GameSession Session { get; }
    public Controls Controls { get; } = new();
    public Camera Camera { get; } = new();
    public Ticker Ticker { get; } = new();
    public Scene Scene { get; }

    /// <summary>What saves the world as it is played; nothing for a world that is never saved.</summary>
    public Saving? Saving { get; }

    /// <summary>Sentences for the player, shown at the top of the window.</summary>
    public Notices Notices { get; } = new();

    /// <summary>Every notice again, with the reasons the files gave where there are some: the window writes them to the console.</summary>
    public List<string> Details { get; } = [];

    /// <summary>Where the world lands on the screen: made by the last Compose, read by the next Update for the pointer.</summary>
    public View View { get; private set; }

    public Playing(GameSession session, ArtLibrary art, int width, int height, Saving? saving = null)
    {
        Session = session;
        Saving = saving;
        Scene = new Scene(art);
        Camera.SnapTo(session.Player.Body.X, session.Player.Body.Y);
        View = Camera.Frame(width, height);
        Scene.Build(session, 0);
    }

    /// <summary>The first half of a frame: the input, then as many ticks as are due. It gives back how many that was.</summary>
    public int Update(InputState input, double frameSeconds)
    {
        // The interface acts first: a click on the hotbar holds that slot and does not reach the world.
        HotbarLayout layout = HotbarLayout.For(View.Width, View.Height, View.S);
        bool overInterface = layout.Covers(input.MouseX, input.MouseY);
        if (overInterface && input.Pressed(MouseButton.Left) && layout.SlotAt(input.MouseX, input.MouseY) is >= 0 and var slot)
            Session.Input.Slot = slot;
        Controls.Frame(input, View, Session, overInterface);

        int due = Ticker.Advance(frameSeconds);
        for (int tick = 0; tick < due; tick++) Session.Step();

        // The seconds played count towards the next save; a save that finished is put into effect.
        Saving?.Played(due * GameSession.Tick);
        Tell();
        Notices.Tick(frameSeconds);
        return due;
    }

    /// <summary>Begins a save now, if the world is saved and none is being written: for pausing. False if none was begun.</summary>
    public bool Save()
    {
        bool begun = Saving?.Begin() ?? false;
        Tell();
        return begun;
    }

    /// <summary>
    /// Saves the world and waits until it is written, then lets go of it, so that it can be opened again: for
    /// closing the window, and for leaving for the menu. Nothing for a world that is never saved.
    /// </summary>
    public SaveResult? Close()
    {
        SaveResult? result = Saving?.SaveNow();
        Saving?.Dispose();
        Tell();
        return result;
    }

    // What saving has to tell the player, and its details. Every notice is in Details too, which the window
    // writes to the console: alone, or with the reasons saving gave where it gave some.
    void Tell()
    {
        if (Saving == null) return;
        foreach (string problem in Saving.Regions.Problems)
        {
            Notices.Add(problem);
            if (!Saving.Regions.Details.Any(d => d.StartsWith(problem, StringComparison.Ordinal))) Details.Add(problem);
        }
        Details.AddRange(Saving.Regions.Details);
        Saving.Regions.Problems.Clear();
        Saving.Regions.Details.Clear();
    }

    /// <summary>
    /// The second half: where everything that moves is drawn this frame, and the view of a screen of this
    /// size. The size is read every frame, so the scale follows the window.
    /// </summary>
    public void Compose(int width, int height, double frameSeconds)
    {
        Scene.Build(Session, Ticker.Between);
        Camera.Follow(Scene.PlayerX, Scene.PlayerY, frameSeconds);
        View = Camera.Frame(width, height);
    }
}
