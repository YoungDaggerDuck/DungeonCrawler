// What the tests (and the renders' list) measure of sound (engine guide §10, §11): pitch, loudness, the largest
// step between two samples (a click), and so on. Offline only: nothing here is used while the game plays.

namespace Engine.Audio;

public static class Measure
{
    /// <summary>The loudest sample, as a size.</summary>
    public static double Peak(ReadOnlySpan<float> s)
    {
        double most = 0;
        foreach (float v in s) most = Math.Max(most, Math.Abs(v));
        return most;
    }

    /// <summary>The root of the mean square: how loud a stretch is on the whole.</summary>
    public static double Rms(ReadOnlySpan<float> s)
    {
        if (s.IsEmpty) return 0;
        double sum = 0;
        foreach (float v in s) sum += (double)v * v;
        return Math.Sqrt(sum / s.Length);
    }

    /// <summary>
    /// The largest step between one sample and the next of the same channel, for samples that hold some
    /// channels in turn (2 for stereo): what a click is made of.
    /// </summary>
    public static double LargestStep(ReadOnlySpan<float> s, int channels = 1, int from = 0, int to = -1)
    {
        if (to < 0) to = s.Length / channels;
        double most = 0;
        for (int i = Math.Max(from, 1); i < to; i++)
            for (int c = 0; c < channels; c++)
                most = Math.Max(most, Math.Abs(s[i * channels + c] - s[(i - 1) * channels + c]));
        return most;
    }

    /// <summary>One channel of interleaved samples.</summary>
    public static float[] Channel(ReadOnlySpan<float> s, int channel, int channels = 2)
    {
        var one = new float[s.Length / channels];
        for (int i = 0; i < one.Length; i++) one[i] = s[i * channels + channel];
        return one;
    }

    /// <summary>
    /// The pitch of a stretch, in Hz, looked for between two frequencies: the lag at which the stretch is most
    /// like itself (past where it is like itself only for being a few samples on),
    /// taken at the first that is nearly the best (so an octave down is not taken for it), then
    /// measured again over as many periods as fit in half the stretch, between samples. 0 if there is none.
    /// </summary>
    public static double Pitch(ReadOnlySpan<float> s, double lowHz, double highHz)
    {
        int shortest = Math.Max(2, (int)Math.Floor(Tape.Rate / highHz)), longest = (int)Math.Ceiling(Tape.Rate / lowHz);
        if (longest * 2 >= s.Length) return 0;

        var like = new double[longest + 2];
        for (int lag = shortest - 1; lag <= longest + 1; lag++) like[lag] = Likeness(s, lag);
        // A stretch is always like itself a few samples on: the search begins where that likeness has fallen away.
        int from = shortest;
        while (from < longest && like[from + 1] <= like[from]) from++;
        double best = 0;
        for (int lag = from; lag <= longest; lag++) best = Math.Max(best, like[lag]);
        if (best <= 0.3) return 0;

        int period = 0;
        for (int lag = from; lag <= longest; lag++)
        {
            if (like[lag] < best * 0.92) continue;
            while (lag < longest && like[lag + 1] > like[lag]) lag++;
            period = lag;
            break;
        }
        double first = period + Between(like[period - 1], like[period], like[period + 1]);

        // Over many periods the same error in the lag is a smaller error in the period.
        int k = (int)(s.Length / 2 / first);
        if (k <= 1) return Tape.Rate / first;
        int middle = (int)Math.Round(first * k), top = middle;
        double highest = double.MinValue;
        for (int lag = middle - 3; lag <= middle + 3; lag++)
        {
            double l = Likeness(s, lag);
            if (l > highest) (highest, top) = (l, lag);
        }
        double refined = top + Between(Likeness(s, top - 1), highest, Likeness(s, top + 1));
        return Tape.Rate * k / refined;
    }

    // How alike a stretch is to itself some samples on, from -1 to 1.
    static double Likeness(ReadOnlySpan<float> s, int lag)
    {
        double both = 0, a = 0, b = 0;
        for (int i = 0; i + lag < s.Length; i++)
        {
            double x = s[i], y = s[i + lag];
            both += x * y;
            a += x * x;
            b += y * y;
        }
        return a <= 0 || b <= 0 ? 0 : both / Math.Sqrt(a * b);
    }

    // Where the top of a parabola through three heights is, from -0.5 to 0.5 about the middle one.
    static double Between(double before, double at, double after)
    {
        double bend = before - 2 * at + after;
        return Math.Abs(bend) < 1e-12 ? 0 : Math.Clamp(0.5 * (before - after) / bend, -0.5, 0.5);
    }
}
