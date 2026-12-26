// Comparing pictures in tests: a failure says how many pixels differ and names the first.

using Engine.Graphics;
using Engine.Testing;

namespace Tests;

public static class Pixels
{
    /// <summary>Fails unless both pictures have the same size and exactly the same pixels.</summary>
    public static void Same(PixelCanvas expected, PixelCanvas actual, string message)
    {
        if (expected.Width != actual.Width || expected.Height != actual.Height)
            Check.Fail($"{message} The sizes differ: expected {expected.Width} x {expected.Height}, but it was {actual.Width} x {actual.Height}.");

        int different = 0, firstX = 0, firstY = 0;
        for (int y = 0; y < expected.Height; y++)
        {
            for (int x = 0; x < expected.Width; x++)
            {
                if (expected.GetPacked(x, y) == actual.GetPacked(x, y)) continue;
                if (different++ == 0) (firstX, firstY) = (x, y);
            }
        }
        if (different > 0)
            Check.Fail($"{message} {different} pixels differ; the first is at ({firstX}, {firstY}): expected " +
                       $"{Show(expected.GetPacked(firstX, firstY))}, but it was {Show(actual.GetPacked(firstX, firstY))}.");
    }

    /// <summary>True if both pictures have the same size and exactly the same pixels.</summary>
    public static bool Equal(PixelCanvas a, PixelCanvas b) =>
        a.Width == b.Width && a.Height == b.Height && a.Pixels.SequenceEqual(b.Pixels);

    /// <summary>A hash of a picture's pixels, to tell pictures apart in a set.</summary>
    public static ulong Hash(PixelCanvas picture)
    {
        ulong h = 14695981039346656037UL;
        foreach (uint p in picture.Pixels) h = (h ^ p) * 1099511628211UL;
        return h;
    }

    /// <summary>The largest difference in any channel of any pixel, for pictures that need only be close.</summary>
    public static int LargestDifference(PixelCanvas a, PixelCanvas b)
    {
        int worst = 0;
        for (int i = 0; i < a.Pixels.Length; i++)
        {
            uint p = a.Pixels[i], q = b.Pixels[i];
            for (int shift = 0; shift < 32; shift += 8)
                worst = Math.Max(worst, Math.Abs((int)((p >> shift) & 0xFF) - (int)((q >> shift) & 0xFF)));
        }
        return worst;
    }

    /// <summary>A picture enlarged by a whole number, for looking at.</summary>
    public static PixelCanvas Enlarged(PixelCanvas picture, int times)
    {
        var big = new PixelCanvas(picture.Width * times, picture.Height * times);
        big.Blend = BlendMode.Copy;
        big.DrawImage(picture, 0, 0, big.Width, big.Height);
        return big;
    }

    /// <summary>A picture made smaller by a whole number, a pixel of every so many taken, for a sheet of large windows.</summary>
    public static PixelCanvas Shrunk(PixelCanvas picture, int times)
    {
        var small = new PixelCanvas(picture.Width / times, picture.Height / times);
        for (int y = 0; y < small.Height; y++)
            for (int x = 0; x < small.Width; x++)
                small.SetPixel(x, y, picture.GetPixel(x * times, y * times));
        return small;
    }

    /// <summary>Pictures laid side by side on a dark ground with a gap between, for a sheet to look at.</summary>
    public static PixelCanvas Row(int gap, params PixelCanvas[] pictures)
    {
        int width = pictures.Sum(p => p.Width) + gap * (pictures.Length + 1), height = pictures.Max(p => p.Height) + gap * 2;
        var sheet = new PixelCanvas(width, height);
        sheet.Fill(Rgba.Hex("#2a2438"));
        int x = gap;
        foreach (PixelCanvas p in pictures)
        {
            sheet.DrawImage(p, x, gap);
            x += p.Width + gap;
        }
        return sheet;
    }

    /// <summary>Pictures stacked one under another on a dark ground.</summary>
    public static PixelCanvas Column(int gap, params PixelCanvas[] pictures)
    {
        int width = pictures.Max(p => p.Width) + gap * 2, height = pictures.Sum(p => p.Height) + gap * (pictures.Length + 1);
        var sheet = new PixelCanvas(width, height);
        sheet.Fill(Rgba.Hex("#2a2438"));
        int y = gap;
        foreach (PixelCanvas p in pictures)
        {
            sheet.DrawImage(p, gap, y);
            y += p.Height + gap;
        }
        return sheet;
    }

    static string Show(uint packed) =>
        $"({packed & 0xFF}, {(packed >> 8) & 0xFF}, {(packed >> 16) & 0xFF}, {packed >> 24}) premultiplied";
}
