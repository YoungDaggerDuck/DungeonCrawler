// The title's background (decision 0038): the first cave of a world of seed 1, never saved and never stepped
// after it is made, lit by its own torches, with no player in it. The camera drifts slowly round the middle of its
// floor, so the title is not a still. Running (Running.cs) keeps one while the title menu is shown, and the window draws
// it with the world's own renderer, under the menu's veil.
using Game.Art;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Game.Client;

public sealed class Front
{
    /// <summary>The world whose first cave the title shows.</summary>
    public const int Seed = 1;

    /// <summary>How far the camera drifts from its middle, in tiles, and how many seconds one round takes.</summary>
    public const double Drift = 1.5, Round = 40;

    public GameSession Session { get; }

    public Scene Scene { get; }

    public Camera Camera { get; } = new();

    /// <summary>Where the world lands on the screen: made by the last Compose.</summary>
    public View View { get; private set; }

    /// <summary>Real seconds the title has been shown: what the drift and the torches' flicker go by.</summary>
    public double Clock { get; private set; }

    // The middle of its floor, in art pixels.
    readonly double middleX, middleY;

    public Front(ArtLibrary art, int width, int height)
    {
        Session = NewGame.Start(Seed);
        Session.Step(); // the chunks round the start are made
        Scene = new Scene(art);
        StartRoom room = Session.Generation.Plan!.Room;
        (middleX, middleY) = ((room.Open.Average(t => t.X) + 0.5) * World.TS, (room.Open.Average(t => t.Y) + 0.5) * World.TS);
        Camera.SnapTo(middleX, middleY);
        View = Camera.Frame(width, height);
    }

    /// <summary>Where everything is drawn this frame, for a screen of this size.</summary>
    public void Compose(int width, int height, double seconds)
    {
        Clock += seconds;
        Scene.Build(Session, 0, showTarget: false, showPlayer: false);
        double turn = Clock / Round * 2 * Math.PI;
        Camera.SnapTo(middleX + Math.Cos(turn) * Drift * World.TS, middleY + Math.Sin(turn) * Drift * World.TS * 0.5);
        View = Camera.Frame(width, height);
    }
}
