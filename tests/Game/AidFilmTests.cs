// The useful things for iron and steel as they are used (decision 0286): a short scene each (build/shots/aids/film/<scene>/). SANDBOX_SCENES=02,05 makes those alone; to be watched by somebody.

using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class AidFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void EachAsItIsUsed(Renderer2D renderer)
    {
        GameSession s = NewGame.Start(1);
        using var film = new Film(renderer, s, false, ["aids", "film"]) { Bars = false };
        var show = new Showing(s, film);
        Hands h = film.Hands;
        void Set(TileLayer layer, int x, int y, string tile) => s.World.SetTile(layer, show.Stage.X + x, show.Stage.Y + y, tile.Length == 0 ? Tiles.None : Tiles.Named(tile)!.Id);

        show.Open("01-spyglass", "strand", "drift-sand", () =>
        {
            show.Has(Items.Spyglass);
            show.Stand(0, 0);
            h.PointAtScreen(Hands.Width - 30, Hands.Height / 2);
            show.Films("01-spyglass");
            show.Stays(0.4);
            h.Button(true);
            show.Stays(1.3);
            // (Slowly round by the top of the window to the other side.)
            for (int k = 0; k <= 90; k++)
            {
                double a = Math.PI * k / 90;
                h.PointAtScreen((int)(Hands.Width * (0.5 + 0.48 * Math.Cos(a))), (int)(Hands.Height * (0.5 - 0.48 * Math.Sin(a)))).Frame();
            }
            show.Stays(0.9);
            h.Button(false);
            show.Stays(0.9);
        });
        show.Cave("02-grapnel", () =>
        {
            // A chasm, a wall on its far side, and a pillar of rock off to one side half way over.
            for (int y = -5; y <= 5; y++)
                for (int x = -3; x <= 5; x++)
                {
                    Set(TileLayer.Object, x, y, "");
                    Set(TileLayer.Ground, x, y, "");
                }
            show.Rock("mossrock-wall", -1, -5, 1, -4);
            show.Rock("mossrock-wall", 7, -4, 8, 4);
            for (int x = -2; x <= 2; x++) Set(TileLayer.Ground, x, -3, "loam");
            foreach ((int x, int y) in new[] { (-5, -3), (-5, 3), (6, -3), (6, 3), (2, -3) }) Set(TileLayer.Object, x, y, "torch");
            show.Has(Items.Grapnel);
            show.Stand(-4.5, 1);
            show.Films("02-grapnel");
            show.Stays(0.5);
            void Throws(double x, double y, double then)
            {
                h.PointAt(show.Stage.X + x, show.Stage.Y + y).Button(true).For(0.06).Button(false);
                show.Stays(then);
            }
            Throws(7.5, 1.4, 0.50);
            Throws(0.5, -3.6, 1.3);
            Throws(7.5, -1, 1.5);
        });
        show.Cave("03-ore-hammer", () =>
        {
            foreach ((int x, int y, string lump) in new[] { (-2, 0, "copper-lump-moss-great"), (2, 1, "copper-lump-moss-middling"), (4, 0, "copper-lump-moss-great"), (8, 1, "copper-lump-moss-small") })
            {
                ushort tile = Tiles.Named(lump)!.Id;
                for (int k = 0; k < Tiles.Of(tile).Wide; k++) s.World.SetTile(TileLayer.Object, show.Stage.X + x + k, show.Stage.Y + y, tile, Tiles.Of(tile).Wide > 1 ? Tiles.PartState(tile, k, 0) : (byte)0);
            }
            show.Has(Items.OreHammer);
            show.Stand(-4, 0.6);
            show.Films("03-ore-hammer");
            foreach ((int x, int y) in new[] { (-2, 0), (2, 1), (4, 0), (8, 1) })
            {
                for (int k = 0; k < 120 && h.Player.Body.X / TS < show.Stage.X + x - 0.75; k++) show.Goes((Keys.D, 1.0 / 60));
                h.PointAt(show.Stage.X + x + 0.5, show.Stage.Y + y + 0.5).Button(true).For(0.1).Button(false);
                show.Stays(0.62);
            }
        });
        show.Open("04-runners-belt", "strand", "drift-sand", () =>
        {
            show.Wears(Items.RunnersBelt);
            show.Stand(-9, 0);
            show.Films("04-runners-belt");
            show.Goes((Keys.D, 3.4));
            show.Stays(0.3);
        });
        show.Open("05-kite-shield", "quiet-isle", "sky-grass", () =>
        {
            show.Wears(Items.KiteShield);
            show.Stand(0, 0);
            show.Come("goblin", (2.0, -0.4), (-2.2, 0.5), (0.4, 2.2));
            int stopped = 0;
            void Stops(TrinketMoment what, double _, double __) => stopped += what == TrinketMoment.ShieldStops ? 1 : 0;
            s.Trinkets.Told += Stops;
            show.Films("05-kite-shield");
            for (int k = 0; k < 60 * 9 && stopped < 2; k++) show.Stays(1.0 / 60);
            show.Stays(0.7);
            s.Trinkets.Told -= Stops;
        });
        show.Cave("06-night-boots", () =>
        {
            for (int y = -9; y <= 9; y++)
                for (int x = -14; x <= 14; x++)
                    if (Tiles.Of(s.World.GetTile(TileLayer.Object, show.Stage.X + x, show.Stage.Y + y)).Light != null) Set(TileLayer.Object, x, y, "");
            Set(TileLayer.Object, -9, -2, "torch");
            show.Wears(Items.NightBoots);
            show.Stand(-8, 0);
            show.Films("06-night-boots");
            show.Goes((Keys.D, 3.0));
            show.Goes((Keys.A, 1.0));
        });
        show.Cave("07-dowsing-rod", () =>
        {
            foreach ((int x, int y) in new[] { (-3, -3), (3, 2), (4, 2), (11, -1), (11, 0) }) Set(TileLayer.Wall, x, y, "mossrock-copper-wall");
            show.Has(Items.DowsingRod);
            show.Stand(-7, 0);
            h.PointAtScreen(Hands.Width - 30, Hands.Height / 2).Button(true);
            show.Films("07-dowsing-rod");
            show.Goes((Keys.D, 3.6));
            h.Button(false);
            show.Stays(0.3);
        });
        show.Open("08-chest-bell", "strand", "drift-sand", () =>
        {
            show.Has(Items.None, 0);
            h.Player.Bag.Put(2, new ItemStack(Items.ChestBell, 1));
            Chests.Lay(s.World, show.Stage.X + 7, show.Stage.Y, 0);
            show.Stand(-7, 0.6);
            show.Films("08-chest-bell");
            show.Stays(1.0);
            show.Goes((Keys.D, 2.7));
            show.Stays(1.2);
            h.Player.Bag.Put(2, default);
        });
        show.Open("09-big-flask", "quiet-isle", "sky-grass", () =>
        {
            show.Rock("mossrock-wall", -2, -3, 3, -2);
            Set(TileLayer.Wall, 1, -2, "spring-wall");
            show.Has(Items.BigFlask);
            show.Stand(-1.4, -0.2);
            h.Player.Health = 30;
            h.PointAt(show.Stage.X + 0.2, show.Stage.Y + 0.6);
            show.Films("09-big-flask");
            for (int k = 0; k < 2; k++)
            {
                h.Player.Health = 20;
                h.Button(true).For(0.05).Button(false).For(1.0);
            }
            h.Down(Keys.D).For(0.44).Up(Keys.D);
            h.PointAt(show.Stage.X + 1.5, show.Stage.Y - 1.5).Button(true).For(0.05).Button(false).For(1.3);
        });
        show.Open("10-silver-bandage", "quiet-isle", "sky-grass", () =>
        {
            show.Has(Items.SilverBandage, 5);
            show.Stand(-2, 0);
            show.Come("pitcher", (3, 0.2));
            h.Player.Health = 55;
            h.PointAt(show.Stage.X + 1, show.Stage.Y + 0.5).Down(Keys.D).For(0.1).Up(Keys.D);
            show.Films("10-silver-bandage");
            // (It spits; they are poisoned; they bind it; and what it spits after that does nothing but hit.)
            for (int k = 0; k < 60 * 8 && !h.Player.Ails(Ailment.Poisoned); k++) show.Stays(1.0 / 60);
            show.Stays(0.9);
            h.Button(true).For(0.05).Button(false);
            show.Stays(4.2);
        });
        // And all that is drunk, eaten or bound on is seen in the hand now.
        show.Open("11-in-the-hand", "quiet-isle", "sky-grass", () =>
        {
            show.Stand(0, 0);
            h.PointAt(show.Stage.X + 1, show.Stage.Y + 0.5).Down(Keys.D).For(0.1).Up(Keys.D);
            bool films = false;
            foreach ((string what, double x, double y) in new[] { ("bandage", 1.5, 0.3), ("tea-flask", -1.5, 0.3), ("apple", 0.0, 2.0), ("honey", 1.5, 0.3), ("tonic", 0.0, 2.0), ("fish-soup", -1.5, 0.3) })
            {
                show.Has(Items.Named(what)!.Id, 2);
                h.Player.Health = 30;
                h.PointAt(show.Stage.X + x, show.Stage.Y + y);
                if (!films) show.Films("11-in-the-hand");
                films = true;
                h.Button(true).For(0.05).Button(false).For(0.75);
            }
        });
        film.Cut();
    }
}
