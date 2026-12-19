// A tile drawn as it is given (TileStyle.Drawn, decision 0094): the owner's grass, rebuilt from the licensed picture
// docs/art/licensed/02-grass.jpg by tools/mockups/look_grass4.py, written as rows of tone numbers (TileLook.Rows) in
// TerrainLooks. On it lie areas of darker grass and of bare earth, decided at the corners of tiles: each corner is in the
// area or not, by a slow field of its own place, and a tile is cut between its corners along straight lines through the
// middles of its sides or across a corner at forty-five degrees, as the picture's areas are. Along an edge the two grounds
// fringe into each other, two pixels deep: the grass's bright blades stand into the dark grass and over the earth, the
// dark grass's gaps show into the light, and a line of shade lies on the earth under the grass. Everything is worked out
// from the pixel's place and the world's seed alone, so a pixel reads nothing of the world, and every world lays its areas
// afresh; and how much of either a stretch holds rises and falls over some thirty tiles, so one meadow is shaggy with dark
// grass and bare earth and another nearly clean. The rest of TileLook is in TileLook.cs.

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed partial record TileLook
{
    /// <summary>For TileStyle.Drawn: the tile as sixteen rows of sixteen tone numbers into Ramp.</summary>
    public string[]? Rows { get; init; }

    /// <summary>For TileStyle.Drawn: the darker grass, as rows into DarkRamp; null for none.</summary>
    public string[]? DarkRows { get; init; }
    public Rgba[]? DarkRamp { get; init; }

    /// <summary>For TileStyle.Drawn: the bare earth's tones, dark to light (five); null for none. Its tile is made from the grass's.</summary>
    public Rgba[]? EarthRamp { get; init; }

    /// <summary>How much of the ground's corners lie in the darker grass and in bare earth: a corner's field (0 to 357) over these.</summary>
    public int DarkOver { get; init; } = 245;
    public int EarthOver { get; init; } = 270;

    // The designs of the dark grass and the earth, made on first asking.
    byte[][]? darkDesigns;
    byte[]? earth;

    // The corners settled round the tile last asked about: five by five from (cx0, cy0), 1 dark, 2 earth.
    int cx0 = int.MinValue, cy0 = int.MinValue, cornersSeed;
    readonly byte[] corners = new byte[25];

    /// <summary>The designs of the dark grass, for tests.</summary>
    public byte[][] DarkIndices => darkDesigns ??= Variants(Parse(DarkRows!), Salt + 0xDA);

    /// <summary>The earth's tile, for tests.</summary>
    public byte[] EarthIndices => earth ??= EarthOf(Indices[0]);

    // Designs of a drawn tile: the tile itself, and the tile with a few of its inner light marks moved a pixel aside, so
    // every design meets every other along the same edge and the eye finds a rhythm, not a print.
    byte[][] PaintDrawn() => Variants(Parse(Rows!), Salt);

    byte[][] Variants(byte[] first, int salt)
    {
        var all = new byte[Designs][];
        all[0] = first;
        for (int d = 1; d < Designs; d++)
        {
            var design = (byte[])first.Clone();
            for (int k = 0; k < 6; k++)
            {
                int x = 3 + Hash.Below(d, k, salt + 1, 10), y = 3 + Hash.Below(d, k, salt + 2, 10);
                int step = Hash.Below(d, k, salt + 3, 2) == 0 ? 1 : -1;
                int a = y * TS + x, b = y * TS + x + step;
                if (design[a] >= 3 && design[b] != design[a]) (design[a], design[b]) = (design[b], design[a]);
            }
            KeepMargin(design, first);
            all[d] = design;
        }
        // A design that moved nothing would be the first again: then swap one inner pair for certain.
        for (int d = 1; d < Designs; d++)
            if (all[d].AsSpan().SequenceEqual(first))
            {
                int a = (6 + d) * TS + 7;
                all[d][a] = (byte)(first[a] == 3 ? 2 : 3);
            }
        return all;
    }

    static byte[] Parse(string[] rows)
    {
        var tile = new byte[TS * TS];
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
                tile[y * TS + x] = (byte)(rows[y][x] - '0');
        return tile;
    }

    // The earth's tile, of the same hand as the grass: a body, a clod of light where the grass has its brightest marks
    // (lit on its top), a speck of shade at some of its darkest.
    byte[] EarthOf(byte[] grass)
    {
        var e = new byte[TS * TS];
        for (int i = 0; i < TS * TS; i++)
        {
            int x = i % TS, y = i / TS;
            e[i] = grass[i] == 4 ? (byte)3 : grass[i] == 0 ? (Hash.Below(x, y, Salt + 0xEA, 10) < 4 ? (byte)0 : (byte)1) : (byte)2;
        }
        for (int i = TS; i < TS * TS; i++)
            if (grass[i] == 4 && grass[i - TS] == 4) e[i - TS] = 4;
        return e;
    }

    // ------------------------------------------------------------------------------------------------- the areas

    // A corner's field: broad, with a finer lie on it, 0 to about 357. The earth's is finer than the dark grass's, so its
    // patches are smaller and more of them.
    static int Field(int cx, int cy, int shift, int salt) =>
        Noise.Lattice(cx << 4, cy << 4, shift, salt) + Noise.Lattice(cx << 4, cy << 4, shift - 2, salt + 1) * 2 / 5;

    // How far a stretch of ground leans to more of an area or less: over some thirty tiles, up to Leans either way.
    int Lean(int cx, int cy, int salt) => (Noise.Lattice(cx << 4, cy << 4, 9, salt) - 128) * Leans / 128;

    /// <summary>How far the share of darker grass and of earth rises and falls from place to place, in the fields' units.</summary>
    public int Leans { get; init; } = 28;

    // The salts of a world: its seed mixed in, so every world lays its areas afresh.
    int seedSalt;

    bool DarkRaw(int cx, int cy) => DarkRows != null && Field(cx, cy, 7, seedSalt + 0xD0) > DarkOver - Lean(cx, cy, seedSalt + 0xD8);

    bool EarthRaw(int cx, int cy) => EarthRamp != null && Field(cx, cy, 6, seedSalt + 0xE0) > EarthOver - Lean(cx, cy, seedSalt + 0xE8);

    // The corners round the tile last asked about: a window of nine by nine corners' raw fields from (cx0 - 2, cy0 - 2),
    // and the five by five corners in its middle settled from them (1 dark, 2 earth).
    readonly bool[] rawDark = new bool[81], rawEarth = new bool[81], closedEarth = new bool[81];

    void Settle(int x0, int y0)
    {
        cx0 = x0;
        cy0 = y0;
        cornersSeed = seedSalt;
        for (int b = 0; b < 9; b++)
            for (int a = 0; a < 9; a++)
            {
                rawDark[b * 9 + a] = DarkRaw(x0 - 2 + a, y0 - 2 + b);
                rawEarth[b * 9 + a] = EarthRaw(x0 - 2 + a, y0 - 2 + b);
            }
        // Earth closed: a corner with three of its four neighbours earth is earth, so a patch holds no wedge of grass.
        for (int b = 1; b < 8; b++)
            for (int a = 1; a < 8; a++)
            {
                int i = b * 9 + a;
                int round = (rawEarth[i - 1] ? 1 : 0) + (rawEarth[i + 1] ? 1 : 0) + (rawEarth[i - 9] ? 1 : 0) + (rawEarth[i + 9] ? 1 : 0);
                closedEarth[i] = rawEarth[i] || round >= 3;
            }
        for (int b = 0; b < 5; b++)
            for (int a = 0; a < 5; a++)
            {
                int i = (b + 2) * 9 + a + 2;
                // A corner of earth must be one of a square of four, so a patch is never thinner than a tile.
                bool earthHere = false;
                if (closedEarth[i])
                    for (int dy = -1; dy <= 0 && !earthHere; dy++)
                        for (int dx = -1; dx <= 0 && !earthHere; dx++)
                        {
                            int k = i + dy * 9 + dx;
                            earthHere = closedEarth[k] && closedEarth[k + 1] && closedEarth[k + 9] && closedEarth[k + 10];
                        }
                // A dark corner alone would make a small diamond, a mark and not an area: it needs a dark corner beside it.
                bool darkHere = rawDark[i] && (rawDark[i - 1] || rawDark[i + 1] || rawDark[i - 9] || rawDark[i + 9]);
                corners[b * 5 + a] = earthHere ? (byte)2 : darkHere ? (byte)1 : (byte)0;
            }
    }

    byte Corner(int cx, int cy)
    {
        int i = cx - cx0, j = cy - cy0;
        if ((uint)i >= 5 || (uint)j >= 5 || cornersSeed != seedSalt)
        {
            Settle(cx - 2, cy - 2);
            i = 2;
            j = 2;
        }
        return corners[j * 5 + i];
    }

    /// <summary>Which area the world pixel (wx, wy) lies in, in the world of `seed`: 0 the grass, 1 the darker grass, 2 bare earth.</summary>
    public int AreaAt(int wx, int wy, int seed = 0)
    {
        UseSeed(seed);
        return Area(wx, wy);
    }

    // The salts of the world of `seed`, worked out once a world.
    int saltOfSeed = int.MinValue + 1, saltFor;

    void UseSeed(int seed)
    {
        if (seed != saltFor || saltOfSeed == int.MinValue + 1)
        {
            saltFor = seed;
            saltOfSeed = seed == 0 ? Salt : (int)Hash.Bits(seed, Salt, 0x5EED);
        }
        seedSalt = saltOfSeed;
    }

    int Area(int wx, int wy)
    {
        int tx = wx >> 4, ty = wy >> 4, lx = wx & (TS - 1), ly = wy & (TS - 1);
        byte tl = Corner(tx, ty), tr = Corner(tx + 1, ty), bl = Corner(tx, ty + 1), br = Corner(tx + 1, ty + 1);
        // Earth first, then the dark grass: each cut between the corners in it and the corners not.
        if (In(2, tl, tr, bl, br, lx, ly)) return 2;
        if (In(1, tl, tr, bl, br, lx, ly)) return 1;
        return 0;
    }

    // Whether the pixel (lx, ly) of a tile lies in the area `area`, the tile's corners as they are. In thirty-seconds of a
    // tile, so the pixel is at its middle: a corner's triangle reaches the middles of the two sides beside it. The dark
    // grass is cut by its own corners alone (a corner of earth is none of its).
    static bool In(int area, byte tl, byte tr, byte bl, byte br, int lx, int ly)
    {
        bool a = tl == area, b = tr == area, c = bl == area, d = br == area;
        int n = (a ? 1 : 0) + (b ? 1 : 0) + (c ? 1 : 0) + (d ? 1 : 0);
        if (n == 0) return false;
        if (n == 4) return true;
        int u = 2 * lx + 1, w = 2 * ly + 1;
        bool nearA = u + w < 32, nearB = 32 - u + w < 32, nearC = u + 32 - w < 32, nearD = 64 - u - w < 32;
        if (n == 1) return a ? nearA : b ? nearB : c ? nearC : nearD;
        if (n == 3) return !(!a ? nearA : !b ? nearB : !c ? nearC : nearD);
        if (a && b) return w < 16;
        if (c && d) return w >= 16;
        if (a && c) return u < 16;
        if (b && d) return u >= 16;
        return (a && nearA) || (d && nearD) || (b && nearB) || (c && nearC);
    }

    // The tile last asked about: whether it is quiet (its sixteen nearest corners all alike, so no edge comes within two
    // pixels of any of its pixels) and, if so, its area.
    int quietX = int.MinValue, quietY, quietSalt;
    bool quiet;
    int quietArea;

    void Survey(int tx, int ty)
    {
        quietX = tx;
        quietY = ty;
        quietSalt = seedSalt;
        // The window of corners holds the four by four round the tile, so asking a neighbour's pixel never moves it.
        if (tx - 1 < cx0 || tx + 2 > cx0 + 4 || ty - 1 < cy0 || ty + 2 > cy0 + 4 || cornersSeed != seedSalt) Settle(tx - 1, ty - 1);
        byte first = Corner(tx - 1, ty - 1);
        quiet = true;
        for (int j = -1; j <= 2 && quiet; j++)
            for (int i = -1; i <= 2 && quiet; i++)
                quiet = Corner(tx + i, ty + j) == first;
        quietArea = first;
    }

    // The colour of the world pixel (wx, wy) for a drawn tile, in the world of `seed`: the area it lies in, its tile
    // there, and the fringe.
    uint DrawnAt(int wx, int wy, int seed)
    {
        byte[][] lawn = designs ??= Paint();
        int tx = wx >> 4, ty = wy >> 4, i = (wy & (TS - 1)) * TS + (wx & (TS - 1));
        int design = DesignAt(tx, ty);
        int grass = lawn[design][i];
        if (DarkRows == null && EarthRamp == null) return Ramp[grass].Packed;
        UseSeed(seed);
        if (tx != quietX || ty != quietY || quietSalt != seedSalt) Survey(tx, ty);
        if (quiet)
            return quietArea switch
            {
                2 => EarthRamp![EarthIndices[i]].Packed,
                1 => DarkRamp![DarkIndices[design][i]].Packed,
                _ => Ramp[grass].Packed,
            };
        int dark = DarkIndices[design][i];
        int area = Area(wx, wy);
        bool touchesOther = false, nearOther = false, nearGrassOfEarth = false, darkBeside = false;
        for (int k = 0; k < Ring.Length; k++)
        {
            int other = Area(wx + Ring[k].X, wy + Ring[k].Y);
            if (other == area) continue;
            nearOther = true;
            if (k < 4) touchesOther = true;
            if (area == 2 && other != 2)
            {
                nearGrassOfEarth = true;
                if (other == 1) darkBeside = true;
            }
        }
        if (area == 2 && nearGrassOfEarth)
        {
            // The grass's bright blades hang over the earth's edge; under them, touching the grass, a line of shade.
            if (grass >= 3 && Hash.Below(wx, wy, Salt + 0xE5, 4) < 3) return darkBeside ? DarkRamp![dark >= 3 ? dark : 3].Packed : Ramp[grass].Packed;
            if (touchesOther) return EarthRamp![0].Packed;
        }
        else if (nearOther && area == 1 && grass >= 3) return Ramp[grass].Packed;
        else if (nearOther && area == 0 && dark <= 1 && Hash.Below(wx, wy, Salt + 0xD5, 5) < 3) return DarkRamp![dark].Packed;
        return area switch
        {
            2 => EarthRamp![EarthIndices[i]].Packed,
            1 => DarkRamp![dark].Packed,
            _ => Ramp[grass].Packed,
        };
    }

    // The pixels within two of a pixel, the four touching it first.
    static readonly (int X, int Y)[] Ring = [(1, 0), (-1, 0), (0, 1), (0, -1), (2, 0), (-2, 0), (0, 2), (0, -2), (1, 1), (-1, 1), (1, -1), (-1, -1)];
}
