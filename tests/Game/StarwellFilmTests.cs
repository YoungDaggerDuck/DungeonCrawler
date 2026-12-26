// The Starwell filmed in the real window (decision 0125): the player goes onto the water and stands, the whale comes up, is led over the five, and meets her calf. build/shots/starwell/film/, a frame of the window for each fifteenth of a
// second, or a thirtieth when a film to send is made (SANDBOX_FILM=1). It is played with keys alone, so it also shows that it can be done.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class StarwellFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void TheWhaleIsLedToTheFiveAndMeetsHerCalf(Renderer2D renderer)
    {
        bool toSend = Environment.GetEnvironmentVariable("SANDBOX_FILM") == "1";
        string folder = Repo.PathOf("build", "shots", "starwell", "film");
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, folder);
        h.Say("/go starwell").For(1);
        h.Session.Spawning.Quiet = true;
        int saved = 0, step = toSend ? 2 : 4;
        var worst = new System.Diagnostics.Stopwatch();
        double longest = 0;
        void Roll(double seconds)
        {
            for (int i = 0; i < (int)Math.Round(seconds * 60 / step); i++)
            {
                for (int k = 0; k < step; k++) h.Frame();
                worst.Restart();
                window.Save($"{saved++:0000}", pointer: false);
                longest = Math.Max(longest, worst.Elapsed.TotalMilliseconds);
            }
        }
        GameSession session = h.Session;
        (int hx, int hy) = (0, 0);
        for (int y = -40; y <= 40; y++)
            for (int x = -40; x <= 40; x++)
            {
                (int tx, int ty) = (Num.FloorToInt(h.Player.Body.X / TS) + x, Num.FloorToInt(h.Player.Body.Y / TS) + y);
                if (session.World.GetTile(TileLayer.Ground, tx, ty) == Tiles.StarHeart) (hx, hy) = (tx, ty);
            }
        Check.That(hx != 0 || hy != 0, "The Starwell's middle is near where /go stands the player.");
        List<(int X, int Y)> Left()
        {
            var left = new List<(int, int)>();
            for (int y = hy - 20; y <= hy + 20; y++)
                for (int x = hx - 20; x <= hx + 20; x++)
                    if (session.World.GetTile(TileLayer.Ground, x, y) == Tiles.SleepingStar) left.Add((x, y));
            return left;
        }
        bool Go(double x, double y, Func<bool> done, double atMost)
        {
            for (int i = 0; i < atMost * 60 / step && !done(); i++)
            {
                double dx = x - h.Player.Body.X, dy = y - h.Player.Body.Y;
                foreach ((Keys key, bool down) in new[] { (Keys.D, dx > 3), (Keys.A, dx < -3), (Keys.S, dy > 3), (Keys.W, dy < -3) })
                    if (down) h.Down(key); else h.Up(key);
                if (Math.Abs(dx) <= 3 && Math.Abs(dy) <= 3) break;
                Roll(step / 60.0);
            }
            foreach (Keys key in new[] { Keys.W, Keys.A, Keys.S, Keys.D }) h.Up(key);
            return done();
        }

        Check.Equal(5, Left().Count, "Five stars sleep in it.");
        Go((hx + 0.5) * TS, (hy + 4.5) * TS, () => false, 8);
        for (double t = 0; t < 12 && session.Starwell.State is not { Act: WellAct.Follows }; t += 0.5) Roll(0.5);
        Check.That(session.Starwell.State is { Act: WellAct.Follows }, "Standing still, they are joined by the whale.");
        // Round by the five, the nearest to her next; past each and a little on, so that she swims over it.
        for (int i = 0; i < 40 && Left().Count > 0; i++)
        {
            WellState st = session.Starwell.State!;
            if (st.Act == WellAct.Meets) break;
            (int X, int Y) next = Left().OrderBy(s => Math.Abs((s.X + 0.5) * TS - h.Player.Body.X) + Math.Abs((s.Y + 0.5) * TS - h.Player.Body.Y)).First();
            int before = Left().Count;
            double sx = (next.X + 0.5) * TS, sy = (next.Y + 0.5) * TS, dx = sx - st.X, dy = sy - st.Y, l = Math.Sqrt(dx * dx + dy * dy) + 1e-6;
            // To where she must swim over it to come after them.
            double wx = sx + dx / l * 46, wy = sy + dy / l * 46;
            Go(wx, wy, () => Left().Count < before, 5);
            for (int k = 0; k < 6 && Left().Count == before; k++) Go(h.Player.Body.X + (k % 2 == 0 ? 9 : -9), h.Player.Body.Y, () => Left().Count < before, 0.4);
        }
        Check.Equal(0, Left().Count, "Led over them, she wakes all five.");
        Go((hx + 0.5) * TS, (hy + 1.5) * TS, () => false, 6);
        Roll(Starwell.MeetsFor);
        Check.That(session.Starwell.State is { Given: true }, "Its gift is given.");
        Go((hx + 0.5) * TS, (hy + 0.5) * TS, () => h.Player.Bag.CountOf(Items.BreachWand) > 0, 5);
        Check.That(h.Player.Bag.CountOf(Items.BreachWand) == 1, "And taken up: the Breach wand.");
        Roll(3);
        Console.WriteLine("    " + $"the longest frame saved took {longest:0} ms, {saved} frames");
    }

    [Test]
    public static void ItsWaterIsMadeQuicklyAndAFrameOfItMakesNothing()
    {
        Hands h = new(NewGame.Start(1));
        h.Say("/go starwell").For(0.5);
        (int hx, int hy) = (0, 0);
        for (int y = -40; y <= 40; y++)
            for (int x = -40; x <= 40; x++)
                if (h.World.GetTile(TileLayer.Ground, Num.FloorToInt(h.Player.Body.X / TS) + x, Num.FloorToInt(h.Player.Body.Y / TS) + y) == Tiles.StarHeart)
                    (hx, hy) = (Num.FloorToInt(h.Player.Body.X / TS) + x, Num.FloorToInt(h.Player.Body.Y / TS) + y);
        StarPool pool = StarPool.Of(h.World, hx, hy)!;
        while (!pool.Ready) pool.Make();
        var watch = System.Diagnostics.Stopwatch.StartNew();
        pool = StarPool.Of(h.World, hx, hy)!;
        int frames = 0;
        for (; !pool.Ready; frames++) pool.Make();
        double made = watch.Elapsed.TotalMilliseconds;
        var view = new PoolView();
        Func<double, double, Rgba> light = static (_, _) => new Rgba(90, 110, 130);
        for (int k = 0; k < 40; k++) pool.Drop(0.05 * k, pool.Left + 60 + 8 * k, pool.Top + 100 + 3 * k, 1, 4);
        double mx = pool.Left + pool.Wide / 2.0, my = pool.Top + pool.High / 2.0;
        for (int k = 0; k < 40; k++) if (pool.Step(0.66 + k / 30.0)) pool.Paint(view, 1 + k / 30.0, mx - 214, my - 120, mx + 214, my + 120, light);
        long before = GC.GetAllocatedBytesForCurrentThread();
        watch.Restart();
        for (int k = 0; k < 60; k++) if (pool.Step(2 + k / 30.0)) pool.Paint(view, 2 + k / 30.0, mx - 214, my - 120, mx + 214, my + 120, light);
        double each = watch.Elapsed.TotalMilliseconds / 60;
        Check.Equal(0L, GC.GetAllocatedBytesForCurrentThread() - before, "A frame of the water makes nothing new.");
        Console.WriteLine($"    the pool is made in {made:0} ms over {frames} frames, and a frame of it takes {each:0.0} ms moved on and painted");
        Check.That(each < 40, "And it is quick enough to be drawn thirty times a second.");
    }
}
