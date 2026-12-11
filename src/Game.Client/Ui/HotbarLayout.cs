// Where the hotbar is (engine guide §9): a record of every position, worked out from the window's size and
// the interface's scale. Drawing and clicking read the same record, so a slot is always where it looks.
//
// The hotbar is ten slots in a row along the foot of the window, centred.

using Engine;
using Game.Sim;

namespace Game.Ui;

/// <param name="Scale">Window pixels to one pixel of the interface's art: a whole number.</param>
/// <param name="Slots">Each slot's place, in window pixels.</param>
public sealed record HotbarLayout(int Width, int Height, int Scale, Rect[] Slots)
{
    /// <summary>A slot's side, the gap between two, and the gap under the row: in the interface's art pixels.</summary>
    public const int SlotSize = 20, Gap = 2, Foot = 5;

    public static HotbarLayout For(int width, int height, int scale)
    {
        int row = Hotbar.Slots * SlotSize + (Hotbar.Slots - 1) * Gap;
        // Centred on a whole pixel of the interface's art, so that every slot sits on its grid.
        int left = (width / scale - row) / 2 * scale, top = height - (SlotSize + Foot) * scale;
        var slots = new Rect[Hotbar.Slots];
        for (int i = 0; i < slots.Length; i++)
            slots[i] = new Rect(left + i * (SlotSize + Gap) * scale, top, SlotSize * scale, SlotSize * scale);
        return new HotbarLayout(width, height, scale, slots);
    }

    /// <summary>The slot under a point of the window, or −1.</summary>
    public int SlotAt(double x, double y) => Array.FindIndex(Slots, slot => slot.Contains(x, y));

    /// <summary>True if a point of the window is over the hotbar, a slot or the gap between two: a click there is the interface's.</summary>
    public bool Covers(double x, double y) =>
        x >= Slots[0].X && x < Slots[^1].Right && y >= Slots[0].Y && y < Slots[0].Bottom;
}
