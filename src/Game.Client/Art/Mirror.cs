// What is seen of a thing in a polished floor under it (decision 0183; tools/mockups/marblecaves.py, `turned_over`, and shells.py, `mirrored`): its picture turned over at its foot, a little flatter than it is, and the fainter the farther from there. In marble that is
// in four clear steps and gone within a tile and a half, all but fire, which is seen in it far better than the stick it burns on. In deeprock, which is smooth and no mirror, it runs: the farther from the foot the more, most of all downward (the owner, 28 December
// 2026: "softer and more blurred reflections in crystal room on ground").
//
// Made once for a picture and kept as long as that is (ArtLibrary.Mirrored). WorldRenderer.Polish.cs lays them on the ground.

using Engine.Graphics;

namespace Game.Art;

/// <summary>A reflection: its picture; and where in the thing's own its top left lies, to be laid with its first row on the row after the thing's lowest.</summary>
public sealed record Mirror(PixelCanvas Picture, int Left, int Foot)
{
    // How far up a thing is seen, how flat, and how strongly: in marble by steps of its height, in deeprock at its foot.
    const int MarbleSees = 24, RockSees = 30, Margin = 7;
    const double MarbleFlat = 0.80, RockFlat = 0.86, RockStrong = 0.40, Fire = 0.8;

    /// <summary>What a polished floor shows of a picture; nothing for one with nothing in it.</summary>
    public static Mirror? Of(PixelCanvas thing, int polish)
    {
        int low = -1;
        for (int y = thing.Height - 1; y >= 0 && low < 0; y--)
            for (int x = 0; x < thing.Width && low < 0; x++)
                if (thing.GetPixel(x, y).A > 127) low = y;
        if (low < 0) return null;
        return polish switch { 1 => InMarble(thing, low), 3 => InIce(thing, low), _ => InRock(thing, low) };
    }

    // Ice has it darker than it is and blue, near its foot most, in four clear steps.
    const int IceSees = 30;
    const double IceFlat = 0.86;

    static Mirror InIce(PixelCanvas thing, int low)
    {
        var picture = new PixelCanvas(thing.Width, (int)Math.Round((IceSees - 1) * IceFlat) + 1);
        for (int up = Math.Min(IceSees - 1, low); up >= 0; up--)
            for (int x = 0; x < thing.Width; x++)
            {
                Rgba c = thing.GetPixel(x, low - up);
                if (c.A <= 127) continue;
                double strong = up < 7 ? 0.46 : up < 15 ? 0.36 : up < 23 ? 0.25 : 0.14;
                picture.SetPixel(x, (int)Math.Round(up * IceFlat), new Rgba((byte)(c.R * 0.44), (byte)(c.G * 0.66), (byte)Math.Min(255, 18 + 0.86 * c.B)).WithAlpha((byte)Math.Round(255 * strong)));
            }
        return new Mirror(picture, 0, low);
    }

    static Mirror InMarble(PixelCanvas thing, int low)
    {
        var picture = new PixelCanvas(thing.Width, (int)Math.Round((MarbleSees - 1) * MarbleFlat) + 1);
        for (int up = Math.Min(MarbleSees - 1, low); up >= 0; up--)
            for (int x = 0; x < thing.Width; x++)
            {
                Rgba c = thing.GetPixel(x, low - up);
                if (c.A <= 127) continue;
                double strong = up < 4 ? 0.26 : up < 9 ? 0.19 : up < 15 ? 0.12 : 0.07;
                if (up > 8 && c.R > 204 && c.R - c.B > 56)
                    (strong, c) = ((up < 14 ? 0.56 : up < 18 ? 0.44 : 0.30) * Fire, new Rgba((byte)Math.Min(255, 48 + 0.86 * c.R), (byte)Math.Min(255, 48 + 0.86 * c.G), (byte)Math.Min(255, 48 + 0.86 * c.B)));
                picture.SetPixel(x, (int)Math.Round(up * MarbleFlat), c.WithAlpha((byte)Math.Round(255 * strong)));
            }
        return new Mirror(picture, 0, low);
    }

    // Three parts of it, near the foot, halfway and far, each blurred more than the last, that run into one another.
    static readonly (int From, int To, double Across, double Down)[] parts = [(-1, 5, 0.7, 1.0), (4, 13, 1.3, 2.3), (12, 60, 2.1, 4.2)];

    static Mirror InRock(PixelCanvas thing, int low)
    {
        int wide = thing.Width + 2 * Margin, high = (int)Math.Round((RockSees - 1) * RockFlat) + 1 + Margin;
        var all = new float[wide * high * 4];
        var part = new float[wide * high * 4];
        foreach ((int from, int to, double across, double down) in parts)
        {
            Array.Clear(part);
            for (int up = Math.Min(RockSees - 1, low); up >= 0; up--)
            {
                float share = (float)Math.Clamp(Math.Min(up - from, to - up) / 2.0, 0, 1) * (float)Math.Pow(1 - (double)up / RockSees, 1.3);
                if (share <= 0) continue;
                int row = (int)Math.Round(up * RockFlat);
                for (int x = 0; x < thing.Width; x++)
                {
                    Rgba c = thing.GetPixel(x, low - up);
                    if (c.A <= 127) continue;
                    int at = (row * wide + x + Margin) * 4;
                    (part[at], part[at + 1], part[at + 2], part[at + 3]) = (c.R * share, c.G * share, c.B * share, share);
                }
            }
            Blur(part, wide, high, across, true);
            Blur(part, wide, high, down, false);
            for (int k = 0; k < all.Length; k++) all[k] += part[k];
        }
        var picture = new PixelCanvas(wide, high);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                int at = (y * wide + x) * 4;
                float a = all[at + 3];
                if (a * RockStrong < 0.008) continue;
                picture.SetPixel(x, y, new Rgba((byte)Math.Min(255, all[at] / a), (byte)Math.Min(255, all[at + 1] / a), (byte)Math.Min(255, all[at + 2] / a), (byte)Math.Round(255 * Math.Min(1, a) * RockStrong)));
            }
        return new Mirror(picture, -Margin, low);
    }

    static void Blur(float[] of, int wide, int high, double by, bool across)
    {
        int reach = (int)Math.Ceiling(by * 3), lines = across ? high : wide, along = across ? wide : high, step = across ? 4 : 4 * wide, next = across ? 4 * wide : 4;
        var kernel = new float[2 * reach + 1];
        double sum = 0;
        for (int k = -reach; k <= reach; k++) sum += kernel[k + reach] = (float)Math.Exp(-k * k / (2 * by * by));
        var line = new float[along * 4];
        for (int l = 0; l < lines; l++)
        {
            for (int i = 0; i < along; i++)
                for (int c = 0; c < 4; c++)
                {
                    double total = 0;
                    for (int k = Math.Max(-reach, -i); k <= Math.Min(reach, along - 1 - i); k++) total += kernel[k + reach] * of[l * next + (i + k) * step + c];
                    line[i * 4 + c] = (float)(total / sum);
                }
            for (int i = 0; i < along; i++)
                for (int c = 0; c < 4; c++) of[l * next + i * step + c] = line[i * 4 + c];
        }
    }
}
