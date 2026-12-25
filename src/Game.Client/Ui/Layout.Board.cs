// The tavern's notice board, read (Layout.cs is the hub; decision 0147), as it was shown to the owner on 24 December 2026: the board as one stands before it, under its red roof, at the right of the window, with the world and the player in it on the left; two rows across and three down of notes, and the one that is
// looked at held up large beside them. Here too are the promises the player has taken on, which are shown at the upper right corner while no window is open: the notes column begins under them.

using Engine;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>In art pixels: the board within its frame, how far its roof stands out over it, across and up; a sheet of it, held up; and the room all of it needs, with a strip of the world beside it.</summary>
    public const int BoardWide = 272, BoardHigh = 204, RoofAcross = 6, RoofUp = 21, SheetWide = 128, SheetHigh = 185, BoardNeedWide = 394, BoardNeedHigh = 232;

    /// <summary>How broad and high each of the notes on it is, and how far in from the board's own corner it hangs, as tools/mockups/export_board.py draws them.</summary>
    public static readonly IReadOnlyList<(int X, int Y, int Wide, int High)> NoteSheets = [(14, 14, 48, 52), (70, 17, 46, 50), (17, 80, 46, 48), (70, 78, 50, 54), (15, 140, 50, 50), (72, 141, 46, 50)];

    /// <summary>The largest scale at which the board fits a window.</summary>
    public static int FitsBoard(int width, int height) => Math.Max(1, Math.Min(width / BoardNeedWide, height / BoardNeedHigh));

    /// <summary>All of it, roof and all; the board without its roof; its notes, by their place on it; and the one held up.</summary>
    public Rect BoardPanel { get; private set; }
    public Rect BoardWood { get; private set; }
    public Rect[] NotePapers { get; } = new Rect[6];
    public Rect NoteLarge { get; private set; }

    /// <summary>On the one held up: the small stage with who wrote it, its title, its words, who they are, what they give, how it stands, and the button that promises it.</summary>
    public Rect NoteFace { get; private set; }
    public Rect NoteTitle { get; private set; }
    public Rect NoteWords { get; private set; }
    public Rect NoteFrom { get; private set; }
    public Rect NotePays { get; private set; }
    public Rect NoteStands { get; private set; }
    public Rect NoteButton { get; private set; }

    /// <summary>In art pixels: how broad and high the panel of a promise is, and how many there may be.</summary>
    public const int PromiseWide = 106, PromiseHigh = 27, PromisesMost = 3;

    /// <summary>The promises, from the top.</summary>
    public Rect[] Promises { get; } = new Rect[PromisesMost];

    /// <summary>How many promises are shown now, which the notes column begins under: the interface says it each frame.</summary>
    public int PromisesShown { get; set; }

    void PlaceBoard()
    {
        int left = Math.Max(Edge, gridW - Edge - RoofAcross - BoardWide), top = Math.Max(RoofUp + 1, (gridH - BoardHigh - RoofUp) / 2 + RoofUp - 1);
        BoardWood = At(left, top, BoardWide, BoardHigh);
        BoardPanel = At(left - RoofAcross, top - RoofUp, BoardWide + 2 * RoofAcross, BoardHigh + RoofUp);
        for (int i = 0; i < NotePapers.Length; i++) NotePapers[i] = At(left + NoteSheets[i].X, top + NoteSheets[i].Y, NoteSheets[i].Wide, NoteSheets[i].High);
        int x = left + 132, y = top + 10;
        NoteLarge = At(x, y, SheetWide, SheetHigh);
        NoteFace = At(x + 7, y + 8, SheetWide - 14, 62);
        NoteTitle = At(x + 10, y + 74, SheetWide - 20, Line);
        NoteWords = At(x + 10, y + 90, SheetWide - 20, 4 * Line);
        NoteFrom = At(x + 10, y + 132, SheetWide - 20, Line);
        NotePays = At(x + 10, y + 148, 56, 16);
        NoteButton = At(x + 68, y + 149, 51, 14);
        NoteStands = At(x + 10, y + 167, SheetWide - 20, Line);

        for (int i = 0; i < Promises.Length; i++) Promises[i] = At(gridW - Edge - PromiseWide, Edge + i * (PromiseHigh + 2), PromiseWide, PromiseHigh);
    }
}
