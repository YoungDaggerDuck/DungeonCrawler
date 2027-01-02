// Sand the wind has been over (decision 0128, the owner's choice of 23 December 2026: tools/mockups/lively.py, `sand`): long curves that run together and apart, strong in one place and gone in the next, over broad light and dark, with
// a breath of rose in their troughs, a grain of light and a grain of dark here and there; and under them the ripples of the drawn tile (decision 0104), which the owner likes and which show most where the curves do not.
//
// It is one sheet of 512 pixels that fits itself on every side, made once and laid over the world, so a pixel still depends on its own place alone. A sheet is thirty-two tiles across: more than a window shows. The hub is TileLook.cs.

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed partial record TileLook
{
    /// <summary>How many pixels across the sheet of dunes is.</summary>
    public const int DuneSheet = 512;

    /// <summary>What the sand's troughs lean to, a third of the way: rose, where it is warm.</summary>
    public static readonly Rgba Rose = Rgba.Hex("#e09c7a");
    public Rgba Troughs { get; init; } = Rose;

    // The sheet: which of the ramp's tones each pixel is, and past them the same tones with the rose in them.
    byte[]? dunes;
    uint[]? duneTones;

    uint Dune(int wx, int wy)
    {
        duneTones ??= [.. Ramp.Select(c => c.Packed), .. Ramp.Select(c => Rosy(c).Packed)];
        return duneTones[(dunes ??= Style == TileStyle.Soil ? PaintSoil() : PaintDunes())[(wy & (DuneSheet - 1)) * DuneSheet + (wx & (DuneSheet - 1))]];
    }

    /// <summary>Paints what it is painted from now: its designs, and for sand the wind has been over, or bare earth, its whole sheet, which takes some hundredths of a second (decision 0252). Whoever asks for one in the meantime paints it too, and it is the same.</summary>
    public void MakeReady()
    {
        if (Style is TileStyle.Dunes or TileStyle.Soil) Dune(0, 0);
        else designs ??= Paint();
    }

    Rgba Rosy(Rgba c) => new((byte)((c.R * 68 + Troughs.R * 32) / 100), (byte)((c.G * 68 + Troughs.G * 32) / 100), (byte)((c.B * 68 + Troughs.B * 32) / 100));

    // A smooth field from 0 to 1, a cell of 2^shift pixels, that comes round again with the sheet.
    double Wrapped(double x, double y, int shift, int salt)
    {
        int cells = DuneSheet >> shift;
        double u = x / (1 << shift), v = y / (1 << shift);
        int i = (int)Math.Floor(u), j = (int)Math.Floor(v);
        (u, v) = (u - i, v - j);
        (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
        double At(int a, int b) => Hash.Hash2(((a % cells) + cells) % cells, ((b % cells) + cells) % cells, Salt + salt);
        double top = At(i, j) + (At(i + 1, j) - At(i, j)) * u, low = At(i, j + 1) + (At(i + 1, j + 1) - At(i, j + 1)) * u;
        return top + (low - top) * v;
    }

    byte[] PaintDunes()
    {
        // Seventy-three curves down the sheet and thirty-one across it, so that it fits itself: seven pixels from one to the next.
        const double down = 73.0 / DuneSheet, along = 31.0 / DuneSheet;
        byte[] tile = (designs ??= Paint())[0];
        var sheet = new byte[DuneSheet * DuneSheet];
        int most = Ramp.Length - 1;
        for (int y = 0; y < DuneSheet; y++)
            for (int x = 0; x < DuneSheet; x++)
            {
                double broad = 0.62 * Wrapped(x, y, 6, 0xD01) + 0.38 * Wrapped(x, y, 5, 0xD02) - 0.5;
                double way = y * down + x * along + (26 * Wrapped(x, y, 6, 0xD03) + 7 * Wrapped(x, y, 4, 0xD04)) / 7;
                double wave = Math.Sin(way * 2 * Math.PI), there = Smooth(0.42, 0.62, 0.5 * Wrapped(x, y, 6, 0xD05) + 0.5 * Wrapped(x, y, 5, 0xD06));
                // The drawn tile's marks, less where the curves are strong: its body is tone 2.
                double grain = (tile[(y & (TS - 1)) * TS + (x & (TS - 1))] - 2) * 0.55 * (1 - 0.8 * there);
                double t = most * 0.55 + 2.6 * broad + there * (wave > 0.72 ? 0.95 : wave < -0.80 ? -0.85 : 0) + grain;
                int fleck = Hash.Below(x, y, Salt + 0xD07, 1000);
                int tone = fleck < 4 ? most : fleck > 996 ? 1 : Math.Clamp((int)Math.Round(t), 1, most - 1);
                bool rosy = fleck is >= 4 and <= 996 && wave < -0.2 && there * Smooth(0.45, 0.70, Wrapped(x, y, 6, 0xD08)) > 0.35;
                sheet[y * DuneSheet + x] = (byte)(rosy ? tone + Ramp.Length : tone);
            }
        return sheet;
    }

    // Trodden earth (tools/mockups/lively.py, `soil`): broad light and dark, lumps of it lit along their upper edge and dark along their lower, and a bright grain here and there.
    byte[] PaintSoil()
    {
        var sheet = new byte[DuneSheet * DuneSheet];
        int most = Ramp.Length - 1;
        double Lump(int x, int y) => Wrapped(x, y * 1.375, 2, 0xD11);
        for (int y = 0; y < DuneSheet; y++)
            for (int x = 0; x < DuneSheet; x++)
            {
                double t = 3.3 + 2.4 * (0.6 * Wrapped(x, y, 5, 0xD12) + 0.4 * Wrapped(x, y * 1.375, 4, 0xD13) - 0.5) + 1.3 * (Wrapped(x, y * 1.375, 3, 0xD14) - 0.5);
                bool lump = Lump(x, y) > 0.72, under = Lump(x, y + 1) > 0.72;
                if (lump && !under) t -= 0.9;
                else if (!lump && under) t += 0.9;
                int fleck = Hash.Below(x, y, Salt + 0xD17, 1000);
                sheet[y * DuneSheet + x] = (byte)(fleck < 5 ? most : fleck > 994 ? 1 : Math.Clamp((int)Math.Round(t), 1, most - 1));
            }
        return sheet;
    }

    static double Smooth(double from, double to, double x)
    {
        x = Math.Clamp((x - from) / (to - from), 0, 1);
        return x * x * (3 - 2 * x);
    }
}
