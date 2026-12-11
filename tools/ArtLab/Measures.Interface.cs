// Measures of the interface (Measures.cs is the hub). The interface is our own design, so these are shown
// beside the references' and never scored: what they say is for the owner to read on the sheet.

namespace ArtLab;

public static partial class Measures
{
    /// <summary>
    /// From one slot of a hotbar to the next, in art pixels: the length over which the row's brightness, column
    /// by column, best repeats itself.
    /// </summary>
    static double? SlotPitch(Subject s)
    {
        var p = s.Picture;
        if (p.Width < 40) return null;
        var column = new double[p.Width];
        for (int x = 0; x < p.Width; x++)
        {
            double sum = 0;
            for (int y = 0; y < p.Height; y++)
            {
                var c = p.GetPixel(x, y);
                sum += (c.R + c.G + c.B) / 3.0 * c.A / 255.0;
            }
            column[x] = sum / p.Height;
        }
        double mean = column.Average();
        int best = 0;
        double bestMatch = double.MinValue;
        for (int shift = 12; shift <= 40 && shift < p.Width / 2; shift++)
        {
            double match = 0;
            for (int x = 0; x + shift < p.Width; x++) match += (column[x] - mean) * (column[x + shift] - mean);
            match /= p.Width - shift;
            if (match > bestMatch) (best, bestMatch) = (shift, match);
        }
        return best;
    }

    /// <summary>How bright a slot's inside is, of 255: the middle brightness of a hotbar's pixels, which are mostly the slots' insides.</summary>
    static double? WellDarkness(Subject s)
    {
        var p = s.Picture;
        var values = new List<double>();
        for (int y = 0; y < p.Height; y++)
            for (int x = 0; x < p.Width; x++)
            {
                var c = p.GetPixel(x, y);
                if (c.A > 0) values.Add((c.R + c.G + c.B) / 3.0 * c.A / 255.0);
            }
        if (values.Count == 0) return null;
        values.Sort();
        return values[values.Count / 2];
    }
}
