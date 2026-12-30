// A stroke over the head and down on the ground (decision 0244; SwingPainter.cs is the hub). Hands and blade are worked out as they are in space, in the plane that stands on the ground along where one aims, and then as they are seen, so it is right whichever way one strikes; seen from before or behind it is laid over a little, or it
// would be no more than a line. The way the blade has come is a band as broad as what is in the hand is heavy; and where it meets the ground there are cracks.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed partial class SwingPainter
{
    /// <summary>How many ticks the blade takes from over the shoulder to the ground, and for how many the band is seen.</summary>
    public const double Falls = 2, BandLasts = 7;

    const int Steps = 40, Slices = 5, FineSide = Side * 3;
    readonly byte[] fine = new byte[FineSide * FineSide];
    static readonly Rgba Crack = new(38, 30, 40);

    /// <summary>One brought down: which way it is aimed, in degrees; whether whoever strikes is seen from before (1), from behind (-1) or from a side (0); how long the blade is from the hand; and where the feet are, from the middle of the pictures.</summary>
    public readonly record struct Stroke(double Aim, int Seen, double Long, double X, double Y)
    {
        double Sin => Math.Sin(Aim * Math.PI / 180);
        double Cos => Math.Cos(Aim * Math.PI / 180);
        double Beside => Seen * -1.5;
        double Laid => (Seen > 0 ? -0.55 : 0.50) * Math.Pow(Math.Abs(Sin), 1.5);
        double Tall => Seen < 0 ? 0.42 : 0.80;

        /// <summary>A place on the blade, so far from the hand when it points so many degrees up.</summary>
        public (double X, double Y) At(double up, double along)
        {
            (double out_, double high) = Hands(up);
            (double es, double ec) = Math.SinCos(up * Math.PI / 180);
            return (X + Beside + (out_ + along * ec) * Cos + Laid * along * es, Y - high + out_ * Sin + along * (ec * Sin - Tall * es));
        }

        /// <summary>Which way the blade is seen to point, in degrees, and how long it is seen to be, as a share of itself.</summary>
        public (double Degrees, double Size) Points(double up)
        {
            (double es, double ec) = Math.SinCos(up * Math.PI / 180);
            double x = ec * Cos + Laid * es, y = ec * Sin - Tall * es;
            return (Math.Atan2(y, x) * 180 / Math.PI, Math.Clamp(Math.Sqrt(x * x + y * y), 0.45, 1));
        }

        /// <summary>Where on the ground it comes down.</summary>
        public (double X, double Y) Ends => (X + (7.5 + Long * 0.93) * Cos * 0.96, Y + (7.5 + Long * 0.93) * Sin * 0.92 - 1);
    }

    // How far out before them the hands are, and how high over the ground, when the blade points so many degrees up.
    static (double Out, double High) Hands(double up)
    {
        double q = Math.Clamp(up, -20, 128) * Math.PI / 180;
        return (7.5 * Math.Cos(q), 12.5 + 10.5 * Math.Sin(q) - 4.0 * Clamp((50 - up) / 60));
    }

    /// <summary>How far up it points, `k` ticks after it began to fall, or before: lifted over the shoulder in `lifts` ticks, down on the ground, where it springs a little.</summary>
    public static double Lifted(double k, double lifts) => k < 0 ? 30 + 112 * Smooth((k + lifts + 1) / lifts * 1.15) : k < Falls ? 142 - 158 * Math.Pow(Clamp((k + 1) / 3), 1.4) : -16 + 7 * Math.Sin(Math.PI * Clamp((k - Falls) / 5));

    /// <summary>The band it leaves in the air, `k` ticks after it began to fall.</summary>
    public void Band(SwingLook look, in Stroke s, double reach, double k)
    {
        if (k < 0 || k >= BandLasts) return;
        double end = Lifted(Math.Min(k, Falls), 1), start = k < Falls ? 142 : 142 - 150 * Smooth((k - 1) / 5), far = s.Long + (reach - s.Long) * 0.55, broad = 3.2 + 1.8 * look.Heavy, gone = k < Falls ? 0 : (k - 1) / 6;
        (double sin, double cos) = Math.SinCos(s.Aim * Math.PI / 180);
        double left = double.MaxValue, right = double.MinValue, top = double.MaxValue, bottom = double.MinValue;
        for (int i = 0; i <= Steps; i++)
            for (int e = 0; e < 2; e++)
            {
                (double x, double y) = s.At(start + (end - start) * i / Steps, e == 0 ? 0 : far);
                (left, right, top, bottom) = (Math.Min(left, x), Math.Max(right, x), Math.Min(top, y), Math.Max(bottom, y));
            }
        Bounds(left - 4, top - 4, right + 4, bottom + 4);
        for (int y = box.Top * 3; y < (box.Bottom + 1) * 3; y++) Array.Clear(fine, y * FineSide + box.Left * 3, Math.Max(0, box.Right - box.Left + 1) * 3);
        Span<(double X, double Y)> corners = stackalloc (double, double)[8];
        for (int i = 0; i < Steps; i++)
        {
            double a = start + (end - start) * i / Steps, b = start + (end - start) * (i + 1) / Steps, nearA = Near(i / (double)Steps), nearB = Near((i + 1) / (double)Steps);
            // From its inner side, which is hardly there, outward to its edge, which is white; and less and less of it toward where the blade came from.
            int fades = (i < 0.30 * Steps ? 2 : i < 0.58 * Steps ? 1 : 0) + (gone > 0.4 ? 1 : 0);
            for (int q = 0; q < Slices; q++)
            {
                double u = q / (double)Slices, w = (q + 1) / (double)Slices;
                int kind = (Slices - 1 - q + fades) switch { 0 => 3, 1 => Thin, 2 => Thin + 1, 3 or 4 => Thin + 2, _ => -1 };
                if (kind >= 0) Fill(a, b, nearA + (far - nearA) * u, nearA + (far - nearA) * w, nearB + (far - nearB) * u, nearB + (far - nearB) * w, kind, s, corners);
            }
            if (fades < 3) Fill(a, b, far - 2.2, far, far - 2.2, far, 4 - fades, s, corners);
        }
        Span<sbyte> seen = stackalloc sbyte[9];
        Span<uint> to = layer.Edit();
        for (int py = box.Top; py <= box.Bottom; py++)
            for (int px = box.Left; px <= box.Right; px++)
            {
                for (int q = 0; q < 9; q++) seen[q] = (sbyte)(fine[(py * 3 + q / 3) * FineSide + px * 3 + q % 3] - 1);
                int best = Most(seen);
                if (best >= 0) to[py * Side + px] = Toned(look, best);
            }
        Settle(sin > -0.35 ? double.NegativeInfinity : double.PositiveInfinity);
        return;

        // How far along the blade the band begins, `v` of the way from its tail to its head: near the hand only where the blade is.
        double Near(double v) => far * (k < Falls ? 0.86 - 0.62 * Math.Pow(v, 1.6) : 0.90 - 0.34 * v);

        // One piece of it, between two places of the blade and, at each, two distances along it, as broad as it is: all that lies within its eight corners.
        void Fill(double a, double b, double fromA, double untilA, double fromB, double untilB, int tone, in Stroke s, Span<(double X, double Y)> corners)
        {
            for (int q = 0; q < 4; q++)
            {
                (double x, double y) = s.At(q < 2 ? a : b, q switch { 0 => fromA, 1 => untilA, 2 => untilB, _ => fromB });
                for (int e = 0; e < 2; e++) corners[q * 2 + e] = ((x + (e == 0 ? -1 : 1) * -sin * broad / 2 + Far + 0.5) * 3, (y + (e == 0 ? -1 : 1) * cos * broad / 2 + Far + 0.5) * 3);
            }
            double high = double.MaxValue, low = double.MinValue;
            foreach ((_, double y) in corners) (high, low) = (Math.Min(high, y), Math.Max(low, y));
            for (int row = Math.Max(box.Top * 3, (int)Math.Ceiling(high - 0.5)); row <= Math.Min((box.Bottom + 1) * 3 - 1, (int)Math.Floor(low - 0.5)); row++)
            {
                double y = row + 0.5, first = double.MaxValue, last = double.MinValue;
                for (int p = 0; p < 8; p++)
                    for (int q = p + 1; q < 8; q++)
                    {
                        (double X, double Y) c = corners[p], d = corners[q];
                        if (c.Y > y == d.Y > y) continue;
                        double x = c.X + (d.X - c.X) * (y - c.Y) / (d.Y - c.Y);
                        (first, last) = (Math.Min(first, x), Math.Max(last, x));
                    }
                int l = Math.Max(box.Left * 3, (int)Math.Ceiling(first - 0.5)), r = Math.Min((box.Right + 1) * 3 - 1, (int)Math.Floor(last - 0.5));
                for (int x = l; x <= r; x++) fine[row * FineSide + x] = (byte)(tone + 1);
            }
        }
    }

    /// <summary>The cracks it leaves in the ground there, `j` ticks after it met it; `number` tells one stroke's from another's.</summary>
    public void Cracks(SwingLook look, double x, double y, double aim, double j, int number)
    {
        if (j < 0) return;
        double grown = Eased((j + 1) / 4), left = 1 - Clamp((j - 14) / 14);
        if (left <= 0) return;
        bool big = look.Heavy > 0.5;
        int many = big ? 5 : 3;
        uint deep = Share(Crack, 0.8 * left), shallow = Share(Crack, 0.55 * left);
        Span<uint> ground = Ground.Edit();
        for (int q = 0; q < many; q++)
        {
            double turn = (aim - 62 + 124.0 * q / (many - 1) + 18 * Hash.Hash2(number, q, 244) - 9) * Math.PI / 180, long_ = (big ? 12 + 6 * Hash.Hash2(number, q, 245) : 6 + 4 * Hash.Hash2(number, q, 245)) * grown, px = x, py = y;
            for (int i = 0; i < (int)long_; i++)
            {
                (double sin, double cos) = Math.SinCos(turn);
                (px, py) = (px + cos, py + sin * 0.9);
                if (i % 4 == 3) turn += 1.5 * Hash.Hash2(number * 31 + q, i, 246) - 0.75;
                Put(ground, (int)Math.Round(px), (int)Math.Round(py), deep);
                if (i < long_ * 0.45) Put(ground, (int)Math.Round(px), (int)Math.Round(py) + 1, shallow);
            }
        }

        // (On the ground itself, which is as much lower on the screen as a blade is high; in rock there is none of it.)
        void Put(Span<uint> ground, int px, int py, uint tone)
        {
            (px, py) = (px + Far, py + Far);
            if (px >= 0 && py >= High && px < Side && py < Side && !InRock(px, py - High)) ground[py * Side + px] = tone;
        }
    }
}
