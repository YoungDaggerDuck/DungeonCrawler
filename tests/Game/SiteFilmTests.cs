// The sites in the window, with somebody in them (milestone 29, decision 0213): each is come to and used as a player would, with keys alone (build/shots/sites/film/<scene>/). SANDBOX_FILM=1 for one to send, with its sound; SANDBOX_SCENES=03,05 for some of them.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class SiteFilmTests
{
    const int TS = World.TS;

    static readonly Keys[] walking = [Keys.W, Keys.A, Keys.S, Keys.D];

    // Somebody in one site of a world.
    internal sealed class Visit
    {
        public GameSession Session { get; }
        public Film Film { get; }
        public Hands H { get; }
        Laid laid = null!;

        public Visit(Renderer2D renderer, int seed, params string[] folder)
        {
            Session = NewGame.Start(seed);
            Film = new Film(renderer, Session, false, folder.Length > 0 ? folder : ["sites", "film"]);
            H = Film.Hands;
            Session.Spawning.Quiet = true;
            H.Player.Bag.Add(Items.IronPick, 1);
            H.Player.Bag.Add(Items.Arm(ArmKind.Sword, Metal.Iron), 1);
            H.Player.Bag.Add(Items.Torch, 20);
        }

        public void In(string name)
        {
            laid = SiteLookTests.In(Session.Generation.Plan!, name);
            Film.Cut();
            H.Up(walking).Button(false);
            // (Put there, not by the console, whose line would stand in the picture; and into rooms that are shut in rock as well.)
            Session.Generation.EnsureAround((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
            H.Player.StandAt((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
            // (Whole again: whoever comes out of one place half dead falls in the next, and is at home then.)
            H.Player.Health = H.Player.MaxHealth;
            H.RestPointer().For(2.4);
            // (And whatever was waiting there has had no bite yet as the film begins.)
            H.Player.Health = H.Player.MaxHealth;
        }

        public bool Rolls(string scene) => Environment.GetEnvironmentVariable("SANDBOX_SCENES") is not { } only || only.Split(',').Any(b => scene.StartsWith(b, StringComparison.Ordinal));

        /// <summary>Where the letters stand, in the world's tiles, the nearest to the player first.</summary>
        public List<(int X, int Y)> Of(string letters)
        {
            var found = new List<(int X, int Y)>();
            for (int y = 0; y < laid.Rows.Count; y++)
                for (int x = 0; x < laid.Rows[y].Length; x++)
                    if (letters.Contains(laid.Rows[y][x])) found.Add((laid.X + x, laid.Y + y));
            return [.. found.OrderBy(t => Math.Abs(t.X + 0.5 - H.Player.Body.X / TS) + Math.Abs(t.Y + 0.5 - H.Player.Body.Y / TS))];
        }

        /// <summary>A tile beside another on which feet stand: south of it, or to a side, or north.</summary>
        public (double X, double Y) Beside(int tx, int ty)
        {
            foreach ((int dx, int dy) in ((int, int)[])[(0, 1), (-1, 0), (1, 0), (0, -1), (1, 1), (-1, 1)])
                if (!Body.Blocked(Session.World, tx + dx, ty + dy)) return (tx + dx + 0.5, ty + dy + (dy > 0 ? 0.35 : 0.5));
            return (tx + 0.5, ty + 1.5);
        }

        public void Stand(double x, double y)
        {
            H.Up(walking);
            H.Player.StandAt(x * TS, y * TS);
            H.For(0.5);
        }
    }

    [GpuTest]
    public static void EachWithSomebodyInIt(Renderer2D renderer)
    {
        var v = new Visit(renderer, 3);
        using Film film = v.Film;
        Hands h = v.H;
        GameSession s = v.Session;

        if (v.Rolls("01"))
        {
            // Just a nice place to find (the owner, 30 December): dug into from outside, and walked through.
            v.In("geode");
            (int X, int Y) from = v.Of("ai").MaxBy(t => t.X), to = v.Of("ai").MinBy(t => t.X);
            v.Stand(from.X + 0.5, from.Y + 0.5);
            film.Scene("01-geode");
            h.For(1.2);
            h.Follow(SiteFolkFilmTests.Way(s, to.X, to.Y), secondsATile: 0.42);
            h.For(1.0);
            (int cx, int cy) = v.Of("AB")[0];
            h.Hold(Items.IronPick).PointAtTile(cx, cy).Button().For(1.4).Button(false).RestPointer().For(1.0);
        }
        if (v.Rolls("02"))
        {
            // Walked into, and out of again, whole.
            v.In("hot-spring");
            h.Player.Health = 25;
            (int wx, int wy) = v.Of("w")[0];
            film.Scene("02-hot-spring");
            h.For(0.6);
            h.WalkTo(v.Beside(wx, wy).X, v.Beside(wx, wy).Y);
            List<(int X, int Y)> water = [.. v.Of("w").Where(t => Wayfinding.Open(s.World, t.X, t.Y))];
            (int X, int Y) middle = water.MinBy(t => water.Sum(q => (q.X - t.X) * (q.X - t.X) + (q.Y - t.Y) * (q.Y - t.Y)));
            h.Follow(SiteFolkFilmTests.Way(s, middle.X, middle.Y), secondsATile: 0.42);
            h.For(2.4);
            (int X, int Y) end = water.MaxBy(t => Math.Abs(t.X - middle.X) + Math.Abs(t.Y - middle.Y));
            h.Follow(SiteFolkFilmTests.Way(s, end.X, end.Y), secondsATile: 0.42);
            h.For(1.6);
        }
        if (v.Rolls("03"))
        {
            v.In("poppy-field");
            h.Player.Health = h.Player.MaxHealth;
            (int cx, int cy) = v.Of("1")[0];
            v.Stand(cx - 6, cy + 2.6);
            Mob beast = s.Mobs.Spawn(Creatures.Cinderback, (cx - 9) * TS, (cy + 2.6) * TS);
            film.Scene("03-poppies");
            h.For(0.5);
            for (int k = 0; k < 120; k++) h.WalkTowards(cx + 7, cy + 2.4);
            h.Up(walking).For(2.2);
            if (beast.Alive) s.Mobs.LetGo(beast);
        }
        if (v.Rolls("05"))
        {
            v.In("bees");
            List<(int X, int Y)> hives = v.Of("H");
            film.Scene("05-bees");
            h.For(0.8);
            h.WalkTo(hives[0].X + 0.5, hives[0].Y + 1.6);
            h.Until(() => s.Wild.Chosen.Thing == WildThing.Site, 0.5);
            h.Tap(Keys.E).For(1.4);
            h.WalkTo(hives[1].X + 0.5, hives[1].Y + 1.6);
            h.Until(() => s.Wild.Chosen.Thing == WildThing.Site, 0.5);
            h.Tap(Keys.E).For(0.7);
            for (int k = 0; k < 260; k++) h.WalkTowards(hives[1].X + 0.5 + (k < 110 ? 8 : -8), hives[1].Y + 3);
            h.Up(walking).For(1.0);
            h.Player.Health = h.Player.MaxHealth;
            foreach (Mob bees in s.Mobs.All.ToArray()) s.Mobs.LetGo(bees);
        }
        if (v.Rolls("06"))
        {
            v.In("mother-lode");
            Mob sleeper = s.Mobs.All.OrderBy(m => Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y)).First(m => m.Kind.Id == Creatures.Oreback);
            double mx = sleeper.Body.X / TS, my = sleeper.Body.Y / TS;
            film.Scene("06-mother-lode");
            h.For(1.0);
            h.WalkTo(mx - 1.6, my + 0.4);
            h.Hold(Items.IronPick).PointAt(mx, my).Button().For(0.8).Button(false);
            h.Hold(Items.Arm(ArmKind.Sword, Metal.Iron));
            for (double t = 0; t < 9 && sleeper.Alive; t += 1.0 / 60)
            {
                double dx = sleeper.Body.X - h.Player.Body.X, dy = sleeper.Body.Y - h.Player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy) / TS;
                h.PointAt(sleeper.Body.X / TS, sleeper.Body.Y / TS).Button(far < 2.6);
                if (far > 2.2) h.WalkTowards(sleeper.Body.X / TS, sleeper.Body.Y / TS);
                else if (far < 1.5) h.WalkTowards(h.Player.Body.X / TS - Math.Sign(dx), h.Player.Body.Y / TS - 0.3 * Math.Sign(dy));
                else h.Up(walking).Frame();
            }
            h.Up(walking).Button(false).RestPointer().For(0.8);
        }
        if (v.Rolls("07"))
        {
            v.In("blind-lake");
            h.Player.Health = h.Player.MaxHealth;
            List<(int X, int Y)> water = v.Of("w");
            (double x, double y) = v.Beside(water[0].X, water[0].Y);
            film.Scene("07-blind-lake");
            h.For(0.5);
            h.WalkTo(x, y);
            h.For(2.4);
            // Along the water, through the weed, to where one can reach what lies in it.
            (int dx, int dy) = v.Of("D")[0];
            (int X, int Y) bank = v.Of("aq").Where(t => !Body.Blocked(s.World, t.X, t.Y)).OrderBy(t => Math.Abs(Math.Sqrt((t.X - dx - 0.5) * (t.X - dx - 0.5) + (t.Y - dy) * (t.Y - dy)) - 4.0) + (t.Y < dy ? 2 : 0)).First();
            h.Follow(SiteFolkFilmTests.Way(s, bank.X, bank.Y), secondsATile: 0.42);
            h.For(1.2);
            h.Player.Bag.Put(8, new ItemStack(Items.OldRod, 1));
            h.Hold(Items.OldRod).PointAt(dx + 1, dy + 0.6).For(0.6);
            h.Click();
            h.Until(() => s.Angling.State is { Act: AngleAct.Fights } or null, 4);
            h.Button().Until(() => s.Angling.State is null, 24);
            h.Button(false).For(2.4);
            h.RestPointer();
        }
        if (v.Rolls("08"))
        {
            // The islands: over a bridge that rolls out, to the chest, and what is in it.
            foreach ((string name, string scene) in ((string, string)[])[("chest-isle", "08-chest-isle"), ("chest-isle-ash", "09-chest-isle-ash")])
            {
                v.In(name);
                (int bx, int by, int wx, int wy, int over) = SiteTests.Over(s.World, SiteLookTests.In(s.Generation.Plan!, name))!.Value;
                List<(int X, int Y)> along = Hands.WayTo(s.World, (bx, by), (x, y) => Math.Abs(x - bx) + Math.Abs(y - by) >= 4, 60)!;
                v.Stand(along[^1].X + 0.5, along[^1].Y + 0.5);
                h.Player.Bag.Put(9, new ItemStack(Items.RollBridge, 1));
                film.Scene(scene);
                h.For(0.8);
                h.Follow([.. Enumerable.Reverse(along).Skip(1), (bx, by)]);
                h.Hold(Items.RollBridge).PointAt(bx + 0.5 + 3 * wx, by + 0.5 + 3 * wy).For(0.5);
                h.Click();
                h.For(1.4);
                h.RestPointer();
                h.Follow([.. Enumerable.Range(1, over + 1).Select(k => (bx + k * wx, by + k * wy))], secondsATile: 0.32);
                h.Until(() => s.Wild.Chosen.Thing != WildThing.None, 0.5);
                h.Tap(Keys.E).For(1.8);
                h.Tap(Keys.R).For(1.0);
                h.Tap(Keys.Escape).For(0.8);
                film.Cut();
            }
        }
        if (v.Rolls("10"))
        {
            v.In("old-mine");
            h.Player.Health = h.Player.MaxHealth;
            (int cx, int cy) = v.Of("xy")[0];
            film.Scene("10-old-mine");
            h.For(0.6);
            h.WalkTo(v.Beside(cx, cy).X, v.Beside(cx, cy).Y);
            h.Until(() => s.Wild.Chosen.Thing == WildThing.Site, 0.5);
            h.Tap(Keys.E);
            Check.That(s.Riding.Holds, "They are in the cart.");
            // Pushed all the way (decision 0232): through the boards, over where the floor has fallen in, and to the end of its rails.
            var rides = new List<RideMoment>();
            s.Riding.Told += (moment, _, _, _) => rides.Add(moment);
            h.Until(() =>
            {
                (_, _, double wx, double wy) = s.Riding.Now!.Place;
                h.LeftStick(wx, wy);
                return rides.LastOrDefault(m => m is RideMoment.Bumps or RideMoment.Cracks) == RideMoment.Bumps && rides.Contains(RideMoment.Bumps);
            }, 25);
            h.LeftStick(0, 0);
            Check.That(rides.Contains(RideMoment.Crashes) && rides.Contains(RideMoment.Leaps) && rides.Contains(RideMoment.Lands), "It goes through the boards and over the hole.");
            Check.That(h.Until(() => s.Riding.Now is { Stands: true, Speed: 0 }, 12), "It takes them to the end of its rails.");
            h.For(0.4).Tap(Keys.E).For(0.6);
            (int fx, int fy) = v.Of("XY")[0];
            h.WalkTo(v.Beside(fx, fy).X, v.Beside(fx, fy).Y);
            h.Until(() => s.Wild.Chosen.Thing == WildThing.Site, 0.5);
            h.Tap(Keys.E).For(1.8);
            if (v.Of("u") is [(int ux, int uy), ..])
            {
                h.WalkTo(v.Beside(ux, uy).X, v.Beside(ux, uy).Y);
                h.Until(() => s.Wild.Chosen.Thing == WildThing.Site, 0.5);
                h.Tap(Keys.E).For(3.2);
            }
        }
        film.Cut();
    }
}
