// What the errands and fishing cost a frame (decisions 0156 and 0157): the pages of the book, the corner of the screen with all it shows, and a line in the water with a fish on it make nothing new for the collector, frame after frame.

using Engine.Graphics;
using Engine.Input;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class ErrandCostTests
{
    const int TS = World.TS, Frames = 240;

    [GpuTest]
    public static void TheBookAndTheCornerMakeNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        h.For(0.3);
        Errands errands = h.Session.Errands;
        foreach (ErrandState line in errands.Lines)
            if (errands.Take(line)) (line.Places, line.Shown) = ([new ErrandPlace((400, 60, 20, 20))], true);
        foreach (FishKind fish in Fishes.All)
            if (fish.Name.Length % 2 == 0) h.Session.Angling.Resume(fish, 3, 20);
        h.For(0.2);
        Check.That(h.Layout.PromisesShown > 0, "Something is at the corner of the screen.");
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        using var canvas = new GpuCanvas(renderer, h.Wide, h.High, depth: false);
        var input = new InputState();
        // Without the mouse over anything: what is shown stays as it is.
        var frame = new InputFrame { MouseX = 4, MouseY = h.High - 4, PadConnected = true };
        Func<string> clipboard = static () => "";
        void Frame()
        {
            input.Feed(frame, GameSession.Tick);
            h.Interface.Update(input, GameSession.Tick, clipboard);
            renderer.Begin(canvas);
            h.Interface.Draw(renderer, lettering, art, h.Playing.Notices, h.View, h.Mouse, drawPointer: true);
            renderer.End();
        }
        void Measure(string what)
        {
            for (int i = 0; i < 60; i++) Frame();
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < Frames; i++) Frame();
            Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, $"{Frames} frames of {what} make nothing new, in bytes all told.");
        }
        Measure("the corner of the screen");
        h.Tap(Keys.J).For(0.2);
        Check.Equal(BookPage.Errands, h.Interface.Page, "The book is open where it says what was asked for.");
        Measure("that page of the book");
        h.Tap(Keys.Tab).For(0.2);
        Check.Equal(BookPage.Fish, h.Interface.Page, "And at the fish.");
        Measure("the page of the fish");
    }

    [GpuTest]
    public static void ALineInTheWaterMakesNothingNew(Renderer2D renderer)
    {
        const int Wide = 480, High = 270;
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art, wide: Wide, high: High);
        h.Session.Spawning.Quiet = true;
        h.For(0.3);
        int px = (int)Math.Floor(h.Player.Body.X / TS), py = (int)Math.Floor(h.Player.Body.Y / TS);
        for (int y = py - 5; y <= py - 2; y++)
            for (int x = px - 5; x <= px + 5; x++)
            {
                h.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
                h.World.SetTile(TileLayer.Object, x, y, Tiles.None);
                h.World.SetTile(TileLayer.Ground, x, y, Tiles.Named("pool-water")!.Id);
            }
        h.Say("/give old-rod").Hold(Items.OldRod).For(0.3);
        using var drawn = new WorldRenderer(h.World, renderer, art);
        using var canvas = new GpuCanvas(renderer, Wide, High, depth: true);
        h.PointAtTile(px, py - 4).For(0.2);
        Angling angling = h.Session.Angling;
        long made = 0;
        int frames = 0;
        void Frame(bool count)
        {
            h.Frame();
            long before = GC.GetAllocatedBytesForCurrentThread();
            h.Playing.Compose(Wide, High, h.FrameSeconds);
            renderer.Begin(canvas);
            h.Playing.DrawWorld(drawn, h.Session.Clock);
            renderer.End();
            if (!count) return;
            made += GC.GetAllocatedBytesForCurrentThread() - before;
            frames++;
        }
        var hand = new Angler(h.Session);
        // Thrown over and over: the first times what it draws is made and kept, and then all of it is there.
        for (int round = 0; round < 6; round++)
        {
            h.Button();
            Frame(round > 2);
            h.Button(false);
            Frame(round > 2);
            for (int k = 0; k < 60 * 90 && angling.State != null; k++)
            {
                Angler.Wish wish = hand.Next();
                h.Button(wish.Hold);
                Frame(round > 2);
            }
            h.Button(false);
            for (int k = 0; k < 60; k++) Frame(round > 2);
        }
        Console.WriteLine($"    {frames} frames of fishing made {made} bytes, {(double)made / Math.Max(1, frames):0.0} a frame");
        // A fish not caught before is a picture or two new, and a few lists grow: nothing that is made each frame.
        Check.That(frames > 600 && made < 120L * frames, $"Fishing makes nothing new each frame ({made} bytes in {frames} frames).");
    }
}
