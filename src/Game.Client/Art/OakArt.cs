// What the bag's window is made of (decision 0251; the owner, 31 December 2026, of five inventories: "I actually quite like the mirror! Let's rock that for now!!"): beams of oak with a brass corner where two meet, and between what is worn the glass one sees oneself in. Painted
// by rule, in the interface's own pixels; first drawn in a mock-up of the whole window.
//
// A beam is lit along its head, or its left side, and in shade along the other; its grain is a few short strokes along it. It is painted once, longer than any stretch between two joints, and cut to length where it is drawn (BagView.Frame).

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class OakArt
{
    /// <summary>How thick a beam is, and one of a pocket; and how long a beam is painted.</summary>
    public const int Thick = 4, Thin = 3, Long = 128;

    /// <summary>The size of the glass.</summary>
    public const int GlassWide = 41, GlassHigh = 86;

    /// <summary>What is behind everything in a frame of oak: a dark board.</summary>
    public static readonly Rgba Board = Rgba.Hex("#1f1726").WithAlpha(242);

    /// <summary>The edge of the board, in the shade of the beam over it.</summary>
    public static Rgba BoardShade => Palette.Wood[0];

    /// <summary>A row cut into the board, and the same lit.</summary>
    public static readonly Rgba Row = Rgba.Hex("#33253a"), RowLit = Rgba.Hex("#54405a"), RowDim = Rgba.Hex("#261c2e");

    /// <summary>Of brass, from its shade to its glint.</summary>
    public static readonly Rgba[] Brass = [Rgba.Hex("#5a3420"), Rgba.Hex("#96601f"), Rgba.Hex("#cf9434"), Rgba.Hex("#f4c95a"), Rgba.Hex("#fff0b0")];

    // The wall behind the glass, from the dark at its edges to where the light falls; and the floor before it.
    static readonly Rgba[] deep = [Rgba.Hex("#20304e"), Rgba.Hex("#294064"), Rgba.Hex("#34547c"), Rgba.Hex("#42698f"), Rgba.Hex("#5681a4")], floor = [Rgba.Hex("#4c3242"), Rgba.Hex("#6b4650"), Rgba.Hex("#8a5f58")];

    /// <summary>A beam lying across, or standing.</summary>
    public static PixelCanvas Beam(bool across, int thick)
    {
        var picture = across ? new PixelCanvas(Long, thick) : new PixelCanvas(thick, Long);
        void Set(int along, int over, Rgba c)
        {
            if (across) picture.SetPixel(along, over, c);
            else picture.SetPixel(over, along, c);
        }
        for (int i = 0; i < Long; i++)
            for (int j = 0; j < thick; j++) Set(i, j, Palette.Wood[j == 0 ? 4 : j == thick - 1 ? 1 : j == 1 ? 3 : 2]);
        var grain = new Mulberry32(across ? 7 : 11);
        for (int at = 3; at < Long - 7; at += grain.Between(6, 12))
        {
            int over = grain.Between(1, thick - 2), strokes = grain.Between(3, 6);
            Rgba c = grain.Chance(0.6) ? Palette.Wood[1] : over == 1 ? Palette.Wood[2] : Palette.Wood[3];
            for (int k = 0; k < strokes; k++) Set(at + k, over, c);
        }
        return picture;
    }

    /// <summary>The brass where two beams meet, with a rivet in it.</summary>
    public static PixelCanvas Corner(int thick)
    {
        var picture = new PixelCanvas(thick, thick);
        for (int y = 0; y < thick; y++)
            for (int x = 0; x < thick; x++) picture.SetPixel(x, y, Brass[x == thick - 1 || y == thick - 1 ? 1 : x == 0 || y == 0 ? 3 : 2]);
        picture.SetPixel(1, 1, Brass[4]);
        if (thick > Thin) picture.SetPixel(2, 2, Brass[0]);
        return picture;
    }

    /// <summary>The glass: a wall in a few flat tones under a round head of brass, light from above, a floor to stand on, and two streaks where the glass takes the light.</summary>
    public static PixelCanvas Glass()
    {
        const int w = GlassWide, h = GlassHigh, foot = 15;
        var picture = new PixelCanvas(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                double ax = x + 0.5 - w / 2.0, head = (w / 2.0 - Math.Sqrt(w / 2.0 * (w / 2.0) - ax * ax)) * 0.62;
                if (y < head - 0.5) continue;
                double dx = ax / (w * 0.62), dy = (y - h * 0.40) / (h * 0.62), far = Math.Sqrt(dx * dx + dy * dy);
                Rgba c = deep[Math.Clamp((int)(4.9 - far * 4.6), 0, 4)];
                if (y >= h - foot)
                {
                    double rx = ax / (w * 0.46), ry = (y - (h - 7)) / 6.0;
                    c = floor[y == h - foot ? 2 : rx * rx + ry * ry < 1 ? 1 : 0];
                }
                picture.SetPixel(x, y, y < head + 0.6 || x == 0 || x == w - 1 ? Brass[2] : c);
            }
        foreach ((int off, int wide) in ((int, int)[])[(-6, 3), (1, 1)])
            for (int y = 8; y < h - foot - 3; y++)
                for (int k = 0; k < wide; k++)
                {
                    int x = (int)(w - 4 + off - y * 0.5 + k);
                    if (x > 2 && x < w - 3 && picture.GetPixel(x, y) is { A: 255 } c) picture.SetPixel(x, y, new Rgba((byte)Math.Min(255, c.R + 16), (byte)Math.Min(255, c.G + 20), (byte)Math.Min(255, c.B + 22), 255));
                }
        return picture;
    }
}
