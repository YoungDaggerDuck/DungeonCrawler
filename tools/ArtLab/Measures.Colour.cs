// The colour of a surface where the light is on it: how bright, how strongly coloured, what hue. These are
// taken from the brightest quarter of a surface as it looks under a torch (Subject.Lit), because a reference
// part is a piece of a lit screen and dims towards its far side. The table is in Measures.cs.

namespace ArtLab;

public static partial class Measures
{
    // The pixels of the brightest quarter.
    static (Sight Sight, float Floor) BrightQuarter(Subject subject)
    {
        Sight s = Sight.Of(subject.Lit);
        return (s, s.Percentile(s.Luminance, 0.75));
    }

    static double? LitBrightness(Subject subject)
    {
        (Sight s, float floor) = BrightQuarter(subject);
        double sum = 0;
        int n = 0;
        for (int i = 0; i < s.Luminance.Length; i++)
            if (s.There[i] && s.Luminance[i] >= floor) { sum += s.Luminance[i]; n++; }
        return n == 0 ? null : sum / n;
    }

    static double? LitColour(Subject subject)
    {
        (Sight s, float floor) = BrightQuarter(subject);
        double sum = 0;
        int n = 0;
        for (int i = 0; i < s.Luminance.Length; i++)
            if (s.There[i] && s.Luminance[i] >= floor) { sum += s.Saturation[i]; n++; }
        return n == 0 ? null : 100 * sum / n;
    }

    static double? LitHue(Subject subject)
    {
        (Sight s, float floor) = BrightQuarter(subject);
        // Hues go round a circle, so they are averaged as directions, each weighed by how strongly coloured it is.
        double x = 0, y = 0;
        for (int i = 0; i < s.Luminance.Length; i++)
        {
            if (!s.There[i] || s.Luminance[i] < floor) continue;
            x += Math.Cos(s.Hue[i] * Math.PI / 180) * s.Saturation[i];
            y += Math.Sin(s.Hue[i] * Math.PI / 180) * s.Saturation[i];
        }
        return x == 0 && y == 0 ? null : (Math.Atan2(y, x) * 180 / Math.PI + 360) % 360;
    }

    static double? FaceToFloor(Subject subject)
    {
        if (!subject.Marks.TryGetValue("face", out int[]? face) || !subject.Marks.TryGetValue("floor", out int[]? floor)) return null;
        Sight s = Sight.Of(subject.Lit);
        float faceBrightness = s.Percentile(s.Luminance, 0.5, i => i / s.Width >= face[0] && i / s.Width <= face[1]);
        float floorBrightness = s.Percentile(s.Luminance, 0.5, i => i / s.Width >= floor[0] && i / s.Width <= floor[1]);
        return floorBrightness < 1 ? null : faceBrightness / floorBrightness;
    }
}
