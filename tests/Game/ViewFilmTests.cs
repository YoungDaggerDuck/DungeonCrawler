// What a window shows at every shape, to be looked at (decision 0062): standing in mossdeep, at 4:3, 16:9, 21:9 and
// 32:9, with nothing open and with the bag open. Past 28 tiles from the player the world is dark, and no window reaches
// that far, since the camera is on the player whatever is open (decision 0248). Each frame is saved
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

            // The camera is on the player whatever is open (decision 0248), and no window reaches farther from its middle than the world is shown: so there is no dark at its edges.
            Rect shown = WorldRenderer.ShownOn(hands.View, hands.Playing.Scene.PlayerX, hands.Playing.Scene.PlayerY);
            Check.That(shown.X <= 0 && shown.Y <= 0 && shown.Right >= w && shown.Bottom >= h, $"At {shape} the bag open leaves the world all shown.");
        }
        string path = Repo.SaveShot("living/views/views.png", Pixels.Column(8, [.. rows]));
        Console.WriteLine($"  views: the sheet is {path}");
    }
}
