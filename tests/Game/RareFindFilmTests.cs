// What only one kind of creature leaves, as it is seen when it is used (decision 0284): a short scene each, at home and in the far lands (build/shots/rarefinds/film/<scene>/). SANDBOX_SCENES=02,05 makes those alone; to be watched, SANDBOX_FILM=1. What only changes a number has no scene.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class RareFindFilmTests
{
    const int TS = World.TS;

    static bool Rolls(string scene) => Environment.GetEnvironmentVariable("SANDBOX_SCENES") is not { } only || only.Split(',').Any(b => scene == b || scene.StartsWith(b + "-", StringComparison.Ordinal));

    [GpuTest]
    public static void EachAsItIsUsed(Renderer2D renderer)
    {
        GameSession s = NewGame.Start(1);
        using var film = new Film(renderer, s, false, ["rarefinds", "film"]) { Bars = false };
        var stage = new FightStage(film, s);
        Hands h = film.Hands;
        ushort Tile(string name) => Tiles.Named(name)!.Id;
        void Has(ushort item, int count = 1) => h.Player.Bag.Put(0, new ItemStack(item, count));
        void Wears(ushort item)
        {
            h.Player.Bag.Put(0, default);
            h.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(item, 1));
        }
        double stands = 0;
        void Come(string who, params (double X, double Y)[] at)
        {
            foreach ((double x, double y) in at)
            {
                stage.Bring(Creatures.Named(who)!.Id, x, y);
                // (Who stands more than a hit or two, where there is more to see than that they fall.)
                if (stands > 0) s.Mobs.All[^1].Health = stands;
            }
        }

        // Pointing at whoever is nearest and at it, for so long; backing off from whoever comes nearer than `keeps`, or going up to them within so many tiles if it is under nothing.
        void Fights(double seconds, double keeps = 0)
        {
            for (int k = 0; k < seconds * 60; k++)
            {
                Mob? at = s.Mobs.All.Where(static m => m.Alive).OrderBy(m => Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y)).FirstOrDefault();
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
            foreach ((Keys key, double time) in ways)
            {
                h.Down(key);
                for (int k = 0; k < time * 60; k++)
                {
                    h.Player.Health = Math.Max(h.Player.Health, 60);
                    h.Frame();
                }
                h.Up(key);
            }
        }

        void Stays(double seconds)
        {
            for (int k = 0; k < seconds * 60; k++)
            {
                h.Player.Health = Math.Max(h.Player.Health, 60);
                h.Frame();
            }
        }

        // On to the east through whatever is in the way.
        void Digs(double seconds)
        {
            for (int k = 0; k < seconds * 60; k++)
            {
                int y = (int)Math.Floor(h.Player.Body.Y / TS), x = (int)Math.Floor(h.Player.Body.X / TS) + 1;
                while (x < h.Player.Body.X / TS + 4 && !s.World.IsWall(x, y)) x++;
                h.Up(Keys.D);
                if ((x + 0.5) * TS - h.Player.Body.X > 1.15 * TS) h.Down(Keys.D);
                h.PointAt(x + 0.5, y + 0.5).Button(true).Frame();
            }
            h.Up(Keys.D).Button(false).For(0.5);
        }

        void Rock(ushort wall, int from, int to, int high)
        {
            for (int y = -high; y <= high; y++)
                for (int x = from; x <= to; x++)
                {
                    s.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.None);
                    s.World.SetTile(TileLayer.Wall, stage.X + x, stage.Y + y, wall);
                }
        }

        void Scene(string name, string go, string ground, string wall, string grows, Action plays)
        {
            if (!Rolls(name)) return;
            // (Whoever is left of the last scene is gone, and the player whole: one who falls wakes at home, and `/go` is not heard from there.)
            foreach (Mob mob in s.Mobs.All.ToArray()) s.Mobs.LetGo(mob);
            h.Player.Health = h.Player.MaxHealth;
            stage.Hollow(go, Tile(ground), wall == "" ? Tiles.None : Tile(wall), grows == "" ? Tiles.None : Tile(grows));
            h.Player.Bag.Put(Bag.FirstGear + 3, default);
            h.Player.Bag.Put(1, default);
            h.Player.Bag.Put(Bag.FirstLoad, new ItemStack(Items.Arrow, 60));
            stands = 0;
            if (wall != "")
                foreach ((int x, int y) in new[] { (-4, -3), (3, -3), (-2, 4), (4, 3), (8, 0), (-8, 1) }) s.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.Torch);
            stage.Stand(0, 0);
            plays();
        }

        void Cave(string name, Action plays) => Scene(name, "/go mossdeep", "loam", "mossrock-wall", "glowcap", plays);
        void Open(string name, string land, string ground, Action plays) => Scene(name, "/go " + land, ground, "", "", plays);

        Open("01-slime-soles", "shallows", "sea-shallows", () =>
        {
            Wears(Items.SlimeSoles);
            stage.Stand(-4, 0);
            film.Scene("01-slime-soles");
            Goes((Keys.D, 1.2), (Keys.S, 0.4), (Keys.D, 1.0));
        });
        Open("02-rattle-club", "strand", "drift-sand", () =>
        {
            stands = 260;
            Has(Items.RattleClub);
            stage.Stand(-2, 0);
            Come("goblin", (2.0, -0.6), (3.2, 1.0));
            film.Scene("02-rattle-club");
            Fights(3.2, -1.1);
        });
        Cave("03-grey-veil", () =>
        {
            Wears(Items.GreyVeil);
            stage.Stand(-1, 0);
            Stays(1.2);
            Come("goblin", (3.0, -0.8), (3.8, 1.2));
            film.Scene("03-grey-veil");
            Stays(2.4);
            Goes((Keys.A, 1.3));
        });
        Open("04-crooked-bow", "quiet-isle", "sky-grass", () =>
        {
            Has(Items.CrookedBow);
            stage.Stand(-4, 0);
            Come("goblin", (2.0, -1.0), (3.4, 0.8), (4.6, -0.2));
            film.Scene("04-crooked-bow");
            Fights(3.6, 2.4);
        });
        Open("05-brutes-maul", "quiet-isle", "sky-grass", () =>
        {
            stands = 420;
            Has(Items.BrutesMaul);
            stage.Stand(-1, 0);
            Come("goblin", (1.6, -0.6), (2.2, 0.8), (-3.6, 0.4));
            film.Scene("05-brutes-maul");
            Fights(3.8, -1.1);
        });
        Open("06-witchs-brew", "quiet-isle", "sky-grass", () =>
        {
            stands = 260;
            Has(Items.WitchsBrew);
            stage.Stand(1, 0);
            Come("goblin", (6.0, -1.4), (7.0, 1.2), (8.0, 0.2), (8.6, -1.2), (9.2, 1.0));
            film.Scene("06-witchs-brew");
            Fights(5.6, 3.2);
        });
        Open("07-runts-sack", "quiet-isle", "sky-grass", () =>
        {
            Wears(Items.RuntsSack);
            int coins = 0;
            void Coin(TrinketMoment what, double _, double __) => coins += what == TrinketMoment.SackHolds ? 1 : 0;
            stage.Stand(-3, 0);
            for (int k = 0; k < (Trinkets.SackEvery - 1.1) * 4; k++) Goes((k % 2 == 0 ? Keys.D : Keys.A, 0.25));
            stage.Stand(-3, 0);
            s.Trinkets.Told += Coin;
            film.Scene("07-runts-sack");
            for (int k = 0; k < 300 && coins == 0; k++) Goes((Keys.D, 1.0 / 60));
            Goes((Keys.D, 0.3));
            h.For(0.8);
            s.Trinkets.Told -= Coin;
        });
        Open("08-powder-pick", "quiet-isle", "sky-grass", () =>
        {
            Rock(Tile("stone-wall"), 1, 9, 3);
            Has(Items.PowderPick);
            stage.Stand(-0.4, 0.6);
            film.Scene("08-powder-pick");
            Digs(5.4);
        });
        Open("09-goblin-oar", "strand", "drift-sand", () =>
        {
            Has(Items.GoblinOar);
            stage.Stand(-2, 0);
            Come("shore-goblin", (1.4, -0.4), (2.4, 0.9));
            film.Scene("09-goblin-oar");
            Fights(3.4, -1.1);
        });
        Open("10-raven-darts", "quiet-isle", "sky-grass", () =>
        {
            stands = 200;
            Has(Items.RavenDarts);
            stage.Stand(-3, 0);
            Come("goblin", (2.0, -0.8), (3.0, 0.9), (4.2, -0.2));
            film.Scene("10-raven-darts");
            Fights(3.6, 2.0);
        });
        Cave("11-captains-foil", () =>
        {
            Has(Items.CaptainsFoil);
            stage.Stand(-3, 0);
            Come("goblin", (0.6, 0.0), (2.4, 0.6), (-1.0, 2.4));
            film.Scene("11-captains-foil");
            Fights(3.8, -1.7);
        });
        Cave("12-fang-dagger", () =>
        {
            stands = 220;
            Has(Items.FangDagger);
            stage.Stand(-2, 0);
            Come("goblin", (1.6, -0.3), (2.6, 1.1));
            film.Scene("12-fang-dagger");
            Fights(3.4, -0.9);
        });
        Open("13-glued-vase", "strand", "drift-sand", () =>
        {
            Wears(Items.GluedVase);
            stage.Stand(0, 0);
            Come("goblin", (2.2, -0.3), (-2.8, 0.6));
            film.Scene("13-glued-vase");
            Stays(2.6);
        });
        Cave("14-big-jar", () =>
        {
            Has(Items.BigJar);
            stage.Stand(-5, 0.4);
            h.PointAtScreen(Hands.Width - 8, 10).Button(true).For(0.1).Button(false).For(0.8);
            Come("goblin", (-1.0, -1.4), (1.8, 1.9));
            film.Scene("14-big-jar");
            Stays(1.2);
            Goes((Keys.D, 1.6));
            Stays(1.0);
            Goes((Keys.D, 1.5));
            Stays(0.6);
        });
        Open("15-icicles", "snow-camp", "snow", () =>
        {
            stands = 260;
            Has(Items.Icicles);
            stage.Stand(-3, 0);
            Come("snow-goblin", (1.6, -0.8), (2.6, 1.0), (3.8, 0.0));
            film.Scene("15-icicles");
            Fights(3.6, 2.0);
        });
        Open("16-ice-hatchet", "snow-camp", "snow", () =>
        {
            stands = 320;
            Has(Items.IceHatchet);
            stage.Stand(-3, 0);
            Come("snow-goblin", (1.6, -0.4), (2.4, 0.7), (3.2, -0.9));
            film.Scene("16-ice-hatchet");
            Fights(3.8, 2.2);
        });
        Open("17-shroud-of-rime", "reedmere", "marsh-grass", () =>
        {
            Wears(Items.ShroudOfRime);
            stage.Stand(0, 0);
            Come("goblin", (2.4, -0.4), (-2.6, 0.5), (0.6, 2.4));
            film.Scene("17-shroud-of-rime");
            Stays(4.2);
        });
        Open("18-eel-spear", "reedmere", "marsh-grass", () =>
        {
            stands = 320;
            Has(Items.EelSpear);
            stage.Stand(-3, 0);
            Come("marsh-goblin", (1.6, -0.9), (3.0, 1.1), (4.2, -0.4));
            film.Scene("18-eel-spear");
            Fights(3.8, 2.2);
        });
        Open("19-mist-cloak", "reedmere", "marsh-grass", () =>
        {
            Wears(Items.MistCloak);
            stage.Stand(-1, 0);
            Come("marsh-goblin", (1.4, 0.0), (1.9, 1.1));
            film.Scene("19-mist-cloak");
            bool hit = false;
            for (int k = 0; k < 240 && !hit; k++)
            {
                h.Frame();
                hit = h.Player.Misty;
            }
            Goes((Keys.D, 1.3));
            Stays(0.7);
        });
        Open("20-weavers-needle", "underglow", "threadsoil", () =>
        {
            stands = 240;
            foreach ((int x, int y) in new[] { (-8, 1), (-6, -3), (-5, 3), (-2, -4), (0, 3), (3, -3), (6, 3), (7, -2) }) s.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.Glowcap);
            Has(Items.WeaversNeedle);
            stage.Stand(-3, 0);
            Come("goblin", (1.4, 0.0), (2.4, 0.1), (3.4, -0.3), (4.4, 0.4));
            film.Scene("20-weavers-needle");
            Fights(3.8, 2.2);
        });
        Open("21-mantle-of-embers", "isle-of-fire", "cinder", () =>
        {
            Wears(Items.MantleOfEmbers);
            stage.Stand(-2, 0);
            Come("soot-goblin", (1.0, -0.6), (1.8, 0.9), (-4.6, 0.3));
            film.Scene("21-mantle-of-embers");
            Stays(1.5);
            Goes((Keys.D, 0.5));
            Stays(2.2);
        });
        Open("22-bone-crossbow", "isle-of-ruins", "city-paving", () =>
        {
            stands = 480;
            Has(Items.BoneCrossbow);
            stage.Stand(-4, 0);
            Come("rattler", (1.0, 0.0), (2.2, 0.2), (3.4, -0.1), (4.6, 0.1));
            film.Scene("22-bone-crossbow");
            Fights(4.4, 2.4);
        });
        Open("23-burial-mask", "isle-of-ruins", "city-paving", () =>
        {
            Wears(Items.BurialMask);
            stage.Stand(-6, 0);
            Come("rattler", (-2.4, -0.9), (0.4, 1.0));
            Come("old-guard", (2.4, -0.7));
            film.Scene("23-burial-mask");
            Goes((Keys.D, 3.4));
            Stays(0.6);
        });
        Open("24-stone-skin", "isle-of-ruins", "city-paving", () =>
        {
            Wears(Items.StoneSkin);
            stage.Stand(0, 0);
            Stays(1.3);
            Come("goblin", (3.2, -0.4), (-3.4, 0.6));
            film.Scene("24-stone-skin");
            Stays(3.6);
            Goes((Keys.S, 0.5));
        });
        Open("25-boarding-axe", "palm-isle", "jungle-grass", () =>
        {
            Has(Items.BoardingAxe);
            stage.Stand(-2, 0);
            Come("old-guard", (1.6, 0.0));
            Come("shore-goblin", (3.0, 1.0));
            film.Scene("25-boarding-axe");
            Fights(3.6, -1.1);
        });
        Open("26-petal-knives", "palm-isle", "jungle-grass", () =>
        {
            stands = 220;
            Has(Items.PetalKnives);
            stage.Stand(-3, 0);
            Come("goblin", (1.8, -1.6), (2.8, 1.5), (4.0, 0.0));
            film.Scene("26-petal-knives");
            Fights(3.8, 2.2);
        });
        Open("27-anchor-and-chain", "quiet-isle", "sky-grass", () =>
        {
            stands = 420;
            Has(Items.AnchorAndChain);
            stage.Stand(-4, 0);
            Come("goblin", (1.4, -0.3), (2.6, 0.3), (3.8, 0.0));
            film.Scene("27-anchor-and-chain");
            Fights(4.2, 2.0);
        });
        Open("28-hares-scarf", "quiet-isle", "sky-grass", () =>
        {
            Wears(Items.HaresScarf);
            stage.Stand(-2, 0);
            Come("goblin-archer", (4.4, -0.3));
            film.Scene("28-hares-scarf");
            Stays(4.6);
        });
        Open("29-gravediggers-spade", "quiet-isle", "sky-grass", () =>
        {
            Rock(Tiles.EarthWall, 1, 9, 3);
            Has(Items.GravediggersSpade);
            stage.Stand(-0.4, 0.6);
            film.Scene("29-gravediggers-spade");
            Digs(3.4);
        });
        film.Cut();
    }
}
