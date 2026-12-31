// Some of the swords there is only one of, found as a player finds them (decision 0238; RelicPlaceTests holds the rules): pulled out of a hive, and out of the sand; and in the chest where the rails of the old mine end (build/shots/relics/places/<scene>/). SANDBOX_FILM=1 makes a film to send of
// it, SANDBOX_SCENES the scenes that begin with what it says.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class RelicPlaceFilmTests
{
    static readonly Keys[] walking = [Keys.W, Keys.A, Keys.S, Keys.D];

    [GpuTest]
    public static void SomebodyFindsThem(Renderer2D renderer)
    {
        var v = new SiteFilmTests.Visit(renderer, 3, "relics", "places");
        using Film film = v.Film;
        Hands h = v.H;
        GameSession s = v.Session;

        if (v.Rolls("01"))
        {
            v.In("bees");
            (int X, int Y) hive = v.Of("Q")[0];
            v.Stand(hive.X - 3.5, hive.Y + 2.6);
            film.Scene("01-hive");
            h.For(1.4);
            Check.That(h.WalkTo(hive.X + 0.5, hive.Y + 1.6), "One can go up to the hive.");
            h.For(1.2).Tap(Keys.E).For(2.6);
            Check.That(s.Player.Bag.CountInSlots(Items.Honeysting) == 1, "It is pulled out.");
            // And off, with the bees behind.
            for (int k = 0; k < 110; k++) h.WalkTowards(hive.X + 9, hive.Y + 3);
            h.Up(walking).For(0.8);
        }
        if (v.Rolls("02"))
        {
            v.In("beach");
            (int X, int Y) sand = Nearest.Tile((int)(s.Player.Body.X / World.TS), (int)(s.Player.Body.Y / World.TS), 48, (x, y) => s.World.GetTile(TileLayer.Object, x, y) == Tiles.SandSword)!.Value;
            v.Stand(sand.X - 5.5, sand.Y - 0.4);
            film.Scene("02-sand");
            h.For(1.2);
            Check.That(h.WalkTo(sand.X - 0.8, sand.Y + 0.6), "One can go up to it.");
            h.For(1.2).Tap(Keys.E).For(3.2);
            Check.That(s.Player.Bag.CountInSlots(Items.Whalebone) == 1 && s.World.GetTile(TileLayer.Object, sand.X, sand.Y) == Tiles.None, "It is pulled out of the sand.");
            h.Hold(Items.Whalebone).PointAt((sand.X + 5) * World.TS, (sand.Y + 1) * World.TS).Button().For(2.2).Button(false).RestPointer().For(0.8);
        }
        if (v.Rolls("03"))
        {
            v.In("old-mine");
            (int X, int Y) chest = v.Of("1")[0];
            (double x, double y) = v.Beside(chest.X, chest.Y);
            v.Stand(x, y);
            film.Scene("03-mine");
            // (A click on it: E takes what is nearest, and that may be the cart beside it.)
            h.For(1.0).PointAtTile(chest.X, chest.Y).For(0.2).Click().For(2.4);
            Check.That(s.Chests.In(chest.X, chest.Y) is { } holds && holds.Slots.Any(static i => i.Item == Items.Railcutter), "It lies in the chest where the rails end.");
            h.Tap(Keys.R).For(1.2).Tap(Keys.Escape).For(0.5);
        }
    }
}
