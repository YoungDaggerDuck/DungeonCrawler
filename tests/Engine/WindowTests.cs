// The first GPU test: the window opens, and what is drawn can be read back exactly.

using Engine.Graphics;
using Engine.Testing;

namespace Tests.Engine;

public static class WindowTests
{
    [GpuTest]
    public static void AClearedScreenReadsBackAsThatColour(Renderer2D renderer)
    {
        var colour = Rgba.Hex("#1a1320");
        renderer.Clear(colour);
        PixelCanvas screen = renderer.ReadScreen();

        Check.Equal(GpuTestHost.Width, screen.Width, "The screen is as wide as the window was asked to be.");
        Check.Equal(GpuTestHost.Height, screen.Height, "The screen is as tall as the window was asked to be.");
        foreach (uint pixel in screen.Pixels)
            if (pixel != colour.Packed) Check.Fail($"Every pixel of a cleared screen is {colour}, but one was {Rgba.Unpack(pixel)}.");
        Repo.SaveShot("m1/cleared-test-window.png", screen);
    }
}
