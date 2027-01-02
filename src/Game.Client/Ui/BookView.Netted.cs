// The page of what has been caught with a net (BookView.cs is the hub; decision 0270), in Linnea's order: a cell to each, forty to a sheet, a shape alone for one that nobody has caught yet, and a stroke under each that she has drawn. To the right the one that is looked at, twice as large, with where it is to be found
// while it is not caught, and what she has written about it once it is.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed partial class BookView
{
    static readonly Rgba meadow = Rgba.Hex("#c8d29a"), meadowLow = Rgba.Hex("#b2c082"), blade = Rgba.Hex("#dbe2b4"), inked = Rgba.Hex("#8a5a2c"), gilt = Rgba.Hex("#c8901c");
    /// <summary>How many there are to a sheet.</summary>
    public const int ToASheet = 40;

    readonly PixelCanvas?[] nettedShapes = new PixelCanvas?[Game.Content.Netted.Count];

    PixelCanvas Shape(int page) => nettedShapes[page] ??= ShapeOf(art.Item((ushort)(Items.FirstNetted + page)), MapInks.PaperStain);

    void NettedPage(IPainter painter, Lettering lettering, Layout layout, GameSession session, int looked, int sheet, (int X, int Y)? pointer)
    {
        int s = layout.Scale;
        ReadOnlySpan<NettedKind> all = Game.Content.Netted.All;
        int first = sheet * ToASheet, end = Math.Min(all.Length, first + ToASheet);
        for (int k = first; k < end; k++)
        {
            Rect at = layout.FishCells[k - first];
            bool caught = session.Nets.Caught(k) > 0;
            if (k == looked) Chosen(painter, at, s);
            PixelCanvas picture = caught ? art.Item((ushort)(Items.FirstNetted + k)) : Shape(k);
            painter.DrawImage(picture, Snap(at.CenterX, s) - picture.Width / 2 * s, Snap(at.Y + (at.H - 5 * s) / 2, s) - picture.Height / 2 * s, picture.Width * s, picture.Height * s);
            if (session.Nets.Drawn(k)) painter.FillRect(Snap(at.CenterX, s) - 5 * s, at.Bottom - 4 * s, 10 * s, s, all[k].Golden ? gilt : inked);
        }
        Rect foot = layout.TackleCells[0], side = layout.FishDetail;
        double x = layout.FishCells[0].X + 2 * s;
        foreach (string word in (ReadOnlySpan<string>)["Linnea has drawn", Figures.Of(session.Nets.Pages), "of", Figures.Of(Game.Content.Netted.Plain)])
        {
            Ink(painter, lettering, word, x, foot.Y + 13 * s, s, MapInks.InkLight);
            x += lettering.Measure(word, s) + 3 * s;
        }
        // To the sheet before, and to the next.
        if (all.Length > ToASheet)
        {
            Arrow(painter, layout.SheetBack, -1, s, sheet > 0, pointer);
            Arrow(painter, layout.SheetOn, 1, s, end < all.Length, pointer);
            string which = Figures.Of(sheet + 1);
            Ink(painter, lettering, which, (layout.SheetBack.Right + layout.SheetOn.X - lettering.Measure(which, s)) / 2, foot.Y + 13 * s, s, MapInks.InkLight);
        }
        painter.FillRect(side.X - 7 * s, side.Y + 2 * s, s, side.H - 4 * s, MapInks.PaperStain);
        if (looked >= 0 && looked < all.Length) OneNetted(painter, lettering, side, session, looked, s);
        else
        {
            double y = side.Y + 9 * s;
            x = side.X;
            foreach (string word in (ReadOnlySpan<string>)[Figures.Of(session.Nets.Kinds), "of", Figures.Of(all.Length), "caught"])
            {
                Ink(painter, lettering, word, x, y, s, MapInks.Ink);
                x += lettering.Measure(word, s) + 3 * s;
            }
            y += 4 * s;
            Wrapped(painter, lettering, "Linnea at the tavern draws each new one in her book, pays for the page, and gives it back.", side, ref y, s, MapInks.InkLight);
        }
    }

    // An arrow to one side: pale where there is no more that way.
    static void Arrow(IPainter painter, Rect at, int way, int s, bool on, (int X, int Y)? pointer)
    {
        Rgba ink = !on ? MapInks.PaperStain : pointer is { } p && at.Contains(p.X, p.Y) ? inked : MapInks.InkLight;
        double x = Snap(at.CenterX, s), y = Snap(at.Y + at.H / 2, s);
        for (int k = 0; k < 5; k++) painter.FillRect(x + way * (2 - k) * s, y - k * s, s, (2 * k + 1) * s, ink);
    }

    void OneNetted(IPainter painter, Lettering lettering, Rect side, GameSession session, int page, int s)
    {
        NettedKind kind = Game.Content.Netted.All[page];
        int count = session.Nets.Caught(page);
        const int high = 50;
        painter.FillRect(side.X, side.Y, side.W, high * s, kind.Golden ? gilt : MapInks.InkLight);
        painter.FillRect(side.X + s, side.Y + s, side.W - 2 * s, (high - 2) * s, meadow);
        painter.FillRect(side.X + s, side.Y + (high - 15) * s, side.W - 2 * s, 14 * s, meadowLow);
        for (int k = 0; k < 11; k++) painter.FillRect(side.X + (5 + k * 37 % Math.Max(1, (int)(side.W / s) - 10)) * s, side.Y + (high - 14 + k * 5 % 11) * s, s, (2 + k % 2) * s, blade);
        PixelCanvas picture = count > 0 ? art.Item((ushort)(Items.FirstNetted + page)) : Shape(page);
        int large = 2 * s;
        painter.DrawImage(picture, Snap(side.CenterX, s) - picture.Width / 2 * large, side.Y + (high - 11) * s - picture.Height * large, picture.Width * large, picture.Height * large);
        double y = side.Y + (high + 11) * s;
        Ink(painter, lettering, count > 0 ? kind.Title : "Not caught yet", side.X, y, s, MapInks.Ink);
        if (count > 0)
        {
            y += Layout.Line * s;
            double x = side.X;
            foreach (string word in (ReadOnlySpan<string>)[Figures.Of(count), "caught"])
            {
                Ink(painter, lettering, word, x, y, s, MapInks.InkLight);
                x += lettering.Measure(word, s) + 3 * s;
            }
        }
        y += 3 * s;
        Wrapped(painter, lettering, count == 0 ? kind.Hint : session.Nets.Drawn(page) ? kind.Says : "Not in Linnea's book yet.", side, ref y, s, count == 0 ? MapInks.InkLight : MapInks.Ink);
    }
}
