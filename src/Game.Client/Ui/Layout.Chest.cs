// The window of a chest that is open (Layout.cs is the hub; decision 0169): over the bag, in place of the page with the gear and the skills, each of its three rows of ten standing over the bag's own columns, so that what goes from one to the other goes straight up or down. Over them, on the chest's lid, its name, and to the right of that four buttons: everything out,
// everything in, only what it has some of already, and the chest put in order. Its slots are numbered on from the gear's, as the bag's moves number them (Game.Sim's Bag.Chest.cs), and are in Slots with the rest.

using Engine;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>In art pixels: how high the lid with its name and buttons is, how high the whole window, how broad each button, and the room all of it needs with the bag under it and the hearts over it.</summary>
    public const int ChestLid = 16, ChestHigh = Pad + ChestLid + Bag.ChestSlots / Bag.Columns * (SlotSize + Gap) - Gap + Pad, ChestNeedHigh = 218;
    static readonly int[] chestButtonsWide = [46, 42, 15, 15];
    const int ChestButtonHigh = 11, ChestNameIn = 17;

    /// <summary>The largest scale at which the window of a chest fits a window.</summary>
    public static int FitsChest(int width, int height) => Math.Max(1, Math.Min(width / NeedWide, height / ChestNeedHigh));

    /// <summary>The window; its name on the lid; and its buttons, as ChestButton names them.</summary>
    public Rect ChestPanel { get; private set; }
    public Rect ChestName { get; private set; }
    public Rect[] ChestButtons { get; } = new Rect[4];

    void PlaceChest()
    {
        int left = (int)(BagPanel.X / Scale), wide = (int)(BagPanel.W / Scale), top = (int)(BagPanel.Y / Scale) - Gap - ChestHigh;
        ChestPanel = At(left, top, wide, ChestHigh);
        int x = left + wide - Pad;
        for (int i = ChestButtons.Length - 1; i >= 0; i--)
        {
            x -= chestButtonsWide[i];
            ChestButtons[i] = At(x, top + Pad, chestButtonsWide[i], ChestButtonHigh);
            x -= Gap;
        }
        ChestName = At(left + ChestNameIn, top + Pad, x - left - ChestNameIn, ChestButtonHigh);
        for (int i = 0; i < Bag.ChestSlots; i++)
            Slots[Bag.FirstChest + i] = At(rowLeft + i % Bag.Columns * (SlotSize + Gap), top + Pad + ChestLid + i / Bag.Columns * (SlotSize + Gap), SlotSize, SlotSize);
    }
}
