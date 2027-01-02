// A step in and one straight line (decision 0244; SwingPainter.cs is the hub): what is seen of a thrust while the blade is out of sight. A lens of light from where whoever strikes set off to as far as the point comes, broadest a third of the way along it, that is gone from its near end; a star where it ends; and lines of wind behind
// them. It lies where the stroke began, however far they have stepped since.

namespace Game.Art;

public sealed partial class SwingPainter
{
    /// <summary>For how many ticks it is seen.</summary>
    public const double LineLasts = 10;

    static readonly int[] starGrows = [4, 6, 4, 2];

    /// <summary>The line from a place (from the middle of the pictures) `far` along where one aims, so many ticks after it began to be seen; `side` as an arc has it.</summary>
    public void Line(SwingLook look, double x, double y, double aim, int side, double far, double reach, double k)
    {
        if (k < 0 || k >= LineLasts) return;
        (double sin, double cos) = Math.SinCos(aim * Math.PI / 180);
        (int cx, int cy) = ((int)Math.Round(x), (int)Math.Round(y));
        double left = Smooth((k - 2) / (LineLasts - 2)), from = 6 + (far - 14) * left, to = far * Math.Min(1, 0.72 + 0.14 * (k + 1)), most = (6.4 + 0.02 * reach) * (1 - 0.75 * left);
        const double Slack = 11;
        Bounds(cx + Math.Min(0, far * cos) - Slack, cy + Math.Min(0, far * sin) - Slack, cx + Math.Max(0, far * cos) + Slack, cy + Math.Max(0, far * sin) + Slack);
        Span<sbyte> seen = stackalloc sbyte[9];
        Span<uint> out_ = layer.Edit();
        for (int py = box.Top; py <= box.Bottom; py++)
            for (int px = box.Left; px <= box.Right; px++)
            {
                double dx = px - Far - cx, dy = py - Far - cy;
                if (Math.Abs(-dx * sin + dy * cos) > Slack) continue;
                for (int i = 0; i < 9; i++)
                {
                    double a = dx + (i % 3 - 1) / 3.0, b = dy + (i / 3 - 1) / 3.0, u = a * cos + b * sin, v = (-a * sin + b * cos) * side;
                    seen[i] = (sbyte)Tone(u, v);
                }
                int best = Most(seen);
                if (best >= 0) out_[py * Side + px] = Toned(look, best);
            }
        if (k >= 1 && k < 5) Star(cx + (far - 3) * cos, cy + (far - 3) * sin, starGrows[(int)k - 1], look.Tones[4], look.Tones[3]);
        Settle(sin > -0.35 ? double.NegativeInfinity : double.PositiveInfinity);
        return;

        int Tone(double u, double v)
        {
            double p = (u - from) / Math.Max(1e-6, to - from);
            if (p < 0 || p > 1) return -1;
            double wide = most * Math.Min(1, Math.Pow(p / 0.32, 0.8)) * Math.Pow(Clamp((1 - p) / 0.68), 0.8), across = Math.Abs(v);
            if (look.Edge == SwingEdge.Petals) wide += ((p is > 0.1 and < 0.8 ? 2.0 * Hump(Part(u / 8)) : 0) - 0.6) * (1 - left);
            if (across > wide || p < (0.18 + 0.5 * left) * Some(Math.Floor((v + 20) / 2.4), 9)) return -1;
            // (White along its middle, and seen through to both sides of that; as it goes all of it is.)
            return across < 0.34 * wide ? left < 0.5 ? 4 : 3 : across > wide - 1.3 ? left < 0.5 ? 3 : Thin : v < 0 ? Thin : Thin + 1;
        }
    }

    /// <summary>Three lines of wind behind somebody who is there, along where they went, so many ticks after they set off.</summary>
    public void Wind(SwingLook look, double x, double y, double aim, double k)
    {
        if (k < 0 || k >= 7) return;
        (double sin, double cos) = Math.SinCos(aim * Math.PI / 180);
        Bounds(x - 46, y - 46, x + 46, y + 46);
        double big = Math.Max(Math.Abs(cos), Math.Abs(sin));
        for (int j = 0; j < 3; j++)
        {
            double back = 9 + 3 * j + k * 1.2, long_ = Math.Max(1, (11 - 3 * Math.Abs(j - 1)) * (1 - k / 8)), px = x - cos * back - sin * (j - 1) * 6, py = y - sin * back + cos * (j - 1) * 5;
            for (int i = 0; i <= (int)(long_ * big); i++) Dot(Far + (int)Math.Round(px - i * cos / big), Far + (int)Math.Round(py - i * sin / big), look.Tones[3]);
        }
        Settle(double.PositiveInfinity, shade: false);
    }

    static double Smooth(double u) => u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u);
    static double Eased(double u) => u <= 0 ? 0 : u >= 1 ? 1 : 1 - (1 - u) * (1 - u);
}
