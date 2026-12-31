// The gestures a sound effect is made of (engine guide §10): a knock of a few resonances, a burst of noise, a
// swish, a ting and grains. Each lays itself on a tape at a time in seconds and adds to what is there, so a
// recipe is a few of them in a row, ended by Tape.Peak. What is random in one (its noise, where its grains
// fall) comes from the seeded source the recipe is handed, so a take is the same every time it is made.

namespace Engine.Audio;

public static class Gestures
{
    // How long a decay is followed: to -80 dB (e to the -9.2).
    const double Tail = 9.2;

    // The first moment of every gesture rises from silence over this long, so none starts with a step.
    const double Onset = 0.0003;

    /// <summary>
    /// A knock: a few resonances struck at once, each a sine that dies away (a thud, a tap, a clack). A mode is
    /// (times the pitch, how loud, times the decay); with none given, there is one at the pitch.
    /// </summary>
    public static void Knock(Tape t, double at, double hz, double decay, double gain, params ReadOnlySpan<(double Ratio, double Amp, double Decay)> modes)
    {
        if (modes.IsEmpty)
        {
            Ring(t, at, hz, decay, gain);
            return;
        }
        foreach ((double ratio, double amp, double times) in modes) Ring(t, at, hz * ratio, decay * times, gain * amp);
    }

    /// <summary>A ting: a clear, ringing tone with a faint bell-like partial above it that dies first.</summary>
    public static void Ting(Tape t, double at, double hz, double decay, double gain)
    {
        Ring(t, at, hz, decay, gain);
        Ring(t, at, hz * 2.756, decay * 0.3, gain * 0.18);
        Ring(t, at, hz * 5.404, decay * 0.12, gain * 0.07);
    }

    /// <summary>
    /// A burst of noise between two frequencies, that dies away by its length (to -40 dB; its tail runs on to
    /// twice that): a crack, a hiss, a scrape.
    /// </summary>
    public static void Burst(Tape t, double at, double length, double lowHz, double highHz, double gain, Mulberry32 h)
    {
        var high = Biquad.HighPass(lowHz);
        var low = Biquad.LowPass(highHz);
        int start = Tape.At(at), count = Tape.At(length * 2);
        double tau = length / 4.6;
        for (int i = 0; i < count; i++)
        {
            double s = i / (double)Tape.Rate;
            double noise = low.Next(high.Next(h.Next() * 2 - 1));
            t.Add(start + i, noise * gain * Onset01(s) * StableMath.Exp(-s / tau));
        }
    }

    /// <summary>
    /// A swish: noise through a narrow band whose middle sweeps from one frequency to another, swelling and
    /// falling away over its length (a blade through the air, a throw).
    /// </summary>
    public static void Swish(Tape t, double at, double length, double fromHz, double toHz, double gain, Mulberry32 h)
    {
        var band = Biquad.BandPass(fromHz, 2.2);
        int start = Tape.At(at), count = Tape.At(length);
        double ratio = toHz / fromHz;
        for (int i = 0; i < count; i++)
        {
            double f = i / (double)count;
            if ((i & 31) == 0) band.SetBandPass(fromHz * StableMath.Pow(ratio, f), 2.2);
            // A swell that peaks two-fifths in and falls away to nothing at the end.
            double swell = f < 0.4 ? Fades.Rise(f / 0.4) : Fades.Rise((1 - f) / 0.6);
            t.Add(start + i, band.Next(h.Next() * 2 - 1) * gain * 3 * swell);
        }
    }

