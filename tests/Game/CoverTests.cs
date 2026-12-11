// Tests that no window of the interface but the pause menu ever covers the player (decision 0027): at every
// window size and interface size the layout's tests know, with the bag open on either page or the chat open,
// the player is drawn clear of every part of the interface, the camera having eased them into the part of the
// window left free (Layout.Free, Camera.Lead). Played with the test hands through the window's own frame.

using Engine;
using Engine.Testing;
using Game.Art;
using Game.Sim;
using Game.Ui;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class CoverTests
{
    static readonly (int W, int H)[] Windows =
    [
        (640, 360), (641, 363), (800, 600), (1024, 768), (1280, 720), (1366, 768), (1440, 900), (1920, 1080),
        (2560, 1080), (2560, 1440), (3440, 1440), (3840, 2160), (1000, 1000), (720, 1280),
    ];

    // Where the player's figure is drawn this frame, its whole frame: the feet on their place, as the scene puts them.
    static Rect Figure(Hands h)
    {
        var view = h.View;
        int s = view.S;
        double x = view.MoverX(h.Playing.Scene.PlayerX), y = view.MoverY(h.Playing.Scene.PlayerY + h.Player.Body.HalfH);
        return new Rect(x - FigureArt.FeetX * s, y - FigureArt.FeetY * s - s, FigureArt.FrameWidth * s, FigureArt.FrameHeight * s + s);
    }

    [Test]
    public static void NoWindowButThePauseMenuCoversThePlayer()
    {
        int looked = 0;
        foreach ((int w, int hi) in Windows)
        {
            var h = new Hands(NewGame.Start(1), wide: w, high: hi);
            for (int setting = -Layout.MostSize; setting <= Layout.MostSize; setting++)
            {
                h.Interface.SizeSetting = setting;
                h.Frame();
                foreach (string shown in new[] { "nothing", "the bag", "the skills", "the chat" })
                {
                    if (shown == "the bag") h.Tap(Keys.Tab);
                    if (shown == "the skills") h.Press(Buttons.RightShoulder);
                    if (shown == "the chat") h.Tap(Keys.Enter);
                    h.For(0.8); // the camera eases the player into the free part
                    Rect figure = Figure(h);
                    Check.That(figure.X >= 0 && figure.Y >= 0 && figure.Right <= w && figure.Bottom <= hi,
                        $"At {w} by {hi}, interface size {setting}, with {shown} open, the player is drawn inside the window ({figure}).");
                    foreach ((string name, Rect at, _) in h.Layout.Parts(h.Interface.Open))
                    {
                        looked++;
                        Check.That(!at.Intersects(figure), $"At {w} by {hi}, interface size {setting}, with {shown} open, the {name} does not cover the player ({at} over {figure}).");
                    }
                    if (shown == "the skills") h.Press(Buttons.RightShoulder).Tap(Keys.Tab);
                    if (shown == "the chat") h.Tap(Keys.Escape);
                }
                Check.Equal(Open.None, h.Interface.Open, "Everything opened was shut again.");
            }
        }
        Check.That(looked > Windows.Length * 5 * 30, $"Every part was looked at, at every size ({looked}).");
    }

    [Test]
    public static void ThePlayerIsEasedBackToTheMiddleWhenTheBagShuts()
    {
        var h = new Hands(NewGame.Start(1), wide: 640, high: 360);
        h.For(0.5);
        Rect before = Figure(h);
        h.Tap(Keys.Tab).For(0.05);
        Rect easing = Figure(h);
        h.For(1);
        Rect open = Figure(h);
        Check.That(open.CenterX < before.CenterX - 40, $"With the bag open, the player is drawn to the left of the panels ({open.CenterX} from {before.CenterX}).");
        Check.That(easing.CenterX < before.CenterX && easing.CenterX > open.CenterX, "The camera eases there, and does not jump.");
        h.Tap(Keys.Tab).For(1);
        Check.Near(before.CenterX, Figure(h).CenterX, 1, "Shut, the player is back in the middle.");
    }
}
