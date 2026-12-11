// A wall's front face and cap: the one part of the terrain that stands. The hub is TerrainPainter.cs.
//
// A face is a tile wide and a tile and the cap high. It is rock: a few large lumps with dark gaps between
// them, each lump flat, lighter over its upper left and darker over its lower part, and the whole face darker
// towards its top, where it falls away into the dark of the wall's top. The lumps come from the wall's place
// in the world, so they run on from one face into the next with no seam, and a row of walls never repeats.
//
// Its outline is ragged: the top rises and falls, a free end is rounded and uneven, and here and there the
// foot lets the dark under it show. Every pixel is wholly there or wholly not, as the standing pass needs.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>The size of one face's picture: a tile wide, and a tile and the cap high.</summary>
    public const int FaceWidth = TS, FaceHeight = Look.WallRise;

    /// <summary>
    /// Paints the faces of the walls among the tiles from (tx0, ty0) to (tx1, ty1) into a picture in which
    /// the tile (originTx, originTy) has its cell at (0, 0). A cell is FaceWidth by FaceHeight; the cell of a
    /// tile with no face is cleared.
    /// </summary>
    public static void PaintFaces(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1)
    {
        int cells = Around.Cells(tx0, ty0, tx1, ty1);
        ushort[] tiles = System.Buffers.ArrayPool<ushort>.Shared.Rent(cells * 2);
        try
        {
            var around = new Around(world, tx0, ty0, tx1, ty1, tiles.AsSpan(0, cells), tiles.AsSpan(cells, cells));
            Span<uint> pixels = into.Edit();
            for (int ty = ty0; ty <= ty1; ty++)
            {
                for (int tx = tx0; tx <= tx1; tx++)
                {
                    Span<uint> cell = pixels[(((ty - originTy) * FaceHeight) * into.Width + (tx - originTx) * FaceWidth)..];
                    ushort wall = around.Wall(tx, ty);
                    if (wall == Tiles.None || around.IsWall(tx, ty + 1))
                    {
                        for (int v = 0; v < FaceHeight; v++) cell.Slice(v * into.Width, FaceWidth).Clear();
                        continue;
                    }
                    Face(TerrainLooks.Wall(wall), tx, ty, !around.IsWall(tx - 1, ty), !around.IsWall(tx + 1, ty), cell, into.Width);
                }
            }
        }
        finally
        {
            System.Buffers.ArrayPool<ushort>.Shared.Return(tiles);
        }
    }

    /// <summary>One face alone, as a picture of its own: for review sheets and the art lab.</summary>
    public static PixelCanvas FaceAlone(World world, int tx, int ty)
    {
        var picture = new PixelCanvas(FaceWidth, FaceHeight);
        PaintFaces(world, picture, tx, ty, tx, ty, tx, ty);
        return picture;
    }

    static void Face(WallLook look, int tx, int ty, bool freeWest, bool freeEast, Span<uint> cell, int stride)
    {
        Span<uint> tones = [Pack(look.Crack), Pack(look.Shade), Pack(look.Mid), Pack(look.Light), Pack(look.Glint)];
        int salt = Hash.Mix(ty, 0xFACE);
        int phase = Hash.Below(ty, 0, 0xFA5E, look.LumpHeight);
        for (int i = 0; i < FaceWidth; i++)
        {
            int wx = tx * TS + i;
            // How many rows are clear at the top of this column: the top rises and falls, and a free end is rounded.
            int clear = (Noise.Lattice(wx, ty * 57, 2, 0xCA9) * 4) >> 8;
            if (freeWest) clear += i == 0 ? 2 : i == 1 ? 1 : 0;
            if (freeEast) clear += i == FaceWidth - 1 ? 2 : i == FaceWidth - 2 ? 1 : 0;

            for (int v = 0; v < FaceHeight; v++)
            {
                uint colour = 0;
                bool inside = v >= clear
                    && !(freeWest && i < Hash.Below(tx * 2, ty * 64 + (v >> 1), 0x51DE, 3))
                    && !(freeEast && FaceWidth - 1 - i < Hash.Below(tx * 2 + 1, ty * 64 + (v >> 1), 0x51DE, 3));
                if (inside)
                {
                    int tone = Rock(look, wx, v + phase, salt, out bool crack);
                    // The foot is uneven: cracks open onto the floor, and here and there a pixel is missing.
                    bool gap = (v == FaceHeight - 1 && (crack || Hash.Below(wx, ty, 0xF00D, 100) < 16))
                        || (v == FaceHeight - 2 && crack && Hash.Below(wx, ty, 0xF00E, 100) < 45);
                    if (!gap)
                    {
                        if (crack) tone = 0;
                        else
                        {
                            // The top of a face falls away into the dark of the wall's top; nothing up there catches light.
                            if (v < clear + 2) tone -= 1;
                            if (v < Look.CapH - 1) tone -= 1;
                            int speck = Hash.Below(wx, ty * 64 + v, 0x5EC, 100);
                            if (speck < 2) tone += 1;
                            else if (speck < 4) tone -= 1;
                            tone = Math.Clamp(tone, 1, 4);
                        }
                        colour = tones[tone];
                    }
                }
                cell[v * stride + i] = colour;
            }
        }
    }

    // The rock at a place on a face: which tone, from 1 (shade) to 3 (light) before the face's own zones are
    // added, and whether the place is in the dark gap between two lumps.
    //
    // Lumps are the cells round points scattered one to a square of a grid, each row of squares set half a
    // square along from the last, as stones are laid. A place belongs to the nearest point. The gap between
    // two lumps is the pixels within a pixel of the line where their points are equally far, so it is two
    // pixels wide and widens where three lumps meet.
    //
    // A lump is flat: one tone of its own, a tone lighter over its upper left where the light catches it, and
    // a tone darker over its lower part. It has no bevel, so a face is a few large shapes and not a net of lines.
    static int Rock(WallLook look, int x, int y, int salt, out bool crack)
    {
        int lw = look.LumpWidth, lh = look.LumpHeight;
        int jitterX = lw / 2 - 2, jitterY = lh / 2 - 2;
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
        long gap = d2 - d1, ex = x2 - x1, ey = y2 - y1, apart = ex * ex + ey * ey;
        crack = gap * gap < 4 * apart;
        int tone = 2 + (int)((h1 >> 16) % 7) switch { 0 => -1, 5 or 6 => 1, _ => 0 };
        int across = x - x1, down = y - y1;
        if (2 * (across + 2 * down) < -(lw + lh) / 2) tone += 1;   // its upper left catches the light
        else if (down * 3 > lh) tone -= 1;                        // its lower part is in its own shade
        return tone;
    }
}
