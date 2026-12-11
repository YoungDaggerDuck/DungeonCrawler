// The crafting window (Layout.Crafting.cs, Interface.Crafting.cs): a panel beside the bag. Its title; a well for
// each recipe with what it makes, how many if more than one, and a veil over those that cannot be made now; the
// chosen one in the held slot's pale rim, the one pointed at lighter; the name of the recipe pointed at, else of
// the one chosen; what the chosen recipe needs, each with how many it takes, green if enough is carried and in
// the warning's colour if not; where it is made, warned if no station is near; and the two buttons, veiled when
// nothing can be made. What can be made is asked of the session's crafting against the bag as the orders
// waiting will leave it, so the window is never a tick behind a click.
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class CraftingView
{
    public const string Title = "Crafting";

    /// <summary>The words on each button, in the order of the layout's buttons.</summary>
    public static readonly string[] ButtonWords = ["Make", "Make 5"];

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Crafting crafting, Bag bag, int chosen, Spot hover, Spot focus, bool padLast)
    {
        int s = layout.Scale;
        BagView.Panel(painter, layout.CraftingPanel, s);
        Rect title = layout.CraftingTitle;
        lettering.Write(painter, Title, title.X, title.Bottom - 3 * s, s, InterfaceArt.Letters);

        // The recipes: wells, then what they make, then counts, then the veil over what cannot be made now.
        PixelCanvas well = art.Interface(InterfacePicture.Well), chosenWell = art.Interface(InterfacePicture.HeldWell), hoverWell = art.Interface(InterfacePicture.HoverWell);
        for (int i = 0; i < layout.RecipeWells.Length; i++)
        {
            Rect at = layout.RecipeWells[i];
            PixelCanvas picture = i == chosen ? chosenWell : hover == Spot.Recipe(i) ? hoverWell : well;
            painter.DrawImage(picture, at.X, at.Y, at.W, at.H);
        }
        for (int i = 0; i < layout.RecipeWells.Length; i++)
            SlotView.Icon(painter, art, layout, Made(Recipes.Of(i)), layout.RecipeWells[i]);
        for (int i = 0; i < layout.RecipeWells.Length; i++)
            if (Recipes.Of(i).Count > 1) SlotView.Count(painter, lettering, layout, new ItemStack(Made(Recipes.Of(i)), Recipes.Of(i).Count), layout.RecipeWells[i]);
        for (int i = 0; i < layout.RecipeWells.Length; i++)
            if (crafting.CanMake(Recipes.Of(i), bag, 1) == 0) Veil(painter, layout.RecipeWells[i], s);

        // The name of the recipe pointed at, else of the one chosen.
        RecipeKind named = Recipes.Of(hover.Kind == SpotKind.Recipe ? hover.Index : chosen);
        Rect name = layout.RecipeName;
        lettering.Write(painter, Said(named), name.X, name.Bottom - 2 * s, s, InterfaceArt.Answer);

        // What the chosen recipe needs.
        RecipeKind recipe = Recipes.Of(chosen);
        for (int i = 0; i < recipe.Needs.Length && i < layout.Ingredients.Length; i++)
        {
            Rect at = layout.Ingredients[i];
            painter.DrawImage(well, at.X, at.Y, at.W, at.H);
            ItemKind need = Items.Named(recipe.Needs[i].Item)!;
            SlotView.Icon(painter, art, layout, need.Id, at);
            string count = recipe.Needs[i].Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Rgba colour = bag.CountInSlots(need.Id) >= recipe.Needs[i].Count ? Enough : InterfaceArt.Warning;
            lettering.Write(painter, count, at.Right - 2 * s - lettering.Measure(count, s), at.Bottom - 2 * s, s, colour);
        }

        // Where it is made.
        bool near = crafting.StationNear(recipe.Station);
        string where = Where(recipe, near);
        Rect line = layout.StationLine;
        double y = line.Y;
        foreach (string part in lettering.Wrap(where, line.W, s).Take(Layout.StationLines))
        {
            lettering.Write(painter, part, line.X, y + Layout.Line * s - 2 * s, s, near ? InterfaceArt.Letters : InterfaceArt.Warning);
            y += Layout.Line * s;
        }

        // The buttons.
        bool can = crafting.CanMake(recipe, bag, 1) > 0;
        for (int i = 0; i < layout.MakeButtons.Length; i++)
        {
            Rect at = layout.MakeButtons[i];
            bool lit = can && (hover == Spot.MakeButton(i) || (padLast && focus == Spot.MakeButton(i)));
            PauseView.Button(painter, at, s, lit);
            string words = ButtonWords[i];
            lettering.Write(painter, words, at.CenterX - lettering.Measure(words, s) / 2, at.Bottom - 3 * s, s, InterfaceArt.Letters);
            if (!can) Veil(painter, at, s);
        }
        if (padLast && focus.Kind is SpotKind.Recipe or SpotKind.MakeButton) PauseView.Corners(painter, layout.RectOf(focus), s);
    }

    /// <summary>Where a recipe is made, as the window says it: by hand, at a station, or that none is near.</summary>
    public static string Where(RecipeKind recipe, bool stationNear) =>
        recipe.ByHand ? "By hand" : stationNear ? $"At a {StationTitle(recipe)}" : $"No {StationTitle(recipe)} near";

    /// <summary>The colour of a count of what is needed when enough of it is carried.</summary>
    public static Rgba Enough => Palette.Leaf[4];

    /// <summary>What a recipe makes, in words: its title for one, "2 torches" for more.</summary>
    public static string Said(RecipeKind recipe)
    {
        ItemKind made = Items.Named(recipe.Makes)!;
        return recipe.Count == 1 ? made.Title : made.Counted(recipe.Count);
    }

    static ushort Made(RecipeKind recipe) => Items.Named(recipe.Makes)!.Id;

    static string StationTitle(RecipeKind recipe) => (Tiles.Named(recipe.Station)?.Title ?? recipe.Station).ToLowerInvariant();

    // The veil over what cannot be used now, inside its rim.
    static void Veil(IPainter painter, Rect at, int s) => painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, InterfaceArt.Veil);
}
