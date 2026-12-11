// What a frame of the interface costs (decision 0028): with the bag open, stacks in it, a stack lifted, a name
// shown under the pointer, notes, a notice and the chat's lines about, a frame of the interface's input and
// drawing makes next to nothing new for the collector, once the lines are broken and the glyphs made. A frame
// of the window should not make garbage that pauses the game now and then.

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
    /// <summary>The most a frame of the interface may make, in bytes, on average.</summary>
    const long MostPerFrame = 64;

    [GpuTest]
    public static void AFrameWithTheBagOpenMakesNextToNothingNew(Renderer2D renderer)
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
        long perFrame = (GC.GetAllocatedBytesForCurrentThread() - before) / Frames;
        Check.That(perFrame <= MostPerFrame, $"A frame of the interface with the bag open makes next to nothing new ({perFrame} bytes, at most {MostPerFrame}).");
    }
}
