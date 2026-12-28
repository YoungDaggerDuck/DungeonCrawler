// A wall's picture: its top, and its front face if it has one. Walls are what stands of the terrain.
// The hub is TerrainPainter.cs; this file is the walls' own hub.
//   TerrainPainter.Shape.cs   the shape of the rock: rounded corners, the sway of its outline, its stones
//   TerrainPainter.Tops.cs    a wall's top: half a tile of stones from every edge, then the black
//   TerrainPainter.Faces.cs   a wall's front face: a few large lumps of rock
//   TerrainPainter.Ore.cs     ore in the rock's own blocks, on its front and on its top
//   TerrainPainter.Built.cs   a wall that is built, top and face
//   TerrainPainter.Columns.cs basalt in columns: a wall drawn column by column
//   TerrainPainter.Rock.cs    rock that is painted as one, from its top down its front: deeprock, sandstone, marble
//   TerrainPainter.Slate.cs   slate, a stack of plates
//   TerrainPainter.Patches.cs the walls of the Blushgrove's house, a picture to each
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
// Rock is made of stones, and a stone is of the kind of wall that stands where its middle is. So where two
// kinds of wall meet there is no seam along the tiles' edge: the stones of the one lie among the stones of
// the other (decision 0022).
//
// Every pixel is wholly there or wholly not, as the cut-out depth mode needs.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>The size of one wall's picture: a tile wide; the band of top that shows above a face, and the face, high.</summary>
    public const int BlockWidth = TS, BlockHeight = Look.BlockHigh;

    /// <summary>
    /// Paints the walls among the tiles from (tx0, ty0) to (tx1, ty1) into a picture in which the tile
    /// (originTx, originTy) has its cell at (0, 0). A cell is BlockWidth by BlockHeight; the cell of a tile
    /// with no wall is cleared. `glow`, if there is one, is as large, and takes what of the walls shines by itself.
    /// </summary>
    public static void PaintWalls(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1, PixelCanvas? glow = null)
    {
        int cells = Around.Cells(tx0, ty0, tx1, ty1);
        ushort[] tiles = System.Buffers.ArrayPool<ushort>.Shared.Rent(cells * 2);
        try
        {
            var around = new Around(world, tx0, ty0, tx1, ty1, tiles.AsSpan(0, cells), tiles.AsSpan(cells, cells));
            Span<uint> pixels = into.Edit(), shining = glow == null ? default : glow.Edit();
            for (int ty = ty0; ty <= ty1; ty++)
            {
                for (int tx = tx0; tx <= tx1; tx++)
                {
                    int from = ((ty - originTy) * BlockHeight) * into.Width + (tx - originTx) * BlockWidth;
                    Span<uint> cell = pixels[from..], shines = shining.IsEmpty ? default : shining[from..];
                    ushort wall = around.Wall(tx, ty);
                    for (int v = 0; v < BlockHeight; v++) cell.Slice(v * into.Width, BlockWidth).Clear();
                    for (int v = 0; v < BlockHeight && !shines.IsEmpty; v++) shines.Slice(v * into.Width, BlockWidth).Clear();
                    if (wall is Tiles.None or Unknown) continue;
                    bool faced = !around.IsWall(tx, ty + 1);
                    if (wall == Tiles.GroveWall || Tiles.IsTavernWall(wall))
                    {
                        PatchWall(world, wall, tx, ty, cell, into.Width);
                        continue;
                    }
                    if (TerrainLooks.Wall(wall).Columns is { } columns)
                    {
                        ColumnWall(world, around, tx, ty, wall, columns, faced, cell, shines, into.Width);
                        continue;
                    }
                    if (TerrainLooks.Wall(wall).Built is { } built)
                    {
                        BuiltWall(around, tx, ty, built, faced, cell, into.Width);
                        continue;
                    }
                    OfRock(around, tx, ty, wall, faced, cell, into.Width);
                    Joined(around, tx, ty, wall, faced, cell, into.Width);
                }
            }
        }
        finally
        {
            System.Buffers.ArrayPool<ushort>.Shared.Return(tiles);
        }
    }

    // A wall's cell painted as one rock or another: its own, or, near where it meets another, that one's (Joined).
    static void OfRock(in Around a, int tx, int ty, ushort wall, bool faced, Span<uint> cell, int stride)
    {
        WallLook look = TerrainLooks.Wall(wall);
        if (look.Rock != null) RockWall(a, tx, ty, look, faced, cell, stride);
        else if (look.Slate != null)
        {
            SlateWall(a, tx, ty, look, faced, cell, stride);
            if (faced && ObjectArt.InWall(wall, tx, ty) is { } shell) Pressed(shell, cell[(Look.TopRise * stride)..], stride);
        }
        else
        {
            Top(a, tx, ty, wall, faced, cell, stride);
            if (faced)
            {
                Face(a, tx, ty, wall, cell[(Look.TopRise * stride)..], stride);
                Hangs(a, tx, ty, wall, cell, stride);
                Damp(a, tx, ty, wall, cell[(Look.TopRise * stride)..], stride);
            }
            if (Tiles.IsOre(wall)) OreIn(tx, ty, wall, faced, cell, stride);
        }
        Tidy(cell, stride, faced ? BlockHeight : TS, Opens(a, tx, ty), Pack(look.Crack));
    }

    // A shell in the front of a wall (decision 0182), laid over it: its own pixels, and round them the edge of the stone, darker or lighter. None of it where the wall itself is not.
    static void Pressed(PixelCanvas shell, Span<uint> face, int stride)
    {
        for (int v = 0; v < TS; v++)
            for (int lx = 0; lx < TS; lx++)
                if (shell.GetPixel(lx, v) is { A: > 0 } c && face[v * stride + lx] is not 0 and var under) face[v * stride + lx] = Pack(c.A == 255 ? c : Palette.Between(Rgba.Unpack(under), c.WithAlpha(255), c.A / 255.0));
    }

    // Where a wall meets one of another rock, and either is painted as one rock (rock of stones has its stones lie among each other: decision 0022), the line between them winds by some pixels to either side of the tiles'. What lies over the line in this
    // wall's cell is painted as the other's.
    static void Joined(in Around a, int tx, int ty, ushort own, bool faced, Span<uint> cell, int stride)
    {
        bool stones = TerrainLooks.Wall(own).OfStones;
        ushort north = Other(a.Wall(tx, ty - 1), own, stones), south = faced ? Tiles.None : Other(a.Wall(tx, ty + 1), own, stones), west = Other(a.Wall(tx - 1, ty), own, stones), east = Other(a.Wall(tx + 1, ty), own, stones);
        if ((north | south | west | east) == Tiles.None) return;
        int rows = faced ? BlockHeight : TS, x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        Span<uint> other = stackalloc uint[BlockWidth * BlockHeight];
        ushort painted = Tiles.None;
        // In turn, so that a cell is painted once for each rock beside it.
        foreach (ushort kind in (ReadOnlySpan<ushort>)[north, south, west, east])
        {
            if (kind == Tiles.None || kind == painted) continue;
            painted = kind;
            other.Clear();
            OfRock(a, tx, ty, kind, faced, other, BlockWidth);
            for (int v = 0; v < rows; v++)
                for (int lx = 0; lx < TS; lx++)
                {
                    int wx = x0 + lx, wy = y0 + v;
                    bool over = kind == north && v < Winds(wx, ty, 0x9C61) || kind == south && v >= TS + Winds(wx, ty + 1, 0x9C61) || kind == west && lx < Winds(wy, tx, 0x9C62) || kind == east && lx >= TS + Winds(wy, tx + 1, 0x9C62);
                    if (over && other[v * TS + lx] != 0 && cell[v * stride + lx] != 0) cell[v * stride + lx] = other[v * TS + lx];
                }
        }
    }

    // The rock beside a wall that it is not to meet along the tiles' line; None if there is none.
    static ushort Other(ushort beside, ushort own, bool stones)
    {
        if (beside is Tiles.None or Unknown || beside == own) return Tiles.None;
        WallLook look = TerrainLooks.Wall(beside);
        if (ReferenceEquals(look, TerrainLooks.Wall(own))) return Tiles.None; // the same rock, with a shell in it or crystals out of it
        return look.Built != null || look.Columns != null || stones && look.OfStones ? Tiles.None : beside;
    }

    // How far the line between two rocks lies past the tiles' line, at a place along it: five pixels either way at the most.
    static int Winds(int along, int line, int salt) => (int)Math.Round(9.0 * (Noise.VNoise(along / 7.0, line * 3.7, salt) - 0.5) + 3.0 * (Noise.VNoise(along / 3.0, line * 5.3, salt + 1) - 0.5));

    // The front of a rock that water runs down (Tiles.SpringWall, decision 0176), and of the rock beside it for some pixels: dark and wet. The water itself is the client's, and moves (Rendering/Scene.Springs.cs).
    static void Damp(in Around a, int tx, int ty, ushort wall, Span<uint> face, int stride)
    {
        const double reach = 7, most = 0.42;
        bool own = wall == Tiles.SpringWall, west = a.Wall(tx - 1, ty) == Tiles.SpringWall && a.IsFaced(tx - 1, ty), east = a.Wall(tx + 1, ty) == Tiles.SpringWall && a.IsFaced(tx + 1, ty);
        if (!own && !west && !east) return;
        for (int lx = 0; lx < TS; lx++)
        {
            double far = own ? 0 : Math.Min(west ? lx + 0.5 : reach, east ? TS - lx - 0.5 : reach), k = most * Math.Max(0, 1 - far / reach);
            if (k <= 0) continue;
            for (int v = 0; v < TS; v++)
                if (face[v * stride + lx] is not 0 and var p) face[v * stride + lx] = Pack(Palette.Between(Rgba.Unpack(p), new Rgba(20, 36, 42), k));
        }
    }

    // No pixel of a wall's outline stands alone, and no pixel is missing alone. One with nothing of the wall
    // on three sides of it is taken away; a gap of one pixel with the wall on all four sides is filled with
    // the wall's darkest tone. Past an edge of the cell the wall goes on if a wall stands on that side and
    // not if the side is open, so what is done never depends on the picture of the cell next door. Taking
    // one pixel away can leave the next alone, so it is gone through until nothing changes.
    static void Tidy(Span<uint> cell, int stride, int rows, int opens, uint crack)
    {
        bool west = (opens & West) == 0, east = (opens & East) == 0, north = (opens & North) == 0, south = (opens & South) == 0;
        for (bool changed = true; changed;)
        {
            changed = false;
            for (int v = 0; v < rows; v++)
            {
                for (int lx = 0; lx < BlockWidth; lx++)
                {
                    int beside = (lx == 0 ? west : cell[v * stride + lx - 1] != 0) ? 1 : 0;
                    beside += (lx == BlockWidth - 1 ? east : cell[v * stride + lx + 1] != 0) ? 1 : 0;
                    beside += (v == 0 ? north : cell[(v - 1) * stride + lx] != 0) ? 1 : 0;
                    beside += (v == rows - 1 ? south : cell[(v + 1) * stride + lx] != 0) ? 1 : 0;
                    if (cell[v * stride + lx] != 0 ? beside <= 1 : beside == 4)
                    {
                        cell[v * stride + lx] = cell[v * stride + lx] != 0 ? 0 : crack;
                        changed = true;
                    }
                }
            }
        }
    }

    /// <summary>One wall alone, as a picture of its own: for review sheets and the art lab.</summary>
    public static PixelCanvas BlockAlone(World world, int tx, int ty)
    {
        var picture = new PixelCanvas(BlockWidth, BlockHeight);
        PaintWalls(world, picture, tx, ty, tx, ty, tx, ty);
        return picture;
    }

    // The look of the rock at a tile: that of the wall that stands there, or `own`, the look of the wall
    // being painted, if none does. A stone takes the look of the tile its middle is in.
    static WallLook LookAt(in Around a, int tx, int ty, ushort own)
    {
        return RockLook(a.Wall(tx, ty), own);
    }

    // The look of a wall's rock, or `own` if it is no wall, or one whose stones do not lie among others: what is built, columns, rock that is one.
    static WallLook RockLook(ushort wall, ushort own)
    {
        WallLook look = TerrainLooks.Wall(wall is Tiles.None or Unknown ? own : wall);
        return look.OfStones ? look : TerrainLooks.Wall(own);
    }
}
