// A film of the second metals and what is made of them (milestone 27, decisions 0203 to 0205), as somebody meets them: coal dug out of rimstone with a bronze pick, and iron out of slate; a bellows set down beside the furnace, bars of iron and of steel made there, and
// armour of both; gems dug out of deeprock with an iron pick; two rings made at the jeweller's bench and put on; a fight with them; and the charm of lodestone, to which all that lies about comes flying. build/shots/metal/steel/ has a folder for each scene; tools/film.sh joins them.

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

public static class SteelFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void FromCoalToRings(Renderer2D renderer)
    {
        GameSession session = NewGame.Start(18);
        session.Spawning.Quiet = true;
        using var film = new Film(renderer, session, false, ["metal", "steel"]) { Step = Film.Watched ? Film.Every : 30 };
        Hands h = film.Hands;
        World w = h.World;
        Bag bag = h.Player.Bag;
        var story = new OreStory(film);
        film.Cut();
        ushort wood = Items.Named("wood")!.Id;

        // Coal, in rimstone.
        story.Bags((Items.BronzePick, 1), (Items.Arm(ArmKind.Sword, Metal.Bronze), 1), (Items.Torch, 40));
        Wears("bronze");
        (int X, int Y) coal = Comes(out _, Tiles.RimstoneCoal);
        story.Stands(coal, Items.BronzePick);
        film.Scene("01-coal");
        h.For(0.5);
        story.Go(coal.X, coal.Y + 1);
        story.Takes(Tiles.RimstoneCoal, Items.BronzePick, 4);
        Check.That(story.Has(Items.Coal) > 0, "There is coal in rimstone.");

        // Iron, in slate.
        (int X, int Y) iron = Comes(out _, Tiles.SlateIron);
        story.Stands(iron, Items.BronzePick);
        film.Scene("02-iron");
        h.For(0.5);
        story.Go(iron.X, iron.Y + 1);
        story.Takes(Tiles.SlateIron, Items.BronzePick, 4);
        Check.That(story.Has(Items.IronOre) > 0, "And iron in slate.");

        // The bellows, and what it makes.
        story.Bags((Items.BronzePick, 1), (Items.Bellows, 1), (Items.IronOre, 90), (Items.Coal, 99), (wood, 60), (Items.Moss, 40), (Items.Torch, 40));
        story.Smithy();
        w.SetTile(TileLayer.Object, 1, -1, Tiles.Anvil);
        h.For(0.5);
        film.Scene("03-bellows");
        h.For(0.5).Hold(Items.Bellows).PointAtTile(0, -1).For(0.4).Click().For(0.5);
        Check.Equal(Tiles.Bellows, w.GetTile(TileLayer.Object, 0, -1), "The bellows is set down beside the furnace.");
        h.Hold(Items.BronzePick).PointAtTile(-1, -1).For(0.3);
        story.Makes("iron-bar", 10, 2.6);
        story.Makes("iron-bar", 35, 1.4);
        story.Makes("steel-bar", 20, 2.2);
        h.PointAtTile(1, -1).For(0.4);
        story.Makes("iron-pick", 1, 0.9);
        story.Dresses("iron-helmet", "iron-breastplate", "iron-leggings");
        Turns();
        Check.Equal("iron", bag.WornSet?.Name ?? "", "A whole set of iron is made and worn.");
        story.Bags((Items.IronPick, 1), (Items.SteelBar, 40), (wood, 20), (Items.Moss, 20));
        h.PointAtTile(1, -1).For(0.3);
        story.Dresses("steel-helmet", "steel-breastplate", "steel-leggings");
        Turns();
        Check.Equal("steel", bag.WornSet?.Name ?? "", "And one of steel.");

        // Gems, in deeprock.
        story.Bags((Items.IronPick, 1), (Items.Torch, 40));
        (int X, int Y) gem = Comes(out ushort kind, [.. Enumerable.Range(0, Gems.Count).Select(g => (ushort)(Tiles.GemWallFirst + g))]);
        story.Stands(gem, Items.IronPick);
        film.Scene("04-gems");
        h.For(0.5);
        story.Go(gem.X, gem.Y + 1);
        story.Takes(kind, Items.IronPick, 3);
        Check.That(Gems.Names.Sum(g => story.Has(Items.Named(g)!.Id)) > 0, "And gems in deeprock.");

        // Two rings, made and put on in the window.
        story.Bags((Items.IronPick, 1), (Items.Arm(ArmKind.Sword, Metal.Steel), 1), (Items.Named("ruby")!.Id, 2), (Items.Named("moonstone")!.Id, 2), (Items.SteelBar, 12), (Items.Lodestone, 12), (Items.CopperBar, 4), (Items.BronzeBar, 4));
        story.Smithy();
        w.SetTile(TileLayer.Object, -1, -1, Tiles.None);
        w.SetTile(TileLayer.Object, 1, -1, Tiles.GemBench);
        h.Tap(Keys.D9).For(0.5);
        film.Scene("05-rings");
        film.Pointer = true;
        h.PointAtTile(1, -1).For(0.6).Tap(Keys.E).For(0.9);
        Check.That(h.Interface.Crafting, "E at the bench opens its window.");
        foreach (string ring in new[] { "steel-ruby-ring", "steel-moonstone-ring" }) Rings(ring);
        Check.That(bag[Bag.FirstRingSlot].Item == GemRings.Of(0, Metal.Steel) && bag[Bag.FirstRingSlot + 1].Item == GemRings.Of(6, Metal.Steel), "Both are worn, in slots of their own.");
        h.For(0.8);
        Rings("lodestone-charm");
        Check.Equal(140.0, h.Player.MaxHealth, "The moonstone is four hearts more.");
        h.Tap(Keys.Escape).For(0.6);
        film.Pointer = false;

        // A fight.
        film.Cut();
        var stage = new FightStage(film, session);
        stage.Hollow("/go cinderways", Tiles.Ash, Tiles.BasaltWall, Tiles.None);
        bag.Put(0, new ItemStack(Items.Arm(ArmKind.Sword, Metal.Steel), 1));
        h.Player.Health = h.Player.MaxHealth;
        stage.Stand(0, 0.5);
        h.Hold(Items.Arm(ArmKind.Sword, Metal.Steel));
        film.Scene("06-a-fight");
        stage.Meets(0.4, 18, (Creatures.Hornback, 7, 0), (Creatures.Plateback, 5, -3), (Creatures.Plateback, 6, 2.5), (Creatures.Plateback, -6, 2), (Creatures.Mossback, -7, -1));
        h.For(0.8);

        // All that lies about comes to the charm.
        film.Cut();
        stage.Stand(-6, 0.5);
        h.RestPointer().For(1);
        (ushort Item, double X, double Y)[] lies = [(Items.IronOre, -0.5, -2), (Items.Coal, 1, 1.5), (Items.IronOre, 0.5, 0), (Items.Named("ruby")!.Id, 2, -1), (Items.Coal, 3, 2), (Items.Lodestone, 3.5, 0), (Items.IronOre, 5, -2), (Items.Named("sapphire")!.Id, 5.5, 1), (Items.Coal, 6.5, -0.5), (Items.IronOre, 7, 2)];
        foreach ((ushort item, double x, double y) in lies) session.Drops.Spawn(item, 2, (stage.X + x) * TS, (stage.Y + 0.5 + y) * TS);
        h.For(1);
        film.Scene("07-the-charm");
        h.For(0.6);
        h.LeftStick(1, 0).For(2.6).LeftStick(0, 0).For(1.2);
        Check.That(story.Has(Items.IronOre) >= 6, "What lies about comes to whoever wears the charm.");
        film.Cut();

        // Goes to the finest vein there is of these that one can walk up to, and says which it is of.
        (int X, int Y) Comes(out ushort ore, params ushort[] ores)
        {
            (int x, int y, int fine) = story.Finest(ores);
            Check.That(fine > 0, $"There is {Tiles.Of(ores[0]).Title.ToLowerInvariant()} that one can walk up to in a hollow round home.");
            film.Cut();
            h.Say($"/go {x} {y + 3}").For(12);
            ore = w.GetTile(TileLayer.Wall, x, y);
            return (x, y);
        }

        void Wears(string metal)
        {
            string[] pieces = ["helmet", "breastplate", "leggings"];
            for (int i = 0; i < 3; i++) bag.Put(Bag.FirstGear + i, new ItemStack(Items.Named($"{metal}-{pieces[i]}")!.Id, 1));
        }

        // Round once, to be seen from every side.
        void Turns()
        {
            h.PointAtTile(0, 4).For(0.9).PointAtTile(-5, 1).For(0.7).PointAtTile(0, -5).For(0.7).PointAtTile(5, 1).For(0.7).PointAtTile(0, 4).For(0.8);
        }

        // Chooses something in the window, makes it, and puts it on with shift and a click.
        void Rings(string name)
        {
            int recipe = Recipes.Named(name)!.Id;
            h.PointAtScreen(h.Layout.CraftingPanel.CenterX, h.Layout.RecipeBar.CenterY);
            for (int k = 0; k < 20 && !h.Layout.RecipeShown(recipe); k++) h.Turn(h.Layout.RecipeTop > 0 && name == "lodestone-charm" ? 1 : -1).For(0.09);
            Rect well = h.Layout.RecipeWells[recipe];
            h.PointAtScreen(well.CenterX, well.CenterY).For(0.9).Click().For(0.25);
            Rect make = h.Layout.MakeButtons[0];
            h.PointAtScreen(make.CenterX, make.CenterY).For(0.3).Click().For(0.5);
            Rect slot = h.Layout.Slots[bag.SlotOf(Items.Named(name)!.Id)];
            h.PointAtScreen(slot.CenterX, slot.CenterY).For(0.5).Down(Keys.LeftShift).Click().Up(Keys.LeftShift).For(0.7);
        }
    }
}
