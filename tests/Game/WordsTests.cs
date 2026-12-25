// What is said over somebody's head can be read (Game.Client/Rendering/Scene.Words.cs): a bubble is kept inside the window and out
// from under the hearts, moves without a jump as the camera does, and goes out of sight with whoever is far out of it.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Rendering;
using Game.Sim;

namespace Tests.Game;

public static class WordsTests
{
    const int Wide = 1280, High = 720, S = 3, Broad = 90, Tall = 18;
    static readonly Rect corner = new(0, 0, 312, 78);

    static (double X, double Y) Held(Scene scene, View view, double x, double y, bool words = true)
    {
        scene.Marks.Clear();
        scene.Marks.Add(new Mark { Picture = new PixelCanvas(Broad, Tall), X = x, Y = y, Strength = 1, Words = words });
        scene.HoldWords(view, corner);
        return (scene.Marks[0].X, scene.Marks[0].Y);
    }

    [Test]
    public static void WhatIsSaidCanBeRead()
    {
        Scene scene = new Hands(NewGame.Start(1)).Playing.Scene;
        var view = new View(Wide, High, S, 3000, 2100);
        Check.Equal((view.Left + 200, view.Top + 120), Held(scene, view, view.Left + 200, view.Top + 120), "words in the middle of the window stay where they are");
        Check.Equal((view.Left - 30, view.Top + 120), Held(scene, view, view.Left - 30, view.Top + 120, words: false), "what is not words is never moved");
        foreach ((double dx, double dy) in new[] { (-50.0, 120.0), (view.Right - view.Left - 40, 120), (200, -30), (200, view.Bottom - view.Top - 4), (-20, -20), (40, 6), (view.Right - view.Left - 30, -12) })
        {
            (double x, double y) = Held(scene, view, view.Left + dx, view.Top + dy);
            Check.That(x >= view.Left && y >= view.Top && x + Broad <= view.Right && y + Tall <= view.Bottom, $"a bubble at {dx:0}, {dy:0} is wholly in the window, not at {x - view.Left:0}, {y - view.Top:0}");
            bool under = (x - view.Left) * S < corner.W && (y - view.Top) * S < corner.H;
            Check.That(!under, $"a bubble at {dx:0}, {dy:0} does not lie under the hearts, at {x - view.Left:0}, {y - view.Top:0}");
        }
        Check.That(Held(scene, view, view.Left - 300, view.Top + 120).X + Broad < view.Left, "what somebody far out of the window says is not seen in it");
    }

    [Test]
    public static void WordsNeverJump()
    {
        Scene scene = new Hands(NewGame.Start(1)).Playing.Scene;
        double most = 0;
        // The camera moves by an art pixel a frame, along the top and down the side, and the words stay on the ground.
        foreach ((int stepX, int stepY, double fromX, double fromY) in new[] { (1, 0, 420.0, 2.0), (1, 0, 420, 14), (0, 1, 20, 230), (1, 1, 300, 200), (-1, 0, -200, 4), (1, 0, 300, 30) })
        {
            double wasX = 0, wasY = 0;
            for (int k = 0; k < 400; k++)
            {
                var view = new View(Wide, High, S, 3000 + stepX * k * S, 2100 + stepY * k * S);
                (double x, double y) = Held(scene, view, 1000 + fromX, 700 + fromY);
                (x, y) = (x - view.Left, y - view.Top);
                if (k > 0) most = Math.Max(most, Math.Max(Math.Abs(x - wasX), Math.Abs(y - wasY)));
                (wasX, wasY) = (x, y);
            }
        }
        Check.That(most <= 2.2, $"as the camera goes a pixel, no words go more than two on the screen, not {most:0.0}");
    }
}
