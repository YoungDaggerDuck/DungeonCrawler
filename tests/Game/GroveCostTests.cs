// What a frame of the Blushgrove costs (decision 0137): more moves, shines and lies there than anywhere else, so it is measured where most of it is seen at once, of an evening with every lantern lit, the old cherry awake and everybody at the table: how many things are drawn, how long the game takes to
// say what is where, and that none of it makes anything new, frame after frame, standing and walking.

using System.Diagnostics;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Client;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class GroveCostTests
{
    const int TS = World.TS, Wide = 480, High = 270;

    [GpuTest]
    public static void AnEveningThereIsBoundedAndMakesNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        // (A small window, an art pixel to a pixel: as much of the world is seen in it as in a large one, and a machine with no graphics card draws it sooner.)
        var h = new Hands(NewGame.Start(1), art, wide: Wide, high: High);
        h.Say("/go blushgrove").For(1);
        GameSession session = h.Session;
        session.Spawning.Quiet = true;
        h.Player.StandAt(h.Player.Body.X, h.Player.Body.Y - 2 * TS);
        Check.That(h.Until(() => session.Blushgrove.State != null, 3), "They are in the grove.");
        GroveState st = session.Blushgrove.State!;
        World world = session.World;
        void Set((int X, int Y) at, ushort kind) => world.SetTile(TileLayer.Object, st.X + at.X, st.Y + at.Y, kind, world.GetState(TileLayer.Object, st.X + at.X, st.Y + at.Y));
        foreach ((int X, int Y) at in BlushgrovePlan.Lanterns) Set(at, Tiles.GroveLanternLit);
        foreach ((int X, int Y) at in BlushgrovePlan.Poles) Set(at, Tiles.GrovePoleLit);
        Set(BlushgrovePlan.Altar, Tiles.GroveAltarLit);
        Set(BlushgrovePlan.Old, Tiles.OldCherryAwake);
        (st.Evening, st.Dusk, st.DayFor, st.Papers, st.Boats, st.BoatsFor, st.Told, st.WakesFor, st.Gave) = (true, 1, 0, true, true, 30, true, 20, 31);

        using var drawn = new WorldRenderer(world, renderer, art);
        using var canvas = new GpuCanvas(renderer, Wide, High, depth: true);
        var watch = new Stopwatch();
        int frames = 0, standing = 0, lights = 0;
        long made = 0;
        double said = 0;
        void Frames(double seconds, bool count)
        {
            for (int i = 0; i < (int)(seconds * 60); i++)
            {
                h.Frame();
                long before = GC.GetAllocatedBytesForCurrentThread();
                watch.Restart();
                h.Playing.Compose(Wide, High, h.FrameSeconds);
                double took = watch.Elapsed.TotalMilliseconds;
                renderer.Begin(canvas);
                h.Playing.DrawWorld(drawn, session.Clock);
                renderer.End();
                if (!count) continue;
                made += GC.GetAllocatedBytesForCurrentThread() - before;
                (frames, said) = (frames + 1, said + took);
                (standing, lights) = (Math.Max(standing, drawn.StandingDrawn), Math.Max(lights, h.Playing.Scene.Lights.Count));
            }
        }
        foreach ((string place, double x, double y) in new[] { ("the old cherry", 592.0, 446.0), ("the house", 224.0, 412.0), ("the bridge", 912.0, 470.0) })
        {
            // All there is to paint is painted first: everybody sits, the waters move, whatever swings has swung, and they have walked there both ways.
            foreach (bool counted in new[] { false, true })
            {
                h.Player.StandAt(st.X * TS + x, st.Y * TS + y);
                if (!counted) Frames(11, false);
                (frames, standing, lights, made, said) = (0, 0, 0, 0, 0);
                Frames(2, counted);
                h.Down(Keys.A);
                Frames(1, counted);
                h.Up(Keys.A).Down(Keys.D);
                Frames(1, counted);
                h.LetGo();
                Frames(1, counted);
            }
            Console.WriteLine($"    {place}: {standing} things that stand, {lights} lights that move, {said / frames:0.00} ms a frame to say where all of it is; {made} bytes made in {frames} frames");
            Check.That(standing <= 900 && lights <= 90, $"A frame at {place} is bounded ({standing} things, {lights} lights).");
            // (Under four bytes a frame: a list that grows once, and nothing that is made each frame.)
            Check.That(made < 4 * frames, $"And it makes nothing new, standing and walking, at {place} ({made} bytes in {frames} frames).");
        }
        // The pond, all that is seen of it from the bridge, painted anew: the dearest thing there.
        double water = 0;
        for (int i = 0; i < 40; i++)
        {
            h.Frame();
            watch.Restart();
            foreach (OpenWater pond in h.Playing.Scene.Waters)
                if (pond.Ready) pond.Paint(session.Clock, h.Player.Body.X - 214, h.Player.Body.Y - 120, h.Player.Body.X + 214, h.Player.Body.Y + 120, System.Runtime.InteropServices.CollectionsMarshal.AsSpan(h.Playing.Scene.Movers));
            water += watch.Elapsed.TotalMilliseconds / 40;
        }
        Console.WriteLine($"    the pond, painted anew: {water:0.0} ms, thirty times a second (not held)");
        Check.That(said / frames < 6, $"It takes a small part of a frame to say where all of it is ({said / frames:0.00} ms).");
    }
}