    /// <summary>
    /// Air: noise under a soft low pass, whose strength and brightness wander a little and slowly and never fall away. It comes in over a third of its length and goes out over a third, so that three laid over one another are one breeze that is always there, and none of them is heard to come (a
    /// swell that comes and goes, as a swish does, is a wave on a shore).
    /// </summary>
    public static void Air(Tape t, double at, double length, double lowHz, double highHz, double gain, Mulberry32 h)
    {
        int start = Tape.At(at), count = Tape.At(length), step = Tape.At(0.8);
        double[] much = Wanders(count / step + 2, 0.66, 1, h), bright = Wanders(count / step + 2, 0, 1, h);
        double first = 0, second = 0, under = 0, open = 0;
        for (int i = 0; i < count; i++)
        {
            int k = i / step;
            double u = Fades.Rise((i - k * step) / (double)step);
            if ((i & 63) == 0) open = 1 - StableMath.Exp(-2 * Math.PI * lowHz * StableMath.Pow(highHz / lowHz, bright[k] + (bright[k + 1] - bright[k]) * u) / Tape.Rate);
            first += (h.Next() * 2 - 1 - first) * open;
            second += (first - second) * open;
            under += (second - under) * 0.02; // (what is under a hundred and fifty hertz is only a rumble)
            t.Add(start + i, (second - under) * gain * 9 * (much[k] + (much[k + 1] - much[k]) * u) * Fades.Rise(Math.Min(1, Math.Min(i, count - 1 - i) / (count / 3.0))));
        }
    }

    /// <summary>
    /// Blades: what grass and leaves say in a light wind, a brushing that is made of many small touches and never becomes a hiss: a high band of noise that flickers some twelve times a second, each time by another much, as strong as the air is just then.
    /// </summary>
    public static void Blades(Tape t, double at, double length, double hz, double gain, Mulberry32 h)
    {
        int start = Tape.At(at), count = Tape.At(length), step = Tape.At(0.8), quick = Tape.At(0.083);
        double[] much = Wanders(count / step + 2, 0.15, 1, h), touches = Wanders(count / quick + 2, 0, 1, h);
        var band = Biquad.BandPass(hz, 0.9);
        for (int i = 0; i < count; i++)
        {
            int k = i / step, q = i / quick;
            double slow = Fades.Rise((i - k * step) / (double)step), fast = Fades.Rise((i - q * quick) / (double)quick), touch = touches[q] + (touches[q + 1] - touches[q]) * fast;
            t.Add(start + i, band.Next(h.Next() * 2 - 1) * gain * 3 * touch * touch * (much[k] + (much[k + 1] - much[k]) * slow) * Fades.Rise(Math.Min(1, Math.Min(i, count - 1 - i) / (count / 3.0))));
        }
    }

    // So many numbers between two, for something that wanders from one to the next.
    static double[] Wanders(int many, double least, double most, Mulberry32 h)
    {
        var to = new double[many];
        for (int i = 0; i < many; i++) to[i] = h.Between(least, most);
        return to;
    }

    /// <summary>
    /// Grains: many tiny knocks at random moments over a length, thicker at its start, each at a random pitch
    /// between two (gravel, crumbling earth, a rattle of stones).
    /// </summary>
    public static void Grains(Tape t, double at, double length, int count, double lowHz, double highHz, double gain, Mulberry32 h)
    {
        for (int i = 0; i < count; i++)
        {
            double when = h.Next();
            when *= when; // thicker at the start
            double hz = lowHz * StableMath.Pow(highHz / lowHz, h.Next());
            double size = gain * h.Between(0.3, 1.0) * (1 - 0.6 * when);
            Ring(t, at + when * length, hz, h.Between(0.0015, 0.005), size);
        }
    }

    // One sine at a pitch that rises over the onset and dies away with a time constant.
    static void Ring(Tape t, double at, double hz, double decay, double gain)
    {
        if (hz <= 0 || hz >= Tape.Rate / 2.0 || decay <= 0) return;
        int start = Tape.At(at), count = (int)Math.Ceiling(decay * Tail * Tape.Rate);
        double w = 2 * Math.PI * hz / Tape.Rate;
        for (int i = 0; i < count; i++)
        {
            double s = i / (double)Tape.Rate;
            t.Add(start + i, StableMath.Sin(w * i) * gain * Onset01(s) * StableMath.Exp(-s / decay));
        }
    }

    static double Onset01(double s) => s >= Onset ? 1 : Fades.Rise(s / Onset);
}
