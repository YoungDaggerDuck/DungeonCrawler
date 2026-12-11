// A thing with a silhouette: a figure, a creature, an object. Its edge (is there an ink outline, or a darker
// shade of the thing's own colour), its tones, its noise, and where its light comes from.
// The table is in Measures.cs.

using Engine.Graphics;

namespace ArtLab;

public static partial class Measures
{
    /// <summary>Under this brightness, of 255, a pixel counts as near black: an ink outline is made of these.</summary>
    public const float NearBlack = 38;

    // True for a pixel of the thing with empty space on at least one of its four sides.
    static bool OnEdge(Sight s, int x, int y) =>
        s.IsThere(x, y) && (!s.IsThere(x - 1, y) || !s.IsThere(x + 1, y) || !s.IsThere(x, y - 1) || !s.IsThere(x, y + 1));

    static double? Colours(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        var seen = new HashSet<Rgba>();
        for (int i = 0; i < s.Colour.Length; i++)
            if (s.There[i]) seen.Add(s.Colour[i]);
        return seen.Count;
    }

    static double? EdgeBlack(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        int edge = 0, black = 0;
        for (int y = 0; y < s.Height; y++)
            for (int x = 0; x < s.Width; x++)
            {
                if (!OnEdge(s, x, y)) continue;
                edge++;
                if (s.Luminance[y * s.Width + x] < NearBlack) black++;
            }
        return edge < 8 ? null : 100.0 * black / edge;
    }

    static double? EdgeToInside(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        double edge = 0, inside = 0;
        int edges = 0, insides = 0;
        for (int y = 0; y < s.Height; y++)
            for (int x = 0; x < s.Width; x++)
            {
                if (!s.IsThere(x, y)) continue;
                if (OnEdge(s, x, y)) { edge += s.Luminance[y * s.Width + x]; edges++; }
                else { inside += s.Luminance[y * s.Width + x]; insides++; }
            }
        return edges < 8 || insides < 8 || inside <= 0 ? null : (edge / edges) / (inside / insides);
    }

    static double? SpriteColour(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        double sum = 0;
        for (int i = 0; i < s.Saturation.Length; i++)
            if (s.There[i]) sum += s.Saturation[i];
        return s.Count == 0 ? null : 100 * sum / s.Count;
    }

    static double? Contrast(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        return s.Count < 20 ? null : s.Percentile(s.Luminance, 0.95) - s.Percentile(s.Luminance, 0.05);
    }

    static double? Orphans(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        int orphans = 0;
        for (int y = 0; y < s.Height; y++)
            for (int x = 0; x < s.Width; x++)
            {
                if (!s.IsThere(x, y)) continue;
                Rgba c = s.Colour[y * s.Width + x];
                bool alone = true;
                foreach ((int dx, int dy) in new[] { (-1, 0), (1, 0), (0, -1), (0, 1) })
                    if (s.IsThere(x + dx, y + dy) && s.Colour[(y + dy) * s.Width + x + dx] == c) alone = false;
                if (alone) orphans++;
            }
        return s.Count < 20 ? null : 100.0 * orphans / s.Count;
    }

    static double? LightFromUpperLeft(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        // The thing's own box, so that empty space round it does not move the line between the halves.
        int x0 = s.Width, y0 = s.Height, x1 = -1, y1 = -1;
        for (int y = 0; y < s.Height; y++)
            for (int x = 0; x < s.Width; x++)
                if (s.IsThere(x, y)) (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
        if (x1 < 0) return null;
        double upper = 0, lower = 0;
        int uppers = 0, lowers = 0;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                if (!s.IsThere(x, y)) continue;
                double across = (x - x0 + 0.5) / (x1 - x0 + 1), down = (y - y0 + 0.5) / (y1 - y0 + 1);
                if (across + down < 1) { upper += s.Luminance[y * s.Width + x]; uppers++; }
                else { lower += s.Luminance[y * s.Width + x]; lowers++; }
            }
        return uppers < 8 || lowers < 8 || lower <= 0 ? null : (upper / uppers) / (lower / lowers);
    }

    /// <summary>The box round everything of a picture that is there: for the size of a figure.</summary>
    public static (int Width, int Height) BoxOf(PixelCanvas picture)
    {
        Sight s = Sight.Of(picture);
        int x0 = s.Width, y0 = s.Height, x1 = -1, y1 = -1;
        for (int y = 0; y < s.Height; y++)
            for (int x = 0; x < s.Width; x++)
                if (s.IsThere(x, y)) (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
        return x1 < 0 ? (0, 0) : (x1 - x0 + 1, y1 - y0 + 1);
    }
}
