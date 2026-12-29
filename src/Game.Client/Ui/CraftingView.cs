// The crafting window (Layout.Crafting.cs, Interface.Crafting.cs): a panel beside the bag, with no title, as the
// bag has none. A well for each recipe in the rows shown, with what it makes, how many if more than one, and a
// veil over those that cannot be made now; the chosen one in the held slot's pale rim, the one pointed at
// lighter; and, when there are more rows than are shown, a bar beside them with the part shown lit. Below them it speaks of one recipe (Shown):
// the one pointed at, or under the gamepad's focus, else the one chosen; its name, what it needs, each with how
// many it takes, green if enough is carried and in the warning's colour if not, and where it is made, warned if
// no station is near. Then the two buttons side by side, which make the chosen recipe, veiled when it cannot be made. What can
// be made is asked of the session's crafting against the bag as the orders waiting will leave it, so the window
// is never a tick behind a click.
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class CraftingView
{
    /// <summary>The words on each button, in the order of the layout's buttons.</summary>
    public static readonly string[] ButtonWords = ["Make", "Make 5"];

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Crafting crafting, Bag bag, int chosen, Spot hover, Spot focus, bool padLast)
    {
        int s = layout.Scale;
        BagView.Panel(painter, layout.CraftingPanel, s);

        // The recipes: wells, then what they make, then counts, then the veil over what cannot be made now.
        PixelCanvas well = art.Interface(InterfacePicture.Well), chosenWell = art.Interface(InterfacePicture.HeldWell), hoverWell = art.Interface(InterfacePicture.HoverWell);
        for (int i = 0; i < layout.RecipeWells.Length; i++)
        {
            if (!layout.RecipeShown(i)) continue;
            Rect at = layout.RecipeWells[i];
            PixelCanvas picture = i == chosen ? chosenWell : hover == Spot.Recipe(i) ? hoverWell : well;
            painter.DrawImage(picture, at.X, at.Y, at.W, at.H);
        }
        for (int i = 0; i < layout.RecipeWells.Length; i++)
            if (layout.RecipeShown(i)) SlotView.Icon(painter, art, layout, Made(Recipes.Of(i)), layout.RecipeWells[i]);
        for (int i = 0; i < layout.RecipeWells.Length; i++)
            if (layout.RecipeShown(i) && Recipes.Of(i).Count > 1) SlotView.Count(painter, lettering, layout, new ItemStack(Made(Recipes.Of(i)), Recipes.Of(i).Count), layout.RecipeWells[i]);
        for (int i = 0; i < layout.RecipeWells.Length; i++)
            if (layout.RecipeShown(i) && crafting.CanMake(Recipes.Of(i), bag, 1) == 0) Veil(painter, layout.RecipeWells[i], s);

        // The bar beside the rows, when some are not shown: its trough, and the part shown.
        if (layout.RecipeRows < layout.RecipeRowCount)
        {
            Rect bar = layout.RecipeBar, lit = layout.RecipeBarShown;
            painter.FillRect(bar.X, bar.Y, bar.W, bar.H, Palette.Stone[1]);
            painter.FillRect(lit.X, Math.Round(lit.Y / s) * s, lit.W, Math.Round(lit.H / s) * s, InterfaceArt.Answer);
        }

        // The recipe the window speaks of: its name, what it needs and where it is made, all of the one recipe.
        RecipeKind recipe = Recipes.Of(Shown(chosen, hover, focus, padLast));
        Rect name = layout.RecipeName;
        IReadOnlyList<(string Text, double Width)> named = lettering.Wrap(Said(recipe), name.W, s);
        for (int i = 0; i < named.Count && i < Layout.NameLines; i++)
            lettering.Write(painter, named[i].Text, name.X, name.Bottom - (named.Count - 1 - i) * Layout.Line * s - 2 * s, s, InterfaceArt.Answer);

        // What it needs.
        for (int i = 0; i < recipe.Needs.Length && i < layout.Ingredients.Length; i++)
        {
            Rect at = layout.Ingredients[i];
            painter.DrawImage(well, at.X, at.Y, at.W, at.H);
            ItemKind need = Items.Named(recipe.Needs[i].Item)!;
            SlotView.Icon(painter, art, layout, need.Id, at);
            string count = Figures.Of(recipe.Needs[i].Count);
            bool carried = bag.CountInSlots(need.Id) >= recipe.Needs[i].Count, there = carried || crafting.Has(bag, need.Id) >= recipe.Needs[i].Count;
            Rgba colour = there ? Enough : InterfaceArt.Warning;
            // (A little chest where some of it comes out of those nearby: decision 0208.)
            if (there && !carried) painter.DrawImage(art.Interface(InterfacePicture.FromChest), at.X + 2 * s, at.Y + 2 * s, InterfaceArt.FromChestWide * s, InterfaceArt.FromChestHigh * s);
            lettering.Write(painter, count, at.Right - 2 * s - lettering.Measure(count, s), at.Bottom - 2 * s, s, colour);
        }

        // Where it is made.
        bool known = crafting.Known(recipe), near = known && crafting.StationNear(recipe.Station);
        string where = known ? Where(recipe, near) : askedOf[recipe.Id];
        Rect line = layout.StationLine;
        double y = line.Y;
        IReadOnlyList<(string Text, double Width)> parts = lettering.Wrap(where, line.W, s);
        for (int i = 0; i < parts.Count && i < Layout.StationLines; i++)
        {
            lettering.Write(painter, parts[i].Text, line.X, y + Layout.Line * s - 2 * s, s, near ? InterfaceArt.Letters : InterfaceArt.Warning);
            y += Layout.Line * s;
        }

        // The buttons, which make the chosen recipe.
        bool can = crafting.CanMake(Recipes.Of(chosen), bag, 1) > 0;
        for (int i = 0; i < layout.MakeButtons.Length; i++)
        {
            Rect at = layout.MakeButtons[i];
            bool lit = can && (hover == Spot.MakeButton(i) || (padLast && focus == Spot.MakeButton(i)));
            PauseView.Button(painter, at, s, lit);
            string words = ButtonWords[i];
            lettering.Write(painter, words, at.CenterX - lettering.Measure(words, s) / 2, at.Bottom - 3 * s, s, InterfaceArt.Letters);
            if (!can) Veil(painter, at, s);
        }
        if (padLast && (focus.Kind == SpotKind.MakeButton || (focus.Kind == SpotKind.Recipe && layout.RecipeShown(focus.Index))))
            PauseView.Corners(painter, layout.RectOf(focus), s);
    }

    /// <summary>
    /// The recipe the window speaks of, by its place in the table: the one pointed at, or under the gamepad's
    /// focus when the gamepad was used last, else the one chosen. Its name, what it needs and where it is made are
    /// all drawn from it, so they are never of two recipes at once.
    /// </summary>
    public static int Shown(int chosen, Spot hover, Spot focus, bool padLast) =>
        hover.Kind == SpotKind.Recipe ? hover.Index : padLast && focus.Kind == SpotKind.Recipe ? focus.Index : chosen;

    /// <summary>Where a recipe is made, as the window says it: by hand, at a station, or that none is near.</summary>
    public static string Where(RecipeKind recipe, bool stationNear) =>
        recipe.ByHand ? "By hand" : stationNear ? atStation[recipe.Id] : noStation[recipe.Id];

    // What is said of where each recipe is made, made once: the window is drawn every frame, and makes nothing new.
    static readonly string[] atStation = [.. Recipes.All.Select(r => $"At {Crafting.Article(StationTitle(r))}")];
    static readonly string[] askedOf = [.. Recipes.All.Select(static r => r.Learnt is { } from ? $"{Folks.Of(ErrandLines.Named(from.Line)!.Who).Name} knows how" : "")];
    static readonly string[] noStation = [.. Recipes.All.Select(r => $"No {StationTitle(r)} near")];

    /// <summary>The colour of a count of what is needed when enough of it is carried.</summary>
    public static Rgba Enough => Palette.Leaf[4];

    /// <summary>What a recipe makes, in words: its title for one, "2 torches" for more. Made once for each recipe.</summary>
    public static string Said(RecipeKind recipe) => said[recipe.Id];

    static readonly string[] said = [.. Recipes.All.Select(r =>
    {
        ItemKind made = Items.Named(r.Makes)!;
        return r.Count == 1 ? made.Title : made.Counted(r.Count);
    })];

    static ushort Made(RecipeKind recipe) => Items.Named(recipe.Makes)!.Id;

    static string StationTitle(RecipeKind recipe) => (Tiles.Named(recipe.Station)?.Title ?? recipe.Station).ToLowerInvariant();

    // The veil over what cannot be used now, inside its rim.
    static void Veil(IPainter painter, Rect at, int s) => painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, InterfaceArt.Veil);
}
