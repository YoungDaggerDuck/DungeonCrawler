// The surface of a Starwell's water (StarPool.cs is the hub): rings, each a low round wave that runs out from where something touched the water, slower and slower, and lower, until it is gone; and a slow breath of its own. The heights
// of all of them are added up, so where two cross they go through each other as waves do, and a frame's light is found from the whole (StarPool.Paint.cs).
//
// The mock-up's water was a wave stepped in a field of heights, thrown back by the shore. The owner: "much slower ripples - more aesthetic". A wave that slow is slower than whoever walks, and a walker outruns their own rings: what is left is a
// wedge of broken strokes. So a ring here is a ring by itself, and stays round.

namespace Game.Rendering;

public sealed partial class StarPool
{
    /// <summary>How many times a second it is painted.</summary>
    public const double Rate = 30;

    /// <summary>The most rings at once: a new one takes the place of the oldest.</summary>
    public const int MostRings = 64;

    // One ring: when it began, where, how high at first, how far it runs, for how long, and how broad its wave is.
    struct Ripple
    {
        public double At;
        public float X, Y, High, Reach, Lasts, Broad;
    }

    readonly Ripple[] ripples = new Ripple[MostRings];
    int nextRipple;
    double paintedAt = double.NaN;

    /// <summary>
    /// Something touches the water at a moment of the game's clock: a ring runs out from it, so high, so far, for so long, and after it as many more as `beats` says, `every` so many seconds, each lower and shorter.
    /// </summary>
    public void Ring(double at, double x, double y, double high, double reach, double lasts, int beats = 1, double every = 0.9, double broad = 4)
    {
        for (int k = 0; k < beats; k++)
        {
            double less = Math.Pow(0.72, k);
            ripples[nextRipple] = new Ripple { At = at + k * every, X = (float)(x - Left), Y = (float)(y - Top), High = (float)(high * less), Reach = (float)(reach * (1 - 0.14 * k)), Lasts = (float)lasts, Broad = (float)broad };
            nextRipple = (nextRipple + 1) % MostRings;
        }
    }

    /// <summary>Goes up each time it is to be painted again.</summary>
    public int Moment { get; private set; }

    /// <summary>True when it is time to paint it again.</summary>
    public bool Step(double clock)
    {
        if (!double.IsNaN(paintedAt) && clock - paintedAt is >= 0 and < 1 / Rate - 1e-4) return false;
        paintedAt = clock;
        Moment++;
        return true;
    }

    /// <summary>How much of a round thing's depth is seen from as high up as the world is.</summary>
    const float Squat = 0.72f;

    // The height at every pixel of the part being painted: the breath, and every ring on it.
    void Heights(double clock)
    {
        float t = (float)(clock % 3600);
        // The breath: long level waves, one here and there. It is worked out for every fourth pixel across and laid between.
        for (int y = ay - 1; y <= by; y++)
        {
            float yy = Top + y, s1 = 1.3f * MathF.Sin(yy * 0.05f), s2 = 2 * MathF.Sin(yy * 0.013f), s3 = yy * 0.031f - t * 0.10f, s4 = yy * 0.27f - t * 0.70f;
            float was = Breath(Left + ax - 1, t, s1, s2, s3, s4);
            for (int x = ax - 1; x <= bx; x += 4)
            {
                float will = Breath(Left + x + 4, t, s1, s2, s3, s4);
                for (int k = 0; k < 4 && x + k <= bx; k++) height[y * Wide + x + k] = was + (will - was) * k * 0.25f;
                was = will;
            }
        }
        foreach (ref readonly Ripple ring in ripples.AsSpan())
        {
            float age = (float)(clock - ring.At) / Math.Max(0.1f, ring.Lasts);
            if (ring.High == 0 || age is <= 0 or >= 1) continue;
            // It slows as it goes, comes up softly, and dies away.
            float left = 1 - age, radius = 2 + ring.Reach * (1 - MathF.Pow(left, 1.7f)), high = ring.High * left * MathF.Min(1, age * 7), broad = ring.Broad * (0.8f + 0.5f * age), edge = broad * 2.6f, turns = 2.7f / broad;
            int y0 = Math.Max(ay - 1, (int)(ring.Y - (radius + edge) * Squat)), y1 = Math.Min(by, (int)(ring.Y + (radius + edge) * Squat) + 1);
            for (int y = y0; y <= y1; y++)
            {
                float dy = (y + 0.5f - ring.Y) / Squat, outer = (radius + edge) * (radius + edge) - dy * dy, inner = radius > edge ? (radius - edge) * (radius - edge) - dy * dy : -1;
                if (outer <= 0) continue;
                float far = MathF.Sqrt(outer), near = inner > 0 ? MathF.Sqrt(inner) : 0;
                for (int side = -1; side <= 1; side += 2)
                {
                    int from = Math.Max(ax - 1, side < 0 ? (int)(ring.X - far) : (int)(ring.X + near) + (near == 0 ? 1 : 0)), to = Math.Min(bx, side < 0 ? (int)(ring.X - near) : (int)(ring.X + far));
                    for (int x = from; x <= to; x++)
                    {
                        float dx = x + 0.5f - ring.X, off = MathF.Sqrt(dx * dx + dy * dy) - radius, k = off / broad;
                        height[y * Wide + x] += high * MathF.Exp(-k * k) * MathF.Cos(off * turns);
                    }
                }
            }
        }
    }

    static float Breath(float x, float t, float s1, float s2, float s3, float s4)
    {
        float here = MathF.Sin(x * 0.017f + t * 0.13f + s2) * MathF.Sin(s3 + x * 0.007f) * 2.2f - 0.35f;
        return here <= 0 ? 0 : 0.11f * MathF.Min(1, here) * MathF.Cos(s4 + 1.7f * MathF.Sin(x * 0.035f + t * 0.3f)) * MathF.Cos(x * 0.043f - t * 0.27f + s1);
    }
}
