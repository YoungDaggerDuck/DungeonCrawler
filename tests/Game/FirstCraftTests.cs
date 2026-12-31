// The guide's "done when" for its step 10: a scripted test crafts a pickaxe by clicking. From a new game of
// seed 1, through the window's own frame (tests/Support/Hands.cs) with the keys, the mouse and the gamepad:
// roots are cut and loose stones taken up, found by walking the cave; a workbench is made by clicking in the
// crafting window and set down by a torch; a stone pick is made at it, the window opened with E; the stone pillar a
// wooden pick rang off is dug with it; and fences are made at the bench with the gamepad alone.
using Engine;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;
using Tests.Support;

namespace Tests.Game;

public static class FirstCraftTests
{
    const int TS = World.TS;

    static int Id(string recipe) => Recipes.Named(recipe)!.Id;

    /// <summary>
    /// Plays the first loop from a new game, checking each step. `moment` is told the name of each moment worth
    /// a picture, as it comes (FirstCraftFilmTests saves them).
    /// </summary>
    public static void PlayTheFirstLoop(Hands h, Action<string>? moment = null)
    {
        Bag bag = h.Player.Bag;
        Check.Equal(0, bag.CountOf(Items.Wood) + bag.CountOf(Items.Stone), "A new player carries no wood and no stone.");

        // Gather: roots for wood and loose stones for stone, the nearest first, by walking to them.
        Gather(h, Tiles.Roots, Items.Wood, 11, moment);
        Gather(h, Tiles.LooseStones, Items.Stone, 5, moment);

        // The bag, and what can be made by hand beside it: a click on the workbench makes it.
        h.Tap(Keys.Tab).For(0.2);
        Check.That(h.Interface.Crafting && h.Interface.Open.HasFlag(Open.Bag), "Tab opens the bag, with crafting beside it.");
        Rect bench = h.Layout.RecipeWells[Id("workbench")];
        h.PointAtScreen(bench.CenterX, bench.CenterY).Frame();
        Check.Equal(Id("workbench"), h.Interface.ShownRecipe, "Pointed at, the workbench's card says what it needs.");
        moment?.Invoke("02-the-crafting-window-by-hand");
        h.ClickAt(bench);
        Check.Equal(1, bag.CountOf(Items.Workbench), "A click makes a workbench.");
        Check.That(h.Interface.Notes.Lines.Any(l => l.Kind == NoteKind.Made && l.Item == Items.Workbench), "And the player is told.");
        h.Tap(Keys.Tab);
        Check.That(!h.Interface.Crafting && !h.Interface.Open.HasFlag(Open.Bag), "Tab again shuts it.");

        // Light the place with a torch set down on open floor near the player, and set the workbench beside it.
        int torches = bag.CountOf(Items.Torch);
        h.Hold(Items.Torch);
        (int lx, int ly) = FreeFloorNear(h);
        h.PointAtTile(lx, ly).Click();
        Check.Equal(Tiles.Torch, h.World.GetTile(TileLayer.Object, lx, ly), "A torch is set down to light the place.");
        Check.Equal(torches - 1, bag.CountOf(Items.Torch), "One torch is used for it.");
        h.For(0.5); // the use that set the torch down ends before the next begins
        h.Hold(Items.Workbench);
        (int bx, int by) = FreeFloorNear(h);
        h.PointAtTile(bx, by).Click();
        Check.Equal(Tiles.Workbench, h.World.GetTile(TileLayer.Object, bx, by), "The workbench is set down where the player points.");
        moment?.Invoke("03-the-workbench-set-down");

        // At the workbench: E while aiming at it opens the window there, and the stone pick is made.
        h.PointAtTile(bx, by).Frame();
        h.Tap(Keys.E).For(0.2);
        Check.That(h.Interface.Crafting && h.Interface.RecipesTitle == "Workbench", "E, aimed at the workbench, opens the bag with what is made there.");
        Rect pick = h.Layout.RecipeWells[Id("stone-pick")];
        h.PointAtScreen(pick.CenterX, pick.CenterY).Frame();
        moment?.Invoke("04-the-crafting-window-at-the-workbench");
        h.ClickAt(pick);
        Check.Equal(1, bag.CountOf(Items.StonePick), "At the workbench, a click makes a stone pick.");
        h.Tap(Keys.Escape);
        Check.That(!h.Interface.Crafting && !h.Interface.Paused, "Escape shuts it, and does not pause.");

        // Dig the pillar that a wooden pick rang off.
        (int X, int Y) pillar = Beginning.Room(h.Session).Pillar[0];
        List<(int X, int Y)>? there = Hands.WayTo(h.World, (TileOf(h.Player.Body.X), TileOf(h.Player.Body.Y)), (x, y) => Math.Abs(x - pillar.X) + Math.Abs(y - pillar.Y) == 1);
        Check.That(there != null && h.Follow(there, secondsATile: 2), "The player walks to the stone pillar.");
        int stone = bag.CountOf(Items.Stone);
        h.Hold(Items.StonePick).PointAtTile(pillar.X, pillar.Y).Button();
        Check.That(h.Until(() => !h.World.IsWall(pillar.X, pillar.Y), 5), "The stone pick breaks the stone pillar.");
        h.Button(false);
        moment?.Invoke("05-the-pillar-dug");
        Check.That(h.Until(() => bag.CountOf(Items.Stone) == stone + 1, 4), "Its stone is taken up.");
        Check.That(h.Interface.Notes.Lines.Any(l => l.Kind == NoteKind.Took && l.Item == Items.Stone && NotesView.Said(l).Text.StartsWith('+')),
            $"And a note says so (added to the stone taken just before, while that note shows): {string.Join(" | ", h.Interface.Notes.Lines.Select(l => NotesView.Said(l).Text))}");

        // Fences at the workbench, with the gamepad alone: Back, the right shoulder, the d-pad and A.
        List<(int X, int Y)>? back = Hands.WayTo(h.World, (TileOf(h.Player.Body.X), TileOf(h.Player.Body.Y)),
            (x, y) => Math.Abs(x - bx) + Math.Abs(y - by) is > 0 and <= 2);
        Check.That(back != null && h.Follow(back, secondsATile: 2), "The player walks back to the workbench.");
        int fences = bag.CountOf(Items.Fence);
        h.Press(Buttons.Back);
        Check.That(h.Interface.Open.HasFlag(Open.Bag), "Back opens the bag.");
        h.Press(Buttons.RightShoulder).For(0.2);
        Check.That(h.Interface.Crafting && h.Interface.Focus == Spot.Recipe(h.Interface.LastRecipe), "The right shoulder takes the focus to the recipes.");
        // The d-pad to the fences, wherever among them they stand.
        int at = h.Layout.Listed.IndexOf(h.Interface.Focus.Index), to = h.Layout.Listed.IndexOf(Id("fences"));
        for (int k = 0; k < Math.Abs(to / h.Layout.Across - at / h.Layout.Across); k++) h.Press(to > at ? Buttons.DPadDown : Buttons.DPadUp);
        for (int k = 0; k < Math.Abs(to % h.Layout.Across - at % h.Layout.Across); k++) h.Press(to % h.Layout.Across > at % h.Layout.Across ? Buttons.DPadRight : Buttons.DPadLeft);
        Check.Equal(Spot.Recipe(Id("fences")), h.Interface.Focus, "The d-pad moves the focus to the fences.");
        moment?.Invoke("06-the-gamepad-at-the-workbench");
        h.Press(Buttons.A).Frame();
        Check.Equal(fences + 2, bag.CountOf(Items.Fence), "And A makes two fences.");
        h.Press(Buttons.B);
        Check.That(!h.Interface.Crafting && !h.Interface.Open.HasFlag(Open.Bag), "B shuts the bag.");
    }

