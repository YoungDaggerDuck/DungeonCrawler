// What a frame at the tavern costs (decision 0141): thirty people who walk, drink, talk and dance, their lamps and candles, their words over their heads. Measured of an evening in the hall and in the yard: how long a tick of all of them takes, how long it takes to
// say what is where, and that neither makes anything new frame after frame, standing and walking.

using System.Diagnostics;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class TavernCostTests
{
    const int TS = World.TS, Wide = 480, High = 270;

    [GpuTest]
    public static void AnEveningThereIsBoundedAndMakesNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        // (A small window, an art pixel to a pixel: as much of the world is seen in it as in a large one, and a machine with no graphics card draws it sooner.)
        (Hands h, TavernState st) = TavernYouTests.Evening(new Hands(NewGame.Start(1), art, wide: Wide, high: High), 20.2, 60);
        GameSession session = h.Session;
        session.Spawning.Quiet = true;
        using var drawn = new WorldRenderer(session.World, renderer, art);
        using var canvas = new GpuCanvas(renderer, Wide, High, depth: true);
        var watch = new Stopwatch();
        int frames = 0, standing = 0, lights = 0;
        long made = 0, ticked = 0;
        double said = 0, stepped = 0, longest = 0;
        void Frames(double seconds, bool count)
        {
            for (int i = 0; i < (int)(seconds * 60); i++)
            {
                long start = GC.GetAllocatedBytesForCurrentThread();
                watch.Restart();
                h.Frame();
                double tick = watch.Elapsed.TotalMilliseconds;
                long before = GC.GetAllocatedBytesForCurrentThread();
                watch.Restart();
                h.Playing.Compose(Wide, High, h.FrameSeconds);
                double took = watch.Elapsed.TotalMilliseconds;
                renderer.Begin(canvas);
                h.Playing.DrawWorld(drawn, session.Clock);
                renderer.End();
                if (!count) continue;
                made += GC.GetAllocatedBytesForCurrentThread() - before;
                ticked += before - start;
                (frames, said, stepped, longest) = (frames + 1, said + took, stepped + tick, Math.Max(longest, took));
                (standing, lights) = (Math.Max(standing, drawn.StandingDrawn), Math.Max(lights, h.Playing.Scene.Lights.Count));
            }
        }
        (int x0, int y0, int x1, int y1) = AmberhollowPlan.Hall;
        foreach ((string place, double x, double y) in new[] { ("the hall", (x0 + x1 + 1) / 2.0 * TS, (y0 + y1 + 1) / 2.0 * TS), ("the yard", 300.0, 600.0) })
        {
            foreach (bool counted in new[] { false, true })
            {
                h.Player.StandAt(st.X * TS + x, st.Y * TS + y);
                if (!counted) Frames(40, false);
                (frames, standing, lights, made, ticked, said, stepped, longest) = (0, 0, 0, 0, 0, 0, 0, 0);
                Frames(6, counted);
                h.Down(Keys.A);
                Frames(1, counted);
                h.Up(Keys.A).Down(Keys.D);
                Frames(1, counted);
                h.LetGo();
                Frames(2, counted);
            }
            Console.WriteLine($"    {place}: {st.People.Count} people, {standing} things that stand, {lights} lights that move; a tick takes {stepped / frames:0.00} ms, and {said / frames:0.00} ms a frame ({longest:0.0} at the most) to say where all of it is; {made} bytes made in {frames} frames, {ticked} in their ticks");
            Check.That(standing <= 900 && lights <= 90, $"A frame at {place} is bounded ({standing} things, {lights} lights).");
            Check.That(said / frames < 4 && stepped / frames < 6, $"It takes a small part of a frame ({stepped / frames:0.00} and {said / frames:0.00} ms).");
            // What is made anew is a bubble for each new line of theirs, and once for each place the map of the ways to it: nothing that is made each frame.
            Check.That(made < 400 * frames && ticked < 1600 * frames, $"And it makes nothing new each frame ({made} and {ticked} bytes in {frames} frames).");
        }
    }
}
