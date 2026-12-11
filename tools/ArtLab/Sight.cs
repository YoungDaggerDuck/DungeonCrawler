// A picture as the measures want it: each pixel's colour, how bright it looks, how strongly coloured it is,
// and whether it is there at all. Made once for a picture and kept.

using System.Runtime.CompilerServices;
using Engine.Graphics;

namespace ArtLab;

public sealed class Sight
{
    static readonly ConditionalWeakTable<PixelCanvas, Sight> kept = [];

    public int Width { get; }
    public int Height { get; }

    /// <summary>How bright each pixel looks, from 0 to 255: 0.299 R + 0.587 G + 0.114 B.</summary>
    public float[] Luminance { get; }

    /// <summary>How strongly coloured each pixel is, from 0 to 1: (max − min) / max of its channels.</summary>
    public float[] Saturation { get; }

    /// <summary>Each pixel's hue in degrees from 0 (red) through 120 (green) and 240 (blue). 0 for a grey.</summary>
    public float[] Hue { get; }

    public Rgba[] Colour { get; }

    /// <summary>True where the pixel is more than half there.</summary>
    public bool[] There { get; }

    public int Count { get; }

    Sight(PixelCanvas picture)
    {
        (Width, Height) = (picture.Width, picture.Height);
        int n = Width * Height;
        (Luminance, Saturation, Hue, Colour, There) = (new float[n], new float[n], new float[n], new Rgba[n], new bool[n]);
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                int i = y * Width + x;
                Rgba c = picture.GetPixel(x, y);
                Colour[i] = c;
                There[i] = c.A > 127;
                if (!There[i]) continue;
                Count++;
                Luminance[i] = 0.299f * c.R + 0.587f * c.G + 0.114f * c.B;
                int max = Math.Max(c.R, Math.Max(c.G, c.B)), min = Math.Min(c.R, Math.Min(c.G, c.B));
                Saturation[i] = max == 0 ? 0 : (max - min) / (float)max;
                if (max == min) continue;
                float d = max - min;
                float hue = max == c.R ? (c.G - c.B) / d % 6 : max == c.G ? (c.B - c.R) / d + 2 : (c.R - c.G) / d + 4;
                Hue[i] = (hue * 60 + 360) % 360;
            }
        }
    }

    public static Sight Of(PixelCanvas picture) => kept.GetValue(picture, static p => new Sight(p));

    public bool IsThere(int x, int y) => (uint)x < (uint)Width && (uint)y < (uint)Height && There[y * Width + x];

    /// <summary>The value below which a share of the picture's pixels lie, for one of its arrays: 0.5 is the median.</summary>
    public float Percentile(float[] values, double share, Func<int, bool>? among = null)
    {
        var list = new List<float>(Count);
        for (int i = 0; i < values.Length; i++)
            if (There[i] && (among == null || among(i))) list.Add(values[i]);
        if (list.Count == 0) return 0;
        list.Sort();
        return list[Math.Clamp((int)(share * list.Count), 0, list.Count - 1)];
    }
}
