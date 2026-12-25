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
    public static void TwoAtTheEdgeStandOneUnderTheOther()
    {
        Scene scene = new Hands(NewGame.Start(1)).Playing.Scene;
        var view = new View(Wide, High, S, 3000, 2100);
        (double X, double Y)[] Both(double apart, double high)
        {
            scene.Marks.Clear();
            for (int k = 0; k < 2; k++) scene.Marks.Add(new Mark { Picture = new PixelCanvas(Broad, Tall), X = view.Left + 150 + k * apart, Y = view.Top - 30 + k * high, Strength = 1, Words = true });
            scene.HoldWords(view, corner);
            return [(scene.Marks[0].X, scene.Marks[0].Y), (scene.Marks[1].X, scene.Marks[1].Y)];
        }
        foreach (double apart in (ReadOnlySpan<double>)[0, 20, 60, 74])
        {
            (double X, double Y)[] both = Both(apart, 6);
            Check.That(both[1].Y >= both[0].Y + Tall, $"Two that are both moved in from the top, {apart:0} apart, can both be read ({both[1].Y - both[0].Y:0.0} down).");
        }
        // Whoever stands further up has their words over the other's, whoever began.
        (double X, double Y)[] turned = Both(20, -6);
        Check.That(turned[0].Y >= turned[1].Y + Tall, "The one further up is the one over the other.");
        // Two in the middle of the window: as one comes down on the other, that one gives way by as much as they meet, and by no more.
        for (double high = -Tall - 6; high < -4; high += 1)
        {
            scene.Marks.Clear();
            for (int k = 0; k < 2; k++) scene.Marks.Add(new Mark { Picture = new PixelCanvas(Broad, Tall), X = view.Left + 150, Y = view.Top + 90 + k * high, Strength = 1, Words = true });
            scene.HoldWords(view, corner);
            Check.Equal(view.Top + 90 + high, scene.Marks[1].Y, "The upper one stays where it is.");
            Check.Equal(view.Top + 90 + Math.Max(0, Tall + high + 1), scene.Marks[0].Y, "The lower one gives way by as much as they meet.");
        }
        // As they meet the later gives way little by little.
        double was = Both(Broad + 4, 6)[1].Y, most = 0;
        for (double apart = Broad + 4; apart > 40; apart -= 1)
        {
            double y = Both(apart, 6)[1].Y;
            (most, was) = (Math.Max(most, Math.Abs(y - was)), y);
        }
        Check.That(most < 1.7, $"It does not jump ({most:0.0} pixels at the most).");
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
