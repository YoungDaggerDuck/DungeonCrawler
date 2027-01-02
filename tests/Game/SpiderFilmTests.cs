// The spiders, the hare with antlers and the small cloud, filmed in the real window (decisions 0268 and 0269), a scene each, where they live and doing what they do to somebody who plays with keys and the pointer: build/shots/spiders/film/<scene>/. As FoeFilmTests', four frames a second in a run of all tests; to send,
// SANDBOX_FILM=1, then tools/film.sh build/shots/spiders/film spiders.mp4. SANDBOX_SCENES=49,52 makes those alone.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class SpiderFilmTests
{
    const int TS = World.TS;
    static readonly string only = Environment.GetEnvironmentVariable("SANDBOX_SCENES") ?? "";
    static bool Wanted(params string[] scenes) => only.Length == 0 || scenes.Any(scene => only.Split(',').Contains(scene[..2]));

    [GpuTest]
    public static void WhereEachOfThemLives(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(1);
        using var film = new Film(renderer, session, false, ["spiders", "film"]);
        var stage = new FightStage(film, session);
        Hands h = film.Hands;

        // To a pond in the moss: the tile of its left bank that is in the middle of it, up and down, and how broad it is from there.
        (int X, int Y, int Wide) Pond()
        {
            film.Cut();
            h.Say("/go start").For(2).Say("/go pond").For(11);
            bool Water(int x, int y) => h.World.GetTile(TileLayer.Ground, x, y) is var g && g != Tiles.None && Tiles.IsEdge[g];
            (int px, int py) = (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));
            (int X, int Y, int Wide) best = default;
            for (int y = py - 40; y <= py + 40; y++)
                for (int x = px - 40; x <= px + 40; x++)
                {
                    int wide = 0;
                    while (wide < 20 && Water(x + 1 + wide, y)) wide++;
                    if (wide > best.Wide && !Water(x, y)) best = (x, y, wide);
                }
            Check.That(best.Wide >= 4, $"There is a pond ({best.Wide} tiles broad).");
            // (With room on both its banks, and on them nothing that stops anybody.)
            for (int y = -4; y <= 4; y++)
                for (int x = -7; x <= best.Wide + 7; x++)
                {
                    int out_ = x <= 0 ? -x : x - best.Wide - 1;
                    (int tx, int ty) = (best.X + x, best.Y + y);
                    if (Water(tx, ty) || out_ + Math.Abs(y) * 0.7 + Math.Sin(x * 1.1 + y) > 7) continue;
                    h.World.SetTile(TileLayer.Wall, tx, ty, Tiles.None);
                    if (Tiles.NoFooting(h.World.GetTile(TileLayer.Ground, tx, ty))) h.World.SetTile(TileLayer.Ground, tx, ty, Tiles.Loam);
                    if (Collision.At(h.World, tx, ty) != Layers.None) h.World.SetTile(TileLayer.Object, tx, ty, Tiles.None);
                }
            foreach ((int x, int y) in new[] { (-2, -2), (-3, 2), (0, 4), (2, -4), (best.Wide - 1, -4), (best.Wide, 4), (best.Wide + 2, -1), (best.Wide + 3, 2) }) if (!h.World.IsWall(best.X + x, best.Y + y) && !Water(best.X + x, best.Y + y)) h.World.SetTile(TileLayer.Object, best.X + x, best.Y + y, Tiles.Torch);
            stage.Alone();
            return best;
        }

        Mob? Nearest() => session.Mobs.All.Where(m => m.Alive).OrderBy(m => Math.Abs(m.Body.X - h.Player.Body.X) + Math.Abs(m.Body.Y - h.Player.Body.Y)).FirstOrDefault();

        if (Wanted("49"))
        {
            stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
            stage.Stand(-6, 0.5);
            stage.Bring(Creatures.CaveSpider, 0.4, 0.2);
            film.Scene("49-cave-spiders");
            h.For(2.2).Down(Keys.D);
            h.Until(() => session.Mobs.All.Any(m => m.State != MobState.Idle), 6);
            h.Up(Keys.D).For(0.9);
            stage.Bring(Creatures.CaveSpider, 3.5, -1.8).Health = 40;
            stage.Fights(30);
            h.For(1.6);
        }
        if (Wanted("50"))
        {
            stage.Hollow("/go navy-marble-hall", Tiles.Named("sky-navy-marble")!.Id, Tiles.Named("navy-marble-wall")!.Id, Tiles.None);
            stage.Stand(-5, 0.8);
            stage.Bring(Creatures.WhiteWeaver, 3.4, 0.2);
            film.Scene("50-white-weaver");
            h.For(4.2);
            stage.Fights(40);
            h.For(1.8);
        }
        if (Wanted("52", "55", "56", "57"))
        {
            stage.Hollow("/go meadow", Tiles.SkyGrass, Tiles.None, Tiles.None);
            if (Wanted("52"))
            {
                // Flowers; and some of them are not.
                stage.Stand(-5.5, 0.6);
                foreach ((double x, double y, ushort kind) in new[] { (-3, 1, Tiles.Flowers), (-2, -1, Tiles.WhiteFlowers), (1, 2, Tiles.Flowers), (2, -2, Tiles.WhiteFlowers), (3, 1, Tiles.Flowers), (-1, 3, Tiles.WhiteFlowers), (4, -1, Tiles.Flowers) })
                    h.World.SetTile(TileLayer.Object, stage.X + (int)x, stage.Y + (int)y, kind);
                stage.Bring(Creatures.PetalSpiderGold, 0.2, 0.5);
                stage.Bring(Creatures.PetalSpiderWhite, 1.6, -0.6);
                stage.Bring(Creatures.PetalSpiderViolet, 2.6, 2.4);
                film.Scene("52-petal-spiders");
                h.For(1.6).Down(Keys.D);
                h.Until(() => session.Mobs.All.Any(m => m.State != MobState.Idle), 6);
                h.Up(Keys.D).For(0.5);
                stage.Fights(20);
                h.Down(Keys.D);
                h.Until(() => session.Mobs.All.Any(m => m.Alive && m.State != MobState.Idle), 3);
                h.Up(Keys.D);
                stage.Fights(20);
                h.For(1.4);
            }
            if (Wanted("55"))
            {
                stage.Stand(-5, 0.5);
                stage.Bring(Creatures.Wolpertinger, 0.8, -0.6);
                film.Scene("55-wolpertinger");
                h.For(5.0);
                stage.Fights(34);
                h.For(1.6);
            }
            if (Wanted("56"))
            {
                stage.Stand(-3, 0.5);
                foreach ((int x, int y) in new[] { (-4, 2), (-1, -1), (0, 2) }) h.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.Torch);
                Mob cloud = stage.Bring(Creatures.Drizzle, 3.6, -0.6);
                film.Scene("56-drizzle");
                // They stand and wonder; the first bolt has them; of the next they have learnt to go.
                h.Until(() => cloud.State == MobState.Attack && cloud.StateTime > 1.4, 12);
                h.For(0.8);
                for (int k = 0; k < 2; k++)
                {
                    h.Until(() => cloud.State == MobState.Attack && cloud.StateTime > 0.62, 9);
                    h.Down(k == 0 ? Keys.D : Keys.A).For(1.0).Up(k == 0 ? Keys.D : Keys.A);
                }
                stage.Fights(20);
                h.For(3.0);
            }
            if (Wanted("57"))
            {
                // What one gets of these two: an antler to throw, and rain in a bottle over what was cut.
                stage.Stand(-1.5, 0.5);
                foreach ((int x, int y) in new[] { (1, 0), (2, 1), (1, 2), (3, 0), (2, -1), (3, 2) }) h.World.SetTile(TileLayer.Object, stage.X + x, stage.Y + y, Tiles.Named(x % 2 == 0 ? "cut-fern" : "cut-grass")!.Id);
                h.Player.Bag.Put(0, new ItemStack(Items.RainBottle, 2));
                h.Player.Bag.Put(1, new ItemStack(Items.Antler, 1));
                film.Scene("57-rain-and-antler");
                h.Tap(Keys.D1).For(0.3);
                h.PointAt(stage.X + 2.2, stage.Y + 1.0).Click().RestPointer().For(8);
                h.Tap(Keys.D2);
                for (int k = 0; k < 3; k++) stage.Bring(Creatures.Goblin, 6.5 + k, -0.6 + 0.7 * k);
                for (int k = 0; k < 12 && Nearest() is { } near; k++) h.PointAt(near.Body.X / TS, near.Body.Y / TS).Click().For(1.15);
                h.For(1.2);
            }
        }
        if (Wanted("51", "54"))
            {
                (int bx, int by, int wide) = Pond();
                void Bank()
                {
                    film.Cut();
                    stage.Alone();
                    h.Player.StandAt((bx - 0.7) * TS, (by + 0.5) * TS);
                    h.Player.Health = h.Player.MaxHealth;
                    h.RestPointer().For(2);
                }
                if (Wanted("51"))
                {
                    Bank();
                    session.Mobs.Spawn(Creatures.Skater, (bx + 1 + wide * 0.6) * TS, (by - 0.5) * TS);
                    session.Mobs.Spawn(Creatures.Skater, (bx + 1 + wide * 0.8) * TS, (by + 1.5) * TS);
                    film.Scene("51-skater");
                    h.For(4.0);
                    // (A bow while they are out on the water, a sword as they come.)
                    h.Tap(Keys.D3);
                    for (int k = 0; k < 4 && Nearest() is { } near; k++) h.PointAt(near.Body.X / TS, near.Body.Y / TS).Click().For(0.95);
                    h.Tap(Keys.D1);
                    stage.Fights(20);
                    h.For(1.6);
                }
                if (Wanted("54"))
                {
                    // Its bubble: through the pond on its bottom.
                    Bank();
                    h.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.AirBubble, 1));
                    film.Scene("54-bubble");
                    h.For(0.8).Down(Keys.D);
                    h.Until(() => h.Player.Body.X > (bx + wide + 2.5) * TS, 14);
                    h.Up(Keys.D).For(1.4);
                    h.Player.Bag.Put(Bag.FirstGear + 3, ItemStack.Empty);
                }
            }
        if (Wanted("53"))
        {
            // Silk, thrown in a ball: three goblins who do not get far.
            stage.Hollow("/go mossdeep", Tiles.Loam, Tiles.MossrockWall, Tiles.Glowcap);
            stage.Stand(-4, 0.5);
            h.Player.Bag.Put(0, new ItemStack(Items.SilkBall, 6));
            h.Player.Bag.Put(1, new ItemStack(Items.StoneSword, 1));
            film.Scene("53-ball-of-silk");
            h.Tap(Keys.D1);
            for (int k = 0; k < 3; k++) stage.Bring(Creatures.Goblin, 4.5 + k, -0.8 + 0.8 * k);
            h.For(0.9);
            for (int k = 0; k < 4 && session.Mobs.All.Where(m => m.Alive && m.BoundFor <= 0).OrderBy(m => Math.Abs(m.Body.X - h.Player.Body.X)).FirstOrDefault() is { } free; k++) h.PointAt(free.Body.X / TS, free.Body.Y / TS).Click().For(0.65);
            h.Tap(Keys.D2);
            stage.Fights(20);
            h.For(1.4);
        }
    }
}
