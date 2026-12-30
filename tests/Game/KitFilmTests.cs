// The useful things out of the lands' chests as they are seen when they are used (decision 0236): a short scene each, in a room of the moss's own rock near home (build/shots/kit/film/). SANDBOX_SCENES=1,3 for some of them, SANDBOX_FILM=1 for thirty pictures a second and their sound.

using Engine.Graphics;
using Engine.Input;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class KitFilmTests
{
    const int TS = World.TS;

    static bool Rolls(string scene) => Environment.GetEnvironmentVariable("SANDBOX_SCENES") is not { } only || only.Split(',').Any(b => scene == b || scene.StartsWith(b + "-", StringComparison.Ordinal));

    [GpuTest]
    public static void EachAsItIsUsed(Renderer2D renderer)
    {
        GameSession s = NewGame.Start(3);
        s.Spawning.Quiet = true;
        using var film = new Film(renderer, s, false, ["kit", "film"]);
        Hands h = film.Hands;
        Keys[] walking = [Keys.W, Keys.A, Keys.S, Keys.D];
        (int X, int Y) = (-24, 6);

        // A room of the moss: loam, a wall of mossy rock round it, and what the letters say (each a tile of the middle).
        void Room(params string[] rows)
        {
            // (Each a way off the last, so that nothing of that is seen: its water, its soot.)
            do X += 64;
            while (s.Generation.Plan!.PlacedIn(X - 30, Y - 20, X + 30, Y + 20).Any());
            s.Generation.EnsureAround(X * TS, Y * TS);
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
            for (int y = -12; y <= 12; y++)
                for (int x = -20; x <= 20; x++)
                {
                    int row = y + rows.Length / 2, col = x + rows[0].Length / 2;
                    char c = row < 0 || row >= rows.Length || col < 0 || col >= rows[row].Length ? '#' : rows[row][col];
                    foreach (TileLayer layer in (TileLayer[])[TileLayer.Object, TileLayer.Floor, TileLayer.Wall]) s.World.SetTile(layer, X + x, Y + y, Tiles.None);
                    s.World.SetTile(TileLayer.Ground, X + x, Y + y, c switch { ' ' => Tiles.None, '~' or 'B' => Tiles.StillWater, _ => Tiles.Loam });
                    if (c is '#' or 'C' or 'I' or 'c') s.World.SetTile(TileLayer.Wall, X + x, Y + y, c switch { 'C' => Tiles.Named("mossrock-copper-wall")!.Id, 'c' => Tiles.Named("deeprock-ruby-wall")!.Id, 'I' => Tiles.Named("slate-iron-wall")!.Id, _ => Tiles.MossrockWall });
                    ushort thing = c switch { 'g' => Tiles.Glowcap, 't' => Tiles.Torch, 'f' => Tiles.Fern, 'B' => Tiles.GlowBerry, _ => Tiles.None };
                    if (thing != Tiles.None) s.World.SetTile(TileLayer.Object, X + x, Y + y, thing);
                }
        }
        void Stand(double x, double y) => s.Player.StandAt((X + x) * TS, (Y + y) * TS);
        void Has(ushort item, int count = 1) => s.Player.Bag.Put(5, new ItemStack(item, count));
        Mob Comes(ushort kind, double x, double y) => s.Mobs.Spawn(kind, (X + x) * TS, (Y + y) * TS);
        ushort slime = Creatures.Named("moss-slime")?.Id ?? Creatures.Mossback;
        // Fights with what is in the hand from where they stand, pointing at whatever is nearest, for so long or until there is nobody.
        void Shoots(double seconds, double pause = 0, bool backs = true)
        {
            double rest = 0;
            for (double t = 0; t < seconds && s.Mobs.All.Any(m => m.Alive); t += 1 / 60.0)
            {
                Mob? near = s.Mobs.All.Where(m => m.Alive).MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y));
                if (near == null) break;
                double dx = s.Player.Body.X - near.Body.X, dy = s.Player.Body.Y - near.Body.Y, off = Math.Sqrt(dx * dx + dy * dy) / TS;
                h.PointAt(near.Body.X / TS, near.Body.Y / TS);
                rest -= 1 / 60.0;
                h.Button(rest <= 0);
                if (rest <= -0.05) rest = pause;
                h.Up(walking);
                if (backs && off < 3) h.Down(dx > 0 ? Keys.D : Keys.A);
                h.Frame();
                s.Player.Health = Math.Max(s.Player.Health, 60);
            }
            h.Button(false).Up(walking);
        }
        // And with what one strikes with: up to whoever is nearest, and at them.
        void Strikes(double seconds)
        {
            for (double t = 0; t < seconds && s.Mobs.All.Any(m => m.Alive); t += 1 / 60.0)
            {
                Mob near = s.Mobs.All.Where(m => m.Alive).MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y))!;
                double dx = near.Body.X - s.Player.Body.X, dy = near.Body.Y - s.Player.Body.Y, off = Math.Sqrt(dx * dx + dy * dy) / TS;
                h.PointAt(near.Body.X / TS, near.Body.Y / TS).Up(walking).Button(off < 2.1 && t % 0.35 < 0.3);
                if (off > 1.3 && Math.Abs(dx) > 8) h.Down(dx > 0 ? Keys.D : Keys.A);
                if (off > 1.3 && Math.Abs(dy) > 8) h.Down(dy > 0 ? Keys.S : Keys.W);
                h.Frame();
                s.Player.Health = Math.Max(s.Player.Health, 60);
            }
            h.Button(false).Up(walking);
        }
        string[] hall =
        [
            "##############################",
            "##g.....t.........t......g..##",
            "##..........................##",
            "##....f...............t.....##",
            "##..t..................f....##",
            "##...........t..............##",
            "##..........................##",
            "##...g..............t.......##",
            "##..........................##",
            "##.......t............g.....##",
            "##..f............t..........##",
            "##.........g............t...##",
            "##############################",
        ];
        s.Player.Bag.Put(4, new ItemStack(Items.StoneSword, 1));

        if (Rolls("1"))
        {
            // The throwing stick: out, through them, and back.
            Room(hall);
            Has(Items.ThrowingStick);
            Stand(-6, 0.5);
            for (int k = 0; k < 3; k++) Comes(slime, 3 + 1.6 * k, -1.5 + 1.8 * k);
            h.Hold(Items.ThrowingStick).PointAt(X + 3, Y).For(0.6);
            film.Scene("1-throwing-stick");
            Shoots(9);
            h.For(0.8);
            film.Cut();
        }
        if (Rolls("2"))
        {
            Room(hall);
            Has(Items.Slingshot);
            s.Player.Bag.Put(20, new ItemStack(Items.Stone, 60));
            Stand(-6, 0.5);
            Comes(slime, 3, -2);
            Comes(slime, 5, 2);
            h.Hold(Items.Slingshot).PointAt(X + 3, Y).For(0.6);
            film.Scene("2-slingshot");
            Shoots(6);
            h.For(0.5);
            film.Cut();
        }
        if (Rolls("3"))
        {
            Room(hall);
            Has(Items.ThrowingKnife, 12);
            Stand(-6, 0.5);
            for (int k = 0; k < 3; k++) Comes(slime, 2 + 1.4 * k, -1.6 + 1.6 * k);
            h.Hold(Items.ThrowingKnife).PointAt(X + 3, Y).For(0.6);
            film.Scene("3-throwing-knives");
            Shoots(5, backs: false);
            h.For(0.4);
            // And they are picked up again.
            foreach (Drop drop in s.Drops.All.Where(d => d.Item == Items.ThrowingKnife).OrderBy(d => d.Body.X).ToArray())
                if (s.Drops.All.Contains(drop)) h.WalkTo(drop.Body.X / TS, drop.Body.Y / TS, 2.2);
            h.For(0.5);
            film.Cut();
        }
        if (Rolls("4"))
        {
            Room(hall);
            Has(Items.LeafWand);
            Stand(-6, 0.5);
            ushort[] foes = [Creatures.Cinderback, Creatures.PetalSlime, Creatures.RavenThief, Creatures.Stoneback, Creatures.PetalSlime];
            for (int k = 0; k < 5; k++) Comes(foes[k], 0 + 1.9 * k, -2.5 + k % 3 * 2.2);
            h.Hold(Items.LeafWand).PointAt(X + 3, Y).For(0.6);
            film.Scene("4-leaf-wand");
            Shoots(7);
            h.For(0.6);
            film.Cut();
            // And everybody shows that they are struck, whatever strikes them.
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
            s.Player.Bag.Put(4, new ItemStack(Items.Named("iron-sword")!.Id, 1));
            Stand(-5, 0.5);
            for (int k = 0; k < 4; k++) Comes(((ushort[])[slime, Creatures.RavenThief, Creatures.Mossback, Creatures.PetalSlime])[k], -1 + 1.9 * k, -1.5 + k % 2 * 2.6);
            h.Hold(Items.Named("iron-sword")!.Id).PointAt(X, Y).For(0.5);
            film.Scene("4b-sword");
            Strikes(6);
            h.For(0.5);
            film.Cut();
        }
        if (Rolls("5"))
        {
            // The wren: called, and then it does the work.
            Room(hall);
            s.Player.Bag.Put(4, new ItemStack(Items.StoneSword, 1));
            Has(Items.WrenStaff);
            Stand(-4, 0.5);
            s.Player.Glow = GlowStore.Most;
            h.Hold(Items.WrenStaff).PointAt(X, Y).For(0.6);
            film.Scene("5-wren-staff");
            h.For(0.3).Click();
            h.For(2.4);
            Comes(Creatures.Mossback, 1.5, -1.0);
            Comes(slime, 1.5, 2.2);
            h.Hold(Items.StoneSword);
            for (double t = 0; t < 9; t += 1 / 60.0)
            {
                h.PointAt(X + 2, Y);
                h.Frame();
                s.Player.Health = Math.Max(s.Player.Health, 60);
            }
            film.Cut();
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
        }
        if (Rolls("6"))
        {
            // Bombs: a way through the rock, and one that sets off the others.
            Room(
                "##############################",
                "##g...........######......g.##",
                "##........t...######...t....##",
                "##....f.......######........##",
                "##............#C##c#........##",
                "##..t.........######........##",
                "##............##C###.....t..##",
                "##...g........######........##",
                "##.........t..######........##",
                "##............######..g.....##",
                "##..f.........######...t....##",
                "##......t..g..######........##",
                "##############################");
            Has(Items.Bomb, 6);
            Stand(-6.5, 0.5);
            h.Hold(Items.Bomb).PointAt(X - 1.6, Y + 0.5).For(0.6);
            film.Scene("6-bomb");
            h.For(0.3).Click();
            h.For(2.9);
            h.PointAt(X + 0.4, Y + 0.5).For(0.2);
            h.Click();
            h.For(3.0);
            h.PointAt(X + 1.0, Y - 0.6).For(0.2);
            h.Click();
            h.For(0.55);
            h.PointAt(X + 1.5, Y + 1.4);
            h.Click();
            h.For(3.4);
            h.WalkTo(X + 5.5, Y + 0.6, 6);
            h.For(0.6);
            film.Cut();
        }
        if (Rolls("7"))
        {
            // A jar of fire among them.
            Room(hall);
            Has(Items.FireJar, 5);
            Stand(-6, 0.5);
            Comes(Creatures.Mossback, 2, -0.5);
            Comes(slime, 3.4, 1.4);
            Comes(slime, 1.4, 1.6);
            h.Hold(Items.FireJar).PointAt(X + 1, Y + 0.7).For(0.5);
            film.Scene("7-fire-jar");
            h.For(0.2).Click();
            Shoots(6.5, pause: 2.4);
            h.For(1.2);
            film.Cut();
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
        }
        if (Rolls("8"))
        {
            // The straw man, who takes it all.
            Room(hall);
            Has(Items.StrawMan, 2);
            Stand(-5, 1);
            h.Hold(Items.StrawMan).PointAt(X - 2.8, Y + 0.6).For(0.6);
            film.Scene("8-straw-man");
            h.For(0.3).Click();
            h.For(0.7);
            Comes(Creatures.Mossback, 6, -2.5);
            Comes(Creatures.Mossback, 6, 2.5);
            Comes(slime, 6, 0.5);
            h.WalkTo(X - 8.5, Y + 1.2, 3);
            h.PointAt(X - 2, Y + 0.6).For(9.5);
            film.Cut();
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
        }
        if (Rolls("9"))
        {
            // Berries into the dark, on the floor and on water.
            Room(
                "##############################",
                "##........######............##",
                "##........######............##",
                "##........######...~~~~~~...##",
                "##................~~~~~~~~..##",
                "##...............~~~~~~~~~..##",
                "##...............~~~~~~~~~..##",
                "##................~~~~~~~~..##",
                "##.................~~~~~~...##",
                "##..........................##",
                "##..........................##",
                "##..........................##",
                "##############################");
            Has(Items.GlowBerry, 12);
            Stand(-8, 0.5);
            h.For(1);
            h.Hold(Items.GlowBerry).PointAt(X - 3, Y + 1).For(0.4);
            film.Scene("9-glow-berries");
            foreach ((double x, double y) in ((double, double)[])[(-4.5, -1.2), (-3.4, 3.4), (0.4, 1.6)])
            {
                h.PointAt(X + x, Y + y).For(0.2);
                h.Click();
                h.For(0.5);
            }
            h.WalkTo(X - 1, Y + 1.6, 5);
            foreach ((double x, double y) in ((double, double)[])[(4.2, -1.0), (6.2, 0.6), (3.8, 1.4), (7.6, 4.2)])
            {
                h.PointAt(X + x, Y + y).For(0.2);
                h.Click();
                h.For(0.5);
            }
            h.For(1.6);
            film.Cut();
        }
        if (Rolls("10"))
        {
            // The bridge, over water, and over nothing.
            Room(
                "##############################",
                "##......t..~~~~~~...   .t...##",
                "##g.......~~~B~~~~..   ..g..##",
                "##........~~~~~~~~..   .....##",
                "##........~~~~~~~~...  .....##",
                "##........~~~~~~~~...  .....##",
                "##........~~~~~~~~...  .....##",
                "##....f..~~~~~~~~~..   .....##",
                "##.......~~~~~~~~..t   .....##",
                "##....t..~~~~~B~~...   ..t..##",
                "##g......~~~~~~~~...   .g...##",
                "##........~~~~~~....   .....##",
                "##############################");
            Has(Items.RollBridge, 3);
            Stand(-9, 0.5);
            h.For(1);
            h.Hold(Items.RollBridge).PointAt(X - 1, Y + 0.5).For(0.4);
            film.Scene("10-roll-out-bridge");
            h.WalkTo(X - 5.5, Y + 0.5, 4);
            h.PointAt(X - 1, Y + 0.5).For(0.3);
            h.Click();
            h.For(1.3);
            h.WalkTo(X + 4.5, Y + 0.5, 6);
            h.PointAt(X + 9, Y + 0.5).For(0.2);
            h.WalkTo(X + 5.5, Y + 0.5, 2);
            h.Click();
            h.For(0.9);
            h.WalkTo(X + 10.5, Y + 0.6, 5);
            h.For(0.8);
            film.Cut();
        }
        if (Rolls("12"))
        {
            // What is drunk: ore through the rock; over the water; stone; rage.
            Room(
                "##############################",
                "##..........###Ic###########C#",
                "##g.........####c#####C#####I#",
                "##..........##########CC######",
                "##........t.~~~B~~~~~~~..g..##",
                "##...f.....~~~~~~~~~~~~.....##",
                "##.........~~~~~~~~~~~~.....##",
                "##.........~~~~~~~~~~~~.....##",
                "##......t...~~~~~~B~~~~..t..##",
                "##..........#######c####....##",
                "##g.........##C####cc####.g.##",
                "##..........##CC##########..##",
                "##############################");
            Has(Items.OreSightDraught, 1);
            s.Player.Bag.Put(6, new ItemStack(Items.WaterDraught, 1));
            Stand(-7, 0.5);
            h.For(1);
            h.Hold(Items.OreSightDraught).PointAt(X - 4, Y + 0.5).For(0.4);
            film.Scene("12-ore-sight-and-water-walking");
            h.For(0.2).Click();
            h.For(2.6);
            h.Hold(Items.WaterDraught).For(0.2).Click();
            h.For(1.0);
            h.RestPointer();
            for (int k = 0; k < 600 && s.Player.Body.X / TS < X + 9.5; k++) h.WalkTowards(X + 12, Y + 0.6);
            h.Up(walking).For(1.0);
            film.Cut();

            Room(hall);
            Has(Items.StoneskinDraught, 1);
            s.Player.Bag.Put(6, new ItemStack(Items.BerserkHorn, 1));
            Stand(-3, 0.5);
            h.For(0.6);
            h.Hold(Items.StoneskinDraught).PointAt(X, Y + 0.5).For(0.4);
            film.Scene("12-stoneskin-and-rage");
            h.For(0.2).Click();
            h.For(1.4);
            h.Hold(Items.BerserkHorn).For(0.2).Click();
            h.For(1.3);
            Comes(Creatures.Mossback, 4, -1.5);
            Comes(Creatures.Mossback, 4, 2.0);
            h.Hold(Items.StoneSword);
            for (double t = 0; t < 7 && s.Mobs.All.Any(m => m.Alive); t += 1 / 60.0)
            {
                Mob? near = s.Mobs.All.Where(m => m.Alive).MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y));
                if (near == null) break;
                double off = Math.Sqrt(Math.Pow(near.Body.X - s.Player.Body.X, 2) + Math.Pow(near.Body.Y - s.Player.Body.Y, 2)) / TS;
                h.PointAt(near.Body.X / TS, near.Body.Y / TS).Button(off < 2.1);
                h.Frame();
            }
            h.Button(false).For(0.8);
            film.Cut();
        }
        if (Rolls("11"))
        {
            // The torn map: out in the lands, a cross on the map, and what lies under it.
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
            s.Player.StandAt(s.Player.Wake.X, s.Player.Wake.Y);
            Has(Items.TornMap, 1);
            h.For(1.6);
            h.Hold(Items.TornMap).RestPointer().For(0.4);
            film.Scene("11-torn-map");
            h.For(0.2).Click();
            h.For(1.8);
            h.Tap(Keys.M).For(2.6);
            h.Tap(Keys.M).For(0.4);
            film.Cut();
            BuriedAt at = s.Kit.Buried[0];
            s.Generation.EnsureAround((at.X + 0.5) * TS, (at.Y + 0.5) * TS);
            s.Player.StandAt((at.X + 0.5) * TS, (at.Y + 0.5) * TS);
            h.Until(() => s.Kit.Buried[0].Marked, 3);
            (int cx, int cy) = (s.Kit.Buried[0].X, s.Kit.Buried[0].Y);
            (int X, int Y)? from = null;
            for (int d = 5; d >= 1 && from == null; d--)
                foreach ((int dx, int dy) in ((int, int)[])[(-d, 0), (d, 0), (0, d)])
                    if (from == null && Hands.WayTo(s.World, (cx + dx, cy + dy), (wx, wy) => (wx, wy) == (cx, cy + 1), 12) != null) from = (cx + dx, cy + dy);
            // (Somebody has set torches down there, so that one sees what is dug up.)
            List<(int X, int Y)> lit = [];
            for (int d = 3; d <= 9; d++)
                for (int y = cy - d; y <= cy + d; y++)
                    for (int x = cx - d; x <= cx + d; x++)
                        if (Math.Max(Math.Abs(x - cx), Math.Abs(y - cy)) == d && s.World.IsOpen(x, y) && s.World.GetTile(TileLayer.Object, x, y) == Tiles.None && lit.All(t => Math.Abs(t.X - x) + Math.Abs(t.Y - y) >= 5))
                        {
                            s.World.SetTile(TileLayer.Object, x, y, Tiles.Torch);
                            lit.Add((x, y));
                        }
            s.Player.StandAt((from!.Value.X + 0.5) * TS, (from.Value.Y + 0.5) * TS);
            h.For(1.2);
            h.Hold(Items.WoodPick);
            film.Scene("11-torn-map-digs");
            h.WalkTo(cx + 0.5, cy + 1.5, 5);
            h.PointAtTile(cx, cy).Button();
            h.Until(() => s.Kit.Buried.Count == 0, 5);
            h.Button(false).For(1.2);
            h.WalkTo(cx + 0.9, cy + 1.6, 2);
            h.Tap(Keys.E).For(2.4);
            film.Cut();
        }
    }
}
