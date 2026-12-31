// The bag's window (Layout.cs is the hub; decisions 0250 and 0251). All of it is open at once, on Tab, and nothing of it is over the player, who stays in the middle of the window: the camera does not move for it. The owner, 31 December 2026: "Have just on tab but include crafting etc. Dont move
// camera when opening"; and of five of them drawn to choose from: "I actually quite like the mirror! Let's rock that for now!!". It is in frames of oak (OakArt.cs, BagView.Frame).
//
//   the inventory    at the foot of the window, under the player's feet: a frame round the hotbar's row, with three rows of ten slots above it, each column standing over the hotbar's. Slots 0 to 9 are the hotbar's, wherever they are drawn; 10 to 39 the rows above, the top row first
//   its pockets      what has slots of its own (Bag.Purse.cs), smaller ones, in two pockets on the head of it: to the left of the player's feet arrows and bullets, to their right coins, the dearest first, each with its name in small letters
//   the mirror       to the right, from under the hearts to the foot of the bag's rows (decision 0034): two tabs, gear and skills, and under them either whoever plays, as they are dressed, in a glass, with head, body, legs and how much armour that is to its left, rings and
//                    artifacts to its right, the four accessories under it, and under those what all of it adds up to (GearSums.cs); or the skills, one under the other
//   crafting         to the left, as high (Layout.Crafting.cs)
//
// So what stands to either side ends a little above the hotbar's row ("the bottom "inventory" row that is not active 1-9 items so to speak"). The button that puts things away into chests nearby is a small one beside the pocket for coins.

