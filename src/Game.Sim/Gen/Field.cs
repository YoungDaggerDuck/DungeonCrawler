// A rule of noise, resolved for generation (BiomeRules.cs): a field of smooth noise over the world, its threshold,
// the salt it draws with, and whether it is folded at its middle (ridged), worked out once from its NoiseRule.

using Engine;

namespace Game.Gen;

public sealed record Field(double Scale, int Octaves, double Threshold, int Salt, bool Ridged = false, bool Turned = false, bool Ridges = false)
{
    /// <summary>
    /// The field at a tile: Noise.Fbm of its place divided by the scale (never multiplied by its inverse); folded
    /// at its middle if ridged; and of its place turned out of line with the tiles (a 3, 4, 5) if it says so.
    /// </summary>
    public double At(int x, int y, int seed)
    {
        double field = Turned ? Noise.Fbm((4.0 * x - 3.0 * y) / (5 * Scale), (4.0 * y + 3.0 * x) / (5 * Scale), seed ^ Salt, Octaves) : Noise.Fbm(x / Scale, y / Scale, seed ^ Salt, Octaves);
        return Ridged ? Math.Abs(field - 0.5) * 2 : field;
    }

    /// <summary>True where the field is over the threshold: a seam, a patch, a pit.</summary>
    public bool Over(int x, int y, int seed) => At(x, y, seed) > Threshold;

    /// <summary>How far under the threshold the field is, or over it where rock stands in ridges (NoiseRule.Ridges): over 0 where the rock is open.</summary>
    public double Margin(int x, int y, int seed) => Ridges ? At(x, y, seed) - Threshold : Threshold - At(x, y, seed);
}
