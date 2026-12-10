// Smooth noise from Hash2 (engine guide §4). VNoise blends Hash2 at the four corners of a grid square with a
// smoothstep. Fbm sums octaves of it, each twice as fine and half as strong, with a different salt for each.

namespace Engine;

public static class Noise
{
    /// <summary>Value noise from 0 to 1. One grid square is one unit of x and y.</summary>
    public static double VNoise(double x, double y, int salt)
    {
        double fx = Math.Floor(x), fy = Math.Floor(y);
        int ix = (int)fx, iy = (int)fy;
        double tx = x - fx, ty = y - fy;
        tx = tx * tx * (3 - 2 * tx);
        ty = ty * ty * (3 - 2 * ty);
        double a = Hash.Hash2(ix, iy, salt), b = Hash.Hash2(ix + 1, iy, salt);
        double c = Hash.Hash2(ix, iy + 1, salt), d = Hash.Hash2(ix + 1, iy + 1, salt);
        return a + (b - a) * tx + (c - a) * ty + (a - b - c + d) * tx * ty;
    }

    /// <summary>Octaves of value noise, scaled to stay between 0 and 1.</summary>
    public static double Fbm(double x, double y, int salt, int octaves)
    {
        double sum = 0, strength = 1, total = 0;
        for (int i = 0; i < octaves; i++)
        {
            sum += VNoise(x, y, salt + i * 1013) * strength;
            total += strength;
            x *= 2;
            y *= 2;
            strength *= 0.5;
        }
        return sum / total;
    }
}
