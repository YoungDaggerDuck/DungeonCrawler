// The window of a chest (Game.Ui's Layout.Chest.cs, Interface.Chest.cs, ChestView.cs; decision 0169): over the bag at every window size and setting, inside the window, overlapping nothing, never over the player; it comes and goes with the lid; clicks, the wheel, keys and the gamepad work the chest's slots as they do the bag's; its buttons; and a frame of it makes nothing new. It is
// photographed in build/shots/chests/.

using Engine;
using Engine.Graphics;
using Engine.Input;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class ChestWindowTests
{
    const int TS = World.TS, First = Bag.FirstChest;
    const Open AtChest = Open.Bag | Open.Chest;

    static readonly (int W, int H)[] Windows =
    [
        (640, 360), (641, 363), (800, 600), (1024, 768), (1280, 720), (1280, 800), (1281, 721), (1366, 768), (1440, 900),
        (1600, 900), (1920, 1080), (1920, 1200), (2560, 1080), (2560, 1440), (3840, 2160), (1000, 1000), (720, 1280),
    ];

    // The player in the start room with a chest beside them.
    internal static Hands Beside(ushort chest, byte state, ArtLibrary? art = null, int wide = Hands.Width, int high = Hands.Height)
    {
        var h = new Hands(NewGame.Start(1), art, wide: wide, high: high);
        h.Session.Spawning.Quiet = true;
        h.For(0.3);
        (int px, int py) = Near(h);
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -2; ox <= 2; ox++)
            {
                h.World.SetTile(TileLayer.Object, px + ox, py + oy, Tiles.None);
                h.World.SetTile(TileLayer.Wall, px + ox, py + oy, Tiles.None);
            }
        h.World.SetTile(TileLayer.Object, px + 1, py, chest, state);
        h.RestPointer().For(0.3);
        return h;
    }

    [Test]
    public static void OpeningAChestMovesNothingAndCoversNobody()
    {
        foreach ((int w, int hi) in Windows)
        {
            Hands h = Beside(Tiles.SeaChest, 0, wide: w, high: hi);
            h.For(0.6);
            Rect before = h.Playing.PlayerOnScreen(h.View);
            h.Tap(Keys.E);
            for (int frame = 0; frame < 50; frame++)
            {
                if (frame > 0) h.Frame();
                Rect figure = h.Playing.PlayerOnScreen(h.View);
                Check.Equal((before.X, before.Y), (figure.X, figure.Y), $"At {w} by {hi}, the player is where they were on the screen, {frame} frames after the chest was opened.");
                foreach ((string name, Rect at, _) in h.Layout.Parts(h.Interface.Open)) Check.That(!at.Intersects(figure), $"At {w} by {hi}, the {name} does not lie over them ({at} over {figure}).");
            }
            Check.That(h.Interface.AtChest, "It is open.");
            h.Tap(Keys.E).For(0.6);
            figureBack(h, before);
        }
        static void figureBack(Hands h, Rect before)
        {
            Rect figure = h.Playing.PlayerOnScreen(h.View);
            Check.That(!h.Interface.AtChest && figure.X == before.X && figure.Y == before.Y, "And shut, they are there still.");
        }
    }

    static (int X, int Y) Near(Hands h) => (Num.FloorToInt(h.Player.Body.X / TS), Num.FloorToInt(h.Player.Body.Y / TS));

    [Test]
    public static void TheWindowStandsOverTheBagAtEverySize()
    {
        foreach ((int w, int h) in Windows)
            for (int setting = -Layout.MostSize; setting <= Layout.MostSize; setting++)
                foreach ((bool friend, int hearts) in (ReadOnlySpan<(bool, int)>)[(false, 0), (true, 0), (false, 2), (true, 1), (false, 8), (false, 14)])
                {
                    Layout layout = Layout.For(w, h, setting, forWide: Open.Chest, moreHearts: hearts);
                    (layout.FriendShown, layout.HeartsShown) = (friend, Layout.VitalsCount + hearts);
                    var parts = layout.Parts(AtChest).ToList();
                    foreach ((string name, Rect at, string? inside) in parts)
                    {
                        Check.That(at.X >= 0 && at.Y >= 0 && at.Right <= w && at.Bottom <= h, $"At {w} by {h}, size {setting}, the {name} is inside the window ({at}).");
                        if (inside == null) continue;
                        Rect outer = parts.Single(p => p.Name == inside).Rect;
                        Check.That(at.X >= outer.X && at.Y >= outer.Y && at.Right <= outer.Right && at.Bottom <= outer.Bottom, $"At {w} by {h}, the {name} is inside the {inside}.");
                    }
                    for (int i = 0; i < parts.Count; i++)
                        for (int j = i + 1; j < parts.Count; j++)
                            if (parts[i].Inside != parts[j].Name && parts[j].Inside != parts[i].Name)
                                Check.That(!parts[i].Rect.Intersects(parts[j].Rect), $"At {w} by {h}, size {setting}, the {parts[i].Name} and the {parts[j].Name} do not overlap.");
                    // Over the bag's columns, in the middle of the window, whatever the hearts are; they give way to it.
                    Check.Near(layout.BagPanel.CenterX, layout.ChestPanel.CenterX, 0.01, $"At {w} by {h}, it stands in the middle over the bag.");
                    Check.That(layout.HeartCell(Layout.VitalsCount + hearts - 1).Bottom <= layout.Droplets.Y && layout.DropletCell(Layout.VitalsCount - 1) is var last && last.Right <= layout.Droplets.Right + 0.01 && last.Bottom <= layout.Droplets.Bottom + 0.01, $"At {w} by {h}, every heart is over the droplets, and every droplet among them.");
                    for (int i = 0; i < Bag.ChestSlots; i++) Check.Near(layout.Slots[i % Bag.Columns].X, layout.Slots[First + i].X, 0.01, $"At {w} by {h}, its columns are as far apart as the bag's.");
                    Check.That(layout.ChestPanel.Bottom < layout.BagPanel.Y - Layout.Gap * layout.Scale, $"At {w} by {h}, the world shows between it and the bag.");
                    Check.Equal(SpotKind.World, layout.At(w / 2.0, (layout.ChestPanel.Bottom + layout.BagPanel.Y) / 2, AtChest).Kind, "What is clicked there is the world.");
                    Check.That(layout.Free(AtChest) is { X: 0, Y: 0 } free && free.W == w && free.H == h, "And all of the window is the world's: nothing is moved aside.");
                    foreach (Spot spot in layout.Focusable(AtChest))
                    {
                        Rect r = layout.RectOf(spot);
                        Check.That(r.W >= 8 * layout.Scale && r.H >= 8 * layout.Scale, $"What can be clicked is at least 8 of the interface's pixels each way: {spot} at {w} by {h}.");
                        Check.Equal(spot, layout.At(r.CenterX, r.CenterY, AtChest), $"What is clicked in the middle of {spot} is that, at {w} by {h}.");
                    }
                    Check.Equal(SpotKind.World, layout.At(layout.ChestPanel.X - 3, layout.ChestPanel.Bottom - 5, AtChest).Kind, "Beside it is the world.");
                    foreach (int gear in Enumerable.Range(Bag.FirstGear, Bag.GearSlots)) Check.That(!layout.Focusable(AtChest).Contains(Spot.Slot(gear)), "The gear is not shown with it.");
                }
    }

    [Test]
    public static void ItComesAndGoesWithTheLid()
    {
        Hands h = Beside(Tiles.SeaChest, 0);
        Check.Equal(WildThing.Chest, h.Session.Wild.Chosen.Thing, "E is on the chest beside the player.");
        h.Tap(Keys.E).For(0.05);
        Check.That(h.Interface.AtChest && h.Interface.Open.HasFlag(Open.Bag), "E opens it, and its window with the bag.");
        Check.That(h.Session.Chests.Shown, "Its slots can be reached.");
        h.For(0.5);
        Check.That(!h.Layout.Covers(PlayerOn(h), h.Interface.Open), "The player is not under it.");
        h.Tap(Keys.E).For(0.1);
        Check.That(!h.Interface.AtChest && h.Interface.Open == Open.None && h.Session.Chests.Open == null, "E again shuts both.");
        h.For(0.3);
        foreach (Keys key in (Keys[])[Keys.Escape, Keys.Tab, Keys.I, Keys.C])
        {
            h.Tap(Keys.E).For(0.1);
            Check.That(h.Interface.AtChest, "It is open again.");
            h.Tap(key).For(0.1);
            Check.That(h.Interface.Open == Open.None && h.Session.Chests.Open == null, $"{key} shuts both, and nothing else comes up.");
            h.For(0.3);
        }
        // The map; the chat.
        h.Tap(Keys.E).For(0.1).Tap(Keys.M).For(0.2);
        Check.That(!h.Interface.AtChest && h.Interface.Open.HasFlag(Open.Map) && h.Session.Chests.Open == null || h.Interface.Still, "M leaves it for the map.");
        h.Tap(Keys.M).For(0.3).Tap(Keys.E).For(0.1).Tap(Keys.Enter).For(0.2);
        Check.That(!h.Interface.AtChest && h.Interface.Open.HasFlag(Open.Chat) && h.Session.Chests.Open == null, "And the chat shuts it.");
        h.Tap(Keys.Escape).For(0.3);
        // Walked away from.
        h.Tap(Keys.E).For(0.1);
        Check.That(h.Interface.AtChest, "Open.");
        h.Down(Keys.A);
        Check.That(h.Until(() => !h.Interface.AtChest, 3), "Walking off shuts it.");
        h.LetGo().For(0.2);
        Check.Equal(Open.None, h.Interface.Open, "And the bag that came with it.");
    }

    static Rect PlayerOn(Hands h)
    {
        View v = h.View;
        return new Rect((h.Player.Body.X - v.Left - 5) * v.S, (h.Player.Body.Y - v.Top - 12) * v.S, 10 * v.S, 16 * v.S);
    }

    [Test]
    public static void ClicksWorkItAsTheyDoTheBag()
    {
        Hands h = Beside(Tiles.SeaChest, 0);
        Bag bag = h.Player.Bag;
        for (int i = 0; i < Bag.Slots; i++) bag.Put(i, ItemStack.Empty);
        bag.Put(3, new ItemStack(Items.Wood, 20));
        bag.Put(14, new ItemStack(Items.Stone, 8));
        h.Tap(Keys.E).For(0.1);
        h.ClickAt(h.Layout.Slots[14], shift: true).For(0.05);
        Check.That(bag[14].IsEmpty && bag[First] == new ItemStack(Items.Stone, 8), "Shift and a click sends a stack into the chest.");
        h.ClickAt(h.Layout.Slots[3]).For(0.05).ClickAt(h.Layout.Slots[First + 12], right: true).For(0.05);
        Check.That(bag[First + 12] == new ItemStack(Items.Wood, 1) && bag.Lifted.Count == 19, "The right button puts one down in it.");
        h.ClickAt(h.Layout.Slots[First + 12]).For(0.05);
        Check.That(bag[First + 12].Count == 20 && bag.Lifted.IsEmpty, "The left one the rest.");
        // Dragged from the chest into the bag.
        h.PointAtScreen(h.Layout.Slots[First + 12].CenterX, h.Layout.Slots[First + 12].CenterY).Button().For(0.1).PointAtScreen(h.Layout.Slots[25].CenterX, h.Layout.Slots[25].CenterY).For(0.05).Button(false).For(0.1);
        Check.That(bag[25] == new ItemStack(Items.Wood, 20) && bag.Lifted.IsEmpty, "A stack is dragged out of it.");
        h.PointAtScreen(h.Layout.Slots[First].CenterX, h.Layout.Slots[First].CenterY).For(0.05).Tap(Keys.D2).For(0.05);
        Check.That(bag[1] == new ItemStack(Items.Stone, 8) && bag[First].IsEmpty, "A number key over a slot of it swaps that with the hotbar.");
        h.ClickAt(h.Layout.ChestButtons[(int)ChestButton.PutAll]).For(0.05);
        Check.That(bag[25].IsEmpty && bag[1].Count == 8 && bag[First] == new ItemStack(Items.Wood, 20), "Put all: the bag's rows, not the hotbar.");
        bag.Put(30, new ItemStack(Items.Wood, 5));
        bag.Put(31, new ItemStack(Items.Gel, 5));
        h.ClickAt(h.Layout.ChestButtons[(int)ChestButton.Alike]).For(0.05);
        Check.That(bag[30].IsEmpty && bag[31].Count == 5 && bag[First].Count == 25, "Quick stack: what the chest has some of.");
        h.ClickAt(h.Layout.Slots[31]).For(0.05).ClickAt(h.Layout.Slots[First + 20]).For(0.05).ClickAt(h.Layout.ChestButtons[(int)ChestButton.Sort]).For(0.05);
        Check.That(!bag[First].IsEmpty && !bag[First + 1].IsEmpty && bag[First + 20].IsEmpty, "Sorted, its things lie together at its beginning.");
        h.Tap(Keys.R).For(0.05);
        Check.That(Enumerable.Range(First, Bag.ChestSlots).All(i => bag[i].IsEmpty) && bag.CountOf(Items.Wood) == 25, "R takes everything.");
        h.ClickAt(h.Layout.ChestButtons[(int)ChestButton.PutAll]).For(0.05).ClickAt(h.Layout.ChestButtons[(int)ChestButton.TakeAll]).For(0.05);
        Check.That(Enumerable.Range(First, Bag.ChestSlots).All(i => bag[i].IsEmpty) && bag.CountOf(Items.Wood) == 25, "And so does its button.");
        // A press on it never reaches the world.
        int struck = h.Session.Digging.Count;
        h.PointAtScreen(h.Layout.ChestPanel.X + 4, h.Layout.ChestPanel.Y + 4).Button().For(0.4).Button(false).For(0.1);
        Check.That(h.Session.Digging.Count == struck && h.Interface.AtChest, "A press on its frame does nothing in the world.");
        // A stack lifted out of it as it is shut lies in it again.
        bag.Put(22, new ItemStack(Items.Torch, 6));
        h.ClickAt(h.Layout.ChestButtons[(int)ChestButton.PutAll]).For(0.05).ClickAt(h.Layout.Slots[First]).For(0.05);
        ItemStack lifted = bag.Lifted;
        Check.That(!lifted.IsEmpty, "A stack of it is in the hand.");
        h.Tap(Keys.E).For(0.2);
        (int px, int py) = Near(h);
        Check.That(bag.Lifted.IsEmpty && h.Session.Chests.In(px + 1, py)!.Slots[0] == lifted, "Shut with that in the hand, it lies where it was.");
    }

    [Test]
    public static void TheGamepadWorksIt()
    {
        Hands h = Beside(Tiles.SeaChest, 0);
        Bag bag = h.Player.Bag;
        for (int i = 0; i < Bag.Slots; i++) bag.Put(i, ItemStack.Empty);
        bag.Put(10, new ItemStack(Items.Stone, 8));
        h.Press(Buttons.A).For(0.1);
        Check.That(h.Interface.AtChest, "A opens the chest one stands at.");
        Check.Equal(Spot.Slot(First), h.Interface.Focus, "The focus is on its first slot.");
        for (int k = 0; k < 3; k++) h.Press(Buttons.DPadDown).For(0.05);
        Check.That(Bag.IsLoad(h.Interface.Focus.Index), $"Three down is the pocket for arrows ({h.Interface.Focus}),");
        h.Press(Buttons.DPadDown).For(0.05);
        Check.That(h.Interface.Focus.Index is >= 10 and < 20, $"and then the first of the bag's rows ({h.Interface.Focus}).");
        while (h.Interface.Focus.Index > 10) h.Press(Buttons.DPadLeft).For(0.05);
        h.Press(Buttons.Y).For(0.05);
        Check.Equal(new ItemStack(Items.Stone, 8), bag[First], "Y sends a stack across.");
        h.Press(Buttons.LeftShoulder).For(0.05);
        Check.Equal(Spot.Slot(First), h.Interface.Focus, "A shoulder goes to the chest");
        h.Press(Buttons.RightShoulder).For(0.05);
        Check.Equal(Spot.Slot(10), h.Interface.Focus, "and back to where it was.");
        h.Press(Buttons.LeftShoulder).For(0.05);
        bool there = false;
        for (int k = 0; k < 12 && !there; k++)
        {
            h.Press(k < 1 ? Buttons.DPadUp : Buttons.DPadRight).For(0.05);
            there = h.Interface.Focus == Spot.ChestButton((int)ChestButton.TakeAll);
        }
        for (int k = 0; k < 12 && !there; k++)
        {
            h.Press(Buttons.DPadLeft).For(0.05);
            there = h.Interface.Focus == Spot.ChestButton((int)ChestButton.TakeAll);
        }
        Check.That(there, $"Its buttons are over its slots ({h.Interface.Focus}).");
        h.Press(Buttons.A).For(0.05);
        Check.Equal(8, bag.CountOf(Items.Stone), "And A presses one.");
        h.Press(Buttons.B).For(0.1);
        Check.That(!h.Interface.AtChest && h.Session.Chests.Open == null, "B shuts it.");
    }

    [GpuTest]
    public static void AFrameOfItMakesNothingNew(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        Hands h = Beside(Tiles.SeaChest, Tiles.Sealed, art);
        h.Tap(Keys.E).For(2.5);
        Check.That(h.Interface.AtChest && h.Interface.ChestIsNew, "A chest nobody had opened is open.");
        using var canvas = new GpuCanvas(renderer, h.Wide, h.High, depth: false);
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        var input = new InputState();
        var frame = new InputFrame { MouseX = h.Layout.Slots[First + 4].CenterX is var mx ? (int)mx : 0, MouseY = (int)h.Layout.Slots[First + 4].CenterY, PadConnected = true };
        Func<string> clipboard = () => "";
        void Frame()
        {
            input.Feed(frame, GameSession.Tick);
            h.Interface.Update(input, GameSession.Tick, clipboard);
            renderer.Begin(canvas);
            h.Interface.Draw(renderer, lettering, art, h.Playing.Notices, h.View, h.Mouse, drawPointer: true);
            renderer.End();
        }
        // (Long enough for a gleam to have passed over its treasure.)
        for (int k = 0; k < 300; k++) Frame();
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int k = 0; k < 240; k++) Frame();
        long made = GC.GetAllocatedBytesForCurrentThread() - before;
        Check.Equal(0L, made, "Drawing the window of a chest 240 times makes no byte.");
    }

    [GpuTest]
    public static void ItIsPhotographed(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        string folder = Repo.PathOf("build", "shots", "chests");
        // One nobody has opened: as its lid goes up, as its things come, and all of them there.
        Hands h = Beside(Tiles.SeaChest, Tiles.Sealed, art);
        using (var shots = new WindowShots(renderer, art, h, folder))
        {
            shots.Save("01-shut", pointer: false);
            h.Tap(Keys.E).For(0.25);
            shots.Save("02-its-lid-goes-up", pointer: false);
            Check.That(h.Until(() => h.Interface.AtChest, 1), "It opens.");
            h.For(0.22);
            shots.Save("03-what-is-in-it-comes", pointer: false);
            h.For(1.0).PointAtScreen(h.Layout.Slots[First].CenterX, h.Layout.Slots[First].CenterY).For(0.1);
            shots.Save("04-all-of-it");
            h.PointAtScreen(h.Layout.ChestButtons[2].CenterX, h.Layout.ChestButtons[2].CenterY).For(0.1);
            shots.Save("05-a-button");
            h.Tap(Keys.R).For(0.5);
            shots.Save("06-all-taken", pointer: false);
        }
        // The captain's; and one at home, full of what somebody has gathered, at three sizes of window.
        h = Beside(Tiles.CaptainsChest, Tiles.Sealed, art);
        using (var shots = new WindowShots(renderer, art, h, folder))
        {
            h.Tap(Keys.E).For(2);
            shots.Save("07-the-captains", pointer: false);
        }
        foreach ((int wide, int high) in ((int, int)[])[(1280, 720), (1920, 1080), (1024, 768), (640, 360)])
        {
            h = Beside(Tiles.SeaChest, 0, art, wide, high);
            Bag bag = h.Player.Bag;
            ushort[] things = [Items.Wood, Items.Stone, Items.Torch, Items.OldIron, Items.CopperOre, Items.Driftwood, Items.Pearl, Items.ShipBiscuit, Items.FloatGreen, Items.FloatBlue, Items.Gel, Items.Coin, Items.Salve, Items.TinOre, Items.CrabClaw];
            for (int i = 0; i < things.Length; i++) bag.Put(10 + i, new ItemStack(things[i], Math.Min(Items.Of(things[i]).Stack, 7 + 11 * i % 80)));
            h.Tap(Keys.E).For(0.2);
            h.Session.Orders.Add(Order.PutAll());
            h.For(0.5);
            using var shots = new WindowShots(renderer, art, h, folder);
            shots.Save($"08-at-home-{wide}x{high}", pointer: false);
        }
    }
}
