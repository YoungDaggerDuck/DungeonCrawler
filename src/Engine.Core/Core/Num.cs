// Small helpers for numbers that every part of a pixel game ends up wanting.

namespace Engine;

public static class Num
{
    public static double Clamp(double v, double min, double max) => v < min ? min : v > max ? max : v;

    public static int Clamp(int v, int min, int max) => v < min ? min : v > max ? max : v;

    /// <summary>From a to b as t goes from 0 to 1.</summary>
    public static double Lerp(double a, double b, double t) => a + (b - a) * t;

    /// <summary>0 below edge0, 1 above edge1, and an S-shaped ease between.</summary>
    public static double Smoothstep(double edge0, double edge1, double v)
    {
        double t = Clamp((v - edge0) / (edge1 - edge0), 0, 1);
        return t * t * (3 - 2 * t);
    }

    /// <summary>Moves v towards target by at most step, without passing it.</summary>
    public static double Approach(double v, double target, double step) =>
        v < target ? Math.Min(v + step, target) : Math.Max(v - step, target);

    /// <summary>Division that rounds down, so that tiles and chunks west and north of zero come out right.</summary>
    public static int FloorDiv(int a, int b)
    {
        int q = a / b;
        return (a % b != 0 && (a ^ b) < 0) ? q - 1 : q;
    }

    /// <summary>The remainder that goes with FloorDiv: never negative for a positive b.</summary>
    public static int FloorMod(int a, int b)
    {
        int m = a % b;
        return m < 0 ? m + b : m;
    }

    public static int FloorToInt(double v) => (int)Math.Floor(v);

    public static int RoundToInt(double v) => (int)Math.Floor(v + 0.5);
}
