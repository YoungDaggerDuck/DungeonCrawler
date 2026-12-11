// A game being played, without its window: the session, and what turns a frame's input into its ticks and
// then into where everything is drawn. App.cs owns one and adds the window, the GPU and the drawing. Tests own
// one too and feed it frames of input as plain data (tests/Support/Hands.cs), so that a test plays through
// the very code the window plays through.
//
// A frame is the engine guide's (§7): the interface acts first, and what is left of the input becomes the
// player's intents; the session steps in fixed ticks; then everything that moves is placed between its last
// two ticks, and the camera eases after the player as they are drawn, so it never steps when they do not.

using Engine.Input;
using Game.Art;
using Game.Input;
using Game.Rendering;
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

    /// <summary>Where the world lands on the screen: made by the last Compose, read by the next Update for the pointer.</summary>
    public View View { get; private set; }

    public Playing(GameSession session, ArtLibrary art, int width, int height)
    {
        Session = session;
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
        return due;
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
