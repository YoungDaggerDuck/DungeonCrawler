// The page of the flowers (BookView.cs is the hub; decision 0158): Agnete's green book, eight pages of it, two rows of four. A flower that has been found lies pressed there, its leaves flat and its colours a little gone; one that has not is a shape in faint ink, as Agnete's grandmother drew it, with what she knew of it. Beside them the one
// that is looked at.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed partial class BookView
{
    static readonly Rgba leafEdge = Rgba.Hex("#c9b487"), leaf = Rgba.Hex("#f7eed6"), leafShade = Rgba.Hex("#e6d8b4"), greenInk = Rgba.Hex("#3f6a3a");

    void FlowerPages(IPainter painter, Lettering lettering, Layout layout, GameSession session, int looked)
    {
        int s = layout.Scale, found = 0;
        for (int k = 0; k < layout.FlowerCells.Length; k++)
        {
            FlowerKind kind = Flowers.All[k];
            Rect at = layout.FlowerCells[k];
            bool has = session.Herbal.Has(kind.Is), sought = session.Herbal.Asked(kind.Is).Wide > 0;
            found += has ? 1 : 0;
            Leaf(painter, at, s, k == looked);
            PixelCanvas picture = art.Herbal.Pressed(k, shape: !has);
            painter.DrawImage(picture, Snap(at.CenterX, s) - picture.Width / 2 * s, Snap(at.CenterY - 5 * s, s) - picture.Height / 2 * s, picture.Width * s, picture.Height * s);
            string name = has ? kind.Title : sought ? "wanted" : "…";
            Ink(painter, lettering, name, Snap(at.CenterX - lettering.Measure(name, s) / 2, s), at.Bottom - 4 * s, s, has ? MapInks.Ink : sought ? MapInks.Red : MapInks.InkFaint);
        }
        Rect side = layout.FishDetail;
        painter.FillRect(side.X - 7 * s, side.Y + 2 * s, s, side.H - 4 * s, MapInks.PaperStain);
        double y = side.Y + 9 * s;
        if (looked < 0 || looked >= layout.FlowerCells.Length)
        {
            Ink(painter, lettering, "The green book", side.X, y, s, greenInk);
            y += (Layout.Line + 2) * s;
            double x = side.X;
            foreach (string word in (ReadOnlySpan<string>)[Figures.Of(found), "of", Figures.Of(layout.FlowerCells.Length), "pages are full"])
            {
                Ink(painter, lettering, word, x, y, s, MapInks.Ink);
                x += lettering.Measure(word, s) + 3 * s;
            }
            y += 4 * s;
            Wrapped(painter, lettering, found == layout.FlowerCells.Length ? "Nobody has ever had all eight. Agnete reads in it every evening, and Frode pretends not to listen." : "Agnete's grandmother found out where each of them grows, and never had one. Agnete is at the Sleepy Mole, with Frode and the dice.", side, ref y, s, MapInks.InkLight);
            return;
        }
        FlowerKind one = Flowers.All[looked];
        bool had = session.Herbal.Has(one.Is);
        Ink(painter, lettering, had ? one.Title : "An empty page", side.X, y, s, had ? greenInk : MapInks.Ink);
        painter.FillRect(side.X, y + 2 * s, (had ? lettering.Measure(one.Title, s) : lettering.Measure("An empty page", s)) + 3 * s, s, MapInks.InkFaint);
        y += 5 * s;
        Wrapped(painter, lettering, had ? one.Says : one.Hint, side, ref y, s, had ? MapInks.Ink : MapInks.InkLight);
        if (!had) return;
        y += 4 * s;
        Wrapped(painter, lettering, one.Hint, side, ref y, s, MapInks.InkLight);
    }

    // A page of the book: thicker paper than the map's, with an edge.
    static void Leaf(IPainter painter, Rect at, int s, bool looked)
    {
        painter.FillRect(at.X + 3 * s, at.Y + 3 * s, at.W - 4 * s, at.H - 3 * s, MapInks.PaperStain);
        painter.FillRect(at.X + 2 * s, at.Y + s, at.W - 4 * s, at.H - 3 * s, looked ? MapInks.Red : leafEdge);
        painter.FillRect(at.X + 3 * s, at.Y + 2 * s, at.W - 6 * s, at.H - 5 * s, leaf);
        painter.FillRect(at.X + 3 * s, at.Y + 2 * s, 2 * s, at.H - 5 * s, leafShade);
    }
}
