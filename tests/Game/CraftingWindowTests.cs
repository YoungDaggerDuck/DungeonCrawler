// Crafting beside the bag (Game.Ui's Layout.Crafting.cs, Interface.Crafting.cs, CraftingView.cs; decisions 0039, 0205 and 0250):
// all of the bag's window at every window size and setting, inside the window, overlapping nothing, never
// over the player in the middle; the recipes scroll when there are more rows than room, by the wheel and by the
// gamepad's focus, stand in order, those first that can be made now, and turn into a list; a click makes, held it goes on; clicks land on what is drawn and never reach the world; the keys and the gamepad open and
// shut it; a card stands beside the recipe pointed at; and what can be made follows where the player stands.
using Engine;
using Engine.Graphics;
using Engine.Input;
using Engine.Testing;
using Game.Art;
using Game.Client;
using Game.Content;
using Game.Gen;
using Game.Input;
using Game.Rendering;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class CraftingWindowTests
{
    static readonly (int W, int H)[] Windows =
    [
        (640, 360), (641, 363), (800, 600), (1024, 768), (1280, 720), (1280, 800), (1281, 721), (1366, 768), (1440, 900),
        (1600, 900), (1920, 1080), (1920, 1200), (2560, 1080), (2560, 1440), (3840, 2160), (1000, 1000), (720, 1280),
    ];

    const Open Crafting = Open.Bag, Skills = Open.Bag | Open.Skills;

    [Test]
    public static void AllOfTheBagsWindowStandsRoundThePlayerAtEverySize()
    {
        int checkedParts = 0;
        foreach ((int w, int h) in Windows)
        {
            for (int setting = -Layout.MostSize; setting <= Layout.MostSize; setting++)
            {
                foreach (bool asList in new[] { false, true })
                    foreach (int moreHearts in new[] { 0, 5 })
                        foreach (Open open in new[] { Crafting, Skills })
                        {
                            Layout layout = Layout.For(w, h, setting, forBag: true, moreHearts: moreHearts);
                            (layout.AsList, layout.ChestsNear, layout.HeartsShown) = (asList, true, Layout.VitalsCount + moreHearts);
                            string at_ = $"At {w} by {h}, size {setting}{(asList ? ", as a list" : "")}{(moreHearts > 0 ? $", with {moreHearts} hearts more" : "")}";
                            var parts = layout.Parts(open).ToList();
                            foreach ((string name, Rect at, string? inside) in parts)
                            {
                                checkedParts++;
                                Check.That(at.X >= 0 && at.Y >= 0 && at.Right <= w && at.Bottom <= h, $"{at_}, with the bag open, the {name} is inside the window ({at}).");
                                if (inside == null) continue;
                                Rect outer = parts.Single(p => p.Name == inside).Rect;
                                Check.That(at.X >= outer.X && at.Y >= outer.Y && at.Right <= outer.Right && at.Bottom <= outer.Bottom, $"{at_}, the {name} is inside the {inside}.");
                            }
                            for (int i = 0; i < parts.Count; i++)
                                for (int j = i + 1; j < parts.Count; j++)
                                    if (parts[i].Inside != parts[j].Name && parts[j].Inside != parts[i].Name)
                                        Check.That(!parts[i].Rect.Intersects(parts[j].Rect), $"{at_}, the {parts[i].Name} and the {parts[j].Name} do not overlap.");
                            Check.That(layout.BagFits, $"{at_}, all of it fits.");
                            double foot = layout.Slots[Bag.Slots - 1].Bottom;
                            Check.That(layout.RecipesPanel.Right <= layout.BagPanel.X && layout.PagePanel.X >= layout.BagPanel.Right && layout.RecipesPanel.Y == layout.PagePanel.Y && layout.RecipesPanel.Bottom == layout.PagePanel.Bottom,
                                $"{at_}, crafting stands to the left of the bag and the mirror to its right, as high as each other.");
                            Check.That(layout.PagePanel.Bottom > foot && layout.PagePanel.Bottom < layout.Slots[0].Y, $"{at_}, both end over the hotbar's row.");
                            foreach ((Rect pocket, int first, int many) in new[] { (layout.LoadsPocket, Bag.FirstLoad, Bag.LoadSlots), (layout.CoinsPocket, Bag.FirstCoin, Bag.CoinSlots) })
                                Check.That(pocket.Bottom == layout.BagPanel.Y && pocket.X >= layout.BagPanel.X && pocket.Right <= layout.BagPanel.Right && Enumerable.Range(first, many).All(i => layout.Slots[i].W == Layout.SmallSlot * layout.Scale && layout.Slots[i].Y == layout.Slots[first].Y),
                                    $"{at_}, the pockets for arrows and coins stand on the bag, their smaller slots in a row.");
                            Check.That(layout.LoadsPocket.Right < layout.CoinsPocket.X, $"{at_}, and between them is room for whoever stands there.");
                            // The player, as the window draws them: in its middle.
                            int world = Camera.ScaleFor(w, h);
                            var player = new Rect(w / 2.0 - 13 * world, h / 2.0 - 33 * world, 26 * world, 39 * world);
                            Check.That(!layout.Covers(player, open), $"{at_}, nothing of it is over the player in the middle of the window.");
                            Check.Equal(new Rect(0, 0, w, h), layout.Free(open), "And so nothing is moved aside for it.");
                            foreach (Spot spot in layout.Focusable(open))
                            {
                                Rect r = layout.RectOf(spot);
                                Check.That(r.W >= 8 * layout.Scale && r.H >= 8 * layout.Scale, $"What can be clicked is at least 8 of the interface's pixels each way: {spot} at {w} by {h}.");
                            }
                        }
            }
        }
        Check.That(checkedParts > Windows.Length * 5 * 40, $"Every part was checked at every size and setting ({checkedParts}).");
    }

    [Test]
    public static void TheBagKeepsTheInterfacesScaleWhereThereIsRoom()
    {
        foreach ((int w, int h) in new[] { (1280, 720), (1366, 768), (1920, 1080), (2560, 1440), (3840, 2160) })
            Check.Equal(Layout.For(w, h).Scale, Layout.For(w, h, forBag: true).Scale, $"At {w} by {h}, the interface is no smaller while the bag is open.");
        foreach ((int w, int h) in Windows)
        {
            int open = Layout.For(w, h, forBag: true).Scale, shut = Layout.For(w, h).Scale;
            Check.That(open <= shut && open >= shut - 1, $"At {w} by {h}, it is at most a step smaller ({open} against {shut}).");
        }
    }

    [Test]
    public static void ClicksOnTheCraftingWindowLandOnWhatIsDrawn()
    {
        Layout layout = Layout.For(1280, 720, forBag: true);
        for (int top = layout.RecipeRowCount - layout.RecipeRows; top >= 0; top--)
        {
            layout.RecipeTop = top;
            for (int i = 0; i < layout.RecipeWells.Length; i++)
            {
                Rect r = layout.RecipeWells[i];
                if (!layout.RecipeShown(i))
                {
                    Check.That(layout.At(r.CenterX, r.CenterY, Crafting) != Spot.Recipe(i), $"Recipe {i}, in a row not shown, is not pointed at where it would be.");
                    continue;
                }
                Check.Equal(Spot.Recipe(i), layout.At(r.CenterX, r.CenterY, Crafting), $"The middle of recipe {i}'s well is that recipe, the rows scrolled by {top}.");
                Check.Equal(Spot.Recipe(i), layout.At(r.X, r.Y, Crafting), "And its corner.");
            }
        }
        Check.Equal(SpotKind.CraftFold, layout.At(layout.CraftFold.CenterX, layout.CraftFold.CenterY, Crafting).Kind, "The middle of the button over them is that button.");
        for (int i = 0; i < layout.Sorts.Length; i++)
            Check.Equal(new Spot(SpotKind.CraftSort, i), layout.At(layout.Sorts[i].CenterX, layout.Sorts[i].CenterY, Crafting), "The middle of a tab that sorts them is that tab.");
        Check.Equal(SpotKind.Panel, layout.At(layout.RecipesPanel.X + layout.Scale, layout.RecipesPanel.CenterY, Crafting).Kind, "The rest of the frame is the interface's, and does nothing.");
        Check.Equal(SpotKind.World, layout.At(layout.RecipeWells[0].CenterX, layout.RecipeWells[0].CenterY, Open.None).Kind, "With the bag shut, where it would be is the world.");
        Check.Equal(SpotKind.World, layout.At(layout.Width / 2, layout.Height / 2, Crafting).Kind, "With it open, the middle of the window is still the world.");
    }

    [Test]
    public static void TheRecipesScrollWhenThereAreMoreRowsThanRoom()
    {
        foreach ((int w, int h) in Windows)
            foreach (bool asList in new[] { false, true })
        {
            Layout layout = Layout.For(w, h, forBag: true);
            layout.AsList = asList;
            Check.That(layout.RecipeRows == 7, $"At {w} by {h}, seven rows of recipes are shown, however large the window is ({layout.RecipeRows}).");
            layout.RecipeTop = -3;
            Check.Equal(0, layout.RecipeTop, $"At {w} by {h}, the rows are never scrolled above the first.");
            layout.RecipeTop = 9999;
            Check.Equal(layout.RecipeRowCount - layout.RecipeRows, layout.RecipeTop, $"At {w} by {h}, nor past the last that fills the rows shown.");
            Check.That(layout.RecipeShown(Recipes.Count - 1), "Then the last recipe is shown.");
            Check.Equal(Math.Min(Recipes.Count - layout.RecipeTop * layout.Across, layout.RecipeRows * layout.Across),
                Enumerable.Range(0, Recipes.Count).Count(layout.RecipeShown), "As many recipes are shown as the rows hold.");
            Rect bar = layout.RecipeBar, lit = layout.RecipeBarShown;
            Check.That(lit.Y >= bar.Y && Math.Abs(lit.Bottom - bar.Bottom) < 1e-9, $"At {w} by {h}, the lit part of the bar is at its foot when the last rows are shown.");
            layout.ShowRecipe(0);
            Check.That(layout.RecipeTop == 0 && layout.RecipeShown(0), "Showing the first recipe scrolls back to the first row.");
            Check.That(Math.Abs(layout.RecipeBarShown.Y - bar.Y) < 1e-9, "And the lit part of the bar is at its head.");
        }
    }

    [Test]
    public static void TheWheelAndTheGamepadsFocusScrollTheRecipes()
    {
        Hands h = AtHome();
        h.World.SetTile(TileLayer.Object, 2, 1, Tiles.Workbench);
        h.Tap(Keys.Tab);
        Layout l = h.Layout;
        int rows = l.RecipeRowCount, count = l.Listed.Length, end = l.Listed[^1];
        Check.That(l.RecipeRows < rows, "At a workbench there are more rows of recipes than are shown, so they scroll.");
        int slot = h.Player.Slot, last = rows - l.RecipeRows;
        h.PointAtScreen(l.RecipesPanel.CenterX, l.RecipesPanel.CenterY).Turn(-1);
        Check.Equal(1, h.Layout.RecipeTop, "A notch of the wheel towards the hand, over the recipes, scrolls them a row down.");
        Check.Equal(slot, h.Player.Slot, "And chooses no other slot of the hotbar.");
        for (int i = 0; i < rows + 2; i++) h.Turn(-1);
        Check.Equal(last, h.Layout.RecipeTop, "No further than the last row.");
        h.ClickAt(h.Layout.RecipeWells[end]).Frame();
        Check.That(h.Interface.LastRecipe == end && h.Layout.RecipeTop == last, "The last recipe, scrolled into sight, is asked for with a click, and nothing moves.");
        for (int i = 0; i < rows + 2; i++) h.Turn(1);
        Check.Equal(0, h.Layout.RecipeTop, "Away from the hand, the wheel scrolls them back up.");
        h.PointAtScreen(h.Layout.BagPanel.CenterX, h.Layout.BagPanel.CenterY).Turn(-1);
        Check.Equal(0, h.Layout.RecipeTop, "The wheel away from them scrolls nothing.");

        // The gamepad: the right shoulder takes the focus to them; moved down through the rows, it scrolls them, and up again.
        h.Press(Buttons.RightShoulder);
        Check.That(h.Interface.Focus == Spot.Recipe(h.Interface.LastRecipe), "The right shoulder takes the focus to the recipe asked for last.");
        for (int i = 0; i < rows + 1 && h.Interface.Focus.Kind == SpotKind.Recipe; i++) h.Press(Buttons.DPadUp);
        Check.That(h.Interface.Focus.Kind is SpotKind.CraftFold or SpotKind.CraftSort && h.Layout.RecipeTop == 0, $"The d-pad goes up the recipes' column, row by row, to what stands over them ({h.Interface.Focus}).");
        h.Press(Buttons.DPadDown);
        Check.That(h.Interface.Focus.Kind == SpotKind.Recipe && h.Layout.RecipeShown(h.Interface.Focus.Index), "And down to them.");
        for (int i = 0; i < rows - 1; i++) h.Press(Buttons.DPadDown);
        Check.That(h.Interface.Focus.Kind == SpotKind.Recipe && h.Layout.RecipeTop == last && h.Layout.RecipeShown(h.Interface.Focus.Index), "Down to the last row, which is scrolled into sight.");
    }

    // A small room of earth, with somebody in the middle of it who has nothing, and nothing coming.
    static Hands AtHome(int wide = Hands.Width, int high = Hands.Height)
    {
        var play = new Play(new TextMap("eeeeeeeeeee", "e.........e", "e.........e", "e.........e", "e...@.....e", "e.........e", "e.........e", "eeeeeeeeeee"));
        play.Session.Spawning.Quiet = true;
        return new Hands(play.Session, wide: wide, high: high);
    }

    // The owner, 31 December 2026: "have crafting to the left of inventory - option to turn it into a list (fold out and easier to see. Always craftable items top)."
    [Test]
    public static void WhatCanBeMadeNowStandsFirst()
    {
        Hands h = AtHome();
        bool Can(int recipe) => h.Session.Crafting.CanMake(Recipes.Of(recipe), h.Interface.ShownBag(), 1) > 0;
        void InOrder(string when)
        {
            int[] listed = h.Layout.Listed.ToArray();
            int first = listed.TakeWhile(Can).Count();
            Check.That(!listed.Skip(first).Any(Can), $"{when}, all that can be made stands before all that cannot ({first} of {listed.Length}).");
            Check.That(listed.Take(first).SequenceEqual(listed.Take(first).Order()) && listed.Skip(first).SequenceEqual(listed.Skip(first).Order()), $"{when}, each half is in the order of the table.");
        }
        h.World.SetTile(TileLayer.Object, 6, 4, Tiles.Workbench);
        h.PointAtScreen(2, 2).Tap(Keys.Tab);
        InOrder("With nothing");
        Check.That(!h.Layout.Listed.ToArray().Any(Can), "And there is nothing that can be made.");
        h.Tap(Keys.Tab).Say("/give wood 30").Say("/give stone 30").For(0.1).PointAtScreen(2, 2).Tap(Keys.Tab);
        InOrder("With wood and stone");
        int[] before = h.Layout.Listed.ToArray();
        Check.That(Can(before[0]) && Can(before[3]) && !Can(before[^1]), "Some can be made now, and some cannot.");
        Check.That(Can(h.Interface.LastRecipe), "The gamepad's focus would go to one that can be made.");

        // While the pointer is over them they stay where they are, whatever becomes of what is carried; as soon as it is not, they are put in order.
        Rect well = h.Layout.RecipeWells[before[0]];
        h.PointAtScreen(well.CenterX, well.CenterY).Frame();
        for (int i = 0; i < Bag.Slots; i++) if (h.Player.Bag[i].Item == Items.Wood) h.Player.Bag.Put(i, ItemStack.Empty);
        h.For(0.3);
        Check.That(before.AsSpan().SequenceEqual(h.Layout.Listed), "Under the pointer nothing moves.");
        h.PointAtScreen(2, 2).For(0.1);
        InOrder("Without wood, the pointer elsewhere");
        Check.That(!before.AsSpan().SequenceEqual(h.Layout.Listed), "They are in another order now.");
    }

    // "Then you can switch between grid and list format!"
    [Test]
    public static void TheyTurnIntoAListAndBack()
    {
        Hands h = AtHome();
        h.World.SetTile(TileLayer.Object, 6, 4, Tiles.Workbench);
        h.Tap(Keys.Tab);
        Rect panel = h.Layout.RecipesPanel;
        Check.That(!h.Interface.RecipesAsList && h.Layout.Across == 4, "They stand four to a row at first.");
        h.ClickAt(h.Layout.CraftFold).Frame();
        Check.That(h.Interface.RecipesAsList && h.Layout.Across == 1 && h.Layout.RecipesPanel == panel, "A click on the button over them and they stand one to a line, in the same panel.");
        Check.That(h.Layout.RecipeWells[h.Layout.Listed[0]].W > 0.85 * panel.W, "As broad as it.");
        h.Tap(Keys.Tab).Tap(Keys.Tab);
        Check.That(h.Interface.RecipesAsList && h.Layout.Across == 1, "Opened again, they are still a list.");
        h.ClickAt(h.Layout.CraftFold).Frame();
        Check.That(!h.Interface.RecipesAsList && h.Layout.Across == 4, "Another click turns them back.");

        // Kept with the settings.
        var kept = Settings.Read(new Settings { RecipesAsList = true }.Write());
        Check.That(kept.RecipesAsList && !new Settings().RecipesAsList, "The settings keep which of the two it was.");
    }

    // "Remove the make and make 5": a click makes.
    [Test]
    public static void AClickMakesOneShiftFiveAndHeldItGoesOn()
    {
        Hands h = AtHome();
        h.World.SetTile(TileLayer.Object, 6, 4, Tiles.Workbench);
        h.Say("/give wood 60").For(0.1).Tap(Keys.Tab);
        RecipeKind fences = Recipes.Named("fences")!;
        Rect well = h.Layout.RecipeWells[fences.Id];
        int Fences() => h.Player.Bag.CountOf(Items.Fence) / fences.Count;
        h.ClickAt(well).For(0.1);
        Check.Equal(1, Fences(), "A click makes one.");
        h.ClickAt(well, shift: true).For(0.1);
        Check.Equal(6, Fences(), "With shift, five.");
        h.PointAtScreen(well.CenterX, well.CenterY).Button().For(0.3);
        Check.Equal(7, Fences(), "Held, it makes one at first,");
        h.For(0.9);
        Check.That(Fences() is >= 10 and <= 15, $"and after a moment goes on, one after the other ({Fences()}).");
        h.For(3);
        int all = 60 / fences.Needs[0].Count;
        Check.Equal(all, Fences(), "Until there is no more wood.");
        Check.That(!h.Interface.Notes.Lines.Any(static l => l.Kind == NoteKind.CannotMake), "And says nothing about it.");
        h.Button(false).For(0.1);
        h.ClickAt(well).For(0.1);
        Check.That(Fences() == all && h.Interface.Notes.Lines.Any(static l => l.Kind == NoteKind.CannotMake), "Asked for once more, there is a word of what is missing.");

        // Off the recipe it stops, though the button is still down.
        h.Say("/give wood 60").For(0.1).Tap(Keys.Tab).For(0.1);
        Check.That(h.Interface.Crafting, "The bag is open again.");
        h.PointAtScreen(well.CenterX, well.CenterY).Button().For(0.3).PointAtScreen(h.Layout.BagPanel.CenterX, h.Layout.BagPanel.Y + 2);
        int now = Fences();
        h.For(1);
        Check.Equal(now, Fences(), "The pointer gone from it, it stops.");
        h.PointAtScreen(well.CenterX, well.CenterY).For(1);
        Check.Equal(now, Fences(), "And does not begin again by itself.");
        h.Button(false).Frame();

        // The gamepad: A makes one, X five.
        h.Press(Buttons.RightShoulder).For(0.1);
        Check.Equal(Spot.Recipe(fences.Id), h.Interface.Focus, "The right shoulder goes to what was made last.");
        h.Press(Buttons.A).For(0.1);
        Check.Equal(now + 1, Fences(), "A makes one.");
        h.Press(Buttons.X).For(0.1);
        Check.Equal(now + 6, Fences(), "X makes five.");
    }

    [Test]
    public static void TheWindowListsWhatCanBeMadeWhereOneStands()
    {
        // Decision 0205: by hand and at every station near with Tab; at one station alone with E.
        var h = new Hands(NewGame.Start(1));
        string[] Listed() => [.. h.Layout.Listed.ToArray().Select(i => Recipes.Of(i).Station).Distinct()];
        int Count(params string[] stations) => Recipes.All.Count(r => stations.Contains(r.Station));
        h.Tap(Keys.Tab);
        Check.Equal("", string.Join(",", Listed()), "With no station near, the window lists what is made by hand and nothing else.");
        Check.Equal(Count(""), h.Layout.Listed.Length, "All of that.");
        Check.That(!h.Layout.RecipeListed(Recipes.Named("stone-pick")!.Id) && h.Layout.RecipeWells[Recipes.Named("stone-pick")!.Id] == default, "A stone pick has no well in it.");

        h.World.SetTile(TileLayer.Object, 2, 1, Tiles.Workbench);
        h.Frame();
        Check.Equal(",workbench", string.Join(",", Listed()), "A workbench set down near is seen at once, with the window open.");
        h.World.SetTile(TileLayer.Object, 1, 2, Tiles.Furnace);
        h.Frame();
        Check.Equal(Count("", "workbench", "furnace"), h.Layout.Listed.Length, "And a furnace beside it adds its own.");

        // E at one of them: that one's alone, and a bellows and the furnace it blows on are one hearth.
        h.Tap(Keys.Tab).PointAtTile(1, 2).Frame().Tap(Keys.E);
        Check.That(h.Interface.Crafting, "E at the furnace opens the window.");
        Check.Equal("furnace", string.Join(",", Listed()), "With what is made at a furnace alone.");
        Check.Equal(Spot.Recipe(h.Interface.LastRecipe), h.Interface.Focus, "And the gamepad's focus is on one of them.");
        h.World.SetTile(TileLayer.Object, 0, 2, Tiles.Bellows);
        h.Frame();
        Check.Equal("bellows,furnace", string.Join(",", Listed().Order()), "A bellows set beside it brings iron and steel into the same list.");
        h.World.SetTile(TileLayer.Object, 1, 2, Tiles.None);
        h.World.SetTile(TileLayer.Object, 0, 2, Tiles.None);
        h.Frame();
        Check.Equal(",workbench", string.Join(",", Listed()), "With the hearth gone, the window lists all there is here again.");

        // The gamepad's focus is never left on what is not listed.
        h.World.SetTile(TileLayer.Object, 2, 1, Tiles.None);
        h.Frame();
        Check.That(h.Layout.RecipeListed(h.Interface.LastRecipe) && h.Interface.Focus.Kind == SpotKind.Recipe && h.Layout.RecipeListed(h.Interface.Focus.Index), "What is chosen and what the focus is on are always in the list.");
        Check.That(h.Layout.Focusable(h.Interface.Open).Where(p => p.Kind == SpotKind.Recipe).All(p => h.Layout.RecipeListed(p.Index)), "And so is all the focus can go to.");
    }

    [Test]
    public static void WithTheInventoryOpenNoHeadsUpHotbarOrHeldNameIsDrawnOverIt()
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        PixelCanvas Drawn()
        {
            var canvas = new PixelCanvas(h.Wide, h.High);
            h.Interface.Draw(canvas, lettering, art, h.Playing.Notices, h.View, h.Mouse);
            return canvas;
        }
        static bool Same(PixelCanvas a, PixelCanvas b, Rect r)
        {
            for (int y = (int)r.Y; y < (int)r.Bottom; y++)
                for (int x = (int)r.X; x < (int)r.Right; x++)
                    if (a.GetPixel(x, y) != b.GetPixel(x, y)) return false;
            return true;
        }

        // The name of a slot just chosen is written above the hotbar for a moment (Interface.HeldShown), and then is
        // gone: with nothing open, the line above the hotbar differs between the two; with a window open, it must not.
        h.PointAtScreen(2, 2).For(0.2);
        foreach (string open in new[] { "nothing", "the inventory", "the crafting window" })
        {
            h.Tap(Keys.D3).Frame().Tap(Keys.D2).Frame();
            if (open == "the inventory") h.Tap(Keys.Tab);
            if (open == "the crafting window") h.Tap(Keys.Tab);
            Check.That(h.Interface.HeldFor > 1, $"With {open} open, the name of the slot just chosen is still to be shown.");
            PixelCanvas named = Drawn();
            h.For(Interface.HeldShown + 0.5);
            Check.Equal(0.0, h.Interface.HeldFor, "Some seconds on, it is shown no longer.");
            bool same = Same(named, Drawn(), h.Layout.HeldLine);
            if (open == "nothing") Check.That(!same, "With nothing open, the name was written on the line above the hotbar.");
            else Check.That(same, $"With {open} open, no name is written over the inventory's row: the heads-up hotbar is not drawn under it.");
            if (open == "the inventory") h.Tap(Keys.Tab);
            if (open == "the crafting window") h.Tap(Keys.Tab);
        }

        // With the gamepad used last, the slot the mouse was left over is not lit, as the heads-up hotbar would light it.
        h.Tap(Keys.Tab).PointAtScreen(h.Layout.Slots[5].CenterX, h.Layout.Slots[5].CenterY).Frame().Press(Buttons.LeftShoulder);
        PixelCanvas padOverSlot = Drawn();
        h.PointAtScreen(2, 2).Frame().Press(Buttons.LeftShoulder);
        Check.That(h.Interface.PadLast, "The gamepad was used last.");
        Check.That(Same(padOverSlot, Drawn(), h.Layout.Slots[5]), "The slot the mouse rests on is drawn as any other while the gamepad is used.");
    }

    [Test]
    public static void EveryPartOfTheCraftingWindowIsNamedAmongWhatCovers()
    {
        // Layout.Covers is what the camera asks to keep the player clear on every frame: it names every part shown.
        foreach ((int w, int h) in Windows)
        {
            Layout layout = Layout.For(w, h, forBag: true);
            foreach ((string name, Rect at, _) in layout.Parts(Crafting))
                Check.That(layout.Covers(at, Crafting), $"At {w} by {h}, the {name} is among what covers the world.");
            Check.That(!layout.Covers(layout.RecipesPanel with { H = layout.RecipesPanel.H / 2, Y = layout.RecipesPanel.CenterY }, Open.None), $"At {w} by {h}, with it shut, where it would be covers nothing.");
        }
    }

    [Test]
    public static void AClickInAGapBetweenThePanelsThrowsNothing()
    {
        var h = new Hands(NewGame.Start(1));
        h.For(0.2).Say("/give stone 5").For(0.1);
        h.Tap(Keys.Tab).For(0.3);
        Layout l = h.Layout;
        Rect Between(Rect left, Rect right) => new(left.Right, right.Y, right.X - left.Right, right.H);
        foreach ((string name, Rect gap) in new[] { ("the gap between the inventory and the mirror", Between(l.BagPanel, l.PagePanel)) })
        {
            h.ClickAt(l.Slots[h.Player.Bag.SlotOf(Items.Stone)]);
            Check.That(!h.Player.Bag.Lifted.IsEmpty, "A stack of stone is lifted.");
            Check.That(gap.W >= l.Scale && gap.H >= l.Scale, $"There is {name} ({gap}).");
            h.ClickAt(gap).Frame();
            Check.That(!h.Player.Bag.Lifted.IsEmpty && h.Player.Bag.CountOf(Items.Stone) == 5, $"A click in {name}, with a stack lifted, throws nothing.");
            h.ClickAt(l.Slots[20]).Frame();
            Check.That(h.Player.Bag.Lifted.IsEmpty, "The stack is put down again.");
        }
    }

    [Test]
    public static void AHeldClickOnARecipeNeverReachesTheWorld()
    {
        Hands h = AtHome();
        h.Say("/give wood 12").Say("/give stone 4").For(0.2).Tap(Keys.Tab).For(0.3);
        Rect well = h.Layout.RecipeWells[Recipes.Named("workbench")!.Id];
        h.PointAtScreen(well.CenterX, well.CenterY).Button().For(0.3);
        Check.Equal(1, h.Player.Bag.CountOf(Items.Workbench), "A press held down makes one workbench, not one a frame.");
        Check.That(!h.Session.Input.UseHeld, "Held on a recipe, the press is not the world's.");
        h.Tap(Keys.Tab).For(0.5);
        Check.That(!h.Interface.Crafting, "Tab shuts the bag while the button is held.");
        Check.That(!h.Session.Input.UseHeld, "Held through that, the press is still not the world's.");
        Check.Equal(1, h.Player.Bag.CountOf(Items.Workbench), "Nor does it go on making.");
        h.Button(false).Frame().Button().Frame();
        Check.That(h.Session.Input.UseHeld, "Let go and pressed again over the world, it is the world's.");
        h.Button(false).Frame();
    }

    [Test]
    public static void TheKeysOpenAndShutIt()
    {
        // The owner, 31 December 2026: "C and Tab are different bags? Have just on tab but include crafting etc." C opens the same one.
        Hands h = AtHome();
        foreach (Keys key in new[] { Keys.Tab, Keys.C, Keys.I })
        {
            h.Tap(key);
            Check.That(h.Interface.Crafting && h.Interface.Open.HasFlag(Open.Bag) && h.Layout.ForBag, $"{key} opens the bag, with crafting beside it.");
            h.Tap(key);
            Check.That(!h.Interface.Crafting && h.Interface.Open == Open.None && !h.Layout.ForBag, "Again, and it is shut.");
        }
        h.Tap(Keys.Tab).Tap(Keys.Escape);
        Check.That(!h.Interface.Crafting && !h.Interface.Paused, "Escape shuts it, and does not pause.");
        h.Tap(Keys.Tab).Tap(Keys.Enter);
        Check.That(!h.Interface.Crafting && h.Interface.Open.HasFlag(Open.Chat), "Opening the chat shuts it.");
        h.Tap(Keys.Escape);

        // E opens it only aimed at a workbench within reach.
        h.Tap(Keys.E);
        Check.That(!h.Interface.Crafting, "E aimed at no workbench opens nothing.");
        h.World.SetTile(TileLayer.Object, 6, 4, Tiles.Workbench);
        h.PointAtTile(6, 4).Frame();
        h.Tap(Keys.E);
        Check.That(h.Interface.Crafting && h.Interface.RecipesTitle == "Workbench", "E aimed at a workbench opens the bag with what is made there.");
        Check.That(h.Interface.Focus.Kind == SpotKind.Recipe, "And the focus is on the recipes.");
    }

    // The owner, the same day: "Dont move camera when opening."
    [Test]
    public static void OpeningItMovesNothing()
    {
        foreach ((int w, int hi) in new[] { (1280, 720), (1920, 1080), (1024, 768), (640, 360) })
        {
            Hands h = AtHome(w, hi);
            h.For(0.2);
            h.World.SetTile(TileLayer.Object, 6, 4, Tiles.Workbench);
            View before = h.View;
            h.Tap(Keys.Tab);
            for (int i = 0; i < 30; i++)
            {
                h.Frame();
                Check.That(h.View.Equals(before), "The world is seen from where it was seen, frame for frame.");
            }
        }
    }

    [Test]
    public static void APressThatOpensItIsNotTheWorlds()
    {
        // E aimed at a workbench in reach: the interface opens its window, and says it took the press.
        var h = new Hands(NewGame.Start(1));
        h.World.SetTile(TileLayer.Object, 2, 1, Tiles.Workbench);
        h.PointAtTile(2, 1).Frame().Down(Keys.E).Frame();
        Check.That(h.Interface.Crafting, "E aimed at the workbench opens the crafting window.");
        Check.That((h.Playing.Taken & Taken.Interact) != 0, "And the interface took the press: it is the window's, not the world's.");
        h.Up(Keys.E).Frame();

        // The controls leave alone the interact press the interface took to open a station's window.
        var play = new Play(new TextMap("@...."));
        var input = new InputState();
        input.Feed(new InputFrame { Keys = new HashSet<Keys> { Keys.E } }, GameSession.Tick);
        var controls = new Controls();
        View view = new Camera().Frame(1280, 720);
        controls.Frame(input, view, play.Session, Taken.Interact);
        Check.That(!play.Session.Input.InteractPressed, "Taken by the interface, E asks nothing of the world.");
        controls.Frame(input, view, play.Session, Taken.None);
        Check.That(play.Session.Input.InteractPressed, "Not taken, it is the player's interact.");
    }

    [Test]
    public static void AClickOnTheCraftingWindowNeverReachesTheWorld()
    {
        var h = new Hands(NewGame.Start(1));
        h.Hold(Items.WoodPick);
        // Earth beside the player, toward the window: a press that reached the world would strike it.
        h.World.SetTile(TileLayer.Wall, 1, 0, Tiles.EarthWall);
        h.Tap(Keys.Tab);
        int strikes = h.Sounds.Count;
        foreach (Rect at in h.Layout.RecipeWells.Where((_, i) => h.Layout.RecipeShown(i)).Append(h.Layout.CraftTitle).Append(h.Layout.RecipesPanel).ToArray())
        {
            h.PointAtScreen(at.CenterX, at.CenterY).Button().Frame().Frame();
            Check.That(!h.Session.Input.UseHeld, "Held down over the crafting window, the button is no use of what is held.");
            h.Button(false).Frame();
        }
        Check.Equal(strikes, h.Sounds.Count, "And nothing in the world was struck or placed.");
        Check.That(h.Session.Orders.Waiting.Count == 0, "The makings asked for have been carried out.");
    }

    [Test]
    public static void InTheListNearlyEveryNameFitsItsLineAndAllItNeeds()
    {
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        Layout layout = Layout.For(1280, 720, forBag: true);
        layout.AsList = true;
        double wide = layout.RecipeWells[layout.Listed[0]].W / layout.Scale - 21;
        string[] cut = [.. Recipes.All.Where(r => lettering.Measure(CraftingView.Said(r), 1) > wide).Select(CraftingView.Said)];
        // (The rings' names: the card beside the pointer has all of them.)
        Check.That(cut.All(static name => name.EndsWith(" ring") || name.EndsWith(" boards")) && cut.Length <= 16, $"Only the longest names are cut off ({string.Join(", ", cut)}).");
        foreach (RecipeKind recipe in Recipes.All)
        {
            double needs = recipe.Needs.Sum(n => 9 + lettering.Measure(Figures.Of(n.Count), 1) + 4) - 4;
            Check.That(needs <= wide, $"What {CraftingView.Said(recipe)} needs has room under its name ({needs} of {wide}).");
        }
    }

    [Test]
    public static void ACardStandsBesideTheRecipePointedAt()
    {
        Hands h = AtHome();
        h.World.SetTile(TileLayer.Object, 6, 4, Tiles.Workbench);
        h.PointAtScreen(2, 2).Tap(Keys.Tab).Frame();
        Check.Equal(-1, h.Interface.ShownRecipe, "With the pointer elsewhere there is none.");
        int pick = Recipes.Named("stone-pick")!.Id;
        Rect well = h.Layout.RecipeWells[pick];
        h.PointAtScreen(well.CenterX, well.CenterY).Frame();
        Check.Equal(pick, h.Interface.ShownRecipe, "Pointed at, the stone pick's.");
        Check.That(h.Player.Bag.CountOf(Items.StonePick) == 0 && h.Session.Orders.Waiting.Count == 0, "Pointing makes nothing.");
        // On the gamepad, that of the recipe under the focus.
        h.Press(Buttons.RightShoulder);
        int first = h.Interface.ShownRecipe;
        Check.That(first == h.Interface.LastRecipe && h.Interface.Focus == Spot.Recipe(first), "Under the gamepad's focus, that one's.");
        h.Press(Buttons.DPadRight);
        Check.That(h.Interface.ShownRecipe == h.Layout.Listed[1] && h.Interface.ShownRecipe != first, "The d-pad goes on to the next.");
        h.Press(Buttons.DPadDown);
        Check.Equal(h.Layout.Listed[5], h.Interface.ShownRecipe, "And down a row.");
        h.Press(Buttons.RightShoulder);
        Check.Equal(-1, h.Interface.ShownRecipe, "Back in the bag, there is none.");
    }

    [Test]
    public static void WhatCanBeMadeFollowsWhereThePlayerStands()
    {
        var h = new Hands(new Play(new TextMap("eeeeeeeeeeeeeeeeeeeeee", "e@...................e", "e....................e", "eeeeeeeeeeeeeeeeeeeeee")).Session);
        h.Session.Spawning.Quiet = true;
        h.Say("/give wood 20").Say("/give stone 20");
        h.World.SetTile(TileLayer.Object, 3, 1, Tiles.Workbench);
        h.PointAtScreen(2, 2).Tap(Keys.Tab).Frame();
        Crafting crafting = h.Session.Crafting;
        RecipeKind pick = Recipes.Named("stone-pick")!;
        Check.That(h.Layout.RecipeListed(pick.Id) && crafting.CanMake(pick, h.Interface.ShownBag(), 1) == 1, "Near the workbench, a stone pick is listed and can be made.");
        h.Tap(Keys.Tab);
        Check.That(h.WalkTo(17.5, 2.5), "The player walks away from it.");
        h.Tap(Keys.Tab).Frame();
        Check.That(crafting.CanMake(pick, h.Interface.ShownBag(), 1) == 0, "Away from it, none can be made...");
        Check.That(!h.Layout.RecipeListed(pick.Id), "...and it is not listed any more.");
        h.Session.Orders.Add(Order.Craft(pick.Id, 1));
        h.For(0.1);
        Check.Equal(0, h.Player.Bag.CountOf(Items.StonePick), "Asked for all the same, none is made.");
        Check.That(h.Interface.Notes.Lines.Any(l => l.Kind == NoteKind.CannotMake && l.Text == "Needs a workbench near."), "And the player is told why.");
    }
}
