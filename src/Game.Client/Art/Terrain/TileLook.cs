// A ground drawn as a tile (decision 0088, the owner's word of 18 December 2026): one picture a tile wide, repeated,
// in a few designs so like each other that the ground reads as one tile laid again and again, with slight natural
// variance. GroundLook.Tile holds it; TerrainPainter.Ground.cs lays it (GroundColour), and where the tile meets another
// ground it still reads its neighbours and blends as before (a higher ground bulges in, grass ends in blades).
//
// The first design wraps: its right edge runs on into its left, its foot into its head, so the same tile laid side by
// side has no seam. The others are the first with a few tufts and specks moved inside a margin, so every design meets
// every other along the same edge pixels. Every design is painted once, from salts alone. A drawn tile (the owner's,
// decisions 0094 and 0095) is in TileLook.Drawn.cs.

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

/// <summary>How a tile's designs are painted (decision 0088): the owner chooses between the last two.</summary>
public enum TileStyle
{
    /// <summary>Tufts of leaves with a speck of shade at each foot, on the body: step 1's grass.</summary>
    Tufts,

    /// <summary>A flat body, softly mottled a tone lighter in a checker, with a few small crosses of light and specks of shade.</summary>
    Motifs,

    /// <summary>Every pixel one of four tones, woven in short strokes two pixels high, as blades of grass seen from above.</summary>
    Weave,

    /// <summary>The tile as it is given, row by row (decision 0094): the owner's grass, their darker grass and the meadow's earth.</summary>
    Drawn,

    /// <summary>A drawn tile's marks under long curves the wind has laid, over a sheet of thirty-two tiles (decision 0128, TileLook.Dunes.cs): the oasis's sand.</summary>
    Dunes,

    /// <summary>Trodden earth, light where feet go and rough beside, with stones pressed into it, over such a sheet (decision 0131, TileLook.Dunes.cs): a forest's path, and the bottom of its brook.</summary>
    Soil,
}

public sealed partial record TileLook
{
    const int TS = Look.TS;

    /// <summary>How its designs are painted.</summary>
    public TileStyle Style { get; init; } = TileStyle.Tufts;

    /// <summary>
    /// The tones the tile is painted in, from dark to light: [0] a speck of shade, [1] the body, [2] a tuft's foot and
    /// stem, [3] its leaves, [4] the leaf in the sun. The ground's own Tones are its rim and shadow, as before.
    /// </summary>
    public required Rgba[] Ramp { get; init; }

    /// <summary>Where the designs draw their places from: a ground of its own has a salt of its own.</summary>
    public required int Salt { get; init; }

    /// <summary>How many tufts the first design has, laid anywhere (wrapping round), and how many specks of shade.</summary>
    public int Tufts { get; init; } = 30;
    public int Specks { get; init; } = 6;

    /// <summary>How many designs there are, an even number: half are laid on the white squares of a chessboard of tiles and half on the black, so no two side by side are the same.</summary>
    public int Designs { get; init; } = 8;

    // The designs, as indices into Ramp, row by row. Made on first asking.
    byte[][]? designs;

    /// <summary>The colour of the world pixel (wx, wy), packed, as its tile's design has it.</summary>
    public uint At(int wx, int wy)
    {
        if (Style is TileStyle.Dunes or TileStyle.Soil) return Dune(wx, wy);
        byte[][] all = designs ??= Paint();
        int tone = all[DesignAt(wx >> 4, wy >> 4)][(wy & (TS - 1)) * TS + (wx & (TS - 1))];
        return Ramp[Lie(tone, wx, wy)].Packed;
    }

    /// <summary>
    /// The lie of the ground over several tiles, so that the same tile laid again does not read as copied: soft broad
    /// patches some four tiles across where the sun lies (every tone but the brightest a step up) and where shade lies
    /// (every tone over the body a step down), a third of the ground each, their edges dithered. 0 for none.
    /// </summary>
    public int Lies { get; init; } = 60;

    int Lie(int tone, int wx, int wy)
    {
        if (Lies == 0) return tone;
        int lie = Noise.Lattice(wx, wy, 6, Salt + 0x7A0) + Hash.Below(wx, wy, Salt + 0x7A1, 25) - 12;
        if (lie > 255 - Lies && tone > 0 && tone < Ramp.Length - 1) return tone + 1;
        if (lie < Lies && tone > 1) return tone - 1;
        return tone;
    }

    /// <summary>The design number of the tile (tx, ty), for tests: never the same as a tile beside it.</summary>
    public int DesignAt(int tx, int ty) => Hash.Below(tx, ty, Salt + 0x71E, Designs / 2) + ((tx + ty) & 1) * (Designs / 2);

