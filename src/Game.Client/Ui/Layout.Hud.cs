// The heads-up display (Layout.cs is the hub): what is shown while no window is open. The hearts in the
// top-left corner, and the droplets of Glow under them (decision 0033); the hotbar's ten slots along the foot of the window, centred; a line above the hotbar that
// names what is held; the stones that bind the waking stone while it is awake; a column of notes in the top-right corner (what was taken up, and the like); and the
// band at the top between them where the name of a place comes into is shown (PlaceName.cs), with notices under it
// (that a save could not be read, say).

using Engine;
using Game.Sim;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>
    /// How many hearts and droplets there are in a row; how many hearts one row may hold with those beyond ten, which go on to its right (decision 0138), and how many there may be in all, in two rows (0205); one's cell and the gap between two; the notes column's
    /// width, a note's line, how many notes show, and the notice band's widest: in art pixels.
    /// </summary>
    public const int VitalsCount = 10, HeartsInRow = 12, HeartsMost = 2 * HeartsInRow, CellWide = 9, CellHigh = 8, CellGap = 1, NotesWide = 84, NoteLine = 12, NotesShown = 5, NoticeWidest = 240;

    /// <summary>The width of a row of hearts or droplets, and of both rows with the gap between them, in art pixels.</summary>
    public const int VitalsWide = VitalsCount * CellWide + (VitalsCount - 1) * CellGap, VitalsHigh = 2 * CellHigh + Gap;

    /// <summary>The width of the hotbar's row of slots, in art pixels.</summary>
    public const int RowWide = Bag.Columns * SlotSize + (Bag.Columns - 1) * Gap;

    /// <summary>The row of hearts, top left: each a share of the most health.</summary>
    public Rect Hearts { get; private set; }

    /// <summary>How many hearts are shown, which the interface says each frame: more than one row holds go in a second under it, and all that is under the hearts moves down.</summary>
    public int HeartsShown { get; set; } = VitalsCount;

    /// <summary>
    /// How many of them lie side by side at the most, hearts and droplets alike: a whole row of twelve; and beside a chest's window, where there is no room for one, fives (Layout.Chest.cs): that window stands in the middle, and they give way
    /// to it (decision 0255).
    /// </summary>
    public int InARow { get; private set; } = HeartsInRow;

    // How high so many of them are in rows, and how far what is under the hearts has moved down for them, in window pixels.
    double RowsHigh(int many) => ((many + InARow - 1) / InARow * (CellHigh + CellGap) - CellGap) * Scale;
    double Lower => RowsHigh(HeartsShown) - CellHigh * Scale;
    double LowerStill => Lower + RowsHigh(VitalsCount) - CellHigh * Scale;

    // How broad so many of them are, or the fullest of their rows.
    double RowsWide(int many) => (Math.Min(many, InARow) * (CellWide + CellGap) - CellGap) * Scale;

    /// <summary>The place of a heart: in the first row, or from the thirteenth on in the second.</summary>
    public Rect HeartCell(int i) => InRows(Hearts, i);

    /// <summary>The place of a droplet of Glow.</summary>
    public Rect DropletCell(int i) => InRows(Droplets, i);

    Rect InRows(Rect first, int i) => Cell(first with { Y = first.Y + i / InARow * (CellHigh + CellGap) * Scale }, i % InARow);

    /// <summary>All the hearts, in as many rows as they take.</summary>
    public Rect AllHearts => new(Hearts.X, Hearts.Y, RowsWide(HeartsShown), RowsHigh(HeartsShown));

    /// <summary>The droplets of Glow, under the hearts: one row of them but where they give way.</summary>
    public Rect Droplets => new(droplets.X, droplets.Y + Lower, RowsWide(VitalsCount), RowsHigh(VitalsCount));
    Rect droplets;

    /// <summary>In art pixels: how broad and high the panel of whoever walks with the player is (decision 0148), and how broad and high their face in it.</summary>
    public const int FriendWide = 100, FriendHigh = 26, FriendSide = 24;

    /// <summary>That panel, under the droplets; their face in it; and whether it is shown now, which the interface says each frame.</summary>
    public Rect Friend => friend with { Y = friend.Y + LowerStill };
    public Rect FriendFace => friendFace with { Y = friendFace.Y + LowerStill };
    Rect friend, friendFace;
    public bool FriendShown { get; set; }

    /// <summary>The top-left corner of the window, as far as something is shown in it: the hearts, as many as there may be, the droplets, and the panel under them while there is one.</summary>
    public Rect Corner => new(0, 0, Hearts.X + HeartsInRow * (CellWide + CellGap) * Scale, FriendShown ? Friend.Y + Friend.H : Droplets.Y + Droplets.H);

    /// <summary>The place of one heart or droplet in its row, from its row and its number.</summary>
    public Rect Cell(Rect row, int i) => new(row.X + i * (CellWide + CellGap) * Scale, row.Y, CellWide * Scale, CellHigh * Scale);

    /// <summary>The hotbar's row, gaps and all: a click on it is the interface's.</summary>
    public Rect Hotbar { get; private set; }

    /// <summary>In art pixels: how high the bar of a great foe is with its name, and how broad at the most (BossView.cs, decision 0253).</summary>
    public const int BossHigh = 23, BossWide = 176;

    /// <summary>How many great foes' bars are shown at the head of the window: said by the interface. Notices, and the name of a place, are under them.</summary>
    public int BossesShown { get; set; }

    /// <summary>Where the bar of one of them is, in the middle of the head of the window, one under the other.</summary>
    public Rect BossBar(int i)
    {
        Rect band = Band;
        double wide = Math.Min(BossWide * Scale, band.W);
        return new Rect(Math.Floor((band.CenterX - wide / 2) / Scale) * Scale, band.Y + i * (BossHigh + Gap) * Scale, wide, BossHigh * Scale);
    }

    /// <summary>Where the name of what is held is shown, just above the hotbar.</summary>
    public Rect HeldLine { get; private set; }

    /// <summary>Where the card of what was just given may be (GiftCardView.cs): over the name of what is held, in the middle, its foot on this place's.</summary>
    public Rect GiftCard { get; private set; }

    /// <summary>How broad such a card may be, and how high, in art pixels: two lines under its name.</summary>
    public const int GiftWidest = 230, GiftHigh = 3 * Line + 10;

    /// <summary>The notes column, top right: a line for each note, the newest at the top.</summary>
    public Rect Notes
    {
        get
        {
            // Under what was promised, where that is shown (Layout.Board.cs), and no further down than the line over the hotbar.
            double down = PromisesShown * (PromiseHigh + 2) * Scale;
            return down == 0 ? notes : new Rect(notes.X, notes.Y + down, notes.W, Math.Max(0, Math.Min(notes.H, HeldLine.Y - Gap * Scale - notes.Y - down)));
        }
    }
    Rect notes;

    /// <summary>Where notices may be, top centre, clear of the health bar and the notes, and of what was promised; how far down they may reach depends on what is open (NoticeBottom).</summary>
    public Rect Notices
    {
        get
        {
            Rect band = Band;
            double down = Math.Min(band.H, BossesShown * (BossHigh + Gap) * Scale);
            return new Rect(band.X, band.Y + down, band.W, band.H - down);
        }
    }

    // The band at the head of the window for all of that: the bars of great foes first, and notices under them.
    Rect Band
    {
        get
        {
            if (PromisesShown == 0 || ForWide == Open.Chest) return notices;
            double from = Hearts.Right + 4 * Scale, to = Math.Min(notices.Right, Promises[0].X - 4 * Scale), wide = Math.Max(0, Math.Min(notices.W, to - from));
            return new Rect(Math.Clamp(Math.Floor((Width - wide) / 2 / Scale) * Scale, from, Math.Max(from, to - wide)), notices.Y, wide, notices.H);
        }
    }
    Rect notices;

    /// <summary>Where the name of the biome the player comes into is shown: the top of the notices' band, two lines high (decision 0060).</summary>
    public Rect PlaceName => new(Notices.X, Notices.Y, Notices.W, 2 * Line * Scale);

    // The hotbar row's left and top, in art pixels: the bag's columns stand over it.
    int rowLeft, rowTop;

    void PlaceHud()
    {
        Hearts = At(Edge, Edge, VitalsWide, CellHigh);
        droplets = At(Edge, Edge + CellHigh + Gap, VitalsWide, CellHigh);
        rowLeft = (gridW - RowWide) / 2;
        rowTop = gridH - Foot - SlotSize;
        Hotbar = At(rowLeft, rowTop, RowWide, SlotSize);
        HeldLine = At(rowLeft, rowTop - Gap - Line, RowWide, Line);
        int gift = Math.Min(GiftWidest, gridW - 2 * Edge);
        GiftCard = At((gridW - gift) / 2, rowTop - Gap - Line - Gap - GiftHigh, gift, GiftHigh);
        friend = At(Edge, Edge + VitalsHigh + 4, FriendWide, FriendHigh);
        friendFace = At(Edge + 1, Edge + VitalsHigh + 5, FriendSide, FriendSide);
        notes = At(gridW - Edge - NotesWide, Edge, NotesWide, NoteLine * NotesShown);
        // Between the health bar and the notes, as near the middle of the window as it will go.
        int from = Edge + VitalsWide + Math.Min(MoreHearts, HeartsInRow - VitalsCount) * (CellWide + CellGap) + 4, to = gridW - Edge - NotesWide - 4, wide = Math.Max(0, Math.Min(NoticeWidest, to - from));
        int left = Math.Clamp((gridW - wide) / 2, from, Math.Max(from, to - wide));
        notices = At(left, Edge, wide, rowTop - Gap - Line - Gap - Edge);
    }

    /// <summary>How far down notices may reach, in window pixels, with these open: above any window in their way.</summary>
    public double NoticeBottom(Open open)
    {
        double bottom = Notices.Bottom;
        if ((open & Open.Bag) != 0) bottom = Math.Min(bottom, BagPanel.Y - Gap * Scale);
        if ((open & Open.Chat) != 0 && ChatLog.X < Notices.Right && Notices.X < ChatLog.Right) bottom = Math.Min(bottom, ChatLog.Y - Gap * Scale);
        if ((open & Open.Bag) != 0 && (open & Open.Chest) == 0)
        {
            if (RecipesPanel.X < Notices.Right && Notices.X < RecipesPanel.Right) bottom = Math.Min(bottom, RecipesPanel.Y - Gap * Scale);
            if (PagePanel.X < Notices.Right && Notices.X < PagePanel.Right) bottom = Math.Min(bottom, PagePanel.Y - Gap * Scale);
        }
        return bottom;
    }
}
