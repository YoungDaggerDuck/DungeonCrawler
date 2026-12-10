// A wall's top. The walls' hub is TerrainPainter.Walls.cs.
//
// A top is dark, for what is inside rock is not seen, with a lit rim of the wall's own stone along each edge
// that meets open ground. The rim is a row of stones seen from above (TerrainPainter.Shape.cs): where two
// meet the edge draws in, so the edge of a top is a line of low rounded bumps turning easily round its
// corners, and never a straight line roughened pixel by pixel. Towards the dark the rim breaks off stone by
// stone, and the dark itself is rounded where the mass has an outer corner: a soft shape, not a black
// rectangle.
//
// A rim is flat tones in bands, with nothing mixed pixel by pixel. From the open ground inwards: a line of the
// wall's shade, so that the top ends in a darker tone of its own colour and stands off whatever ground is
// beside it, its own kind of rock included; the rock's brightest tone, where its edge catches the light;
// its light tone; its darker tone on the side of the dark; and a line of its darkest tone, where the dark
// begins.
//
// Above a face the band of top has a rim along the face too, the lip: the block's front edge, brightest along
// the face itself. So a wall of a room shows its face with a row of lit stones above it and dark beyond. And
// where that wall meets the wall at the side of the room, the side wall's rim runs up beside the face and
// turns into the lip in one curve: a wall with a face is open in its near half to the top beside it.
//
// A small top, one with a face under it and open ground beyond it too (a block alone, a thin wall), is not a
// rim round the dark but a lit surface with a small hollow in it (SmallTop).

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // Widths of a top's lit rim, in eighths of a pixel.
    const int RimNarrow = 32, RimSpread = 16; // along open ground it is from 4 to 6 pixels wide; a third less where the ground is north of the wall
    const int LipNarrow = 32, LipSpread = 8;  // above the wall's own face it is 4 or 5: the lip
    const int Halo = 9;                       // the dark begins with a line of the wall's darkest tone

    // The rows of a wall's top that show: the whole square, or the far half above a face.
    static void Top(in Around a, int tx, int ty, ushort own, bool faced, Span<uint> cell, int stride)
    {
        int rows = faced ? Look.TopRise : TS;
        uint dark = Pack(Palette.Void);
        int opens = Opens(a, tx, ty);
        if (faced) opens &= ~(South | SouthWest | SouthEast); // its near edge is the face's, and has the lip
        else
        {
            if (a.IsFaced(tx - 1, ty)) opens |= HalfWest;
            if (a.IsFaced(tx + 1, ty)) opens |= HalfEast;
        }
        if (opens == 0 && !faced)
        {
            for (int v = 0; v < rows; v++) cell.Slice(v * stride, BlockWidth).Fill(dark); // deep in the rock: all dark
            return;
        }
        if (faced && (opens & North) != 0)
        {
            SmallTop(a, tx, ty, own, opens, cell, stride);
            return;
        }

        WallLook ownLook = TerrainLooks.Wall(own);
        int x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        for (int v = 0; v < rows; v++)
        {
            Span<uint> row = cell.Slice(v * stride, BlockWidth);
            int up = faced ? (2 * (rows - 1 - v) + 1) * 4 : Deep; // up from the top line of the face
            for (int lx = 0; lx < BlockWidth; lx++)
            {
                int outline = Depth(lx, v, opens, CornerRadius);
                int inner = outline == Deep ? Deep : Depth(lx, v, opens, BlobRadius);
                if (inner > RimNarrow + RimSpread + Halo && up > LipNarrow + LipSpread + Halo)
                {
                    row[lx] = dark; // far from every edge
                    continue;
                }

                // Where the pixel lands on the screen is where its stone and its sway are asked for.
                int sx = x0 + lx, sy = y0 + v, slow = Wobble.Slow(sx, sy);
                int rim = -Deep, lip = -Deep, into = Deep;
                WallLook rimLook = ownLook, lipLook = ownLook;
                bool rimLine = false, lipLine = false;
                uint rimBits = 1, lipBits = 1;

                // The rim along open ground: a row of stones along the edge the pixel is nearest.
                if (outline != Deep)
                {
                    bool sideways = Sideways(lx, v, opens);
                    StoneOfRow(sideways ? sy : sx, sideways ? 0x51DE : 0xA10F, out int fromEnd, out rimLine, out int middle, out rimBits);
                    rimLook = sideways ? LookAt(a, tx, Num.FloorDiv(middle + Look.TopRise, TS), own) : LookAt(a, Num.FloorDiv(middle, TS), ty, own);
                    // In from the outline as it is drawn. It stands back from open ground, by its sway and
                    // between two stones. It does not stand back from the face of a wall beside it, which it
                    // meets; and the band above a face keeps the face's own straight sides.
                    into = outline;
                    if (!faced)
                    {
                        int open = Depth(lx, v, opens & ~(HalfWest | HalfEast), CornerRadius);
                        if (open != Deep)
                        {
                            open -= Wobble.Sway(sx, sy) + NotchOutside(fromEnd);
                            if (open <= 0) continue; // clear: what is behind shows
                            into = Math.Min(into, open);
                        }
                    }
                    rim = RimWidth(lx, v, opens, slow) - NotchInside(fromEnd, rimBits) - inner;
                }

                // The lip along the wall's own face: a row of stones along the face's top line.
                if (faced)
                {
                    StoneOfRow(sx, 0x11F5, out int fromEnd, out lipLine, out int middle, out lipBits);
                    lipLook = LookAlongFace(a, tx, ty, own, middle);
                    lip = LipNarrow + slow * LipSpread / 256 - NotchInside(fromEnd, lipBits) - up;
                }

                // Whichever of the two the pixel is deeper inside is the one it belongs to.
                bool ofLip = lip > rim;
                int lit = ofLip ? lip : rim;
                WallLook look = ofLip ? lipLook : rimLook;
                if (lit <= 0) row[lx] = -lit < Halo ? Pack(look.Crack) : dark;
                else if (ofLip) row[lx] = Pack(RimTone(look, lit, lipLine, lipBits, up < 8 ? 1 : 2));
                else row[lx] = Pack(RimTone(look, lit, rimLine, rimBits, into < 9 ? 0 : into < 17 ? 1 : 2));
            }
        }
    }

    // The colour of a pixel of the rim. `lit` is how far it is from where the dark begins, in eighths; `line`
    // says it is on the line between two stones; `from` how many pixels it is in from the open ground (0, 1,
    // or more), or from the face for a pixel of the lip (1, or more).
    static Rgba RimTone(WallLook look, int lit, bool line, uint bits, int from)
    {
        if (from == 0) return look.Shade;                       // the top ends in a darker tone of its own colour
        if (lit < 11 || line) return look.RimDark;              // the side of the dark, and between two stones
        if (from == 1) return look.Glint;                       // the edge of the rock catches the light
        return (bits & 3) == 0 ? look.RimDark : look.RimLight;  // one stone in four is the darker tone all over
    }

    // The band of a small top: a lit surface with rounded shoulders and straight sides, ending in a line of
    // the wall's shade all round and brightest along its front edge, with a dark hollow in the middle of it.
    // On a block alone the hollow is a small round dimple with a soft edge. Along a thin wall it is a crevice
    // down the middle of the top, the wall's length, which widens and narrows as it goes, for nothing in rock
    // is ruled straight; and it is rounded off where the wall ends. The top is drawn plainly, with no stones
    // marked in it: at this size they would only be noise.
    static void SmallTop(in Around a, int tx, int ty, ushort own, int opens, Span<uint> cell, int stride)
    {
        int x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        bool west = (opens & West) != 0, east = (opens & East) != 0, alone = west && east;
        // A block alone has a dimple of its own: a little off the middle of its top, by its own chance, so
        // that no two are the same and none is a ruled shape.
        uint chance = Hash.Bits(tx, ty, 0xD1A);
        int offX = alone ? (int)(chance & 7) - 3 : 0, offY = alone ? (int)((chance >> 3) % 3) - 1 : 0;
        for (int lx = 0; lx < BlockWidth; lx++)
        {
            // The rock of the top is the rock of the face under it, column by column.
            WallLook look = LookAlongFace(a, tx, ty, own, x0 + lx);
            // How far along the hollow's middle line this column is past the line's end, in quarter pixels.
            // The line runs along the wall, and ends in the middle of a tile whose side is free.
            int past = 4 * lx + 2 - 2 * TS - offX;
            int along = alone ? Math.Abs(past) : west ? Math.Max(0, -past) : east ? Math.Max(0, past) : 0;
            // The hollow is a little wider here and a little narrower there: this turns slowly along the wall.
            // A block alone has a dimple a little deeper than a crevice is wide, so that it is round.
            int wider = (Wobble.Slow(x0 + lx, y0 * 3) - 128) * 3 / 128 + (alone ? 1 : 0);
            bool side = (lx == 0 && west) || (lx == BlockWidth - 1 && east);
            for (int v = 0; v < Look.TopRise; v++)
            {
                int into = ShoulderDepth(lx, v, opens) - Wobble.Sway(x0 + lx, y0 + v);
                if (into <= 0) continue; // clear: what is behind shows
                Rgba tone;
                if (side || into < 9) tone = look.Shade;           // its outline, against the ground
                else if (v == Look.TopRise - 1) tone = look.Glint; // its front edge, along the top of the face
                else
                {
                    // From the hollow's middle line, in quarter pixels, a pixel up or down counting as one
                    // and a half across: so the hollow is wider than it is deep, as the top is.
                    int across = Math.Abs(4 * v + 2 - 2 * Look.TopRise - offY) * 3 / 2;
                    int away = along * along + across * across;
                    tone = away < Square(HollowDark + wider) ? Palette.Void
                        : away < Square(HollowEdge + wider) ? look.Crack
                        : alone && away < Square(HollowSoft + wider) ? look.RimDark
                        : look.RimLight;
                }
                cell[v * stride + lx] = Pack(tone);
            }
        }
    }

    // How far out from its middle line a small top's hollow is dark, how far it is the wall's darkest tone,
    // and how far, round the dimple of a block alone, the wall's darker rim tone: in quarter pixels.
    const int HollowDark = 9, HollowEdge = 13, HollowSoft = 17;

    static int Square(int n) => n * n;

    // How wide the lit rim is at a pixel of a top, in eighths. Along open ground north of the wall, which is
    // the south side of a room, it is a third narrower; between such an edge and one beside it, it turns
    // from the one width to the other by how near each edge is.
    static int RimWidth(int lx, int ly, int opens, int slow)
    {
        int wide = RimNarrow + slow * RimSpread / 256;
        if ((opens & North) == 0) return wide;
        int narrow = wide * 2 / 3, north = 2 * ly + 1;
        int side = Math.Min((opens & (West | HalfWest)) != 0 ? 2 * lx + 1 : int.MaxValue, (opens & (East | HalfEast)) != 0 ? 31 - 2 * lx : int.MaxValue);
        return side == int.MaxValue ? narrow : (narrow * side + wide * north) / (side + north);
    }
}
