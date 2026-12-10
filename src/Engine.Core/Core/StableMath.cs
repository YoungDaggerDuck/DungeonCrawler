// The one door to the maths functions whose last bit a platform's library is free to round differently.
// Anything a seed decides, and anything painted on the CPU, calls Sin, Cos, Pow and their kin through here,
// so that one place can be changed if two machines ever disagree (engine guide §4).
// Addition, multiplication, division, Sqrt and Floor are exact by the IEEE standard and need no wrapper.

namespace Engine;

public static class StableMath
{
    public static double Sin(double x) => Math.Sin(x);
    public static double Cos(double x) => Math.Cos(x);
    public static double Atan2(double y, double x) => Math.Atan2(y, x);
    public static double Pow(double x, double y) => Math.Pow(x, y);
    public static double Exp(double x) => Math.Exp(x);
    public static double Log(double x) => Math.Log(x);
}
