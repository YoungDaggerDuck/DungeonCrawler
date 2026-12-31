// The window of a chest that is open (Layout.cs is the hub; decision 0169). It stands at the head of the window and the bag at its foot, with the player and the chest itself between them, so that nothing has to be moved aside for it (the owner, 27 December 2026: "opening a chest shouldn't shift camera to the right"): the world stays where it is. Its three rows of ten
// stand over the bag's own columns, unless the hearts are in the way there: then it is as far to the right of them as it has to be. Beside its name on the lid are four small buttons: everything out, everything in, only what it has some of already, and the chest put in order. Its slots are numbered on from the gear's, as the bag's moves number them (Game.Sim's Bag.Chest.cs),
// and are in Slots with the rest. Three rows are seen at once: one with more (decision 0207) is scrolled a row at a time, as the crafting window is (ChestTop), a bar beside them showing which.
//
// Before the name of one made for a home is the logo on its lid (ChestLogo): a click on that, and in the place of its rows are the logos it can have (LogoWells), until one is chosen.

using Engine;
using Game.Content;
using Game.Rendering;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>In art pixels: how high the lid with its name and buttons is, how high the whole window, how near the head of the window it may stand, and how far over the player's head it is where there is room.</summary>
    public const int ChestLid = 13, ChestHigh = Pad + ChestLid + Bag.ChestSlots / Bag.Columns * (SlotSize + Gap) - Gap + Pad, ChestLeast = 1, ChestOver = 5;

    // In the world's art pixels: how far the player's figure goes up from the middle of the window, where they are drawn, and how far down (Playing.PlayerOnScreen).
    const int FigureUp = 33, FigureDown = 6;

    // How high the bag's window is from the foot of the window up, in art pixels.
    const int BagHigh = Foot + SlotSize + RowsGap + (Bag.Rows - 1) * (SlotSize + Gap) - Gap + Pad;

    static readonly int[] chestButtonsWide = [46, 42, 15, 15];
    const int ChestButtonHigh = 11, ChestNameIn = 17, LogoIn = 5, LogoWide = 15, LogoHigh = 13;

    /// <summary>The largest scale at which a chest's window fits over the player's head, beside so many hearts beyond ten, and the bag's under their feet, as they are drawn in the middle of a window.</summary>
    public static int FitsChest(int width, int height, int moreHearts)
    {
        int world = Camera.ScaleFor(width, height);
        double over = height / 2.0 - FigureUp * world, under = UnderFeet(width, height);
        int scale = Math.Max(1, (int)Math.Min(width / ChestNeedWide, Math.Min(over / (ChestLeast + ChestHigh), under / BagHigh)));
        while (scale > 1 && ChestAt(width, height, scale, moreHearts).Left + ChestWide > width / scale) scale--;
        return scale;
    }

    // (With the panel for arrows and coins to the bag's right.)
    const int ChestWide = RowWide + 2 * Pad, ChestNeedWide = ChestWide + 2 * (Gap + SideWide + 1);

    // Where its top left corner goes at a scale, in the interface's art pixels: as near over the player's head as looks well, and never off the head of the window; over the bag, or beside the hearts where it would lie over them.
    static (int Left, int Top) ChestAt(int width, int height, int scale, int moreHearts)
    {
        int top = Math.Max(ChestLeast, (int)Math.Floor((height / 2.0 - FigureUp * Camera.ScaleFor(width, height)) / scale) - ChestOver - ChestHigh);
        int left = (width / scale - RowWide) / 2 - Pad, hearts = Edge + (VitalsCount + Math.Min(moreHearts, HeartsInRow - VitalsCount)) * (CellWide + CellGap) - CellGap;
        int second = moreHearts > HeartsInRow - VitalsCount ? CellHigh + CellGap : 0;
        return (top < Edge + VitalsHigh + second + Gap ? Math.Max(left, hearts + Gap) : left, top);
    }

    /// <summary>How many hearts the player has beyond ten (decision 0138), which a chest's window keeps clear of: said as the layout is made.</summary>
    public int MoreHearts { get; }

    /// <summary>The hearts beyond ten that go on to the right of the row; of no breadth where there are none.</summary>
    Rect MoreHeartsAt => new(Hearts.Right + CellGap * Scale, Hearts.Y, Math.Max(0, Math.Min(MoreHearts, HeartsInRow - VitalsCount) * (CellWide + CellGap) - CellGap) * Scale, Hearts.H);

    /// <summary>The window; its name on the lid; and its buttons, as ChestButton names them.</summary>
    public Rect ChestPanel { get; private set; }
    public Rect ChestName { get; private set; }
    public Rect[] ChestButtons { get; } = new Rect[4];

    void PlaceChest()
    {
        (int left, int top) = ChestAt(Width, Height, Scale, MoreHearts);
        const int wide = ChestWide;
        ChestPanel = At(left, top, wide, ChestHigh);
        if (ForWide == Open.Chest)
        {
            // What the game has to say meanwhile is said beside the player, between the two windows.
            int from = gridW / 2 + (int)Math.Ceiling(12.0 * Camera.ScaleFor(Width, Height) / Scale) + Gap, under = top + ChestHigh + Gap;
            notices = At(from, under, Math.Max(0, gridW - Edge - from), Math.Max(0, (int)(BagPanel.Y / Scale) - Gap - under));
        }
        int x = left + wide - Pad;
        for (int i = ChestButtons.Length - 1; i >= 0; i--)
        {
            x -= chestButtonsWide[i];
            ChestButtons[i] = At(x, top + Pad, chestButtonsWide[i], ChestButtonHigh);
            x -= Gap;
        }
        (nameTop, nameLeft, nameEnds) = (top + Pad, left, x);
        PlaceChestName();
        ChestLogo = At(left + LogoIn, top + Pad - 1, LogoWide, LogoHigh);
        (chestLeft, chestFirst) = (left + Pad, top + Pad + ChestLid);
        for (int i = 0; i < LogoWells.Length; i++) LogoWells[i] = At(chestLeft + i % Bag.Columns * (SlotSize + Gap), chestFirst + i / Bag.Columns * (SlotSize + Gap), SlotSize, SlotSize);
        ChestBar = At(left + wide - Pad + 1, chestFirst, BarWide, ChestRows * (SlotSize + Gap) - Gap);
        PlaceChestSlots();
    }

    int nameTop, nameLeft, nameEnds;

    void PlaceChestName()
    {
        int from = takesLogo ? LogoIn + LogoWide + 3 : ChestNameIn;
        ChestName = At(nameLeft + from, nameTop, nameEnds - nameLeft - from, ChestButtonHigh);
    }

    /// <summary>The well beside its name that shows the logo on its lid, for a chest that takes one; and those the logos are offered in, in the place of its rows: none, and then each by its number.</summary>
    public Rect ChestLogo { get; private set; }
    public Rect[] LogoWells { get; } = new Rect[Logos.All.Length + 1];

    bool takesLogo, picksLogo;

    /// <summary>Whether the chest that is open takes a logo; and whether one is being chosen for it. Said by the interface.</summary>
    public bool TakesLogo
    {
        get => takesLogo;
        set
        {
            if (value == takesLogo) return;
            (takesLogo, chestFocus) = (value, null);
            PlaceChestName();
        }
    }
    public bool PicksLogo
    {
        get => picksLogo;
        set
        {
            if (value != picksLogo) (picksLogo, chestFocus) = (value, null);
        }
    }

    /// <summary>How many rows of a chest are seen at once.</summary>
    public const int ChestRows = Bag.ChestSlots / Bag.Columns;

    int chestLeft, chestFirst, chestRoom = Bag.ChestSlots, chestTop;

    /// <summary>How many slots the chest that is open has: said by the interface.</summary>
    public int ChestRoom
    {
        get => chestRoom;
        set
        {
            if (value == chestRoom || value <= 0) return;
            (chestRoom, chestFocus) = (value, null);
            ChestTop = chestTop;
        }
    }

    /// <summary>The first of its rows that is seen.</summary>
    public int ChestTop
    {
        get => chestTop;
        set
        {
            chestTop = Math.Clamp(value, 0, Math.Max(0, (chestRoom + Bag.Columns - 1) / Bag.Columns - ChestRows));
            PlaceChestSlots();
        }
    }

    /// <summary>True for a slot that is on the screen: any of the bag's, and of a chest's those in the rows that are seen, while no logo is being chosen.</summary>
    public bool SlotShown(int slot) => !Bag.IsChest(slot) || !picksLogo && slot - Bag.FirstChest < chestRoom && (slot - Bag.FirstChest) / Bag.Columns is var row && row >= chestTop && row < chestTop + ChestRows;

    /// <summary>Scrolls a chest as little as shows a slot of it.</summary>
    public void ShowSlot(int slot)
    {
        if (!Bag.IsChest(slot)) return;
        int row = (slot - Bag.FirstChest) / Bag.Columns;
        if (row < chestTop) ChestTop = row;
        else if (row >= chestTop + ChestRows) ChestTop = row - ChestRows + 1;
    }

    /// <summary>The bar beside its rows, drawn only where there are more than are seen; and the part of it that stands for those.</summary>
    public Rect ChestBar { get; private set; }
    public Rect ChestBarShown => (chestRoom + Bag.Columns - 1) / Bag.Columns is var rows ? new(ChestBar.X, ChestBar.Y + ChestBar.H * chestTop / rows, ChestBar.W, ChestBar.H * ChestRows / rows) : default;

    // Each slot of a chest as its rows are scrolled: one out of sight has its place above or below those seen, for the gamepad's focus to move towards.
    void PlaceChestSlots()
    {
        for (int i = 0; i < Bag.MostChest; i++)
            Slots[Bag.FirstChest + i] = At(chestLeft + i % Bag.Columns * (SlotSize + Gap), chestFirst + (i / Bag.Columns - chestTop) * (SlotSize + Gap), SlotSize, SlotSize);
    }
}
