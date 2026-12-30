// The swords there is only one of, each in a fight (decision 0238): a short scene for each, in the window (build/shots/relics/film/). SANDBOX_SCENES=01,05 makes those alone; SANDBOX_FILM=1 makes a film to send.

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

public static class RelicFilmTests
{
    const int TS = World.TS;

    static bool Rolls(string scene) => Environment.GetEnvironmentVariable("SANDBOX_SCENES") is not { } only || only.Split(',').Any(b => scene == b || scene.StartsWith(b + "-", StringComparison.Ordinal));

    [GpuTest]
    public static void EachInAFight(Renderer2D renderer)
    {
        GameSession s = NewGame.Start(3);
        s.Spawning.Quiet = true;
        using var film = new Film(renderer, s, false, ["relics", "film"]);
        Hands h = film.Hands;
        Keys[] walking = [Keys.W, Keys.A, Keys.S, Keys.D];
        (int X, int Y) = (-24, 6);
        h.Say("/time 21").For(0.2);

        // A hall with room to swing: stone under foot, rock round it, torches and glowcaps.
        void Hall(ushort ground, ushort rock)
        {
            do X += 64;
            while (s.Generation.Plan!.PlacedIn(X - 30, Y - 20, X + 30, Y + 20).Any());
            s.Generation.EnsureAround(X * TS, Y * TS);
            for (int y = -14; y <= 14; y++)
                for (int x = -22; x <= 22; x++)
                {
                    double round = x * x / 210.0 + y * y / 74.0 + 0.16 * Math.Sin(x * 0.9 + y * 0.5) + 0.10 * Math.Sin(y * 1.7 - x * 0.4);
                    foreach (TileLayer layer in (TileLayer[])[TileLayer.Object, TileLayer.Floor, TileLayer.Wall]) s.World.SetTile(layer, X + x, Y + y, Tiles.None);
                    s.World.SetTile(TileLayer.Ground, X + x, Y + y, ground);
                    if (round > 1) s.World.SetTile(TileLayer.Wall, X + x, Y + y, rock);
                }
foreach ((int x, int y) in ((int, int)[])[(-10, -4), (-4, -7), (4, -7), (10, -4), (-11, 3), (11, 3), (-6, 6), (0, 7), (6, 6), (-5, -2), (5, -2), (-5, 3), (5, 3)]) s.World.SetTile(TileLayer.Object, X + x, Y + y, Tiles.Torch);
        }
        void Clears()
        {
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
            foreach (Drop drop in s.Drops.All.ToArray()) drop.Body.X += 4000;
        }
        ushort[] foes = [Creatures.Mossback, Creatures.Named("moss-slime")?.Id ?? Creatures.Mossback, Creatures.RavenThief, Creatures.Named("plateback")?.Id ?? Creatures.Mossback, Creatures.PetalSlime];

        // Fights with it, going up to whoever is nearest and aiming where most of them are; and there are always some.
        void Fights(ushort item, double seconds, double near, Func<int, (double X, double Y)>? from = null, int many = 5)
        {
            s.Player.Bag.Put(5, new ItemStack(item, 1));
            h.Hold(item);
            int come = 0;
            void Comes()
            {
                double turn = come * 2.4;
                (double x, double y) = from?.Invoke(come) ?? (s.Player.Body.X / TS + 5.6 * Math.Cos(turn), s.Player.Body.Y / TS + 3.4 * Math.Sin(turn));
                for (int k = 0; k < 40 && !Wayfinding.Open(s.World, (int)Math.Floor(x), (int)Math.Floor(y)); k++) (x, y) = (x + (s.Player.Body.X / TS - x) * 0.1, y + (s.Player.Body.Y / TS - y) * 0.1);
                Mob mob = s.Mobs.Spawn(foes[come++ % foes.Length], x * TS, y * TS);
            }
            while (come < many) Comes();
            for (double t = 0; t < seconds; t += 1 / 60.0)
            {
                Mob[] all = [.. s.Mobs.All.Where(m => m.Alive)];
                if (all.Length < many && t % 0.7 < 1 / 60.0) Comes();
                if (all.Length == 0) { h.Button(false).Frame(); continue; }
                Mob at = all.MinBy(m => Math.Abs(m.Body.X - s.Player.Body.X) + Math.Abs(m.Body.Y - s.Player.Body.Y))!;
                double dx = at.Body.X - s.Player.Body.X, dy = at.Body.Y - s.Player.Body.Y, off = Math.Sqrt(dx * dx + dy * dy) / TS;
                h.PointAt(at.Body.X / TS, at.Body.Y / TS - 0.3).Up(walking).Button(off < near && t % 0.5 < 0.44);
                if (off > near * 0.72 && Math.Abs(dx) > 8) h.Down(dx > 0 ? Keys.D : Keys.A);
                if (off > near * 0.72 && Math.Abs(dy) > 8) h.Down(dy > 0 ? Keys.S : Keys.W);
                h.Frame();
                s.Player.Health = s.Player.MaxHealth;
                // (What they leave would only lie in the way.)
                foreach (Drop drop in s.Drops.All) if (drop.Body.X < s.Player.Body.X + 2000 && drop.Item != Items.Coin) (drop.Body.X, drop.PreviousX) = (drop.Body.X + 4000, drop.PreviousX + 4000);
                s.Player.Glow = GlowStore.Most;
            }
            h.Button(false).Up(walking);
        }

        (string Name, ushort Item, double Seconds, double Near, string Place)[] scenes =
        [
            ("00-iron-sword", Items.Arm(ArmKind.Sword, Metal.Iron), 5, 1.9, "loam"),
            ("01-old-stones-tooth", Items.OldStonesTooth, 7, 3.0, "stone"), ("02-strangers-quill", Items.StrangersQuill, 5.5, 3.1, "loam"), ("03-gulper", Items.Gulper, 5.5, 2.9, "loam"), ("04-wardens-lamp", Items.WardensLamp, 5.5, 3.2, "slate"),
            ("05-fifth-ember", Items.FifthEmber, 7, 3.0, "ash"), ("06-geode-heart", Items.GeodeHeart, 5.5, 2.7, "deeprock"), ("07-starfall", Items.Starfall, 6.5, 3.1, "stone"), ("08-tidecutter", Items.Cutlass, 5.5, 2.8, "strand"),
            ("09-petalfall", Items.Petalfall, 6.5, 3.2, "meadow"), ("10-honeysting", Items.Honeysting, 5.5, 2.8, "meadow"), ("11-railcutter", Items.Railcutter, 7, 3.0, "stone"), ("12-whalebone", Items.Whalebone, 6.5, 3.2, "strand"),
        ];
        foreach ((string name, ushort item, double seconds, double near, string place) in scenes)
        {
            if (!Rolls(name)) continue;
            Clears();
            if (place is "strand" or "meadow")
            {
                h.Say("/time 12").Say($"/go {place}").For(1.2);
                Clears();
                // Where there is most room round about: nothing that stands within some tiles.
                (int px, int py) = ((int)Math.Floor(s.Player.Body.X / TS), (int)Math.Floor(s.Player.Body.Y / TS));
                (int bx, int by, double best) = (px, py, double.NegativeInfinity);
                for (int y = py - 16; y <= py + 16; y++)
                    for (int x = px - 22; x <= px + 22; x++)
                    {
                        double room = -0.12 * (Math.Abs(x - px) + Math.Abs(y - py));
                        for (int j = -5; j <= 5; j++)
                            for (int i = -8; i <= 8; i++)
                                if (s.World.GetTile(TileLayer.Wall, x + i, y + j) != Tiles.None) room -= 4;
                                else if (s.World.GetTile(TileLayer.Object, x + i, y + j) is not Tiles.None and var there) room -= Tiles.Of(there).Blocks ? Math.Abs(i) + Math.Abs(j) < 7 ? 9 : 3 : 0.5;
                                else if (Tiles.NoFooting(s.World.GetTile(TileLayer.Ground, x + i, y + j)) || place == "strand" && Tiles.IsWade[s.World.GetTile(TileLayer.Ground, x + i, y + j)]) room -= 0.6;
                                else if (!Tiles.IsSky[s.World.GetTile(TileLayer.Ground, x + i, y + j)]) room -= 1.5;
                        if (room > best) (bx, by, best) = (x, y, room);
                    }
                s.Player.StandAt((bx + 0.5) * TS, (by + 0.5) * TS);
                // (Until what the console said has gone.)
                h.For(9.5);
                Clears();
            }
            else
            {
                h.Say("/time 21").For(0.1);
                Hall(place switch { "stone" => Tiles.StoneGround, "ash" => Tiles.Ash, "slate" => Tiles.SlateGround, "deeprock" => Tiles.Named(Tiles.Of(Tiles.DeeprockWall).Under)!.Id, _ => Tiles.Loam },
                    place switch { "stone" => Tiles.StoneWall, "ash" => Tiles.BasaltWall, "slate" => Tiles.SlateWall, "deeprock" => Tiles.DeeprockWall, _ => Tiles.MossrockWall });
                s.Player.StandAt((X + 0.5) * TS, (Y + 0.8) * TS);
                h.For(0.8);
            }
            film.Scene(name);
            Fights(item, seconds, near);
            h.For(0.8);
            film.Cut();
        }
    }
}
