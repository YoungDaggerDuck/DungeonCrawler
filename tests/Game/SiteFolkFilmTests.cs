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
        h.Say("/time 17").For(9);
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
            var who = new GulpFighter(0.24) { Dares = 1 };
            for (double t = 0; t < 45 && (s.Gulps.State != null || s.Mobs.All.Any(m => m.Alive && m.Kind.Id == Creatures.Slimelet)); t += 1 / 60.0)
            {
                (double x, double y, double ax, double ay, bool strikes) = who.Tick(s, 1 / 60.0);
                h.LeftStick(x, y);
                h.PointAt(ax / TS, ay / TS);
                h.Button(strikes);
                if (who.Uses) h.Tap(Keys.E); else h.Frame();
            }
            h.LeftStick(0, 0).Button(false).RestPointer();
            h.For(0.8);
            // To the chest, wherever it was left.
            for (int k = 0; k < 29 * 29; k++)
            {
                (int cx, int cy) = (gx + k % 29 - 14, gy + k / 29 - 14);
                if (!Tiles.IsHomeChest(s.World.GetTile(TileLayer.Object, cx, cy))) continue;
                cy++;
                h.Follow(Way(s, cx, cy + (Wayfinding.Open(s.World, cx, cy) ? 0 : 1)), secondsATile: 0.4);
                h.PointAtTile(cx, cy - 1).For(0.4);
                h.Tap(Keys.E).For(3.0);
                break;
            }
        }
        if (v.Rolls("15"))
        {
            // The watchers: in, and round again and again; the lock, a turn at a time; the dark; and out.
            v.In("watchers");
            WatchHall hall = s.Watchers.Halls.First(k => k.Here);
            Dressed(h, "iron");
            h.Player.MaxHealth = h.Player.Health = 160;
            v.Stand(hall.X + 8, hall.Y + 14.5);
            var who = new WatcherWalker(0.20);
            double looks = -1.57, at = 0;
            // Looks round at whichever is nearest, as they stand or go.
            void Looks(double seconds, Func<(double X, double Y)>? goes = null, Func<bool>? until = null)
            {
                for (double t = 0; t < seconds && until?.Invoke() != true; t += 1 / 60.0)
                {
                    (double lx, double ly) = who.Looks(s, hall, 1 / 60.0);
                    double want = Math.Atan2(ly - s.Player.Body.Y, lx - s.Player.Body.X), d = Math.IEEERemainder(want - looks, Math.Tau);
                    looks += Math.Clamp(d, -0.30, 0.30);
                    (double mx, double my) = goes?.Invoke() ?? (0, 0);
                    h.LeftStick(mx, my);
                    At();
                    h.Frame();
                }
                h.LeftStick(0, 0);
            }
            void Turns(double to, double seconds)
            {
                double from = looks;
                while (to - from > Math.PI) to -= Math.Tau;
                while (to - from < -Math.PI) to += Math.Tau;
                for (double t = 0; t < seconds; t += 1 / 60.0)
                {
                    double u = Math.Min(1, t / Math.Min(seconds, 0.3));
                    looks = from + (to - from) * u * u * (3 - 2 * u);
                    At();
                    h.Frame();
                }
                looks = to;
            }
            void At() => h.PointAt(s.Player.Body.X / TS + Math.Cos(looks) * 4, s.Player.Body.Y / TS + Math.Sin(looks) * 4);
            void Walks(double mx, double my, double seconds, double look)
            {
                double from = looks;
                for (double t = 0; t < seconds; t += 1 / 60.0)
                {
                    looks = from + (look - from) * Math.Min(1, t / 0.25);
                    h.LeftStick(mx, my);
                    At();
                    h.Frame();
                }
                h.LeftStick(0, 0);
            }
            film.Scene("15-watchers");
            const double north = -Math.PI / 2, south = Math.PI / 2;
            Turns(north, 0.8);
            Walks(0, -1, 1.5, north);
            Turns(0.2, 0.5);
            Turns(Math.PI - 0.2, 0.8);
            Turns(north, 0.3);
            Walks(0, -1, 1.1, north);
            Turns(south, 0.8);
            Looks(3, () => WatcherWalker.Goes(s, (hall.X + 8) * TS, (hall.Y + 3.7) * TS), () => s.Player.Body.Y < (hall.Y + 4) * TS);
            for (int k = 0; k < Watchers.LockTurns; k++)
            {
                h.Tap(Keys.E);
                if (k == Watchers.LockTurns - 1) break;
                for (at = 0; at < Watchers.TurnsFor; at += 1 / 60.0) h.Frame();
                looks = north;
                Looks(1.0);
            }
            h.For(0.9);
            h.Tap(Keys.R).For(0.3);
            h.Tap(Keys.E).For(0.1);
            looks = north;
            // Out, between them.
            Looks(12, () => WatcherWalker.Goes(s, (hall.X + 8) * TS, (hall.Y + 14.8) * TS), () => s.Player.Body.Y > (hall.Y + 14.4) * TS);
            Turns(north, 1.6);
        }
        if (v.Rolls("16"))
        {
            // The five fires: one lit, and what steps out of it; two more at once; and the chest.
            v.In("five-fires");
            Laid laid = SiteLookTests.In(s.Generation.Plan!, "five-fires");
            Dressed(h, "iron");
            h.Player.MaxHealth = h.Player.Health = 240;
            void Lights(int which)
            {
                (int fx, int fy) = VigilPlan.Fires[which];
                h.Follow(Way(s, laid.X + fx, laid.Y + fy + 1), secondsATile: 0.6);
                h.PointAtTile(laid.X + fx, laid.Y + fy).For(0.12);
                h.Tap(Keys.E);
            }
            v.Stand(laid.X + 12.5, laid.Y + 15.6);
            film.Scene("16-five-fires");
            h.For(0.5);
            Lights(2);
            h.For(1.4);
            Fights(h, () => s.Vigils.Left() > 0 || s.Vigils.All.Any(k => k.Coming.Count > 0), 14);
            Lights(1);
            h.For(0.3);
            Lights(0);
            h.For(1.0);
            Fights(h, () => s.Vigils.Left() > 0 || s.Vigils.All.Any(k => k.Coming.Count > 0), 40);
            h.LeftStick(0, 0).Button(false);
            h.Follow(Way(s, laid.X + VigilPlan.MiddleX, laid.Y + VigilPlan.MiddleY + 2), secondsATile: 0.6);
            h.WalkTo(laid.X + VigilPlan.MiddleX + 0.5, laid.Y + VigilPlan.MiddleY + 1.6, 0.6);
            h.PointAtTile(laid.X + VigilPlan.MiddleX, laid.Y + VigilPlan.MiddleY).For(0.4);
            h.Tap(Keys.E).For(5);
        }
        if (v.Rolls("17"))
        {
            // In by its door, a look at the ruin, the lantern, a bite with them, past those who dance, and into the room that is not there.
            v.In("yesterday");
            Laid laid = SiteLookTests.In(s.Generation.Plan!, "yesterday");
            v.Stand(laid.X + 12.5, laid.Y + 15.4);
            film.Scene("17-yesterday");
            h.For(0.6);
            h.Follow(Way(s, laid.X + 12, laid.Y + 12), secondsATile: 0.5);
            h.PointAtTile(laid.X + YesterdayPlan.PlinthX, laid.Y + YesterdayPlan.PlinthY).For(0.7);
            h.Tap(Keys.E).For(2.6);
            h.Follow(Way(s, laid.X + 9, laid.Y + 9), secondsATile: 0.5);
            h.PointAt(laid.X + 7, laid.Y + 7.4).For(1.2);
            h.Tap(Keys.E).For(3.2);
            h.Follow(Way(s, laid.X + 11, laid.Y + 4), secondsATile: 0.5);
            h.For(2.2);
            h.Follow(Way(s, laid.X + 15, laid.Y + 6), secondsATile: 0.5);
            h.Follow(Way(s, laid.X + 16, laid.Y + 9), secondsATile: 0.5);
            h.For(1.6);
            h.Follow(Way(s, laid.X + 22, laid.Y + 8), secondsATile: 0.5);
            h.For(1.2);
            h.Follow(Way(s, laid.X + 27, laid.Y + 7), secondsATile: 0.5);
            h.PointAtTile(laid.X + YesterdayPlan.ChestX, laid.Y + YesterdayPlan.ChestY).For(0.6);
            h.Tap(Keys.E).For(2.4);
            h.Follow(Way(s, laid.X + 20, laid.Y + 8), secondsATile: 0.5);
            h.For(5.0);
        }
        if (v.Rolls("18"))
        {
            // The drowned room: a look at the water, the chain, down over the floor to the chest, and out again before it comes back; and once not in time.
            v.In("drowned-room");
            Laid laid = SiteLookTests.In(s.Generation.Plan!, "drowned-room");
            Dressed(h, "copper");
            v.Stand(laid.X + 10, laid.Y + 15.4);
            film.Scene("18-drowned-room");
            h.For(0.5);
            h.Follow(Way(s, laid.X + 12, laid.Y + 13), secondsATile: 0.5);
            h.PointAtTile(laid.X + DrownedPlan.PostX, laid.Y + DrownedPlan.PostY).For(1.4);
            h.Tap(Keys.E).For(Drowned.PullsFor + Drowned.SinksFor + 0.5);
            h.Follow([(laid.X + 11, laid.Y + 12), (laid.X + 10, laid.Y + 11), (laid.X + 10, laid.Y + 9), (laid.X + 10, laid.Y + 6)], secondsATile: 0.6);
            h.PointAtTile(laid.X + DrownedPlan.ChestX, laid.Y + DrownedPlan.ChestY).For(0.3);
            for (int k = 0; k < Drowned.LidTurns; k++) h.Tap(Keys.E).For(Drowned.GivesFor + 0.1);
            h.For(1.0);
            // A look at the coins to the west, where not every puddle is one.
            h.Follow([(laid.X + 10, laid.Y + 8), (laid.X + 8, laid.Y + 8), (laid.X + 7, laid.Y + 8)], secondsATile: 0.6);
            Fights(h, () => s.Mobs.All.Any(m => m.OfWater && m.Alive) && s.Drowned.All.Any(r => r.Phase == DrownedPhase.Out && r.Since < Drowned.OutFor - 2), 9);
            h.Follow([(laid.X + 9, laid.Y + 9)], secondsATile: 0.6);
            for (double t = 0; t < 30 && !s.Drowned.All.Any(r => r.Phase == DrownedPhase.Rises); t += 1 / 60.0) h.Frame();
            h.For(4.5);
        }
        film.Cut();
        if (v.Rolls("19")) Hill(new SiteFilmTests.Visit(renderer, 6));
    }

    // The old shell, in a world where there is much rock between it and the place it knows: a hill that snores, three mushrooms, up on its back, and off; and where it lies down.
    static void Hill(SiteFilmTests.Visit v)
    {
        Hands h = v.H;
        GameSession s = v.Session;
        h.Say("/time 17").For(9);
        v.In("old-shell");
        Laid laid = SiteLookTests.In(s.Generation.Plan!, "old-shell");
        h.Player.Bag.Add(Items.Mushroom, 5);
        v.Stand(laid.X + 9, laid.Y + 12.4);
        v.Film.Scene("19-old-shell");
        h.For(0.8);
        h.Follow(Way(s, laid.X + 9, laid.Y + 9), secondsATile: 0.5);
        h.For(1.6);
        for (int k = 0; k < OldShells.Wants; k++) h.Tap(Keys.E).For(OldShells.EatsFor + 0.35);
        OldShell hill = s.OldShells.All.Single(o => o.X == laid.X && o.Y == laid.Y);
        for (double t = 0; t < 6 && hill.Act != ShellAct.Stands; t += 1 / 60.0) h.Frame();
        h.For(0.5);
        h.Tap(Keys.E);
        for (double t = 0; t < 16; t += 1 / 60.0) h.Frame();
        v.Film.Cut();
        while (hill.Act is ShellAct.Stands or ShellAct.Walks && Near(s, hill) > 13) h.Frame();
        v.Film.Scene("19-old-shell-comes");
        for (double t = 0; t < 30 && hill.Act is ShellAct.Stands or ShellAct.Walks; t += 1 / 60.0) h.Frame();
        h.For(3.6);
        v.Film.Cut();
    }

    // How far a hill is yet from the place it goes to, in tiles.
    static double Near(GameSession s, OldShell hill) => hill.Goal is { } g && s.Generation.Plan!.Landmarks.Everywhere().First(l => l.X == g.X && l.Y == g.Y) is var place ? Math.Max(Math.Max(place.X - hill.Corner.X, hill.Corner.X - place.X - place.Width), Math.Max(place.Y - hill.Corner.Y, hill.Corner.Y - place.Y - place.Height)) : 99;

    // Puts on all the armour of a metal, and its sword into the hand.
    internal static void Dressed(Hands h, string metal)
    {
        foreach (string piece in new[] { "helmet", "breastplate", "leggings" })
            if (Items.Named($"{metal}-{piece}") is { } worn) h.Player.Bag.Put(Bag.FirstGear + Array.IndexOf(Bag.GearWear, worn.Wear), new ItemStack(worn.Id, 1));
        ushort sword = Items.Named($"{metal}-sword")!.Id;
        h.Player.Bag.Put(5, new ItemStack(sword, 1));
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
            if (x == 0 && y == 0 && !strikes && s.Mobs.All.Where(m => (m.Camp > 0 || m.OfEmber) && m.Alive).MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y)) is { } next)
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
    internal static List<(int X, int Y)> Way(GameSession s, int tx, int ty)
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
