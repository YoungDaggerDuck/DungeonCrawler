// The sites that somebody lives in, in the window (milestone 29, decision 0215): each is come to and played as a player would, with keys alone (build/shots/sites/film/<scene>/). SANDBOX_FILM=1 for one to send; SANDBOX_SCENES=11,12 for those alone.

using Engine.Testing;
using Engine.Graphics;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class SiteFolkFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void EachWithWhoeverLivesThere(Renderer2D renderer)
    {
        var v = new SiteFilmTests.Visit(renderer, 3);
        Hands h = v.H;
        GameSession s = v.Session;
        Film film = v.Film;
        h.Say("/time 17").For(0.2);
        if (v.Rolls("11"))
        {
            v.In("hermit");
            HermitState st = s.Hermit.State!;
            (int kx, int ky) = (st.X + HermitPlan.KettleAt.X, st.Y + HermitPlan.KettleAt.Y);
            foreach (ushort item in (ushort[])[Items.Moss, Items.Ember, Items.Honey]) h.Player.Bag.Add(item, 3);
            v.Stand(st.X + 1.5, st.Y + 8.4);
            // He is at his kettle as they come in.
            h.Until(() => st.There && st.Spot == 0, 90);
            film.Scene("11-hermit");
            h.For(1.6);
            h.WalkTo(st.X + 3.2, st.Y + 8.3);
            h.Tap(Keys.E).For(3.4);
            h.WalkTo(st.X + 5.9, st.Y + 9.4);
            h.PointAtTile(kx, ky).For(0.3);
            foreach (ushort item in (ushort[])[Items.Moss, Items.Ember, Items.Honey]) h.Hold(item).For(0.35).Click().For(1.5);
            h.For(Brews.Takes);
            h.Click().For(3.2);
            h.RestPointer();
            h.WalkTo(st.X + 10.5, st.Y + 8.5);
            h.WalkTo(st.X + 9.5, st.Y + 7.5);
            h.WalkTo(st.X + 9.5, st.Y + 4.6);
            h.For(1.6);
        }
        if (v.Rolls("12"))
        {
            // A strong camp of the raven thieves, by day: the guard before the gate, the bell, all of them; the cage; and what the captain's key opens.
            h.Say("/time 14").For(0.2);
            Camp c = s.Camps.All.First(k => k.Shape == 0);
            (c.Since, c.Stage) = (s.Tavern.Hours - 24 * 7, 0);
            Dressed(h, "bronze");
            film.Cut();
            h.Say($"/go {c.X + 9} {c.Y + 14}").For(1.6);
            v.Stand(c.X + 9.6, c.Y + 21.5);
            h.For(9);
            film.Scene("12-raven-camp");
            h.For(1.2);
            h.WalkTo(c.X + 9.0, c.Y + 16.4, 6);
            Fights(h, () => s.Mobs.All.Any(m => m.Camp == c.Number && m.Alive), 55);
            h.For(1.2);
            double cage = c.X + c.Layout.Cage.X + 1.5;
            h.Follow(Way(s, (int)cage, c.Y + c.Layout.Cage.Y + 1), secondsATile: 1.2);
            h.Tap(Keys.E).For(5.5);
            (int chestX, int chestY) = CampPlan.ChestOf(c.Layout);
            h.Follow(Way(s, c.X + chestX, c.Y + chestY + 1), secondsATile: 1.2);
            h.PointAtTile(c.X + chestX, c.Y + chestY).For(0.2);
            h.Tap(Keys.E).For(3.2);
            h.RestPointer();
        }
        if (v.Rolls("13"))
        {
            // The light thieves: a torch set up, and what becomes of it; the den; a gem for them; and the one that would like to come along.
            Laid den = SiteLookTests.In(s.Generation.Plan!, "wick-den");
            film.Cut();
            h.Say($"/go {den.X + 10} {den.Y + 8}").For(1.2);
            h.Player.StandAt((den.X + 17.5) * TS, (den.Y + 8.7) * TS);
            h.For(9);
            WickDen d = s.Wicks.Dens.First(k => k.X == den.X && k.Y == den.Y);
            int hx = d.X + WickPlan.Heap.X + 1, hy = d.Y + WickPlan.Heap.Y + 1;
            // Two torches on the way in, some way off; and one stands farther off still, and looks back.
            List<(int X, int Y)> way = Outwards(s, hx, hy, d, 27);
            (int X, int Y) lit = way[^12], from = way[^5];
            foreach ((int x, int y) in new[] { lit, way[^19] }) s.World.SetTile(TileLayer.Object, x, y, Tiles.Torch);
            v.Stand(from.X + 0.5, from.Y + 0.5);
            d.Next = 0.2;
            h.Until(() => d.Folk.Exists(w => w.Act == WickAct.Out && Math.Abs(w.Self.X / TS - lit.X) + Math.Abs(w.Self.Y / TS - lit.Y) < 11), 60);
            film.Scene("13-light-thieves");
            h.Until(() => d.Folk.Exists(w => w.Torch), 40);
            h.For(0.7);
            d.Next = 60;
            h.Follow(Way(s, d.X + 11, d.Y + 8), secondsATile: 1.2);
            h.For(1.4);
            ushort ruby = Items.Named("ruby")!.Id;
            h.Player.Bag.Put(0, new ItemStack(ruby, 1));
            h.Hold(ruby).For(2.2);
            h.WalkTo(d.X + 10.5, d.Y + 7.0, 4);
            h.For(1.0);
            h.PointAt(d.X + WickPlan.Foot.X / TS, d.Y + WickPlan.Foot.Y / TS - 0.5).For(0.2).Click();
            h.RestPointer().For(1.0);
            h.WalkTo(d.X + 10.4, d.Y + 10.2, 5);
            h.Until(() => d.Folk.Count(w => w.Act == WickAct.Shows) == 3, 12);
            h.WalkTo(d.X + 6.9, d.Y + 9.2, 5);
            h.For(1.6);
            h.WalkTo(d.X + 9.3, d.Y + 9.7, 5);
            h.For(1.8);
            h.WalkTo(d.X + 11.0, d.Y + 9.1, 5);
            h.For(1.6);
            h.Tap(Keys.E).For(1.4);
            h.Follow(Way(s, d.X + 17, d.Y + 8), secondsATile: 1.2);
            h.Follow(Way(s, lit.X, lit.Y), secondsATile: 1.2);
            h.For(1.2);
        }
        film.Cut();
        if (v.Rolls("14"))
        {
            // The slime that ate a chest: come upon asleep, struck, fought by what can be seen, and what is left of it.
            v.In("gulp");
            Laid laid = SiteLookTests.In(s.Generation.Plan!, "gulp");
            (int gx, int gy) = (laid.X + 10, laid.Y + 5);
            Check.Equal(Tiles.Gulp, s.World.GetTile(TileLayer.Object, gx, gy), "there it lies");
            Dressed(h, "bronze");
            v.Stand(gx + 0.5, gy + 8.6);
            h.For(0.6);
            film.Scene("14-gulp");
            h.WalkTo(gx + 0.5, gy + 4.9);
            h.PointAtTile(gx, gy).For(2.6);
            var who = new GulpFighter(0.24);
            for (double t = 0; t < 45 && (s.Gulps.State != null || s.Mobs.All.Any(m => m.Alive && m.Kind.Id == Creatures.Slimelet)); t += 1 / 60.0)
            {
                (double x, double y, double ax, double ay, bool strikes) = who.Tick(s, 1 / 60.0);
                h.LeftStick(x, y);
                h.PointAt(ax / TS, ay / TS);
                h.Button(strikes);
                h.Frame();
            }
            h.LeftStick(0, 0).Button(false).RestPointer();
            h.For(0.8);
            h.WalkTo(gx + 0.5, gy + 2.2);
            h.PointAtTile(gx, gy).For(0.4);
            h.Tap(Keys.E).For(3.0);
        }
        film.Cut();
    }

    // The way out of a den and on: from its heap to wherever feet get to so many tiles off, the longest way there is.
    static List<(int X, int Y)> Outwards(GameSession s, int hx, int hy, WickDen d, int far)
    {
        List<(int X, int Y)> best = [];
        for (int y = hy - far; y <= hy + far; y++)
            for (int x = hx - far; x <= hx + far; x++)
            {
                if (Math.Max(Math.Abs(x - hx), Math.Abs(y - hy)) != far || !Wayfinding.Open(s.World, x, y)) continue;
                var way = new List<(int X, int Y)>();
                (int a, int b) = (d.X + 17, d.Y + 8);
                while ((a, b) != (x, y) && way.Count < 90 && s.Wayfinding.Next(a, b, x, y, out (int X, int Y) to))
                {
                    (a, b) = to;
                    way.Add(to);
                }
                if ((a, b) == (x, y) && way.Count > best.Count) best = way;
            }
        return best.Count >= 20 ? best : throw new InvalidOperationException("There is no way out of the den.");
    }

    // Puts on all the armour of a metal, and its sword into the hand.
    static void Dressed(Hands h, string metal)
    {
        foreach (string piece in new[] { "helmet", "breastplate", "leggings" })
            if (Items.Named($"{metal}-{piece}") is { } worn) h.Player.Bag.Put(Bag.FirstGear + Array.IndexOf(Bag.GearWear, worn.Wear), new ItemStack(worn.Id, 1));
        ushort sword = Items.Named($"{metal}-sword")!.Id;
        h.Player.Bag.Add(sword, 1);
        h.Hold(sword).For(0.3);
        h.Player.Health = h.Player.MaxHealth;
    }

    // Fights with the stick and the button, by what can be seen, for as long as there is anybody to fight.
    static void Fights(Hands h, Func<bool> any, double atMost)
    {
        var who = new BeastFighter(0.22);
        GameSession s = h.Session;
        for (double t = 0; t < atMost && any(); t += 1 / 60.0)
        {
            (double x, double y, double ax, double ay, bool strikes) = who.Tick(s, 1 / 60.0);
            if (x == 0 && y == 0 && !strikes && s.Mobs.All.Where(m => m.Camp > 0 && m.Alive).MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y)) is { } next)
            {
                double half = s.Player.Body.HalfH;
                if (s.Wayfinding.Next((int)Math.Floor(s.Player.Body.X / TS), (int)Math.Floor((s.Player.Body.Y + half) / TS), (int)Math.Floor(next.Body.X / TS), (int)Math.Floor((next.Body.Y + next.Body.HalfH) / TS), out (int X, int Y) to))
                    (x, y) = ((to.X + 0.5) * TS - s.Player.Body.X, (to.Y + 0.5) * TS - s.Player.Body.Y);
                double n = Math.Max(1, Math.Sqrt(x * x + y * y));
                (x, y, ax, ay) = (x / n, y / n, next.Body.X, next.Body.Y);
            }
            h.LeftStick(x, y);
            h.PointAt(ax / TS, ay / TS);
            h.Button(strikes);
            h.Frame();
        }
        h.LeftStick(0, 0).Button(false).RestPointer();
    }

    // The way from where the player stands to a tile, as whoever walks out there finds it.
    static List<(int X, int Y)> Way(GameSession s, int tx, int ty)
    {
        var way = new List<(int X, int Y)>();
        (int x, int y) = ((int)Math.Floor(s.Player.Body.X / TS), (int)Math.Floor((s.Player.Body.Y + s.Player.Body.HalfH) / TS));
        while ((x, y) != (tx, ty) && way.Count < 80 && s.Wayfinding.Next(x, y, tx, ty, out (int X, int Y) to))
        {
            (x, y) = to;
            way.Add(to);
        }
        return way;
    }
}
