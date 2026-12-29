// The bag's window (Layout.cs is the hub). The inventory is a panel with no title that wraps the hotbar's row,
// with three rows of ten slots above it, each column standing over the hotbar's. Slots 0 to 9 are the
// hotbar's, wherever they are drawn; 10 to 39 are the rows above, the top row first.
//
// Above the inventory is the page (decision 0034): two tabs, gear and skills, and under them either the gear
// slots (40 to 50: head, body, legs, two trinkets and four enchantments in a row, and at its end two rings one over the
// other, decision 0205) or the skills, three to a row. Beside the inventory, to its right, is room left for the crafting window (Beside).

using Engine;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>The panels' padding, the gap between the bag's rows and the hotbar's, a tab's width and height, and the page's content height, in art pixels: as much as leaves two slots one over the other beside the tabs.</summary>
    public const int Pad = 4, RowsGap = 6, TabWide = 40, TabHigh = 11, PageHigh = 2 * SlotSize + Gap - TabHigh - Gap;

    /// <summary>The inventory's panel, round the hotbar's row and the rows above it.</summary>
    public Rect BagPanel { get; private set; }

    /// <summary>Where the line between the bag's rows and the hotbar's is drawn.</summary>
    public Rect BagDivider { get; private set; }

    /// <summary>The page above the inventory: its panel, its two tabs (gear, skills), and where its content goes.</summary>
    public Rect PagePanel { get; private set; }
    public Rect[] Tabs { get; } = new Rect[2];
    public Rect Page { get; private set; }

    /// <summary>The button beside the tabs that puts what the bag holds into the chests nearby (decision 0208), and whether there are any: only then is it there. Said by the interface.</summary>
    public Rect PutAway { get; private set; }
    public bool ChestsNear
    {
        get => chestsNear;
        set
        {
            if (value == chestsNear) return;
            chestsNear = value;
            bagFocus = gearFocus = craftingBagFocus = craftingGearFocus = null;
        }
    }
    bool chestsNear;
    const int PutAwayWide = 54;

    /// <summary>Skills to a row on the skills page: two rows hold the five there are, and a sixth.</summary>
    public const int SkillColumns = 3;

    /// <summary>Each skill's place on the skills page, by the order of Content's Skills: three to a row.</summary>
    public Rect[] SkillRows { get; } = new Rect[Skills.All.Length];

    /// <summary>Room to the right of the inventory and the page, for the crafting window (milestone 10): it may be narrow.</summary>
    public Rect Beside { get; private set; }

    /// <summary>Every slot's place, by its number: the hotbar's first, then the bag's and the gear's, and an open chest's last (Layout.Chest.cs).</summary>
    public Rect[] Slots { get; } = new Rect[Bag.PastChest];

    void PlaceBag()
    {
        int rows = Bag.Rows - 1, rowsHigh = rows * SlotSize + (rows - 1) * Gap;
        int rowsTop = rowTop - RowsGap - rowsHigh;
        int top = rowsTop - Pad, left = rowLeft - Pad, wide = RowWide + 2 * Pad;
        BagPanel = At(left, top, wide, rowTop + SlotSize + Pad - top);
        BagDivider = At(rowLeft, rowTop - RowsGap / 2, RowWide, 1);
        for (int slot = 0; slot < Bag.Slots; slot++)
        {
            int column = slot % Bag.Columns, row = slot / Bag.Columns;
            int y = row == 0 ? rowTop : rowsTop + (row - 1) * (SlotSize + Gap);
            Slots[slot] = At(rowLeft + column * (SlotSize + Gap), y, SlotSize, SlotSize);
        }

        int pageHigh = Pad + TabHigh + Gap + PageHigh + Pad, pageTop = top - Gap - pageHigh;
        PagePanel = At(left, pageTop, wide, pageHigh);
        for (int t = 0; t < Tabs.Length; t++) Tabs[t] = At(rowLeft + t * (TabWide + Gap), pageTop + Pad, TabWide, TabHigh);
        PutAway = At(rowLeft + RowWide - SlotSize - Gap - PutAwayWide, pageTop + Pad, PutAwayWide, TabHigh);
        int contentTop = pageTop + Pad + TabHigh + Gap;
        Page = At(rowLeft, contentTop, RowWide, PageHigh);
        // The gear in a row at the page's foot; the rings at its right end, the first over the second, beside the tabs.
        int slotTop = contentTop + PageHigh - SlotSize, ring = Bag.FirstRingSlot - Bag.FirstGear;
        for (int g = 0; g < Bag.GearSlots; g++)
            Slots[Bag.FirstGear + g] = At(rowLeft + Math.Min(g, ring) * (SlotSize + Gap), g == ring ? slotTop - SlotSize - Gap : slotTop, SlotSize, SlotSize);
        int cellWide = (RowWide - (SkillColumns - 1) * Gap) / SkillColumns, cellHigh = PageHigh / 2;
        for (int k = 0; k < SkillRows.Length; k++)
            SkillRows[k] = At(rowLeft + k % SkillColumns * (cellWide + Gap), contentTop + k / SkillColumns * cellHigh, cellWide, cellHigh);

        int besideLeft = left + wide + Gap;
        Beside = At(besideLeft, pageTop, Math.Max(0, gridW - Edge - besideLeft), top + (rowTop + SlotSize + Pad - top) - pageTop);
    }
}
