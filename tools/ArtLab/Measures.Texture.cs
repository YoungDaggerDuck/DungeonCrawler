// How a surface is made: its grain, its specks, its details, and whether it repeats from tile to tile.
// All of these compare a pixel with those near it, as a share of their brightness, so they come out the same
// in bright light and in dim and can be taken from a lit screenshot and from unlit art alike.
// The table is in Measures.cs.

namespace ArtLab;

public static partial class Measures
{
    static double? Grain(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        double sum = 0;
        int n = 0;
        for (int y = 1; y < s.Height - 1; y++)
        {
            for (int x = 1; x < s.Width - 1; x++)
            {
                int i = y * s.Width + x;
                if (!s.There[i] || !s.There[i - 1] || !s.There[i + 1] || !s.There[i - s.Width] || !s.There[i + s.Width]) continue;
                float round = (s.Luminance[i - 1] + s.Luminance[i + 1] + s.Luminance[i - s.Width] + s.Luminance[i + s.Width]) / 4;
                if (round < 8) continue;
                sum += Math.Abs(s.Luminance[i] - round) / round;
                n++;
            }
        }
        return n < 100 ? null : 100 * sum / n;
    }

    static double? Specks(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        Span<float> near = stackalloc float[8];
        int specks = 0, n = 0;
        for (int y = 1; y < s.Height - 1; y++)
        {
            for (int x = 1; x < s.Width - 1; x++)
            {
                int i = y * s.Width + x, k = 0;
                bool whole = s.There[i];
                for (int dy = -1; dy <= 1 && whole; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        int j = i + dy * s.Width + dx;
                        if (!s.There[j]) { whole = false; break; }
                        near[k++] = s.Luminance[j];
                    }
                if (!whole) continue;
                near.Sort();
                float middle = (near[3] + near[4]) / 2;
                if (middle < 8) continue;
                n++;
                if (Math.Abs(s.Luminance[i] - middle) > middle / 25) specks++;
            }
        }
        return n < 100 ? null : 100.0 * specks / n;
    }

    // The mean brightness of the square of pixels within `reach` of each pixel, by summing once.
    static float[] LocalMean(Sight s, int reach)
    {
        int w = s.Width, h = s.Height;
        var sums = new double[(w + 1) * (h + 1)];
        var counts = new int[(w + 1) * (h + 1)];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x, at = (y + 1) * (w + 1) + x + 1;
                sums[at] = sums[at - 1] + sums[at - (w + 1)] - sums[at - (w + 1) - 1] + (s.There[i] ? s.Luminance[i] : 0);
                counts[at] = counts[at - 1] + counts[at - (w + 1)] - counts[at - (w + 1) - 1] + (s.There[i] ? 1 : 0);
            }
        var mean = new float[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int x0 = Math.Max(0, x - reach), y0 = Math.Max(0, y - reach), x1 = Math.Min(w, x + reach + 1), y1 = Math.Min(h, y + reach + 1);
                int a = y0 * (w + 1) + x0, b = y0 * (w + 1) + x1, c = y1 * (w + 1) + x0, d = y1 * (w + 1) + x1;
                int count = counts[d] - counts[b] - counts[c] + counts[a];
                mean[y * w + x] = count == 0 ? 0 : (float)((sums[d] - sums[b] - sums[c] + sums[a]) / count);
            }
        return mean;
    }

    static double? Details(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        float[] round = LocalMean(s, 4);
        int dark = 0, n = 0;
        for (int i = 0; i < round.Length; i++)
        {
            if (!s.There[i] || round[i] < 8) continue;
            n++;
            if (s.Luminance[i] < round[i] * 0.86f) dark++;
        }
        return n < 100 ? null : 100.0 * dark / n;
    }

    // What is left of each pixel's brightness when the brightness round it is taken away, as a share of it.
    static float[] Fine(Sight s)
    {
        float[] round = LocalMean(s, 3);
        var fine = new float[round.Length];
        for (int i = 0; i < fine.Length; i++)
            fine[i] = s.There[i] && round[i] >= 8 ? (s.Luminance[i] - round[i]) / round[i] : float.NaN;
        return fine;
    }

    // How alike the fine texture is to itself moved by (dx, dy): 1 the same, 0 unrelated.
    static double Alike(float[] fine, int w, int h, int dx, int dy)
    {
        double both = 0, a2 = 0, b2 = 0;
        for (int y = 0; y < h - dy; y++)
            for (int x = 0; x < w - dx; x++)
            {
                float a = fine[y * w + x], b = fine[(y + dy) * w + x + dx];
                if (float.IsNaN(a) || float.IsNaN(b)) continue;
                both += a * b;
                a2 += a * a;
                b2 += b * b;
            }
        return a2 <= 0 || b2 <= 0 ? 0 : both / Math.Sqrt(a2 * b2);
    }

    static double? Repeat(Subject subject)
    {
        const int tile = 16;
        Sight s = Sight.Of(subject.Picture);
        bool across = s.Width >= tile * 3, down = s.Height >= tile * 3;
        if (!across && !down) return null;
        float[] fine = Fine(s);
        double worst = 0;
        if (across)
        {
            double others = (Alike(fine, s.Width, s.Height, 11, 0) + Alike(fine, s.Width, s.Height, 13, 0) + Alike(fine, s.Width, s.Height, 19, 0) + Alike(fine, s.Width, s.Height, 21, 0)) / 4;
            worst = Math.Max(worst, Alike(fine, s.Width, s.Height, tile, 0) - others);
        }
        if (down)
        {
            double others = (Alike(fine, s.Width, s.Height, 0, 11) + Alike(fine, s.Width, s.Height, 0, 13) + Alike(fine, s.Width, s.Height, 0, 19) + Alike(fine, s.Width, s.Height, 0, 21)) / 4;
            worst = Math.Max(worst, Alike(fine, s.Width, s.Height, 0, tile) - others);
        }
        return 100 * worst;
    }
}
