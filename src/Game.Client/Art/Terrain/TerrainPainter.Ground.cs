// The ground's picture: everything that lies flat. The hub is TerrainPainter.cs.
//
// A pixel is one of these, decided in this order:
//   under a wall's face   the wall's darkest tone, which shows only through the gaps in the face's outline
//   a wall's top          dark, with a thin lit rim where the top is near open ground; the rim bulges out over
//                         the ground beside it
//   ground                its own tile's ground, unless a higher-ranking ground beside it bulges in; darker at
//                         the rim of a ground that lies over a lower one, and in the shade beside a wall
//   a pit                 dark, with the cut edge of the ground showing along its north side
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
    const int BesideTop = 12;    // how far from a wall top's rim the ground is in its shade
    const int RimNarrow = 32, RimSpread = 16; // a wall top's lit rim is from 4 to 6 pixels wide; a third less along the south of a room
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
        else if (a.IsWall(tx, ty + 1)) TopTile(a, tx, ty, TerrainLooks.Wall(wall), pixels, stride, what, whatStride);
        else Fill(pixels, stride, what, whatStride, Pack(TerrainLooks.Wall(wall).Crack), NotGround);
    }

    static void Fill(Span<uint> pixels, int stride, Span<ushort> what, int whatStride, uint colour, ushort kind)
    {
        for (int ly = 0; ly < TS; ly++)
        {
            pixels.Slice(ly * stride, TS).Fill(colour);
            what.Slice(ly * whatStride, TS).Fill(kind);
        }
    }

    // ---- A wall's top ----

    static void TopTile(in Around a, int tx, int ty, WallLook look, Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        uint dark = Pack(Palette.Void);
        Fill(pixels, stride, what, whatStride, dark, NotGround);

        Span<Near> open = stackalloc Near[8];
        int opens = 0;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
                if ((ox != 0 || oy != 0) && !a.IsWall(tx + ox, ty + oy)) open[opens++] = new Near(ox, oy, 0, 0);
        if (opens == 0) return; // deep in the rock: all dark

        for (int ly = 0; ly < TS; ly++)
        {
            for (int lx = 0; lx < TS; lx++)
            {
                int nearest = 255;
                bool north = false;
                for (int k = 0; k < opens; k++)
                {
                    int d = Distance(lx, ly, open[k].Ox, open[k].Oy);
                    if (d < nearest) (nearest, north) = (d, open[k].Oy < 0 && open[k].Ox == 0);
                }
                if (nearest >= RimNarrow + RimSpread) continue;
                int wx = tx * TS + lx, wy = ty * TS + ly;
                pixels[ly * stride + lx] = TopColour(look, Wobble.Bulge(wx, wy) + nearest, wx, wy, north);
            }
        }
    }

    // The colour of a wall top at a depth in from its edge, in eighths of a pixel: a lit edge, a band of the
    // wall's rim tones, then breaking up into the dark.
    //
    // The rim along the south side of a room, where the open ground is north of the wall, is narrower: there
    // the light comes over the far edge of the top and reaches less of it.
    static uint TopColour(WallLook look, int depth, int wx, int wy, bool openToNorth)
    {
        int width = RimNarrow + Wobble.Drift(wx, wy) * RimSpread / 256;
        if (openToNorth) width = width * 2 / 3;
        if (depth >= width) return Pack(Palette.Void);
        int chance = Hash.Below(wx, wy >> 1, 0x71A, 100); // the same for two pixels one above the other: short streaks
        if (depth < 9) return Pack(chance < 72 ? look.RimLight : look.RimDark);
        if (depth >= width - 9) return Pack(Hash.Below(wx, wy, 0x71B, 100) < 45 ? Palette.Void : look.RimDark);
        return Pack(chance < 26 ? look.RimLight : look.RimDark);
    }

    // ---- Open ground, and pits ----

    static void OpenTile(in Around a, int tx, int ty, Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        ushort own = a.Ground(tx, ty);
        int rank = Tiles.Of(own).Rank;

        // The neighbours, by what they do to this tile.
        Span<Near> tops = stackalloc Near[8], faces = stackalloc Near[8], higher = stackalloc Near[8], lower = stackalloc Near[8];
        int topCount = 0, faceCount = 0, higherCount = 0, lowerCount = 0;
        for (int oy = -1; oy <= 1; oy++)
        {
            for (int ox = -1; ox <= 1; ox++)
            {
                if (ox == 0 && oy == 0) continue;
                int nx = tx + ox, ny = ty + oy;
                ushort wall = a.Wall(nx, ny);
                if (wall == Unknown) continue; // the edge of the world: nothing bulges in from there
                if (wall != Tiles.None)
                {
                    if (a.IsWall(nx, ny + 1)) tops[topCount++] = new Near(ox, oy, wall, 0);
                    else faces[faceCount++] = new Near(ox, oy, wall, 0);
                    continue;
                }
                ushort ground = a.Ground(nx, ny);
                int other = Tiles.Of(ground).Rank;
                if (other > rank) higher[higherCount++] = new Near(ox, oy, ground, other);
                else if (other < rank) lower[lowerCount++] = new Near(ox, oy, ground, other);
            }
        }
        bool facedNorth = a.IsFaced(tx, ty - 1), facedWest = a.IsFaced(tx - 1, ty);
        ushort north = a.Ground(tx, ty - 1);

        if (topCount == 0 && higherCount == 0 && lowerCount == 0 && !facedNorth && !facedWest && own != Tiles.None)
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

                // A wall's top bulges out over the ground beside it, unless a wall's face is nearer.
                int top = 255, topAt = -1;
                for (int k = 0; k < topCount; k++)
                {
                    int d = Distance(lx, ly, tops[k].Ox, tops[k].Oy);
                    if (d < top) (top, topAt) = (d, k);
                }
                if (topAt >= 0 && top < bulge)
                {
                    int face = 255;
                    for (int k = 0; k < faceCount; k++) face = Math.Min(face, Distance(lx, ly, faces[k].Ox, faces[k].Oy));
                    if (top < face)
                    {
                        pixels[at] = TopColour(TerrainLooks.Wall(tops[topAt].Kind), bulge - top, wx, wy, tops[topAt].Oy > 0 && tops[topAt].Ox == 0);
                        what[ly * whatStride + lx] = NotGround;
                        continue;
                    }
                }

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
                    || (topAt >= 0 && top - bulge < BesideTop)
                    || (facedNorth && ly < 2 && Hash.Below(wx, wy, 0xF007, 100) < (ly == 0 ? 82 : 30))
                    || (facedWest && lx == 0 && Hash.Below(wx, wy, 0xF008, 100) < 60);
                pixels[at] = dark ? Pack(look.Edge) : GroundColour(look, material, wx, wy);
                what[ly * whatStride + lx] = dark ? (ushort)(material | Shaded) : material;
            }
        }
    }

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
