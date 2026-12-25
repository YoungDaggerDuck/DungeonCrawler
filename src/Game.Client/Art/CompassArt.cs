// A small compass whose needle points to where one has promised to go (decision 0147): a brass ring round a pale face, a needle red at the end that points and dark at the other, in sixteen directions, each worked out pixel by pixel so that none is a turned picture.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class CompassArt
{
    /// <summary>How broad and high it is.</summary>
    public const int Side = 17;

    static readonly Rgba[] ring = [Rgba.Hex("#7c4a2c"), Rgba.Hex("#b87a34"), Rgba.Hex("#e0a848"), Rgba.Hex("#fadc88")], face = [Rgba.Hex("#cdb68c"), Rgba.Hex("#e6d6ac"), Rgba.Hex("#f6ecce")];
    static readonly Rgba[] points = [Rgba.Hex("#a82c30"), Rgba.Hex("#dc4a3c"), Rgba.Hex("#f8806a")], tail = [Rgba.Hex("#4c4767"), Rgba.Hex("#6d6888")];

    /// <summary>One whose needle points that many sixteenths of a round clockwise from straight up.</summary>
    public static PixelCanvas Pointing(int way)
    {
        var picture = new PixelCanvas(Side, Side);
        double angle = way * Math.Tau / 16, ux = Math.Sin(angle), uy = -Math.Cos(angle);
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                double dx = x - 8, dy = y - 8, far = Math.Sqrt(dx * dx + dy * dy), lit = far < 0.01 ? 0 : -(dx + dy) / far / 1.42;
                if (far > 8.4) continue;
                if (far > 6.7)
                {
                    picture.SetPixel(x, y, ring[Math.Clamp((int)Math.Round(1.5 + 1.6 * (far > 7.6 ? lit : -lit)), 0, 3)]);
                    continue;
                }
                Rgba tone = far > 5.9 && lit > 0.2 ? face[0] : dy + dx > 3 ? face[1] : face[2];
                // The needle: a long lozenge, its left half the lighter.
                double along = dx * ux + dy * uy, off = -dx * uy + dy * ux, half = 1.9 * (1 - Math.Abs(along) / 6.6);
                if (Math.Abs(along) < 6.2 && Math.Abs(off) <= half) tone = along > 0.4 ? points[off < -0.3 ? 2 : off < 0.6 ? 1 : 0] : along < -0.4 ? tail[off < 0 ? 1 : 0] : ring[3];
                picture.SetPixel(x, y, tone);
            }
        return picture;
    }
}
