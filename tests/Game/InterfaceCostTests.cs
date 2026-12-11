// What a frame of the interface costs (decision 0028): with the bag open, stacks in it, a stack lifted, a name
// shown under the pointer, notes, a notice and the chat's lines about, a frame of the interface's input and
// drawing makes nothing new for the collector, once the lines are broken and the glyphs made; nor does the
// window's reading of the hardware. What is counted is the whole of what the frames made, so that a few bytes
// now and then are not lost in a share a frame. A frame of the window should not make garbage that pauses the
// game now and then.

using Engine;
using Engine.Graphics;
using Engine.Input;
using Engine.Testing;
using Game.Art;
using Game.Sim;
using Game.Ui;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class InterfaceCostTests
{
    [GpuTest]
    public static void AFrameWithTheBagOpenMakesNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        h.For(0.3).Say("/give stone 30").Say("/give moss 12").Say("/give moss-hood").Say("/find start").For(0.2);
        h.Playing.Notices.Add("A notice long enough to be broken into two lines in the band at the top of the window.");
        Layout l = h.Layout;
        h.Tap(Keys.Tab).ClickAt(l.Slots[4]).PointAtScreen(l.Slots[23].CenterX, l.Slots[23].CenterY).For(0.1);
        Check.That(h.Interface.Open.HasFlag(Open.Bag) && !h.Player.Bag.Lifted.IsEmpty, "The bag is open with a stack lifted.");

        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        using var canvas = new GpuCanvas(renderer, h.Wide, h.High, depth: false);
        // The same input each frame, nothing pressed: the pointer over a slot of the bag.
        var input = new InputState();
        var frame = new InputFrame { MouseX = h.Mouse.X, MouseY = h.Mouse.Y, PadConnected = true };
        Func<string> clipboard = () => "";
        void Frame()
        {
            input.Feed(frame, GameSession.Tick);
            h.Interface.Update(input, GameSession.Tick, clipboard);
            renderer.Begin(canvas);
            h.Interface.Draw(renderer, lettering, art, h.Playing.Notices, h.View, h.Mouse, drawPointer: true);
            renderer.End();
        }

        for (int i = 0; i < 60; i++) Frame(); // the glyphs are made, the lines broken and kept
        long before = GC.GetAllocatedBytesForCurrentThread();
        const int Frames = 240;
        for (int i = 0; i < Frames; i++) Frame();
        // The whole of what the frames made, not a share of it a frame: a few bytes now and then are not nothing.
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Check.Equal(0L, made, $"{Frames} frames of the interface with the bag open make nothing new, in bytes all told.");
    }

    [GpuTest]
    public static void ReadingTheHardwareMakesNothingNew(Renderer2D renderer)
    {
        // The window's own reading of the keyboard, the mouse and the gamepad, as each frame does it (InputState.Read).
        Check.That(renderer != null, "There is a window, so the hardware can be read.");
        var input = new InputState();
        for (int i = 0; i < 60; i++) input.Read(active: true, GameSession.Tick);   // its events are listened to once
        for (int i = 0; i < 10; i++) input.Read(active: false, GameSession.Tick);
        long before = GC.GetAllocatedBytesForCurrentThread();
        const int Frames = 240;
        for (int i = 0; i < Frames; i++) input.Read(active: i % 8 != 0, GameSession.Tick);
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Check.Equal(0L, made, $"Reading the hardware {Frames} times makes nothing new, in bytes all told, whether the window is active or not.");
    }
}
