// The shapes of a fade: nothing in the mixer or on a tape starts or stops dead (engine guide §10).

namespace Engine.Audio;

public static class Fades
{
    /// <summary>A raised cosine from 0 at 0 to 1 at 1, flat at both ends: the gentlest short fade.</summary>
    public static double Rise(double t) => t <= 0 ? 0 : t >= 1 ? 1 : 0.5 - 0.5 * StableMath.Cos(Math.PI * t);
}
