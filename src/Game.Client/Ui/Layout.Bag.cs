// The bag's window (Layout.cs is the hub; decision 0250). All of it is open at once, on Tab, and nothing of it is over the player, who stays in the middle of the window: the camera does not move for it. The owner, 31 December 2026: "Have just on tab but include crafting etc. Dont move
// camera when opening", and "for inventory, have crafting to the left of inventory ... Then space for ammo and coins to the right".
//
//   the inventory    at the foot of the window, under the player's feet: a panel with no title that wraps the hotbar's row, with three rows of ten slots above it, each column standing over the hotbar's. Slots 0 to 9 are the hotbar's, wherever they are drawn; 10 to 39 the rows above, the top row first
//   to its right     what has slots of its own (Bag.Purse.cs), smaller ones, level with those three rows: two columns for arrows and bullets, and one for coins, the dearest first, each with its name over it in small letters
//   over that        the page (decision 0034): two tabs, gear and skills, and under them either the gear slots, in three columns (head, body and legs, and under them a shield with all of their armour in it; four accessories; two rings and two artifacts), or the skills, one under the other
//   to its left      crafting (Layout.Crafting.cs), from the head of the page to the foot of those three rows
//
// So what stands to either side ends a little above the hotbar's row ("the bottom "inventory" row that is not active 1-9 items so to speak"). The button that puts things away into chests nearby stands over the inventory's right end.

