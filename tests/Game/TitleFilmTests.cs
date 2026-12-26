// The title menu drawn by the real renderer over its cave (Game.Client's Front, Game.Ui's TitleView): the main
// page, and the new-world page with a line being typed into, saved to build/shots/title/ to be looked at.
using Engine.Graphics;
using Engine.Input;
using Engine.Testing;
using Game.Art;
using Game.Client;
using Game.Rendering;
using Game.Ui;

namespace Tests.Game;

public static class TitleFilmTests
{
    static readonly string Folder = Repo.PathOf("build", "shots", "title");

    [GpuTest]
    public static void TheTitleIsDrawnOverItsCave(Renderer2D renderer)
    {
        const int W = 1280, H = 720;
        using var temp = new TempFolder("title");
        var art = new ArtLibrary();
        var running = new Running(new Options { DataFolder = temp.Folder, Exact = true }, art, W, H, TestLuck.Never, () => 77);
        Front front = running.Front!;
        using var world = new WorldRenderer(front.Session.World, renderer, art);
        using var canvas = new GpuCanvas(renderer, W, H, depth: true);
        var input = new InputState();
        Directory.CreateDirectory(Folder);

        PixelCanvas Shoot(string name)
        {
            front.Compose(W, H, 1.0 / 60);
            renderer.Begin(canvas);
            world.Draw(front.View, front.Clock, front.Scene.Movers.ToArray(), front.Scene.Lights.ToArray(), front.Scene.Marks.ToArray());
            TitleView.Draw(renderer, WindowShots.Lettering, running.TitleLayout, running.Title, running.Notices, front.Clock);
            renderer.End();
            PixelCanvas picture = canvas.Read();
            Png.Write(Path.Combine(Folder, name + ".png"), picture);
            return picture;
        }

        Layout layout = running.TitleLayout;
        // A second or two of the camera's drift first, so that the room is not seen square on.
        for (int i = 0; i < 90; i++) front.Compose(W, H, 1.0 / 60);
        PixelCanvas title = Shoot("01-the-title");
        Check.That(Brightest(title, layout.TitleName) > 200, "The game's name is written large and pale.");
        Check.That(Brightest(title, layout.TitleButtons[1]) > 180, "And New world has its words.");
        Check.That(Brightest(title, new global::Engine.Rect(0, H * 0.75, W, H * 0.2)) > 40, "The cave shows under the veil.");

        void Feed(bool left, int x, int y, string typed = "")
        {
            input.Feed(new InputFrame { MouseX = x, MouseY = y, LeftButton = left, Typed = typed }, 1.0 / 60);
            running.Update(input, 1.0 / 60, W, H);
        }
        global::Engine.Rect newWorld = layout.TitleButtons[1];
        Feed(false, (int)newWorld.CenterX, (int)newWorld.CenterY);
        Feed(true, (int)newWorld.CenterX, (int)newWorld.CenterY);
        Feed(false, (int)newWorld.CenterX, (int)newWorld.CenterY, typed: "\b\b\b\b\b\b\bdeep-cave");
        Check.That(running.Title.NewWorldPage, "New world shows its page.");
        Shoot("02-a-new-world");
    }

    // The brightest pixel inside a rectangle of a picture, by its mean of red, green and blue.
    static int Brightest(PixelCanvas picture, global::Engine.Rect at)
    {
        int most = 0;
        for (int y = (int)at.Y; y < (int)at.Bottom; y++)
            for (int x = (int)at.X; x < (int)at.Right; x++)
            {
                Rgba c = picture.GetPixel(x, y);
                most = Math.Max(most, (c.R + c.G + c.B) / 3);
            }
        return most;
    }
}
