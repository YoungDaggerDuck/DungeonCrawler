// What a stroke of a sword costs (decision 0244): it is painted afresh each frame, so it has to be quick, and once a sword has been swung a while a frame of it makes nothing new.

using System.Diagnostics;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Client;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SwingCostTests
{
    const int Wide = 480, High = 270;

    [GpuTest]
    public static void AStrokeIsQuickToPaintAndMakesNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        // (As the game does while its title is up: decision 0252.)
        Rehearsal.WorkOut(art);
        var h = new Hands(NewGame.Start(2), art, wide: Wide, high: High);
        GameSession session = h.Session;
        session.Spawning.Quiet = true;
        h.For(1);
        using var drawn = new WorldRenderer(session.World, renderer, art);
        using var canvas = new GpuCanvas(renderer, Wide, High, depth: true);
        var watch = new Stopwatch();
        ushort[] swords = [Items.WoodSword, Items.Arm(ArmKind.Sword, Metal.Steel), Items.Cutlass, .. Enumerable.Range(Items.FirstRelic, Items.RelicKinds).Select(static k => (ushort)k)];
        var slow = new List<string>();
        (double x0, double y0) = (session.Player.Body.X, session.Player.Body.Y);
        foreach (ushort sword in swords)
        {
            session.Player.Bag.Put(5, new ItemStack(sword, 1));
            h.Hold(sword);
            int frames = 0;
            double said = 0, longest = 0;
            long made = 0;
            // A row of strokes to one side and one to the other, from the same place each time, since some strokes are a long step; the first time to have made what is made once, and seen the land there and the water in it.
            for (int round = 0; round < 2; round++)
                for (int way = 0; way < 2; way++)
                {
                    session.Player.StandAt(x0, y0);
                    double turn = 0.4 + way * 2.6;
                    h.PointAt(session.Player.Body.X + 60 * Math.Cos(turn), session.Player.Body.Y + 60 * Math.Sin(turn)).Button();
                    for (int i = 0; i < 80; i++)
                    {
                        h.Frame();
                        long before = GC.GetAllocatedBytesForCurrentThread();
                        int painted = art.Painted, chunks = drawn.ChunksKept;
                        watch.Restart();
                        h.Playing.Compose(Wide, High, h.FrameSeconds);
                        double took = watch.Elapsed.TotalMilliseconds;
                        renderer.Begin(canvas);
                        h.Playing.DrawWorld(drawn, session.Clock);
                        renderer.End();
                        if (round < 1) continue;
                        // (A picture that is painted once and then kept, a tooth of rock's side to the light, is no cost of a stroke; nor is room for the pictures of land that comes into view as somebody goes one long step.)
                        if (art.Painted == painted && drawn.ChunksKept == chunks) made += GC.GetAllocatedBytesForCurrentThread() - before;
                        (frames, said, longest) = (frames + 1, said + took, Math.Max(longest, took));
                    }
                }
            h.Button(false).For(0.4);
            Console.WriteLine($"    {Items.Of(sword).Name,-18} {said / frames:0.00} ms a frame to say and paint, {longest:0.0} at the most; {made} bytes made in {frames} frames");
            // (A list of what is seen may grow once more: that is some thousand bytes, and once.)
            if (made > 12_000 || said / frames > 2.4) slow.Add($"{Items.Of(sword).Name} ({said / frames:0.00} ms, {made} bytes)");
        }
        Check.That(slow.Count == 0, $"A stroke is quick and makes nothing new, whichever sword it is; not so: {string.Join(", ", slow)}.");
    }
}
