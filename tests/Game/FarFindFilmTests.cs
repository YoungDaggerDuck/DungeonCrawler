// The things out of the far lands' chests as they are seen when they are used (decision 0283): a short scene each in the land it lies in (build/shots/farfinds/film/<scene>/). SANDBOX_SCENES=02,05 makes those alone; SANDBOX_FILM=1 a film to send.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class FarFindFilmTests
{
    const int TS = World.TS;

    static bool Rolls(string scene) => Environment.GetEnvironmentVariable("SANDBOX_SCENES") is not { } only || only.Split(',').Any(b => scene == b || scene.StartsWith(b + "-", StringComparison.Ordinal));

    [GpuTest]
    public static void EachInItsOwnLand(Renderer2D renderer)
    {
        GameSession s = NewGame.Start(1);
        using var film = new Film(renderer, s, false, ["farfinds", "film"]) { Bars = false };
        var stage = new FightStage(film, s);
        Hands h = film.Hands;
        ushort Ground(string name) => Tiles.Named(name)!.Id;
        void Has(ushort item, int count = 1) => h.Player.Bag.Put(0, new ItemStack(item, count));
        void Wears(ushort item) => h.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(item, 1));
        void Comes(string who, double x, double y) => stage.Bring(Creatures.Named(who)!.Id, x, y);

        // Pointing at whoever is nearest and at it, for so long or until there is nobody; backing off from whoever comes too near.
        void Fights(double seconds, double keeps = 0)
        {
            for (int k = 0; k < seconds * 60; k++)
            {
                Mob? at = s.Mobs.All.Where(m => m.Alive).OrderBy(m => Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y)).FirstOrDefault();
                h.Up(Keys.A, Keys.D, Keys.W, Keys.S);
                if (at == null)
                {
                    h.Button(false).Frame();
                    continue;
                }
                double dx = at.Body.X - h.Player.Body.X, dy = at.Body.Y - h.Player.Body.Y, off = Math.Sqrt(dx * dx + dy * dy) / TS;
                if (keeps > 0 && off < keeps) h.Down(dx > 0 ? Keys.A : Keys.D);
                else if (keeps < 0 && off > -keeps) h.Down(Math.Abs(dx) > Math.Abs(dy) ? dx > 0 ? Keys.D : Keys.A : dy > 0 ? Keys.S : Keys.W);
                h.Player.Health = Math.Max(h.Player.Health, 60);
                h.PointAt(at.Body.X / TS, at.Body.Y / TS).Button(true).Frame();
            }
            h.Up(Keys.A, Keys.D, Keys.W, Keys.S).Button(false).For(0.6);
        }

        void Goes(params (Keys Key, double For)[] ways)
        {
            foreach ((Keys key, double time) in ways) h.Down(key).For(time).Up(key);
        }

        void Scene(string name, string go, string ground, Action plays)
        {
            if (!Rolls(name)) return;
            // (Whoever is left of the last scene is gone, and the player whole: one who falls wakes at home, and `/go` is not heard from there.)
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
            h.Player.Health = h.Player.MaxHealth;
            stage.Hollow(go, Ground(ground), Tiles.None, Tiles.None);
            h.Player.Bag.Put(Bag.FirstGear + 3, default);
            h.Player.Bag.Put(1, default);
            stage.Stand(0, 0);
            plays();
        }

        Scene("01-skates", "/go whitefell", "pond-ice", () =>
        {
            for (int y = -6; y <= 6; y++)
                for (int x = -11; x <= 11; x++)
                    if (x * x / 121.0 + y * y / 36.0 <= 1) s.World.SetTile(TileLayer.Ground, stage.X + x, stage.Y + y, Ground("pond-ice"));
            Wears(Items.IceSkates);
            stage.Stand(-8, 1);
            film.Scene("01-skates");
            Goes((Keys.D, 1.1));
            h.Down(Keys.D, Keys.W).For(0.5).Up(Keys.D).For(0.15).Down(Keys.A).For(0.6).Up(Keys.W).For(0.7).Down(Keys.S).For(0.6).Up(Keys.A, Keys.S).For(0.4);
        });
        Scene("02-snow-sling", "/go snow-camp", "snow", () =>
        {
            (ushort, int) snow = (Items.Snowball, 60);
            Has(Items.SnowSling);
            h.Player.Bag.Put(1, new ItemStack(snow.Item1, snow.Item2));
            stage.Stand(-4, 0);
            foreach ((double x, double y) in new[] { (3.0, -1.5), (4.0, 1.0), (5.0, -0.4) }) Comes("goblin", x, y);
            film.Scene("02-snow-sling");
            Fights(3.6, 2.6);
        });
        Scene("03-frost-mirror", "/go whitefell", "pond-ice", () =>
        {
            Wears(Items.FrostMirror);
            h.Player.Bag.Put(0, default);
            stage.Stand(-1, 0);
            foreach ((double x, double y) in new[] { (4.0, -1.0), (-6.0, 0.6) }) Comes("wraith-snow", x, y);
            film.Scene("03-frost-mirror");
            // (One in four goes back: on until two have, and where in the film that is is written beside it.)
            var at = new List<int>();
            int from = film.Pictures;
            void Back(Shot _) => at.Add(film.Pictures - from);
            s.Flight.Mirrored += Back;
            for (int k = 0; k < 1200 && (k < 300 || at.Count < 2); k++)
            {
                h.Player.Health = Math.Max(h.Player.Health, 60);
                h.Frame();
            }
            s.Flight.Mirrored -= Back;
            h.For(1.2);
            File.WriteAllText(Path.Combine(Repo.Root, "build", "shots", "farfinds", "film", "mirrored.txt"), string.Join(" ", at));
        });
        Scene("04-bog-club", "/go reedmere", "marsh-grass", () =>
        {
            Has(Items.BogClub);
            stage.Stand(-2, 0);
            foreach ((double x, double y) in new[] { (2.0, -0.6), (3.2, 1.0) }) Comes("marsh-goblin", x, y);
            film.Scene("04-bog-club");
            Fights(3.6, -1.1);
        });
        Scene("05-lily-sandals", "/go reedmere", "marsh-grass", () =>
        {
            for (int y = -3; y <= 3; y++)
                for (int x = -5; x <= 5; x++)
                {
                    if (x * x / 29.0 + y * y / 11.0 > 1) continue;
                    s.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.None);
                    s.World.SetTile(TileLayer.Ground, stage.X + x, stage.Y + y, Tiles.PoolWater);
                    if (y is 0 or 1 || Math.Abs(x) < 3 && y == -1) s.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.LilyPads);
                }
            Wears(Items.LilySandals);
            h.Player.Bag.Put(0, default);
            stage.Stand(-7, 0.6);
            film.Scene("05-lily-sandals");
            Goes((Keys.D, 3.4));
        });
        Scene("06-lash-of-light", "/go underglow", "threadsoil", () =>
        {
            Has(Items.LightLash);
            stage.Stand(-3, 0);
            foreach ((double x, double y) in new[] { (1.0, 0.0), (2.1, 0.1), (3.1, -0.1), (1.6, -2.4) }) Comes("stoolie-glow", x, y);
            film.Scene("06-lash-of-light");
            Fights(3.6, -2.3);
        });
        Scene("07-spore-satchel", "/go underglow", "threadsoil", () =>
        {
            Wears(Items.SporeSatchel);
            h.Player.Bag.Put(0, default);
            stage.Stand(-6, 1);
            foreach ((double x, double y) in new[] { (-8.5, 0.4), (-8.8, 1.8) }) Comes("goblin", x, y);
            film.Scene("07-spore-satchel");
            Goes((Keys.D, 2.0), (Keys.W, 0.7), (Keys.A, 1.2));
            h.For(0.5);
        });
        Scene("08-hand-cannon", "/go isle-of-fire", "cinder", () =>
        {
            Has(Items.HandCannon);
            h.Player.Bag.Put(Bag.FirstLoad, new ItemStack(Items.Bullets, 30));
            stage.Stand(-4, 0);
            foreach ((double x, double y) in new[] { (1.5, -0.8), (3.0, 1.0), (4.2, -0.2) }) Comes("soot-goblin", x, y);
            film.Scene("08-hand-cannon");
            Fights(4.4, 1.5);
        });
        Scene("09-discus", "/go isle-of-ruins", "city-paving", () =>
        {
            Has(Items.Discus);
            stage.Stand(-4, 0);
            foreach ((double x, double y) in new[] { (1.5, -1.6), (3.0, 1.2), (4.2, -0.8) }) Comes("rattler", x, y);
            film.Scene("09-discus");
            Fights(4.0, 2);
        });
        Scene("10-twin-boomerangs", "/go palm-isle", "jungle-grass", () =>
        {
            Has(Items.TwinBoomerangs);
            stage.Stand(0, 0);
            foreach ((double x, double y) in new[] { (-4.0, 0.2), (4.0, -0.3), (5.2, 0.8), (-5.4, -0.6) }) Comes("goblin", x, y);
            film.Scene("10-twin-boomerangs");
            Fights(4.0);
        });
        Scene("11-grannys-needles", "/go quiet-isle", "sky-grass", () =>
        {
            Has(Items.GrannysNeedles);
            stage.Stand(-2, 0);
            foreach ((double x, double y) in new[] { (1.6, 0.2), (2.8, -1.0) }) Comes("goblin", x, y);
            film.Scene("11-grannys-needles");
            Fights(3.4, -1.0);
        });
        film.Cut();
    }
}
