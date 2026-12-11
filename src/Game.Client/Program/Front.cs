// The title's background (decision 0038): the start room of a world of seed 1, never saved and never stepped
// after it is made, lit by its own torches, with no player in it. The camera drifts slowly round the middle of
// the lit hall, between its torches, and not of the whole room, whose closet and pen are dark: so the title is
// not a still, and the window is filled with the lit room. Running (Running.cs) keeps one while the title menu is shown, and the window draws
// it with the world's own renderer, under the menu's veil.
using Game.Art;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Game.Client;

public sealed class Front
{
    /// <summary>The world whose start room the title shows.</summary>
    public const int Seed = 1;

    /// <summary>How far the camera drifts from the hall's middle, in tiles, and how many seconds one round takes.</summary>
    public const double Drift = 1.5, Round = 40;

    /// <summary>The middle of the lit hall, in tiles from the room's first: between its torches, west of its closet and pen.</summary>
    public const double HallMiddleX = 10.5, HallMiddleY = 5.5;

    public GameSession Session { get; }

    public Scene Scene { get; }

    public Camera Camera { get; } = new();

    /// <summary>Where the world lands on the screen: made by the last Compose.</summary>
    public View View { get; private set; }

    /// <summary>Real seconds the title has been shown: what the drift and the torches' flicker go by.</summary>
    public double Clock { get; private set; }

    // The middle of the lit hall, in art pixels.
    readonly double middleX, middleY;

    public Front(ArtLibrary art, int width, int height)
    {
        Session = NewGame.Start(Seed);
        Session.Step(); // the chunks round the start are made
        Scene = new Scene(art);
        (middleX, middleY) = ((StartRoom.OriginX + HallMiddleX) * World.TS, (StartRoom.OriginY + HallMiddleY) * World.TS);
        Camera.SnapTo(middleX, middleY);
        View = Camera.Frame(width, height);
    }

    /// <summary>Where everything is drawn this frame, for a screen of this size.</summary>
    public void Compose(int width, int height, double seconds)
    {
        Clock += seconds;
        Scene.Build(Session, 0, showTarget: false, showPlayer: false);
        double turn = Clock / Round * 2 * Math.PI;
        Camera.Follow(middleX + Math.Cos(turn) * Drift * World.TS, middleY + Math.Sin(turn) * Drift * World.TS * 0.5, seconds);
        View = Camera.Frame(width, height);
    }
}
