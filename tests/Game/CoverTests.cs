// Tests that no window of the interface but the pause menu ever covers the player (decision 0027): at every
// window size and interface size the layout's tests know, with the bag open on either page, the recipes beside it folded out, at a workbench too, or the chat open,
// the player is drawn clear of every part of the interface on
// every frame from the one the window opened on; and the bag moves nothing for it: they stay in the middle of the window (decision 0250). Played with the test hands through the window's own frame.

using Engine;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class CoverTests
{
    static readonly (int W, int H)[] Windows =
    [
        (640, 360), (641, 363), (800, 600), (1024, 768), (1280, 720), (1366, 768), (1440, 900), (1920, 1080),
        (2560, 1080), (2560, 1440), (3440, 1440), (3840, 2160), (1000, 1000), (720, 1280),
        // Windows whose scale the camera's floor makes a step larger (decision 0062): 32:9, and a short wide one.
        (3840, 1080), (1920, 620),
    ];

    // Where the player's figure is drawn this frame, its whole frame: the feet on their place, as the scene puts them.
    static Rect Figure(Hands h) => h.Playing.PlayerOnScreen(h.View);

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
                foreach (string shown in Shown)
                {
                    if (shown == "the bag") h.Tap(Keys.Tab);
                    if (shown == "the skills") h.Press(Buttons.LeftShoulder);
                    if (shown == "the chat") h.Tap(Keys.Enter);
                    if (shown == "crafting at a workbench") SetBench(h, 3, 0);
                    if (shown is "crafting at a workbench" or "a list of recipes") h.Tap(Keys.Tab);
                    if (shown == "a list of recipes") h.ClickAt(h.Layout.CraftFold);
                    Rect stood = Figure(h);
                    // Every frame from the one it opened on: the player is never under it, not even as the camera moves.
                    for (int frame = 0; frame < 48; frame++)
                    {
                        if (frame > 0) h.Frame();
                        Rect figure = Figure(h);
                        Check.That(figure.X >= 0 && figure.Y >= 0 && figure.Right <= w && figure.Bottom <= hi,
                            $"At {w} by {hi}, interface size {setting}, with {shown} open, frame {frame}, the player is drawn inside the window ({figure}).");
                        foreach ((string name, Rect at, _) in h.Layout.Parts(h.Interface.Open))
                        {
                            looked++;
                            Check.That(!at.Intersects(figure), $"At {w} by {hi}, interface size {setting}, with {shown} open, frame {frame}, the {name} does not cover the player ({at} over {figure}).");
                        }
                    }
                    Check.Equal(stood, Figure(h), $"At {w} by {hi}, with {shown} open, they are drawn where they were.");
                    if (shown == "a list of recipes") h.ClickAt(h.Layout.CraftFold);
                    if (shown == "the skills") h.Press(Buttons.LeftShoulder).Tap(Keys.Tab);
                    if (shown == "the chat") h.Tap(Keys.Escape);
                    if (shown is "crafting at a workbench" or "a list of recipes") h.Tap(Keys.Tab);
                    if (shown == "crafting at a workbench") SetBench(h, 3, 0, Tiles.None);
                }
                Check.Equal(Open.None, h.Interface.Open, "Everything opened was shut again.");
            }
        }
        Check.That(looked > Windows.Length * 5 * 30, $"Every part was looked at, at every size ({looked}).");
    }

    static readonly string[] Shown = ["nothing", "the bag", "the skills", "the chat", "a list of recipes", "crafting at a workbench"];

    // Sets a workbench (or takes it away) some tiles from the tile the player stands on.
    static void SetBench(Hands h, int dx, int dy, ushort tile = Tiles.Workbench)
    {
        int tx = (int)Math.Floor(h.Player.Body.X / World.TS), ty = (int)Math.Floor(h.Player.Body.Y / World.TS);
        h.World.SetTile(TileLayer.Object, tx + dx, ty + dy, tile);
    }
}
