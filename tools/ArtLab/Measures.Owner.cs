// Measures for the owner's own pictures of a meadow (decision 0077), each a number from one picture as every measure
// is: the scale of a grass's texture, and how much of a screen is canopy and how much is bloom. The table is in
// Measures.cs; what compares ours with a part of theirs, two pictures at once, is in Matches.cs.

using Engine.Graphics;

namespace ArtLab;

public static partial class Measures
{
    // How alike a picture's brightness is to itself moved by (dx, dy), each pixel less the picture's mean: 1 the same,
    // 0 unrelated. With a shape, only where both pixels lie in it.
    static double Likeness(Sight s, double mean, int dx, int dy, PixelCanvas? within)
    {
        double both = 0, a2 = 0, b2 = 0;
        for (int y = 0; y < s.Height - dy; y++)
            for (int x = 0; x < s.Width - dx; x++)
            {
                if (within != null && (!In(within, x, y) || !In(within, x + dx, y + dy))) continue;
                double a = s.Luminance[y * s.Width + x] - mean, b = s.Luminance[(y + dy) * s.Width + x + dx] - mean;
                both += a * b;
                a2 += a * a;
                b2 += b * b;
            }
        return a2 <= 0 || b2 <= 0 ? 0 : both / Math.Sqrt(a2 * b2);
    }

    static bool In(PixelCanvas shape, int x, int y) => x < shape.Width && y < shape.Height && shape.GetPixel(x, y).A > 127;

    /// <summary>
    /// The distance, in pixels, at which a surface's brightness is half as like itself as at none: across and down, the
    /// mean of the two, between whole pixels by a straight line. It survives a picture's being averaged, which the grain
    /// does not, and tells leaves and drifts from noise.
    /// </summary>
    static double? TextureScale(Subject subject) => TextureScale(subject.Picture, null);

    /// <summary>The same of any picture, and with a shape only of what lies inside it: the scale of the leaves and lumps of a crown.</summary>
    public static double? TextureScale(PixelCanvas picture, PixelCanvas? within)
    {
        Sight s = Sight.Of(picture);
        if (s.Width < 20 || s.Height < 20) return null;
        double sum = 0;
        int n = 0;
        for (int y = 0; y < s.Height; y++)
            for (int x = 0; x < s.Width; x++)
                if (within == null || In(within, x, y)) (sum, n) = (sum + s.Luminance[y * s.Width + x], n + 1);
        if (n < 200) return null;
        double mean = sum / n;
        double Half(int ax, int ay)
        {
            double before = 1;
            for (int d = 1; d <= 12; d++)
            {
                double now = Likeness(s, mean, ax * d, ay * d, within);
                if (now <= 0.5) return d - 1 + (before - 0.5) / Math.Max(1e-9, before - now);
                before = now;
            }
            return 12;
        }
        return (Half(1, 0) + Half(0, 1)) / 2;
    }

    // The spread (standard deviation) of some numbers.
    static double SpreadOf(List<double> values)
    {
        if (values.Count < 2) return 0;
        double mean = values.Average();
        return Math.Sqrt(values.Sum(v => (v - mean) * (v - mean)) / values.Count);
    }

    /// <summary>
    /// The broad variation of a screen's grass over its fine variation (review 2, S7 and S1). Grass is a pixel that is
    /// green and lit (its green well over its red and blue, 60 of 255 bright and more: not a crown's shade, a flower
    /// or the dark). Blocks are 32 pixels square, two tiles; one less than half grass is left out.
    /// </summary>
    static double? BroadLight(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        const int block = 32;
        var means = new List<double>();
        var within = new List<double>();
        var here = new List<double>();
        for (int by = 0; by + block <= s.Height; by += block)
            for (int bx = 0; bx + block <= s.Width; bx += block)
            {
                here.Clear();
                for (int y = by; y < by + block; y++)
                    for (int x = bx; x < bx + block; x++)
                    {
                        int i = y * s.Width + x;
                        var c = s.Colour[i];
                        if (s.Luminance[i] >= 60 && c.G > c.R + 8 && c.G > c.B + 8) here.Add(s.Luminance[i]);
                    }
                if (here.Count < block * block / 2) continue;
                means.Add(here.Average());
                within.Add(SpreadOf(here));
            }
        if (means.Count < 8) return null;
        double fine = within.Average();
        return fine <= 0 ? null : SpreadOf(means) / fine;
    }

