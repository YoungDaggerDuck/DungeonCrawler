// A fallen log and a tree's stump, as the owner drew them (ObjectArt.cs is the hub; decisions 0078, 0084 and 0086). A
// log lies over three tiles in a row (a short one over two is the owner's, ObjectArt.Foliage.cs), each tile a piece of its own kind. The whole
// log is painted into one canvas and cut at the tile lines, each piece anchored on its own tile, so the pieces meet
// exactly; which design a piece shows is by the place of its log's west end (PictureAt), so all its pieces agree.
//
// Lit from the upper left and never mirrored.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How many designs a fallen log of three tiles has (a short one and a stump: ObjectArt.Foliage.cs).</summary>
    public const int LogDesigns = 3;

    /// <summary>A whole log's canvas: its width, its height, and how far west of its west tile's edge it begins.</summary>
    public const int LogWidth = 58, LogHeight = 24, LogLead = 5;

    /// <summary>
    /// A whole fallen log of three tiles, one of LogDesigns: a trunk lying west to east, lit along its top and dark
    /// under it, furrowed along its length. The first design is hollow at its west end with mushrooms on it, the second
    /// hollow at its east end with the stub of a bough, the third whole with moss along its top. Cut into its pieces by
    /// LogPiece; painted whole here so that they meet.
    /// </summary>
    public static PixelCanvas WholeLog(int design)
    {
        design %= LogDesigns;
        int width = LogWidth, salt = 0x106 + design * 17;
        var colour = new PixelCanvas(width, LogHeight);
        Rgba[] b = Palette.Bark, c = Palette.Canopy;
        int radius = 6, left = 3, right = width - 4;
        bool hollowWest = design == 0, hollowEast = design == 1;
        // The trunk's middle line sinks a little to the east or the west by the design, a pixel a third of its length.
        int MiddleAt(int x) => LogHeight - 2 - radius - (design == 1 ? (right - x) * 2 / (right - left) : (x - left) * 2 / (right - left));
        for (int x = left; x <= right; x++)
        {
            int middle = MiddleAt(x);
            // Its ends are rounded: the last three columns draw in.
            int fromEnd = Math.Min(x - left, right - x), r = radius - (fromEnd == 0 ? 2 : fromEnd == 1 ? 1 : 0);
            for (int y = middle - r; y <= middle + r; y++)
            {
                double v = (y - middle) / (double)radius;   // −1 its top, 1 under it
                int tone = v < -0.7 ? 4 : v < -0.3 ? 3 : v < 0.3 ? 2 : v < 0.75 ? 1 : 0;
                // Furrows along its length: runs of a tone down, a row each, begun by a hash.
                if (Hash.Below(x / 6 + y * 7, y, salt, 4) == 0 && tone > 0 && tone < 4) tone--;
                if (Hash.Below(x / 4, y, salt + 1, 9) == 0 && tone is > 0 and < 4) tone++;
                colour.SetPixel(x, y, b[tone]);
            }
        }
        // A hollow end: an oval of pale wood round the dark inside, seen a little from the side.
        void Hollow(int cx, int side)
        {
            int cy = MiddleAt(cx);
            for (int y = -radius; y <= radius; y++)
                for (int x = -3; x <= 3; x++)
                {
                    double d = x * x / 12.0 + y * y / (double)((radius + 0.5) * (radius + 0.5));
                    if (d > 1) continue;
                    Rgba tone = d > 0.55 ? (y < 0 ? b[5] : b[4]) : d > 0.3 && x * side > 0 ? b[1] : b[0];
                    colour.SetPixel(cx + x, cy + y, tone);
                }
        }
        if (hollowWest) Hollow(left + 3, -1);
        if (hollowEast) Hollow(right - 3, 1);
        // Moss lying on its top, in patches (the third design has most), and what grows on it.
        int mossOneIn = design == 2 ? 2 : 5;
        for (int x = left + 8; x <= right - 8; x++)
        {
            if (Hash.Below(x / 5, 0, salt + 2, mossOneIn) != 0) continue;
            int top = MiddleAt(x) - radius;
            colour.SetPixel(x, top, c[5]);
            if (Hash.Below(x, 1, salt + 2, 2) == 0) colour.SetPixel(x, top + 1, c[4]);
            if (Hash.Below(x, 2, salt + 2, 4) == 0) colour.SetPixel(x, top - 1, c[5]);
        }
        if (design == 0)
        {
            int at = 20;
            PaintMushroom(colour, at, MiddleAt(at) - radius, 7, 3);
            PaintMushroom(colour, at + 7, MiddleAt(at + 7) - radius, 5, 2);
        }
        if (design == 1)
        {
            // The stub of a bough, broken off: up and to the west from its top.
            int at = 24, top = MiddleAt(at) - radius;
            for (int k = 0; k < 6; k++)
                for (int j = 0; j < 3; j++)
                    colour.SetPixel(at - k / 2 + j, top - k, b[k == 5 ? 5 : j == 0 ? 3 : j == 1 ? 2 : 1]);
        }
        // Grass at its foot: blades over its lowest row, few.
        Rgba[] m = Palette.Meadow;
        for (int x = left + 1; x < right; x++)
        {
            int blade = Hash.Below(x, 3, salt, 7);
            if (blade > 1) continue;
            int foot = Math.Min(LogHeight - 1, MiddleAt(x) + radius + 1);
            colour.SetPixel(x, foot, m[2]);
            colour.SetPixel(x, foot - 1, m[blade == 0 ? 4 : 3]);
            if (blade == 0) colour.SetPixel(x, foot - 2, m[5]);
        }
        return colour;
    }

    // Where a piece is cut from its log: the first column and the width, and where its tile's middle is in the piece.
    static (int From, int Wide, int OriginX) CutOf(ushort kind) => kind switch
    {
        Tiles.LogWest => (0, LogLead + Look.TS, LogLead + Look.TS / 2),
        Tiles.LogMiddle => (LogLead + Look.TS, Look.TS, Look.TS / 2),
        _ => (LogLead + 2 * Look.TS, LogWidth - LogLead - 2 * Look.TS, Look.TS / 2),
    };

    /// <summary>
    /// A piece of a fallen log (decision 0084): the part of the whole log's picture over its own tile, and for an end
    /// piece what reaches past it.
    /// </summary>
    public static Picture LogPiece(ushort kind, int design)
    {
        PixelCanvas whole = WholeLog(design);
        (int from, int wide, int originX) = CutOf(kind);
        var colour = new PixelCanvas(wide, LogHeight);
        for (int y = 0; y < LogHeight; y++)
            for (int x = 0; x < wide; x++) colour.SetPixel(x, y, whole.GetPixel(from + x, y));
        return new Picture(colour, originX, LogHeight) { ShadowWidth = Look.TS, ShadowHeight = 6, ShadowTone = Shade };
    }

}
