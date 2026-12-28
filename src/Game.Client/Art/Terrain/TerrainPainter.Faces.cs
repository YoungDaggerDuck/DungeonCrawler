// A wall's front face. The walls' hub is TerrainPainter.Walls.cs.
//
// A face is rock: a few large lumps with dark gaps between them, each lump flat, lighter over its upper left
// and darker over its lower part. The lumps come from the wall's place in the world, so they run on from one
// face into the next with no seam, and a row of walls never repeats. Every kind of wall is laid on the same
// lumps, and a lump is of the kind of wall that stands where its middle is: where two kinds meet, the lumps
// of the one lie among the lumps of the other, and the line between them is the gap between two stones.
//
// A face has the rock's shape (TerrainPainter.Shape.cs): its sides are straight, its two lower corners are
// rounded where it has a free end, and the gaps between lumps open onto the floor at its foot. So nothing
// of the floor is ever seen through the side of a block: only at its foot. A face ends in its shade tone:
// along its foot, and down a free end, most of all the end that faces away from the light. So a block
// stands off the ground it is on, its own kind of rock included, and reads as a solid thing with a top, a
// front and a side.

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>The size of a lump of a face, in art pixels: the same for every kind of wall, so that kinds can share lumps.</summary>
    const int LumpWidth = 15, LumpHeight = 15;

    // How far the outline draws in where a gap between two lumps meets it, in eighths.
    const int GapNotch = 10;

    // A face is a tile square. `cell` starts at its first row.
    static void Face(in Around a, int tx, int ty, ushort own, Span<uint> cell, int stride)
    {
        int opens = Opens(a, tx, ty);
        bool freeWest = (opens & West) != 0, freeEast = (opens & East) != 0;
        WallLook ownLook = TerrainLooks.Wall(own);
        int salt = Hash.Mix(ty, 0xFACE);
        int phase = Hash.Below(ty, 0, 0xFA5E, LumpHeight);
        for (int v = 0; v < TS; v++)
        {
            for (int i = 0; i < BlockWidth; i++)
            {
                int sx = tx * TS + i, sy = ty * TS + v;
                int tone = Rock(a, ty, sx, v + phase, salt, out bool gap, out int middle);
                int foot = FootDepth(i, v, opens) - Wobble.Sway(sx, sy);
                if (foot <= (gap ? GapNotch : 0)) continue; // clear: the floor shows

                // A lump is of the kind of wall whose face its middle is on.
                int home = Num.FloorDiv(middle, TS);
                WallLook look = home != tx && a.IsFaced(home, ty) ? RockLook(a.Wall(home, ty), own) : ownLook;
                if (gap)
                {
                    cell[v * stride + i] = Pack(look.Filled is { } pale && GrownShut(sx, sy) is var light and >= 0 ? pale[light] : look.Crack);
                    continue;
                }
                int speck = Hash.Below(sx, ty * 64 + v, 0x5EC, 100);
                if (speck < 2) tone += 1;
                else if (speck < 4) tone -= 1;
                // The face ends in its shade: the pixel along its foot, and its outermost column at a free
                // end. The end that faces away from the light is in shade for a pixel or two more.
                if (foot < 9 || (freeWest && i == 0) || (freeEast && i == BlockWidth - 1)) tone = 1;
                else if (foot < 17 && Hash.Below(sx, sy, 0xF007, 100) < 50) tone -= 1;
                else if (freeEast && i >= BlockWidth - 3 && Hash.Below(sx, sy, 0xF008, 100) < (i == BlockWidth - 3 ? 35 : 85)) tone -= 1;
                cell[v * stride + i] = Pack(Math.Clamp(tone, 1, 4) switch { 1 => look.Shade, 2 => look.Mid, 3 => look.Light, _ => look.Glint });
            }
        }
    }

    // The edge of a top over the front (decision 0188). Each stone of the row along it hangs over by a pixel, or two, or not at all, so that the edge is never a line drawn along the tiles; light lies along it; and under it the front is in its
    // shade, two pixels deep or three: the wall's darkest tone, then its shade, then a tone darker than it would be. `cell` starts at the first row of the wall's top.
    static void Hangs(in Around a, int tx, int ty, ushort own, Span<uint> cell, int stride)
    {
        const int rise = Look.TopRise;
        for (int lx = 0; lx < BlockWidth; lx++)
        {
            int sx = tx * TS + lx;
            Stone(sx, 0x11F5, 0, out int fromEnd, out _, out int middle, out uint bits);
            WallLook look = LookAlongFace(a, tx, ty, own, middle);
            int over = (int)((bits >> 4) % 5) switch { 0 or 1 => 0, 2 or 3 => 1, _ => 2 };
            if (over > 0 && fromEnd == 0) over--;
            for (int v = 0; v < over && cell[(rise + v) * stride + lx] != 0; v++) cell[(rise + v) * stride + lx] = Pack(v == over - 1 ? look.Lip ?? look.Glint : look.RimLight);
            if (over > 0 && cell[(rise - 1) * stride + lx] != 0) cell[(rise - 1) * stride + lx] = Pack((bits & 3) == 0 ? look.RimDark : look.RimLight);
            int under = 2 + (int)(bits >> 9 & 1);
            for (int v = over; v < over + under && cell[(rise + v) * stride + lx] != 0; v++)
            {
                ref uint pixel = ref cell[(rise + v) * stride + lx];
                if (pixel == Pack(look.Crack)) continue;
                pixel = Pack(v == over ? look.Crack : v == over + 1 ? look.Shade : pixel == Pack(look.Glint) ? look.Light : pixel == Pack(look.Light) ? look.Mid : look.Shade);
            }
        }
    }

    // How light the pale stone is that a joint of a face has grown shut with, in stretches of the wall; -1 where it is open.
    static int GrownShut(int sx, int sy)
    {
        double much = 0.72 * Noise.VNoise(sx / 40.0, sy / 31.0, 0x9C71) + 0.28 * Noise.VNoise(sx / 15.0, sy / 15.0, 0x9C72) - 0.46;
        return much <= 0 ? -1 : Math.Clamp((int)Math.Round(1.5 + 1.7 * Math.Min(1, much / 0.05) + 1.8 * (Noise.VNoise(sx / 3.4, sy / 3.4, 0x9C73) - 0.5)), 1, 5);
    }

    /// <summary>
    /// The look of the rock at the top of a wall's face, at a place along it: that of the lump the place is
    /// in. The top above a face asks here, so that a kind of rock runs up over the front edge of a block and
    /// does not stop at the line where the face ends.
    /// </summary>
    static WallLook LookAlongFace(in Around a, int tx, int ty, ushort own, int sx)
    {
        Rock(a, ty, sx, Hash.Below(ty, 0, 0xFA5E, LumpHeight), Hash.Mix(ty, 0xFACE), out _, out int middle);
        int home = Num.FloorDiv(middle, TS);
        return home != tx && a.IsFaced(home, ty) ? RockLook(a.Wall(home, ty), own) : TerrainLooks.Wall(own);
    }

    // The rock at a place on a face: which tone, from 1 (shade) to 3 (light) before the face's own zones are
    // added, whether the place is in the dark gap between two lumps, and where the middle of its lump is.
    //
    // Lumps are the cells round points scattered one to a square of a grid, each row of squares set half a
    // square along from the last, as stones are laid. A place belongs to the nearest point. The gap between
    // two lumps is the pixels within a pixel of the line where their points are equally far, so it is two
    // pixels wide and widens where three lumps meet.
    //
    // A lump is flat: one tone of its own, a tone lighter over its upper left where the light catches it, and
    // a tone darker over its lower part. It has no bevel, so a face is a few large shapes and not a net of lines.
    //
    // A lump has its middle on a face of this row of walls: a point that falls on open ground, past the end of
    // the wall, makes no lump, and the lumps beside it fill its place. So the end of a wall is the rounded
    // side of whole lumps and never a lump cut through, and a block alone has a few lumps of its own.
    static int Rock(in Around a, int ty, int x, int y, int salt, out bool gap, out int middle)
    {
        const int lw = LumpWidth, lh = LumpHeight, jitterX = lw / 2 - 2, jitterY = lh / 2 - 2;
        int row = Num.FloorDiv(y, lh);
        int d1 = int.MaxValue, d2 = int.MaxValue, x1 = 0, y1 = 0, x2 = 0, y2 = 0;
        uint h1 = 0;
        for (int j = row - 1; j <= row + 1; j++)
        {
            int along = (j & 1) != 0 ? lw / 2 : 0;
            int column = Num.FloorDiv(x - along, lw);
            for (int i = column - 1; i <= column + 1; i++)
            {
                uint h = Hash.Bits(i, j, salt);
                int px = i * lw + along + lw / 2 + (int)((h & 0xFF) * (uint)(2 * jitterX + 1) >> 8) - jitterX;
                int py = j * lh + lh / 2 + (int)(((h >> 8) & 0xFF) * (uint)(2 * jitterY + 1) >> 8) - jitterY;
                if (!a.IsFaced(Num.FloorDiv(px, TS), ty)) continue;
                int dx = x - px, dy = y - py, d = dx * dx + dy * dy;
                if (d < d1)
                {
                    (d2, x2, y2) = (d1, x1, y1);
                    (d1, x1, y1, h1) = (d, px, py, h);
                }
                else if (d < d2) (d2, x2, y2) = (d, px, py);
            }
        }

        // How far the place is from the line between its lump and the next, in pixels, is (d2 − d1) / 2D,
        // where D is how far apart the two points are.
        if (d1 == int.MaxValue)
        {
            // No point falls on this wall at all: it is one lump.
            (gap, middle) = (false, x);
            return 2;
        }
        long between = d2 == int.MaxValue ? long.MaxValue / 2 : d2 - d1, ex = x2 - x1, ey = y2 - y1, apart = ex * ex + ey * ey;
        gap = between < int.MaxValue && between * between < 4 * apart;
        middle = x1;
        int tone = 2 + (int)((h1 >> 16) % 7) switch { 0 => -1, 5 or 6 => 1, _ => 0 };
        int across = x - x1, down = y - y1;
        if (2 * (across + 2 * down) < -(lw + lh) / 2) tone += 1;   // its upper left catches the light
        else if (down * 3 > lh) tone -= 1;                        // its lower part is in its own shade
        return tone;
    }
}
