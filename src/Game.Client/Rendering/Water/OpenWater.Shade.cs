// What somebody fishes for, as it is seen from above while it is still in the water (OpenWater.cs is the hub; decision 0157): a dark shape under the surface with a tail that beats, seen through the waves as all that lies there is. The scene says each frame which there are (Scene.Angling.cs).

using System.Numerics;
using Engine.Graphics;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    /// <summary>One shape: where its middle is in the world, in art pixels; which way it goes, in radians; how long it is, and how broad beside that; how far through a beat of its tail it is, in radians, and how hard it beats; and how much of it is seen, from 0 to 1; and the colours of its back and its sides, which come through the water, or none for a thing that is only dark.</summary>
    public record struct Shade(double X, double Y, double Way, double Long, double Broad, double Beat, double Beats, double Much, Vector4? Back = null, Vector4? Side = null);

    /// <summary>The shapes there are in it this frame.</summary>
    public List<Shade> Shades { get; } = [];

    static readonly Vector4 Dark = new(0.42f, 0.50f, 0.56f, 1), Rim = new(0.70f, 0.76f, 0.80f, 1);

    void DrawShades()
    {
        for (int k = 0; k < Shades.Count; k++)
        {
            Shade f = Shades[k];
            (double sin, double cos) = Math.SinCos(f.Way);
            double half = f.Long / 2, broad = f.Long * f.Broad;
            int reach = (int)Math.Ceiling(half + 4), mx = (int)Math.Floor(f.X) - Left, my = (int)Math.Floor(f.Y) - Top;
            for (int y = my - reach; y <= my + reach; y++)
                for (int x = mx - reach; x <= mx + reach; x++)
                {
                    if (!InView(x, y)) continue;
                    double dx = Left + x + 0.5 - f.X, dy = Top + y + 0.5 - f.Y, u = (dx * cos + dy * sin) / half, v = -dx * sin + dy * cos;
                    if (u is < -1.05 or > 1) continue;
                    // Its spine bends more towards the tail.
                    double back = Math.Max(0, 0.25 - u);
                    v -= Math.Sin(f.Beat - 2.2 * back) * f.Beats * back * back * half * 0.55;
                    // A body that is broadest behind its head, narrows to the root of its tail, and the tail itself.
                    double w = u > -0.62 ? broad * 0.5 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((u - 0.22) / (u > 0.22 ? 0.78 : 0.92), 2))) : broad * (0.12 + 0.62 * (-0.62 - u));
                    double off = Math.Abs(v) - w;
                    if (off > 0.9) continue;
                    ref Vector4 here = ref under[y * Wide + x];
                    Vector4 seen = here * (off > -0.6 ? Rim : Dark);
                    // Its own colours, dimmed by what lies over them: its sides along its edge, its back in the middle.
                    if (f is { Back: { } back_, Side: { } side } && off <= 0.2) seen = Vector4.Lerp(seen, off > -1.2 ? side : back_, off > -1.2 ? 0.46f : 0.62f);
                    here = Vector4.Lerp(here, seen, (float)f.Much);
                }
        }
    }
}
