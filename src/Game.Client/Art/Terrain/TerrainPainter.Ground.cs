// The ground's picture: everything that lies flat. The hub is TerrainPainter.cs.
//
// A pixel is one of these, decided in this order:
//   under a wall     the wall's darkest tone: walls stand over the ground's picture, and this shows only
//                    through the gaps of their ragged outlines
//   ground           its own tile's ground, unless a higher-ranking ground beside it bulges in; darker at
//                    the rim of a ground that lies over a lower one, and in the shade at the foot of a wall
//   a pit            dark, with the cut edge of the ground showing along its north side
//
// Then the small details go on: cracks and stones on plain ground (never the same one in two tiles side by
// side), and rubble at the foot of a wall's face.

using System.Buffers;
using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // What a pixel of the ground's picture is, kept while a rectangle is painted so that details know where
    // they may go: the kind of ground if it is plain ground, that with Shaded set if it is ground in a rim or
    // in shade, or NotGround.
    const ushort NotGround = ushort.MaxValue, Shaded = 0x8000;

    // Widths, in eighths of a pixel.
    const int EdgeWidth = 10;    // the darker rim of a ground lying over a lower one, and of ground at a pit
    const int LipHeight = 48;    // how far down a pit's north side the cut ground shows

    readonly record struct Near(int Ox, int Oy, ushort Kind, int Rank);

    /// <summary>
    /// Paints the ground of the tiles from (tx0, ty0) to (tx1, ty1) into a picture in which the tile
    /// (originTx, originTy) has its corner at (0, 0). Every pixel of those tiles is written.
    /// </summary>
    public static void PaintGround(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1)
    {
        int cells = Around.Cells(tx0, ty0, tx1, ty1);
        int wide = (tx1 - tx0 + 1) * TS, high = (ty1 - ty0 + 1) * TS;
        ushort[] tiles = ArrayPool<ushort>.Shared.Rent(cells * 2);
        ushort[] what = ArrayPool<ushort>.Shared.Rent(wide * high);
        try
        {
            var around = new Around(world, tx0, ty0, tx1, ty1, tiles.AsSpan(0, cells), tiles.AsSpan(cells, cells));
            Span<uint> pixels = into.Edit();
            for (int ty = ty0; ty <= ty1; ty++)
                for (int tx = tx0; tx <= tx1; tx++)
                    GroundTile(around, tx, ty, pixels[(((ty - originTy) * TS) * into.Width + (tx - originTx) * TS)..], into.Width,
                        what.AsSpan(((ty - ty0) * TS) * wide + (tx - tx0) * TS), wide);
            Details(around, tx0, ty0, tx1, ty1, pixels[(((ty0 - originTy) * TS) * into.Width + (tx0 - originTx) * TS)..], into.Width, what, wide);
        }
        finally
        {
            ArrayPool<ushort>.Shared.Return(tiles);
            ArrayPool<ushort>.Shared.Return(what);
        }
    }

    // One tile. `pixels` and `what` start at the tile's first pixel; a row down is `stride` or `whatStride` on.
    static void GroundTile(in Around a, int tx, int ty, Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        ushort wall = a.Wall(tx, ty);
        if (wall == Tiles.None) OpenTile(a, tx, ty, pixels, stride, what, whatStride);
        else Fill(pixels, stride, what, whatStride, Pack(wall == Unknown ? Palette.Void : TerrainLooks.Wall(wall).Crack), NotGround);
    }

    static void Fill(Span<uint> pixels, int stride, Span<ushort> what, int whatStride, uint colour, ushort kind)
    {
        for (int ly = 0; ly < TS; ly++)
        {
            pixels.Slice(ly * stride, TS).Fill(colour);
            what.Slice(ly * whatStride, TS).Fill(kind);
        }
    }

    // ---- Open ground, and pits ----

    static void OpenTile(in Around a, int tx, int ty, Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        ushort own = a.Ground(tx, ty);
        int rank = Tiles.Of(own).Rank;

        // The neighbours, by what they do to this tile: grounds that rank higher bulge in, and those that
        // rank lower are bulged over. What is under a wall does neither.
        Span<Near> higher = stackalloc Near[8], lower = stackalloc Near[8];
        int higherCount = 0, lowerCount = 0;
        for (int oy = -1; oy <= 1; oy++)
        {
            for (int ox = -1; ox <= 1; ox++)
            {
                if (ox == 0 && oy == 0) continue;
                int nx = tx + ox, ny = ty + oy;
                if (a.Wall(nx, ny) != Tiles.None) continue;
                ushort ground = a.Ground(nx, ny);
                int other = Tiles.Of(ground).Rank;
                if (other > rank) higher[higherCount++] = new Near(ox, oy, ground, other);
                else if (other < rank) lower[lowerCount++] = new Near(ox, oy, ground, other);
            }
        }
        // A wall beside this tile shades the ground at its foot: a wall north of it by its face, and walls
        // west and east of it by their sides. (South of it the ground is behind the wall's top, and not seen.)
        bool wallNorth = Stands(a, tx, ty - 1), wallWest = Stands(a, tx - 1, ty), wallEast = Stands(a, tx + 1, ty);
        ushort north = a.Ground(tx, ty - 1);

        if (higherCount == 0 && lowerCount == 0 && !wallNorth && !wallWest && !wallEast && own != Tiles.None)
        {
            // Plain ground all the way across: most tiles are this.
            GroundLook plain = TerrainLooks.Ground(own);
            for (int ly = 0; ly < TS; ly++)
            {
                for (int lx = 0; lx < TS; lx++)
                {
                    pixels[ly * stride + lx] = GroundColour(plain, own, tx * TS + lx, ty * TS + ly);
                    what[ly * whatStride + lx] = own;
                }
            }
            return;
        }

        for (int ly = 0; ly < TS; ly++)
        {
            for (int lx = 0; lx < TS; lx++)
            {
                int wx = tx * TS + lx, wy = ty * TS + ly, at = ly * stride + lx;
                int bulge = Wobble.Bulge(wx, wy);

                // The ground here is this tile's own, unless a higher-ranking one beside it bulges in.
                ushort material = own;
                int materialRank = rank, depth = int.MaxValue;
                for (int k = 0; k < higherCount; k++)
                {
                    int d = Distance(lx, ly, higher[k].Ox, higher[k].Oy);
                    if (d >= bulge) continue;
                    if (higher[k].Rank > materialRank || (higher[k].Rank == materialRank && bulge - d > depth))
                        (material, materialRank, depth) = (higher[k].Kind, higher[k].Rank, bulge - d);
                }
                if (material == own && lowerCount > 0)
                {
                    int low = 255;
                    for (int k = 0; k < lowerCount; k++) low = Math.Min(low, Distance(lx, ly, lower[k].Ox, lower[k].Oy));
                    depth = bulge + low;
                }

                if (material == Tiles.None)
                {
                    pixels[at] = PitColour(north, a.IsWall(tx, ty - 1), ly, bulge, wx, wy);
                    what[ly * whatStride + lx] = NotGround;
                    continue;
                }

                GroundLook look = TerrainLooks.Ground(material);
                bool dark = depth < EdgeWidth
                    || (wallNorth && ly < 2 && Hash.Below(wx, wy, 0xF007, 100) < (ly == 0 ? 82 : 30))
                    || (wallWest && lx < 2 && Hash.Below(wx, wy, 0xF008, 100) < (lx == 0 ? 70 : 18))
                    || (wallEast && lx >= TS - 2 && Hash.Below(wx, wy, 0xF009, 100) < (lx == TS - 1 ? 70 : 18));
                pixels[at] = dark ? Pack(look.Edge) : GroundColour(look, material, wx, wy);
                what[ly * whatStride + lx] = dark ? (ushort)(material | Shaded) : material;
            }
        }
    }

    // True if a wall of a known kind stands at a place. (What is beyond the edge of the world shades nothing.)
    static bool Stands(in Around a, int tx, int ty) => a.Wall(tx, ty) is not (Tiles.None or Unknown);

    // Plain ground: a body tone, a tone darker in the patches that drift across it, and a grain of single
    // pixels a tone lighter and a tone darker strewn over both.
    static uint GroundColour(GroundLook look, ushort kind, int wx, int wy)
    {
        int drift = Noise.Lattice(wx, wy, look.PatchShift, 0x6A0 + kind) * 2 + Noise.Lattice(wx, wy, look.PatchShift - 2, 0x6B0 + kind);
        int body = drift < look.Patches * 3 ? 1 : 2;
        int grain = Hash.Below(wx, wy, 0x5BEC, 1000);
        return Pack(look.Tones[grain < look.Grain ? body + 1 : grain < look.Grain * 2 ? body - 1 : body]);
    }

    // A pit: dark, with the cut edge of the ground north of it showing down its north side.
    static uint PitColour(ushort north, bool wallNorth, int ly, int bulge, int wx, int wy)
    {
        if (north == Tiles.None) return Pack(Palette.Void);
        GroundLook look = TerrainLooks.Ground(north);
        // How far below the ground's ragged edge this pixel is. Under a wall's face the edge is the tile's own.
        int below = (2 * ly + 1) * 4 - (wallNorth ? 0 : bulge);
        if (below >= LipHeight) return Pack(Palette.Void);
        if (below < 14) return Pack(Palette.Between(look.Edge, Palette.Void, 0.30));
        if (below < 34) return Pack(Palette.Between(look.Edge, Palette.Void, 0.58));
        return Pack(Hash.Below(wx, wy, 0x917, 100) < 50 ? Palette.Between(look.Edge, Palette.Void, 0.78) : Palette.Void);
    }

    // ---- Small details ----

    // Cracks and stones on plain ground, and rubble at the foot of a wall's face. A detail belongs to a tile
    // and may reach into the tiles east and south of it, so tiles a step north and west of the rectangle are
    // gone through too.
    static void Details(in Around a, int tx0, int ty0, int tx1, int ty1, Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        int wide = (tx1 - tx0 + 1) * TS, high = (ty1 - ty0 + 1) * TS;
        for (int ty = ty0 - 1; ty <= ty1; ty++)
        {
            for (int tx = tx0 - 1; tx <= tx1; tx++)
            {
                if (a.IsWall(tx, ty)) continue;
                ushort ground = a.Ground(tx, ty);
                if (ground == Tiles.None) continue;
                int x = (tx - tx0) * TS, y = (ty - ty0) * TS;

                if (a.IsFaced(tx, ty - 1))
                {
                    WallLook wall = TerrainLooks.Wall(a.Wall(tx, ty - 1));
                    int stones = Hash.Below(tx, ty, 0x7B1, 3);
                    for (int s = 0; s < stones; s++)
                    {
                        int sx = x + Hash.Below(tx, ty, 0x7B2 + s, TS - 2), sy = y + Hash.Below(tx, ty, 0x7C2 + s, 3);
                        bool wideStone = (Hash.Bits(tx, ty, 0x7D2 + s) & 1) != 0;
                        Dot(pixels, stride, what, whatStride, wide, high, sx, sy, ground, wall.Rubble);
                        Dot(pixels, stride, what, whatStride, wide, high, sx + 1, sy, ground, wall.Rubble);
                        if (wideStone) Dot(pixels, stride, what, whatStride, wide, high, sx + 2, sy, ground, wall.Mid);
                        Dot(pixels, stride, what, whatStride, wide, high, sx, sy + 1, ground, wall.Shade);
                        Dot(pixels, stride, what, whatStride, wide, high, sx + 1, sy + 1, ground, wall.Shade);
                        if (wideStone) Dot(pixels, stride, what, whatStride, wide, high, sx + 2, sy + 1, ground, wall.Shade);
                    }
                }

                if (DetailOf(ground, tx, ty) is not { } decal) continue;
                bool mirrored = (Hash.Bits(tx, ty, 0xDEC3) & 1) != 0;
                int dx = x + Hash.Below(tx, ty, 0xDEC4, TS), dy = y + Hash.Below(tx, ty, 0xDEC5, TS);
                for (int j = 0; j < decal.Height; j++)
                {
                    for (int i = 0; i < decal.Width; i++)
                    {
                        uint colour = decal.Pixels[j * decal.Width + (mirrored ? decal.Width - 1 - i : i)];
                        int px = dx + i, py = dy + j;
                        if (colour == 0 || (uint)px >= (uint)wide || (uint)py >= (uint)high) continue;
                        if (what[py * whatStride + px] == ground) pixels[py * stride + px] = colour; // plain ground of its own kind only
                    }
                }
            }
        }
    }

    /// <summary>
    /// The small detail a tile of a kind of ground carries, or nothing. How many tiles carry one drifts over a
    /// few tiles, thick here and bare there. Two tiles side by side never carry the same one: a tile chooses
    /// from the half of the list that goes with its place, as the squares of a chessboard go.
    /// </summary>
    public static Decal? DetailOf(ushort ground, int tx, int ty)
    {
        GroundLook look = TerrainLooks.Ground(ground);
        if (look.Decals.Length == 0) return null;
        int density = Noise.Lattice(tx, ty, 2, 0xDECA + ground);
        if (Hash.Below(tx, ty, 0xDEC1, 128_000) >= look.DecalTiles * density) return null;
        int half = (tx + ty) & 1, choices = (look.Decals.Length + 1 - half) / 2;
        return choices == 0 ? null : look.Decals[Hash.Below(tx, ty, 0xDEC2, choices) * 2 + half];
    }

    // One pixel of a stone lying on the ground: set only on ground of its own kind, shaded or not.
    static void Dot(Span<uint> pixels, int stride, Span<ushort> what, int whatStride, int wide, int high, int px, int py, ushort ground, Rgba colour)
    {
        if ((uint)px >= (uint)wide || (uint)py >= (uint)high) return;
        int kind = what[py * whatStride + px];
        if (kind == NotGround || (kind & ~Shaded) != ground) return;
        pixels[py * stride + px] = Pack(colour);
        what[py * whatStride + px] = (ushort)(ground | Shaded); // no crack is drawn across a stone
    }
}