    // Every design but the first: strewn afresh from a salt of its own, then given the first's two-pixel margin, so it
    // meets any other with no seam and differs from it everywhere inside.
    static void KeepMargin(byte[] design, byte[] first)
    {
        for (int i = 0; i < TS * TS; i++)
        {
            int x = i % TS, y = i / TS;
            if (x < 2 || y < 2 || x > TS - 3 || y > TS - 3) design[i] = first[i];
        }
    }

    /// <summary>The designs, as indices into Ramp, for tests and the art lab.</summary>
    public byte[][] Indices => designs ??= Paint();

    // Tufts by shape: the first pixel is the foot, then the leaves; the highest leaf may catch the sun.
    static readonly (int X, int Y)[][] Shapes =
    [
        [(0, 0), (1, 0), (0, -1)],
        [(0, 0), (-1, 0), (0, -1)],
        [(0, 0), (1, -1), (0, -1)],
        [(0, 0), (-1, -1), (0, -1)],
        [(0, 0), (-1, -1), (0, -1), (1, -1), (0, -2)],
        [(0, 0), (0, -1)],
        [(0, 0), (0, -1), (1, -2)],
        [(0, 0), (0, -1), (-1, -2)],
    ];

    byte[][] Paint() => Style switch
    {
        TileStyle.Motifs => PaintMotifs(),
        TileStyle.Weave => PaintWeave(),
        TileStyle.Drawn or TileStyle.Dunes or TileStyle.Soil => PaintDrawn(),
        _ => PaintTufts(),
    };

    // Motifs: the body, mottled a tone lighter in soft checkered patches, then small crosses (a light middle, its arms a
    // tone under) and specks of shade. The designs share the patches and move the crosses inside the margin.
    byte[][] PaintMotifs()
    {
        var all = new byte[Designs][];
        var first = new byte[TS * TS];
        Array.Fill(first, (byte)1);
        Dashes(first, Salt);
        all[0] = first;
        Crosses(first, Salt, 1, inner: false);
        Specked(first, Salt, Specks, inner: false);
        for (int d = 1; d < Designs; d++)
        {
            var design = new byte[TS * TS];
            Array.Fill(design, (byte)1);
            int salt = Salt + 97 * d;
            Dashes(design, salt);
            Crosses(design, salt, Hash.Below(d, 0, salt, 3) == 0 ? 2 : 1, inner: false);
            Specked(design, salt, Specks, inner: false);
            KeepMargin(design, first);
            all[d] = design;
        }
        return all;
    }

    // A short dash of light or two a tile, two or three pixels across, as a blade lying flat: a little texture.
    static void Dashes(byte[] design, int salt)
    {
        int count = 1 + Hash.Below(0, 15, salt, 2);
        for (int i = 0; i < count; i++)
        {
            int x = Hash.Below(i, 16, salt, TS), y = Hash.Below(i, 17, salt, TS), length = 2 + Hash.Below(i, 18, salt, 2);
            for (int k = 0; k < length; k++) design[y * TS + (x + k) % TS] = 2;
        }
    }

    static void Crosses(byte[] design, int salt, int count, bool inner)
    {
        for (int i = 0, laid = 0; laid < count && i < count * 8; i++)
        {
            int x = Hash.Below(i, 7, salt, TS), y = Hash.Below(i, 8, salt, TS);
            if (inner && (x < 3 || y < 3 || x > TS - 4 || y > TS - 4)) continue;
            laid++;
            // A small flower, hardly one (the owner, 19 December 2026: "four pixels simple. Up, down, left, right, no in
            // middle"): four petals round the body showing through, in a few kinds so no two read alike: all four pale;
            // the lower in shade; lit to the upper left, a tone less to the lower right; one petal fallen; all four faint.
            int kind = Hash.Below(i, 12, salt, 5), fallen = Hash.Below(i, 14, salt, 4);
            (int X, int Y)[] petals = [(x, (y + TS - 1) % TS), ((x + TS - 1) % TS, y), ((x + 1) % TS, y), (x, (y + 1) % TS)];
            for (int k = 0; k < 4; k++)
            {
                byte tone = kind switch
                {
                    1 => (byte)(k == 3 ? 0 : 3),
                    2 => (byte)(k < 2 ? 4 : 3),
                    3 => (byte)(k == fallen ? design[petals[k].Y * TS + petals[k].X] : 3),
                    4 => 3,
                    _ => 4,
                };
                design[petals[k].Y * TS + petals[k].X] = tone;
            }
        }
    }

