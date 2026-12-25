// Draws the tavern's notice board as one stands before it (Layout.Board.cs places it, Interface.Board.cs works it; decision 0147), as the owner saw it on 24 December 2026: under its red roof the notes that are pinned to it, each a little askew, with what is asked for and what is paid, and the one that is looked at held up large,
// with whoever wrote it, what they say, what they give, how it stands and a button that promises it. What is written on paper is brown ink with no ring round it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;
using Game.Worlds;

namespace Game.Ui;

public static class BoardView
{
    static readonly Rgba good = Rgba.Hex("#4f8a34"), not = Rgba.Hex("#a8402e"), stage = Rgba.Hex("#5a3a34"), warm = new(255, 150, 90, 20);

    // Who they are, as they sign.
    static readonly IReadOnlyList<string> signs = [.. Enum.GetValues<Folk>().Select(static who => Folks.Of(who).Name + ", " + Folks.Of(who).Does)];

    /// <summary>The eight ways a place may lie, from the north on clockwise.</summary>
    public static readonly IReadOnlyList<string> Ways = ["north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west"];

    /// <summary>`chosen` is the place of the note held up, −1 for none; `lit` whether its button is.</summary>
    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, GameSession session, int chosen, Spot hover, bool lit, double clock)
    {
        BoardPictures board = art.Board;
        IReadOnlyList<TavernNote> notes = session.Tavern.Notes;
        int s = layout.Scale;
        painter.DrawImage(board.Board, layout.BoardPanel.X, layout.BoardPanel.Y, board.Board.Width * s, board.Board.Height * s);
        TavernNote? held = null;
        for (int k = 0; k < notes.Count; k++)
        {
            TavernNote note = notes[k];
            if (note.Place == chosen) held = note;
            Pinned(painter, lettering, art, layout, session, note, note.Place == chosen, hover == Spot.Note(note.Place), s);
        }
        Sheet(painter, board.Large, board.LargeShade, layout.NoteLarge, 2, s);
        if (held != null) Large(painter, lettering, art, layout, session, held, lit, clock, s);
        else
        {
            IReadOnlyList<(string Text, double Width)> lines = lettering.Wrap(TavernWishes.Nothing, layout.NoteWords.W, s);
            for (int k = 0; k < lines.Count; k++) Ink(painter, lettering, lines[k].Text, layout.NoteWords.X, layout.NoteWords.Y + ((k + 1) * Layout.Line - 1) * s, s, BoardSketches.Ink);
        }
    }

    // A sheet of paper and its shade on the boards behind it, so many art pixels off.
    static void Sheet(IPainter painter, PixelCanvas sheet, PixelCanvas shade, Rect at, int off, int s)
    {
        double x = at.X - BoardDrawings.Round * s, y = at.Y - BoardDrawings.Round * s;
        painter.Alpha = 0.42;
        painter.DrawImage(shade, x + off * s, y + off * s, shade.Width * s, shade.Height * s);
        painter.Alpha = 1;
        painter.DrawImage(sheet, x, y, sheet.Width * s, sheet.Height * s);
    }

    static void Pinned(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, GameSession session, TavernNote note, bool chosen, bool over, int s)
    {
        BoardPictures board = art.Board;
        Rect at = layout.NotePapers[note.Place];
        // The one that is looked at comes off the board a little.
        int lifts = chosen ? 2 : over ? 1 : 0;
        at = at.Offset(-lifts * s, -lifts * s);
        Sheet(painter, board.Sheets[note.Place], board.Shades[note.Place], at, 2 + lifts, s);
        double middle = Math.Floor(at.W / 2 / s) * s + at.X;
        bool sketched = note.Wish.Sketch != TavernSketch.None;
        int written = 3, from = 28;
        if (sketched)
        {
            PixelCanvas sketch = board.Sketch(note.Wish.Sketch);
            painter.DrawImage(sketch, middle - sketch.Width * s, at.Y + 8 * s, sketch.Width * 2 * s, sketch.Height * 2 * s);
            (written, from) = (1, 31);
        }
        else if (note.Wish.Kind == TavernWishKind.Slay)
        {
            PixelCanvas beast = art.Creature(Creatures.Named(note.Wish.What)!.Id, Facing.Front).Colour;
            painter.DrawImage(beast, middle - Math.Floor(beast.Width / 2.0) * s, at.Y + (27 - beast.Height) * s, beast.Width * s, beast.Height * s);
            (written, from) = (2, 30);
        }
        else SlotView.Icon(painter, art, layout, Items.Named(note.Wish.What)!.Id, new Rect(middle - 10 * s, at.Y + 5 * s, 20 * s, 20 * s));
        Scribble(painter, at.X + 7 * s, at.Y + from * s, (int)(at.W / s) - 14, written, note.Place, s);
        string coins = Figures.Of(note.Coins);
        double wide = 7 * s + lettering.Measure(coins, s), x = Math.Round((middle - wide / 2) / s) * s, foot = at.Bottom - 5 * s;
        painter.DrawImage(art.Talk(TalkIcon.SmallCoin), x, foot - 6 * s, 5 * s, 5 * s);
        Ink(painter, lettering, coins, x + 7 * s, foot, s, BoardSketches.Ink);
        if (note.Taken) TalkView.Icon(painter, art, TalkIcon.Tick, at.Right - 13 * s, at.Bottom - 13 * s, s);
    }

    // Writing too small to read: the same strokes each time it is drawn.
    static void Scribble(IPainter painter, double x, double y, int wide, int lines, int seed, int s)
    {
        for (int n = 0; n < lines; n++)
            for (int at = 0, end = n == lines - 1 ? wide - (seed * 5 + n * 7) % (wide / 3 + 1) : wide; at < end;)
            {
                int stroke = 2 + (at * 7 + n * 5 + seed) % 5;
                painter.FillRect(x + at * s, y + 3 * n * s, Math.Min(stroke, end - at) * s, s, BoardSketches.Faint);
                at += stroke + 1;
            }
    }

    static void Large(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, GameSession session, TavernNote note, bool lit, double clock, int s)
    {
        Tavern tavern = session.Tavern;
        TavernWish wish = note.Wish;
        Rect face = layout.NoteFace;
        TalkView.Stage(painter, face, s, stage, warm);
        TalkView.Portrait(painter, art, new Rect(face.X, face.Y, 70 * s, face.H), wish.Who, clock % 3.9 < 0.13 ? FaceMood.Shut : FaceMood.Plain, s, lean: 7);
        // What is asked for, beside them, as large as there is room for: of a place, the way to it.
        double middle = face.X + 88 * s, line = face.Y + 32 * s;
        switch (wish.Kind)
        {
            case TavernWishKind.Bring:
                PixelCanvas big = art.Large(Items.Named(wish.What)!.Id, out int times);
                Middle(big, times);
                break;
            case TavernWishKind.Slay:
                PixelCanvas beast = art.Creature(Creatures.Named(wish.What)!.Id, Facing.Front).Colour;
                Middle(beast, beast.Width * 2 > 48 ? 1 : 2);
                break;
            default:
                Middle(art.Compass(Way16(session, note.At)), 2);
                break;
        }

        Ink(painter, lettering, Titles.Of(note), layout.NoteTitle.X, layout.NoteTitle.Bottom - 2 * s, s, BoardSketches.Ink);
        painter.FillRect(layout.NoteTitle.X - s, layout.NoteTitle.Bottom + s, lettering.Measure(Titles.Of(note), s) + 4 * s, s, BoardSketches.Faint);
        IReadOnlyList<(string Text, double Width)> lines = lettering.Wrap(wish.Words, layout.NoteWords.W, s);
        for (int k = 0; k < lines.Count; k++) Ink(painter, lettering, lines[k].Text, layout.NoteWords.X, layout.NoteWords.Y + ((k + 1) * Layout.Line - 1) * s, s, BoardSketches.Ink);
        string signed = signs[(int)wish.Who];
        Ink(painter, lettering, signed, layout.NoteFrom.Right - lettering.Measure(signed, s), layout.NoteFrom.Bottom - 2 * s, s, BoardSketches.Faint);

        // What they give.
        Rect pays = layout.NotePays;
        double foot = pays.Bottom - 5 * s, x = pays.X;
        painter.DrawImage(art.Talk(TalkIcon.SmallCoin), x, foot - 6 * s, 5 * s, 5 * s);
        x = Row(painter, lettering, x + 7 * s, foot, s, BoardSketches.Ink, Figures.Of(note.Coins));
        if (wish.Gift.Length > 0)
        {
            x = Row(painter, lettering, x, foot, s, BoardSketches.Faint, "and");
            SlotView.Icon(painter, art, layout, Items.Named(wish.Gift)!.Id, new Rect(x - 2 * s, pays.Y - 3 * s, 20 * s, 20 * s));
            if (wish.Gifts > 1) Ink(painter, lettering, Figures.Of(wish.Gifts), x + 15 * s, foot + 3 * s, s, BoardSketches.Ink);
        }

        bool can = note.Taken || Tavern.Following(tavern.State!) < Tavern.AtOnce;
        Rect button = layout.NoteButton;
        TradeView.Plain(painter, button, s, lit && can);
        string says = note.Taken ? "Never mind" : "I'll do it";
        lettering.Write(painter, says, Math.Round((button.CenterX - lettering.Measure(says, s) / 2) / s) * s, button.Bottom - 4 * s, s, !can ? Palette.Stone[3] : lit ? InterfaceArt.Letters : Palette.Stone[5]);

        double sx = layout.NoteStands.X, sy = layout.NoteStands.Bottom - 2 * s;
        int has = tavern.Has(note);
        if (!can) Row(painter, lettering, sx, sy, s, not, "Three at a time is plenty");
        else if (tavern.Ready(note)) Row(painter, lettering, sx, sy, s, good, wish.Kind == TavernWishKind.Bring ? has > 1 ? "Take them to" : "Take it to" : "Go and tell", Folks.Of(tavern.TakenBy(note)).Name);
        else if (wish.Kind == TavernWishKind.Visit) Row(painter, lettering, sx, sy, s, good, Figures.Of(Steps(session, note.At)), "steps", Ways[(Way16(session, note.At) + 1) / 2 % 8]);
        else if (wish.Kind == TavernWishKind.Slay && !note.Taken) Row(painter, lettering, sx, sy, s, good, TavernWishes.Lives(wish.What));
        else if (note.Taken) Row(painter, lettering, sx, sy, s, good, "You have", Figures.Of(has), "of", Figures.Of(note.Count));
        else if (has >= note.Count) Row(painter, lettering, sx, sy, s, good, note.Count == 1 ? "You have one with you" : "You have them with you");
        else if (has == 0) Row(painter, lettering, sx, sy, s, BoardSketches.Faint, "You have none yet");
        else Row(painter, lettering, sx, sy, s, good, "You have", Figures.Of(has), "already");

        void Middle(PixelCanvas picture, int times)
        {
            double w = picture.Width * times * s, h = picture.Height * times * s;
            painter.DrawImage(picture, Math.Round((middle - w / 2) / s) * s, Math.Round((line - h / 2) / s) * s, w, h);
        }
    }

    static void Ink(IPainter painter, Lettering lettering, string text, double x, double baseline, int s, Rgba colour) => lettering.Write(painter, text, x, baseline, s, colour, ringed: false);

    // Some words one after the other, on paper; and where the next would begin.
    static double Row(IPainter painter, Lettering lettering, double x, double baseline, int s, Rgba colour, params ReadOnlySpan<string> words)
    {
        foreach (string word in words)
        {
            Ink(painter, lettering, word, x, baseline, s, colour);
            x += lettering.Measure(word, s) + 3 * s;
        }
        return x;
    }

    /// <summary>How many steps it is from the player to the middle of a place, a step to a tile; and which of the sixteen ways it lies, 0 north and on clockwise.</summary>
    public static int Steps(GameSession session, (int X, int Y, int Wide, int High) place)
    {
        double dx = place.X + place.Wide / 2.0 - session.Player.Body.X / World.TS, dy = place.Y + place.High / 2.0 - session.Player.Body.Y / World.TS;
        return (int)Math.Round(Math.Sqrt(dx * dx + dy * dy));
    }

    public static int Way16(GameSession session, (int X, int Y, int Wide, int High) place)
    {
        double dx = place.X + place.Wide / 2.0 - session.Player.Body.X / World.TS, dy = place.Y + place.High / 2.0 - session.Player.Body.Y / World.TS;
        return ((int)Math.Round(Math.Atan2(dx, -dy) / Math.Tau * 16) + 16) % 16;
    }

    /// <summary>What stands at the head of a note, made once for each wish and number.</summary>
    static class Titles
    {
        static readonly IReadOnlyDictionary<TavernWish, string[]> made = TavernWishes.All.ToArray().ToDictionary(static w => w, static w => Enumerable.Range(w.Least, w.Most - w.Least + 1).Select(n => TavernWishes.TitleOf(w, n)).ToArray());

        public static string Of(TavernNote note) => made[note.Wish][Math.Clamp(note.Count - note.Wish.Least, 0, note.Wish.Most - note.Wish.Least)];
    }

    public static string TitleOf(TavernNote note) => Titles.Of(note);
}
