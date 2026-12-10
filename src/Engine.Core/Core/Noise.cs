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

    /// <summary>
    /// Value noise in whole numbers, from 0 to 255, on a lattice of 2^shift units. It is for painting, where a
    /// value is wanted for every pixel: it costs four hashes and no floating point, and it is the same on
    /// every machine. One lattice square is 2^shift pixels across.
    /// </summary>
    public static int Lattice(int x, int y, int shift, int salt)
    {
        int mask = (1 << shift) - 1;
        int ix = x >> shift, iy = y >> shift;
        int tx = Ease(x & mask, shift), ty = Ease(y & mask, shift);
        int a = (int)(Hash.Bits(ix, iy, salt) >> 24), b = (int)(Hash.Bits(ix + 1, iy, salt) >> 24);
        int c = (int)(Hash.Bits(ix, iy + 1, salt) >> 24), d = (int)(Hash.Bits(ix + 1, iy + 1, salt) >> 24);
        int top = a * (256 - tx) + b * tx, bottom = c * (256 - tx) + d * tx;
        return (top * (256 - ty) + bottom * ty) >> 16;
    }

    // The smoothstep of f / 2^shift, as a number from 0 to 256.
    static int Ease(int f, int shift)
    {
        long size = 1L << shift;
        return (int)(256 * f * f * (3 * size - 2 * f) / (size * size * size));
    }
}
