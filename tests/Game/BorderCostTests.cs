// What the silver meadow and the warm lagoon cost (decisions 0175, 0176 and 0178): a frame there says where everything is in a part of a millisecond, and once a while has gone by makes next to nothing new, however many steps there are in the ash, falls, puffs of steam and beasts that bathe.

using System.Diagnostics;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Life;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class BorderCostTests
{
    const int Wide = 480, High = 270;

    [GpuTest]
    public static void AWhileInEitherPlaceIsBoundedAndMakesNothingNew(Renderer2D renderer)
    {
        foreach (string place in new[] { "silverlea", "warmwater" })
        {
            var art = new ArtLibrary();
            var h = new Hands(NewGame.Start(2), art, wide: Wide, high: High);
            GameSession session = h.Session;
            session.Spawning.Quiet = true;
            h.Say($"/go {place}").For(1);
            Plan plan = session.Generation.Plan!;
            Laid laid = plan.PlacedIn(-300, -300, 300, 300).Where(l => l.Kind == plan.Structures.IndexOf(place)).MinBy(l => Math.Abs(l.Go.X - h.Player.Body.X / World.TS) + Math.Abs(l.Go.Y - h.Player.Body.Y / World.TS))!;
            (int X, int Y) at = laid.Find(place == "silverlea" ? Tiles.EmberTree : Tiles.IsleStone)!.Value;
            h.Say($"/go {at.X} {at.Y + (place == "silverlea" ? 4 : 0)}").For(1);
            using var drawn = new WorldRenderer(session.World, renderer, art);
            using var canvas = new GpuCanvas(renderer, Wide, High, depth: true);
            Scene scene = h.Playing.Scene;
            var watch = new Stopwatch();
            int frames = 0, things = 0;
            double said = 0, longest = 0;
            long made = 0;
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
                    (frames, said, longest) = (frames + 1, said + took, Math.Max(longest, took));
                    things = Math.Max(things, scene.Movers.Count + scene.Temple.Soft.Count + scene.Temple.Lights.Count + scene.Temple.OnGround.Count + scene.Temple.Trodden.Count);
                }
            }
            void ToAndFro(int times, bool count)
            {
                for (int k = 0; k < times; k++)
                {
                    h.LetGo().Down(k % 2 == 0 ? Keys.D : Keys.A);
                    Frames(1.4, count);
                }
                h.LetGo();
            }
            ToAndFro(14, false);
            ToAndFro(6, true);
            Console.WriteLine($"    {place}: at most {things} things a frame, {said / frames:0.000} ms to say where they are ({longest:0.0} at the most); {made} bytes made in {frames} frames; {scene.SilverStepsSeen} steps, {scene.Falls.Count} falls, {scene.Bathing} bathe, ash {scene.Settlings.On(Settlings.You).Level}");
            Check.That(said / frames < 0.8, $"In {place} a frame is told in under 0.8 ms on the mean ({said / frames:0.000}).");
            Check.That(made < 4_000, $"In {place} some eight seconds of walking make nothing new, but for a list that grows once ({made} bytes).");
            Check.That(place == "silverlea" ? scene.SilverStepsSeen > 10 && scene.Settlings.On(Settlings.You).Level > 10 : scene.Falls.Count > 0 && scene.Bathing > 0, $"All that {place} has was there.");
        }
    }
}
