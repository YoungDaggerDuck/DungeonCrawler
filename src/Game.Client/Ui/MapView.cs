// Draws the player's map (decision 0155) over the window: the sheet (MapSheet.cs) as it lies, and on it the places they have found, by a small picture each, with its name where it is looked at near enough or pointed at; pins, gold where something they promised leads and red for
// marks of their own; and themselves, by their own head, in what they wear. What is promised and lies past the sheet's edge has its pin at the edge. A rose of the winds in a corner, and under the sheet how it is worked.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Ui;

public sealed class MapView
{
    /// <summary>From how many pixels to a tile on the names of places are always shown.</summary>
    public const int NamedFrom = 3;

    const string Hint = "Drag or arrows: move     Wheel: nearer, further     Click: a mark     Space: where you are     M: put it away",
        PadHint = "Sticks: move     Cross: nearer, further     A: a mark     Y: where you are     Shoulders: turn over     B: put it away";

    static readonly Rgba shade = Palette.Ink.WithAlpha(90), ribbon = Rgba.Hex("#f6ebcc");

    readonly MapSheet sheet;
    readonly ArtLibrary art;
    FigureLook headOf;
    Picture? head;

    public MapView(ArtLibrary art) => (this.art, sheet) = (art, new MapSheet(new MapInks(art)));

    /// <summary>The sheet it draws: tests look at it.</summary>
    public MapSheet Sheet => sheet;

