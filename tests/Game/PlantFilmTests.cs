// The living plants, filmed in the real window (decision 0266), a scene each, where they grow and doing what they do to somebody who plays with keys and the pointer: build/shots/plants/film/<scene>/. As FoeFilmTests is: a few pictures a second in the suite; made to be watched with
// SANDBOX_FILM=1, then tools/film.sh build/shots/plants/film plants.mp4. SANDBOX_SCENES=41,45 makes those alone.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class PlantFilmTests
{
    const int TS = World.TS;
    static readonly string only = Environment.GetEnvironmentVariable("SANDBOX_SCENES") ?? "";
    static bool Wanted(params string[] scenes) => only.Length == 0 || scenes.Any(scene => only.Split(',').Contains(scene[..2]));

    [GpuTest]
    public static void ThePlantsWhereTheyGrow(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        using var film = new Film(renderer, session, false, ["plants", "film"]);
        var stage = new FightStage(film, session);
        Hands h = film.Hands;

        // Somebody walks up to what grows there, and it is awake; or goes by it for a while first.
        void Walks(string scene, double from, double atMost, params (ushort, double, double)[] them)
        {
            if (!Wanted(scene)) return;
            stage.Stand(from, 0.5);
            foreach ((ushort kind, double x, double y) in them) stage.Bring(kind, x, y);
            film.Scene(scene);
            h.For(1.2).Down(Keys.D);
            h.Until(() => session.Mobs.All.Any(m => m.State != MobState.Idle), 6);
            h.Up(Keys.D).For(0.8);
            stage.Fights(atMost);
            h.For(1.6);
        }

        if (Wanted("41"))
        {
            stage.Hollow("/go skywell", Tiles.SkySilt, Tiles.None, Tiles.None);
            Walks("41-cacti", -5.5, 30, (Creatures.Cactus, 2.6, 0.2), (Creatures.CactusBarrel, 5.2, 2.0), (Creatures.CactusPads, 4.4, -2.2));
        }
        if (Wanted("42", "43", "45", "46", "47", "48"))
        {
            stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
            if (Wanted("42"))
            {
                // Just out of its reach, and then not.
                stage.Stand(-4.5, 0.5);
                Mob snapper = stage.Bring(Creatures.Snapper, 1.6, 0.4);
                film.Scene("42-snapper");
                h.For(1.0).Down(Keys.D);
                h.Until(() => snapper.State == MobState.Attack, 6);
                h.Up(Keys.D).For(2.6);
                stage.Fights(26);
                h.For(1.6);
            }
            if (Wanted("43"))
            {
                // They go by; somebody goes among them.
                stage.Stand(-5.5, 2.5);
                foreach ((ushort kind, double x, double y) in new[] { (Creatures.Stoolie, 0.5, -0.5), (Creatures.StoolieSmall, 1.5, -0.3), (Creatures.StoolieSmall, 2.5, -0.5), (Creatures.StoolieGlow, 3.5, -0.4) }) stage.Bring(kind, x, y);
                film.Scene("43-stoolies");
                h.For(5.0);
                for (int k = 0; k < 60 * 9 && !session.Player.Ails(Ailment.Slowed); k++)
                {
                    Mob near = session.Mobs.All.Where(m => m.Alive).OrderBy(m => Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y)).First();
                    double dx = near.Body.X - h.Player.Body.X, dy = near.Body.Y - h.Player.Body.Y;
                    bool still = Math.Sqrt(dx * dx + dy * dy) < 1.1 * TS;
                    foreach ((Keys key, bool down) in new[] { (Keys.D, dx > 6), (Keys.A, dx < -6), (Keys.S, dy > 6), (Keys.W, dy < -6) })
                        if (down && !still) h.Down(key); else h.Up(key);
                    h.Frame();
                }
                foreach (Keys key in new[] { Keys.W, Keys.A, Keys.S, Keys.D }) h.Up(key);
                h.For(1.6);
                stage.Fights(30);
                h.For(1.6);
            }
            Walks("45-stumper", -5.5, 40, (Creatures.Stumper, 1.6, 0.2));
            if (Wanted("46"))
            {
                stage.Stand(-3, 0.5);
                stage.Bring(Creatures.Pitcher, 2.2, 0.2);
                film.Scene("46-pitcher");
                h.For(3.4);
                stage.Fights(28);
                h.For(1.6);
            }
            if (Wanted("47"))
            {
                // What one gets of them: jaws laid out before three goblins, a bulb of sap thrown among them, and needles.
                stage.Stand(-2, 0.5);
                h.Player.Bag.Put(0, new ItemStack(Items.SnapTrap, 2));
                h.Player.Bag.Put(1, new ItemStack(Items.SourSap, 4));
                h.Player.Bag.Put(2, new ItemStack(Items.WoodBow, 1));
                h.Player.Bag.Put(Bag.PastGear, new ItemStack(Items.Needles, 60));
                film.Scene("47-what-one-gets");
                h.Tap(Keys.D1).For(0.3);
                h.PointAtTile(stage.X, stage.Y).Click().For(0.4).PointAtTile(stage.X, stage.Y + 1).Click().For(0.5);
                stage.Bring(Creatures.Goblin, 8, 0.2);
                stage.Bring(Creatures.Goblin, 9, 1.4);
                stage.Bring(Creatures.Goblin, 9.4, -0.6);
                h.Tap(Keys.D2);
                h.Until(() => session.Mobs.All.Any(m => m.Held > 1), 9);
                for (int k = 0; k < 2; k++)
                {
                    Mob held = session.Mobs.All.Where(m => m.Alive).OrderByDescending(m => m.Held).First();
                    h.PointAt(held.Body.X / TS, held.Body.Y / TS).Click().For(0.7);
                }
                h.Until(() => !session.Mobs.All.Any(m => m.Alive && m.Held > 0), 3);
                h.Tap(Keys.D3);
                stage.Bring(Creatures.Goblin, 6.5, -1.4);
                stage.Bring(Creatures.Goblin, 7.5, 1.0);
                h.For(0.8);
                for (int k = 0; k < 14 && session.Mobs.All.Any(m => m.Alive); k++)
                {
                    Mob near = session.Mobs.All.Where(m => m.Alive).OrderBy(m => Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y)).First();
                    h.PointAt(near.Body.X / TS, near.Body.Y / TS).Click().For(0.75);
                }
                h.For(1.0);
            }
            if (Wanted("48"))
            {
                // A branch of a stumper's; and somebody under a cap of leaves, whom a goblin goes past.
                stage.Stand(-3, 0.5);
                foreach ((int x, int y) in new[] { (0, 0), (0, 1) }) h.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.None);
                h.Player.Bag.Put(0, new ItemStack(Items.StumpersBranch, 1));
                film.Scene("48-branch-and-leaves");
                h.Tap(Keys.D1).For(0.4);
                stage.Bring(Creatures.Goblin, 4, 0.2);
                stage.Bring(Creatures.Goblin, 5, 1.2);
                stage.Fights(16, 0.5);
                h.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.LeafCap, 1));
                h.RestPointer().For(1.6);
                Mob by = stage.Bring(Creatures.Goblin, (h.Player.Body.X / TS) - stage.X + 4.5, (h.Player.Body.Y / TS) - stage.Y + 1.5);
                h.For(5.0);
                Check.That(by.State == MobState.Idle, "It has seen nobody.");
                h.Player.Bag.Put(Bag.FirstGear + 3, ItemStack.Empty);
            }
        }
        if (Wanted("44", "4b"))
        {
            stage.Hollow("/go meadow", Tiles.SkyGrass, Tiles.None, Tiles.None);
            if (Wanted("4b"))
            {
                // Whoever flees looks where they run (decision 0273).
                stage.Stand(-4, 0.5);
                stage.Bring(Creatures.RootlingBeet, 0.6, 0.4);
                stage.Bring(Creatures.RootlingBeet, 2.4, -1.2);
                stage.Bring(Creatures.RootlingCarrot, 2.8, 1.6);
                film.Scene("4b-they-run");
                h.For(0.8);
                stage.WalksAfter(9);
                h.For(0.8);
            }
            Walks("44-rootlings", -5, 18, (Creatures.Rootling, 0.4, 0.6), (Creatures.RootlingCarrot, 3.6, -0.8), (Creatures.RootlingBeet, 4.4, 1.8));
        }
    }
}
