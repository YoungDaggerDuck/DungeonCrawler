// What bursts and what runs out from the swords there is only one of (decision 0245; the owner, 30 December 2026: "Fire should just be more of a fire burst particles. same with water", "Simple fireball type thing!"; RelicPictures.cs is the hub): fire along the ground, a ball of water that
// flies and breaks into drops, and the ring of the old whale's call. Each is one plain shape that parts into round drops or puffs, lit from the upper left as all else is; brightest at once, and soon gone. The owner chose them out of thirteen, and they are painted here as they were shown.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed partial class RelicPictures
{
    /// <summary>How many thirtieths of a second a burst of fire, one of water, and a call are seen; and in how many pictures a ball of water wobbles.</summary>
    public const int BurstMoments = 11, SplashMoments = 12, CallMoments = 15, BallMoments = 8;

    /// <summary>How large the bursts of fire along the ground are, nearest first.</summary>
    static readonly double[] BurstSizes = [1.15, 0.95, 0.75];

    static readonly Rgba[] Burning = Ramp("8c2a26 c43e28 ec6a26 ff9e34 ffd05a fff0a0 fffdf0"), Watery = Ramp("0f5a78 167f96 26a8b4 58cfcc a4ece0 e0fbf4 ffffff"), Deep = Ramp("16305e 24569c 3f86cf 6db8ee aadcfa dcf4ff ffffff");

    static Rgba[] Ramp(string tones) => [.. tones.Split(' ').Select(static t => Rgba.Hex("#" + t))];

    readonly PixelCanvas?[] bursts = new PixelCanvas?[BurstSizes.Length * BurstMoments], breaks = new PixelCanvas?[SplashMoments], calls = new PixelCanvas?[CallMoments], balls = new PixelCanvas?[Ways * BallMoments];

    /// <summary>Fire that bursts, so many thirtieths of a second after it did; `which` of its row it is.</summary>
    public PixelCanvas Burst(int which, int moment) => bursts[which * BurstMoments + moment] ??= PaintBurst(moment, BurstSizes[which], 7 + which);

    /// <summary>A ball of water that breaks, so many thirtieths of a second after it did.</summary>
    public PixelCanvas Break(int moment) => breaks[moment] ??= PaintBreak(moment);

    /// <summary>A ball of water on its way, one of sixteen, as it wobbles.</summary>
    public PixelCanvas Ball(int way, int moment) => balls[way * BallMoments + moment] ??= PaintBall(way, moment);

    /// <summary>The ring of a call, and the one that comes after it, so many thirtieths of a second on.</summary>
    public PixelCanvas Call(int moment) => calls[moment] ??= PaintCall(moment);

    /// <summary>The tones of the drops that fall behind a ball of water, and of the sparks of a burst.</summary>
    public static Rgba Drop(int tone) => Watery[tone];

    // A number for a few numbers, from 0 to 1, the same as in the tries (tools/mockups/bursts.py).
    static double Of(params ReadOnlySpan<int> numbers)
    {
        long v = 0;
        foreach (int q in numbers)
        {
            v = v * 7919 + q * 104729L + 15485863 & 0x7fffffff;
            v ^= v >> 13;
            v = v * 1274126177 & 0x7fffffff;
        }
        return (v >> 8 & 0xffff) / 65535.0;
    }

    static double By(int moment, params ReadOnlySpan<double> values) => values[Math.Min(moment, values.Length - 1)];

    static void Set(PixelCanvas o, int x, int y, Rgba tone)
    {
        if (x >= 0 && y >= 0 && x < o.Width && y < o.Height) o.SetPixel(x, y, tone);
    }

    // Something round of a few tones, by how far each pixel is from a place up and to the left of its middle; places are from the middle of the picture.
    static void Round(PixelCanvas o, double px, double py, double r, double lightX, double lightY, Func<double, Rgba> tone)
    {
        int c = o.Width / 2;
        for (int y = (int)Math.Floor(py - r) + c; y <= (int)Math.Ceiling(py + r) + c; y++)
            for (int x = (int)Math.Floor(px - r) + c; x <= (int)Math.Ceiling(px + r) + c; x++)
            {
                double dx = x - c - px, dy = y - c - py;
                if (dx * dx + dy * dy <= r * r) Set(o, x, y, tone(Math.Sqrt((dx + lightX * r) * (dx + lightX * r) + (dy + lightY * r) * (dy + lightY * r)) / r));
            }
    }

    static void DropOf(PixelCanvas o, double x, double y, double r, Rgba[] of)
    {
        if (r < 1) Set(o, (int)Math.Round(x) + o.Width / 2, (int)Math.Round(y) + o.Height / 2, of[5]);
        else Round(o, x, y, r, 0.36, 0.40, g => of[g < 0.36 ? 6 : g < 0.74 ? 4 : g < 1.08 ? 3 : 2]);
    }

    // A flash with a star in it, a ring of round puffs that part and cool, and embers.
    static PixelCanvas PaintBurst(int f, double size, int seed)
    {
        const int Side = 64, Puffs = 8, Embers = 11;
        var o = new PixelCanvas(Side, Side);
        double middle = 6.0 * size;
        if (f == 0)
        {
            for (int y = 0; y < Side; y++)
                for (int x = 0; x < Side; x++)
                {
                    double dx = Math.Abs(x - Side / 2), dy = Math.Abs(y - Side / 2), far = Math.Sqrt(dx * dx + dy * dy), star = Math.Min(dx * 2.6 + dy * 0.52, dy * 2.6 + dx * 0.52);
                    if (far < middle * 0.82 || star < middle * 0.66) o.SetPixel(x, y, Burning[6]);
                    else if (far < middle * 1.12 || star < middle) o.SetPixel(x, y, Burning[5]);
                }
            return o;
        }
        double out_ = By(f, 0, 0.78, 1.28, 1.66, 1.92, 2.08, 2.2) * middle, broad = By(f, 0, 0.92, 0.86, 0.66, 0.44, 0.24, 0) * middle;
        int hot = (int)By(f, 0, 5, 4, 3, 2, 1, 0);
        var puffs = new List<(double X, double Y, double R)>();
        for (int k = 0; k < Puffs; k++)
        {
            double a = Math.Tau * (k + 0.55 * (Of(seed, k) - 0.5)) / Puffs, far = out_ * (0.82 + 0.36 * Of(seed, k, 3));
            puffs.Add((far * Math.Cos(a), far * 0.86 * Math.Sin(a) - f * 0.7, broad * (0.80 + 0.42 * Of(seed, k, 5))));
        }
        if (f <= 2) puffs.Add((0, -f * 0.5, middle * (f == 1 ? 1.05 : 0.62)));
        foreach ((double x, double y, double r) in puffs.OrderBy(static p => p.Y))
            if (r >= 0.7) Round(o, x, y, r, 0.28, 0.34, g => Burning[Math.Clamp(g < 0.42 ? hot + 1 : g < 0.86 ? hot : g < 1.12 ? hot - 1 : hot - 2, 0, 6)]);
        if (f <= 2) Round(o, 0, -f * 0.5, middle * (f == 1 ? 0.62 : 0.26), 0, 0, static _ => Burning[6]);
        for (int k = 0; k < Embers; k++)
        {
            double a = Math.Tau * Of(seed, k, 11), fast = (2.3 + 2.6 * Of(seed, k, 12)) * size, far = fast * Math.Pow(f, 0.82);
            int life = 5 + (int)(5 * Of(seed, k, 13));
            if (f > life) continue;
            int x = (int)Math.Round(far * Math.Cos(a) * 1.5) + Side / 2, y = (int)Math.Round(far * 0.8 * Math.Sin(a) * 1.5 - 1.1 * f + 0.10 * f * f) + Side / 2, wide = life - f > 3 && Of(seed, k, 14) > 0.45 ? 2 : 1;
            for (int j = 0; j < wide; j++) for (int i = 0; i < wide; i++) Set(o, x + i, y + j, Burning[Math.Clamp(6 - f / 2, 2, 5)]);
        }
        return o;
    }

    // A white moment, a lump that parts into round drops, which go out and up and fall, and a thin ring that runs out on the ground.
    static PixelCanvas PaintBreak(int f)
    {
        const int Side = 64, Drops = 9, Seed = 1;
        const double Size = 1.05, Middle = 5.6 * Size;
        var o = new PixelCanvas(Side, Side);
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                double dx = x - Side / 2, dy = y - Side / 2;
                if (f == 0)
                {
                    double far = Math.Sqrt(dx * dx + dy * dy * 1.21);
                    if (far < Middle * 1.15) o.SetPixel(x, y, Watery[far < Middle * 0.56 ? 6 : far < Middle * 0.90 ? 5 : 4]);
                }
                else if (f >= 3)
                {
                    double ring = Middle * (1.75 + 0.50 * Math.Pow(f - 2, 0.8)), flat = (dy - 3) / 0.72, way = Math.Atan2(dy - 3, dx);
                    if (Math.Abs(Math.Sqrt(dx * dx + flat * flat) - ring) < 0.62 && Whole(way, Seed) > -1.7 + 0.42 * (f - 2)) o.SetPixel(x, y, Watery[5].WithAlpha((byte)(255 * Math.Max(0.25, 0.80 - 0.09 * f))));
                }
            }
        if (f == 0) return o;
        double s = f / 30.0, up_ = Math.Sqrt(Size);
        var drops = new List<(double Y, double X, double H, double R)>();
        for (int k = 0; k < Drops; k++)
        {
            double a = Math.Tau * (k + 0.6 * (Of(Seed, k) - 0.5)) / Drops, go = (62 + 46 * Of(Seed, k, 2)) * Size, high = (58 + 44 * Of(Seed, k, 3)) * up_ * s - 330 * s * s + 2.5;
            if (high < -1.5) continue;
            drops.Add((Middle * 0.42 * Math.Sin(a) + go * s * Math.Sin(a), (Middle * 0.46 + go * s * 1.4) * Math.Cos(a), high, Middle * (0.60 + 0.30 * Of(Seed, k, 5)) * By(f, 1, 1, 0.86, 0.66, 0.50, 0.38, 0.28, 0.2, 0.15)));
        }
        if (f <= 2) drops.Add((1, 0, 1.6 * f + 1, Middle * (f == 1 ? 0.98 : 0.60)));
        foreach ((double y, double x, double high, double r) in drops.OrderBy(static d => d.Y)) DropOf(o, x, y - high, Math.Max(r, 0.8), Watery);
        for (int k = 0; k < 9; k++)
        {
            double a = Math.Tau * Of(Seed, k, 21), go = (90 + 70 * Of(Seed, k, 22)) * Size, high = (84 + 60 * Of(Seed, k, 23)) * up_ * s - 460 * s * s;
            if (high > -1) DropOf(o, go * s * Math.Cos(a), go * s * 0.7 * Math.Sin(a) - high, 0.8, Watery);
        }
        return o;
    }

    // Where a ring is whole and where it is broken, by the way from its middle.
    static double Whole(double way, int seed) => Math.Sin(way * 3 + seed) + 0.7 * Math.Sin(way * 7 + seed * 2.3);

    // A round of water: a light on its upper left, foam before it, narrow behind, and three drops that follow it.
    static PixelCanvas PaintBall(int way, int moment)
    {
        const int Side = 48;
        const double R = 5;
        var o = new PixelCanvas(Side, Side);
        double t = moment * Math.Tau / BallMoments;
        (double sin, double cos) = Math.SinCos(way * Math.Tau / Ways);
        foreach ((int k, double back, double r) in ((int, double, double)[])[(0, 8.4, 2.2), (1, 12.6, 1.4), (2, 15.6, 0.8)])
        {
            double p = t + k * 1.7, far = back + 0.9 * Math.Sin(p), aside = 1.5 * Math.Sin(p + 0.6);
            DropOf(o, -cos * far - sin * aside, -sin * far + cos * aside, r, Watery);
        }
        double wobble = 0.10 * Math.Sin(t);
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                double dx = x - Side / 2, dy = y - Side / 2, u = dx * cos + dy * sin, v = dy * cos - dx * sin, off;
                if (u >= 0) off = Math.Sqrt(u / (R * (1 + wobble)) * (u / (R * (1 + wobble))) + v / (R * (1 - wobble)) * (v / (R * (1 - wobble))));
                else
                {
                    double tail = -u / (R * 1.9), wide = tail > 1 ? 0 : R * (1 - wobble) * Math.Sqrt(1 - Math.Pow(tail, 1.35));
                    if (Math.Abs(v) > wide || wide < 0.1) continue;
                    off = Math.Abs(v) / wide * 0.98;
                }
                off += 0.05 * Math.Sin(Math.Atan2(v, u) * 5 + t);
                if (off > 1) continue;
                double g = Math.Sqrt((dx + R * 0.34) * (dx + R * 0.34) + (dy + R * 0.40) * (dy + R * 0.40)) / R;
                int tone = g < 0.30 ? 6 : g < 0.66 ? 4 : g < 1.05 ? 3 : g < 1.42 ? 2 : 1;
                if (u > 0 && off > 0.80) tone = 5;
                else if (u < -R * 0.7) tone = Math.Min(tone, 3);
                o.SetPixel(x, y, Watery[tone]);
            }
        return o;
    }

    // Two rings, one after the other: bright at the edge that runs out, deeper within, thinner and more broken as they go.
    static PixelCanvas PaintCall(int f)
    {
        const int Side = 160;
        var o = new PixelCanvas(Side, Side);
        for (int k = 0; k < 2; k++)
        {
            int g = f - 3 * k;
            if (g is < 0 or > 11) continue;
            double r = 12 + 50 * Math.Pow(g / 11.0, 0.7);
            Ripple(r, 2.6 * (1 - g / 14.0), k == 0 ? 5 : 4, 1 - 0.07 * g, 0.10 * g, 3 + k);
            Ripple(r - 2.4, 2.2 * (1 - g / 12.0), 3, 0.75 - 0.06 * g, 0.14 * g, 3 + k);
        }
        return o;

        void Ripple(double r, double thick, int tone, double much, double gaps, int seed)
        {
            for (int y = 0; y < Side; y++)
                for (int x = 0; x < Side; x++)
                {
                    double dx = x - Side / 2, dy = y - Side / 2, flat = dy / 0.72;
                    if (Math.Abs(Math.Sqrt(dx * dx + flat * flat) - r) >= thick * 0.62 || o.GetPixel(x, y).A != 0 || Whole(Math.Atan2(dy, dx), seed) <= -1.7 + gaps) continue;
                    o.SetPixel(x, y, Deep[tone].WithAlpha((byte)(255 * Math.Clamp(much, 0, 1))));
                }
        }
    }
}