    /// <summary>`at` is how the map lies (Interface.MapAt); `pointer` where the pointer is, or nothing with the gamepad.</summary>
    public void Draw(IPainter painter, Lettering lettering, Layout layout, GameSession session, ReadOnlySpan<Pledge> pledges, (double X, double Y, int Zoom) at, (int X, int Y)? pointer, FigureLook look, double clock)
    {
        int s = layout.Scale, wide = layout.MapWide, high = layout.MapHigh, zoom = at.Zoom;
        int originX = (int)Math.Floor(at.X * zoom) - wide / 2, originY = (int)Math.Floor(at.Y * zoom) - high / 2;
        sheet.Paint(session.Chart, originX, originY, zoom, wide, high);
        Rect paper = layout.Map;
        painter.FillRect(paper.X + 4 * s, paper.Y + 5 * s, paper.W - 5 * s, paper.H - 4 * s, shade);
        painter.DrawImage(sheet.Picture, paper.X, paper.Y, wide * s, high * s);

        // Places, the smaller kinds first, so that a great one lies over them.
        ChartPlace? pointed = null;
        double nearest = 12 * s;
        Chart chart = session.Chart;
        (double startX, double startY) = (session.Player.Wake.X / World.TS, session.Player.Wake.Y / World.TS);
        Stand(art.MapPicture("start"), startX, startY, 1);
        for (int k = 0; k < chart.Places.Count; k++)
        {
            ChartPlace place = chart.Places[k];
            if (!MapArt.Has(place.Name)) continue;
            (int px, int py) = place.Middle;
            (double x, double y) = Where(px + 0.5, py + 0.5);
            if (!Inside(x, y, 8)) continue;
            Stand(art.MapPicture(MapArt.AsSeen(session, place)), px + 0.5, py + 0.5, 0.5);
            if (pointer is var (mx, my) && Math.Abs(mx - x) + Math.Abs(my - y) is var far && far < nearest) (nearest, pointed) = (far, place);
        }
        if (zoom >= NamedFrom)
            for (int k = 0; k < chart.Places.Count; k++)
                if (MapArt.Has(chart.Places[k].Name) && chart.Places[k] != pointed) Name(chart.Places[k]);
        if (pointed is { } one) Name(one);

        // Their own marks; what they promised; and themselves over all of it.
        foreach (Pack pack in session.Packs.All) Pin(art.MapPicture("pack"), pack.X / World.TS, pack.Y / World.TS, true);
        // Places somebody has told of: a question over each until it has been found.
        for (int k = 0; k < chart.Told.Count; k++) Pin(art.MapPicture("told"), chart.Told[k].Middle.X + 0.5, chart.Told[k].Middle.Y + 0.5, true);
        for (int k = 0; k < chart.Marks.Count; k++) Pin(art.MapPicture("mark"), chart.Marks[k].X + 0.5, chart.Marks[k].Y + 0.5, false);
        // The crosses that letters out of the sea have told of (decision 0168); one that lies past the paper waits at its edge, on the side where it is.
        for (int k = 0; k < session.Shore.Crosses.Count; k++) Cross(session.Shore.Crosses[k].X + 0.5, session.Shore.Crosses[k].Y + 0.5);
        for (int k = 0; k < session.Kit.Buried.Count; k++) Cross(session.Kit.Buried[k].X + 0.5, session.Kit.Buried[k].Y + 0.5);
        if (session.Tavern.State is { } st)
        {
            bool home = false;
            for (int k = 0; k < pledges.Length; k++)
            {
                ref readonly Pledge pledge = ref pledges[k];
                if (pledge.Ready) home = true;
                else if (pledge.At.Wide > 0) Pin(art.MapPicture("wish"), pledge.At.X + pledge.At.Wide / 2.0, pledge.At.Y + pledge.At.High / 2.0, true);
            }
            if (home) Pin(art.MapPicture("wish"), st.X + AmberhollowPlan.Wide / 2.0, st.Y + AmberhollowPlan.High / 2.0, true);
        }
        if (head == null || headOf != look) (headOf, head) = (look, art.Figures.Head(look, Heading.South, FigurePose.Stand));
        (double hx, double hy) = Where(session.Player.Body.X / World.TS, session.Player.Body.Y / World.TS);
        if (Inside(hx, hy, 0))
        {
            // A ring that widens where they stand, so that they are found at a glance.
            double t = clock % 1.6 / 1.6;
            Ring(hx, hy, 6 + 9 * t, 1 - t);
            painter.DrawImage(head.Colour, Snap(hx) - head.Colour.Width / 2 * s, Snap(hy) - (head.Colour.Height - 5) * s, head.Colour.Width * s, head.Colour.Height * s);
        }

        PixelCanvas rose = art.MapPicture(MapArt.Rose);
        painter.DrawImage(rose, paper.Right - (rose.Width + 9) * s, paper.Y + 9 * s, rose.Width * s, rose.Height * s);
        if (pointer == null)
            // What the gamepad would mark.
            foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(-4, 0), (-3, 0), (3, 0), (4, 0), (0, -4), (0, -3), (0, 3), (0, 4)]) painter.FillRect(paper.CenterX + dx * s, paper.CenterY + dy * s, s, s, MapInks.Ink);
        string hint = pointer == null ? PadHint : Hint;
        if (lettering.Measure(hint, s) < layout.Width - 4 * s) lettering.Write(painter, hint, (layout.Width - lettering.Measure(hint, s)) / 2, layout.MapHint.Y + (Layout.Line - 1) * s, s, InterfaceArt.Dim);

        (double X, double Y) Where(double tx, double ty) => (paper.X + (tx * zoom - originX) * s, paper.Y + (ty * zoom - originY) * s);
        bool Inside(double x, double y, int by) => x > paper.X + by * s && y > paper.Y + by * s && x < paper.Right - by * s && y < paper.Bottom - by * s;
        double Snap(double v) => Math.Round(v / s) * s;

        // `up` is how much of it stands over the place: all of a flag, half of a picture.
        void Stand(PixelCanvas picture, double tx, double ty, double up)
        {
            (double x, double y) = Where(tx, ty);
            if (Inside(x, y, 8)) painter.DrawImage(picture, Snap(x) - picture.Width / 2 * s, Snap(y) - (int)(picture.Height * up) * s, picture.Width * s, picture.Height * s);
        }

        void Pin(PixelCanvas pin, double tx, double ty, bool held)
        {
            (double x, double y) = Where(tx, ty);
            if (held) (x, y) = (Math.Clamp(x, paper.X + 10 * s, paper.Right - 10 * s), Math.Clamp(y, paper.Y + 14 * s, paper.Bottom - 8 * s));
            else if (!Inside(x, y, 6)) return;
            double hop = held ? Math.Max(0, Math.Sin(clock * 4)) * 2 * s : 0;
            painter.DrawImage(pin, Snap(x) - pin.Width / 2 * s, Snap(y - hop) - (pin.Height - 1) * s, pin.Width * s, pin.Height * s);
        }

        void Cross(double tx, double ty)
        {
            PixelCanvas cross = art.MapPicture("cross");
            (double x, double y) = Where(tx, ty);
            bool off = !Inside(x, y, 9);
            (x, y) = (Math.Clamp(x, paper.X + 11 * s, paper.Right - 11 * s), Math.Clamp(y, paper.Y + 12 * s, paper.Bottom - 11 * s));
            double hop = off ? Math.Max(0, Math.Sin(clock * 4)) * 2 * s : 0;
            painter.DrawImage(cross, Snap(x) - cross.Width / 2 * s, Snap(y - hop) - cross.Height / 2 * s, cross.Width * s, cross.Height * s);
        }

        void Name(ChartPlace place)
        {
            (int px, int py) = place.Middle;
            (double x, double y) = Where(px + 0.5, py + 0.5);
            if (!Inside(x, y, 8)) return;
            string title = MapArt.TitleOf(MapArt.AsSeen(session, place));
            double w = lettering.Measure(title, s), left = Math.Clamp(Snap(x - w / 2), paper.X + 7 * s, paper.Right - w - 7 * s), foot = Snap(y) + 16 * s;
            painter.FillRect(left - 2 * s, foot - 7 * s, w + 4 * s, 9 * s, ribbon.WithAlpha(215));
            lettering.Write(painter, title, left, foot, s, MapInks.Ink, ringed: false);
        }

        void Ring(double x, double y, double r, double much)
        {
            Rgba red = MapInks.Red.WithAlpha((byte)(200 * much));
            for (int k = 0; k < 28; k++)
            {
                (double sin, double cos) = Math.SinCos(k * Math.Tau / 28);
                painter.FillRect(Snap(x + cos * r * s), Snap(y - 3 * s + sin * r * 0.8 * s), s, s, red);
            }
        }
    }
}
