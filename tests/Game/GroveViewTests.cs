// The Blushgrove in the real window (decision 0137), to be looked at: each of its places by day, of an evening with every lantern lit, and once the old cherry is awake (build/shots/blushgrove/window/, a picture each); and all of it in one picture
// (build/shots/blushgrove/whole/), to be laid beside the mock-up it was written out of. And that the shade under its trees holds still.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GroveViewTests
{
    const int TS = World.TS;

    // Where one stands to look at each, in pixels from the place's corner.
    static readonly (string Name, double X, double Y)[] Places =
    [
        ("gate", 640, 640), ("tree", 592, 452), ("house", 224, 262), ("yard", 224, 430), ("tea", 170, 520), ("pond", 904, 470), ("spring", 960, 250), ("source", 728, 70), ("shrine", 430, 142), ("bells", 888, 690), ("behind", 556, 330),
    ];

    // It is evening and every light of the place burns; and the old cherry is awake, or not yet.
    static void Evening(GameSession session, GroveState st, bool awake)
    {
        World world = session.World;
        void Set((int X, int Y) at, ushort kind) => world.SetTile(TileLayer.Object, st.X + at.X, st.Y + at.Y, kind, world.GetState(TileLayer.Object, st.X + at.X, st.Y + at.Y));
        foreach ((int X, int Y) at in BlushgrovePlan.Lanterns) Set(at, Tiles.GroveLanternLit);
        foreach ((int X, int Y) at in BlushgrovePlan.Poles) Set(at, Tiles.GrovePoleLit);
        Set(BlushgrovePlan.Altar, Tiles.GroveAltarLit);
        (st.Evening, st.Dusk, st.DayFor, st.Papers, st.Boats, st.BoatsFor, st.Told) = (true, 1, 0, true, true, 30, true);
        if (!awake) return;
        Set(BlushgrovePlan.Old, Tiles.OldCherryAwake);
        (st.WakesFor, st.Gave) = (20, 31);
    }

    // In the grove, two steps in from where /go stands them.
    static GroveState Come(Hands h)
    {
        h.Say("/go blushgrove").For(1);
        h.Session.Spawning.Quiet = true;
        h.Player.StandAt(h.Player.Body.X, h.Player.Body.Y - 2 * TS);
        Check.That(h.Until(() => h.Session.Blushgrove.State != null, 3), "They are in the grove.");
        return h.Session.Blushgrove.State!;
    }

    // All of it, an art pixel to a pixel, without the explorer. After the place has been written out of the mock-up again (tools/mockups/export_grove.py), look at it beside `blushgrove.py out whole`: what the script puts in the wrong place no other test sees.
    [GpuTest]
    public static void AllOfItInOnePicture(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        GroveState st = Come(h);
        using var world = new WorldRenderer(h.World, renderer, art);
        using var canvas = new GpuCanvas(renderer, h.Wide, h.High, depth: true);
        foreach (string when in (string[])["day", "evening"])
        {
            if (when == "evening")
            {
                Evening(h.Session, st, awake: true);
                h.For(6);
            }
            var whole = new PixelCanvas(BlushgrovePlan.Wide * TS, BlushgrovePlan.High * TS);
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
                    // Without them, their light, and the line of light round what they could use.
                    Mover[] others = [.. scene.Movers.Where(m => m.Order != WorldRenderer.PlayerOrder && !(m.Picture.Width == 1 && m.Glow is { Height: > 8 }))];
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
            Repo.SaveShot($"blushgrove/whole/{when}.png", whole);
            Check.Equal(0, seen.Count(s => !s), "The picture has all of it.");
        }
    }

    [GpuTest]
    public static void EveryPlaceByDayAndOfAnEvening(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "blushgrove", "window"));
        h.Say("/go blushgrove").For(1.5);
        GameSession session = h.Session;
        session.Spawning.Quiet = true;
        // From where /go stands them, on the way to it, a step in at its gate.
        var plan = new Plan(1);
        Laid laid = plan.Landmarks.Everywhere().Single(l => l.Kind == plan.Structures.IndexOf("blushgrove"));
        h.Player.StandAt((laid.X + 37.5) * TS, (laid.Y + 48.5) * TS);
        h.For(0.5);
        Check.That(session.Blushgrove.State != null, "Inside the gate they are in the grove.");
        GroveState st = session.Blushgrove.State!;
        double left = st.X * TS, top = st.Y * TS;
        void Look(string kind)
        {
            foreach ((string name, double x, double y) in Places)
            {
                h.Player.StandAt(left + x, top + y);
                h.RestPointer().For(1.2);
                window.Save($"{name}-{kind}", pointer: false);
            }
        }
        Look("day");
        Evening(session, st, awake: false);
        h.For(3);
        Look("evening");
        Evening(session, st, awake: true);
        h.For(2);
        Look("awake");
    }

    // The owner, 24 December 2026: "Only thing is the shadow that changes under large tree - not a big fan!"
    [GpuTest]
    public static void TheShadeUnderTheOldCherryHoldsStill(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "blushgrove", "still"));
        GroveState st = Come(h);
        // All that was said is gone from the screen.
        h.Player.StandAt(st.X * TS + 592, st.Y * TS + 470);
        h.PointAtScreen(1180, 90).For(12);
        // The grass in the tree's shade, to the right of its trunk and to the left, by the pixels of the window; and where they stand meanwhile, out of the shade and in it, close beside that grass: they bring no light of their own into it.
        (int X0, int Y0, int X1, int Y1)[] grass = [(652, 366, 736, 400), (500, 384, 548, 400)];
        (int X, int Y)[] stands = [(592, 470), (640, 416), (700, 442), (562, 424), (524, 442)]; // (before the stone lanterns, not behind one, or it is seen through)
        void Holds(string when)
        {
            var least = new Dictionary<(int, int), int>();
            var most = new Dictionary<(int, int), int>();
            for (int k = 0; k < 9; k++)
            {
                (int standX, int standY) = stands[k % stands.Length];
                h.Player.StandAt(st.X * TS + standX, st.Y * TS + standY);
                h.For(1.3 + 0.27 * k);
                PixelCanvas shown = window.Save($"{when}-{k}", pointer: false);
                View view = h.View;
                foreach ((int x0, int y0, int x1, int y1) in grass)
                    for (int y = y0; y < y1; y++)
                        for (int x = x0; x < x1; x++)
                        {
                            int light = shown.GetPixel((int)view.SpeckX(st.X * TS + x) + view.S / 2, (int)view.SpeckY(st.Y * TS + y) + view.S / 2).G;
                            least[(x, y)] = Math.Min(least.GetValueOrDefault((x, y), 255), light);
                            most[(x, y)] = Math.Max(most.GetValueOrDefault((x, y), 0), light);
                        }
            }
            double moved = least.Count(p => most[p.Key] - p.Value > 14) / (double)least.Count;
            Console.WriteLine($"    {when}: {moved:P1} of the grass in its shade changed in {9 * 1.3 + 0.27 * 36:0} s: petals that came down past it");
            Check.That(moved < 0.10, $"Its shade holds still; only petals go by ({when}: {moved:P1} of its grass changed).");
        }
        Holds("day");
        Evening(h.Session, st, awake: true);
        h.For(12);
        Holds("evening");
    }
}
