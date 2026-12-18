// Grass, as the owner drew it (decision 0079; the hub is TerrainPainter.cs, the look GroundLook.cs and CloverLook.cs).
// The ground's painter (TerrainPainter.Ground.cs) gives a pixel of grass its body tone from the swaths; this file adds
// what grass alone has, each a field of the look that is off for every other ground:
//
//   bare earth    patches a tile or two across where the grass gives way to a warm earth, each whole, never under a
//                 drift of clover; its edge is the grass's own edge of blades, toothed and lit the same way
//   blotches      small dark patches a tone or two under the body, from two lattices of about ten and five pixels,
//                 and as many small light ones a tone over it
//   clover        rounded clumps of three leaflets, in cells of six pixels, each row moved across by a shift of its own;
//                 how many cells hold one follows a drift three to six tiles across, with plain grass between drifts.
//                 A clump is always so many tones over the body it lies on, so it keeps its contrast in a dark swath,
//                 and where a drift is thick the grass between the clumps is a tone down, in their shade
//
// Nothing in it is a flower or a coloured speck: whatever reads as a plant standing in the grass is an object on a
// tile of its own, which the player can take away (decision 0086, the owner's word of 18 December).
//
// and the edge of blades where grass lies over a lower ground (Teeth): blades two pixels wide that reach out up to
// three, each one length all the way out. That is grass's edge alone. An edge of rock is never roughened by a hash (decision
// 0022); this touches no wall, and reads the same eight tiles round a tile that every meeting of grounds reads.
//
// Every field is whole-number noise of the pixel's place in the world, with salts of its own, so grass is the same on
// every machine, whichever rectangle a pixel is painted as part of, and nothing of it is kept. Cells are six pixels and
// never four or eight: a lattice that divides a tile would show as a grid.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>How far in from its toothed edge a ground that ends in blades is tip, in eighths of a pixel: one pixel.</summary>
    const int BladeTip = 8;

    // How far a blade reaches past the curve of its ground's edge, in eighths of a pixel: none to three pixels. Blades
    // are two pixels wide, and go in pairs drawn together so that the two of a pair never reach alike: an edge never
    // runs level for long. `along` is the pixel's place along the edge, and `line` which edge it is, so that a blade
    // is one length all the way out and no two edges are toothed alike.
    static int Tooth(int along, int line, int salt)
    {
        uint h = Hash.Bits(along >> 2, line, salt);
        int first = (int)(h & 3);
        return ((along >> 1 & 1) == 0 ? first : (first + 1 + (int)(h >> 2 & 15) % 3) & 3) * 8;
    }

    // The teeth of the edge between the tile (tx, ty) and the tile at (ox, oy) from it, at a pixel: by the pixel's place
    // along the line between the two, so both tiles ask of the same line and agree. A tile across a corner has none:
    // along a straight edge it would only say again, with another tooth, what the tile beside it says, and where it is
    // the one tile of its ground there, its corner is the bulge's own round.
    static int Teeth(int wx, int wy, int tx, int ty, int ox, int oy) =>
        ox != 0 && oy != 0 ? 0 : ox == 0 ? Tooth(wx, ty + (oy > 0 ? 1 : 0), 0xB1AD) : Tooth(wy, tx + (ox > 0 ? 1 : 0), 0xB1AF);

    // True if a way (each of −1, 0, 1) points towards the light, which comes from the upper left: north or west, and of
    // the two ways that are neither, the one that goes north.
    static bool LiesToTheLight(int ox, int oy) => ox + oy < 0 || (ox + oy == 0 && oy < 0);

    // The clover's clumps, each of three leaflets: C the leaflet in the sun (the upper left), c a leaflet, e the leaflet
    // away from the light (the lower right), a tone down, d the shade under and between leaflets. Of several sizes,
    // three to seven pixels across, so that a drift is not one stamp over and over (review 1, S10).
    static readonly byte[][] Leaves =
    [
        Leaf(".CC.cc.", "CCCccc.", ".Ccece.", "..eeed.", "...dd.."),
        Leaf("CC.cc", "CCcce", ".ceed", "..ed."),
        Leaf(".CC..", "CCCcc", "cceee", ".ede."),
        Leaf("Cc.cc", "CCcce", "cceed", ".dd.."),
        Leaf(".Cc.", "Ccce", "ceed", ".ed."),
        Leaf(".Cc", "Cce", ".ed"),
    ];

    const int LeafWide = 7, LeafHigh = 5, CloverCell = 6;

    // How far a row of the clover's cells is moved across: none to five pixels, by the row, so that no column of leaves forms.
    static int RowShift(int cy, int salt) => Hash.Below(cy, 0, salt + 1, CloverCell);

    static byte[] Leaf(params string[] rows)
    {
        var leaf = new byte[LeafWide * LeafHigh];
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                leaf[y * LeafWide + x] = (byte)(rows[y][x] switch { 'c' => 1, 'C' => 2, 'd' => 3, 'e' => 4, _ => 0 });
        return leaf;
    }

    // The part of a clover leaf at a pixel, from the leaf of the cell at (cx, cy) of the clover's lattice, if that cell
    // holds one: 0 for none. `chance` is of 256.
    static int LeafAt(int wx, int wy, int cx, int cy, int chance, int salt)
    {
        uint h = Hash.Bits(cx, cy, salt);
        if ((h & 255) >= chance) return 0;
        // The cell's corner, its row moved across by the row's own shift; the leaf up to half a cell across and down from it.
        int x = wx - (cx * CloverCell + RowShift(cy, salt) + (int)(h >> 8 & 3)), y = wy - (cy * CloverCell + (int)(h >> 20 & 3));
        if ((uint)x >= LeafWide || (uint)y >= LeafHigh) return 0;
        return Leaves[(int)(h >> 24 & 255) % Leaves.Length][y * LeafWide + x];
    }

    // Bare earth lies in patches, each whole: one to a cell of the earth's own lattice at most, its middle anywhere in
    // the cell. A patch is at most EarthReach across from its middle to its edge, which is under two tiles: so the tile
    // its middle lies in is one the painter has read (Reads), and that tile says whether the patch is there.
    const int EarthCell = 56, EarthReach = 23;

    /// <summary>
    /// The colour of a pixel where bare earth shows through a ground, or of the grass at the earth's very edge; nothing
    /// where there is none. A patch is a rough round a tile or two across, broader than it is deep, its outline lumpy
    /// and toothed as the grass's edge of blades is. Whether a patch is there is its middle's to say: the ground of the
    /// tile it lies in must be of this material, and of the places a patch may lie that ground's Bare in 1,024 hold one;
    /// and none lies where clover has grown thick. So a patch is whole wherever it reaches, across the line between
    /// grass and grass under the sky too. Its edge is lit as the edge of blades is: the grass up and left of the earth
    /// hangs over it, its last pixel in shade and the earth under it too; the grass down and right ends in a lit tip.
    /// </summary>
    static uint? Earth(in Around a, GroundLook look, ushort kind, int wx, int wy) => Earth(a, false, look, kind, wx, wy, out _, out _);

    // The same; with `everywhere`, as on a stretch of this ground without end, the tiles not asked.
    // `middle` is the middle of the patch the pixel is of, for the tests' doors.
    static uint? Earth(in Around a, bool everywhere, GroundLook look, ushort kind, int wx, int wy, out bool isEarth, out (int X, int Y) middle)
    {
        isEarth = false;
        middle = default;
        int cx = Num.FloorDiv(wx, EarthCell), cy = Num.FloorDiv(wy, EarthCell), lx = wx - cx * EarthCell, ly = wy - cy * EarthCell;
        // The cells whose patch could reach this pixel: its own, and those it is near the edge of.
        int nearX = lx < EarthReach ? -1 : lx >= EarthCell - EarthReach ? 1 : 0, nearY = ly < EarthReach ? -1 : ly >= EarthCell - EarthReach ? 1 : 0;
        for (int j = 0; j < 2; j++)
        {
            for (int i = 0; i < 2; i++)
            {
                if ((i == 1 && nearX == 0) || (j == 1 && nearY == 0)) continue;
                int px = cx + i * nearX, py = cy + j * nearY;
                uint h = Hash.Bits(px, py, 0x6F0 + kind);
                // Is a patch there at all? Asked first, of the hash and then of the tile under its middle, before any
                // root is taken: most cells hold none (review 1, S4).
                if ((h & 1023) >= MostBare) continue;
                int mx = px * EarthCell + (int)(h >> 10 & 63) * EarthCell / 64, my = py * EarthCell + (int)(h >> 16 & 63) * EarthCell / 64;
                int dx = wx - mx, dy = wy - my;
                if (Math.Abs(dx) > EarthReach || Math.Abs(dy) > EarthReach) continue;
                int bare = look.Bare;
                if (!everywhere)
                {
                    int mtx = Num.FloorDiv(mx, TS), mty = Num.FloorDiv(my, TS);
                    ushort under = a.IsWall(mtx, mty) ? Tiles.None : a.Ground(mtx, mty);
                    bare = under == Tiles.None || TerrainLooks.Texture(under) != kind ? 0 : TerrainLooks.Ground(under).Bare;
                }
                if ((h & 1023) >= bare) continue;
                // Half again as far down as across, so a patch lies broad; in eighths of a pixel, from the patch's
                // outline in: its radius 10 to 17 pixels, lumpy by a slow field, less the teeth of the grass, which go
                // by the pixel's place along the outline (across over and under the patch, down beside it).
                int away = (int)(Math.Sqrt(dx * dx * 4 + dy * dy * 9) * 4);
                int radius = (10 + (int)(h >> 22 & 7)) * 8 + (Noise.Lattice(wx * 13 >> 4, wy * 13 >> 4, 3, 0x6F1 + kind) - 128) * 3 / 8;
                int into = radius - away - (Math.Abs(dx) * 2 > Math.Abs(dy) * 3 ? Tooth(wy, px * 31 + py, 0xB1B1) : Tooth(wx, px * 31 + py, 0xB1B2));
                if (into <= -BladeTip) continue;
                if (look.Clover is { } clover && Thickness(kind, mx, my) >= clover.Thick + clover.Covers) continue;
                middle = (mx, my);
                bool upLeft = dx + dy < 0;
                if (into <= 0) return Pack(upLeft ? look.Edge : look.Tones[^1]);   // the last pixel of grass
                isEarth = true;
                if (into <= BladeTip && upLeft) return Pack(look.BareEdge);        // earth in the shade of the blades
                int grain = Hash.Below(wx, wy, 0x6F2, 1000);
                return Pack(look.BareTones[grain < 110 ? 3 : grain < 260 ? 1 : 2]);
            }
        }
        return null;
    }

    /// <summary>The most Bare any look has, of 1,024: a cell whose hash is over it holds no patch on any ground.</summary>
    const int MostBare = TerrainLooks.MostBare;

    /// <summary>What a pixel of grass is, of the things grass alone has: for tests, which cannot tell a leaf from a blade by its tone.</summary>
    public enum GrassPart { Plain, Earth, Clover }

    /// <summary>
    /// What the pixel at a place in the world would be on a stretch of a kind of ground without end: earth showing
    /// through, a clover leaf, or plain; and how thick clover grows there, from 0 to 255 (CloverLook.Thick).
    /// </summary>
    public static (GrassPart Part, int Clover) GrassAt(ushort ground, int wx, int wy)
    {
        GroundLook look = TerrainLooks.Ground(ground);
        ushort kind = TerrainLooks.Texture(ground);
        int thick = look.Clover == null ? 0 : Thickness(kind, wx, wy);
        if (look.Bare > 0 && Earth(default, true, look, kind, wx, wy, out bool isEarth, out _) != null) return (isEarth ? GrassPart.Earth : GrassPart.Plain, thick);
        int body = 2;
        Grass(look, kind, wx, wy, ref body, out GrassPart part);
        return (part, thick);
    }

    /// <summary>How thick clover grows over the middle of the patch of earth a pixel of earth is of: for tests. −1 if the pixel is no earth.</summary>
    public static int CloverOverEarthAt(ushort ground, int wx, int wy)
    {
        GroundLook look = TerrainLooks.Ground(ground);
        ushort kind = TerrainLooks.Texture(ground);
        if (look.Bare <= 0 || Earth(default, true, look, kind, wx, wy, out bool isEarth, out (int X, int Y) middle) == null || !isEarth) return -1;
        return Thickness(kind, middle.X, middle.Y);
    }

    /// <summary>
    /// For every pixel of earth on a stretch of a ground without end: how far its patch's middle is from it, across and
    /// down, in pixels. For the test that a patch reaches no further than a terrain pixel may read. Null for no earth.
    /// </summary>
    public static (int Dx, int Dy)? EarthMiddleFrom(ushort ground, int wx, int wy)
    {
        GroundLook look = TerrainLooks.Ground(ground);
        if (look.Bare <= 0 || Earth(default, true, look, TerrainLooks.Texture(ground), wx, wy, out bool isEarth, out (int X, int Y) middle) == null || !isEarth) return null;
        return (middle.X - wx, middle.Y - wy);
    }

    /// <summary>True where, on a stretch of a ground without end, a pixel is of a patch of earth or the grass at its very edge: for tests.</summary>
    public static bool EarthOrItsEdgeAt(ushort ground, int wx, int wy)
    {
        GroundLook look = TerrainLooks.Ground(ground);
        return look.Bare > 0 && Earth(default, true, look, TerrainLooks.Texture(ground), wx, wy, out _, out _) != null;
    }

    // How thick clover grows at a place, from 0 to 255: a drift three to six tiles across.
    // Its lattices are read at thirteen sixteenths of the place, as every lattice of a texture is: none divides a tile.
    static int Thickness(ushort kind, int wx, int wy)
    {
        int x = wx * 13 >> 4, y = wy * 13 >> 4;
        return (2 * Noise.Lattice(x, y, 6, 0x6E0 + kind) + Noise.Lattice(x, y, 4, 0x6E1 + kind)) / 3;
    }

    /// <summary>
    /// What grass alone has at a pixel, over a body tone from the swaths: the colour of a clover leaf, or nothing, and then the body may have gone a tone or two down in a blotch.
    /// </summary>
    static uint? Grass(GroundLook look, ushort kind, int wx, int wy, ref int body, out GrassPart part)
    {
        part = GrassPart.Plain;
        // How thick clover grows here: read once a pixel.
        CloverLook? clover = look.Clover;
        int thick = clover == null ? 0 : Thickness(kind, wx, wy);

        if (look.Blotches > 0)
        {
            // The lattices are read at thirteen sixteenths of the place, so their squares are a little under ten pixels
            // and five: a lattice that divides a tile would show as a grid.
            int bx = wx * 13 >> 4, by = wy * 13 >> 4;
            int coarse = Noise.Lattice(bx, by, 3, 0x6D8 + kind);
            if (coarse < look.Blotches)
            {
                // A tone down, and two in the blotch's heart.
                int blotch = look.Blotches - (coarse + Noise.Lattice(bx, by, 2, 0x6D9 + kind) / 2 + Hash.Below(wx, wy, 0x6DA, 40));
                if (blotch > 0) body -= blotch > 45 ? 2 : 1;
            }
            // And as many small patches in the light, a tone up, from a lattice of their own: grass is light and shade
            // between its drifts of clover too, never felt (review 1, S10).
            else if (Noise.Lattice(bx, by, 3, 0x6DB + kind) + Hash.Below(wx, wy, 0x6DC, 40) > 280 - look.Blotches) body++;
        }
        body = Math.Clamp(body, 0, look.Tones.Length - 1);

        if (clover != null && thick > clover.Thick)
        {
            int chance = Math.Min(clover.Most, (thick - clover.Thick) * clover.Thickens);
            // A leaf is seven pixels wide and five high at most and starts up to three across and three down from its cell's
            // corner, so a pixel may lie in the leaf of its own cell, or of the cell west of it; the cells north are
            // asked too, so that a taller leaf needs no change here. The row north is moved across by its own shift,
            // so its cells are found afresh.
            int salt = 0x6E2 + kind;
            int cy = Num.FloorDiv(wy, CloverCell), cx = Num.FloorDiv(wx - RowShift(cy, salt), CloverCell), nx = Num.FloorDiv(wx - RowShift(cy - 1, salt), CloverCell);
            int leaf = LeafAt(wx, wy, cx, cy, chance, salt);
            if (leaf == 0) leaf = LeafAt(wx, wy, cx - 1, cy, chance, salt);
            if (leaf == 0) leaf = LeafAt(wx, wy, nx, cy - 1, chance, salt);
            if (leaf == 0) leaf = LeafAt(wx, wy, nx - 1, cy - 1, chance, salt);
            if (leaf != 0)
            {
                part = GrassPart.Clover;
                // A leaflet is so many tones over the body it lies on, one more in the sun; the shade under and between
                // leaflets a tone under it. The ramp's palest tone is a blade's tip alone, and the one under it the sun's.
                // The leaflet away from the light is a tone under the others, and the shade one under the body.
                int lit = Math.Min(clover.First + body + clover.Over + (clover.Lime && body > 0 ? 1 : 0), clover.Ramp.Length - (clover.Lime ? 2 : 3));
                int tone = leaf == 3 ? clover.First + body - 1 : leaf == 2 ? lit + 1 : leaf == 4 ? lit - 1 : lit;
                return Pack(clover.Ramp[Math.Clamp(tone, 0, clover.Ramp.Length - 1)]);
            }
            // Where the drift is thick the grass between the clumps lies in their shade.
            if (clover.Gaps > 0 && chance >= clover.Gaps && body > 0) body--;
        }

        return null;
    }
}
