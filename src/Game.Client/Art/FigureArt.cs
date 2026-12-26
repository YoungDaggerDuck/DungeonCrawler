// The player's figure (decision 0144; the owner, 24 December 2026, of the little folk: "This is SO FUCKING GOOD! Yes, please proceed with the rest!"): one of the tavern's little folk, sculpted from rounds and looked at from high up. FigureParts.cs lays them
// together from their legs, their body and their head, in what they wear (FigureLook) and what they do (FigurePose), and ArtLibrary keeps each picture once made. Here is what is told of them beside that: how much room they take, which way a tool points at
// a place of a swing, and the torch they carry.
//
// Their hands are empty but while they use something (the owner: "character should never idle hold weapon"), and a tool is a picture of its own (ToolArt.Turned), laid over the figure or behind it by the scene (Scene.Player.cs), their hand closed round it. A
// swing goes round the shoulder in so many places (Blows): from the side, from up behind the head, over it, and down in front; from the front, from the left of the screen round before the feet; from behind, from the right up over the head.

using Engine;
using Engine.Graphics;
using Game.Sim;

namespace Game.Art;

public static class FigureArt
{
    /// <summary>The room a figure takes standing, hood and all, and the middle of its feet in it: what is not to be covered, and what a crown thins before. A picture of it is cut to what is on it and says itself where its feet are.</summary>
    public const int FrameWidth = 24, FrameHeight = 38, FeetX = 12, FeetY = 35;

    /// <summary>How broad the shadow at its feet is.</summary>
    public const int Shadow = 14;

    /// <summary>The steps of a walk, and the places of a swing, 0 its beginning.</summary>
    public const int Steps = 8, Blows = 9;

    /// <summary>Which way a tool points at a place of a swing (ToolArt.Ways: 0 to the right, then as the clock turns), whoever swings it facing a way. As explorer.py's `pointing`.</summary>
    public static int Way(Heading heading, int blow) => (heading switch
    {
        Heading.East => 10 + blow,
        Heading.West => -2 - blow,
        Heading.South => 10 - blow,
        _ => 2 - blow,
    } + 2 * ToolArt.Ways) % ToolArt.Ways;

    // ---- The torch they carry: a stick bound with cloth, held up and away from the face, and its flame, a picture of its own, since it burns while they stand ----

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

    /// <summary>Where the foot of the flame is that somebody carries, from their feet, looking a way: over their hand, further off under a broad brim.</summary>
    public static (int X, int Y) FlameAt(FigureParts parts, FigureLook look, Heading heading)
    {
        (int x, int y, _) = parts.Hand(heading, FigurePose.Bear);
        return (x + Math.Sign(x) * (look.Brimmed ? 3 : 1), y - 7);
    }

    /// <summary>The player with a torch held up, their legs as they stand or walk, so many pixels lifted by a step; and, as its glow, what the flame's light does to them.</summary>
    public static Picture Bearing(FigureParts parts, FigureLook look, Heading heading, FigurePose legs, int up)
    {
        const int wide = 56, high = 60, feetX = 28, feetY = 50;
        Picture whole = parts.Whole(look, heading, FigurePose.Bear, legs, up);
        (int handX, int handY, bool beyond) = parts.Hand(heading, FigurePose.Bear);
        (int topX, int topY) = FlameAt(parts, look, heading);
        (handY, topY) = (handY - up, topY - up);
        var frame = new PixelCanvas(wide, high);
        // The stick, from under the hand up to the binding; then the binding, singed at its top; and the hand closed round it.
        if (!beyond) frame.DrawImage(whole.Colour, feetX - whole.OriginX, feetY - whole.OriginY, whole.Width, whole.Height);
        int length = handY + 4 - topY;
        for (int i = 0; i <= length; i++)
        {
            double u = Math.Clamp((i - 3) / Math.Max(1, length - 3.0), 0, 1);
            int x = feetX + (int)Math.Round(handX + (topX - handX) * u, MidpointRounding.ToEven), y = feetY + handY + 4 - i;
            frame.SetPixel(x, y, Stick['c']);
            frame.SetPixel(x + 1, y, Stick['b']);
        }
        Sprites.Stamp(frame, ["affa", "gffa", "gefa", ".de."], Stick, feetX + topX - 1, feetY + topY - 1);
        if (beyond) frame.DrawImage(whole.Colour, feetX - whole.OriginX, feetY - whole.OriginY, whole.Width, whole.Height);
        else if (parts.Fist(look, heading, FigurePose.Bear, legs, up) is { } fist) frame.DrawImage(fist.Colour, feetX - fist.OriginX, feetY - fist.OriginY, fist.Width, fist.Height);
        return new Picture(frame, feetX, feetY, Warmed(frame, feetX + topX + 0.5, feetY + topY - 5.0)) { ShadowWidth = Shadow };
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
                double dx = fx - (x + 0.5), dy = fy - (y + 0.5), d = Math.Sqrt(dx * dx + dy * dy) + 1e-6, share = d < 11 ? 0.74 : d < 17 ? 0.44 : d < 23 ? 0.20 : 0;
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

    /// <summary>How many rows of a figure sitting on a cushion are under it: its picture stands so much lower.</summary>
    public const int Folded = 3;
}
