// A slime's body (SlimeArt.cs is the hub): which pixels it has and which of its six tones each is. The easel holds one picture
// as it is painted, in the slime's own places: x from its middle, v up from the ground.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static partial class SlimeArt
{
    // A dome broad at its foot, or a drop drawn long as it goes up.
    enum Foot { Dome, Drop }

    // The head, middle and tail of a leap seen from the side, for a body 16 wide: each across, up, and how thick.
    static (double X, double V, double Thick)[] LeapOf(SlimePose pose) => pose switch
    {
        SlimePose.Launch => [(4.5, 13.0, 5.6), (0.0, 8.0, 5.4), (-4.5, 3.4, 3.2)],
        SlimePose.Rise => [(5.0, 8.0, 6.2), (-0.5, 10.0, 5.2), (-9.0, 3.4, 1.0)],
        _ => [(3.5, 5.6, 5.8), (1.0, 11.5, 4.6), (-5.0, 16.5, 0.9)],
    };

    sealed partial class Easel(Sort sort, int wide, int high, Facing facing, SlimeMood mood, int t, Foot foot, SlimePose? leap)
    {
        // The picture as it is painted, and where the ground under the slime's middle is on it.
        const int Wide = 72, High = 70, OX = 36, OY = 68;

        readonly PixelCanvas colour = new(Wide, High);
        readonly PixelCanvas glow = new(Wide, High);
        bool glows;

        readonly Rgba[] tone = TonesOf(sort);

        // Each pixel of the body: its tone, how far it is across and up from the body's middle (-1 to 1), and whether it is its edge.
        readonly Dictionary<(int X, int V), (int Tone, double A, double B, bool Edge)> on = [];

        // Half a pixel, for a body an even number of pixels wide; where its head is, in a leap; and its top.
        double off;
        (double X, double V, double Thick)? head;
        double half;
        int top, headX;

        void At(int x, int v, Rgba c, bool lit = false)
        {
            int px = OX + x, py = OY - 1 - v;
            if (px < 0 || py < 0 || px >= Wide || py >= High) return;
            colour.SetPixel(px, py, c);
            glow.SetPixel(px, py, lit ? c : default);
            glows |= lit;
        }

        public void PaintBody()
        {
            off = wide % 2 == 0 ? 0.5 : 0;
            var places = new Dictionary<(int X, int V), double>();
            if (leap is { } pose) Leap(pose, places);
            else
            {
                for (int v = 0; v < high; v++)
                {
                    double r = HalfAt((v + 0.5) / high) * wide / 2.0;
                    for (int x = -wide; x <= wide; x++)
                        if (Math.Abs(x + off) <= r - 0.02) places[(x, v)] = x + off;
                }
            }
            half = wide / 2.0;
            if (leap != null)
            {
                // Lit about its own middle.
                int x0 = places.Keys.Min(p => p.X), x1 = places.Keys.Max(p => p.X);
                (half, high) = ((x1 - x0 + 1) / 2.0, places.Keys.Max(p => p.V) + 1);
                double middle = (x0 + x1) / 2.0 + 0.5;
                foreach ((int X, int V) p in places.Keys.ToList()) places[p] -= middle;
            }
            foreach (((int x, int v), double u) in places)
            {
                double a = u / half, b = ((v + 0.5) / high - 0.5) * 2;
                double d = Far(a + 0.30, (b - 0.38) * (high > 7 ? 0.9 : 0.6));
                int n = Far(a + 0.36, b - 0.52) < (high is > 6 and < 18 ? 0.24 : 0.13) ? 4 : d < 0.62 ? 3 : d < 1.18 ? 2 : 1;
                bool Has(int dx, int dv) => places.ContainsKey((x + dx, v + dv));
                bool edge = !(Has(0, 1) && Has(0, -1) && Has(-1, 0) && Has(1, 0));
                if (edge) n = RimAt(a, b, n);
                else if (a > 0.10 && b < 0.25 && !(Has(1, 0) && Has(2, 0) && Has(1, -1) && Has(0, -2))) n = 5;
                on[(x, v)] = (n, a, b, edge);
                At(x, v, tone[sort == Sort.Ember && n == 5 ? 2 : n]);
            }
            top = high - 1;
            if (head is { } at)
            {
                headX = (int)Math.Round(at.X - (leap == SlimePose.Fall ? -0.5 : 1.5));
                top = places.Keys.Where(p => p.X == headX).Max(p => p.V);
            }
        }

        static double Far(double x, double y) => Math.Sqrt(x * x + y * y);

        // Its edge has no line round it (the owner, 27 December 2026: "reduce harsh outline of slimes"): it is lit as the rest of it is, a step deeper than what lies beside it where it looks up to the light, its shade where it looks aside, and deepest under it, away from the light, where it meets the ground.
        static int RimAt(double a, double b, int inside)
        {
            double up = 0.82 * b - 0.57 * a;
            return up > 0.22 ? Math.Min(inside, 2) : up > -0.42 ? 1 : 6;
        }

        // The body's half width at a height from 0 to 1, as a part of the most it has.
        double HalfAt(double t)
        {
            double c = foot == Foot.Drop ? 0.52 : 0.34;
            if (t >= c) return Math.Sqrt(Math.Max(0, 1 - Math.Pow((t - c) / (1 - c), 2.2)));
            if (foot == Foot.Drop) return Math.Pow(Math.Sin(t / c * Math.PI / 2), 0.62);
            double low = (c - t) / c * 0.66;
            return Math.Sqrt(1 - low * low);
        }

        // A leap is a stroke of a brush from its head to its tail, thick to thin, set down on the ground.
        void Leap(SlimePose pose, Dictionary<(int X, int V), double> places)
        {
            double k = wide / 16.0;
            (double X, double V, double Thick)[] path = LeapOf(pose);
            var found = new HashSet<(int X, int V)>();
            const int parts = 40;
            for (int i = 0; i <= parts; i++)
            {
                double s = i / (double)parts, a = (1 - s) * (1 - s), b = 2 * s * (1 - s), c = s * s;
                double x = (a * path[0].X + b * path[1].X + c * path[2].X) * k, v = (a * path[0].V + b * path[1].V + c * path[2].V) * k;
                double q = (a * path[0].Thick + b * path[1].Thick + c * path[2].Thick) * k;
                for (int y = (int)(v - q) - 1; y < (int)(v + q) + 2; y++)
                    for (int u = (int)(x - q) - 1; u < (int)(x + q) + 2; u++)
                        if (Far(u + 0.5 - x, y + 0.5 - v) <= q) found.Add((u, y));
            }
            int low = found.Min(p => p.V);
            off = 0.5;
            foreach ((int x, int v) in found) places[(x, v - low)] = x + 0.5;
            head = (path[0].X * k, path[0].V * k - low, path[0].Thick * k);
        }

        /// <summary>The picture, cut to what is on it.</summary>
        public Picture Done(int shadow)
        {
            int x0 = Wide, y0 = High, x1 = -1, y1 = -1;
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++)
                {
                    if (colour.GetPacked(x, y) == 0) continue;
                    (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
                }
            // As many pixels on each side of its middle, so that it is mirrored about it.
            int side = Math.Max(OX - x0, x1 + 1 - OX);
            (x0, x1) = (OX - side, OX + side - 1);
            return new Picture(Cut(colour, x0, y0, x1, y1), OX - x0, OY - y0, glows ? Cut(glow, x0, y0, x1, y1) : null) { ShadowWidth = shadow };
        }

        static PixelCanvas Cut(PixelCanvas of, int x0, int y0, int x1, int y1)
        {
            var cut = new PixelCanvas(x1 - x0 + 1, y1 - y0 + 1);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++) cut.SetPixel(x - x0, y - y0, of.GetPixel(x, y));
            return cut;
        }
    }
}
