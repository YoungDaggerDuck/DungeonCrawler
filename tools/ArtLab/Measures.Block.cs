// Measures of a wall as a block (docs/art/walls.md): how tall a block alone stands, how much of that is its
// top, how much of the top is dark, and how many rows of top show lit above a wall's face.
// The table is in Measures.cs.

namespace ArtLab;

public static partial class Measures
{
    // The rows a mark names, or nothing if the subject has no such mark.
    static (int First, int Last)? Rows(Subject subject, string mark) =>
        subject.Marks.TryGetValue(mark, out int[]? rows) ? (rows[0], Math.Min(rows[1], subject.Picture.Height - 1)) : null;

    // The mean brightness of the pixels of a row that are there.
    static float RowBrightness(Sight s, int row)
    {
        float sum = 0;
        int count = 0;
        for (int x = 0; x < s.Width; x++)
        {
            if (!s.There[row * s.Width + x]) continue;
            sum += s.Luminance[row * s.Width + x];
            count++;
        }
        return count == 0 ? 0 : sum / count;
    }

    // A block alone is a tile wide, so its height against its width is its height in tiles.
    static double? BlockHeight(Subject subject) => (double)subject.Picture.Height / subject.Picture.Width;

    static double? TopShare(Subject subject) =>
        Rows(subject, "face") is { } face ? 100.0 * face.First / subject.Picture.Height : null;

    // Dark is under a third of what the brightest tenth of the top is.
    static double? TopDark(Subject subject)
    {
        if (Rows(subject, "face") is not { } face || face.First == 0) return null;
        Sight s = Sight.Of(subject.Lit);
        bool InTop(int i) => i / s.Width < face.First && s.There[i];
        float bright = s.Percentile(s.Luminance, 0.9, InTop);
        if (bright < 1) return null;
        int dark = 0, all = 0;
        for (int i = 0; i < face.First * s.Width; i++)
        {
            if (!s.There[i]) continue;
            all++;
            if (s.Luminance[i] < bright / 3) dark++;
        }
        return all == 0 ? null : 100.0 * dark / all;
    }

    // Counted up from the face: the rows of top that are at least a third as bright as the face is.
    static double? LipRows(Subject subject)
    {
        if (Rows(subject, "top") is not { } top || Rows(subject, "face") is not { } face) return null;
        Sight s = Sight.Of(subject.Lit);
        float faceBrightness = s.Percentile(s.Luminance, 0.5, i => i / s.Width >= face.First && i / s.Width <= face.Last);
        if (faceBrightness < 1) return null;
        int lit = 0;
        for (int row = top.Last; row >= top.First && RowBrightness(s, row) >= faceBrightness / 3; row--) lit++;
        return lit;
    }
}
