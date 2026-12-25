// The page of the fish (BookView.cs is the hub; decisions 0157 and 0159): a cell to each of the forty, the common ones first and the rarest last, with a stroke in the colour of how rare it is; a shape alone for one that nobody has caught yet. Beside them the one that is looked at, large in its
// water, with what is known of it: where it is to be found while it is not caught, and what it is like, how long the longest was and what it does for whoever eats it once it is. Along the foot what is tied to the player's line for good.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed partial class BookView
{
    /// <summary>The fish as the page has them: by how rare they are, and as the table has them within that; Grandfather is the last.</summary>
    public static readonly FishKind[] Order = [.. Fishes.All.ToArray().OrderBy(static kind => kind.Grade), Fishes.Grandfather];

    static readonly Rgba water = Rgba.Hex("#a9d2cc"), deep = Rgba.Hex("#8fc0be"), wave = Rgba.Hex("#c9e4dc");

    void Fish(IPainter painter, Lettering lettering, Layout layout, GameSession session, int looked)
    {
        int s = layout.Scale;
        for (int k = 0; k < layout.FishCells.Length; k++)
        {
            FishKind kind = Order[k];
            Rect at = layout.FishCells[k];
            bool caught = session.Angling.Caught(kind).Count > 0;
            if (k == looked) Chosen(painter, at, s);
            PixelCanvas picture = art.Fish.Small(kind, shape: !caught);
            painter.DrawImage(picture, Snap(at.CenterX, s) - picture.Width / 2 * s, Snap(at.Y + (at.H - 5 * s) / 2, s) - picture.Height / 2 * s, picture.Width * s, picture.Height * s);
            Rgba ink = GradeInks.OnPaper(kind.Grade);
            painter.FillRect(Snap(at.CenterX, s) - 5 * s, at.Bottom - 4 * s, 10 * s, s, caught ? ink : Rgba.Lerp(MapInks.Paper, ink, 110));
        }
        Line(painter, lettering, layout, session, looked, s);
        Rect side = layout.FishDetail;
        painter.FillRect(side.X - 7 * s, side.Y + 2 * s, s, side.H - 4 * s, MapInks.PaperStain);
        if (looked >= layout.FishCells.Length && looked - layout.FishCells.Length < layout.TackleCells.Length) Tied(painter, lettering, side, session, looked - layout.FishCells.Length, s);
        else if (looked >= 0 && looked < layout.FishCells.Length) One(painter, lettering, side, session, Order[looked], s);
        else Count(painter, lettering, side, session, s);
    }

    // What is looked at: a lighter patch with an edge.
    static void Chosen(IPainter painter, Rect at, int s)
    {
        painter.FillRect(at.X + 2 * s, at.Y, at.W - 4 * s, at.H, MapInks.PaperEdge);
        painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, MapInks.PaperEdge);
        painter.FillRect(at.X + 2 * s, at.Y + s, at.W - 4 * s, at.H - 2 * s, lit);
    }
    static readonly Rgba lit = Rgba.Hex("#f6ebcc");

    // What is on the line for good, along the foot of the page.
    void Line(IPainter painter, Lettering lettering, Layout layout, GameSession session, int looked, int s)
    {
        Rect foot = layout.TackleCells[0];
        Ink(painter, lettering, "On the line", layout.FishCells[0].X + 2 * s, foot.Y + 13 * s, s, MapInks.InkLight);
        for (int k = 0; k < layout.TackleCells.Length; k++)
        {
            Rect at = layout.TackleCells[k];
            ushort item = (ushort)(Items.FirstTackle + k);
            if (looked == layout.FishCells.Length + k) Chosen(painter, at, s);
            PixelCanvas picture = session.Angling.Has(Items.Of(item).Tackle) ? art.Item(item) : tied[k] ??= ShapeOf(art.Item(item), MapInks.PaperStain);
            painter.DrawImage(picture, Snap(at.CenterX, s) - picture.Width / 2 * s, Snap(at.CenterY, s) - picture.Height / 2 * s, picture.Width * s, picture.Height * s);
        }
    }
    readonly PixelCanvas?[] tied = new PixelCanvas?[7];

    // A window of water with a picture in it. It gives back the line under it.
    static double Window(IPainter painter, Rect side, PixelCanvas picture, Rgba edge, int s)
    {
        const int high = 50;
        painter.FillRect(side.X, side.Y, side.W, high * s, edge);
        painter.FillRect(side.X + s, side.Y + s, side.W - 2 * s, (high - 2) * s, water);
        painter.FillRect(side.X + s, side.Y + (high - 13) * s, side.W - 2 * s, 12 * s, deep);
        for (int k = 0; k < 7; k++) painter.FillRect(side.X + (6 + k * 53 % Math.Max(1, (int)(side.W / s) - 20)) * s, side.Y + (4 + k * 17 % (high - 9)) * s, (5 + k % 3 * 3) * s, s, wave);
        painter.DrawImage(picture, Snap(side.CenterX, s) - picture.Width / 2 * s, side.Y + (high - picture.Height) / 2 * s, picture.Width * s, picture.Height * s);
        return side.Y + (high + 11) * s;
    }

    void One(IPainter painter, Lettering lettering, Rect side, GameSession session, FishKind kind, int s)
    {
        (int count, int best) = session.Angling.Caught(kind);
        Rgba ink = GradeInks.OnPaper(kind.Grade);
        double y = Window(painter, side, art.Fish.Large(kind, shape: count == 0), ink, s);
        Ink(painter, lettering, count > 0 ? kind.Title : "Not caught yet", side.X, y, s, MapInks.Ink);
        y += Layout.Line * s;
        Ink(painter, lettering, GradeInks.Word(kind.Grade), side.X, y, s, ink);
        if (count == 0)
        {
            y += 3 * s;
            Wrapped(painter, lettering, kind.Hint, side, ref y, s, MapInks.InkLight);
            return;
        }
        double x = side.X;
        y += Layout.Line * s;
        foreach (string word in (ReadOnlySpan<string>)[Figures.Of(count), "caught, the longest", LengthOf(best)])
        {
            Ink(painter, lettering, word, x, y, s, MapInks.InkLight);
            x += lettering.Measure(word, s) + 3 * s;
        }
        y += 3 * s;
        Wrapped(painter, lettering, kind.Says, side, ref y, s, MapInks.Ink);
        if (kind.Spared || kind == Fishes.Grandfather) return;
        y += 3 * s;
        Wrapped(painter, lettering, Items.Of((ushort)(Items.FirstGrilled + FishArt.Place(kind))).Says, side, ref y, s, MapInks.InkLight);
    }

    // One of the things on the line, or one that is still to come.
    void Tied(IPainter painter, Lettering lettering, Rect side, GameSession session, int which, int s)
    {
        ItemKind item = Items.Of((ushort)(Items.FirstTackle + which));
        bool had = session.Angling.Has(item.Tackle);
        PixelCanvas large = art.Large(item.Id, out _);
        double y = Window(painter, side, had ? large : tiedLarge[which] ??= ShapeOf(large, MapInks.InkLight), MapInks.InkLight, s);
        Ink(painter, lettering, had ? item.Title : "Not yet", side.X, y, s, MapInks.Ink);
        y += 3 * s;
        Wrapped(painter, lettering, had ? item.Says : "Birger has seen more waters than anybody. He may have something for your line", side, ref y, s, MapInks.InkLight);
    }
    readonly PixelCanvas?[] tiedLarge = new PixelCanvas?[7];

    // With nothing looked at: how many there are of each sort, and how many of them have been caught.
    void Count(IPainter painter, Lettering lettering, Rect side, GameSession session, int s)
    {
        double y = side.Y + 9 * s, x = side.X;
        foreach (string word in (ReadOnlySpan<string>)[Figures.Of(session.Angling.Kinds), "of", Figures.Of(Order.Length), "kinds caught"])
        {
            Ink(painter, lettering, word, x, y, s, MapInks.Ink);
            x += lettering.Measure(word, s) + 3 * s;
        }
        y += 5 * s;
        for (FishGrade grade = FishGrade.Common; grade <= FishGrade.Legend; grade++)
        {
            int all = 0, had = 0;
            foreach (FishKind kind in Order)
                if (kind.Grade == grade) (all, had) = (all + 1, had + (session.Angling.Caught(kind).Count > 0 ? 1 : 0));
            y += (Layout.Line + 3) * s;
            for (int k = 0; k < all; k++)
            {
                Rect dot = new(side.X + k * 7 * s, y - 4 * s, 5 * s, 5 * s);
                painter.FillRect(dot.X, dot.Y, dot.W, dot.H, GradeInks.OnPaper(grade));
                if (k >= had) painter.FillRect(dot.X + s, dot.Y + s, 3 * s, 3 * s, MapInks.Paper);
            }
            y += Layout.Line * s;
            Ink(painter, lettering, GradeInks.Word(grade), side.X, y, s, GradeInks.OnPaper(grade));
        }
    }

    static PixelCanvas ShapeOf(PixelCanvas of, Rgba ink)
    {
        var shape = new PixelCanvas(of.Width, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPixel(x, y).A > 0) shape.SetPixel(x, y, ink);
        return shape;
    }
}