    // Walks to the nearest tile with an object of a kind on it, strikes it with the wooden pick until it is
    // gone, and takes up what it left, until the bag holds enough of an item.
    static void Gather(Hands h, ushort tile, ushort item, int want, Action<string>? moment)
    {
        Bag bag = h.Player.Bag;
        for (int tries = 0; bag.CountOf(item) < want; tries++)
        {
            Check.That(tries < 20, $"The player finds enough {Tiles.Of(tile).Title.ToLowerInvariant()} ({bag.CountOf(item)} of {want} {Items.Of(item).Title.ToLowerInvariant()}).");
            (int X, int Y) from = (TileOf(h.Player.Body.X), TileOf(h.Player.Body.Y));
            List<(int X, int Y)>? way = Hands.WayTo(h.World, from, (x, y) => h.World.GetTile(TileLayer.Object, x, y) == tile);
            Check.That(way != null, $"There is {Tiles.Of(tile).Title.ToLowerInvariant()} to be walked to.");
            (int tx, int ty) = way!.Count > 0 ? way[^1] : from;
            if (way.Count > 0) Check.That(h.Follow(way, secondsATile: 2), "The player walks there.");
            h.Hold(Items.WoodPick).PointAtTile(tx, ty).Button();
            Check.That(h.Until(() => h.World.GetTile(TileLayer.Object, tx, ty) != tile, 3), $"The {Tiles.Of(tile).Title.ToLowerInvariant()} are struck and gone.");
            h.Button(false);
            if (tries == 0 && tile == Tiles.Roots) moment?.Invoke("01-roots-cut");
            int had = bag.CountOf(item);
            Check.That(h.Until(() => bag.CountOf(item) > had || !h.Session.Drops.All.Any(d => d.Item == item), 3) && bag.CountOf(item) > had,
                $"What they left is taken up ({bag.CountOf(item)} {Items.Of(item).Title.ToLowerInvariant()}).");
        }
    }

    // An open tile with nothing on it, two steps east of the player or near, where a workbench may stand.
    static (int X, int Y) FreeFloorNear(Hands h)
    {
        (int px, int py) = (TileOf(h.Player.Body.X), TileOf(h.Player.Body.Y));
        foreach ((int dx, int dy) in new[] { (2, 0), (-2, 0), (0, 2), (0, -2), (2, 1), (-2, 1), (1, 2), (-1, 2) })
        {
            (int x, int y) = (px + dx, py + dy);
            if (h.Session.Building.CanPlace(Tiles.Of(Tiles.Workbench), x, y)) return (x, y);
        }
        throw new InvalidOperationException("There is no open floor near the player.");
    }

    static int TileOf(double artPixels) => (int)Math.Floor(artPixels / TS);

    [Test]
    public static void APickaxeIsCraftedByClicking()
    {
        var h = new Hands(NewGame.Start(1));
        PlayTheFirstLoop(h);
    }
}
