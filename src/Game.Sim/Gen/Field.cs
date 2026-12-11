// A rule of noise, resolved for generation (BiomeRules.cs): a field of smooth noise over the world, its threshold,
// and the salt it draws with, worked out once from its NoiseRule.

using Engine;

namespace Game.Gen;

public sealed record Field(double Scale, int Octaves, double Threshold, int Salt)
{
    /// <summary>The field at a tile: Noise.Fbm of its place divided by the scale (never multiplied by its inverse).</summary>
    public double At(int x, int y, int seed) => Noise.Fbm(x / Scale, y / Scale, seed ^ Salt, Octaves);

    /// <summary>True where the field is over the threshold: a seam, a patch, a pit.</summary>
    public bool Over(int x, int y, int seed) => At(x, y, seed) > Threshold;

    /// <summary>How far under the threshold the field is: over 0 where the rock is open.</summary>
    public double Margin(int x, int y, int seed) => Threshold - At(x, y, seed);
}
