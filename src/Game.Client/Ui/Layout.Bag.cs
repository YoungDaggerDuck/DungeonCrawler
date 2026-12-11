// The bag's window (Layout.cs is the hub): a panel that wraps the hotbar's row, with three rows of ten slots
// above it, each column standing over the hotbar's, and a title row at the top where the name of the slot
// pointed at is shown. Slots 0 to 9 are the hotbar's, wherever they are drawn; 10 to 39 are the rows above,
// the top row first.

using Engine;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>The panel's padding, its title row's height, and the gap between the bag's rows and the hotbar's, in art pixels.</summary>
    public const int Pad = 4, TitleHigh = 10, RowsGap = 6;

    /// <summary>The bag's panel, round the hotbar's row and the rows above it.</summary>
    public Rect BagPanel { get; private set; }

    /// <summary>The title row at the top of the panel.</summary>
    public Rect BagTitle { get; private set; }

    /// <summary>Where the line between the bag's rows and the hotbar's is drawn.</summary>
    public Rect BagDivider { get; private set; }

    /// <summary>Every slot's place, by its number: the hotbar's first.</summary>
    public Rect[] Slots { get; } = new Rect[Bag.Slots];

    void PlaceBag()
    {
        int rows = Bag.Rows - 1, rowsHigh = rows * SlotSize + (rows - 1) * Gap;
        int rowsTop = rowTop - RowsGap - rowsHigh;
        int top = rowsTop - TitleHigh - Pad, left = rowLeft - Pad;
        BagPanel = At(left, top, RowWide + 2 * Pad, rowTop + SlotSize + Pad - top);
        BagTitle = At(rowLeft, top + Pad, RowWide, TitleHigh);
        BagDivider = At(rowLeft, rowTop - RowsGap / 2, RowWide, 1);
        for (int slot = 0; slot < Bag.Slots; slot++)
        {
            int column = slot % Bag.Columns, row = slot / Bag.Columns;
            int y = row == 0 ? rowTop : rowsTop + (row - 1) * (SlotSize + Gap);
            Slots[slot] = At(rowLeft + column * (SlotSize + Gap), y, SlotSize, SlotSize);
        }
    }
}
