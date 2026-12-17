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
