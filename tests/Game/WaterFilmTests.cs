// The oasis and the meadow's pond in the real window (decisions 0127 and 0128): somebody walks round the water, stands at it and looks at themselves. build/shots/waters/<place>/, a frame each fifteenth of a second, or a thirtieth when a film to
// send is made (SANDBOX_FILM=1). It holds that the water that moves is there, whole, with something in it, and that it is water where the game says so.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class WaterFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void TheOasisAndTheWaterInIt(Renderer2D renderer) => Round(renderer, "skywell", Tiles.SpringWater, 3);

    [GpuTest]
    public static void TheMeadowAndItsPond(Renderer2D renderer) => Round(renderer, "meadow", Tiles.PoolWater, 3);

    [GpuTest]
    public static void TheHiddenBeach(Renderer2D renderer)
    {
        bool toSend = Environment.GetEnvironmentVariable("SANDBOX_FILM") == "1";
        string folder = Repo.PathOf("build", "shots", "waters", "beach");
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, folder);
        h.Say("/go beach").For(1.5);
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.RestPointer();
        Laid beach = h.Session.Generation.Plan!.Landmarks.Everywhere().Where(l => l.Kind == h.Session.Generation.Plan!.Structures.IndexOf("beach")).MinBy(l => Math.Abs(l.X - h.Player.Body.X / TS) + Math.Abs(l.Y - h.Player.Body.Y / TS))!;
        int saved = 0, step = toSend ? 2 : 4;
        void Roll(double seconds, bool shown = true)
        {
            for (int i = 0; i < (int)Math.Round(seconds * 60 / step); i++)
            {
                for (int k = 0; k < step; k++) h.Frame();
                if (shown) window.Save($"{saved++:0000}", pointer: false);
            }
        }
        void Go(int gx, int gy, bool shown = true)
        {
            (gx, gy) = (gx + beach.X, gy + beach.Y);
            (int X, int Y) to = (from y in Enumerable.Range(gy - 4, 9) from x in Enumerable.Range(gx - 4, 9) where !Body.Blocked(h.World, x, y) orderby Math.Abs(x - gx) + Math.Abs(y - gy) select (x, y)).First();
            List<(int X, int Y)>? way = Hands.WayTo(h.World, (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS)), (x, y) => (x, y) == to);
            Check.That(way != null, $"There is a way to ({gx - beach.X}, {gy - beach.Y}) of the beach.");
            foreach ((int x, int y) in way!)
                for (int k = 0; k < 60; k++)
                {
                    double dx = (x + 0.5) * TS - h.Player.Body.X, dy = (y + 0.5) * TS - h.Player.Body.Y;
                    if (Math.Abs(dx) + Math.Abs(dy) <= 5) break;
                    foreach ((Keys key, bool down) in new[] { (Keys.D, dx > 1.5), (Keys.A, dx < -1.5), (Keys.S, dy > 1.5), (Keys.W, dy < -1.5) })
                        if (down) h.Down(key); else h.Up(key);
                    Roll(step / 60.0, shown);
                }
            foreach (Keys key in new[] { Keys.W, Keys.A, Keys.S, Keys.D }) h.Up(key);
        }
        Go(12, 11, shown: false);
        h.For(1);
        Check.That(h.Playing.Scene.Waters.Any(w => w.Ready && w.Kind == Tiles.SeaWater), "The sea moves within a second of coming near.");
        Go(24, 12);
        Go(27, 6);
        Roll(2);
        Go(35, 13);
        Roll(5);
    }

    static void Round(Renderer2D renderer, string place, ushort kind, int seed)
    {
        bool toSend = Environment.GetEnvironmentVariable("SANDBOX_FILM") == "1";
        string folder = Repo.PathOf("build", "shots", "waters", place);
        if (Directory.Exists(folder)) Directory.Delete(folder, true);
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(seed), art);
        using var window = new WindowShots(renderer, art, h, folder);
        h.Say($"/go {place}").For(1.5);
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.RestPointer();
        (int X, int Y) at = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
        List<(int X, int Y)> pool = [.. from y in Enumerable.Range(at.Y - 30, 61) from x in Enumerable.Range(at.X - 30, 61) where h.World.GetTile(TileLayer.Ground, x, y) == kind select (x, y)];
        Check.That(pool.Count > 0, $"There is water by where /go {place} lands.");
        (int x0, int y0, int x1, int y1) = (pool.Min(p => p.X), pool.Min(p => p.Y), pool.Max(p => p.X), pool.Max(p => p.Y));
        int saved = 0, step = toSend ? 2 : 4;
        void Roll(double seconds, bool shown = true)
        {
            for (int i = 0; i < (int)Math.Round(seconds * 60 / step); i++)
            {
                for (int k = 0; k < step; k++) h.Frame();
                if (shown) window.Save($"{saved++:0000}", pointer: false);
            }
        }
        // By the way a player finds, to the open tile nearest a place.
        void Go(int gx, int gy, bool shown = true)
        {
            bool Open(int x, int y) => !Body.Blocked(h.World, x, y);
            (int X, int Y) to = (from y in Enumerable.Range(gy - 4, 9) from x in Enumerable.Range(gx - 4, 9) where Open(x, y) orderby Math.Abs(x - gx) + Math.Abs(y - gy) select (x, y)).First();
            List<(int X, int Y)>? way = Hands.WayTo(h.World, (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS)), (x, y) => (x, y) == to);
            if (way == null) return;
            foreach ((int x, int y) in way)
                for (int k = 0; k < 60; k++)
                {
                    double dx = (x + 0.5) * TS - h.Player.Body.X, dy = (y + 0.5) * TS - h.Player.Body.Y;
                    if (Math.Abs(dx) + Math.Abs(dy) <= 5) break;
                    foreach ((Keys key, bool down) in new[] { (Keys.D, dx > 1.5), (Keys.A, dx < -1.5), (Keys.S, dy > 1.5), (Keys.W, dy < -1.5) })
                        if (down) h.Down(key); else h.Up(key);
                    Roll(step / 60.0, shown);
                }
            foreach (Keys key in new[] { Keys.W, Keys.A, Keys.S, Keys.D }) h.Up(key);
        }
        Go(x0 - 7, y0 - 3, shown: false);
        h.For(1);
        Scene scene = h.Playing.Scene;
        OpenWater? water = scene.Waters.FirstOrDefault(w => w.Holds(pool[0].X, pool[0].Y));
        Check.That(water is { Ready: true }, "The water that moves is whole within a second of coming near.");
        foreach ((int x, int y) in pool)
            if (pool.Contains((x - 1, y)) && pool.Contains((x + 1, y)) && pool.Contains((x, y - 1)) && pool.Contains((x, y + 1)))
                Check.That(water!.Wet((x + 0.5) * TS, (y + 0.5) * TS), $"Where the game has water, water moves ({x}, {y}).");
        // Out onto the landing, if there is one, to its end; else to the north bank.
        List<(int X, int Y)> landing = [.. from y in Enumerable.Range(y0, y1 - y0 + 1) from x in Enumerable.Range(x0, x1 - x0 + 1) where h.World.GetTile(TileLayer.Ground, x, y) == Tiles.Landing select (x, y)];
        if (landing.Count > 0) Go(landing.MaxBy(p => p.Y * 100 - p.X).X, landing.Max(p => p.Y), shown: true);
        else Go((x0 + x1) / 2 - 1, y0 - 1);
        Roll(3);
        Go(x1 + 2, y0);
        Go((x0 + x1) / 2 + 1, y1 + 2);
        Roll(2);
    }
}