    static void Specked(byte[] design, int salt, int count, bool inner)
    {
        for (int i = 0; i < count; i++)
        {
            int x = Hash.Below(i, 5, salt, TS), y = Hash.Below(i, 6, salt, TS);
            if (inner && (x < 2 || y < 2 || x > TS - 3 || y > TS - 3)) continue;
            if (design[y * TS + x] is 1 or 2) design[y * TS + x] = 0;
            // Half the specks are two pixels, side by side or one under the other: a little texture.
            int along = Hash.Below(i, 13, salt, 4);
            if (along < 2)
            {
                int nx = along == 0 ? (x + 1) % TS : x, ny = along == 1 ? (y + 1) % TS : y;
                if (!inner || (nx <= TS - 3 && ny <= TS - 3))
                    if (design[ny * TS + nx] is 1 or 2) design[ny * TS + nx] = 0;
            }
        }
    }

    // Weave: every pixel one of the four lower tones, in strokes two pixels high whose rows are offset by the column, so no
    // stroke lines up with the next: dark a seventh, the body and a tone lighter two fifths each, light the rest. Each design
    // is woven afresh but for its two-pixel margin, which is the first's, so they meet with no seam; the first is woven
    // to wrap, its strokes running on round its edges.
    byte[][] PaintWeave()
    {
        var all = new byte[Designs][];
        for (int d = 0; d < Designs; d++)
        {
            var design = new byte[TS * TS];
            for (int y = 0; y < TS; y++)
                for (int x = 0; x < TS; x++)
                {
                    bool margin = x < 2 || y < 2 || x > TS - 3 || y > TS - 3;
                    int salt = Salt + (margin ? 0 : 97 * d);
                    int stroke = ((y + (x & 1)) >> 1) % (TS / 2);
                    int roll = Hash.Below(x, stroke, salt + 21, 100);
                    design[y * TS + x] = (byte)(roll < 14 ? 0 : roll < 54 ? 1 : roll < 92 ? 2 : 3);
                }
            all[d] = design;
        }
        return all;
    }

    byte[][] PaintTufts()
    {
        var all = new byte[Designs][];
        all[0] = new byte[TS * TS];
        Array.Fill(all[0], (byte)1);
        Strew(all[0], Salt, Tufts, Specks, inner: false);
        for (int d = 1; d < Designs; d++)
        {
            all[d] = new byte[TS * TS];
            Array.Fill(all[d], (byte)1);
            Strew(all[d], Salt + 97 * d, Tufts - 4 + Hash.Below(d, 1, Salt, 9), Specks, inner: false);
            KeepMargin(all[d], all[0]);
        }
        return all;
    }

    // Tufts and specks laid on a design, each from the salt and its number alone. Inside, nothing is laid within two
    // pixels of the edge, so the design meets the first along the same edge pixels.
    static void Strew(byte[] design, int salt, int tufts, int specks, bool inner)
    {
        static bool In(int x, int y) => x is >= 2 and <= TS - 3 && y is >= 2 and <= TS - 3;
        // Inside, tufts are tried until so many fit (at most eight tries each).
        for (int i = 0, laid = 0; laid < tufts && i < tufts * 8; i++)
        {
            int x = Hash.Below(i, 1, salt, TS), y = Hash.Below(i, 2, salt, TS);
            (int X, int Y)[] shape = Shapes[Hash.Below(i, 3, salt, Shapes.Length)];
            bool fits = true;
            foreach ((int dx, int dy) in shape)
                if (inner && !In(x + dx, y + dy)) fits = false;
            if (inner && !In(x, y + 1)) fits = false;
            if (!fits) continue;
            laid++;
            int top = 0;
            for (int k = 0; k < shape.Length; k++)
            {
                int px = (x + shape[k].X + TS) % TS, py = (y + shape[k].Y + TS) % TS;
                design[py * TS + px] = (byte)(k == 0 ? 2 : 3);
                if (shape[k].Y < shape[top].Y) top = k;
            }
            if (Hash.Below(i, 4, salt, 2) == 0)
                design[(y + shape[top].Y + TS) % TS * TS + (x + shape[top].X + TS) % TS] = 4;
            // A speck of shade at the tuft's foot, where it meets the body.
            int fy = (y + 1) % TS;
            if (design[fy * TS + x] == 1) design[fy * TS + x] = 0;
        }
        for (int i = 0; i < specks; i++)
        {
            int x = Hash.Below(i, 5, salt, TS), y = Hash.Below(i, 6, salt, TS);
            if (inner && !In(x, y)) continue;
            if (design[y * TS + x] == 1) design[y * TS + x] = 0;
        }
    }
}
