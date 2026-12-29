// A film of keeping things (milestone 28; decisions 0207 and 0208), in a small home, played in the window: two chests set down in the row that stands there; one opened, filled, and a logo chosen for its lid; all that was carried home put away at a stroke, into every chest that holds some of the same; and floors made at the workbench of what lies in them.
// build/shots/home/film/.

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

public static partial class HomeFilmTests
{
    const int First = Bag.FirstChest;

    /// <summary>A room of timbered walls on a floor of boards, so broad and deep, lit by torches along its walls, in rock.</summary>
    internal static World House(int wide, int deep, string floor = "pine-floor")
    {
        const int round = 7;
        World world = new TextMap([.. Enumerable.Range(0, deep + 2 * round).Select(_ => new string(':', wide + 2 * round))]).ToWorld(-round, -round);
        for (int y = -round; y < deep + round; y++)
            for (int x = -round; x < wide + round; x++)
                if (x < 0 || y < 0 || x >= wide || y >= deep) world.SetTile(TileLayer.Wall, x, y, x < -1 || y < -1 || x > wide || y > deep ? Tiles.StoneWall : Tiles.TimberWall);
                else world.SetTile(TileLayer.Floor, x, y, Tiles.Named(floor)!.Id);
        return world;
    }

    [GpuTest]
    public static void KeepingThings(Renderer2D renderer)
    {
        World world = House(15, 9);
        foreach ((int x, int y) in new[] { (0, 0), (7, 0), (14, 0), (0, 5), (14, 5), (3, 8), (11, 8) }) world.SetTile(TileLayer.Object, x, y, Tiles.Torch);
        world.SetTile(TileLayer.Object, 3, 3, Tiles.Workbench);
        // The row that stands there: oak, pine, copper and driftwood, each with something in it and its logo.
        (string Kind, int X, string Logo, (ushort, int)[] Has)[] row =
        [
            ("oak", 1, "log", [(Items.Wood, 60), (Items.Named("pine-wood")!.Id, 24)]), ("pine", 3, "rock", [(Items.Stone, 80)]), ("copper", 5, "bar", [(Items.CopperOre, 30), (Items.Coal, 12), (Items.IronOre, 9)]), ("drift", 12, "fish", [(Items.FirstFish, 3)]),
        ];
        int Logo(string name) => Array.FindIndex(Logos.All, l => l.Name == name) + 1;
        foreach ((string kind, int x, string logo, _) in row) HomeChestTests.SetDown(world, Tiles.Named(kind + "-chest")!.Id, x, 1, Logo(logo));
        var play = new Play(world, (7, 4));
        foreach ((_, int x, _, (ushort Item, int Count)[] has) in row)
        {
            play.Session.Chests.Use(x, 1);
            for (int i = 0; i < has.Length; i++) play.Session.Chests.In(x, 1)!.Slots[i] = new ItemStack(has[i].Item, has[i].Count);
            play.Session.Chests.Shut();
        }
        using var film = new Film(renderer, play.Session, false, ["home", "film"]) { Step = Film.Watched ? Film.Every : 20 };
        Hands h = film.Hands;
        Bag bag = h.Player.Bag;
        film.Cut();
        Bags((Items.Named("cherry-chest")!.Id, 1), (Items.Named("steel-chest")!.Id, 1), (Items.StonePick, 1));
        h.RestPointer().For(1.2);

        // Two more set down beside them.
        film.Scene("01-two-chests");
        h.For(0.5);
        Goes(8.5, 3.2);
        h.Hold(Items.Named("cherry-chest")!.Id).PointAtTile(8, 1).For(0.5).Click().For(0.5);
        Check.Equal(Tiles.Named("cherry-chest")!.Id, world.GetTile(TileLayer.Object, 9, 1), "It is set down over two tiles.");
        h.Hold(Items.Named("steel-chest")!.Id).PointAtTile(10, 1).For(0.5).Click().For(0.9);
        Check.Equal(Tiles.Named("steel-chest")!.Id, world.GetTile(TileLayer.Object, 11, 1), "And so is the other.");

        // The first is opened and filled, and a logo chosen for it.
        h.Hold(Items.StonePick).PointAtTile(9, 1).For(0.2);
        bag.Put(12, new ItemStack(Items.Named("ruby")!.Id, 3));
        bag.Put(13, new ItemStack(Items.Named("sapphire")!.Id, 2));
        bag.Put(14, new ItemStack(Items.Pearl, 4));
        film.Scene("02-a-logo");
        film.Pointer = true;
        h.For(0.3).Tap(Keys.E).For(0.9);
        Check.That(h.Interface.AtChest, "E opens it.");
        foreach (int slot in new[] { 12, 13, 14 })
        {
            Moves(h.Layout.Slots[slot]);
            h.ClickAt(h.Layout.Slots[slot], shift: true).For(0.25);
        }
        Moves(h.Layout.ChestLogo);
        h.For(0.5).ClickAt(h.Layout.ChestLogo).For(0.5);
        foreach (string passes in new[] { "leaf", "mug", "flame", "gem" }) Moves(h.Layout.LogoWells[Logo(passes)]);
        h.For(0.4).ClickAt(h.Layout.LogoWells[Logo("gem")]).For(0.9);
        Check.Equal(Logo("gem"), h.Session.Chests.Logo, "The gem is chosen.");
        h.Tap(Keys.E).For(1.3);
        film.Pointer = false;

        // All that was carried home, put away at a stroke.
        film.Cut();
        Bags((Items.IronPick, 1), (Items.Torch, 30));
        (string Item, int Count)[] carried =
        [
            ("wood", 48), ("stone", 77), ("copper-ore", 31), ("ruby", 4), ("coal", 26), ("pine-wood", 17), ("iron-ore", 22), ("pearl", 1), ("stone", 40), ("sapphire", 2),
        ];
        for (int i = 0; i < carried.Length; i++) bag.Put(10 + i, new ItemStack(Items.Named(carried[i].Item)!.Id, carried[i].Count));
        bag.Put(20, new ItemStack(Items.FirstFish, 1));
        play.Stand(7.5, 7.4);
        h.RestPointer().For(1);
        film.Scene("03-put-away");
        h.For(0.3);
        Goes(7.0, 4.2);
        h.For(0.2).Tap(Keys.Q).For(2.4);
        Check.That(Enumerable.Range(10, 11).All(i => bag[i].IsEmpty), "All of it is put away.");

        // And made into something at the workbench.
        film.Cut();
        play.Stand(2.3, 4.3);
        h.PointAtTile(3, 3).For(1);
        film.Scene("04-of-what-is-there");
        film.Pointer = true;
        h.For(0.3).Tap(Keys.E).For(0.8);
        RecipeKind floors = Recipes.All.Single(r => r.Makes == "pine-floor");
        h.Interface.LayoutFor(h.Wide, h.High);
        while (!h.Layout.RecipeShown(floors.Id)) h.PointAtScreen(h.Layout.CraftingPanel.CenterX, h.Layout.CraftingPanel.Y + 60).Turn(-1).For(0.12);
        Moves(h.Layout.RecipeWells[floors.Id]);
        h.ClickAt(h.Layout.RecipeWells[floors.Id]).For(0.6);
        Moves(h.Layout.MakeButtons[1]);
        h.ClickAt(h.Layout.MakeButtons[1]).For(1.1).ClickAt(h.Layout.MakeButtons[1]).For(1.4);
        Check.That(bag.CountOf(Items.Named("pine-floor")!.Id) > 0, "Floors of pine, of the wood in the oak chest.");
        h.Tap(Keys.Escape).For(0.8);
        film.Cut();

        void Bags(params (ushort Item, int Count)[] with)
        {
            for (int i = 0; i < Bag.Slots; i++) bag.Put(i, i < with.Length ? new ItemStack(with[i].Item, with[i].Count) : ItemStack.Empty);
        }

        // Walks to a place in tiles, as near as makes no difference.
        void Goes(double x, double y)
        {
            for (int k = 0; k < 240; k++)
            {
                double dx = x - h.Player.Body.X / World.TS, dy = y - h.Player.Body.Y / World.TS, far = Math.Sqrt(dx * dx + dy * dy);
                if (far < 0.12) break;
                double push = Math.Min(1, far * 2);
                h.LeftStick(dx / far * push, dy / far * push).Frame();
            }
            h.LeftStick(0, 0).Frame();
        }

        // The pointer goes over to a place in the window, as a hand moves it.
        void Moves(Rect to)
        {
            (double x0, double y0) = (h.Mouse.X, h.Mouse.Y);
            const int frames = 16;
            for (int k = 1; k <= frames; k++)
            {
                double t = k / (double)frames, e = t * t * (3 - 2 * t);
                h.PointAtScreen(x0 + (to.CenterX - x0) * e, y0 + (to.CenterY - y0) * e).Frame();
            }
        }
    }
}
