// The crafting window (Layout.cs is the hub): a panel in the strip kept for it to the right of the inventory
// and its page (Beside, Layout.Bag.cs), as tall as the two, its top level with the page's and its foot with
// the inventory's. The player is drawn left of the inventory (Free, Layout.World.cs), so the window never
// covers them (decision 0039). The gap between the inventory and it is the interface's too (CraftingGap), so a
// click there with a stack lifted throws nothing. It has no title, as the bag has none: it is what it is.
//
// From the top: the recipes, a well each, three to a row, in the order of the table (Game.Content's Recipes), those
// alone that can be made where the player stands (List, said by the interface; decision 0205), as many rows as there is
// room for, with a bar beside them that shows which rows are shown when there are more (RecipeTop, moved by the
// interface: the wheel, or the gamepad's focus); the name of the recipe the window speaks of, on up to two lines; what it
// needs, a well each, with how many it takes; where it is made, on up to two lines; and the two buttons, "Make" and "Make 5", side by
// side.
//
// It is placed in every layout, but a layout made for the crafting window (ForCrafting) is one whose scale
// leaves room for it beside the inventory (Layout.Scale.cs). At most sizes that is the scale the interface has
// anyway; at a squarer or smaller window, the interface is drawn a step smaller while the window is open.
using Engine;
using Game.Content;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>Recipes and ingredients to a row, at most; the most ingredients a recipe may need; lines for its name, and for where it is made; the bar's width.</summary>
    public const int CraftColumns = 3, MostNeeds = 3, NameLines = 2, StationLines = 2, BarWide = 2;

    /// <summary>The crafting panel's width (three recipes to a row and the bar beside them), and the gap between it and the bag's, in art pixels.</summary>
    public const int CraftWide = CraftColumns * SlotSize + CraftColumns * Gap + BarWide + 2 * Pad, CraftGap = Gap;

    /// <summary>
    /// The width, in art pixels, that the bag and the crafting window beside it need when the bag is in the middle of
    /// the window, as it always is: the scale of a layout made for the crafting window leaves room for this.
    /// </summary>
    public const int CraftingNeedWide = RowWide + 2 * (Pad + CraftGap + CraftWide + Edge);

    /// <summary>The rows the recipes listed take, all told.</summary>
    public int RecipeRowCount => (listedCount + CraftColumns - 1) / CraftColumns;

    /// <summary>The recipes the window lists, by their places in the table, in the order they are shown: all there are, until it is told (List).</summary>
    public ReadOnlySpan<int> Listed => listed.AsSpan(0, listedCount);

    // Those, how many they are, and where each recipe of the table stands among them, −1 for one that is not listed.
    readonly int[] listed = [.. Enumerable.Range(0, Recipes.Count)], placed = [.. Enumerable.Range(0, Recipes.Count)];
    int listedCount = Recipes.Count;

    /// <summary>Lists these recipes and no others, from the first row on.</summary>
    public void List(ReadOnlySpan<int> recipes)
    {
        recipes.CopyTo(listed);
        listedCount = recipes.Length;
        Array.Fill(placed, -1);
        for (int i = 0; i < listedCount; i++) placed[listed[i]] = i;
        (craftingBagFocus, craftingGearFocus) = (null, null);
        RecipeTop = 0;
    }

    public Rect CraftingPanel { get; private set; }

    /// <summary>The gap between the bag's panel and the crafting window's: the interface's, not the world's.</summary>
    public Rect CraftingGap { get; private set; }

    /// <summary>
    /// Each recipe's well, by its place in the table, where it is drawn with the rows as they are scrolled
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

    int recipeTop, recipesTop, recipesLeft;

    /// <summary>True if a recipe is listed, and its row is one of those shown.</summary>
    public bool RecipeShown(int recipe) => placed[recipe] is >= 0 and var at && at / CraftColumns >= recipeTop && at / CraftColumns < recipeTop + RecipeRows;

    /// <summary>True for a recipe that is listed, shown or not.</summary>
    public bool RecipeListed(int recipe) => placed[recipe] >= 0;

    /// <summary>Scrolls the recipes as little as shows this one.</summary>
    public void ShowRecipe(int recipe)
    {
        if (placed[recipe] < 0) return;
        int row = placed[recipe] / CraftColumns;
        if (row < recipeTop) RecipeTop = row;
        else if (row >= recipeTop + RecipeRows) RecipeTop = row - RecipeRows + 1;
    }

    /// <summary>The bar beside the recipes, as tall as the rows shown; drawn only when there are more rows than that.</summary>
    public Rect RecipeBar { get; private set; }

    /// <summary>The part of the bar that stands for the rows shown.</summary>
    public Rect RecipeBarShown => new(RecipeBar.X, RecipeBar.Y + RecipeBar.H * recipeTop / RecipeRowCount, RecipeBar.W, RecipeBar.H * RecipeRows / RecipeRowCount);

    /// <summary>The lines naming the recipe the window speaks of (CraftingView.Shown): a name of one line stands on the lower.</summary>
    public Rect RecipeName { get; private set; }

    /// <summary>A well for each thing that recipe needs, at most MostNeeds (RecipeTests holds every recipe to it).</summary>
    public Rect[] Ingredients { get; } = new Rect[MostNeeds];

    /// <summary>Where it is said where that recipe is made: up to two lines.</summary>
    public Rect StationLine { get; private set; }

    /// <summary>The buttons, side by side: 0 makes the chosen recipe once, 1 five times.</summary>
    public Rect[] MakeButtons { get; } = new Rect[2];

    /// <summary>How many times over each of the buttons makes the chosen recipe.</summary>
    public static readonly int[] MakeTimes = [1, 5];

    // What the window holds under the recipes, in art pixels: a gap, the name, the wells of what is needed, a
    // gap, where it is made, a gap and the buttons.
    const int UnderRecipes = 1 + NameLines * Line + SlotSize + 2 + StationLines * Line + 2 + ButtonHigh;

    void PlaceCrafting()
    {
        int bagRight = rowLeft + RowWide + Pad, bottom = rowTop + SlotSize + Pad, besideTop = (int)(Beside.Y / Scale);
        int room = bottom - besideTop - 2 * Pad - UnderRecipes;
        RecipeRows = Math.Max(1, (room + Gap) / (SlotSize + Gap));
        // As tall as the page and the bag whatever is listed, so that its top is level with the page's, and it does not grow and shrink as stations come near.
        int high = bottom - besideTop;
        int left = bagRight + CraftGap, top = bottom - high;
        int inner = CraftWide - 2 * Pad, x = left + Pad;
        CraftingPanel = At(left, top, CraftWide, high);
        CraftingGap = At(bagRight, Math.Min(top, besideTop), CraftGap, bottom - Math.Min(top, besideTop));
        (recipesLeft, recipesTop) = (x, top + Pad);
        int rowsHigh = RecipeRows * SlotSize + (RecipeRows - 1) * Gap;
        RecipeBar = At(x + CraftColumns * (SlotSize + Gap), recipesTop, BarWide, rowsHigh);
        RecipeTop = recipeTop;
        // What is under the recipes stands at the panel's foot, the buttons' foot level with the hotbar's.
        int y = bottom - Pad - UnderRecipes + 1;
        RecipeName = At(x, y, inner, NameLines * Line);
        y += NameLines * Line;
        for (int i = 0; i < MostNeeds; i++) Ingredients[i] = At(x + i * (SlotSize + Gap), y, SlotSize, SlotSize);
        y += SlotSize + 2;
        StationLine = At(x, y, inner, StationLines * Line);
        y += StationLines * Line + 2;
        int half = (inner - Gap) / 2;
        MakeButtons[0] = At(x, y, half, ButtonHigh);
        MakeButtons[1] = At(x + inner - half, y, half, ButtonHigh);
    }

    // Each recipe's well, as the rows are scrolled.
    void PlaceRecipes()
    {
        for (int i = 0; i < RecipeWells.Length; i++)
            RecipeWells[i] = placed[i] is >= 0 and var at ? At(recipesLeft + at % CraftColumns * (SlotSize + Gap), recipesTop + (at / CraftColumns - recipeTop) * (SlotSize + Gap), SlotSize, SlotSize) : default;
    }

    /// <summary>True if the crafting window lies wholly inside the window beside the bag: always, in a layout made for it.</summary>
    public bool CraftingFits => CraftingPanel.X >= 0 && CraftingPanel.Y >= 0 && CraftingPanel.Right <= Width && CraftingPanel.Bottom <= Height;
}
