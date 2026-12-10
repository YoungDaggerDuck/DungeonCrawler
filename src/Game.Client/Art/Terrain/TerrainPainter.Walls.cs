// A wall's picture: its top, and its front face if it has one. Walls are what stands of the terrain.
// The hub is TerrainPainter.cs.
//
// A wall's picture is a tile wide and BlockHeight high, and is drawn with its first row Look.TopRise above the
// wall's own tile (docs/decisions/0021-walls-are-blocks.md):
//
//   a wall with a wall south of it     rows 0 to 15 are its top, the whole square; the rest is clear, and the
//                                      top of the wall south of it shows there
//   a wall with open ground south      rows 0 to 7 are the far half of its top: the band that shows above its
//                                      face. Rows 8 to 23 are the face, which stands on the wall's own tile
//                                      and covers the near half of the top.
//
// A top is dark, for what is inside rock is not seen, with a lit rim of the wall's own stone along each edge
// that meets open ground. Above a face the band has a rim along the face too, the block's front edge. So a
// block alone shows a ring of rim round a dark middle, and a wall of a room shows its face with a lit edge
// above it and dark beyond. Where a top meets open ground its outline is ragged: it draws back a pixel or two.
//
// A face is rock: a few large lumps with dark gaps between them, each lump flat, lighter over its upper left
// and darker over its lower part. The lumps come from the wall's place in the world, so they run on from one
// face into the next with no seam, and a row of walls never repeats. A free end of a face is uneven, and here
// and there the foot lets the dark under it show.
//
// Every pixel is wholly there or wholly not, as the standing pass needs.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>The size of one wall's picture: a tile wide; the band of top that shows above a face, and the face, high.</summary>
    public const int BlockWidth = TS, BlockHeight = Look.BlockHigh;

    // Widths of a top's lit rim, in eighths of a pixel.
    const int RimNarrow = 32, RimSpread = 16; // along open ground it is from 4 to 6 pixels wide; a third less where the ground is north of the wall
    const int LipNarrow = 32, LipSpread = 8;  // above the wall's own face it is 4 or 5: the lip
    const int ThinLip = 20;                   // but 3 where open ground is north of the wall too,
    const int BandNorthRim = 24;              // and 3 along that far edge, so that a block alone keeps a dark middle and no more

    /// <summary>
    /// Paints the walls among the tiles from (tx0, ty0) to (tx1, ty1) into a picture in which the tile
    /// (originTx, originTy) has its cell at (0, 0). A cell is BlockWidth by BlockHeight; the cell of a tile
    /// with no wall is cleared.
    /// </summary>
    public static void PaintWalls(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1)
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
                    Span<uint> cell = pixels[(((ty - originTy) * BlockHeight) * into.Width + (tx - originTx) * BlockWidth)..];
                    ushort wall = around.Wall(tx, ty);
                    for (int v = 0; v < BlockHeight; v++) cell.Slice(v * into.Width, BlockWidth).Clear();
                    if (wall is Tiles.None or Unknown) continue;
                    WallLook look = TerrainLooks.Wall(wall);
                    bool faced = !around.IsWall(tx, ty + 1);
                    Top(around, tx, ty, look, faced, cell, into.Width);
                    if (faced) Face(look, tx, ty, !around.IsWall(tx - 1, ty), !around.IsWall(tx + 1, ty), cell[(Look.TopRise * into.Width)..], into.Width);
                }
            }
        }
        finally
        {
            System.Buffers.ArrayPool<ushort>.Shared.Return(tiles);
        }
    }

    /// <summary>One wall alone, as a picture of its own: for review sheets and the art lab.</summary>
    public static PixelCanvas BlockAlone(World world, int tx, int ty)
    {
        var picture = new PixelCanvas(BlockWidth, BlockHeight);
        PaintWalls(world, picture, tx, ty, tx, ty, tx, ty);
        return picture;
    }

    // ---- The top ----

    // The rows of a wall's top that show: the whole square, or the far half above a face.
    static void Top(in Around a, int tx, int ty, WallLook look, bool faced, Span<uint> cell, int stride)
    {
        int rows = faced ? Look.TopRise : TS;
        uint dark = Pack(Palette.Void);

        // The open ground the top meets. Above a face only what is beside and beyond the band counts: its
        // near edge is the face's, and has the lip.
        Span<Near> open = stackalloc Near[8];
        int opens = 0;
        for (int oy = -1; oy <= (faced ? 0 : 1); oy++)
            for (int ox = -1; ox <= 1; ox++)
                if ((ox != 0 || oy != 0) && !a.IsWall(tx + ox, ty + oy)) open[opens++] = new Near(ox, oy, 0, 0);

        int lip = faced && !a.IsWall(tx, ty - 1) ? ThinLip : LipNarrow;
        for (int v = 0; v < rows; v++)
        {
            Span<uint> row = cell.Slice(v * stride, BlockWidth);
            if (opens == 0 && !faced)
            {
                row.Fill(dark); // deep in the rock: all dark
                continue;
            }
            for (int lx = 0; lx < BlockWidth; lx++)
            {
                int wx = tx * TS + lx, wy = ty * TS + v;
                int nearest = 255;
                bool north = false;
                for (int k = 0; k < opens; k++)
                {
                    int d = Distance(lx, v, open[k].Ox, open[k].Oy);
                    if (d < nearest) (nearest, north) = (d, open[k].Oy < 0 && open[k].Ox == 0);
                }

                uint colour = dark;
                if (nearest < 255)
                {
                    // The outline is ragged: the top draws back from open ground by up to two pixels.
                    int back = Wobble.Bulge(wx, wy) * 2 / 3;
                    if (nearest < back) continue; // clear: what is behind shows
                    int width = RimNarrow + Wobble.Drift(wx, wy) * RimSpread / 256;
                    if (north) width = faced ? BandNorthRim : width * 2 / 3;
                    colour = Rim(look, nearest - back, width, wx, wy);
                }
                if (faced && colour == dark)
                {
                    // The lip: the rim along the wall's own face, measured up from the band's last row.
                    int up = (2 * (rows - 1 - v) + 1) * 4;
                    colour = Rim(look, up, lip + Wobble.Drift(wx, wy) * LipSpread / 256, wx, wy);
                }
                row[lx] = colour;
            }
        }
    }

    // The colour of a wall's top at a depth in from an edge, in eighths of a pixel: a lit edge, a band of the
    // wall's rim tones as wide as is asked, then a last pixel of the wall's darkest tone breaking up into
    // the dark, so that the rim fades and does not end in a saw's edge.
    static uint Rim(WallLook look, int depth, int width, int wx, int wy)
    {
        if (depth >= width) return Pack(Palette.Void);
        int chance = Hash.Below(wx, wy >> 1, 0x71A, 100); // the same for two pixels one above the other: short streaks
        if (depth < 9) return Pack(chance < 72 ? look.RimLight : look.RimDark);
        if (depth >= width - 9) return Pack(Hash.Below(wx, wy, 0x71B, 100) < 40 ? Palette.Void : look.Crack);
        if (depth >= width - 17) return Pack(chance < 12 ? look.RimLight : chance < 78 ? look.RimDark : look.Crack);
        return Pack(chance < 26 ? look.RimLight : look.RimDark);
    }

    // ---- The face ----

    // A face is a tile square. `cell` starts at its first row.
    static void Face(WallLook look, int tx, int ty, bool freeWest, bool freeEast, Span<uint> cell, int stride)
    {
        Span<uint> tones = [Pack(look.Crack), Pack(look.Shade), Pack(look.Mid), Pack(look.Light), Pack(look.Glint)];
        int salt = Hash.Mix(ty, 0xFACE);
        int phase = Hash.Below(ty, 0, 0xFA5E, look.LumpHeight);
        for (int i = 0; i < BlockWidth; i++)
        {
            int wx = tx * TS + i;
            for (int v = 0; v < TS; v++)
            {
                uint colour = 0;
                // A free end is uneven, a pixel or two, and rounded where it meets the top.
                int inWest = i, inEast = BlockWidth - 1 - i;
                bool inside = !(freeWest && (inWest < Hash.Below(tx * 2, ty * 64 + (v >> 1), 0x51DE, 3) || (v == 0 && inWest == 0)))
                    && !(freeEast && (inEast < Hash.Below(tx * 2 + 1, ty * 64 + (v >> 1), 0x51DE, 3) || (v == 0 && inEast == 0)));
                if (inside)
                {
                    int tone = Rock(look, wx, v + phase, salt, out bool crack);
                    // The foot is uneven: cracks open onto the floor, and here and there a pixel is missing.
                    bool gap = (v == TS - 1 && (crack || Hash.Below(wx, ty, 0xF00D, 100) < 16))
                        || (v == TS - 2 && crack && Hash.Below(wx, ty, 0xF00E, 100) < 45);
                    if (!gap)
                    {
                        if (crack) tone = 0;
                        else
                        {
                            // Under the lip the face is in the lip's shade, a row deep.
                            if (v == 0) tone -= 1;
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
