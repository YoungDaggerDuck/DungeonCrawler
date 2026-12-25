// The player's map (Layout.cs is the hub; decision 0155): a sheet of paper over nearly the whole window, and under it a line that says how it is worked. The world stands still behind it, as behind the pause menu, so it is the one other window that may lie over the player.

using Engine;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>In the interface's art pixels: the largest the sheet gets, and what is left round it.</summary>
    public const int MapWidest = 760, MapHighest = 430, MapRound = 7;

    /// <summary>The sheet; how large it is in the interface's art pixels; and the line under it.</summary>
    public Rect Map { get; private set; }
    public int MapWide { get; private set; }
    public int MapHigh { get; private set; }
    public Rect MapHint { get; private set; }

    void PlaceMap()
    {
        MapWide = Math.Clamp(gridW - 2 * MapRound, 40, MapWidest);
        MapHigh = Math.Clamp(gridH - 2 * MapRound - Line - 3, 40, MapHighest);
        int x = (gridW - MapWide) / 2, y = Math.Max(MapRound, (gridH - MapHigh - Line - 3) / 2);
        Map = At(x, y, MapWide, MapHigh);
        MapHint = At(0, y + MapHigh + 2, gridW, Line + 2);
    }
}