using Engine;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>In art pixels: a panel's padding, and that of a frame of oak: a beam and a pixel; the gap between the bag's rows and the hotbar's; a tab's width and height.</summary>
    public const int Pad = 4, FramePad = OakArt.Thick + 1, RowsGap = 6, TabWide = 42, TabHigh = 11;

    /// <summary>How broad and how high what stands to either side of the bag is; how far its left end is from the hotbar's, to one side and to the other; and how far its foot is over the hotbar's head.</summary>
    public const int SideWide = 97, SideHigh = 182, SideLeft = 102, SideRight = 224, SideFoot = 1;

    /// <summary>A slot for arrows or coins, smaller than the others (the owner, 31 December 2026: "Make coins and ammo slots smaller (in a way they still fit in a nice way. Write ammo and coins below or above with small font"), the gap between two of them, and how high a pocket stands over the bag.</summary>
    public const int SmallSlot = InterfaceArt.SmallSlot, SmallGap = 1, PocketHigh = 27, PocketPad = OakArt.Thin + 2;

    /// <summary>The inventory's frame, round the hotbar's row and the rows above it.</summary>
    public Rect BagPanel { get; private set; }

    /// <summary>Where the line between the bag's rows and the hotbar's is drawn.</summary>
    public Rect BagDivider { get; private set; }

    /// <summary>The pocket for arrows and bullets, and the one for coins, as far as they stand over the bag; and where each is named.</summary>
    public Rect LoadsPocket { get; private set; }
    public Rect CoinsPocket { get; private set; }
    public Rect LoadsName { get; private set; }
    public Rect CoinsName { get; private set; }

    /// <summary>What stands to the right: its frame, its two tabs (gear, skills), and where its content goes.</summary>
    public Rect PagePanel { get; private set; }
    public Rect[] Tabs { get; } = new Rect[2];
    public Rect Page { get; private set; }

    /// <summary>The glass between what is worn; and where it is told what all of it adds up to.</summary>
    public Rect Glass { get; private set; }
    public Rect Sums { get; private set; }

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
    const int PutAwayWide = 16, PutAwayHigh = 13;

    /// <summary>Each skill's place on the skills page, by the order of Content's Skills: one under the other.</summary>
    public Rect[] SkillRows { get; } = new Rect[Skills.All.Length];

    /// <summary>Every slot's place, by its number: the hotbar's first, then the bag's, the gear's, the small ones, and an open chest's last (Layout.Chest.cs).</summary>
    public Rect[] Slots { get; } = new Rect[Bag.PastChest];

    void PlaceBag()
    {
        int rows = Bag.Rows - 1, rowsHigh = rows * SlotSize + (rows - 1) * Gap, rowsTop = rowTop - RowsGap - rowsHigh, top = rowsTop - FramePad;
        BagPanel = At(rowLeft - FramePad, top, RowWide + 2 * FramePad, rowTop + SlotSize + FramePad - top);
        BagDivider = At(rowLeft, rowTop - RowsGap / 2 - 1, RowWide, 2);
        for (int slot = 0; slot < Bag.Slots; slot++)
        {
            int column = slot % Bag.Columns, row = slot / Bag.Columns;
            int y = row == 0 ? rowTop : rowsTop + (row - 1) * (SlotSize + Gap);
            Slots[slot] = At(rowLeft + column * (SlotSize + Gap), y, SlotSize, SlotSize);
        }

        // The two pockets, one from the bag's left end and one to its right: between them stand the player's feet.
        const int step = SmallSlot + SmallGap, loadsWide = Bag.LoadSlots * step - SmallGap + 2 * PocketPad, coinsWide = Bag.CoinSlots * step - SmallGap + 2 * PocketPad;
        int pocketTop = top - PocketHigh, smallTop = top - SmallSlot - 2, loads = rowLeft - FramePad, coins = rowLeft + RowWide + FramePad - coinsWide;
        LoadsPocket = At(loads, pocketTop, loadsWide, PocketHigh);
        CoinsPocket = At(coins, pocketTop, coinsWide, PocketHigh);
        for (int i = 0; i < Bag.LoadSlots; i++) Slots[Bag.FirstLoad + i] = At(loads + PocketPad + i * step, smallTop, SmallSlot, SmallSlot);
        for (int i = 0; i < Bag.CoinSlots; i++) Slots[Bag.FirstCoin + i] = At(coins + PocketPad + i * step, smallTop, SmallSlot, SmallSlot);
        LoadsName = At(loads + PocketPad, pocketTop + OakArt.Thin, loadsWide - 2 * PocketPad, smallTop - pocketTop - OakArt.Thin);
        CoinsName = At(coins + PocketPad, pocketTop + OakArt.Thin, coinsWide - 2 * PocketPad, smallTop - pocketTop - OakArt.Thin);
        PutAway = At(coins - PutAwayWide - 1, smallTop, PutAwayWide, PutAwayHigh);

        // The mirror: the glass with what is worn round it, and what it all adds up to.
        int side = rowLeft + SideRight, x = side + FramePad + 1, sideTop = rowTop - SideFoot - SideHigh, y0 = sideTop + FramePad + 1, inner = SideWide - 2 * FramePad - 2, content = y0 + TabHigh + Gap;
        PagePanel = At(side, sideTop, SideWide, SideHigh);
        for (int t = 0; t < Tabs.Length; t++) Tabs[t] = At(x + t * (inner - TabWide), y0, TabWide, TabHigh);
        Page = At(x, content, inner, sideTop + SideHigh - FramePad - content);
        // (The gear's numbers go head, body, legs, four accessories, two artifacts, two rings.)
        const int down = SlotSize + Gap;
        int far = x + inner - SlotSize, under = content + OakArt.GlassHigh + 3;
        for (int g = 0; g < Bag.GearSlots; g++)
            Slots[Bag.FirstGear + g] = g < 3 ? At(x, content + g * down, SlotSize, SlotSize) : g < 7 ? At(x + ((g - 3) * (inner - SlotSize) + 1) / 3, under, SlotSize, SlotSize)
                : At(far, content + (g < 9 ? g - 5 : g - 9) * down, SlotSize, SlotSize);
        ArmourSum = At(x, content + 3 * down, SlotSize, SlotSize);
        Glass = At(x + (inner - OakArt.GlassWide) / 2, content, OakArt.GlassWide, OakArt.GlassHigh);
        Sums = At(x, under + down + 1, inner, sideTop + SideHigh - FramePad - under - down - 1);
        for (int k = 0; k < SkillRows.Length; k++) SkillRows[k] = At(x, content + k * (SkillHigh + 3), inner, SkillHigh);
    }

    // How high a skill's line and the bar under it are.
    const int SkillHigh = 15;
}
