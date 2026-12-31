// Crafting (Layout.cs is the hub; decisions 0039, 0205 and 0250), to the left of the inventory: one panel down all of that side, its head level with that of what is worn, its foot with that of the bag's three rows, and its own last three rows with those. The owner, 31 December 2026: "have crafting to the left of inventory - option to turn it
// into a list (fold out and easier to see. Always craftable items top)"; and of the first of it, which had a card with two buttons under it: "I want crafting to always take up entire thing - remove the "make and make 5". So crafting takes up the vertical space and top aligns with gear on the
// right. Then you can switch between grid and list format!"
//
//   the head      what the recipes are, and the button that turns the one format into the other
//   the recipes   those that can be made where the player stands and no others, in the order the interface says (List): what can be made now first. A well each, four to a row; or a line each (AsList), with its name and what it needs. A click on one makes it. A bar beside them shows which rows are
//                 shown when there are more than there is room for (RecipeTop, moved by the interface: the wheel, or the gamepad's focus)
//
// What a recipe needs, in full, stands on a card beside the pointer (CraftingView.Card). A layout made for the bag (ForBag) is one whose scale leaves room for all of it (Layout.Scale.cs).

using Engine;
using Game.Content;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>Recipes to a row; the most things a recipe may need; the bar's width.</summary>
    public const int CraftColumns = 4, MostNeeds = 3, BarWide = 2;

    /// <summary>In art pixels: how broad the panel is; how high the line over the recipes; how far one row of them is from the next; and the button that turns the one format into the other.</summary>
    public const int CraftWide = CraftColumns * SlotSize + (CraftColumns - 1) * Gap + 2 * Pad + 1, CraftHead = 11, CraftStep = SlotSize + Gap, FoldWide = 15;

    /// <summary>The width, in art pixels, that the bag and what stands to either side of it need when the bag is in the middle of the window, as it always is; and the height: what is worn over the arrows and coins, and two rows of hearts over the recipes.</summary>
    public const int BagNeedWide = RowWide + 2 * (Pad + Gap + CraftWide + Margin), BagNeedHigh = BagHigh + Gap + 2 * Pad + TabHigh + Gap + PageHigh + Edge + VitalsHigh + CellHigh + CellGap;

    /// <summary>The recipes as a list, a line each with its name and what it needs, and not as wells four to a row: said by the interface.</summary>
    public bool AsList
    {
        get => asList;
        set
        {
            if (value == asList) return;
            asList = value;
            RecipeTop = recipeTop;
        }
    }
    bool asList;

    /// <summary>Recipes to a row, as they are shown now.</summary>
    public int Across => asList ? 1 : CraftColumns;

    /// <summary>The rows the recipes listed take, all told.</summary>
    public int RecipeRowCount => (listedCount + Across - 1) / Across;

    /// <summary>The recipes the window lists, by their places in the table, in the order they are shown: all there are, until it is told (List).</summary>
    public ReadOnlySpan<int> Listed => listed.AsSpan(0, listedCount);

    // Those, how many they are, and where each recipe of the table stands among them, −1 for one that is not listed.
    readonly int[] listed = [.. Enumerable.Range(0, Recipes.Count)], placed = [.. Enumerable.Range(0, Recipes.Count)];
    int listedCount = Recipes.Count;

    /// <summary>Lists these recipes and no others, in this order; from the first row on, unless the rows are to stay as they are scrolled.</summary>
    public void List(ReadOnlySpan<int> recipes, bool fromTop = true)
    {
        recipes.CopyTo(listed);
        listedCount = recipes.Length;
        Array.Fill(placed, -1);
        for (int i = 0; i < listedCount; i++) placed[listed[i]] = i;
        (gearFocus, skillsFocus) = (null, null);
        RecipeTop = fromTop ? 0 : recipeTop;
    }

    /// <summary>The panel with the recipes in it.</summary>
    public Rect RecipesPanel { get; private set; }

    /// <summary>What stands over the recipes: what they are, and the button that turns them into a list and back.</summary>
    public Rect CraftTitle { get; private set; }
    public Rect CraftFold { get; private set; }

    /// <summary>
    /// Each recipe's well, or its line in the list, by its place in the table, where it is drawn with the rows as they are scrolled
    /// (RecipeTop): a recipe in a row not shown has its place above or below those shown, for the gamepad's
    /// focus to move towards, but is neither drawn nor pointed at (RecipeShown). One that is not listed has none.
    /// </summary>
    public Rect[] RecipeWells { get; } = new Rect[Recipes.Count];

    /// <summary>How many rows of recipes the window shows at once.</summary>
    public int RecipeRows { get; private set; }

    /// <summary>The first row of recipes shown: kept between 0 and the last that still fills the rows shown.</summary>
    public int RecipeTop
    {
        get => recipeTop;
        set
        {
            recipeTop = Math.Clamp(value, 0, Math.Max(0, RecipeRowCount - RecipeRows));
            PlaceRecipes();
        }
    }

    int recipeTop, recipesTop, recipesLeft, recipesWide;

    /// <summary>True if a recipe is listed, and its row is one of those shown.</summary>
    public bool RecipeShown(int recipe) => placed[recipe] is >= 0 and var at && at / Across >= recipeTop && at / Across < recipeTop + RecipeRows;

    /// <summary>True for a recipe that is listed, shown or not.</summary>
    public bool RecipeListed(int recipe) => placed[recipe] >= 0;

    /// <summary>Scrolls the recipes as little as shows this one.</summary>
    public void ShowRecipe(int recipe)
    {
        if (placed[recipe] < 0) return;
        int row = placed[recipe] / Across;
        if (row < recipeTop) RecipeTop = row;
        else if (row >= recipeTop + RecipeRows) RecipeTop = row - RecipeRows + 1;
    }

    /// <summary>The bar beside the recipes, as tall as the rows shown; drawn only when there are more rows than that.</summary>
    public Rect RecipeBar { get; private set; }

    /// <summary>The part of the bar that stands for the rows shown.</summary>
    public Rect RecipeBarShown => new(RecipeBar.X, RecipeBar.Y + RecipeBar.H * recipeTop / RecipeRowCount, RecipeBar.W, RecipeBar.H * RecipeRows / RecipeRowCount);

    void PlaceCrafting()
    {
        int left = rowLeft - Pad - Gap - CraftWide, x = left + Pad, inner = CraftWide - 2 * Pad - 1, top = (int)(PagePanel.Y / Scale), foot = (int)(SmallPanel.Bottom / Scale);
        RecipesPanel = At(left, top, CraftWide, foot - top);
        CraftTitle = At(x, top + Pad, inner - FoldWide - Gap, CraftHead);
        CraftFold = At(x + inner - FoldWide, top + Pad, FoldWide, CraftHead);
        // As many rows as there is room for under that, from the foot up, so that they are level with the bag's.
        RecipeRows = Math.Max(1, (foot - Pad - (top + Pad + CraftHead + Gap) + Gap) / CraftStep);
        (recipesLeft, recipesTop, recipesWide) = (x, foot - Pad - RecipeRows * CraftStep + Gap, inner);
        // (In the panel's own padding, a pixel off the recipes.)
        RecipeBar = At(left + CraftWide - 1 - BarWide - 1, recipesTop, BarWide, RecipeRows * CraftStep - Gap);
        RecipeTop = recipeTop;
    }

    // Each recipe's well, or its line, as the rows are scrolled.
    void PlaceRecipes()
    {
        for (int i = 0; i < RecipeWells.Length; i++)
            RecipeWells[i] = placed[i] is >= 0 and var at ? At(recipesLeft + at % Across * (SlotSize + Gap), recipesTop + (at / Across - recipeTop) * CraftStep, asList ? recipesWide : SlotSize, SlotSize) : default;
    }

    /// <summary>True if all of the bag's window lies inside the window: always, in a layout made for it.</summary>
    public bool BagFits
    {
        get
        {
            foreach (Rect part in (ReadOnlySpan<Rect>)[RecipesPanel, BagPanel, SmallPanel, PagePanel])
                if (part.X < 0 || part.Y < 0 || part.Right > Width || part.Bottom > Height) return false;
            return true;
        }
    }
}
