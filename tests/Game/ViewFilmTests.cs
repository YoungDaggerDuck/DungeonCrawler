// What a window shows at every shape, to be looked at (decision 0062): standing in mossdeep, at 4:3, 16:9, 21:9 and
// 32:9, with nothing open and with the bag open. Past 28 tiles from the player the world is dark; with nothing open no
// window reaches that far; with the bag open on a window wider than about 2:1, the far side does. Each frame is saved
// to build/shots/living/views/, and a sheet of them, the large ones made smaller, as views.png.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class ViewFilmTests
{
    static readonly (int W, int H, string Shape)[] Shapes = [(1024, 768, "4x3"), (1920, 1080, "16x9"), (2560, 1080, "21x9"), (3840, 1080, "32x9")];

    [GpuTest]
    public static void TheViewAtEveryShape(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var rows = new List<PixelCanvas>();
        foreach ((int w, int h, string shape) in Shapes)
        {
            var hands = new Hands(NewGame.Start(1), art, wide: w, high: h);
            hands.Session.Spawning.Quiet = true;
            hands.For(0.3).Say("/go mossdeep").For(1.2);
            using var shots = new WindowShots(renderer, art, hands, Repo.PathOf("build", "shots", "living", "views"));
            PixelCanvas none = shots.Save($"{shape}-nothing-open", pointer: false);
            hands.Tap(Keys.Tab).For(1.5);
            PixelCanvas bag = shots.Save($"{shape}-bag-open", pointer: false);
            int shrink = (w + 1279) / 1280;
            rows.Add(Pixels.Row(8, Pixels.Shrunk(none, shrink), Pixels.Shrunk(bag, shrink)));

            // Where the world is dark, the picture of the world alone is dark: an art pixel of each grey, then black.
            View view = hands.View;
            Rect shown = WorldRenderer.ShownOn(view, hands.Playing.Scene.PlayerX, hands.Playing.Scene.PlayerY);
            using var world = new WorldRenderer(hands.World, renderer, art) { ShownAround = (hands.Playing.Scene.PlayerX, hands.Playing.Scene.PlayerY) };
            using var canvas = new GpuCanvas(renderer, w, h, depth: true);
            Scene scene = hands.Playing.Scene;
            renderer.Begin(canvas);
            world.Draw(view, hands.Session.Clock, scene.Movers.ToArray(), scene.Lights.ToArray(), scene.Marks.ToArray());
            renderer.End();
            PixelCanvas alone = canvas.Read();
            int s = view.S, y = (int)shown.CenterY;
            if (shown.Right < w - 4 * s)
            {
                Check.Equal(Palette.Gloom[0], alone.GetPixel((int)shown.Right + s / 2, y), $"At {shape} with the bag open, the dark begins with the first grey, an art pixel past what is shown.");
                Check.Equal(Palette.Gloom[2], alone.GetPixel((int)shown.Right + 2 * s + s / 2, y), "Then the darkest.");
                Check.Equal(Palette.Void, alone.GetPixel(w - 1, y), "And beyond it, black.");
                Check.That(alone.GetPixel((int)shown.Right - s / 2, y) != Palette.Gloom[0], "Inside it, the world.");
            }
            else Check.That(shape is "4x3" or "16x9", $"At {shape} the bag open leaves the world all shown.");
        }
        string path = Repo.SaveShot("living/views/views.png", Pixels.Column(8, [.. rows]));
        Console.WriteLine($"  views: the sheet is {path}");
    }
}
