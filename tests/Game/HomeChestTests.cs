// The chests for a home (decision 0207; Content's HomeChests.cs and Logos.cs, the simulation's Chests, the interface's Layout.Chest.cs): each is made, set down over two tiles, opened from either and taken up again whole; each holds as many things as its line says, however many rows of it are seen at once; and a
// logo is laid into its lid by whoever owns it, in the chest's own window, and is there however often it is opened, and in a save.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class HomeChestTests
{
    const int First = Bag.FirstChest;

    static Play Beside(ushort chest)
    {
        var play = new Play(new TextMap([.. Enumerable.Repeat(new string('.', 40), 8), new string('.', 12) + "@" + new string('.', 27), .. Enumerable.Repeat(new string('.', 40), 9)]));
        SetDown(play.World, chest, 12, 7);
        play.Step(0.05);
        return play;
    }

    internal static void SetDown(World world, ushort chest, int x, int y, int logo = 0)
    {
        world.SetTile(TileLayer.Object, x, y, chest, Tiles.PartState(chest, 0, 0, logo));
        world.SetTile(TileLayer.Object, x + 1, y, chest, Tiles.PartState(chest, 1, 0));
    }

    static void E(Play p)
    {
        p.Session.Input = p.Session.Input with { InteractPressed = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { InteractPressed = false };
        p.Step(0.4);
    }

    [Test]
    public static void EachIsMadeSetDownAndTakenUpAgain()
    {
        for (int k = 0; k < HomeChests.All.Length; k++)
        {
            HomeChest kind = HomeChests.All[k];
            ushort item = (ushort)(Items.OakChest + k), tile = (ushort)(Tiles.OakChest + k);
            Check.That(Items.Of(item).Name == kind.Name + "-chest" && Items.Of(item).Places == Tiles.Of(tile).Name && Tiles.Of(tile).Drops == Items.Of(item).Name, $"{kind.Title}: the item sets down its tile, and the tile gives the item back.");
            if (kind.Found) Check.That(Recipes.All.All(r => r.Makes != Items.Of(item).Name), $"Nobody makes a {kind.Title.ToLowerInvariant()}: it is found (decision 0212).");
            else if (Recipes.All.Single(r => r.Makes == Items.Of(item).Name) is var recipe)
            Check.That(recipe.Station == kind.Station && recipe.Needs.Contains(kind.Of) && (kind.Bars is not { } bars || recipe.Needs.Contains(bars)), $"{kind.Title} is made of what its line says.");
            Check.That(Tiles.IsChest[tile] && Tiles.IsHomeChest(tile) && Tiles.Of(tile).Room == kind.Room && kind.Room % Bag.Columns == 0 && kind.Room <= Bag.MostChest, $"{kind.Title} holds {kind.Room} things, whole rows of them.");
            Check.That(ItemArt.Paint(item) is { Width: <= 18, Height: <= 18 }, $"{kind.Title} has a picture in the bag.");
        }
        Play p = Beside(Tiles.OakChest);
        p.Give(Items.WoodPick).Hold(Items.WoodPick).Stand(12.5, 8.4).PointAt(12, 7).Use();
        Check.That(p.StepUntil(() => p.World.GetTile(TileLayer.Object, 12, 7) == Tiles.None, 4), "One with nothing in it is taken up with a pick.");
    }

    [Test]
    public static void EachHoldsAsMuchAsItSays()
    {
        for (int k = 0; k < HomeChests.All.Length; k++)
        {
            int room = HomeChests.All[k].Room;
            Play p = Beside((ushort)(Tiles.OakChest + k));
            E(p);
            Bag bag = p.Player.Bag;
            Check.That(p.Session.Chests.Shown && bag.ChestRoom == room, $"{HomeChests.All[k].Title} opens, and has {room} slots.");
            Check.That(bag.Has(First + room - 1) && !bag.Has(First + room), "The last of them is one, and there is none after it.");
            Check.That(bag[First + room].IsEmpty, "What is asked for past the last is nothing.");
            bag.Put(12, new ItemStack(Items.Stone, 7));
            p.Session.Orders.Add(Order.Click(12));
            p.Session.Orders.Add(Order.Click(First + room - 1));
            p.Session.Step();
            Check.Equal(new ItemStack(Items.Stone, 7), bag[First + room - 1], "Something is laid into the last.");
            p.Session.Orders.Add(Order.Click(First + room));
            p.Session.Step();
            Check.That(bag.Lifted.IsEmpty, "A click past the last does nothing.");
            SavedWorld saved = WorldJson.Read(WorldJson.Write(p.Session, 1, Plan.GenVersion, "a test"));
            Chest kept = saved.Chests.All.Single().Chest;
            Check.That(kept.Slots.Length == room && kept.Slots[room - 1].Count == 7, "It is saved, slot and all.");
        }
    }

    [Test]
    public static void OneStandsOverTwoTilesAndIsOneThing()
    {
        var play = new Play(new TextMap([.. Enumerable.Repeat(new string('.', 40), 8), new string('.', 12) + "@" + new string('.', 27), .. Enumerable.Repeat(new string('.', 40), 9)]));
        play.Give(Items.OakChest, 3).Give(Items.WoodPick).Hold(Items.OakChest).Stand(12.5, 8.4);
        play.World.SetTile(TileLayer.Object, 13, 6, Tiles.Torch);
        play.PointAt(12, 6).Use();
        play.Step(0.3);
        Check.Equal(Tiles.None, play.World.GetTile(TileLayer.Object, 12, 6), "With one of its two tiles taken it is not set down at all.");
        play.PointAt(12, 7).Use();
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Object, 12, 7) == Tiles.OakChest, 1), "Where there is room for all of it, it is.");
        Check.Equal(Tiles.OakChest, play.World.GetTile(TileLayer.Object, 13, 7), "It stands over the tile pointed at and the one east of it.");
        Check.Equal(2, play.Player.Bag.CountOf(Items.OakChest), "And one of them is gone from the bag.");
        // Opened from beside either end.
        foreach (double at in (double[])[11.6, 14.3])
        {
            play.Stand(at, 8.0);
            play.Step(0.05);
            Check.That(play.Session.Wild.Chosen.Thing == WildThing.Chest, $"From {at} E is on it.");
            E(play);
            Check.That(play.Session.Chests.Open == (12, 7) && play.Session.Chests.Shown, "It opens, and it is its west tile that is said to be open.");
            E(play);
            play.Step(0.4);
            Check.Equal(0, Chests.LidAt(play.World, 12, 7), "And shuts.");
        }
        // A pick on its east end takes up all of it, once there is nothing in it.
        E(play);
        play.Player.Bag.Put(20, new ItemStack(Items.Stone, 3));
        play.Session.Orders.Add(Order.QuickMove(20));
        play.Session.Step();
        E(play);
        play.Hold(Items.WoodPick).Stand(13.5, 8.4).PointAt(13, 7).Use();
        play.Step(3);
        Check.That(play.World.GetTile(TileLayer.Object, 12, 7) == Tiles.OakChest && play.World.GetTile(TileLayer.Object, 13, 7) == Tiles.OakChest, "With something in it, no pick takes it up.");
        play.Session.Chests.In(12, 7)!.Slots[0] = ItemStack.Empty;
        play.PointAt(13, 7).Use();
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Object, 12, 7) == Tiles.None, 4), "Empty, it goes,");
        Check.Equal(Tiles.None, play.World.GetTile(TileLayer.Object, 13, 7), "and all of it with it.");
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.OakChest) == 3, 3), "One chest is given back, not two.");
    }

    [Test]
    public static void ALogoIsLaidIntoItsLid()
    {
        Check.That(Logos.All.Length + 1 <= Bag.ChestSlots && Logos.All.Length < 32, "Every logo, and none, has a place in the window and a number a tile can keep.");
        Check.That(ObjectArt.LogoNames.SequenceEqual(Logos.All.Select(l => l.Name)), "The pictures of the logos are in the order of their names.");
        Play p = Beside(Tiles.SteelChest);
        Chests chests = p.Session.Chests;
        void Choose(int logo)
        {
            p.Session.Orders.Add(Order.Logo(logo));
            p.Session.Step();
        }
        Choose(4);
        Check.Equal(0, Chests.LogoAt(p.World, 12, 7), "None is laid into a chest that is shut.");
        E(p);
        for (int logo = 1; logo <= Logos.All.Length; logo++)
        {
            Choose(logo);
            Check.That(chests.Logo == logo && chests.Shown, $"{Logos.TitleOf(logo)} is laid into it, and it stands open as before.");
        }
        Choose(Logos.All.Length + 1);
        Choose(-1);
        Check.Equal(Logos.All.Length, chests.Logo, "There are no others.");
        Choose(20);
        for (int k = 0; k < 3; k++)
        {
            E(p);
            Check.That(Chests.LogoAt(p.World, 12, 7) == 20 && Chests.LidAt(p.World, 12, 7) == 0, "Shut again, it is there.");
            E(p);
            Check.That(chests.Logo == 20 && Chests.LidAt(p.World, 12, 7) == Tiles.LidOpen, "And open.");
        }
        Choose(0);
        Check.Equal(0, Chests.LogoAt(p.World, 12, 7), "It is taken out again.");
        // One that was found takes none.
        Play found = Beside(Tiles.SteelChest);
        found.World.SetTile(TileLayer.Object, 12, 7, Tiles.None);
        found.World.SetTile(TileLayer.Object, 13, 7, Tiles.None);
        found.World.SetTile(TileLayer.Object, 12, 7, Tiles.SeaChest);
        E(found);
        found.Session.Orders.Add(Order.Logo(3));
        found.Session.Step();
        Check.That(!found.Session.Chests.TakesLogo && found.Session.Chests.Logo == 0 && Tiles.LidOf(found.World.GetState(TileLayer.Object, 12, 7)) == Tiles.LidOpen, "A chest from the sea takes no logo.");
    }

    [Test]
    public static void ALogoIsChosenInItsWindow()
    {
        Hands h = Opened(Tiles.OakChest);
        Layout layout() => h.Layout;
        Check.That(layout().TakesLogo && !layout().PicksLogo, "Beside its name is a place for its logo.");
        h.ClickAt(layout().ChestLogo).Frame();
        Check.That(layout().PicksLogo && !layout().SlotShown(First), "A click on that brings out the logos, where its things were.");
        h.PointAtScreen(layout().LogoWells[20].CenterX, layout().LogoWells[20].CenterY).Frame();
        Check.Equal(Spot.Logo(20), h.Interface.Hover, "One lies under the pointer,");
        h.ClickAt(layout().LogoWells[20]).Frame().Frame();
        Check.That(!layout().PicksLogo && h.Session.Chests.Logo == 20 && layout().SlotShown(First), "and a click lays it into the lid, and its things are there again.");
        // Left as it was: by Escape, and by its well.
        h.ClickAt(layout().ChestLogo).Frame().Tap(Keys.Escape).Frame();
        Check.That(!layout().PicksLogo && h.Interface.AtChest && h.Session.Chests.Logo == 20, "Escape puts the logos away, and the chest stays open.");
        h.ClickAt(layout().ChestLogo).Frame().ClickAt(layout().ChestLogo).Frame();
        Check.That(!layout().PicksLogo && h.Session.Chests.Logo == 20, "So does a second click on their well.");
        // And with the gamepad: up from its first slot, and on.
        h.Press(Buttons.DPadDown).Press(Buttons.LeftShoulder);
        for (int k = 0; k < 9 && h.Interface.Focus.Index != First; k++) h.Press(Buttons.LeftShoulder);
        h.Press(Buttons.DPadUp);
        Check.Equal(new Spot(SpotKind.ChestLogo), h.Interface.Focus, "Up from the chest's first slot is its logo.");
        h.Press(Buttons.A);
        Check.That(layout().PicksLogo && h.Interface.Focus == Spot.Logo(20), "A brings out the logos, on the one it has.");
        h.Press(Buttons.DPadRight).Press(Buttons.A).Frame();
        Check.That(!layout().PicksLogo && h.Session.Chests.Logo == 21 && h.Interface.Focus == new Spot(SpotKind.ChestLogo), "The next one, and it is laid in.");
        h.Press(Buttons.A).Press(Buttons.B).Frame();
        Check.That(!layout().PicksLogo && h.Interface.AtChest, "B puts them away as Escape does.");
        // None.
        h.ClickAt(layout().ChestLogo).Frame().ClickAt(layout().LogoWells[0]).Frame().Frame();
        Check.Equal(0, h.Session.Chests.Logo, "And the first of them is none.");
    }

    static Hands Opened(ushort chest, ArtLibrary? art = null, int wide = Hands.Width, int high = Hands.Height)
    {
        Hands h = ChestWindowTests.Beside(Tiles.None, 0, art, wide, high);
        (int px, int py) = ((int)Math.Floor(h.Player.Body.X / World.TS), (int)Math.Floor(h.Player.Body.Y / World.TS));
        SetDown(h.World, chest, px + 1, py);
        return h.For(0.1).Tap(Keys.E).For(0.6);
    }

    [Test]
    public static void OneWithMoreRowsThanAreSeenIsScrolled()
    {
        Hands h = Opened(Tiles.SteelChest);
        Check.That(h.Interface.AtChest && h.Layout.ChestRoom == 80, "A chest bound in steel has eight rows.");
        Bag bag = h.Player.Bag;
        Rect first = h.Layout.Slots[First];
        Check.That(h.Layout.SlotShown(First + 29) && !h.Layout.SlotShown(First + 30), "Three of them are seen.");
        h.PointAtScreen(first.CenterX, first.CenterY).Turn(-1).Frame();
        Check.Equal(1, h.Layout.ChestTop, "The wheel over it goes down a row.");
        Check.That(h.Interface.Hover == Spot.Slot(First + 10), "What lies under the pointer now is the first of the second row.");
        for (int k = 0; k < 9; k++) h.Turn(-1).Frame();
        Check.Equal(5, h.Layout.ChestTop, "No further than the last three.");
        bag.Put(14, new ItemStack(Items.Wood, 9));
        h.ClickAt(h.Layout.Slots[14]).Frame().ClickAt(h.Layout.Slots[First + 79]).Frame();
        Check.Equal(9, bag[First + 79].Count, "Something is laid into the very last.");
        // The gamepad's focus goes through all of them, and they are scrolled as it goes.
        h.Press(Buttons.DPadDown).Press(Buttons.LeftShoulder);
        for (int k = 0; k < 9 && h.Interface.Focus.Index != First; k++) h.Press(Buttons.LeftShoulder);
        Check.Equal(Spot.Slot(First), h.Interface.Focus, "The shoulder goes to the chest's first slot.");
        for (int k = 0; k < 7; k++)
        {
            h.Press(Buttons.DPadDown);
            Check.That(h.Interface.Focus == Spot.Slot(First + 10 * (k + 1)) && h.Layout.SlotShown(h.Interface.Focus.Index), $"Down, it is on row {k + 2}, and that is seen.");
        }
        h.Press(Buttons.DPadDown);
        Check.That(!Bag.IsChest(h.Interface.Focus.Index), "And from the last it goes on into the bag.");
        // One of wood after it has three rows and no more.
        h.Tap(Keys.E).For(0.6);
        (int px, int py) = ((int)Math.Floor(h.Player.Body.X / World.TS), (int)Math.Floor(h.Player.Body.Y / World.TS));
        h.World.SetTile(TileLayer.Object, px + 1, py, Tiles.None);
        SetDown(h.World, Tiles.OakChest, px + 1, py);
        h.For(0.1).Tap(Keys.E).For(0.6);
        Check.That(h.Layout.ChestRoom == 30 && h.Layout.ChestTop == 0 && !h.Layout.SlotShown(First + 30), "A chest of oak opened after it is not scrolled.");
    }

    [Test]
    public static void ARowOfThemStandsSideBySide()
    {
        for (int k = 0; k < HomeChests.All.Length; k++)
            for (int number = 0; number < ObjectArt.Pictures((ushort)(Tiles.OakChest + k)); number++)
            {
                Picture picture = ObjectArt.Paint((ushort)(Tiles.OakChest + k), number);
                bool west = number % 2 == 0;
                (int first, int last) = Columns(picture.Colour);
                if (first < 0) continue;
                // (One of the far lands that nobody has opened stands alone, and has snow, stones or small mushrooms lying about its foot.)
                int about = number >= ObjectArt.Pictures((ushort)(Tiles.OakChest + k)) - 2 * (FoundChests.All.Length - FoundChests.Of("whitefell")) ? 4 : 0;
                Check.That(first - picture.OriginX >= -World.TS / 2 - about && last - picture.OriginX < World.TS / 2 + about, $"{HomeChests.All[k].Title}, picture {number}: its {(west ? "west" : "east")} half is no broader than its tile ({first - picture.OriginX} to {last - picture.OriginX} from its middle).");
                Check.That(west ? last - picture.OriginX == World.TS / 2 - 1 : first - picture.OriginX == -World.TS / 2, "And it reaches to where it meets the other.");
            }
        static (int First, int Last) Columns(PixelCanvas of)
        {
            (int first, int last) = (-1, -1);
            for (int x = 0; x < of.Width; x++)
                for (int y = 0; y < of.Height; y++)
                    if (of.GetPixel(x, y).A > 0) (first, last) = (first < 0 ? x : first, x);
            return (first, last);
        }
    }

    // Which picture each of its tiles shows is told by both of them.
    [Test]
    public static void ItsTwoHalvesShowTheSame()
    {
        World world = new TextMap([.. Enumerable.Repeat(new string('.', 12), 6)]).ToWorld();
        SetDown(world, Tiles.OakChest, 4, 3, logo: 7);
        for (int lid = 0; lid <= Tiles.LidOpen; lid++)
        {
            world.SetTile(TileLayer.Object, 5, 3, Tiles.OakChest, Tiles.PartState(Tiles.OakChest, 1, 0, lid));
            int west = ObjectArt.ShapeAt(world, Tiles.OakChest, 4, 3), east = ObjectArt.ShapeAt(world, Tiles.OakChest, 5, 3);
            Check.That(west % 2 == 0 && east == west + 1, $"With its lid {lid} up, its tiles show the two halves of one picture ({west}, {east}).");
        }
    }
}
