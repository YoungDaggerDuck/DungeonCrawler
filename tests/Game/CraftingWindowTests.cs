// The crafting window (Game.Ui's Layout.Crafting.cs, Interface.Crafting.cs, CraftingView.cs; decision 0039):
// in the strip beside the bag at every window size and setting, inside the window, overlapping nothing, never
// over the player in the middle; its recipes scroll when there are more rows than room, by the wheel and by the
// gamepad's focus; clicks land on what is drawn and never reach the world; the keys and the gamepad open and
// shut it; it speaks of one recipe at a time; and what can be made follows where the player stands.
using Engine;
using Engine.Graphics;
using Engine.Input;
using Engine.Testing;
using Game.Art;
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

    const Open Crafting = Open.Bag | Open.Crafting;

    [Test]
    public static void TheCraftingWindowStandsBesideTheBagAtEverySize()
    {
        int checkedParts = 0;
        foreach ((int w, int h) in Windows)
        {
            for (int setting = -Layout.MostSize; setting <= Layout.MostSize; setting++)
            {
                Layout layout = Layout.For(w, h, setting, forCrafting: true);
                var parts = layout.Parts(Crafting).ToList();
                foreach ((string name, Rect at, string? inside) in parts)
                {
                    checkedParts++;
                    Check.That(at.X >= 0 && at.Y >= 0 && at.Right <= w && at.Bottom <= h, $"At {w} by {h}, size {setting}, with the crafting window open, the {name} is inside the window ({at}).");
                    if (inside != null)
                    {
                        Rect outer = parts.Single(p => p.Name == inside).Rect;
                        Check.That(at.X >= outer.X && at.Y >= outer.Y && at.Right <= outer.Right && at.Bottom <= outer.Bottom, $"At {w} by {h}, the {name} is inside the {inside}.");
                    }
                }
                for (int i = 0; i < parts.Count; i++)
                    for (int j = i + 1; j < parts.Count; j++)
                        if (parts[i].Inside != parts[j].Name && parts[j].Inside != parts[i].Name)
                            Check.That(!parts[i].Rect.Intersects(parts[j].Rect), $"At {w} by {h}, size {setting}, the {parts[i].Name} and the {parts[j].Name} do not overlap.");
                Check.That(layout.CraftingFits, $"At {w} by {h}, the crafting window fits.");
                Check.That(layout.CraftingPanel.X >= layout.BagPanel.Right && layout.CraftingPanel.Bottom == layout.BagPanel.Bottom,
                    $"At {w} by {h}, it stands to the right of the bag, its foot level with the bag's.");
                Rect beside = layout.Beside, panel = layout.CraftingPanel;
                Check.That(panel.X >= beside.X && panel.Y >= beside.Y && panel.Right <= beside.Right && panel.Bottom <= beside.Bottom,
                    $"At {w} by {h}, size {setting}, it stands in the strip kept for it beside the bag ({panel} in {beside}).");
                Check.That(panel.Y == layout.PagePanel.Y, $"At {w} by {h}, it is as tall as the page and the bag together, whatever is listed.");
                Check.That(layout.CraftingPanel.X > w / 2 + 16 * Camera.ScaleFor(w, h), $"At {w} by {h}, it is clear of the player in the middle of the window.");
                foreach (Spot spot in layout.Focusable(Crafting))
                {
                    Rect r = layout.RectOf(spot);
                    Check.That(r.W >= 8 * layout.Scale && r.H >= 8 * layout.Scale, $"What can be clicked is at least 8 of the interface's pixels each way: {spot} at {w} by {h}.");
                }
            }
        }
        Check.That(checkedParts > Windows.Length * 5 * 40, $"Every part was checked at every size and setting ({checkedParts}).");
    }

    [Test]
    public static void TheCraftingWindowKeepsTheInterfacesScaleWhereThereIsRoom()
    {
        foreach ((int w, int h) in new[] { (1280, 720), (1366, 768), (1600, 900), (1920, 1080), (2560, 1440), (3840, 2160), (800, 600) })
            Check.Equal(Layout.For(w, h).Scale, Layout.For(w, h, forCrafting: true).Scale, $"At {w} by {h}, the interface is no smaller while the crafting window is open.");
        foreach ((int w, int h) in Windows)
        {
            int open = Layout.For(w, h, forCrafting: true).Scale, shut = Layout.For(w, h).Scale;
            Check.That(open <= shut && open >= shut - 1, $"At {w} by {h}, it is at most a step smaller ({open} against {shut}).");
        }
    }

    [Test]
    public static void ClicksOnTheCraftingWindowLandOnWhatIsDrawn()
    {
        Layout layout = Layout.For(1280, 720, forCrafting: true);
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
        for (int i = 0; i < layout.MakeButtons.Length; i++)
            Check.Equal(Spot.MakeButton(i), layout.At(layout.MakeButtons[i].CenterX, layout.MakeButtons[i].CenterY, Crafting), $"The middle of button {i} is that button.");
        Rect name = layout.RecipeName;
        Check.Equal(SpotKind.Panel, layout.At(name.CenterX, name.CenterY, Crafting).Kind, "The rest of the panel is the interface's, and does nothing.");
        Check.Equal(SpotKind.World, layout.At(layout.RecipeWells[0].CenterX, layout.RecipeWells[0].CenterY, Open.Bag).Kind, "With the crafting window shut, where it would be is the world.");
    }

    [Test]
    public static void TheRecipesScrollWhenThereAreMoreRowsThanRoom()
    {
        foreach ((int w, int h) in Windows)
        {
            Layout layout = Layout.For(w, h, forCrafting: true);
            Check.That(layout.RecipeRows >= 3, $"At {w} by {h}, the window shows three rows of recipes or more ({layout.RecipeRows}).");
            layout.RecipeTop = -3;
            Check.Equal(0, layout.RecipeTop, $"At {w} by {h}, the rows are never scrolled above the first.");
            layout.RecipeTop = 99;
            Check.Equal(layout.RecipeRowCount - layout.RecipeRows, layout.RecipeTop, $"At {w} by {h}, nor past the last that fills the rows shown.");
            Check.That(layout.RecipeShown(Recipes.Count - 1), "Then the last recipe is shown.");
            Check.Equal(Math.Min(Recipes.Count - layout.RecipeTop * Layout.CraftColumns, layout.RecipeRows * Layout.CraftColumns),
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
        var h = new Hands(NewGame.Start(1));
        h.World.SetTile(TileLayer.Object, 2, 1, Tiles.Workbench);
        h.Tap(Keys.C);
        Layout l = h.Layout;
        int rows = l.RecipeRowCount, count = l.Listed.Length, end = l.Listed[^1];
        Check.That(l.RecipeRows < rows, "At a workbench there are more rows of recipes than the window shows, so they scroll.");
        int slot = h.Player.Slot, last = rows - l.RecipeRows;
        h.PointAtScreen(l.CraftingPanel.CenterX, l.CraftingPanel.CenterY).Turn(-1);
        Check.Equal(1, h.Layout.RecipeTop, "A notch of the wheel towards the hand, over the window, scrolls the recipes a row down.");
        Check.Equal(slot, h.Player.Slot, "And chooses no other slot of the hotbar.");
        for (int i = 0; i < rows + 2; i++) h.Turn(-1);
        Check.Equal(last, h.Layout.RecipeTop, "No further than the last row.");
        h.ClickAt(h.Layout.RecipeWells[end]).Frame();
        Check.Equal(end, h.Interface.ChosenRecipe, "The last recipe, scrolled into sight, is chosen with a click.");
        for (int i = 0; i < rows + 2; i++) h.Turn(1);
        Check.Equal(0, h.Layout.RecipeTop, "Away from the hand, the wheel scrolls them back up.");
        h.PointAtScreen(10, 10).Turn(-1);
        Check.Equal(0, h.Layout.RecipeTop, "The wheel away from the window scrolls nothing.");
        h.Tap(Keys.C).Tap(Keys.C);
        Check.That(h.Layout.RecipeShown(end) && h.Interface.Focus == Spot.Recipe(end),
            "Opened again, the window shows the recipe chosen, and the focus is on it.");

        // The gamepad: the focus moved up through the rows scrolls them, and down again.
        for (int i = 0; i < rows - 1; i++) h.Press(Buttons.DPadUp);
        Check.Equal(Spot.Recipe(h.Layout.Listed[(count - 1) % Layout.CraftColumns]), h.Interface.Focus,
            "The d-pad goes up the recipes' column, row by row.");
        Check.That(h.Layout.RecipeTop == 0 && h.Layout.RecipeShown(h.Interface.Focus.Index), "And the rows scroll to show what the focus is on.");
        for (int i = 0; i < rows - 1; i++) h.Press(Buttons.DPadDown);
        Check.Equal(Spot.Recipe(end), h.Interface.Focus, "Down again, to the last recipe.");
        Check.That(h.Layout.RecipeShown(end), "Which is scrolled into sight.");
    }

    [Test]
    public static void TheWindowListsWhatCanBeMadeWhereOneStands()
    {
        // Decision 0205: by hand and at every station near with C; at one station alone with E.
        var h = new Hands(NewGame.Start(1));
        string[] Listed() => [.. h.Layout.Listed.ToArray().Select(i => Recipes.Of(i).Station).Distinct()];
        int Count(params string[] stations) => Recipes.All.Count(r => stations.Contains(r.Station));
        h.Tap(Keys.C);
        Check.Equal("", string.Join(",", Listed()), "With no station near, the window lists what is made by hand and nothing else.");
        Check.Equal(Count(""), h.Layout.Listed.Length, "All of that.");
        Check.That(!h.Layout.RecipeListed(Recipes.Named("stone-pick")!.Id) && h.Layout.RecipeWells[Recipes.Named("stone-pick")!.Id] == default, "A stone pick has no well in it.");

        h.World.SetTile(TileLayer.Object, 2, 1, Tiles.Workbench);
        h.Frame();
        Check.Equal(",workbench", string.Join(",", Listed()), "A workbench set down near is seen at once, with the window open.");
        h.ClickAt(h.Layout.RecipeWells[Recipes.Named("stone-pick")!.Id]).Frame();
        h.World.SetTile(TileLayer.Object, 1, 2, Tiles.Furnace);
        h.Frame();
        Check.Equal(Count("", "workbench", "furnace"), h.Layout.Listed.Length, "And a furnace beside it adds its own.");
        Check.Equal(Recipes.Named("stone-pick")!.Id, h.Interface.ChosenRecipe, "What was chosen stays chosen while it is listed.");

        // E at one of them: that one's alone, and a bellows and the furnace it blows on are one hearth.
        h.Tap(Keys.C).PointAtTile(1, 2).Frame().Tap(Keys.E);
        Check.That(h.Interface.Crafting, "E at the furnace opens the window.");
        Check.Equal("furnace", string.Join(",", Listed()), "With what is made at a furnace alone.");
        Check.Equal(Recipes.Named("copper-bar")!.Id, h.Interface.ChosenRecipe, "And the first of it is chosen, for the pick is not in the list.");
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
        Check.That(h.Layout.RecipeListed(h.Interface.ChosenRecipe) && h.Interface.Focus.Kind == SpotKind.Recipe && h.Layout.RecipeListed(h.Interface.Focus.Index), "What is chosen and what the focus is on are always in the list.");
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
            if (open == "the crafting window") h.Tap(Keys.C);
            Check.That(h.Interface.HeldFor > 1, $"With {open} open, the name of the slot just chosen is still to be shown.");
            PixelCanvas named = Drawn();
            h.For(Interface.HeldShown + 0.5);
            Check.Equal(0.0, h.Interface.HeldFor, "Some seconds on, it is shown no longer.");
            bool same = Same(named, Drawn(), h.Layout.HeldLine);
            if (open == "nothing") Check.That(!same, "With nothing open, the name was written on the line above the hotbar.");
            else Check.That(same, $"With {open} open, no name is written over the inventory's row: the heads-up hotbar is not drawn under it.");
            if (open == "the inventory") h.Tap(Keys.Tab);
            if (open == "the crafting window") h.Tap(Keys.C);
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
            Layout layout = Layout.For(w, h, forCrafting: true);
            foreach ((string name, Rect at, _) in layout.Parts(Crafting))
                Check.That(layout.Covers(at, Crafting), $"At {w} by {h}, the {name} is among what covers the world.");
            Check.That(layout.Covers(layout.CraftingGap, Crafting), $"At {w} by {h}, and so is the gap between the inventory and it.");
            Check.That(!layout.Covers(layout.CraftingPanel, Open.Bag), $"At {w} by {h}, with it shut, where it would be covers nothing.");
        }
    }

    [Test]
    public static void AClickInAGapBetweenThePanelsThrowsNothing()
    {
        var h = new Hands(NewGame.Start(1));
        h.For(0.2).Say("/give stone 5").For(0.1);
        h.Tap(Keys.C).For(0.3);
        Layout l = h.Layout;
        Rect pageGap = new(l.BagPanel.X, l.PagePanel.Bottom, l.BagPanel.W, l.BagPanel.Y - l.PagePanel.Bottom);
        foreach ((string name, Rect gap) in new[] { ("the gap between the inventory and the crafting window", l.CraftingGap), ("the gap between the page and the inventory", pageGap) })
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
    public static void AHeldClickOnMakeNeverReachesTheWorld()
    {
        var h = new Hands(NewGame.Start(1));
        h.For(0.3).Say("/give wood 12").Say("/give stone 4").For(0.2);
        h.Tap(Keys.C).For(0.3);
        Check.Equal(Recipes.Named("workbench")!.Id, h.Interface.ChosenRecipe, "The workbench, made by hand, is the recipe chosen.");
        Rect make = h.Layout.MakeButtons[0];
        h.PointAtScreen(make.CenterX, make.CenterY).Button().For(0.5);
        Check.Equal(1, h.Player.Bag.CountOf(Items.Workbench), "A press on Make held down makes one workbench, not one a frame.");
        Check.That(!h.Session.Input.UseHeld, "Held on Make, the press is not the world's.");
        h.Tap(Keys.C).For(0.5);
        Check.That(!h.Interface.Crafting, "C shuts the window while the button is held.");
        Check.That(!h.Session.Input.UseHeld, "Held through the window shutting, the press is still not the world's.");
        h.Button(false).Frame().Button().Frame();
        Check.That(h.Session.Input.UseHeld, "Let go and pressed again over the world, it is the world's.");
        h.Button(false).Frame();
    }

    [Test]
    public static void TheKeysOpenAndShutIt()
    {
        var h = new Hands(NewGame.Start(1));
        h.Tap(Keys.C);
        Check.That(h.Interface.Crafting && h.Interface.Open.HasFlag(Open.Bag), "C opens the crafting window and the bag.");
        Check.That(h.Interface.Layout.ForCrafting, "The layout is one made for it.");
        h.Tap(Keys.Tab);
        Check.That(!h.Interface.Crafting && !h.Interface.Open.HasFlag(Open.Bag), "Tab shuts both.");
        Check.That(!h.Interface.Layout.ForCrafting, "And the layout is the plain one again.");
        h.Tap(Keys.C).Tap(Keys.Escape);
        Check.That(!h.Interface.Crafting && !h.Interface.Paused, "Escape shuts both, and does not pause.");
        h.Tap(Keys.Tab).Tap(Keys.C);
        Check.That(h.Interface.Crafting && h.Interface.Open.HasFlag(Open.Bag), "C with the bag open opens the crafting window beside it.");
        h.Tap(Keys.Tab);
        h.Tap(Keys.C).Tap(Keys.Enter);
        Check.That(!h.Interface.Crafting && h.Interface.Open.HasFlag(Open.Chat), "Opening the chat shuts it.");
        h.Tap(Keys.Escape);

        // E opens it only aimed at a workbench within reach.
        h.Tap(Keys.E);
        Check.That(!h.Interface.Crafting, "E aimed at no workbench opens nothing.");
        h.World.SetTile(TileLayer.Object, 2, 1, Tiles.Workbench);
        h.PointAtTile(2, 1).Frame();
        h.Tap(Keys.E);
        Check.That(h.Interface.Crafting, "E aimed at a workbench opens the crafting window.");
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
        h.Tap(Keys.C);
        int strikes = h.Sounds.Count;
        foreach (Rect at in h.Layout.RecipeWells.Where((_, i) => h.Layout.RecipeShown(i)).Concat(h.Layout.MakeButtons).Append(h.Layout.CraftingPanel).ToArray())
        {
            h.PointAtScreen(at.CenterX, at.CenterY).Button().Frame().Frame();
            Check.That(!h.Session.Input.UseHeld, "Held down over the crafting window, the button is no use of what is held.");
            h.Button(false).Frame();
        }
        Check.Equal(strikes, h.Sounds.Count, "And nothing in the world was struck or placed.");
        Check.That(h.Session.Orders.Waiting.Count == 0, "The makings asked for have been carried out.");
    }

    [Test]
    public static void EveryNameAndEveryStationFitsItsLines()
    {
        var lettering = new Lettering(Tests.Engine.TextTests.Tiny);
        Layout layout = Layout.For(1280, 720, forCrafting: true);
        foreach (RecipeKind recipe in Recipes.All)
        {
            Fits(CraftingView.Said(recipe), layout.RecipeName.W, Layout.NameLines);
            Fits(CraftingView.Where(recipe, true), layout.StationLine.W, Layout.StationLines);
        }

        void Fits(string words, double wide, int lines)
        {
            IReadOnlyList<(string Text, double Width)> wrapped = lettering.Wrap(words, wide, layout.Scale);
            Check.That(wrapped.Count <= lines && wrapped.All(l => l.Width <= wide), $"\"{words}\" fits its {lines} lines in the crafting window ({string.Join(" / ", wrapped.Select(l => l.Text))}).");
        }
    }

    [Test]
    public static void TheWindowSpeaksOfOneRecipeAtATime()
    {
        var h = new Hands(NewGame.Start(1));
        int bench = Recipes.Named("workbench")!.Id, torches = Recipes.Named("torches")!.Id, pick = Recipes.Named("stone-pick")!.Id, fences = Recipes.Named("fences")!.Id;
        h.World.SetTile(TileLayer.Object, 2, 1, Tiles.Workbench);
        h.Tap(Keys.C).ClickAt(h.Layout.RecipeWells[bench]);
        Check.Equal(bench, h.Interface.ChosenRecipe, "A click chooses the workbench.");
        Check.Equal(bench, h.Interface.ShownRecipe, "And the window speaks of it.");

        Rect well = h.Layout.RecipeWells[pick];
        h.PointAtScreen(well.CenterX, well.CenterY).Frame();
        Check.Equal(pick, h.Interface.ShownRecipe, "Pointed at, the stone pick is the recipe the window speaks of: its name, what it needs and where it is made together.");
        Check.Equal(bench, h.Interface.ChosenRecipe, "Pointing chooses nothing: the workbench is still what the buttons make.");

        Rect make = h.Layout.MakeButtons[0];
        h.PointAtScreen(make.CenterX, make.CenterY).Frame();
        Check.Equal(bench, h.Interface.ShownRecipe, "On the way to Make, the window speaks of the recipe Make will make.");

        // On the gamepad, the recipe under the focus is the one spoken of, until A chooses it. The torches stand
        // right of the workbench, and the fences under the torches.
        Check.That(h.Layout.RecipeWells[torches].X > h.Layout.RecipeWells[bench].X && h.Layout.RecipeWells[torches].Y == h.Layout.RecipeWells[bench].Y
            && h.Layout.RecipeWells[fences].X == h.Layout.RecipeWells[torches].X && h.Layout.RecipeWells[fences].Y > h.Layout.RecipeWells[torches].Y,
            "The torches' well is right of the workbench's, and the fences' under the torches'.");
        Check.Equal(Spot.Recipe(bench), h.Interface.Focus, "The focus is on the workbench, the recipe chosen when the window opened.");
        h.Press(Buttons.DPadRight);
        Check.Equal(Spot.Recipe(torches), h.Interface.Focus, "The d-pad moves the focus to the torches.");
        Check.Equal(torches, h.Interface.ShownRecipe, "The recipe under the gamepad's focus is the one spoken of.");
        h.Press(Buttons.DPadDown);
        Check.Equal(Spot.Recipe(fences), h.Interface.Focus, "And down, to the fences.");
        Check.Equal(fences, h.Interface.ShownRecipe, "The fences, under the focus, are spoken of.");
        Check.Equal(bench, h.Interface.ChosenRecipe, "Though the workbench is still chosen.");
        h.Press(Buttons.A);
        Check.Equal(fences, h.Interface.ChosenRecipe, "A chooses the fences.");
    }

    [Test]
    public static void WhatCanBeMadeFollowsWhereThePlayerStands()
    {
        var h = new Hands(NewGame.Start(1));
        h.Say("/give wood 20").Say("/give stone 20");
        h.World.SetTile(TileLayer.Object, 2, 1, Tiles.Workbench);
        h.Tap(Keys.C).ClickAt(h.Layout.RecipeWells[Recipes.Named("stone-pick")!.Id]);
        Crafting crafting = h.Session.Crafting;
        RecipeKind pick = Recipes.Named("stone-pick")!;
        Check.That(crafting.CanMake(pick, h.Interface.ShownBag(), 1) == 1, "Near the workbench, a stone pick can be made.");
        Check.Equal("At a workbench", CraftingView.Where(pick, crafting.StationNear(pick.Station)), "The window says where.");
        h.Tap(Keys.C);
        Check.That(h.WalkTo(-4.5, 0.5), "The player walks across the hall, away from it.");
        h.Tap(Keys.C);
        Check.That(crafting.CanMake(pick, h.Interface.ShownBag(), 1) == 0, "Away from it, none can be made...");
        Check.That(!h.Layout.RecipeListed(pick.Id) && h.Interface.ChosenRecipe != pick.Id, "...and it is neither listed nor chosen any more.");
        h.Session.Orders.Add(Order.Craft(pick.Id, 1));
        h.For(0.1);
        Check.Equal(0, h.Player.Bag.CountOf(Items.StonePick), "Asked for all the same, none is made.");
        Check.That(h.Interface.Notes.Lines.Any(l => l.Kind == NoteKind.CannotMake && l.Text == "Needs a workbench near."), "And the player is told why.");
        RecipeKind bench = Recipes.Named("workbench")!;
        Check.Equal("By hand", CraftingView.Where(bench, crafting.StationNear(bench.Station)), "What is made by hand is made anywhere.");
    }
}
