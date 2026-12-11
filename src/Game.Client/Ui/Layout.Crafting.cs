// The crafting window (Layout.cs is the hub): a panel beside the open bag, to its right, its foot level with
// the bag's, so that it never covers the middle of the window where the player stands (decision 0039). From
// the top: its title; the recipes, a well each, three to a row, in the order of the table (Game.Content's
// Recipes); the name of the recipe pointed at or chosen; what that recipe needs, a well each, with how many
// are carried against how many it takes; where it can be made (by hand, at a workbench, or that none is near),
// on up to two lines; and the two buttons, "Make" and "Make 5", one over the other.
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
    public const int CraftWide = CraftColumns * SlotSize + (CraftColumns - 1) * Gap + 2 * Pad, CraftGap = 4;

    /// <summary>
    /// The width, in art pixels, that the bag and the crafting window beside it need when the bag is in the middle of
    /// the window, as it always is: the scale of a layout made for the crafting window leaves room for this.
    /// </summary>
    public const int CraftingNeedWide = RowWide + 2 * (Pad + CraftGap + CraftWide + Edge);

    public Rect CraftingPanel { get; private set; }

    public Rect CraftingTitle { get; private set; }

    /// <summary>Each recipe's well, by its place in the table.</summary>
    public Rect[] RecipeWells { get; } = new Rect[Recipes.Count];

    /// <summary>The line naming the recipe pointed at or chosen.</summary>
    public Rect RecipeName { get; private set; }

    /// <summary>A well for each thing the chosen recipe needs, at most MostNeeds.</summary>
    public Rect[] Ingredients { get; } = new Rect[MostNeeds];

    /// <summary>Where it is said where the chosen recipe is made: up to two lines.</summary>
    public Rect StationLine { get; private set; }

    /// <summary>The buttons: 0 makes the chosen recipe once, 1 five times.</summary>
    public Rect[] MakeButtons { get; } = new Rect[2];

    /// <summary>How many times over each of the buttons makes the chosen recipe.</summary>
    public static readonly int[] MakeTimes = [1, 5];

    void PlaceCrafting()
    {
        int rows = (Recipes.Count + CraftColumns - 1) / CraftColumns;
        int high = Pad + TitleHigh + rows * SlotSize + (rows - 1) * Gap + 3 + Line + SlotSize + 2 + StationLines * Line + 2
            + 2 * ButtonHigh + Gap + Pad;
        int left = rowLeft + RowWide + Pad + CraftGap, bottom = rowTop + SlotSize + Pad, top = bottom - high;
        int inner = CraftWide - 2 * Pad, x = left + Pad;
        CraftingPanel = At(left, top, CraftWide, high);
        int y = top + Pad;
        CraftingTitle = At(x, y, inner, TitleHigh);
        y += TitleHigh;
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

    /// <summary>True if, with these open, the notes column would lie under the crafting window: then it waits, as under the chat.</summary>
    public bool NotesUnderCrafting(Open open) => open.HasFlag(Open.Crafting) && Notes.Intersects(CraftingPanel);

    /// <summary>True if the crafting window lies wholly inside the window beside the bag: always, in a layout made for it.</summary>
    public bool CraftingFits => CraftingPanel.X >= 0 && CraftingPanel.Y >= 0 && CraftingPanel.Right <= Width && CraftingPanel.Bottom <= Height;
}
