// What a figure does beside walking and striking (decision 0138; FigureArt.cs is the hub): it carries a flame, holds up what it was given, and sits. Drawn after tools/mockups/torch.py and gifts.py, which the owner approved ("This is so fucking good!").
//
// Whoever carries a flame has it in the hand of the arm that is out: a small stick bound with cloth, held up and away from the face; the other arm swings as they walk. The flame is a picture of its own (Flame), since it burns while they stand. What it
// does to whoever holds it is a second picture laid over the first (Bearing's glow): the edges that look to it are bright, and what is near it is warm, in three steps.

using Engine.Graphics;

namespace Game.Art;

public static partial class FigureArt
{
    static readonly IReadOnlyDictionary<char, Rgba> Stick = new Pal { { 'a', "#3a2028" }, { 'b', "#6b4030" }, { 'c', "#96603c" }, { 'd', "#4a3a44" }, { 'e', "#a89a96" }, { 'f', "#7a2f2a" }, { 'g', "#c85a34" } };
    static readonly IReadOnlyDictionary<char, Rgba> Fire = new Pal { { 'r', "#b5301c" }, { 'o', "#ec5c1e" }, { 'O', "#ff962c" }, { 'y', "#ffcc48" }, { 'Y', "#ffec9c" }, { 'W', "#fffbe2" } };

    // Eight frames, a tenth of a second each: it stands, leans, parts in two, sinks and shoots up again; the last throws off a spark.
    static readonly string[][] flames =
    [
        ["...r...", "...o...", "..ror..", "..oOo..", ".roOor.", ".oOyOo.", "roOyOor", "oOyYyOo", "oOyYyOo", ".oyWyo.", "..oyo.."],
        ["....r..", "...ro..", "...oor.", "..roOo.", "..oOOor", ".roOyOo", ".oOyyOo", "roOyYOo", "oOyYyOo", ".oyWyo.", "..oyo.."],
        ["..r..r.", "..o..o.", ".ro.ro.", ".oorOor", ".oOoOo.", "roOyOo.", "oOyyOor", "oOyYyOo", "oOyYyOo", ".oyWyo.", "..oyo.."],
        [".......", "..r....", "..or...", ".roo...", ".oOor..", ".oOOoor", "roOyOOo", "oOyYyOo", "oOyWyOo", ".oyWyo.", "..oyo.."],
        [".......", ".......", "...r...", "..ror..", ".rooo.r", ".oOOooo", "roOyyOo", "oOyYyOo", "oOyWyOo", ".oyWyo.", "..oyo.."],
        ["...r...", "..ro...", "..oor..", "..oOor.", ".roOOo.", ".oOyOo.", "roOyyOr", "oOyYyOo", "oOyYyOo", ".oyWyo.", "..oyo.."],
        ["....r..", "....o..", "...oor.", "..roOo.", ".roOOor", ".oOyyOo", "roOyYOo", "oOyYYOo", "oOyYyOo", ".oyWyo.", "..oyo.."],
        ["...o...", ".......", "...r...", "..ror..", "..oOo..", ".roOor.", ".oOyOor", "oOyyyOo", "oOyYyOo", ".oyWyo.", "..oyo.."],
    ];

    /// <summary>How many frames a carried flame has, and how many a second.</summary>
    public const int FlameFrames = 8, FlameRate = 10;

    /// <summary>The flame of a torch in a hand: a picture 13 wide whose foot is at (6, 11). It leans so many pixels at its tip, against the way one goes.</summary>
    public const int FlameWidth = 13, FlameHeight = 11, FlameX = 6;

    public static PixelCanvas Flame(int frame, int lean)
    {
        var picture = new PixelCanvas(FlameWidth, FlameHeight);
        string[] rows = flames[frame % FlameFrames];
        for (int j = 0; j < rows.Length; j++)
        {
            int off = (int)Math.Round(lean * Math.Pow((10 - j) / 10.0, 1.3));
            Sprites.Stamp(picture, [rows[j]], Fire, FlameX - 3 + off, j);
        }
        return picture;
    }

    /// <summary>Where the foot of the flame is that somebody carries, from their feet, looking a way (east, from the side).</summary>
    public static (int X, int Y) FlameAt(FigureLook look, Facing facing)
    {
        int far = look.Brimmed ? 2 : 0;
        return facing == Facing.Front ? (-10 - far / 2 - far / 2, -20) : (8 + far / 2 + 1 + far / 2, -20);
    }

