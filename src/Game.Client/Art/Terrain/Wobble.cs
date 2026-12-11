// The fields that the edges of the terrain follow. Where two kinds of ground meet, the line between them is
// not the straight edge of a tile: the one that ranks higher bulges out over the other by a few pixels, and
// how far it bulges at a place comes from here (Bulge). The outline of a mass of rock stands back from the
// edges of its tiles by another (Sway). Because everything that draws an edge asks the same fields at the
// same places, edges agree with each other wherever they meet, corners included, with no special cases
// (docs/decisions/0013-terrain-from-the-world.md).
//
// None of them has grit in it: each turns slowly, over a tile or so, so that an edge runs in long easy curves
// and never as a straight line roughened pixel by pixel (decision 0022). The small bumps of a wall's edge are
// its stones (TerrainPainter.Shape.cs), not noise.
//
// They are made of whole-number noise, so they are the same on every machine and cheap enough to ask for
// every pixel.

using Engine;

namespace Game.Art.Terrain;

public static class Wobble
{
    /// <summary>The furthest an edge moves out from its tile's edge, in art pixels.</summary>
    public const int Reach = 3;

    /// <summary>
    /// How far an edge bulges at a place, in eighths of a pixel: from 0 to Reach x 8. It turns slowly, over a
    /// tile or so, and has no grit in it: an edge runs in long easy curves, and is never a straight line
    /// roughened pixel by pixel (docs/art/walls.md, "How edges run").
    /// </summary>
    public static int Bulge(int wx, int wy)
    {
        int drift = (Noise.Lattice(wx, wy, 4, 0x51A) * 3 + Noise.Lattice(wx, wy, 3, 0x51B) * 2) / 5; // about 40 to 215
        return Math.Clamp((drift - 70) * Reach * 8 / 116, 0, Reach * 8);
    }

    /// <summary>A number from 0 to 255 that drifts over a few pixels: for the width of rims and the like.</summary>
    public static int Drift(int wx, int wy) => (Noise.Lattice(wx, wy, 2, 0x53E) * 2 + Noise.Lattice(wx, wy, 1, 0x53F)) / 3;

    /// <summary>
    /// How far the outline of a mass of rock stands back from the edges of its tiles at a place, in eighths of
    /// a pixel: from 0 to SwayReach. It has no grit: it turns slowly, over a tile or so, so that an outline
    /// runs in long easy curves and a level stretch of it lasts a few pixels (docs/art/walls.md).
    /// </summary>
    public static int Sway(int wx, int wy) =>
        (Noise.Lattice(wx, wy, 4, 0x5A1) * 2 + Noise.Lattice(wx, wy, 3, 0x5A2)) * (SwayReach + 1) / (3 * 256);

    /// <summary>The furthest Sway goes, in eighths of a pixel.</summary>
    public const int SwayReach = 9;

    /// <summary>A number from 0 to 255 that turns slowly, over a tile or so: for widths that should run evenly.</summary>
    public static int Slow(int wx, int wy) => (Noise.Lattice(wx, wy, 4, 0x5B1) * 2 + Noise.Lattice(wx, wy, 3, 0x5B2)) / 3;
}
