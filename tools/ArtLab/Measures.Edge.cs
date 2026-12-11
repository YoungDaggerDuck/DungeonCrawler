// Measures of an edge: the line where the dark ends along the rim of a wall's top (docs/art/walls.md, "How
// edges run"). The table is in Measures.cs.
//
// A rim is a strip of picture across that edge, the dark along one of its long sides and what is lit along
// the other. For each pixel along the strip, the line is where, coming from the dark, the picture first is
// lit. How long the line's level stretches are, how far it wanders once its slow drift is taken out, and how
// many of its pixels stand alone, out of line with both the pixels beside them, tell an edge that runs in
// stones from a straight line roughened pixel by pixel.

namespace ArtLab;

public static partial class Measures
{
    // The line, a value for each pixel along the strip; nothing if the strip has no lit part.
    static int[]? EdgeLine(Subject subject)
    {
        Sight s = Sight.Of(subject.Lit);
        bool tall = s.Height > s.Width; // the edge runs down the picture, and the dark is at its left or its right
        int along = tall ? s.Height : s.Width, across = tall ? s.Width : s.Height;
        if (across < 4 || along < 24) return null;
        float At(int a, int c) => tall ? s.Luminance[a * s.Width + c] : s.Luminance[c * s.Width + a];

        // The dark side is the darker of the strip's two long sides.
        double first = 0, last = 0;
        for (int a = 0; a < along; a++)
        {
            first += At(a, 0) + At(a, 1);
            last += At(a, across - 1) + At(a, across - 2);
        }
        bool fromFirst = first < last;
        float lit = s.Percentile(s.Luminance, 0.75) / 5; // lit: a fifth as bright as the bright part of the strip
        if (lit < 1) return null;
        var line = new int[along];
        for (int a = 0; a < along; a++)
        {
            int c = 0;
            while (c < across && At(a, fromFirst ? c : across - 1 - c) < lit) c++;
            line[a] = c;
        }
        return line;
    }

    // How long a level stretch of the line is: its length over the number of times it steps.
    static double? EdgeRun(Subject subject)
    {
        if (EdgeLine(subject) is not { } line) return null;
        int steps = 0;
        for (int i = 1; i < line.Length; i++)
            if (line[i] != line[i - 1]) steps++;
        return (double)line.Length / Math.Max(1, steps);
    }

    // How far the line wanders from its own slow drift, which is its mean over the 17 pixels round a place.
    static double? EdgeBumps(Subject subject)
    {
        if (EdgeLine(subject) is not { } line) return null;
        double sum = 0;
        for (int i = 0; i < line.Length; i++)
        {
            int from = Math.Max(0, i - 8), to = Math.Min(line.Length - 1, i + 8);
            double slow = 0;
            for (int j = from; j <= to; j++) slow += line[j];
            double off = line[i] - slow / (to - from + 1);
            sum += off * off;
        }
        return Math.Sqrt(sum / line.Length);
    }

    // The share of the line's pixels that stand alone: further out, or further in, than both the pixels beside them.
    static double? EdgeAlone(Subject subject)
    {
        if (EdgeLine(subject) is not { } line) return null;
        int alone = 0;
        for (int i = 1; i < line.Length - 1; i++)
            if ((line[i] - line[i - 1]) * (line[i] - line[i + 1]) > 0) alone++;
        return 100.0 * alone / (line.Length - 2);
    }
}