    // The dark and middle greens of leaves: green the strongest channel, clearly over red and blue, under 45 per cent
    // bright (its strongest channel under 115 of 255), and not so dark as to be the unlit edge of a place.
    // The lit part's brightness at its 90th centile over its 10th.
    static double? PoolContrast(Subject subject)
    {
        // Over blocks of eight by eight pixels, not pixels: a pool of light is broader than a blade, and grass woven of
        // bright and dark blades (decision 0094) would read as uneven light pixel by pixel. A block is lit when its mean is.
        Sight s = Sight.Of(subject.Picture);
        const int B = 8;
        int w = subject.Picture.Width, h = subject.Picture.Height;
        var lit = new List<float>();
        for (int by = 0; by + B <= h; by += B)
            for (int bx = 0; bx + B <= w; bx += B)
            {
                float sum = 0;
                for (int y = by; y < by + B; y++)
                    for (int x = bx; x < bx + B; x++)
                        sum += s.Luminance[y * w + x];
                float mean = sum / (B * B);
                if (mean >= 38) lit.Add(mean);
            }
        if (lit.Count < 30) return null;
        lit.Sort();
        return lit[lit.Count * 9 / 10] / (double)lit[lit.Count / 10];
    }

    // The mean hue (as a direction, weighed by how strongly coloured) of the lit part's darkest quarter less that of
    // its brightest quarter, from −180 to 180.
    static double? ShadeHue(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        var lit = new List<float>();
        for (int i = 0; i < s.Luminance.Length; i++)
            if (s.Luminance[i] >= 38) lit.Add(s.Luminance[i]);
        if (lit.Count < 100) return null;
        lit.Sort();
        float low = lit[lit.Count / 4], high = lit[lit.Count * 3 / 4];
        double dx = 0, dy = 0, bx = 0, by = 0;
        for (int i = 0; i < s.Luminance.Length; i++)
        {
            float l = s.Luminance[i];
            if (l < 38 || (l > low && l < high)) continue;
            double x = Math.Cos(s.Hue[i] * Math.PI / 180) * s.Saturation[i], y = Math.Sin(s.Hue[i] * Math.PI / 180) * s.Saturation[i];
            if (l <= low) (dx, dy) = (dx + x, dy + y);
            else (bx, by) = (bx + x, by + y);
        }
        if ((dx == 0 && dy == 0) || (bx == 0 && by == 0)) return null;
        double turn = (Math.Atan2(dy, dx) - Math.Atan2(by, bx)) * 180 / Math.PI;
        return turn > 180 ? turn - 360 : turn < -180 ? turn + 360 : turn;
    }

    static double? CanopyShare(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        int canopy = 0;
        for (int i = 0; i < s.Colour.Length; i++)
        {
            var c = s.Colour[i];
            if (s.Luminance[i] >= 38 && c.G < 115 && c.G > c.R + 12 && c.G > c.B + 12) canopy++;
        }
        return 100.0 * canopy / s.Colour.Length;
    }

    // Strongly coloured and neither green, brown nor teal: a hue from magenta round through red to yellow that is
    // bright (a brown is dark), or a blue or violet; or a pale near-white, which a white flower is.
    static double? BloomShare(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        int bloom = 0;
        for (int i = 0; i < s.Colour.Length; i++)
        {
            float hue = s.Hue[i], strong = s.Saturation[i], bright = s.Luminance[i];
            bool warm = (hue < 62 || hue >= 290) && strong > 0.35f && bright > 135;
            bool cool = hue is >= 205 and < 290 && strong > 0.3f && bright > 70;
            bool pale = strong < 0.22f && bright > 185;
            if (warm || cool || pale) bloom++;
        }
        return 100.0 * bloom / s.Colour.Length;
    }
}
