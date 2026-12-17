// A two-pole filter (the well-known "cookbook" forms): low-pass, high-pass and band-pass. A recipe runs noise
// through one to give it a colour; a struct, so a live voice can carry one without making anything.

namespace Engine.Audio;

public struct Biquad
{
    double b0, b1, b2, a1, a2;
    double x1, x2, y1, y2;

    /// <summary>Lets through what is below a frequency; q of 0.707 is flat to the corner.</summary>
    public static Biquad LowPass(double hz, double q = 0.7071)
    {
        var f = new Biquad();
        f.SetLowPass(hz, q);
        return f;
    }

    /// <summary>Lets through what is above a frequency.</summary>
    public static Biquad HighPass(double hz, double q = 0.7071)
    {
        (double cw, double alpha) = Shape(hz, q);
        double a0 = 1 + alpha;
        return new Biquad
        {
            b0 = (1 + cw) / 2 / a0, b1 = -(1 + cw) / a0, b2 = (1 + cw) / 2 / a0,
            a1 = -2 * cw / a0, a2 = (1 - alpha) / a0,
        };
    }

    /// <summary>Lets through a band round a frequency, at full height at its middle.</summary>
    public static Biquad BandPass(double hz, double q)
    {
        var f = new Biquad();
        f.SetBandPass(hz, q);
        return f;
    }

    /// <summary>Moves a low-pass to another corner, keeping what it holds, so a sweep runs smooth.</summary>
    public void SetLowPass(double hz, double q = 0.7071)
    {
        (double cw, double alpha) = Shape(hz, q);
        double a0 = 1 + alpha;
        (b0, b1, b2, a1, a2) = ((1 - cw) / 2 / a0, (1 - cw) / a0, (1 - cw) / 2 / a0, -2 * cw / a0, (1 - alpha) / a0);
    }

    /// <summary>Moves a band-pass to another middle, keeping what it holds.</summary>
    public void SetBandPass(double hz, double q)
    {
        (double cw, double alpha) = Shape(hz, q);
        double a0 = 1 + alpha;
        (b0, b1, b2, a1, a2) = (alpha / a0, 0, -alpha / a0, -2 * cw / a0, (1 - alpha) / a0);
    }

    public double Next(double x)
    {
        double y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2;
        (x2, x1, y2, y1) = (x1, x, y1, y);
        return y;
    }

    static (double Cw, double Alpha) Shape(double hz, double q)
    {
        double w = 2 * Math.PI * Math.Clamp(hz, 10, Tape.Rate * 0.45) / Tape.Rate;
        return (StableMath.Cos(w), StableMath.Sin(w) / (2 * q));
    }
}
