// What is soft in the air of the two places where the lands meet (decisions 0175 and 0176; tools/mockups/borderland2.py, Land.puff): the steam over warm water, the mist where a spring breaks, and the ash a step knocks off silver grass. One round of it is broader than it is high, its edge uneven, and thins
// out in three steps. As many sizes as are worth telling apart, in four shapes each, painted once.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class AirArt
{
    /// <summary>How high a round is, from its middle, in pixels: a puff takes the nearest.</summary>
    static readonly double[] sizes = [1.8, 2.4, 3.2, 4.2, 5.4, 7, 9, 11.5, 14.5, 18];

    const int Shapes = 4;
    const double Broad = 1.35;

    readonly PixelCanvas[,] puffs = new PixelCanvas[sizes.Length, Shapes];

    /// <summary>A round of a colour.</summary>
    public AirArt(Rgba colour)
    {
        for (int s = 0; s < sizes.Length; s++)
            for (int k = 0; k < Shapes; k++)
            {
                double r = sizes[s];
                int across = (int)Math.Ceiling(Broad * r) + 1, up = (int)Math.Ceiling(r) + 1;
                var puff = new PixelCanvas(2 * across + 1, 2 * up + 1);
                for (int y = -up; y <= up; y++)
                    for (int x = -across; x <= across; x++)
                    {
                        double d = Math.Sqrt(x * x / (Broad * r * Broad * r) + y * y / (r * r)) + 0.68 * (Noise.VNoise((x + 50 * k + 200) / 5.0, (y + 37 * s + 200) / 5.0, 0x5B80) - 0.5);
                        if (d < 1) puff.SetPixel(x + across, y + up, colour.WithAlpha((byte)(d < 0.55 ? 255 : d < 0.8 ? 168 : 84)));
                    }
                puffs[s, k] = puff;
            }
    }

    public PixelCanvas Puff(double high, int shape)
    {
        int s = 0;
        while (s < sizes.Length - 1 && (sizes[s] + sizes[s + 1]) / 2 < high) s++;
        return puffs[s, shape & (Shapes - 1)];
    }

    /// <summary>Steam, ash, and the dust of rock that has come down.</summary>
    public static readonly Rgba Steam = new(226, 240, 236), Ash = new(222, 232, 238), Dust = new(184, 194, 220);
}
