// The first GPU test: the window opens, and what is drawn can be read back exactly.

using Engine.Graphics;
using Engine.Testing;

namespace Tests.Engine;

public static class WindowTests
{
    [GpuTest]
    public static void AClearedScreenReadsBackAsThatColour(Renderer2D renderer)
    {
        var colour = Rgba.Hex("#1a1320"); // the ink colour
        renderer.Begin(renderer.Screen);
        renderer.Present(renderer.Screen, colour);
        PixelCanvas screen = renderer.ReadBackBuffer();

        Check.Equal(GpuTestHost.Width, screen.Width, "The screen is as wide as the window was asked to be.");
        Check.Equal(GpuTestHost.Height, screen.Height, "The screen is as tall as the window was asked to be.");
        foreach (uint pixel in screen.Pixels)
            if (pixel != colour.Packed) Check.Fail($"Every pixel of a cleared screen is {colour}, but one was {Rgba.Unpack(pixel)}.");
        Repo.SaveShot("m1/cleared-test-window.png", screen);
    }

    [GpuTest]
    public static void WhatIsPresentedIsTheRightWayUp(Renderer2D renderer)
    {
        Rgba red = new(250, 0, 0), blue = new(0, 0, 250), ground = new(25, 25, 25);
        GpuCanvas screen = renderer.Screen;
        renderer.Begin(screen);
        renderer.FillRect(0, 0, 10, 10, red);                                         // top-left
        renderer.FillRect(screen.Width - 10, screen.Height - 10, 10, 10, blue);       // bottom-right
        renderer.Present(screen, ground);
        PixelCanvas shown = renderer.ReadBackBuffer();

        Check.Equal(red, shown.GetPixel(2, 2), "What is drawn at the top-left is shown at the top-left.");
        Check.Equal(blue, shown.GetPixel(screen.Width - 3, screen.Height - 3), "What is drawn at the bottom-right is shown at the bottom-right.");
        Check.Equal(ground, shown.GetPixel(screen.Width / 2, screen.Height / 2), "Where the canvas is clear, the background colour shows.");
        Pixels.Same(screen.Read().Clone(), screen.Read(), "Reading a canvas twice gives the same picture.");
    }
}
