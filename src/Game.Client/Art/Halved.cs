// A picture half as broad and half as high (decision 0250), for the few places where a thing stands small beside a number. Nothing is blurred: of every four pixels one is kept, that which is most like what there is of the four, so that all its tones are the picture's own; and where fewer than two of the four
// are there, none.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class Halved
{
    // From the first pixel there is to the last, each way; its right end is −1 if there is none.
    static (int Left, int Top, int Right, int Bottom) Bounds(PixelCanvas picture)
    {
        (int left, int top, int right, int bottom) = (picture.Width, picture.Height, -1, -1);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                if (picture.GetPixel(x, y).A > 127) (left, top, right, bottom) = (Math.Min(left, x), Math.Min(top, y), Math.Max(right, x), Math.Max(bottom, y));
        return (left, top, right, bottom);
    }

    /// <summary>The picture as large as it is, with nothing round it.</summary>
    public static PixelCanvas Trimmed(PixelCanvas picture)
    {
        (int left, int top, int right, int bottom) = Bounds(picture);
        if (right < 0) return new PixelCanvas(1, 1);
        var trimmed = new PixelCanvas(right - left + 1, bottom - top + 1);
        for (int y = 0; y < trimmed.Height; y++)
            for (int x = 0; x < trimmed.Width; x++) trimmed.SetPixel(x, y, picture.GetPixel(left + x, top + y));
        return trimmed;
    }

    public static PixelCanvas Of(PixelCanvas picture)
    {
        // (From the first pixel there is, so that what stands an odd pixel in from the edge is not cut in two.)
        (int left, int top, int right, int bottom) = Bounds(picture);
        if (right < 0) return new PixelCanvas(1, 1);
        var small = new PixelCanvas((right - left) / 2 + 1, (bottom - top) / 2 + 1);
        Span<Rgba> four = stackalloc Rgba[4];
        for (int y = 0; y < small.Height; y++)
            for (int x = 0; x < small.Width; x++)
            {
                int n = 0;
                for (int k = 0; k < 4; k++)
                {
                    int px = left + 2 * x + k % 2, py = top + 2 * y + k / 2;
                    if (px < picture.Width && py < picture.Height && picture.GetPixel(px, py) is { A: > 127 } c) four[n++] = c;
                }
                if (n < 2) continue;
                (double r, double g, double b) = (0, 0, 0);
                for (int k = 0; k < n; k++) (r, g, b) = (r + four[k].R / (double)n, g + four[k].G / (double)n, b + four[k].B / (double)n);
                (int best, double least) = (0, double.MaxValue);
                for (int k = 0; k < n; k++)
                {
                    double off = (four[k].R - r) * (four[k].R - r) + (four[k].G - g) * (four[k].G - g) + (four[k].B - b) * (four[k].B - b);
                    if (off < least) (best, least) = (k, off);
                }
                small.SetPixel(x, y, four[best]);
            }
        return small;
    }
}
