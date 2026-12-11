// The heads-up display (Layout.cs is the hub): what is shown while no window is open. The health bar in the
// top-left corner; the hotbar's ten slots along the foot of the window, centred; a line above the hotbar that
// names what is held; a column of notes in the top-right corner (what was taken up, and the like); and the
// band at the top between them where notices are (that a save could not be read, say).

using Engine;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>The health bar's size, the notes column's width, a note's line, how many notes show, and the notice band's widest, in art pixels.</summary>
    public const int HealthWide = 66, HealthHigh = 7, NotesWide = 84, NoteLine = 12, NotesShown = 5, NoticeWidest = 240;

    /// <summary>The width of the hotbar's row of slots, in art pixels.</summary>
    public const int RowWide = Bag.Columns * SlotSize + (Bag.Columns - 1) * Gap;

    public Rect Health { get; private set; }

    /// <summary>The hotbar's row, gaps and all: a click on it is the interface's.</summary>
    public Rect Hotbar { get; private set; }

    /// <summary>Where the name of what is held is shown, just above the hotbar.</summary>
    public Rect HeldLine { get; private set; }

    /// <summary>The notes column, top right: a line for each note, the newest at the top.</summary>
    public Rect Notes { get; private set; }

    /// <summary>Where notices may be, top centre, clear of the health bar and the notes; how far down they may reach depends on what is open (NoticeBottom).</summary>
    public Rect Notices { get; private set; }

    // The hotbar row's left and top, in art pixels: the bag's columns stand over it.
    int rowLeft, rowTop;

    void PlaceHud()
    {
        Health = At(Edge, Edge, HealthWide, HealthHigh);
        rowLeft = (gridW - RowWide) / 2;
        rowTop = gridH - Foot - SlotSize;
        Hotbar = At(rowLeft, rowTop, RowWide, SlotSize);
        HeldLine = At(rowLeft, rowTop - Gap - Line, RowWide, Line);
        Notes = At(gridW - Edge - NotesWide, Edge, NotesWide, NoteLine * NotesShown);
        // Between the health bar and the notes, as near the middle of the window as it will go.
        int from = Edge + HealthWide + 4, to = gridW - Edge - NotesWide - 4, wide = Math.Max(0, Math.Min(NoticeWidest, to - from));
        int left = Math.Clamp((gridW - wide) / 2, from, Math.Max(from, to - wide));
        Notices = At(left, Edge, wide, rowTop - Gap - Line - Gap - Edge);
    }

    /// <summary>How far down notices may reach, in window pixels, with these open: above any window in their way.</summary>
    public double NoticeBottom(Open open)
    {
        double bottom = Notices.Bottom;
        if (open.HasFlag(Open.Bag)) bottom = Math.Min(bottom, BagPanel.Y - Gap * Scale);
        if (open.HasFlag(Open.Chat) && ChatLog.X < Notices.Right && Notices.X < ChatLog.Right) bottom = Math.Min(bottom, ChatLog.Y - Gap * Scale);
        if (open.HasFlag(Open.Crafting) && CraftingPanel.X < Notices.Right && Notices.X < CraftingPanel.Right) bottom = Math.Min(bottom, CraftingPanel.Y - Gap * Scale);
        return bottom;
    }
}