    /// <summary>A figure with a torch held up, standing (-1) or at a step of its walk, in a frame as one using something has: the figure and the stick; and what the flame's light does to it.</summary>
    public static Picture Bearing(FigureLook look, Facing facing, int step)
    {
        var frame = new PixelCanvas(UseWidth, UseHeight);
        const int across = UseFeetX - LaidFeetX, down = UseFeetY - LaidFeetY;
        bool side = facing == Facing.Side, front = facing == Facing.Front;
        void At(FigurePart part) => Lay(frame, part, look, x: across, y: down);
        void Rows(int x, int y, params string[] rows) => Sprites.Stamp(frame, rows, look.Palette, UseFeetX + x, UseFeetY + y);
        At(side ? step >= 0 ? WalkSide[step] : LegsSide : step >= 0 ? WalkFront[step] : LegsFront);
        At(BodyOf(look, facing));
        At(HeadOf(look, facing));

        string[] arm = Lit(look);
        string hand = arm[3];
        bool wide = hand[0] is not ('s' or 'S');
        int far = look.Brimmed ? 2 : 0, handX = front ? -10 - far / 2 : 8 + far / 2, handY = -13;
        (int topX, int topY) = FlameAt(look, facing);
        // The free arm swings with the step, on the other side.
        if (!side) Rows(front ? 4 : -6, -10 + (step == (front ? 0 : 2) ? 1 : 0), front ? Far(look) : arm);
        // The stick, from under the hand up to the binding; then the binding, singed at its top.
        int long_ = handY + 3 - topY;
        for (int i = 0; i <= long_; i++)
        {
            double u = Math.Clamp((i - 2) / Math.Max(1, long_ - 3.0), 0, 1);
            int x = UseFeetX + (int)Math.Round(handX + (topX - handX) * u, MidpointRounding.ToEven), y = UseFeetY + handY + 3 - i;
            frame.SetPixel(x, y, Stick['c']);
            frame.SetPixel(x + 1, y, Stick['b']);
        }
        Sprites.Stamp(frame, ["affa", "gffa", "gefa", ".de."], Stick, UseFeetX + topX - 1, UseFeetY + topY - 1);
        // The arm: out from the shoulder, up from the elbow; a wide sleeve hangs from it; the hand closed round the stick.
        if (side)
        {
            int m = handX - 1;
            Rows(0, -11, [new string('.', m - 2) + hand, "VTTT" + new string('T', m - 5) + hand[1], "TTTT" + new string('t', m - 5), ".ttt" + new string(wide ? 't' : '.', m - 6), .. wide ? (string[])["..tt"] : []]);
        }
        else
        {
            int m = 5 + far / 2;
            string[] rows = ["VT" + new string('.', m - 4) + hand, "VT" + new string('T', m - 3) + ".", "TT" + new string('t', m - 3) + ".", ".t" + new string(wide ? 't' : '.', m - 3) + ".", .. wide ? (string[])[new string('.', m - 3) + "tt."] : []];
            Rows(front ? -4 - m : 4, -11, [.. rows.Select(r => front ? string.Concat(r[..m].Reverse()) : r[..m])]);
        }
        Rows(handX, handY, "sS", "sS");
        return new Picture(frame, UseFeetX, UseFeetY, Warmed(frame, UseFeetX + topX + 0.5, UseFeetY + topY - 5.0));
    }

    // What of a figure lies in the torch's own light, in three steps, the nearest the strongest: its own colours made warm, and the edges that look to the flame bright.
    static PixelCanvas Warmed(PixelCanvas figure, double fx, double fy)
    {
        var warm = new PixelCanvas(figure.Width, figure.Height);
        Span<uint> pixels = warm.Edit();
        for (int y = 0; y < figure.Height; y++)
            for (int x = 0; x < figure.Width; x++)
            {
                if (figure.GetPacked(x, y) == 0) continue;
                double dx = fx - (x + 0.5), dy = fy - (y + 0.5), d = Math.Sqrt(dx * dx + dy * dy) + 1e-6, share = d < 9.5 ? 0.80 : d < 14 ? 0.50 : d < 19 ? 0.24 : 0;
                if (share == 0) continue;
                int ux = x + (int)Math.Round(dx / d), uy = y + (int)Math.Round(dy / d);
                bool edge = ux < 0 || uy < 0 || ux >= figure.Width || uy >= figure.Height || figure.GetPacked(ux, uy) == 0;
                Rgba c = figure.GetPixel(x, y);
                (double r, double g, double b) = (c.R * 1.12, c.G * 1.0, c.B * 0.84);
                if (edge) (r, g, b) = (r * 0.52 + 255 * 0.48, g * 0.52 + 208 * 0.48, b * 0.52 + 138 * 0.48);
                pixels[y * figure.Width + x] = (uint)(Math.Min(255, r) * share) | (uint)(Math.Min(255, g) * share) << 8 | (uint)(Math.Min(255, b) * share) << 16 | (uint)(255 * share) << 24;
            }
        return warm;
    }

    /// <summary>A figure facing us with both arms up: it holds up what it was given. In a frame as one using something has.</summary>
    public static PixelCanvas Cheering(FigureLook look)
    {
        var frame = new PixelCanvas(UseWidth, UseHeight);
        const int across = UseFeetX - LaidFeetX, down = UseFeetY - LaidFeetY;
        foreach (FigurePart part in (ReadOnlySpan<FigurePart>)[LegsFront, BodyOf(look, Facing.Front), HeadOf(look, Facing.Front)]) Lay(frame, part, look, x: across, y: down);
        string[] arm = Lit(look), up = [arm[4], arm[3], arm[2], arm[1], arm[0], arm[0]];
        Sprites.Stamp(frame, up, look.Palette, UseFeetX - 7, UseFeetY - 18);
        Sprites.Stamp(frame, [.. up.Select(r => r == "sS" ? r : r.Replace('V', 'T'))], look.Palette, UseFeetX + 5, UseFeetY - 18);
        return frame;
    }

    /// <summary>How many rows of a figure sitting on a cushion are under it: its picture stands so much lower.</summary>
    public const int Folded = 4;

    /// <summary>A figure sitting on a cushion, facing us, its legs folded under it: standing, without its lowest rows.</summary>
    public static PixelCanvas Sitting(FigureLook look)
    {
        PixelCanvas frame = Standing(look, Facing.Front);
        for (int y = FeetY - Folded; y < frame.Height; y++)
            for (int x = 0; x < frame.Width; x++) frame.SetPixel(x, y, Rgba.Clear);
        return frame;
    }
}
