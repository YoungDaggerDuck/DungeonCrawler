// Amberhollow in the real window (decision 0140), to be looked at: all of it in one picture at three hours of a day (build/shots/tavern/whole/), to be laid beside the mock-up it was written out of (tools/mockups/tavern.py out dusk whole 1).

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TavernViewTests
{
    const int TS = World.TS;

    /// <summary>In the hollow, a few steps up its road.</summary>
    public static TavernState Come(Hands h)
    {
        h.Say("/go amberhollow").For(1);
        h.Session.Spawning.Quiet = true;
        h.Player.StandAt(h.Player.Body.X, h.Player.Body.Y - 2 * TS);
        Check.That(h.Until(() => h.Session.Tavern.State != null, 3), "They are in the hollow.");
        return h.Session.Tavern.State!;
    }

    /// <summary>It is an hour of the day, the next time it comes.</summary>
    public static void Turn(GameSession session, double hour)
    {
        TavernState st = session.Tavern.State!;
        double now = session.Tavern.Hours, to = Math.Floor(now / 24) * 24 + hour;
        if (to < now) to += 24;
        st.Slept += Calendar.PlayedAt(to) - Calendar.PlayedAt(now);
    }

    [GpuTest]
    public static void AllOfItInOnePicture(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        TavernState st = Come(h);
        using var world = new WorldRenderer(h.World, renderer, art);
        using var canvas = new GpuCanvas(renderer, h.Wide, h.High, depth: true);
        foreach ((string when, double hour) in ((string, double)[])[("day", 12), ("low", 17.6), ("evening", 20.5)])
        {
            Turn(h.Session, hour);
            h.For(1);
            var whole = new PixelCanvas(AmberhollowPlan.Wide * TS, AmberhollowPlan.High * TS);
            var seen = new bool[whole.Width * whole.Height];
            // A window at a time, as near one moment as can be.
            for (int cy = 0; cy < 5; cy++)
                for (int cx = 0; cx < 4; cx++)
                {
                    (int midX, int midY) = (150 + cx * 300, 80 + cy * 170);
                    h.Player.StandAt(st.X * TS + midX, st.Y * TS + midY);
                    h.For(0.12);
                    Scene scene = h.Playing.Scene;
                    View view = h.View;
                    world.ShownAround = (scene.PlayerX, scene.PlayerY);
                    world.Temple = scene.Temple;
                    (world.Pool, world.InPool) = (scene.Pool, scene.InPool);
                    world.Waters = scene.Waters;
                    Mover[] others = [.. scene.Movers.Where(m => m.Order != WorldRenderer.PlayerOrder)];
                    MovingLight[] lights = [.. scene.Lights.Where(l => Math.Abs(l.X - scene.PlayerX) > 0.01 || Math.Abs(l.Y - scene.PlayerY) > 0.01)];
                    renderer.Begin(canvas);
                    world.Draw(view, h.Session.Clock, others, lights, []);
                    renderer.End();
                    PixelCanvas shown = canvas.Read();
                    for (int y = Math.Max(0, midY - 112); y < Math.Min(whole.Height, midY + 112); y++)
                        for (int x = Math.Max(0, midX - 200); x < Math.Min(whole.Width, midX + 200); x++)
                        {
                            int sx = (int)view.SpeckX(st.X * TS + x) + view.S / 2, sy = (int)view.SpeckY(st.Y * TS + y) + view.S / 2;
                            if (sx < 0 || sy < 0 || sx >= h.Wide || sy >= h.High) continue;
                            whole.SetPixel(x, y, shown.GetPixel(sx, sy));
                            seen[y * whole.Width + x] = true;
                        }
                }
            Repo.SaveShot($"tavern/whole/{when}.png", whole);
            Check.Equal(0, seen.Count(s => !s), "The picture has all of it.");
        }
    }
}
