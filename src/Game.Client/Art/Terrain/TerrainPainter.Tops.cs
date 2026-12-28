// A wall's top. The walls' hub is TerrainPainter.Walls.cs.
//
// A top is seen half a tile in from the edge it shows, and beyond that it fades into black, which is what is
// inside rock and not seen (decision 0023). The edge it shows is open ground, or the top line of a face: above
// a face the face hides the near half of the top, and the band left above it is half a tile deep, so every
// other edge shows as much. A thin wall shows all of its top, as half a tile from each side reaches all of it.
// How far in a place is, is measured round corners (TerrainPainter.Shape.cs, Far), so round the corner of a
// room the black begins in a curve.
//
// What is seen is stones, in two rows along each edge. Where two stones of the outer row meet, the outline
// draws in, so the edge of a top is a line of low rounded bumps and never a straight line roughened pixel by
// pixel. The inner row breaks off stone by stone where the black begins; then come a line of the wall's
// darkest tone, a pixel each of three very dark greys (Palette.Gloom), and black.
//
// Stones are flat tones, with nothing mixed pixel by pixel: the rock's light tone, one stone in four its darker
// tone, a line of the darker tone between two stones, between the two rows, and on the side of the black.
// Along open ground the top ends in a line of the wall's shade, so that it stands off whatever ground is beside
// it, its own kind of rock included, and just inside that is the rock's brightest tone, where its edge catches
// the light. Above a face the front edge is that brightest tone.
//
// Where a wall of a room meets the wall at the side of the room, the side wall's stones run up beside the
// face: a wall with a face is open, in its near half, to the top beside it.

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    const int Halo = 9;     // the black begins with a line of the wall's darkest tone, in eighths of a pixel
    const int FadeStep = 8; // and then a pixel of each step of Palette.Gloom

    // The rows of stones along an edge: two, each half as deep as what is seen of a top, in eighths of a pixel.
    const int Rows = 2, RowDepth = Seen / Rows;

    // The rows of a wall's top that show: the whole square, or the far half above a face.
    static void Top(in Around a, int tx, int ty, ushort own, bool faced, Span<uint> cell, int stride)
    {
        int rows = faced ? Look.TopRise : TS;
        uint dark = Pack(Palette.Void);
        NearOpen(a, tx, ty, out int open, out int faces);
        if (open == 0)
        {
            for (int v = 0; v < rows; v++) cell.Slice(v * stride, BlockWidth).Fill(dark); // deep in the rock: all dark
            return;
        }
        int opens = Opens(a, tx, ty);
        if (faced) opens &= ~(South | SouthWest | SouthEast); // its near edge is the face's
        else
        {
            // Beside the face of a wall, the ground across the corner below is behind that face: the top
            // does not turn round that corner.
            if (a.IsFaced(tx - 1, ty)) opens = (opens | HalfWest) & ~SouthWest;
            if (a.IsFaced(tx + 1, ty)) opens = (opens | HalfEast) & ~SouthEast;
        }
        // Stones lie in rows along the top line of this wall's face, or of the face of the wall south of it.
        bool faceBelow = !faced && a.IsFaced(tx, ty + 1);
        Span<int> edgeSpace = stackalloc int[4 * 25];
        ReadOnlySpan<int> edges = edgeSpace[..Edges(open, faces, edgeSpace)];

        int x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        for (int v = 0; v < rows; v++)
        {
            Span<uint> row = cell.Slice(v * stride, BlockWidth);
            // Up from the top line of the face, in eighths.
            int up = faced ? (2 * (Look.TopRise - 1 - v) + 1) * 4 : faceBelow ? (2 * (TS + Look.TopRise - 1 - v) + 1) * 4 : Deep;
            for (int lx = 0; lx < BlockWidth; lx++)
            {
                int far = Far(2 * lx + 1, 2 * v + 1, edges, out int towardX, out int towardY);
                if (far >= Seen + Halo + Palette.Gloom.Length * FadeStep)
                {
                    row[lx] = dark; // past the fade, whatever stone is there
                    continue;
                }
                // Where the pixel lands on the screen is where its stones and its sway are asked for.
                int sx = x0 + lx, sy = y0 + v;

                // The edge the pixel's rows of stones lie along: the open ground nearest it, or the top line of
                // a face. In a tile with nothing open beside it only the black's edge is drawn, and that is of
                // the rows along the edge the black is measured from.
                int side = opens == 0 ? Deep : Depth(lx, v, opens, RowCorner);
                bool ofFace = up != Deep && up <= side;
                bool sideways = !ofFace && (side == Deep ? Math.Abs(towardX) > Math.Abs(towardY) : Sideways(lx, v, opens));
                int depth = ofFace ? up : side == Deep ? far : side;
                int t = sideways ? sy : sx, salt = ofFace ? 0x11F5 : sideways ? 0x51DE : 0xA10F;

                // Where the black begins: the inner row's stones break off one by one.
                Stone(t, salt, Rows - 1, out int lastFromEnd, out _, out _, out uint lastBits);
                int lit = Seen - NotchInside(lastFromEnd, lastBits) - far;

                // The row the pixel is in, and its stone.
                int k = 0;
                Stone(t, salt, 0, out int fromEnd, out bool joint, out int middle, out uint bits);
                int outer = fromEnd, end = RowDepth + Jitter(bits);
                while (k < Rows - 1 && depth >= end)
                {
                    k++;
                    Stone(t, salt, k, out fromEnd, out joint, out middle, out bits);
                    end = (k + 1) * RowDepth + Jitter(bits);
                }
                WallLook look = ofFace ? LookAlongFace(a, tx, faced ? ty : ty + 1, own, middle)
                    : sideways ? LookAt(a, tx, Num.FloorDiv(middle + Look.TopRise, TS), own) : LookAt(a, Num.FloorDiv(middle, TS), ty, own);
                if (lit <= 0)
                {
                    row[lx] = Darkening(-lit, look, dark);
                    continue;
                }

                // In from the outline as it is drawn. It stands back from open ground, by its sway and where two
                // stones of the outer row along it meet. It does not stand back from the face of a wall beside
                // it, which it meets; the band above a face keeps the face's own straight sides, and stands back
                // only at its far edge, whose ends are its shoulders.
                int into = Depth(lx, v, opens, CornerRadius);
                if (into != Deep && ofFace)
                {
                    bool along = Sideways(lx, v, opens);
                    Stone(along ? sy : sx, along ? 0x51DE : 0xA10F, 0, out outer, out _, out _, out _);
                }
                if (!faced)
                {
                    int clear = Depth(lx, v, opens & ~(HalfWest | HalfEast), CornerRadius);
                    if (clear != Deep)
                    {
                        clear -= Wobble.Sway(sx, sy) + NotchOutside(outer);
                        if (clear <= 0) continue; // clear: what is behind shows
                        into = Math.Min(into, clear);
                    }
                }
                else if ((opens & North) != 0)
                {
                    int edge = ShoulderDepth(lx, v, opens) - Wobble.Sway(sx, sy) - NotchOutside(outer);
                    if (edge <= 0) continue; // clear: what is behind shows
                    into = Math.Min(into, edge);
                }

                Rgba tone;
                if (into < 9) tone = look.Shade;                                  // the top ends in a darker tone of its own colour
                else if (ofFace ? up < 8 : into < 17) tone = look.Lip ?? look.Glint; // the edge catches the light
                else if (lit < 11 || joint || (k < Rows - 1 && depth >= end - 8)) tone = look.RimDark; // the side of the black, and between stones
                else tone = (bits & 3) == 0 ? look.RimDark : look.RimLight;       // one stone in four is the darker tone all over
                row[lx] = Pack(tone);
            }
        }
    }

    // The stone at a place along an edge, of row k of the rows along it. The inner row is set three pixels
    // along from the outer, so the joints of the one do not meet the joints of the other.
    static void Stone(int t, int salt, int k, out int fromEnd, out bool joint, out int middle, out uint bits) =>
        StoneOfRow(t + 3 * k, salt + 0x3B1 * k, out fromEnd, out joint, out middle, out bits);

    // How much deeper or shallower than the rest of its row a stone is, in eighths: about half a pixel either way.
    static int Jitter(uint bits) => (int)((bits >> 6) & 3) * 3 - 4;

    // A pixel `beyond` eighths past where the black begins: a line of the wall's darkest tone, then a pixel of
    // each step of Palette.Gloom, then black.
    static uint Darkening(int beyond, WallLook look, uint dark)
    {
        if (beyond < Halo) return Pack(look.Crack);
        int step = (beyond - Halo) / FadeStep;
        return step < Palette.Gloom.Length ? Pack(Palette.Gloom[step]) : dark;
    }
}
