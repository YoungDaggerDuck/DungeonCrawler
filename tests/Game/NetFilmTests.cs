// Insects and small animals, a net, glass and Linnea, filmed in the real window (decision 0270), a scene each, played with keys and the pointer: build/shots/nets/film/<scene>/. A film to send is made with SANDBOX_FILM=1, then tools/film.sh build/shots/nets/film nets.mp4. SANDBOX_SCENES=58,62 makes those alone.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class NetFilmTests
{
    const int TS = World.TS;
    static readonly string only = Environment.GetEnvironmentVariable("SANDBOX_SCENES") ?? "";
    static bool Wanted(params string[] scenes) => only.Length == 0 || scenes.Any(scene => only.Split(',').Contains(scene[..2]));
    static ushort Item(string name) => Items.Named(name)!.Id;

    [GpuTest]
    public static void ADayWithANet(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        using var film = new Film(renderer, session, false, ["nets", "film"]);
        var stage = new FightStage(film, session);
        Hands h = film.Hands;
        h.Player.Bag.Put(0, new ItemStack(Items.Net, 1));
        h.Player.Bag.Put(1, new ItemStack(Items.Torch, 9));
        for (int k = 2; k < 10; k++) h.Player.Bag.Put(k, ItemStack.Empty);

        double Far(Mob mob) => Math.Sqrt((mob.Body.X - h.Player.Body.X) * (mob.Body.X - h.Player.Body.X) + (mob.Body.Y - h.Player.Body.Y) * (mob.Body.Y - h.Player.Body.Y)) / TS;
        int Caught() => Enumerable.Range(0, Netted.Count).Sum(k => session.Nets.Caught(k));
        void Stop() { foreach (Keys key in new[] { Keys.W, Keys.A, Keys.S, Keys.D }) h.Up(key); }

        // After one and then the next, as somebody does who has just been given a net: to it, and then a swing.
        void Nets_(double atMost, int many, Func<Mob, bool>? which = null)
        {
            int had = Caught();
            for (double t = 0; t < atMost && Caught() - had < many; t += 1 / 60.0)
            {
                Mob? near = session.Mobs.All.Where(m => Nets.Holds(m) && (which == null || which(m))).OrderBy(Far).FirstOrDefault();
                if (near == null) break;
                h.PointAt(near.Body.X / TS, near.Body.Y / TS - 0.2);
                if (Far(near) < 1.7)
                {
                    Stop();
                    h.Button().For(0.1).Button(false).For(0.55);
                    t += 0.65;
                }
                else h.WalkTowards(near.Body.X / TS, near.Body.Y / TS);
            }
            Stop();
            h.RestPointer();
        }

        // Somewhere with the most of something within sight: where it is.
        (int X, int Y) Most(int reach, Func<int, int, bool> counts, int wide = 9, int high = 5)
        {
            (int px, int py) = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
            (int Most, int X, int Y) best = (-1, px, py);
            for (int y = py - reach; y <= py + reach; y++)
                for (int x = px - reach; x <= px + reach; x++)
                {
                    if (!h.World.IsOpen(x, y)) continue;
                    int n = 0;
                    for (int j = -high; j <= high; j++)
                        for (int i = -wide; i <= wide; i++) if (counts(x + i, y + j)) n++;
                    if (n > best.Most) best = (n, x, y);
                }
            return (best.X, best.Y);
        }
        ushort Ground(int x, int y) => h.World.GetTile(TileLayer.Ground, x, y);
        ushort Stands(int x, int y) => h.World.GetTile(TileLayer.Object, x, y);

        if (Wanted("58", "59", "60"))
        {
            film.Cut();
            h.Say("/go start").For(1).Say("/go meadow").For(11);
            (int mx, int my) = Most(24, (x, y) => Tiles.FlowerKinds.Contains(Stands(x, y)));
            (int dx, int dy) = Most(24, (x, y) => Ground(x, y) == Tiles.PoolWater);
            if (Wanted("58"))
            {
                // From flower to flower.
                film.Cut();
                stage.Alone();
                h.Player.StandAt((mx - 2.5) * TS, (my + 0.5) * TS);
                h.Tap(Keys.D1).RestPointer();
                foreach ((ushort kind, double x, double y) in new[] { (Creatures.Butterfly, -1.0, -1.0), (Creatures.ButterflyBlue, 1, 1), (Creatures.Butterfly, 3, -2), (Creatures.ButterflyBlue, 4, 2), (Creatures.Ladybird, 0, 2), (Creatures.Ladybird, 2, 0), (Creatures.ButterflyRose, -3, 2) })
                    session.Mobs.Spawn(kind, (mx + x + 0.5) * TS, (my + y + 0.5) * TS);
                h.For(8);
                film.Scene("58-butterflies");
                h.For(5);
                Nets_(16, 4);
                h.For(1.2);
            }
            if (Wanted("59"))
            {
                // A grasshopper leaps, and a hedgehog is a ball.
                film.Cut();
                stage.Alone();
                h.Player.StandAt((mx - 4.5) * TS, (my + 2.5) * TS);
                h.Tap(Keys.D1).RestPointer();
                session.Mobs.Spawn(Creatures.Grasshopper, (mx - 0.5) * TS, (my + 2.2) * TS);
                session.Mobs.Spawn(Creatures.GrasshopperGold, (mx + 5.5) * TS, (my + 0.5) * TS);
                session.Mobs.Spawn(Creatures.Hedgehog, (mx + 2.5) * TS, (my + 4.2) * TS);
                h.For(1);
                film.Scene("59-grasshopper-and-hedgehog");
                h.For(1.6);
                Mob hog = session.Mobs.All.First(m => m.Kind.Id == Creatures.Hedgehog);
                for (int k = 0; k < 60 * 8 && Far(hog) > 1.1; k++) h.WalkTowards(hog.Body.X / TS - 0.9, hog.Body.Y / TS);
                Stop();
                h.For(1.8);
                Nets_(14, 2, m => m.Kind.Id != Creatures.Hedgehog);
                h.For(1.2);
            }
            if (Wanted("60"))
            {
                // The pool: a duck and her row, and the two that are never in one place. (Not every meadow has one: the nearest that has.)
                film.Cut();
                Plan plan = session.Generation.Plan!;
                int meadow = plan.Structures.IndexOf("meadow");
                foreach (Laid laid in plan.PlacedIn(-420, -420, 420, 420).Where(l => l.Kind == meadow).OrderBy(l => Math.Abs(l.X) + Math.Abs(l.Y)).ToList())
                {
                    if (Enumerable.Range(-9, 19).Sum(j => Enumerable.Range(-11, 23).Count(i => Ground(dx + i, dy + j) == Tiles.PoolWater)) > 40) break;
                    h.Say($"/go {laid.X + laid.Width / 2} {laid.Y + laid.Height / 2}").For(4);
                    (dx, dy) = Most(24, (x, y) => Ground(x, y) == Tiles.PoolWater);
                }
                stage.Alone();
                h.Player.StandAt((dx + 0.5) * TS, (dy + 0.5) * TS);
                h.Player.Bag.Put(2, new ItemStack(Item("cheese"), 3));
                h.Tap(Keys.D1).RestPointer();
                (int wx, int wy) = Enumerable.Range(-9, 19).SelectMany(j => Enumerable.Range(-11, 23).Select(i => (X: dx + i, Y: dy + j))).Where(t => Ground(t.X, t.Y) == Tiles.PoolWater)
                    .OrderByDescending(t => Enumerable.Range(-2, 5).Sum(j => Enumerable.Range(-3, 7).Count(i => Ground(t.X + i, t.Y + j) == Tiles.PoolWater))).First();
                foreach ((ushort kind, double x, double y) in new[] { (Creatures.Duck, 0.0, 0.0), (Creatures.Duckling, 1.2, 0.4), (Creatures.Duckling, 1.8, 0.6), (Creatures.Duckling, 2.4, 0.2), (Creatures.Drake, -1.5, -0.8), (Creatures.Dragonfly, -1, 1), (Creatures.Dragonfly, 2, -1), (Creatures.PondSkater, 1, 1.4), (Creatures.PondSkater, -2, 0.6) })
                    if (Ground(Num.FloorToInt(wx + x + 0.5), Num.FloorToInt(wy + y + 0.5)) == Tiles.PoolWater) session.Mobs.Spawn(kind, (wx + x + 0.5) * TS, (wy + y + 0.5) * TS);
                h.For(4);
                film.Scene("60-on-the-pool");
                h.For(7);
                // Whoever holds cheese has them at the bank.
                h.Tap(Keys.D3).For(7);
                h.Tap(Keys.D1).For(0.4);
                Nets_(7, 1, m => Creatures.IsDragonfly(m.Kind.Id) && Far(m) < 6);
                h.For(1);
            }
        }
        if (Wanted("61", "62"))
        {
            stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.None);
            if (Wanted("61"))
            {
                // Nothing in the dark; a torch is set down, and they come to it.
                stage.Stand(-2.5, 0.5);
                for (int y = -9; y <= 9; y++)
                    for (int x = -14; x <= 14; x++)
                        if (Stands(stage.X + x, stage.Y + y) is Tiles.Torch or Tiles.Glowcap) h.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.None);
                foreach ((double x, double y) in new[] { (7.5, -3.0), (8.0, 2.5), (-8.5, 3.0), (6.0, 4.0), (-7.5, -3.5) }) stage.Bring(Creatures.LampMoth, x, y);
                h.Tap(Keys.D2);
                film.Scene("61-a-torch-and-its-moths");
                h.For(1.2).PointAt(stage.X - 0.5, stage.Y + 0.5).Click().RestPointer().For(8);
                h.Tap(Keys.D1).For(0.3);
                Nets_(8, 2);
                h.For(1);
            }
            if (Wanted("62"))
            {
                stage.Stand(-1.5, 1.0);
                for (int y = -9; y <= 9; y++)
                    for (int x = -14; x <= 14; x++)
                        if (Stands(stage.X + x, stage.Y + y) is Tiles.Torch) h.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.None);
                foreach ((int x, int y) in new[] { (-3, -2), (1, 2), (3, -3), (5, 1), (-1, 3), (7, -1) }) h.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, x % 2 == 0 ? Tiles.Glowcap : Tiles.Named("fern")!.Id);
                for (int k = 0; k < 12; k++) stage.Bring(Creatures.Firefly, -5 + k % 4 * 2.5, -2.4 + k / 4 * 2.0);
                stage.Bring(Creatures.Glowworm, 2.5, -0.5);
                film.Scene("62-fireflies");
                h.Tap(Keys.D1).For(6);
                Nets_(8, 3);
                h.For(1.4);
            }
        }
        if (Wanted("63"))
        {
            film.Cut();
            // (A beach with nobody on it: where /go strand leads goblins have come ashore. So the emptiest of some that lie out from the middle of the island.)
            Plan land = session.Generation.Plan!;
            int strand = session.Rules.IndexOf("strand");
            (int Least, int X, int Y) calm = (int.MaxValue, 0, 0);
            foreach ((double wx, double wy) in new[] { (-0.7, 0.7), (-1.0, 0.1), (0.1, 1.0), (0.7, 0.7), (1.0, -0.1), (-0.7, -0.7) })
            {
                int out_ = 400;
                while (out_ < 1400 && !(land.Map.At((int)(wx * out_), (int)(wy * out_)).Biome == strand && land.Map.Island!.Beach((int)(wx * out_), (int)(wy * out_)) >= 5)) out_++;
                if (out_ >= 1400) continue;
                h.Say($"/go {(int)(wx * out_)} {(int)(wy * out_)}").For(1);
                stage.Alone();
                (int bx, int by) = Most(14, (x, y) => Ground(x, y) == Tiles.ShoreSand && !h.World.IsWall(x, y));
                int things = Enumerable.Range(-6, 13).Sum(j => Enumerable.Range(-11, 23).Count(i => Stands(bx + i, by + j) != Tiles.None && Tiles.Of(Stands(bx + i, by + j)).Blocks));
                if (things < calm.Least) calm = (things, bx, by);
            }
            (int sx, int sy) = (calm.X, calm.Y);
            h.Say($"/go {sx} {sy}").For(10);
            stage.Alone();
            h.Player.StandAt((sx - 2.5) * TS, (sy + 0.5) * TS);
            foreach ((ushort kind, double x, double y) in new[] { (Creatures.HermitCrab, -1.0, -1.4), (Creatures.HermitCrabCup, 0.6, 0.8), (Creatures.HermitCrabSkull, 2.6, -0.8), (Creatures.HermitCrabHelmet, 4.2, 1.0) }) session.Mobs.Spawn(kind, (sx + x) * TS, (sy + y) * TS);
            h.Tap(Keys.D1).RestPointer().For(1);
            film.Scene("63-crabs-who-found-a-house");
            h.For(5);
            Nets_(8, 1, m => m.Kind.Id == Creatures.HermitCrabCup);
            h.For(1);
        }
        if (Wanted("64"))
        {
            // At home: glass, and who lives under it.
            stage.Hollow("/go start", Tiles.EarthGround, Tiles.EarthWall, Tiles.None);
            stage.Stand(-1.5, 1.6);
            for (int y = -6; y <= 6; y++)
                for (int x = -9; x <= 9; x++)
                    if (!h.World.IsWall(stage.X + x, stage.Y + y)) h.World.SetTile(TileLayer.Floor, stage.X + x, stage.Y + y, Tiles.Named("oak-floor")!.Id);
            (string Who, int X)[] lives = [("butterfly-moon", -4), ("newt", -3), ("ladybird-gold", -2), ("dragonfly", -1), ("hermit-crab-cup", 0)];
            foreach ((string who, int x) in lives) h.World.SetTile(TileLayer.Object, stage.X + x, stage.Y - 2, Tiles.GlassDome, (byte)(Netted.PageOf(who) + 1));
            h.World.SetTile(TileLayer.Object, stage.X + 3, stage.Y - 2, Tiles.FireflyLamp);
            h.Player.Bag.Put(3, new ItemStack(Items.GlassDome, 1));
            h.Player.Bag.Put(4, new ItemStack(Item("caught-firefly"), 3));
            h.Player.Bag.Put(5, new ItemStack(Item("caught-butterfly-blue"), 1));
            film.Scene("64-under-glass");
            h.For(3);
            h.Tap(Keys.D4).For(0.3);
            h.PointAt(stage.X + 0.6, stage.Y + 0.4).Click().For(0.9);
            h.Tap(Keys.D5).For(0.3);
            h.Click().For(2.6);
            h.Tap(Keys.D6).For(0.3);
            h.PointAt(stage.X - 3.2, stage.Y + 0.6).Click().RestPointer().For(3.4);
        }
        if (Wanted("65", "66"))
        {
            film.Cut();
            TavernState st = TavernViewTests.Come(h);
            Tavern tavern = session.Tavern;
            h.RestPointer().For(8);
            for (int k = 2; k < 10; k++) h.Player.Bag.Put(k, ItemStack.Empty);
            void Has(params string[] them)
            {
                foreach (string who in them) session.Nets.Catches(h.Player, session.Mobs.Spawn(Creatures.Named(who)!.Id, h.Player.Body.X, h.Player.Body.Y));
            }
            Has("ladybird");
            h.Player.Bag.Put(6, new ItemStack(Items.Coin, 40));
            TavernViewTests.Turn(session, 16.2);
            st.People.Clear();
            h.For(26);
            for (int k = 0; k < 60 * 60 && tavern.Find(Folk.Linnea) is not { There: true }; k++) h.Frame();
            Guest her = tavern.Find(Folk.Linnea)!;
            // Beside her, where there is room.
            (double ox, double oy) = new[] { (22.0, -8.0), (-22, -8), (24, 6), (-24, 6), (0, -18), (0, 20) }.OrderBy(o =>
                (h.World.IsOpen(Num.FloorToInt((st.X * TS + her.X + o.Item1) / TS), Num.FloorToInt((st.Y * TS + her.Y + o.Item2) / TS)) ? 0 : 1000) - Math.Min(40, st.People.Where(g => g != her).Min(g => Math.Abs(g.X - her.X - o.Item1) + Math.Abs(g.Y - her.Y - o.Item2)))).First();
            h.Player.StandAt(st.X * TS + her.X + ox, st.Y * TS + her.Y + oy);
            h.For(1);
            if (Wanted("65"))
            {
                film.Scene("65-linnea");
                h.For(2.5);
                Check.That(tavern.Pointed(st.X * TS + her.X, st.Y * TS + her.Y - 14) is { Thing: TavernThing.Person } use && tavern.Use(use), "She can be talked to.");
                h.For(3.4);
                // What was caught: one, and then some more, and then some more.
                foreach (string[] more in new string[][] { [], ["butterfly", "butterfly-blue", "dragonfly"], ["lamp-moth", "firefly", "hermit-crab-cup", "grasshopper"] })
                {
                    Has(more);
                    h.For(0.3);
                    int shows = tavern.Choices.ToList().FindIndex(static c => c.Answer == TavernAnswer.Shows);
                    if (shows >= 0) h.ClickAt(h.Layout.TalkChoices[shows]).RestPointer().For(4.4);
                }
                tavern.Part();
                h.For(4);
            }
            if (Wanted("66"))
            {
                film.Cut();
                h.Tap(Keys.M).For(0.6);
                film.Scene("66-the-page");
                h.ClickAt(h.Layout.BookTabs[h.Interface.Slot((int)BookPage.Netted)]).For(1.2);
                foreach (int page in new[] { 0, 3, 5, 9, 27, 24 })
                {
                    Rect at = h.Layout.FishCells[page];
                    h.PointAtScreen(at.CenterX, at.CenterY).For(1.9);
                }
                h.Tap(Keys.M);
            }
        }
        film.Cut();
    }
}
