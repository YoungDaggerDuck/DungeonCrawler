// A wall's picture: its top, and its front face if it has one. Walls are what stands of the terrain.
// The hub is TerrainPainter.cs; this file is the walls' own hub.
//   TerrainPainter.Shape.cs   the shape of the rock: rounded corners, the sway of its outline, its stones
//   TerrainPainter.Tops.cs    a wall's top: a worn edge, then the black
//   TerrainPainter.Carving.cs the front of natural rock, carved, and how that becomes a picture and its relief
//   TerrainPainter.Mass.cs    the front of stone and of dirt: blocks of one mass that has broken
//   TerrainPainter.Faces.cs   the front of all other rock: a few large lumps
//   TerrainPainter.Foot.cs    how rock stands in the ground: what the ground before it does
//   TerrainPainter.Ore.cs     ore in the rock's own blocks, on its front and on its top
//   TerrainPainter.Built.cs   a wall that is built, top and face
//   TerrainPainter.Columns.cs basalt in columns: a wall drawn column by column
//   TerrainPainter.Rock.cs    rock that is painted as one, from its top down its front: deeprock, sandstone, marble
//   TerrainPainter.Slate.cs   slate, a stack of plates
//   TerrainPainter.Patches.cs the walls of the Blushgrove's house, a picture to each
//
// A wall's picture is a tile wide and BlockHeight high, and is drawn with its first row Look.TopRise above the wall's own tile (docs/decisions/0021-walls-are-blocks.md, 0190):
//
//   a wall with a wall south of it     rows 0 to 15 are its top, the whole square; the rest is clear, and the top of the wall south of it shows there
//   a wall with open ground south      its first rows are the far part of its top, what shows of it over its front: 8 of what is built and of basalt in columns, 4 of natural rock, whose fronts are higher. Then comes the front, to row 23, the last of the wall's own tile. And rows 24 to 26 are for what
//                                      lies at the foot of natural rock, half sunk in the ground before it
//
// Beside the picture goes its relief, a cell to a pixel: which way each pixel faces, and how much of the light gets to it (Relief.cs, decision 0190). What was drawn with its light in it says so, and is left as it is, or changed a little by the side the light comes from. Whoever has no light to lay on a wall
// asks for the picture alone, and gets it as it is in plain light.
//
// Rock is made of stones, and a stone is of the kind of wall that stands where its middle is. So where two kinds of wall meet there is no seam along the tiles' edge: the stones of the one lie among the stones of the other (decision 0022). Stone and dirt are each one mass, and where one of them meets another
// rock the line between them winds (Joined).
//
// Every pixel is wholly there or wholly not, as the cut-out depth mode needs.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>The size of one wall's picture: a tile wide; what shows of its top over its front, the front, and what lies at its foot, high.</summary>
    public const int BlockWidth = TS, BlockHeight = Look.BlockHigh + Look.FootOver;

    /// <summary>
    /// Paints the walls among the tiles from (tx0, ty0) to (tx1, ty1) into a picture in which the tile
    /// (originTx, originTy) has its cell at (0, 0). A cell is BlockWidth by BlockHeight; the cell of a tile
    /// with no wall is cleared. `glow`, if there is one, is as large, and takes what of the walls shines by itself;
    /// `relief` is too, and takes how each pixel faces. With none the picture is as it looks in plain light.
    /// </summary>
    public static void PaintWalls(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1, PixelCanvas? glow = null, ReliefCanvas? relief = null)
    {
        int cells = Around.Cells(tx0, ty0, tx1, ty1);
        ushort[] tiles = System.Buffers.ArrayPool<ushort>.Shared.Rent(cells * 2);
        try
        {
            var around = new Around(world, tx0, ty0, tx1, ty1, tiles.AsSpan(0, cells), tiles.AsSpan(cells, cells));
            Span<uint> pixels = into.Edit(), shining = glow == null ? default : glow.Edit(), forms = relief == null ? default : relief.Cells;
            // Each wall is painted apart and then laid in its place.
            Span<uint> cell = stackalloc uint[BlockWidth * BlockHeight], form = stackalloc uint[BlockWidth * BlockHeight], shines = shining.IsEmpty ? default : stackalloc uint[BlockWidth * BlockHeight];
            for (int ty = ty0; ty <= ty1; ty++)
            {
                for (int tx = tx0; tx <= tx1; tx++)
                {
                    int from = (ty - originTy) * BlockHeight * into.Width + (tx - originTx) * BlockWidth;
                    ushort wall = around.Wall(tx, ty);
                    cell.Clear();
                    shines.Clear();
                    if (wall is not (Tiles.None or Unknown)) Wall(world, around, tx, ty, wall, cell, form, shines);
                    for (int v = 0; v < BlockHeight; v++)
                    {
                        Span<uint> row = cell.Slice(v * BlockWidth, BlockWidth), its = form.Slice(v * BlockWidth, BlockWidth);
                        if (relief == null)
                            for (int lx = 0; lx < BlockWidth; lx++) row[lx] = Relief.Plain(its[lx], row[lx]);
                        else its.CopyTo(forms[(from + v * into.Width)..]);
                        row.CopyTo(pixels[(from + v * into.Width)..]);
                        if (!shines.IsEmpty) shines.Slice(v * BlockWidth, BlockWidth).CopyTo(shining[(from + v * into.Width)..]);
                    }
                }
            }
        }
        finally
        {
            System.Buffers.ArrayPool<ushort>.Shared.Return(tiles);
        }
    }

    // One wall, whatever it is, into a cell a tile wide that is clear, and its relief.
    static void Wall(World world, in Around a, int tx, int ty, ushort wall, Span<uint> cell, Span<uint> form, Span<uint> shines)
    {
        WallLook look = TerrainLooks.Wall(wall);
        bool faced = !a.IsWall(tx, ty + 1);
        // As it was drawn, unless its painter says more.
        int front = (!faced ? BlockHeight : look.Natural ? BandHigh : Look.TopRise) * BlockWidth;
        form[..front].Fill(Relief.Flat);
        form[front..].Fill(Relief.FlatFront);
        if (wall == Tiles.GroveWall || Tiles.IsTavernWall(wall)) PatchWall(world, wall, tx, ty, cell, BlockWidth);
        else if (look.Columns is { } columns) ColumnWall(world, a, tx, ty, wall, columns, faced, cell, form, shines, BlockWidth);
        else if (look.Built is { } built) BuiltWall(a, tx, ty, built, faced, cell, BlockWidth);
        else
        {
            OfRock(a, tx, ty, wall, faced, cell, form);
            Joined(a, tx, ty, wall, faced, cell, form);
            if (faced && wall == Tiles.GillrockWall) ShelvesInFront(tx, ty, cell, shines, BlockWidth);
            if (faced && wall == Tiles.IceWall && InIce.Of(world.GetState(TileLayer.Wall, tx, ty)) is var held and not Items.None) InTheIce(held, cell, BlockWidth);
        }
    }

    // A wall's cell painted as one rock or another: its own, or, near where it meets another, that one's (Joined).
    static void OfRock(in Around a, int tx, int ty, ushort wall, bool faced, Span<uint> cell, Span<uint> form)
    {
        const int stride = BlockWidth;
        WallLook look = TerrainLooks.Wall(wall);
        if (look.Rock != null)
        {
            RockWall(a, tx, ty, look, faced, cell, form, stride);
            if (Tiles.IsOre(wall))
            {
                if (faced) CarvedInFront(tx, ty, TerrainLooks.Ore(wall), cell, form, stride);
                OreInTop(a, tx, ty, wall, faced, cell, form, stride);
            }
            if (faced) Damp(a, tx, ty, cell[(Look.TopRise * stride)..], stride);
        }
        else if (look.Slate != null)
        {
            SlateWall(a, tx, ty, look, faced, cell, form, stride);
            if (Tiles.IsOre(wall))
            {
                if (faced) CarvedInFront(tx, ty, TerrainLooks.Ore(wall), cell, form, stride);
                OreInTop(a, tx, ty, wall, faced, cell, form, stride);
            }
            if (faced && ObjectArt.InWall(wall, tx, ty) is { } shell) Pressed(shell, cell[(Look.TopRise * stride)..], stride);
            if (faced) Damp(a, tx, ty, cell[(Look.TopRise * stride)..], stride);
        }
        else
        {
            if (faced)
            {
                Front(a, tx, ty, wall, look, cell, form, stride);
                Damp(a, tx, ty, cell[(Look.TopRise * stride)..], stride);
            }
            WornTop(a, tx, ty, wall, faced, cell, form, stride);
            if (Tiles.IsOre(wall)) OreInTop(a, tx, ty, wall, faced, cell, form, stride);
        }
        Tidy(cell, form, stride, faced ? BlockHeight : TS, Opens(a, tx, ty), Pack(look.Crack));
    }

    // A shell in the front of a wall (decision 0182), laid over it: its own pixels, and round them the edge of the stone, darker or lighter. None of it where the wall itself is not.
    static void Pressed(PixelCanvas shell, Span<uint> face, int stride)
    {
        for (int v = 0; v < TS; v++)
            for (int lx = 0; lx < TS; lx++)
                if (shell.GetPixel(lx, v) is { A: > 0 } c && face[v * stride + lx] is not 0 and var under) face[v * stride + lx] = Pack(c.A == 255 ? c : Palette.Between(Rgba.Unpack(under), c.WithAlpha(255), c.A / 255.0));
    }

    // Where a wall meets one of another rock, the line between them winds by some pixels to either side of the tiles'. What lies over the line in this
    // wall's cell is painted as the other's.
    static void Joined(in Around a, int tx, int ty, ushort own, bool faced, Span<uint> cell, Span<uint> form)
    {
        ushort north = Other(a.Wall(tx, ty - 1), own), south = faced ? Tiles.None : Other(a.Wall(tx, ty + 1), own), west = Other(a.Wall(tx - 1, ty), own), east = Other(a.Wall(tx + 1, ty), own);
        if ((north | south | west | east) == Tiles.None) return;
        int rows = faced ? BlockHeight : TS, x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        Span<uint> other = stackalloc uint[BlockWidth * BlockHeight], its = stackalloc uint[BlockWidth * BlockHeight];
        ushort painted = Tiles.None;
        // In turn, so that a cell is painted once for each rock beside it.
        foreach (ushort kind in (ReadOnlySpan<ushort>)[north, south, west, east])
        {
            if (kind == Tiles.None || kind == painted) continue;
            painted = kind;
            other.Clear();
            form.CopyTo(its); // (where a front begins, and what is as it was drawn)
            for (int k = 0; k < its.Length; k++) its[k] = its[k] & Relief.FrontBit | Relief.Flat;
            OfRock(a, tx, ty, Tiles.IsOre(kind) ? Tiles.RockOf(kind) : kind, faced, other, its);
            for (int v = 0; v < rows; v++)
                for (int lx = 0; lx < TS; lx++)
                {
                    int wx = x0 + lx, wy = y0 + v;
                    bool over = kind == north && v < Winds(wx, ty, 0x9C61) || kind == south && v >= TS + Winds(wx, ty + 1, 0x9C61) || kind == west && lx < Winds(wy, tx, 0x9C62) || kind == east && lx >= TS + Winds(wy, tx + 1, 0x9C62);
                    if (over && other[v * TS + lx] != 0 && cell[v * TS + lx] != 0) (cell[v * TS + lx], form[v * TS + lx]) = (other[v * TS + lx], its[v * TS + lx]);
                }
        }
    }

    // The rock beside a wall that it is not to meet along the tiles' line; None if there is none.
    static ushort Other(ushort beside, ushort own)
    {
        if (beside is Tiles.None or Unknown || beside == own) return Tiles.None;
        WallLook look = TerrainLooks.Wall(beside);
        if (ReferenceEquals(look, TerrainLooks.Wall(own))) return Tiles.None; // the same rock, with a shell in it or crystals out of it
        return look.Built != null || look.Columns != null ? Tiles.None : beside;
    }

    // How far the line between two rocks lies past the tiles' line, at a place along it: five pixels either way at the most.
    static int Winds(int along, int line, int salt) => (int)Math.Round(9.0 * (Noise.VNoise(along / 7.0, line * 3.7, salt) - 0.5) + 3.0 * (Noise.VNoise(along / 3.0, line * 5.3, salt + 1) - 0.5));

    // The front of a rock that water runs down (Tiles.SpringWall, decision 0176), and of the rock beside it for some pixels: dark and wet. The water itself is the client's, and moves (Rendering/Scene.Springs.cs).
    static void Damp(in Around a, int tx, int ty, Span<uint> face, int stride)
    {
        const double reach = 7, most = 0.42;
        bool own = a.Runs(tx, ty), west = a.Runs(tx - 1, ty), east = a.Runs(tx + 1, ty);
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
    static void Tidy(Span<uint> cell, Span<uint> form, int stride, int rows, int opens, uint crack)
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
                        if (cell[v * stride + lx] == 0) form[v * stride + lx] = form[v * stride + lx] & Relief.FrontBit | Relief.Flat;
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

    // The look of a wall's rock, or `own` if it is no wall, or one that no loose stones come off: what is built, columns, rock that is one.
    static WallLook RockLook(ushort wall, ushort own)
    {
        WallLook look = TerrainLooks.Wall(wall is Tiles.None or Unknown ? own : wall);
        return look.Carved != null ? look : TerrainLooks.Wall(own);
    }
}
