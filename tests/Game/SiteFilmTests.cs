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
            H.Up(walking).Button(false);
            // (Put there, not by the console, whose line would stand in the picture; and into rooms that are shut in rock as well.)
            // (On a bounce cap one goes on hopping, and stands nowhere: only the console takes one off it.)
            if (Session.Player.IsGoing) H.Say($"/go {laid.Go.X} {laid.Go.Y}").For(9);
            Session.Generation.EnsureAround((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
            H.Player.StandAt((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
            // (Whole again: whoever comes out of one place half dead falls in the next, and is at home then.)
            H.Player.Health = H.Player.MaxHealth;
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
            (int gx, int gy) = v.Of("Q")[0];
            var notes = Enumerable.Range(0, Chimes.Notes).Select(k => v.Of(((char)('1' + k)).ToString())[0]).ToArray();
            // To where each is rung from: right below it, or whichever side is open.
            (int X, int Y) By((int X, int Y) t) => new[] { (t.X, t.Y + 1), (t.X - 1, t.Y), (t.X + 1, t.Y), (t.X, t.Y - 1) }.First(q => Wayfinding.Open(s.World, q.Item1, q.Item2));
            void Rings(int note)
            {
                (int x, int y) = By(notes[note]);
                h.Follow(SiteFolkFilmTests.Way(s, x, y), secondsATile: 0.6);
                h.WalkTo(x + 0.5, y + 0.4, 0.6);
                h.PointAtTile(notes[note].X, notes[note].Y).For(0.1);
                h.Tap(Keys.E).For(0.25);
            }
            // From as far off inside as there is open floor, on the side with the most of it.
            (int X, int Y) from = Enumerable.Range(0, 13 * 13).Select(k => (X: gx + k % 13 - 6, Y: gy + k / 13 - 6)).Where(q => Wayfinding.Open(s.World, q.X, q.Y) && s.World.GetTile(TileLayer.Ground, q.X, q.Y) == Tiles.DeeprockGround && Collision.FirstTile(s.World, (q.X + 0.5) * TS, (q.Y + 0.5) * TS, (gx + 0.5) * TS, (gy + 1.5) * TS, Layers.Terrain) == null)
                .MaxBy(q => (q.X - gx) * (q.X - gx) + (q.Y - gy) * (q.Y - gy));
            v.Stand(from.X + 0.5, from.Y + 0.5);
            film.Scene("01-geode");
            h.For(0.7);
            h.Follow(SiteFolkFilmTests.Way(s, gx, gy + 1), secondsATile: 0.4);
            h.For(0.1);
            h.Until(() => s.Chimes.State is { Act: ChimeAct.Listens }, 8);
            foreach (int note in s.Chimes.State!.Song.Take(3)) Rings(note);
            h.For(1.6);
            // Later: the last of its song.
            film.Cut();
            (s.Chimes.State.Round, s.Chimes.State.Got, s.Chimes.State.Act, s.Chimes.State.For) = (2, 3, ChimeAct.Listens, 0);
            (int lx, int ly) = By(notes[s.Chimes.State.Song[3]]);
            v.Stand(lx + 0.5, ly + 0.5);
            film.Scene("01-geode-opens");
            h.For(0.3);
            Rings(s.Chimes.State.Song[3]);
            Rings(s.Chimes.State.Song[4]);
            h.WalkTo(gx + 0.5, gy + 3.2, 1.4);
            h.PointAtTile(gx, gy).For(4.2);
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
            // The caps from which one is thrown on top of it, the best placed first: with open floor behind them for a run.
            (int X, int Y, double Rx, double Ry) Run((int X, int Y) b)
            {
                double dx = qx - b.X, dy = qy - b.Y, far = Math.Sqrt(dx * dx + dy * dy);
                return (b.X, b.Y, b.X + 0.5 - dx / far * 2.4, b.Y + 0.6 - dy / far * 2.4);
            }
            List<(int X, int Y, double Rx, double Ry)> From(bool before) => v.Of("B").Select(Run).Where(r => (r.X - qx) * (r.X - qx) + (r.Y - qy) * (r.Y - qy) is >= 4 and < 20 && (r.Y >= qy || !before) && Wayfinding.Open(s.World, (int)Math.Floor(r.Rx), (int)Math.Floor(r.Ry))).OrderByDescending(r => r.Ry).ToList();
            List<(int X, int Y, double Rx, double Ry)> runs = From(true) is { Count: > 0 } best ? best : From(false);
            (int bx, int by, double rx, double ry) = runs[0];
            film.Scene("04-glowcap");
            h.For(1.0);
            h.Follow(SiteFolkFilmTests.Way(s, (int)Math.Floor(rx), (int)Math.Floor(ry)), secondsATile: 0.36);
            h.WalkTo(rx, ry, 3);
            h.For(0.9);
            void Runs(double tx, double ty, double atMost)
            {
                for (double t = 0; t < atMost && s.Player.Going.Kind == GoingKind.None; t += 1 / 60.0)
                {
                    double dx = tx * TS - s.Player.Body.X, dy = ty * TS - s.Player.Body.Y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
                    h.LeftStick(dx / far, dy / far).Frame();
                }
                h.LeftStick(0, 0);
            }
            Runs(qx + 0.5, qy + 0.6, 2.5);
            h.Until(() => s.Player.Going.Kind == GoingKind.Perched, 2);
            h.For(2.6);
            h.LeftStick(0.6, 0.8).For(0.2);
            h.LeftStick(0, 0).For(1.0);
            // And up and down on one of them, and over to another.
            (int cx, int cy) = v.Of("B").First(b => (b.X, b.Y) != (bx, by) || v.Of("B").Count == 1);
            (double Rx, double Ry) from = (cx + 0.5, cy + 2.6);
            if (!Wayfinding.Open(s.World, cx, cy + 2)) from = (cx + 0.5, cy - 1.4);
            h.Follow(SiteFolkFilmTests.Way(s, (int)from.Rx, (int)from.Ry), secondsATile: 0.36);
            h.WalkTo(from.Rx, from.Ry, 2);
            Runs(cx + 0.5, cy + 0.6, 1.5);
            // From cap to cap, wherever the next lies, for as long as it goes well; and then up and down on one.
            for (int hop = 0; hop < 5; hop++)
            {
                h.Until(() => !s.Player.IsGoing || s.Player.Going.Part > 0.9, 1.2);
                double x = s.Player.Going.ToX / TS, y = s.Player.Going.ToY / TS;
                var next = v.Of("B").Where(b => Math.Abs(b.X + 0.5 - x) + Math.Abs(b.Y + 0.5 - y) > 1.2).OrderBy(b => Math.Abs(b.X + 0.5 - x) + Math.Abs(b.Y + 0.5 - y)).ToList();
                if (next.Count == 0) break;
                double dx = next[0].X + 0.5 - x, dy = next[0].Y + 0.5 - y, far = Math.Sqrt(dx * dx + dy * dy);
                h.LeftStick(dx / far, dy / far).For(0.12);
            }
            h.LeftStick(0, 0).For(2.4);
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
            film.Cut();
            // The two better ways (decision 0233): in smoke, and with a flower.
            v.In("bees");
            hives = [.. v.Of("H").Where(t => s.World.GetTile(TileLayer.Object, t.X, t.Y) == Tiles.Hive)];
            if (hives.Count < 2) foreach ((int qx, int qy) in v.Of("H")) s.World.SetTile(TileLayer.Object, qx, qy, Tiles.Hive);
            for (int k = 0; k < 60 * 80 && s.Sites.Stirred; k++) s.Step();
            hives = v.Of("H");
            (int ox, int oy) = hives[1];
            h.Player.Bag.Put(7, new ItemStack(Items.Torch, 5));
            h.Player.Bag.Put(8, new ItemStack(Items.Bloom, 2));
            v.Stand(ox - 1.6, oy + 2.4);
            film.Scene("05-bees-friends");
            h.For(0.5);
            h.Hold(Items.Torch).PointAt(ox - 0.5, oy + 1.5).For(0.2).Click();
            h.For(2.2);
            h.WalkTo(ox + 0.5, oy + 1.6);
            h.RestPointer();
            h.Until(() => s.Wild.Chosen.Thing == WildThing.Site, 0.5);
            h.Tap(Keys.E).For(1.6);
            (int nx, int ny) = hives.Where(t => s.World.GetTile(TileLayer.Object, t.X, t.Y) == Tiles.Hive).MinBy(t => Math.Abs(t.X - ox) + Math.Abs(t.Y - oy));
            h.WalkTo(nx + 0.5, ny + 1.6);
            h.Hold(Items.Bloom).RestPointer();
            h.Until(() => s.Wild.Chosen.Thing == WildThing.Site, 0.5);
            h.Tap(Keys.E).For(0.6);
            h.Hold(Items.Arm(ArmKind.Sword, Metal.Iron)).RestPointer();
            // Something comes at them, and the bees are there first.
            (int gx, int gy) = Enumerable.Range(0, 15 * 11).Select(k => (X: nx - 7 + k % 15, Y: ny - 2 + k / 15)).Where(t => Wayfinding.Open(s.World, t.X, t.Y) && Math.Abs(t.X - nx) is >= 5 and <= 7).MinBy(t => Math.Abs(t.Y - ny - 2));
            Mob one = s.Mobs.Spawn(Creatures.Mossback, (gx + 0.5) * TS, (gy + 0.6) * TS);
            h.Until(() =>
            {
                h.WalkTowards(gx + 0.5, gy + 0.6);
                return one.State != MobState.Idle;
            }, 3);
            h.Up(walking).For(0.5);
            for (int k = 0; k < 70; k++) h.WalkTowards(h.Player.Body.X / TS - Math.Sign(gx - nx), h.Player.Body.Y / TS);
            h.Up(walking);
            h.Until(() => !one.Alive, 9);
            h.For(1.2);
            if (one.Alive) s.Mobs.LetGo(one);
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
            film.Cut();
            // And its roof (decision 0231): eleven lumps have been taken; two more, and it comes down.
            Laid room = SiteLookTests.In(s.Generation.Plan!, Structures.MotherLode);
            (int hx, int hy) = Sites.Heart(room);
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
            List<(int X, int Y)> Lumps() => [.. from y in Enumerable.Range(room.Y, room.Height) from x in Enumerable.Range(room.X, room.Width) where Tiles.IsLump(s.World.GetTile(TileLayer.Object, x, y)) && Tiles.Of(s.World.GetTile(TileLayer.Object, x, y)).Wide == 1 select (x, y)];
            for (int k = 0; k < Sites.GivesAt - 2; k++)
            {
                (int lx, int ly) = Lumps().MaxBy(t => Math.Abs(t.X - hx) + Math.Abs(t.Y - hy));
                s.Digging.Strike(lx, ly, 5000);
            }
            (int ax, int ay) = Lumps().MinBy(t => Math.Abs(t.X - hx) + Math.Abs(t.Y - hy));
            v.Stand(ax - 1, ay);
            h.For(3.0);
            // (Nobody goes on digging there bareheaded.)
            SiteFolkFilmTests.Dressed(h, "bronze");
            h.Player.Health = h.Player.MaxHealth;
            film.Scene("06-mother-lode-falls");
            h.For(0.5);
            h.Hold(Items.IronPick).PointAt(ax + 0.5, ay + 0.5).Button();
            h.Until(() => s.Sites.Falling.Count > 0, 6);
            h.Button(false);
            h.Follow(SiteFolkFilmTests.Way(s, hx + 2, hy).Take(3).ToList());
            h.For(0.9);
            (int bx, int by) = Lumps().MinBy(t => Math.Abs(t.X + 0.5 - h.Player.Body.X / TS) + Math.Abs(t.Y + 0.5 - h.Player.Body.Y / TS));
            (double sx, double sy) = v.Beside(bx, by);
            h.WalkTo(sx, sy);
            h.PointAt(bx + 0.5, by + 0.5).Button();
            h.Until(() => s.Sites.Roofs.Any(r => r.Gives >= 0), 6);
            h.Button(false).RestPointer().For(0.4);
            // Away from under the middle, as far as there is room.
            (int X, int Y) edge = (from y in Enumerable.Range(room.Y, room.Height) from x in Enumerable.Range(room.X, room.Width) where Math.Abs(x - hx) is >= 5 and <= 7 && Math.Abs(y - hy) <= 2 && Wayfinding.Open(s.World, x, y) && Hands.WayTo(s.World, ((int)Math.Floor(h.Player.Body.X / TS), (int)Math.Floor(h.Player.Body.Y / TS)), (wx, wy) => (wx, wy) == (x, y), 40) != null select (x, y)).First();
            h.Follow(SiteFolkFilmTests.Way(s, edge.X, edge.Y));
            h.Until(() => s.Sites.Roofs.Count == 0, 12);
            h.For(3.4);
            if (Hands.WayTo(s.World, ((int)Math.Floor(h.Player.Body.X / TS), (int)Math.Floor(h.Player.Body.Y / TS)), (wx, wy) => Math.Abs(wx - hx) + Math.Abs(wy - hy) <= 1, 60) is { } into) h.Follow(into);
            h.For(3.6);
            for (int k = Bag.FirstGear; k < Bag.FirstGear + 3; k++) h.Player.Bag.Put(k, ItemStack.Empty);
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
            // The island in the moss: at a bounce cap by the water, over, a look into the chest, and back by the one that stands there.
            v.In("chest-isle");
            Laid pond = SiteLookTests.In(s.Generation.Plan!, "chest-isle");
            HashSet<(int X, int Y)> shore = BounceTests.Shore(s.World, pond);
            List<(int X, int Y)> caps = [];
            for (int y = pond.Y; y < pond.Y + pond.Height; y++)
                for (int x = pond.X; x < pond.X + pond.Width; x++) if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.BounceCap) caps.Add((x, y));
            (int X, int Y) there = caps.Single(c => !shore.Contains(c)), here = caps.Where(shore.Contains).MinBy(c => Math.Abs(c.X - there.X) + Math.Abs(c.Y - there.Y) + (c.Y < there.Y ? 4 : 0));
            double ax = there.X - here.X, ay = there.Y - here.Y, af = Math.Sqrt(ax * ax + ay * ay);
            // They come to it along the shore, from some way off, and point over the water once they are on it.
            List<(int X, int Y)> along = Hands.WayTo(s.World, here, (x, y) => Math.Abs(x - here.X) + Math.Abs(y - here.Y) >= 4, 60)!;
            v.Stand(along[^1].X, along[^1].Y);
            film.Scene("08-chest-isle");
            h.For(0.8);
            h.Follow([.. Enumerable.Reverse(along).Skip(1), here], () => s.Player.IsGoing);
            h.LeftStick(ax / af, ay / af);
            h.Until(() => s.Player.IsGoing && Math.Abs(s.Player.Body.X / TS - 0.5 - there.X) + Math.Abs(s.Player.Body.Y / TS - 0.5 - there.Y) < 0.5, 4);
            h.LeftStick(0, 0).For(2.4);
            h.LeftStick(-ax / af, -ay / af);
            h.Until(() => Math.Abs(s.Player.Body.X / TS - 0.5 - here.X) + Math.Abs(s.Player.Body.Y / TS - 0.5 - here.Y) < 0.5, 4);
            h.LeftStick(0, 0).For(0.4);
            h.LeftStick(along[0].X - here.X, along[0].Y - here.Y).For(0.9).LeftStick(0, 0).For(0.4);
            film.Cut();
            // The one in the ash: over stones that sink, to the chest; and back, once too slowly.
            v.In("chest-isle-ash");
            (_, List<(int X, int Y)> way, (int X, int Y) bank) = StepStoneTests.WayOver(s);
            v.Stand(bank.X, bank.Y);
            film.Scene("09-chest-isle-ash");
            h.For(1.0);
            h.Follow(way);
            h.For(Sites.BearsFor + Sites.UpAfter + 0.4);
            h.Follow([.. Enumerable.Reverse(way).Skip(1).Take(2)]);
            h.For(2.4);
        }
        if (v.Rolls("20"))
        {
            // The great bell (decision 0234): its rope, its note, and what answers.
            v.In("great-bell");
            h.Player.Health = h.Player.MaxHealth;
            Laid bell = SiteLookTests.In(s.Generation.Plan!, "great-bell");
            (int bx, int by) = (bell.X + BellPlan.BellX, bell.Y + BellPlan.BellY);
            v.Stand(bx - 3.4, by + 3.2);
            film.Scene("20-great-bell");
            h.For(0.7);
            h.WalkTo(bx + 0.5, by + 1.6);
            h.Until(() => s.Wild.Chosen.Thing == WildThing.Site, 0.5);
            h.For(0.4).Tap(Keys.E).For(7.5);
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
