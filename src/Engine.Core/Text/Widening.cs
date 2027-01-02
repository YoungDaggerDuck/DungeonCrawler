// The ring round a letter (Font.cs): the letter made wider on every side.

namespace Engine.Text;

public static class Widening
{
    /// <summary>
    /// Everything within `reach` of the ink, from the distance to the nearest inked pixel of a square round each place. First how far the nearest ink is up or down in every place's own column, in two walks along it; then, for each place, the
    /// least of what that comes to with how far off the column is. (Until decision 0252 each place looked at the whole square: the name of a place, in letters six times their size with a ring round them, took a tenth of a second to write the first time, and that frame was dropped.)
    /// </summary>
    public static byte[] Of(byte[] ink, int w, int h, double reach)
    {
        int r = (int)Math.Ceiling(reach) + 1, none = r + 1;
        byte[] wide = new byte[ink.Length];
        var down = new int[ink.Length];
        for (int x = 0; x < w; x++)
        {
            int far = none;
            for (int y = 0; y < h; y++) down[y * w + x] = far = ink[y * w + x] >= 128 ? 0 : Math.Min(none, far + 1);
            far = none;
            for (int y = h - 1; y >= 0; y--)
            {
                far = ink[y * w + x] >= 128 ? 0 : Math.Min(none, far + 1);
                if (far < down[y * w + x]) down[y * w + x] = far;
            }
        }
        for (int y = 0; y < h; y++)
        {
            ReadOnlySpan<int> row = down.AsSpan(y * w, w);
            for (int x = 0; x < w; x++)
            {
                if (row[x] == 0)
                {
                    wide[y * w + x] = 255;
                    continue;
                }
                int best = int.MaxValue;
                for (int u = Math.Max(0, x - r), last = Math.Min(w - 1, x + r); u <= last; u++)
                {
                    if (row[u] > r) continue;
                    int dx = u - x, d2 = dx * dx + row[u] * row[u];
                    if (d2 < best) best = d2;
                }
                if (best == int.MaxValue)
                {
                    wide[y * w + x] = ink[y * w + x];
                    continue;
                }
                double cover = Num.Clamp(reach + 1 - Math.Sqrt(best), 0, 1);
                wide[y * w + x] = (byte)Math.Max(ink[y * w + x], (int)(cover * 255 + 0.5));
            }
        }
        return wide;
    }
}
