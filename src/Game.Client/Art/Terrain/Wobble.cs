// The one field that every edge in the terrain follows. Where two materials meet, the line between them is
// not the straight edge of a tile: the one that ranks higher bulges out over the other by a few pixels, and
// how far it bulges at a place comes from here. Because the ground's rims, the lit rims of wall tops and the
// lips of pits all ask the same field, their edges agree with each other everywhere, corners included, with
// no special cases (docs/decisions/0013-terrain-from-the-world.md).
//
// It is made of whole-number noise, so it is the same on every machine and cheap enough to ask for every pixel.

using Engine;

namespace Game.Art.Terrain;

public static class Wobble
{
    /// <summary>The furthest an edge moves out from its tile's edge, in art pixels.</summary>
    public const int Reach = 3;

    /// <summary>
    /// How far an edge bulges at a place, in eighths of a pixel: from 0 to Reach x 8. It drifts over about
    /// eight pixels, with a little grit on top so that an edge is never a clean curve.
    /// </summary>
    public static int Bulge(int wx, int wy)
    {
        int drift = (Noise.Lattice(wx, wy, 3, 0x51A) * 3 + Noise.Lattice(wx, wy, 2, 0x51B) * 2) / 5; // about 40 to 215
        int grit = Hash.Below(wx, wy, 0x51C, 7) - 3;                                               // -3 to 3 eighths
        return Math.Clamp((drift - 70) * Reach * 8 / 116 + grit, 0, Reach * 8);
    }

    /// <summary>A number from 0 to 255 that drifts over a few pixels: for the width of rims and the like.</summary>
    public static int Drift(int wx, int wy) => (Noise.Lattice(wx, wy, 2, 0x53E) * 2 + Noise.Lattice(wx, wy, 1, 0x53F)) / 3;
}
