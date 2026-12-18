// A ground drawn as a tile (decision 0088, the owner's word of 18 December 2026): one picture a tile wide, repeated,
// in a few designs so like each other that the ground reads as one tile laid again and again, with slight natural
// variance. GroundLook.Tile holds it; TerrainPainter.Ground.cs lays it (GroundColour), and where the tile meets another
// ground it still reads its neighbours and blends as before (a higher ground bulges in, grass ends in blades).
//
// The first design wraps: its right edge runs on into its left, its foot into its head, so the same tile laid side by
// side has no seam. The others are the first with a few tufts and specks moved inside a margin, so every design meets
// every other along the same edge pixels. Every design is painted once, from salts alone.

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record TileLook
{
    const int TS = Look.TS;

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

    /// <summary>How many tufts and specks each other design moves, inside the margin: the slight variance.</summary>
    public int Varies { get; init; } = 4;

    /// <summary>How many designs there are, an even number: half are laid on the white squares of a chessboard of tiles and half on the black, so no two side by side are the same.</summary>
    public int Designs { get; init; } = 4;

    // The designs, as indices into Ramp, row by row. Made on first asking.
    byte[][]? designs;

    /// <summary>The colour of the world pixel (wx, wy), packed, as its tile's design has it.</summary>
    public uint At(int wx, int wy)
    {
        byte[][] all = designs ??= Paint();
        int tx = wx >> 4, ty = wy >> 4, half = Designs / 2;
        int design = Hash.Below(tx, ty, Salt + 0x71E, half) + ((tx + ty) & 1) * half;
        return Ramp[all[design][(wy & (TS - 1)) * TS + (wx & (TS - 1))]].Packed;
    }

    /// <summary>The design number of the tile (tx, ty), for tests: never the same as a tile beside it.</summary>
    public int DesignAt(int tx, int ty) => Hash.Below(tx, ty, Salt + 0x71E, Designs / 2) + ((tx + ty) & 1) * (Designs / 2);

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

    byte[][] Paint()
    {
        var all = new byte[Designs][];
        all[0] = new byte[TS * TS];
        Array.Fill(all[0], (byte)1);
        Strew(all[0], Salt, Tufts, Specks, inner: false);
        for (int d = 1; d < Designs; d++)
        {
            all[d] = (byte[])all[0].Clone();
            Strew(all[d], Salt + 97 * d, Varies, 1, inner: true);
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
