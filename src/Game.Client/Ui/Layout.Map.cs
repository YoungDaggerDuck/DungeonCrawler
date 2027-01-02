// The player's map and the pages behind it (Layout.cs is the hub; decisions 0155 and 0156): a sheet of paper over nearly the whole window, tabs along its top, and under it a line that says how it is worked. The world stands still behind it, as behind the pause menu, so it is the one other window that may lie over the player.

using Engine;
using Game.Content;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>In the interface's art pixels: the largest the sheet gets, and what is left round it; how broad and high a tab is; and how far from the sheet's edge what is written on it begins.</summary>
    public const int MapWidest = 760, MapHighest = 430, MapRound = 5, BookTabWide = 54, BookTabHigh = 12, BookIn = 14;

    /// <summary>The sheet; how large it is in the interface's art pixels; and the line under it.</summary>
    public Rect Map { get; private set; }
    public int MapWide { get; private set; }
    public int MapHigh { get; private set; }
    public Rect MapHint { get; private set; }

    /// <summary>The tabs along its top, by BookPage.</summary>
    public Rect[] BookTabs { get; } = new Rect[5];

    /// <summary>The page of what people have asked for: a row to each of the lines, what is written of the one that is looked at, and what puts it at the corner of the screen or takes it away.</summary>
    public Rect[] ErrandRows { get; } = new Rect[Math.Max(6, ErrandLines.All.Length)];
    public Rect ErrandDetail { get; private set; }
    public Rect ErrandShows { get; private set; }

    /// <summary>The page of the fish: a cell to each, Grandfather's the last; what is known of the one that is looked at, beside them; and along the foot what is on the line for good.</summary>
    public Rect[] FishCells { get; } = new Rect[Fishes.All.Length + 1];
    public int FishColumns { get; private set; }
    public Rect FishDetail { get; private set; }
    public Rect[] TackleCells { get; } = new Rect[7];

    /// <summary>Where one turns to the sheet before and to the next, on a page that has several.</summary>
    public Rect SheetBack { get; private set; }
    public Rect SheetOn { get; private set; }

    /// <summary>The page of the flowers: a leaf of the green book to each, two rows of four; what is known of the one looked at stands where a fish's does.</summary>
    public Rect[] FlowerCells { get; } = new Rect[Flowers.All.Length];
    public const int FlowerColumns = 4;

    void PlaceMap()
    {
        MapWide = Math.Clamp(gridW - 2 * MapRound, 40, MapWidest);
        MapHigh = Math.Clamp(gridH - 2 * MapRound - BookTabHigh - Line - 1, 40, MapHighest);
        int x = (gridW - MapWide) / 2, y = Math.Max(MapRound, (gridH - MapHigh - BookTabHigh - Line - 1) / 2) + BookTabHigh - 1;
        Map = At(x, y, MapWide, MapHigh);
        MapHint = At(0, y + MapHigh + 1, gridW, Line + 2);
        for (int k = 0; k < BookTabs.Length; k++) BookTabs[k] = At(x + 12 + k * (BookTabWide + 3), y - BookTabHigh + 1, BookTabWide, BookTabHigh);

        const int row = 30, list = 132, foot = 20, aside = 142;
        int top = y + BookIn - 1, high = MapHigh - 2 * BookIn + 2;
        for (int k = 0; k < ErrandRows.Length; k++) ErrandRows[k] = At(x + BookIn, top + k * Math.Min(row + 1, high / ErrandRows.Length), list, Math.Min(row, high / ErrandRows.Length - 1));
        ErrandDetail = At(x + BookIn + list + 14, top, MapWide - 2 * BookIn - list - 14, high);
        ErrandShows = At(x + BookIn + list + 14, top + high - 11, 116, 11);

        FishColumns = 8;
        int rows = (FishCells.Length + FishColumns - 1) / FishColumns, wide = Math.Clamp((MapWide - 2 * BookIn - aside - 14) / FishColumns, 16, 48), cell = Math.Clamp((high - foot - 5) / rows, 18, 48);
        for (int k = 0; k < FishCells.Length; k++) FishCells[k] = At(x + BookIn + k % FishColumns * wide, top + k / FishColumns * cell, wide, cell);
        FishDetail = At(x + MapWide - BookIn - aside, top, aside, high);
        int leafWide = (MapWide - 2 * BookIn - aside - 12) / FlowerColumns, leafHigh = high / 2;
        for (int k = 0; k < FlowerCells.Length; k++) FlowerCells[k] = At(x + BookIn + k % FlowerColumns * leafWide, top + k / FlowerColumns * leafHigh, leafWide, leafHigh);
        (SheetBack, SheetOn) = (At(x + BookIn + FishColumns * wide - 52, top + high - 17, 14, 14), At(x + BookIn + FishColumns * wide - 16, top + high - 17, 14, 14));
        for (int k = 0; k < TackleCells.Length; k++) TackleCells[k] = At(x + BookIn + 50 + k * 22, top + high - foot, 22, foot);
    }
}
