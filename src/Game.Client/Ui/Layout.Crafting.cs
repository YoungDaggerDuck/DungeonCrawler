// The crafting window (Layout.cs is the hub): a panel beside the open bag, to its right, in the strip kept for
// it (Beside, Layout.Bag.cs), its foot level with the bag's; the player is drawn left of the bag (Free,
// Layout.World.cs), so the window never covers them (decision 0039). The gap between the bag and it is the
// interface's too (CraftingGap), so a click there with a stack lifted throws nothing. It has
// no title, as the bag has none: it is what it is. From the top: the recipes, a well each, three to a row, in
// the order of the table (Game.Content's Recipes); the name of the recipe the window speaks of; what that
// recipe needs, a well each, with how many it takes; where it can be made (by hand, at a workbench, or that
// none is near), on up to two lines; and the two buttons, "Make" and "Make 5", one over the other.
//
// It is placed in every layout, but a layout made for the crafting window (ForCrafting) is one whose scale
// leaves room for it beside the bag (Layout.Scale.cs). At most sizes that is the scale the interface has
// anyway; at a squarer window, the interface is drawn a step smaller while the window is open.
using Engine;
using Game.Content;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>Recipes and ingredients to a row, at most; the most ingredients a recipe may need; lines for where it is made.</summary>
    public const int CraftColumns = 3, MostNeeds = 3, StationLines = 2;

    /// <summary>The crafting panel's width, and the gap between it and the bag's, in art pixels.</summary>
    public const int CraftWide = CraftColumns * SlotSize + (CraftColumns - 1) * Gap + 2 * Pad, CraftGap = Gap;

    /// <summary>
    /// The width, in art pixels, that the bag and the crafting window beside it need when the bag is in the middle of
    /// the window, as it always is: the scale of a layout made for the crafting window leaves room for this.
    /// </summary>
    public const int CraftingNeedWide = RowWide + 2 * (Pad + CraftGap + CraftWide + Edge);

    public Rect CraftingPanel { get; private set; }

    /// <summary>The gap between the bag's panel and the crafting window's: the interface's, not the world's.</summary>
    public Rect CraftingGap { get; private set; }

    /// <summary>Each recipe's well, by its place in the table.</summary>
    public Rect[] RecipeWells { get; } = new Rect[Recipes.Count];

    /// <summary>The line naming the recipe the window speaks of (CraftingView.Shown).</summary>
    public Rect RecipeName { get; private set; }

    /// <summary>A well for each thing that recipe needs, at most MostNeeds (RecipeTests holds every recipe to it).</summary>
    public Rect[] Ingredients { get; } = new Rect[MostNeeds];

    /// <summary>Where it is said where that recipe is made: up to two lines.</summary>
    public Rect StationLine { get; private set; }

    /// <summary>The buttons: 0 makes the chosen recipe once, 1 five times.</summary>
    public Rect[] MakeButtons { get; } = new Rect[2];

    /// <summary>How many times over each of the buttons makes the chosen recipe.</summary>
    public static readonly int[] MakeTimes = [1, 5];

    void PlaceCrafting()
    {
        int rows = (Recipes.Count + CraftColumns - 1) / CraftColumns;
        int high = Pad + rows * SlotSize + (rows - 1) * Gap + 3 + Line + SlotSize + 2 + StationLines * Line + 2
            + 2 * ButtonHigh + Gap + Pad;
        int bagRight = rowLeft + RowWide + Pad;
        int left = bagRight + CraftGap, bottom = rowTop + SlotSize + Pad, top = bottom - high;
        int inner = CraftWide - 2 * Pad, x = left + Pad;
        CraftingPanel = At(left, top, CraftWide, high);
        CraftingGap = At(bagRight, top, CraftGap, high);
        int y = top + Pad;
        for (int i = 0; i < RecipeWells.Length; i++)
            RecipeWells[i] = At(x + i % CraftColumns * (SlotSize + Gap), y + i / CraftColumns * (SlotSize + Gap), SlotSize, SlotSize);
        y += rows * SlotSize + (rows - 1) * Gap + 3;
        RecipeName = At(x, y, inner, Line);
        y += Line;
        for (int i = 0; i < MostNeeds; i++) Ingredients[i] = At(x + i * (SlotSize + Gap), y, SlotSize, SlotSize);
        y += SlotSize + 2;
        StationLine = At(x, y, inner, StationLines * Line);
        y += StationLines * Line + 2;
        MakeButtons[0] = At(x, y, inner, ButtonHigh);
        MakeButtons[1] = At(x, y + ButtonHigh + Gap, inner, ButtonHigh);
    }

    /// <summary>True if the crafting window lies wholly inside the window beside the bag: always, in a layout made for it.</summary>
    public bool CraftingFits => CraftingPanel.X >= 0 && CraftingPanel.Y >= 0 && CraftingPanel.Right <= Width && CraftingPanel.Bottom <= Height;
}
