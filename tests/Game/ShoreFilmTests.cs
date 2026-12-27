// The finds of the shore, filmed in the real window (decision 0168), a scene each: the beach with its gulls and crabs, a letter and its cross on the map, the cross dug up and the captain's chest, what the sea has left, a clam and its pearl, a chest that sank, a fight with the gun, the harpoon, the whistle and the horn, and a walk in the dark with the jelly, the needle and the lamps.
// In the suite it is thin and silent; made to be watched: SANDBOX_FILM=1, then tools/film.sh build/shots/shore/film finds.mp4.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class ShoreFilmTests
{
    const int TS = World.TS;

    static (int X, int Y) TileOf(Hands h) => (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));

    static void Go(Hands h, int x, int y)
    {
        List<(int X, int Y)>? way = Hands.WayTo(h.World, TileOf(h), (a, b) => (a, b) == (x, y), furthest: 90);
        Check.That(way != null && h.Follow(way), $"The player walks to ({x}, {y}).");
    }

    static readonly string only = Environment.GetEnvironmentVariable("SANDBOX_SCENES") ?? "";
    static bool Wanted(string number) => only.Length == 0 || only.Split(',').Contains(number);

    [GpuTest]
    public static void WhatLiesOnTheShoreAndWhatComesOfIt(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        session.Spawning.Quiet = true;
        using var film = new Film(renderer, session, false, ["shore", "film"]);
        Hands h = film.Hands;
        World w = h.World;
        film.Cut();
        for (int i = 0; i < Bag.Hotbar; i++) h.Player.Bag.Put(i, ItemStack.Empty);
        h.RestPointer();

        // Somewhere on the shore, once the console's own lines have faded, swept of what would be in the way.
        void At(int x, int y, bool swept = true)
        {
            film.Cut();
            h.Say($"/go {x} {y}").For(11.5);
            if (!swept) return;
            (int px, int py) = TileOf(h);
            for (int ty = py - 12; ty <= py + 12; ty++)
                for (int tx = px - 24; tx <= px + 24; tx++)
                    if (w.GetTile(TileLayer.Object, tx, ty) is not (Tiles.None or Tiles.SeaRock or Tiles.SeaCragWest or Tiles.SeaCragEast or Tiles.Greatfern or Tiles.BuriedCross)) w.SetTile(TileLayer.Object, tx, ty, Tiles.None);
        }

        // Goes to each thing that lies about still.
        void Gather()
        {
            for (int k = 0; k < 6 && session.Drops.All.Count > 0; k++)
            {
                Drop near = session.Drops.All.MinBy(d => Math.Abs(d.Body.X - h.Player.Body.X) + Math.Abs(d.Body.Y - h.Player.Body.Y))!;
                (int dx, int dy) = (Num.FloorToInt(near.Body.X / TS), Num.FloorToInt(near.Body.Y / TS));
                if (Math.Abs(near.Body.X - h.Player.Body.X) > 9 * TS || Hands.WayTo(w, TileOf(h), (a, b) => (a, b) == (dx, dy), furthest: 14) is not { } way || !h.Follow(way)) return;
                h.For(0.15);
            }
        }

        void Use(double then)
        {
            h.For(0.35).Tap(Keys.E);
            h.For(then);
        }

        if (Wanted("01"))
        {
            At(-116, 998, swept: false);
            film.Scene("01-the-beach");
            h.For(2.5);
            (int x, int y) = TileOf(h);
            for (int k = 1; k <= 3; k++)
            {
                (int tx, int ty) = Enumerable.Range(-3, 7).Select(o => (x + 6 * k, y + o)).First(t => w.GetTile(TileLayer.Ground, t.Item1, t.Item2) == Tiles.ShoreSand && !Body.Blocked(w, t.Item1, t.Item2));
                Go(h, tx, ty);
                h.For(1.2);
            }
        }
        if (Wanted("02"))
        {
            At(-105, 1000);
            (int x, int y) = TileOf(h);
            w.SetTile(TileLayer.Object, x + 4, y - 2, Tiles.LetterBottle);
            film.Scene("02-a-letter");
            h.For(0.8);
            Go(h, x + 3, y - 2);
            Use(3.4);
            h.Tap(Keys.M).For(3.4);
            h.Tap(Keys.M).For(0.6);
        }
        if (Wanted("03"))
        {
            // The very cross the letter told of, if the scene before was played; else the nearest to there.
            (int cx, int cy) = session.Shore.Crosses.Count > 0 ? session.Shore.Crosses[0] : session.Generation.Plan!.Washed!.Nearest(-105, 1000, 90, static k => k.Name == "cross", static _ => true) is { } near ? (near.X, near.Y) : throw new InvalidOperationException("There is no cross.");
            At(cx - 7, cy, swept: false);
            film.Scene("03-the-cross");
            h.For(0.5);
            Go(h, cx - 1, cy);
            for (int k = 0; k < Shore.Digs; k++) Use(0.35);
            h.For(0.5);
            Use(5.4);
            Gather();
            h.For(1);
        }
        if (Wanted("04"))
        {
            At(-105, 996);
            (int x, int y) = TileOf(h);
            ShoreLooksTests.Put(w, x + 3, y - 1, Tiles.SeaCask);
            ShoreLooksTests.Put(w, x + 7, y - 1, Tiles.NetFloats);
            ShoreLooksTests.Put(w, x + 12, y - 1, Tiles.Driftlog);
            film.Scene("04-what-the-sea-has-left");
            h.For(0.5);
            Go(h, x + 3, y);
            Use(1.4);
            Gather();
            Go(h, x + 7, y);
            Use(1.4);
            Gather();
            Go(h, x + 12, y);
            Use(1.4);
            Gather();
        }
        if (Wanted("05"))
        {
            At(-105, 1003);
            (int x, int y) = TileOf(h);
            (int cx, int cy) = Shallow(x, y, 2);
            w.SetTile(TileLayer.Object, cx, cy, Tiles.VioletClam);
            (int dx, int dy) = Shallow(cx - 5, cy, 1);
            if (dx != cx) w.SetTile(TileLayer.Object, dx, dy, Tiles.CoralClam);
            h.Until(() => Finds.Openness(h.Session.Clock, cx, cy) > 0.05 && Finds.Openness(h.Session.Clock - 0.3, cx, cy) < 0.05, 60);
            film.Scene("05-a-clam");
            Go(h, cx + 1, cy);
            h.Until(() => Finds.Openness(h.Session.Clock, cx, cy) > 0.98, 20);
            h.For(1.6);
            Use(4.2);
        }
        if (Wanted("06"))
        {
            At(-105, 1003);
            (int x, int y) = TileOf(h);
            (int cx, int cy) = Shallow(x + 6, y + 1, 2);
            w.SetTile(TileLayer.Object, cx, cy, Tiles.SunkenChest);
            film.Scene("06-a-chest-that-sank");
            h.For(0.6);
            Go(h, cx, cy + 1);
            h.For(0.4);
            Use(5.2);
        }
        if (Wanted("07"))
        {
            At(-105, 996);
            (int x, int y) = TileOf(h);
            ushort[] arms = [Items.PiratesGun, Items.Harpoon, Items.GullWhistle, Items.ShellHorn];
            for (int k = 0; k < arms.Length; k++) h.Player.Bag.Put(k, new ItemStack(arms[k], 1));
            h.Player.Bag.Put(4, new ItemStack(Items.Bullets, 30));
            Mob Foe(string name, double tx, double ty) => session.Mobs.Spawn(Creatures.Named(name)!.Id, (x + tx) * TS, (y + ty) * TS);
            film.Scene("07-a-fight");
            Mob[] slimes = [Foe("moss-slime", 7, -1), Foe("moss-slime", 7.6, 0.6), Foe("moss-slime", 6.6, 2)];
            h.Hold(Items.PiratesGun);
            for (int k = 0; k < 5 && slimes.Any(m => m.Alive); k++)
            {
                Mob near = slimes.Where(m => m.Alive).MinBy(m => Math.Abs(m.Body.X - h.Player.Body.X))!;
                h.PointAt(near.Body.X / TS, near.Body.Y / TS).Button().For(0.1).Button(false).For(1.2);
            }
            Mob beetle = Foe("mossback", 9, 0.5);
            h.For(0.5).Hold(Items.Harpoon);
            for (int k = 0; k < 2 && beetle.Alive; k++) h.PointAt(beetle.Body.X / TS, beetle.Body.Y / TS).Button().For(0.1).Button(false).For(1.5);
            Mob[] three = [Foe("mossback", 8, -1), Foe("moss-slime", 8.5, 1), Foe("moss-slime", 7, 2.4)];
            h.Hold(Items.ShellHorn).PointAt(x + 8, y).Button().For(0.1).Button(false).For(1.5);
            h.Hold(Items.GullWhistle).PointAt(x + 8, y).Button().For(0.1).Button(false).For(3.2);
            foreach (Mob m in three) if (m.Alive) session.Fighting.Land(m, new Hit(500, 0, 0, session.Player));
            h.For(0.5);
        }
        if (Wanted("08"))
        {
            film.Cut();
            h.Say("/go mossdeep").For(11.5);
            (int x, int y) = TileOf(h);
            // A walk of boards through the dark, a lamp of each colour along it, so far apart that each has its own light.
            for (int ty = y - 5; ty <= y + 4; ty++)
                for (int tx = x - 11; tx <= x + 20; tx++)
                {
                    w.SetTile(TileLayer.Wall, tx, ty, Tiles.None);
                    w.SetTile(TileLayer.Object, tx, ty, Tiles.None);
                    if (Tiles.NoFooting(w.GetTile(TileLayer.Ground, tx, ty))) w.SetTile(TileLayer.Ground, tx, ty, Tiles.Named("loam")!.Id);
                    if (tx >= x - 5 && tx <= x + 18 && ty >= y - 1 && ty <= y + 1) w.SetTile(TileLayer.Floor, tx, ty, Tiles.DriftFloor);
                }
            for (int k = 0; k < 3; k++) w.SetTile(TileLayer.Object, x - 2 + 8 * k, y - 2, (ushort)(Tiles.FloatLampGreen + k));
            foreach (ushort item in (ushort[])[Items.CaptainsHat, Items.JellyJar]) h.Player.Bag.Put(Bag.FirstGear + Array.IndexOf(Bag.GearWear, Items.Of(item).Wear), new ItemStack(item, 1));
            Go(h, x - 9, y);
            film.Scene("08-lamps-and-a-jelly");
            h.For(0.8);
            Go(h, x + 15, y);
            h.For(1.8);
        }
        film.Cut();
        Console.WriteLine($"    {film.Pictures} pictures of the finds");
        Check.That(film.Pictures > (only.Length == 0 ? 60 : 1), "The film has its pictures.");

        // The nearest tile of the shallows to a place with water so many tiles all round it and nothing in it.
        (int X, int Y) Shallow(int x, int y, int round)
        {
            for (int far = 0; far < 16; far++)
                for (int oy = -far; oy <= far; oy++)
                    for (int ox = -far; ox <= far; ox++)
                    {
                        if (Math.Max(Math.Abs(ox), Math.Abs(oy)) != far) continue;
                        bool all = true;
                        for (int a = -round; a <= round && all; a++)
                            for (int b = -round; b <= round && all; b++) all = w.GetTile(TileLayer.Ground, x + ox + a, y + oy + b) == Tiles.SeaShallows && w.GetTile(TileLayer.Object, x + ox + a, y + oy + b) == Tiles.None;
                        if (all) return (x + ox, y + oy);
                    }
            throw new InvalidOperationException("There are no shallows near.");
        }
    }
}
