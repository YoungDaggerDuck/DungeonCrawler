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

        public Visit(Renderer2D renderer, int seed)
        {
            Session = NewGame.Start(seed);
            Film = new Film(renderer, Session, false, ["sites", "film"]);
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
            H.Up(walking).Button(false).Say($"/go {laid.Go.X} {laid.Go.Y}").For(1.6);
            // (One that is shut in rock is dug to; here one is simply put there.)
            H.Player.StandAt((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
            H.RestPointer().For(2.4);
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
            v.In("geode");
            (int ax, int ay) = v.Of("A")[0];
            (double x, double y) = v.Beside(ax, ay);
            film.Scene("01-geode");
            h.For(0.8);
            h.WalkTo(x, y);
            h.Hold(Items.IronPick).PointAtTile(ax, ay).Button().For(0.7).Button(false).For(1.6);
            (int bx, int by) = v.Of("A").First(t => (t.X, t.Y) != (ax, ay) && s.World.GetTile(TileLayer.Object, t.X, t.Y) != Tiles.None);
            (x, y) = v.Beside(bx, by);
            h.WalkTo(x, y);
            h.PointAtTile(bx, by).Button().For(0.4).Button(false).For(1.4);
            h.RestPointer();
        }
        if (v.Rolls("02"))
        {
            v.In("hot-spring");
            h.Player.Health = 45;
            (int wx, int wy) = v.Of("w")[0];
            film.Scene("02-hot-spring");
            h.For(0.6);
            h.WalkTo(v.Beside(wx, wy).X, v.Beside(wx, wy).Y);
            h.Until(() => s.Wild.Chosen.Thing == WildThing.Site, 0.5);
            // An ember into it, and then in; and flowers after that, from the water's edge.
            h.Player.Bag.Put(7, new ItemStack(Items.Ember, 2));
            h.Player.Bag.Put(8, new ItemStack(Items.Bloom, 2));
            h.Hold(Items.Ember).For(0.5);
            h.Tap(Keys.E).For(3.0);
            h.Tap(Keys.E).For(5.6);
            h.Down(Keys.S).For(0.3).Up(walking).For(1.0);
            h.Hold(Items.Bloom).For(0.4);
            h.Tap(Keys.E).For(4.0);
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
        if (v.Rolls("04"))
        {
            v.In("glowcap-hollow");
            (int qx, int qy) = v.Of("Q")[0];
            film.Scene("04-glowcap");
            h.For(0.8);
            h.WalkTo(qx + 0.5, qy + 1.6);
            h.Player.Glow = 10;
            h.Until(() => s.Wild.Chosen.Thing == WildThing.Site, 0.5);
            h.Tap(Keys.E).For(3.4);
            h.WalkTo(qx + 5, qy + 2.5, 4);
            h.For(0.6);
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
            v.In("chest-isle");
            List<(int X, int Y)> water = v.Of("w");
            film.Scene("08-chest-isle");
            h.For(0.5);
            h.WalkTo(v.Beside(water[0].X, water[0].Y).X, v.Beside(water[0].X, water[0].Y).Y);
            h.For(1.6);
            film.Cut();
            v.In("chest-isle-ash");
            water = v.Of("w");
            film.Scene("09-chest-isle-ash");
            h.For(0.5);
            h.WalkTo(v.Beside(water[0].X, water[0].Y).X, v.Beside(water[0].X, water[0].Y).Y);
            h.For(1.6);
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
            Check.That(h.Until(() => s.Riding.Now is { Stands: true, Speed: 0 }, 25), "It takes them to the end of its rails.");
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
