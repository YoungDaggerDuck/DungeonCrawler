// A whole screen: how much of it is dark, and how bright and how strongly coloured the rest is. The owner's
// cohesive references are dark screens with pools of warm light, and these say whether ours is one of those.
// The table is in Measures.cs.

namespace ArtLab;

public static partial class Measures
{
    /// <summary>Under this brightness, of 255, a pixel of a screen counts as dark.</summary>
    public const float DarkUnder = 12;

    /// <summary>Over this brightness, of 255, a pixel of a screen counts as bright.</summary>
    public const float BrightOver = 150;

    static double? Dark(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        int dark = 0;
        for (int i = 0; i < s.Luminance.Length; i++)
            if (s.Luminance[i] < DarkUnder) dark++;
        return 100.0 * dark / s.Luminance.Length;
    }

    static double? Bright(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        int bright = 0;
        for (int i = 0; i < s.Luminance.Length; i++)
            if (s.Luminance[i] > BrightOver) bright++;
        return 100.0 * bright / s.Luminance.Length;
    }

    static double? SceneBrightness(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        float middle = s.Percentile(s.Luminance, 0.5, i => s.Luminance[i] >= DarkUnder);
        return middle <= 0 ? null : middle;
    }

    static double? SceneColour(Subject subject)
    {
        Sight s = Sight.Of(subject.Picture);
        double sum = 0;
        int n = 0;
        for (int i = 0; i < s.Luminance.Length; i++)
            if (s.Luminance[i] >= DarkUnder) { sum += s.Saturation[i]; n++; }
        return n < 100 ? null : 100 * sum / n;
    }
}
