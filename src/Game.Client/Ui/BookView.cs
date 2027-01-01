// Draws what lies with the map (decision 0156): the tabs along the sheet's top, the page of what people have asked for, and the page of the fish. All of it is written in ink on the same paper (MapSheet.Bare); a fish nobody has caught yet is a shape in ink, with a word of where to look. Interface.Book.cs works it, Layout.Map.cs places it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed partial class BookView(ArtLibrary art)
{
    static readonly IReadOnlyList<string> titles = ["Map", "Asked for", "Fish", "Flowers", "Insects"];
    static readonly Rgba veil = Palette.Ink.WithAlpha(172), shade = Palette.Ink.WithAlpha(90), chosen = MapInks.PaperDark, good = Rgba.Hex("#4f8a34");

    const string Hint = "M: the map     J: what was asked for     E: show at the corner, or not     Tab: turn over", FishHint = "M: the map     J: what was asked for     Tab: turn over",
        PadHint = "Shoulders: turn over     A: show at the corner, or not     B: put it away";

    PixelCanvas paper = new(1, 1);

    // What is written of a line whose turn has not come, and what of a fish, made once: how long the longest was.
    readonly Dictionary<int, string> lengths = [];

    /// <summary>The tabs: those behind first, before the sheet is drawn over their feet, and then the one that is open.</summary>
    public void Tabs(IPainter painter, Lettering lettering, Layout layout, BookPage page, (int X, int Y)? pointer, bool before, bool flowers, bool netted)
    {
        int s = layout.Scale;
        if (before) painter.FillRect(0, 0, layout.Width, layout.Height, veil);
        int slot = 0;
        for (int k = 0; k < layout.BookTabs.Length; k++)
        {
            // (Side by side, with no gap for a page there is not: Interface.Slot says the same.)
            bool open = k == (int)page;
            if (k == (int)BookPage.Flowers && !flowers || k == (int)BookPage.Netted && !netted) continue;
            Rect at = layout.BookTabs[slot++];
            if (open == before) continue;
            bool over = pointer is var (mx, my) && at.Contains(mx, my);
            Rgba face = open ? MapInks.Paper : over ? MapInks.PaperDark : MapInks.PaperStain;
            painter.FillRect(at.X + s, at.Y, at.W - 2 * s, s, MapInks.PaperEdge);
            painter.FillRect(at.X, at.Y + s, at.W, at.H + (open ? 2 : 0) * s, MapInks.PaperEdge);
            painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H + (open ? 3 : 0) * s, face);
            Ink(painter, lettering, titles[k], Snap(at.CenterX - lettering.Measure(titles[k], s) / 2, s), at.Bottom - 2 * s, s, open ? MapInks.Ink : MapInks.InkLight);
        }
    }

    public void Draw(IPainter painter, Lettering lettering, Layout layout, GameSession session, BookPage page, int looked, int leaf, (int X, int Y)? pointer, double clock)
    {
        int s = layout.Scale;
        if (paper.Width != layout.MapWide || paper.Height != layout.MapHigh) MapSheet.Bare(paper = new PixelCanvas(layout.MapWide, layout.MapHigh));
        Rect sheet = layout.Map;
        painter.FillRect(sheet.X + 4 * s, sheet.Y + 5 * s, sheet.W - 5 * s, sheet.H - 4 * s, shade);
        painter.DrawImage(paper, sheet.X, sheet.Y, paper.Width * s, paper.Height * s);
        if (page == BookPage.Errands) Errands(painter, lettering, layout, session, looked, pointer, clock);
        else if (page == BookPage.Flowers) FlowerPages(painter, lettering, layout, session, looked);
        else if (page == BookPage.Netted) NettedPage(painter, lettering, layout, session, looked, leaf, pointer);
        else Fish(painter, lettering, layout, session, looked);
        string hint = pointer == null ? PadHint : page == BookPage.Errands ? Hint : FishHint;
        if (lettering.Measure(hint, s) < layout.Width - 4 * s) lettering.Write(painter, hint, Snap((layout.Width - lettering.Measure(hint, s)) / 2, s), layout.MapHint.Y + (Layout.Line - 1) * s, s, InterfaceArt.Dim);
    }

    // ---- What people have asked for ----

    void Errands(IPainter painter, Lettering lettering, Layout layout, GameSession session, int looked, (int X, int Y)? pointer, double clock)
    {
        int s = layout.Scale;
        IReadOnlyList<ErrandState> lines = session.Errands.Lines;
        for (int k = 0; k < lines.Count && k < layout.ErrandRows.Length; k++)
        {
            ErrandState line = lines[k];
            Rect at = layout.ErrandRows[k];
            bool known = line.Step > 0 || line.Taken, open = session.Errands.Open(line);
            if (k == looked) painter.FillRect(at.X - 2 * s, at.Y, at.W + 4 * s, at.H, chosen);
            painter.FillRect(at.X, at.Bottom, at.W, s, MapInks.InkFaint);
            // Whoever it is, down to their belt; somebody one does not know of yet is only a shape.
            FolkPictures.Look look = art.Folk.Of(line.Line.Who).Of(SpotWay.South, FolkAct.Stand);
            int high = Math.Min((int)(at.H / s) - 1, look.Colour.Height), wide = Math.Min(26, look.Colour.Width), cut = (look.Colour.Width - wide) / 2;
            PixelCanvas figure = known || open ? look.Colour : Shape(line.Line.Who, look.Colour);
            painter.DrawImage(figure, cut, 0, wide, high, at.X + (13 - wide / 2) * s, at.Bottom - high * s, wide * s, high * s);
            double x = at.X + 30 * s;
            Ink(painter, lettering, known ? line.Line.Title : open ? Folks.Of(line.Line.Who).Name : "…", x, at.Y + 11 * s, s, known || open ? MapInks.Ink : MapInks.InkFaint);
            if (!known)
            {
                if (open) Ink(painter, lettering, "has something to ask", x, at.Y + 22 * s, s, MapInks.InkLight);
                continue;
            }
            // How far it has come: a ring to each of its errands, filled when it is done.
            int all = line.Line.Errands.Length, across = all > 12 ? 10 : 12;
            for (int n = 0; n < all; n++) Ring(painter, x + 8 * (n % across) * s, at.Y + (all > 12 ? 15 + 7 * (n / across) : 17) * s, n < line.Step ? 2 : n == line.Step && line.Taken ? 1 : 0, s);
        }
        if (looked >= 0 && looked < lines.Count) Detail(painter, lettering, layout, session, lines[looked], pointer, s);
    }

    void Detail(IPainter painter, Lettering lettering, Layout layout, GameSession session, ErrandState line, (int X, int Y)? pointer, int s)
    {
        Rect at = layout.ErrandDetail;
        bool known = line.Step > 0 || line.Taken, open = session.Errands.Open(line);
        double y = at.Y + 9 * s;
        if (!known)
        {
            Ink(painter, lettering, open ? Folks.Of(line.Line.Who).Name : "Somebody, some day", at.X, y, s, MapInks.Ink);
            Wrapped(painter, lettering, open ? "They have something on their mind. They are at the Sleepy Mole from the late morning on." : "There will be more to do for whoever has done something.", at, ref y, s, MapInks.InkLight);
            return;
        }
        Ink(painter, lettering, line.Line.Title, at.X, y, s, MapInks.Ink);
        painter.FillRect(at.X, y + 2 * s, lettering.Measure(line.Line.Title, s) + 3 * s, s, MapInks.InkFaint);
        y += 5 * s;
        var inner = new Rect(at.X + 11 * s, at.Y, at.W - 11 * s, at.H);
        // As much of what is done as there is room for over what is under way: the last of it.
        double room = at.H - (line.Taken ? 74 : 26) * s;
        int from = line.Step;
        while (from > 0 && (room -= (lettering.Wrap(line.Line.Errands[from - 1].Written, inner.W, s).Count * Layout.Line + 2) * s) > (from > 1 ? Layout.Line * s : 0)) from--;
        if (from > 0) Ink(painter, lettering, "…", inner.X, y += Layout.Line * s, s, MapInks.InkFaint);
        for (int n = from; n < line.Step; n++)
        {
            TalkView.Icon(painter, art, TalkIcon.Tick, at.X, y + 1 * s, s);
            Wrapped(painter, lettering, line.Line.Errands[n].Written, inner, ref y, s, MapInks.InkLight);
            y += 2 * s;
        }
        if (line.Now is not { } now)
        {
            y += Layout.Line * s;
            Ink(painter, lettering, "That was all of it.", at.X, y, s, MapInks.InkLight);
            return;
        }
        if (!line.Taken)
        {
            y += (Layout.Line + 2) * s;
            Ink(painter, lettering, Folks.Of(line.Line.Who).Name, at.X, y, s, MapInks.Ink);
            Ink(painter, lettering, "has something more to ask", at.X + lettering.Measure(Folks.Of(line.Line.Who).Name, s) + 3 * s, y, s, MapInks.Ink);
            return;
        }
        Ring(painter, at.X + 1 * s, y + 3 * s, 1, s);
        y += Layout.Line * s;
        Ink(painter, lettering, now.Title, inner.X, y, s, MapInks.Red);
        if (now.Count > 1 || session.Errands.Ready(line))
        {
            double x = inner.X + lettering.Measure(now.Title, s) + 6 * s;
            foreach (string word in (ReadOnlySpan<string>)[Figures.Of(Math.Min(now.Count, session.Errands.Has(line))), "of", Figures.Of(now.Count)])
            {
                Ink(painter, lettering, word, x, y, s, session.Errands.Ready(line) ? good : MapInks.InkLight);
                x += lettering.Measure(word, s) + 3 * s;
            }
        }
        Wrapped(painter, lettering, now.Reminds, inner, ref y, s, MapInks.Ink);
        if (session.Errands.Ready(line))
        {
            y += Layout.Line * s;
            Ink(painter, lettering, "Now back to", inner.X, y, s, good);
            Ink(painter, lettering, Folks.Of(line.Taker).Name, inner.X + lettering.Measure("Now back to", s) + 3 * s, y, s, good);
        }
        // Whether it is shown at the corner of the screen.
        Rect button = layout.ErrandShows;
        bool over = pointer is var (mx, my) && button.Contains(mx, my);
        painter.FillRect(button.X, button.Y + s, 9 * s, 9 * s, MapInks.InkLight);
        painter.FillRect(button.X + s, button.Y + 2 * s, 7 * s, 7 * s, over ? MapInks.Paper : MapInks.PaperDark);
        if (line.Shown) TalkView.Icon(painter, art, TalkIcon.Tick, button.X + s, button.Y + s, s);
        Ink(painter, lettering, "Show it at the corner", button.X + 13 * s, button.Bottom - 2 * s, s, over ? MapInks.Ink : MapInks.InkLight);
    }

    string LengthOf(int cm) => lengths.TryGetValue(cm, out string? made) ? made : lengths[cm] = $"{cm} cm";

    // ---- Small things ----

    // A shape in one ink, of somebody one does not know of yet.
    PixelCanvas Shape(Folk who, PixelCanvas of)
    {
        if (shapes.TryGetValue(who, out PixelCanvas? shape)) return shape;
        return shapes[who] = ShapeOf(of, MapInks.InkFaint);
    }
    readonly Dictionary<Folk, PixelCanvas> shapes = [];

    // A small ring: empty, begun, or done.
    static void Ring(IPainter painter, double x, double y, int filled, int s)
    {
        Rgba ink = filled == 0 ? MapInks.InkFaint : filled == 1 ? MapInks.Red : good;
        painter.FillRect(x + s, y, 4 * s, s, ink);
        painter.FillRect(x + s, y + 5 * s, 4 * s, s, ink);
        painter.FillRect(x, y + s, s, 4 * s, ink);
        painter.FillRect(x + 5 * s, y + s, s, 4 * s, ink);
        if (filled == 2) painter.FillRect(x + s, y + s, 4 * s, 4 * s, ink);
        else if (filled == 1) painter.FillRect(x + 2 * s, y + 2 * s, 2 * s, 2 * s, ink);
    }

    static void Wrapped(IPainter painter, Lettering lettering, string says, Rect at, ref double y, int s, Rgba ink)
    {
        IReadOnlyList<(string Text, double Width)> lines = lettering.Wrap(says, at.W, s);
        for (int k = 0; k < lines.Count; k++) Ink(painter, lettering, lines[k].Text, at.X, y += Layout.Line * s, s, ink);
    }

    static double Snap(double v, int s) => Math.Round(v / s) * s;
    static void Ink(IPainter painter, Lettering lettering, string text, double x, double baseline, int s, Rgba colour) => lettering.Write(painter, text, x, baseline, s, colour, ringed: false);
}
