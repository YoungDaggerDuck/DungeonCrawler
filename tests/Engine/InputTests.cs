// Tests of the engine's input (Engine.Fna's InputState and InputFrame): what was typed comes through as it was
// typed; a key or a pad's button held repeats after 0.45 s, then thirty times a second, whatever the frame
// rate; a key let go stops repeating at once; and a click shorter than a frame still counts.

using Engine.Graphics;
using Engine.Input;
using Engine.Testing;
using Microsoft.Xna.Framework.Input;

namespace Tests.Engine;

public static class InputTests
{
    [Test]
    public static void WhatWasTypedComesThroughAsItWasTyped()
    {
        var input = new InputState();
        input.Feed(new InputFrame { Typed = "/give\b" });
        Check.Equal("/give\b", input.Typed, "The characters of a frame, the keys that edit text among them, in the order typed.");
        input.Feed(new InputFrame());
        Check.Equal("", input.Typed, "The next frame has only what was typed in it.");
    }

    [Test]
    public static void AKeyHeldRepeatsAfterAWhileThenThirtyTimesASecond()
    {
        foreach (double frame in new[] { 1.0 / 60, 1.0 / 144, 1.0 / 30, 0.05 })
        {
            var input = new InputState();
            var held = new HashSet<Keys> { Keys.Back };
            var times = new List<double>();
            double t = 0;
            input.Feed(new InputFrame { Keys = held }, frame);
            if (input.Repeated(Keys.Back)) times.Add(0);
            while (t < 1.45 - 1e-9)
            {
                t += frame;
                input.Feed(new InputFrame { Keys = held }, frame);
                if (input.Repeated(Keys.Back)) times.Add(t);
            }
            Check.Equal(0.0, times[0], $"At {1 / frame:0} frames a second, it counts on the frame it goes down.");
            Check.That(times.Count > 1 && times[1] >= InputState.RepeatAfter - 1e-9 && times[1] < InputState.RepeatAfter + frame, $"Then not until it has been held 0.45 s ({1 / frame:0} a second): {times.ElementAtOrDefault(1):0.000}.");
            // From 0.45 s to 1.45 s held, a repeat for each thirtieth of a second, or one a frame if frames are slower.
            int expected = Math.Min(31, (int)Math.Round(1.0 / frame) + 1);
            Check.That(Math.Abs(times.Count - 1 - expected) <= 1, $"Then about thirty a second, or once a frame if frames come slower ({1 / frame:0} a second): {times.Count - 1} in the second after it began.");

            input.Feed(new InputFrame(), frame);
            Check.That(!input.Repeated(Keys.Back) && input.Released(Keys.Back), "Let go, it repeats no more.");
            input.Feed(new InputFrame { Keys = held }, frame);
            Check.That(input.Repeated(Keys.Back) && input.Pressed(Keys.Back), "Pressed again, it counts at once.");
            input.Feed(new InputFrame { Keys = held }, frame);
            Check.That(!input.Repeated(Keys.Back), "And then waits again.");
        }
    }

    [Test]
    public static void ASlowFrameLosesNoRepeats()
    {
        // At 20 frames a second a key held a second and a half still repeats thirty times a second: a frame of a
        // twentieth of a second counts every repeat that fell within it.
        foreach (double frame in new[] { 1.0 / 60, 1.0 / 20, 1.0 / 7 })
        {
            var input = new InputState();
            var held = new HashSet<Keys> { Keys.Left };
            int counted = 0;
            double t = 0;
            input.Feed(new InputFrame { Keys = held }, frame);
            counted += input.Repeats(Keys.Left);
            while (t < 1.45 - 1e-9)
            {
                t += frame;
                input.Feed(new InputFrame { Keys = held }, frame);
                counted += input.Repeats(Keys.Left);
                Check.Equal(input.Repeats(Keys.Left) > 0, input.Repeated(Keys.Left), "Repeated is true exactly when Repeats counts some.");
            }
            int expected = 1 + (int)Math.Floor((t - InputState.RepeatAfter + 1e-9) * InputState.RepeatsPerSecond) + 1;
            Check.Equal(expected, counted, $"At {1 / frame:0} frames a second, the press and every repeat to {t:0.00} s are counted.");
        }
    }

    [Test]
    public static void APadsButtonsRepeatAsKeysDo()
    {
        var input = new InputState();
        int repeats = 0;
        for (int i = 0; i < 60; i++)
        {
            input.Feed(new InputFrame { PadConnected = true, PadButtons = Buttons.DPadDown | Buttons.A }, 1.0 / 60);
            if (input.Repeated(Buttons.DPadDown)) repeats++;
        }
        Check.Equal(1 + 1 + 16, repeats, "Held a second: once as it goes down, at 0.45 s, and every thirtieth of a second after (to 0.983 s).");
        Check.That(input.Down(Buttons.A) && !input.Pressed(Buttons.A), "Another button held at the same time is down, and was pressed only once.");
        input.Feed(new InputFrame { PadConnected = true }, 1.0 / 60);
        Check.That(input.Released(Buttons.DPadDown) && !input.Repeated(Buttons.DPadDown), "Let go, it is released and repeats no more.");
    }

    [GpuTest]
    public static void AClickShorterThanAFrameStillCounts(Renderer2D renderer)
    {
        // The hardware is read with a real window, as the game reads it; FNA raises each button going down.
        var input = new InputState();
        input.Read(active: true);
        Check.That(!input.Down(MouseButton.Left) && !input.Down(MouseButton.Right), "With nothing pressed, no button is down.");
        Mouse.ClickedEXT(0); // the left button went down, and was let go again before the frame was read
        input.Read(active: true);
        Check.That(input.Pressed(MouseButton.Left), "A click of the left button let go within a frame counts as pressed in that frame.");
        input.Read(active: true);
        Check.That(input.Released(MouseButton.Left) && !input.Down(MouseButton.Left), "And let go in the next.");
        Mouse.ClickedEXT(2);
        input.Read(active: true);
        Check.That(input.Pressed(MouseButton.Right) && !input.Down(MouseButton.Left), "The right button the same: FNA counts it 2.");
        input.Read(active: true);
        Mouse.ClickedEXT(1);
        input.Read(active: false);
        Check.That(!input.Down(MouseButton.Middle), "A click while the window is not in front is not kept.");
        input.Read(active: true);
        Check.That(!input.Down(MouseButton.Middle), "Not even for the frame after.");
    }
}
