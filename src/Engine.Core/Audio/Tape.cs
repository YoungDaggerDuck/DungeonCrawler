// A tape: a length of mono sound at 48 kHz, on which a recipe lays its gestures (engine guide §10, Gestures.cs).
// A sound effect is made once, offline, as a few tapes (its takes, SoundBank.cs), and the mixer only reads
// them. Peak sets how loud a finished tape is and makes its ends clean: it starts from silence and dies away to
// it, so nothing that plays a tape whole can click.

namespace Engine.Audio;

public sealed class Tape
{
    /// <summary>Samples a second, for every tape and the mixer alike.</summary>
    public const int Rate = 48000;

    /// <summary>The fade Peak lays on the start of a tape, in samples (0.5 ms): short, to keep a knock sharp.</summary>
    public const int StartFade = 24;

    /// <summary>The fade Peak lays on the end of a tape, in samples (2 ms).</summary>
    public const int EndFade = 96;

    /// <summary>What is quieter than this, against the loudest, at the end of a tape is cut off by Peak (-80 dB).</summary>
    public const double Silence = 1e-4;

    float[] samples;

    /// <summary>A silent tape of a length in seconds.</summary>
    public Tape(double seconds) => samples = new float[Math.Max(1, (int)Math.Ceiling(seconds * Rate))];

    /// <summary>A tape of these samples, taken as they are.</summary>
    public Tape(float[] samples) => this.samples = samples;

    public int Length => samples.Length;

    public double Seconds => samples.Length / (double)Rate;

    /// <summary>The samples. The mixer reads them; only a recipe writes them, before the tape is played.</summary>
    public ReadOnlySpan<float> Samples => samples;

    /// <summary>The sample at a place, or 0 off either end.</summary>
    public float this[int i] => (uint)i < (uint)samples.Length ? samples[i] : 0f;

    /// <summary>The sample number at a time in seconds.</summary>
    public static int At(double seconds) => (int)Math.Round(seconds * Rate);

    /// <summary>Adds to the sample at a place; a place off the tape is let go.</summary>
    public void Add(int i, double value)
    {
        if ((uint)i < (uint)samples.Length) samples[i] += (float)value;
    }

    /// <summary>The loudest sample, as a size.</summary>
    public double PeakLevel()
    {
        double most = 0;
        foreach (float s in samples) most = Math.Max(most, Math.Abs(s));
        return most;
    }

    /// <summary>
    /// Finishes the tape: scales it so that its loudest sample is at a level in decibels below full scale, cuts
    /// off the silence at its end (what is 80 dB below its peak), and fades its ends (StartFade, EndFade). It gives back the tape, so that a
    /// recipe ends with <c>return t.Peak(-12);</c>.
    /// </summary>
    public Tape Peak(double decibels)
    {
        int end = samples.Length;
        double quiet = Silence * PeakLevel();
        while (end > EndFade * 2 && Math.Abs(samples[end - 1]) <= quiet) end--;
        if (end < samples.Length) Array.Resize(ref samples, end);

        int rise = Math.Min(StartFade, samples.Length / 2), fall = Math.Min(EndFade, samples.Length / 2);
        for (int i = 0; i < rise; i++) samples[i] = (float)(samples[i] * Fades.Rise(i / (double)rise));
        for (int i = 0; i < fall; i++) samples[samples.Length - 1 - i] = (float)(samples[samples.Length - 1 - i] * Fades.Rise(i / (double)fall));

        double peak = PeakLevel();
        if (peak > 0)
        {
            double times = Levels.FromDb(decibels) / peak;
            for (int i = 0; i < samples.Length; i++) samples[i] = (float)(samples[i] * times);
        }
        return this;
    }
}
