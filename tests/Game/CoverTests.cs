// Tests that no window of the interface but the pause menu ever covers the player (decision 0027): at every
// window size and interface size the layout's tests know, with the bag open on either page, the chat open, or
// the crafting window open (at a workbench too), the player is drawn clear of every part of the interface on
// every frame from the one the window opened on, the camera's lead put at once into the part of the window left
// free (Layout.Free, Camera.SnapLead); and a workbench near is drawn beside them, clear of it too, where there
// is room (decision 0039). Played with the test hands through the window's own frame.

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
                    if (shown is "crafting" or "crafting at a workbench") h.Tap(Keys.C);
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
                    if (shown == "the skills") h.Press(Buttons.LeftShoulder).Tap(Keys.Tab);
                    if (shown == "the chat") h.Tap(Keys.Escape);
                    if (shown is "crafting" or "crafting at a workbench") h.Tap(Keys.C);
                    if (shown == "crafting at a workbench") SetBench(h, 3, 0, Tiles.None);
                }
                Check.Equal(Open.None, h.Interface.Open, "Everything opened was shut again.");
            }
        }
        Check.That(looked > Windows.Length * 5 * 30, $"Every part was looked at, at every size ({looked}).");
    }

    static readonly string[] Shown = ["nothing", "the bag", "the skills", "the chat", "crafting", "crafting at a workbench"];

    // Sets a workbench (or takes it away) some tiles from the tile the player stands on.
    static void SetBench(Hands h, int dx, int dy, ushort tile = Tiles.Workbench)
    {
        int tx = (int)Math.Floor(h.Player.Body.X / World.TS), ty = (int)Math.Floor(h.Player.Body.Y / World.TS);
        h.World.SetTile(TileLayer.Object, tx + dx, ty + dy, tile);
    }

    // Where a tile's square is drawn this frame.
    static Rect Square(Hands h, int tx, int ty)
    {
        var view = h.View;
        double x0 = view.MoverX(tx * World.TS), y0 = view.MoverY(ty * World.TS);
        return new Rect(x0, y0, view.MoverX((tx + 1) * World.TS) - x0, view.MoverY((ty + 1) * World.TS) - y0);
    }

    [Test]
    public static void AWorkbenchNearIsDrawnBesideThePlayerWhereThereIsRoom()
    {
        int shownBeside = 0;
        foreach ((int w, int hi) in Windows)
        {
            foreach ((int dx, int dy) in new[] { (3, 0), (-3, 0), (2, 2), (-2, -2) })
            {
                var h = new Hands(NewGame.Start(1), wide: w, high: hi);
                h.Frame();
                int tx = (int)Math.Floor(h.Player.Body.X / World.TS) + dx, ty = (int)Math.Floor(h.Player.Body.Y / World.TS) + dy;
                SetBench(h, dx, dy);
                h.Tap(Keys.C).For(0.8);
                Check.That(h.Interface.Crafting && h.Session.Crafting.StationNear("workbench"), $"At {w} by {hi}, the crafting window is open at the workbench {dx}, {dy} away.");
                Rect figure = Figure(h), bench = Square(h, tx, ty);
                var parts = h.Layout.Parts(h.Interface.Open).ToList();
                foreach ((string name, Rect at, _) in parts)
                    Check.That(!at.Intersects(figure), $"At {w} by {hi}, with a workbench {dx}, {dy} away, the {name} does not cover the player.");
                Rect free = h.Layout.Free(h.Interface.Open);
                int s = h.View.S;
                // As the camera reckons it (Playing.Compose): half the way from the player to the workbench's middle.
                double halfX = ((tx + 0.5) * World.TS - h.Playing.Scene.PlayerX) * s / 2, halfY = ((ty + 0.5) * World.TS - h.Playing.Scene.PlayerY) * s / 2;
                bool room = Math.Abs(halfX) + World.TS * s / 2.0 <= free.W / 2 && Math.Abs(halfY) + FigureArt.FrameHeight * s <= free.H / 2;
                if (!room) continue;
                shownBeside++;
                Check.That(bench.X >= 0 && bench.Y >= 0 && bench.Right <= w && bench.Bottom <= hi, $"At {w} by {hi}, the workbench {dx}, {dy} away is drawn inside the window ({bench}).");
                foreach ((string name, Rect at, _) in parts)
                    Check.That(!at.Intersects(bench), $"At {w} by {hi}, the {name} does not cover the workbench {dx}, {dy} away ({at} over {bench}).");
            }
        }
        Check.That(shownBeside >= Windows.Length * 3, $"There was room to show the workbench beside the player at most sizes ({shownBeside} of {Windows.Length * 4}).");
    }

    [Test]
    public static void ThePlayerIsEasedBackToTheMiddleWhenTheBagShuts()
    {
        var h = new Hands(NewGame.Start(1), wide: 640, high: 360);
        h.For(0.5);
        Rect before = Figure(h);
        h.Tap(Keys.Tab);
        Rect opened = Figure(h);
        Check.That(opened.CenterX < before.CenterX - 40, $"On the frame the bag opens, the player is put at once to the left of the panels ({opened.CenterX} from {before.CenterX}).");
        h.For(1);
        Check.Near(opened.CenterX, Figure(h).CenterX, 1, "And stays there while it is open.");
        h.Tap(Keys.Tab).For(0.05);
        Rect easing = Figure(h);
        Check.That(easing.CenterX > opened.CenterX && easing.CenterX < before.CenterX, "Shut, the camera eases the player back, and does not jump.");
        h.For(1);
        Check.Near(before.CenterX, Figure(h).CenterX, 1, "Back in the middle.");
    }
}