using Engine;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>In art pixels: the panels' padding, the gap between the bag's rows and the hotbar's, a tab's width and height.</summary>
    public const int Pad = 4, RowsGap = 6, TabWide = 31, TabHigh = 11;

    /// <summary>Slots to a row to the right of the bag, for ammunition and coins and over them for what is worn; how broad its panels are; and how high the page's content is, four rows of them.</summary>
    public const int SideColumns = 3, SideWide = SideColumns * SlotSize + (SideColumns - 1) * Gap + 2 * Pad, PageHigh = 4 * SlotSize + 3 * Gap;

    /// <summary>A slot for arrows or coins, smaller than the others (the owner, 31 December 2026: "Make coins and ammo slots smaller (in a way they still fit in a nice way. Write ammo and coins below or above with small font"), and the gap between two of them.</summary>
    public const int SmallSlot = 16, SmallGap = 3;

    /// <summary>How near the window's edges the bag's outermost panels may come.</summary>
    const int Margin = 3;

    /// <summary>The inventory's panel, round the hotbar's row and the rows above it.</summary>
    public Rect BagPanel { get; private set; }

    /// <summary>Where the line between the bag's rows and the hotbar's is drawn.</summary>
    public Rect BagDivider { get; private set; }

    /// <summary>The panel for arrows, bullets and coins, to the right of the inventory, as high as its three rows.</summary>
    public Rect SmallPanel { get; private set; }

    /// <summary>Over the slots for ammunition, and over those for coins: where each is named.</summary>
    public Rect LoadsName { get; private set; }
    public Rect CoinsName { get; private set; }

    /// <summary>The page over that: its panel, its two tabs (gear, skills), and where its content goes.</summary>
    public Rect PagePanel { get; private set; }
    public Rect[] Tabs { get; } = new Rect[2];
    public Rect Page { get; private set; }

    /// <summary>The place under the legs that no slot takes: where a shield stands with all of their armour in it.</summary>
    public Rect ArmourSum { get; private set; }

    /// <summary>The button that puts what the bag holds into the chests nearby (decision 0208), and whether there are any: only then is it there. Said by the interface.</summary>
    public Rect PutAway { get; private set; }
    public bool ChestsNear
    {
        get => chestsNear;
        set
        {
            if (value == chestsNear) return;
            chestsNear = value;
            skillsFocus = gearFocus = null;
        }
    }
    bool chestsNear;
    const int PutAwayWide = 54;

    /// <summary>Each skill's place on the skills page, by the order of Content's Skills: one under the other.</summary>
    public Rect[] SkillRows { get; } = new Rect[Skills.All.Length];

    /// <summary>Every slot's place, by its number: the hotbar's first, then the bag's, the gear's, the small ones, and an open chest's last (Layout.Chest.cs).</summary>
    public Rect[] Slots { get; } = new Rect[Bag.PastChest];

    void PlaceBag()
    {
        int rows = Bag.Rows - 1, rowsHigh = rows * SlotSize + (rows - 1) * Gap;
        int rowsTop = rowTop - RowsGap - rowsHigh;
        int top = rowsTop - Pad, left = rowLeft - Pad, wide = RowWide + 2 * Pad, high = rowTop + SlotSize + Pad - top;
        BagPanel = At(left, top, wide, high);
        BagDivider = At(rowLeft, rowTop - RowsGap / 2, RowWide, 1);
        for (int slot = 0; slot < Bag.Slots; slot++)
        {
            int column = slot % Bag.Columns, row = slot / Bag.Columns;
            int y = row == 0 ? rowTop : rowsTop + (row - 1) * (SlotSize + Gap);
            Slots[slot] = At(rowLeft + column * (SlotSize + Gap), y, SlotSize, SlotSize);
        }

        // Arrows and bullets in two columns, coins in the third, their last row level with the bag's third.
        int side = left + wide + Gap, x = side + Pad;
        Rect Cell(int column, int y) => At(x + column * (SlotSize + Gap), y, SlotSize, SlotSize);
        SmallPanel = At(side, top, SideWide, rowsHigh + 2 * Pad);
        const int step = SmallSlot + SmallGap, loadsWide = 2 * SmallSlot + SmallGap, coinsAt = SideWide - 2 * Pad - SmallSlot;
        int smallTop = rowsTop + rowsHigh - 3 * SmallSlot - 2 * SmallGap;
        for (int i = 0; i < Bag.LoadSlots; i++) Slots[Bag.FirstLoad + i] = At(x + i % 2 * step, smallTop + i / 2 * step, SmallSlot, SmallSlot);
        for (int i = 0; i < Bag.CoinSlots; i++) Slots[Bag.FirstCoin + i] = At(x + coinsAt, smallTop + i * step, SmallSlot, SmallSlot);
        LoadsName = At(x, rowsTop, loadsWide, smallTop - rowsTop);
        CoinsName = At(x + coinsAt, rowsTop, SmallSlot, smallTop - rowsTop);

        // The page over it, as broad.
        int pageHigh = Pad + TabHigh + Gap + PageHigh + Pad, pageTop = top - Gap - pageHigh, contentTop = pageTop + Pad + TabHigh + Gap;
        PagePanel = At(side, pageTop, SideWide, pageHigh);
        for (int t = 0; t < Tabs.Length; t++) Tabs[t] = At(x + t * (TabWide + Gap), pageTop + Pad, TabWide, TabHigh);
        Page = At(x, contentTop, SideWide - 2 * Pad, PageHigh);
        // (The gear's numbers go head, body, legs, four accessories, two artifacts, two rings.)
        for (int g = 0; g < Bag.GearSlots; g++)
        {
            (int column, int row) = g < 3 ? (0, g) : g < 7 ? (1, g - 3) : g < 9 ? (2, g - 5) : (2, g - 9);
            Slots[Bag.FirstGear + g] = Cell(column, contentTop + row * (SlotSize + Gap));
        }
        ArmourSum = Cell(0, contentTop + 3 * (SlotSize + Gap));
        for (int k = 0; k < SkillRows.Length; k++)
            SkillRows[k] = At(x, contentTop + k * (PageHigh / SkillRows.Length), SideWide - 2 * Pad, PageHigh / SkillRows.Length);

        PutAway = At(left + wide - PutAwayWide, top - Gap - TabHigh, PutAwayWide, TabHigh);
    }
}
