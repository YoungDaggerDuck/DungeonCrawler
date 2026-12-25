// What the Stranger's second form leaves in the hall (decision 0152): the pool of shadow he goes into, the cold fire that runs along what he has written, and the mark on the floor under a feather that is on its way down. Painted in code; ArtLibrary.King keeps what has been
// asked for.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class KingArt
{
    /// <summary>How large the pool's picture is, in how many steps it grows, and how many ways its edge can lie; how large a flame is, and how many there are of it; how large a mark is, and in how many steps it draws together.</summary>
    public const int PoolWide = 45, PoolHigh = 27, PoolGrows = 6, PoolLies = 4, FlameWide = 9, FlameHigh = 14, Flames = 6, MarkWide = 15, MarkHigh = 9, MarkSteps = 5;

    static readonly IReadOnlyList<Rgba> shadow = [Rgba.Hex("#171230"), Rgba.Hex("#211a42"), Rgba.Hex("#2e2657"), Rgba.Hex("#43387a")], cold = [Rgba.Hex("#2b3bb4"), Rgba.Hex("#4a78f0"), Rgba.Hex("#86b8ff"), Rgba.Hex("#dcefff"), Rgba.Hex("#ffffff")];

    readonly PixelCanvas?[] pools = new PixelCanvas?[(PoolGrows + 1) * PoolLies], flames = new PixelCanvas?[Flames], marks = new PixelCanvas?[MarkSteps];

    /// <summary>The pool, so far grown, its edge in one of its ways.</summary>
    public PixelCanvas Pool(int grown, int lies)
    {
        int k = Math.Clamp(grown, 0, PoolGrows) * PoolLies + (lies & PoolLies - 1);
        return pools[k] ??= PaintPool((double)Math.Clamp(grown, 0, PoolGrows) / PoolGrows, lies & PoolLies - 1);
    }

    static PixelCanvas PaintPool(double grown, int lies)
    {
        var picture = new PixelCanvas(PoolWide, PoolHigh);
        double wide = 18.5 * (0.25 + 0.75 * grown), high = 10.8 * (0.25 + 0.75 * grown), a = lies * Math.Tau / PoolLies;
        for (int y = 0; y < PoolHigh; y++)
            for (int x = 0; x < PoolWide; x++)
            {
                double dx = (x - PoolWide / 2) / wide, dy = (y - PoolHigh / 2) / high, turn = Math.Atan2(dy, dx);
                // It has arms: the edge goes in and out, and never the same way twice running.
                double far = Math.Sqrt(dx * dx + dy * dy) - 0.075 * Math.Sin(3 * turn + a) - 0.065 * Math.Sin(5 * turn - a) - 0.04 * Math.Sin(8 * turn + 2 * a);
                if (far > 1) continue;
                double ripple = Math.Sin(far * 9.5 - a);
                picture.SetPixel(x, y, shadow[far > 0.88 ? 2 : far > 0.74 && dy > 0 ? 3 : ripple > 0.82 && far > 0.3 ? 2 : far > 0.6 ? 1 : 0]);
            }
        return picture;
    }

    /// <summary>One flame of the cold fire, its foot in the middle of its picture's lowest row.</summary>
    public PixelCanvas Flame(int frame) => flames[frame % Flames] ??= PaintFlame(frame % Flames);

    static PixelCanvas PaintFlame(int frame)
    {
        var picture = new PixelCanvas(FlameWide, FlameHigh);
        double t = (double)frame / Flames * Math.Tau, tall = 10.5 + 2.2 * Math.Sin(t);
        for (int y = 0; y < FlameHigh; y++)
            for (int x = 0; x < FlameWide; x++)
            {
                double u = (FlameHigh - 1 - y + 0.5) / tall;
                if (u > 1) continue;
                double middle = FlameWide / 2 + 1.5 * u * u * Math.Sin(t - 3.2 * u), wide = 3.5 * Math.Sqrt(Math.Max(0, 1 - u)) * (0.7 + 0.9 * u * (1 - u)), off = Math.Abs(x - middle) / Math.Max(0.4, wide);
                if (off > 1) continue;
                double heat = (1 - off * off) * (1 - 0.62 * u);
                picture.SetPixel(x, y, cold[heat > 0.72 ? 4 : heat > 0.52 ? 3 : heat > 0.30 ? 2 : heat > 0.12 ? 1 : 0]);
            }
        return picture;
    }

    /// <summary>In how many ways a part of a round can lie.</summary>
    public const int Ways = 24;

    /// <summary>What of the floor something of his is about to be felt on: a round, or so much of one to either side of a way (0 to the east, and on by the south), with a clear cold rim and frost in it that creeps from one beat to the next.</summary>
    public PixelCanvas Zone(int radius, int way, double half, int beat)
    {
        (int, int, int, int) key = (radius, half >= Math.PI ? 0 : way % Ways, (int)(half * 100), beat & 3);
        return zones.TryGetValue(key, out PixelCanvas? zone) ? zone : zones[key] = PaintZone(radius, way * Math.Tau / Ways, half, beat & 3);
    }
    readonly Dictionary<(int, int, int, int), PixelCanvas> zones = [];

    static PixelCanvas PaintZone(int radius, double way, double half, int beat)
    {
        int side = 2 * radius + 3;
        var picture = new PixelCanvas(side, side);
        bool whole = half >= Math.PI;
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                double dx = x - radius - 1, dy = y - radius - 1, far = Math.Sqrt(dx * dx + dy * dy);
                if (far > radius + 0.5) continue;
                double off = whole || far < 1 ? 0 : Math.Abs(Math.IEEERemainder(Math.Atan2(dy, dx) - way, Math.Tau)), left = whole ? 99 : (half - off) * far;
                if (left < 0) continue;
                bool rim = far > radius - 0.7, inner = far > radius - 2.2 && (x + y) % 2 == 0, edge = left < 1 && far > 9 && (x + y + beat) % 3 != 0;
                if (rim) picture.SetPixel(x, y, cold[2]);
                else if (inner || edge) picture.SetPixel(x, y, cold[1]);
                else if ((x + 3 * y + 2 * beat) % 8 == 0 && far > 7) picture.SetPixel(x, y, cold[far > radius * 0.6 ? 1 : 0]);
            }
        return picture;
    }

    /// <summary>The mark under a feather that is on its way: a ring that draws together, the nearer the clearer.</summary>
    public PixelCanvas Mark(int step) => marks[Math.Clamp(step, 0, MarkSteps - 1)] ??= PaintMark(Math.Clamp(step, 0, MarkSteps - 1));

    static PixelCanvas PaintMark(int step)
    {
        var picture = new PixelCanvas(MarkWide, MarkHigh);
        double wide = 7.2 - 1.05 * step, high = 4.2 - 0.6 * step;
        for (int y = 0; y < MarkHigh; y++)
            for (int x = 0; x < MarkWide; x++)
            {
                double dx = (x - MarkWide / 2) / wide, dy = (y - MarkHigh / 2) / high, far = Math.Sqrt(dx * dx + dy * dy);
                if (Math.Abs(far - 1) * wide < 0.62) picture.SetPixel(x, y, cold[Math.Min(3, 1 + step / 2)]);
            }
        picture.SetPixel(MarkWide / 2, MarkHigh / 2, cold[Math.Min(4, 1 + step)]);
        return picture;
    }
}
