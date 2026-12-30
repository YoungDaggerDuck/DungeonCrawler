// The arc of a stroke (decision 0244; SwingPainter.cs is the hub): from where the blade was a moment ago to where it is, round whoever strikes, its outer edge as far as the blow reaches. While the blade flies its head is the blade itself, straight from the hand outward and as broad as that is long; once it has gone by, the arc
// thins from its tail and comes apart in streaks. What an edge is of (SwingLook.Edge) is told by the place, in degrees from where one aims, so nothing of it runs along as the arc grows. Everything about an angle is worked out once, a quarter of a degree at a time; then each pixel is looked at nine times and is what most of
// those looks saw.

namespace Game.Art;

public sealed partial class SwingPainter
{
    // How far from the middle of a round a pixel can be told, in art pixels, and how far away and which way round each third of a pixel lies from it.
    const int Round = 58, Thirds = (2 * Round + 1) * 3, Turns = 4 * 380;
    static readonly Lazy<(float Far, float Turn)[]> places = new(static () =>
    {
        var all = new (float, float)[Thirds * Thirds];
        for (int j = 0; j < Thirds; j++)
            for (int i = 0; i < Thirds; i++)
            {
                double x = (i + 0.5) / 3 - 0.5 - Round, y = (j + 0.5) / 3 - 0.5 - Round;
                all[j * Thirds + i] = ((float)Math.Sqrt(x * x + y * y), (float)(Math.Atan2(y, x) * 180 / Math.PI));
            }
        return all;
    });

    // For each quarter of a degree from the tail on: how far out the edge is, and how broad the arc; and from where on each streak of its tail is still there, from the edge inward.
    readonly double[] edgeAt = new double[Turns], broadAt = new double[Turns], streaks = new double[40];

    /// <summary>
    /// An arc about a place (from the middle of the pictures), out to `reach`: from `tail` to `head`, in degrees from where one aims, on the side one strikes from (1 as the clock turns, -1 against it). `flies`: the blade is still on its way, and is its head. `gone`: how much of it is gone, from 0 to 1, once it is not.
    /// </summary>
    public void Arc(SwingLook look, double x, double y, double aim, int side, double tail, double head, double reach, bool flies, double gone)
    {
        double span = head - tail;
        if (span < 1) return;
        (int cx, int cy) = ((int)Math.Round(x), (int)Math.Round(y));
        bool big = reach > 40;
        int turns = Math.Min(Turns - 1, (int)(span * 4) + 1);
        Edges(look.Edge, tail, span, turns, reach, flies, gone);
        double lane = big ? 2.6 : 2.2, rim = (big ? 1.9 : 1.5) - 0.5 * gone;
        for (int k = 0; k < streaks.Length; k++) streaks[k] = (0.30 + 0.55 * gone) * Some(k - 2, 7) + 1.02 * Math.Max(0, gone - 0.35);
        Bounds(cx - reach - 5, cy - reach - 5, cx + reach + 5, cy + reach + 5);
        (float Far, float Turn)[] at = places.Value;
        double middle = (head + tail) / 2;
        Span<sbyte> seen = stackalloc sbyte[9];
        Span<uint> to = layer.Edit();
        for (int py = box.Top; py <= box.Bottom; py++)
        {
            int j = py - Far - cy + Round;
            if (j < 0 || j > 2 * Round) continue;
            for (int px = box.Left; px <= box.Right; px++)
            {
                int i = px - Far - cx + Round;
                if (i < 0 || i > 2 * Round) continue;
                int first = j * 3 * Thirds + i * 3;
                (float far, float turn) = at[first + Thirds + 1];
                if (far > reach + 5 || far < 8) continue;
                double q = Wrapped(side * (turn - aim) - middle) + middle, slack = 90 / far;
                if (q < tail - slack || q > head + slack) continue;
                for (int k = 0; k < 9; k++)
                {
                    (far, turn) = at[first + k / 3 * Thirds + k % 3];
                    q = Wrapped(side * (turn - aim) - middle) + middle;
                    seen[k] = (sbyte)Tone(look.Edge, far, q, (q - tail) / span);
                }
                int most = Most(seen);
                if (most >= 0) to[py * Side + px] = Toned(look, most, gone);
            }
        }
        if (look.Edge == SwingEdge.Stars) Stars(cx, cy, aim, side, tail, head, reach, gone);
        Settle(cy);
        return;

        // What is there, so far out and so far round (`v` from 0 at the tail to 1 at the head): -1 for nothing.
        int Tone(SwingEdge edge, double r, double q, double v)
        {
            if (v < 0 || v > 1) return -1;
            int k = Math.Min(turns, (int)((q - tail) * 4));
            double e = edgeAt[k] - r, broad = broadAt[k], in_ = e / Math.Max(broad, 1e-6);
            int tone = e < 0 || in_ > 1 ? -1 : e < rim ? 4 : in_ < 0.52 ? 3 : 2;
            switch (edge)
            {
                case SwingEdge.Petals when tone >= 0 && e < 6 && Part(q / 18) is < 0.06 or > 0.96: tone = 1; break;
                case SwingEdge.Facets when tone >= 0 && e >= rim:
                    double p = Part(q / 19), lit = ((int)Math.Floor(q / 19) & 1) == 0 ? p : 1 - p;
                    tone = lit > 0.15 + 0.85 * in_ ? 3 : lit > in_ - 0.45 ? 2 : 1;
                    break;
                case SwingEdge.Spine when tone >= 0 && v > 0.12 && Math.Abs(reach - 9.5 - r) < 0.9: tone = 0; break;
                case SwingEdge.Stones when tone is 2 or 3: tone--; break;
                case SwingEdge.Track:
                    double w = Part(q / 9);
                    bool inner = Math.Abs(e - Math.Max(broad - 1.6, 3.4)) < 1.1, tie = w < 0.36 && e < broad + 1.2 && e > -1.2;
                    if (tone < 0 && (broad <= 3 || !tie && !inner)) return -1;
                    tone = e >= 0 && e < rim + 0.3 ? 4 : inner ? 3 : tie ? 1 : -1;
                    break;
            }
            if (tone < 0) return -1;
            // Its tail is brushed out: a few streaks, each a little longer or shorter than the next.
            if (v < streaks[Math.Clamp((int)Math.Floor(e / lane) + 2, 0, streaks.Length - 1)]) return -1;
            // The blade's own edge.
            return flies && (1 - v) * span * Math.PI / 180 * r < (big ? 2.4 : 2.0) ? 4 : tone;
        }
    }

    void Edges(SwingEdge edge, double tail, double span, int turns, double reach, bool flies, double gone)
    {
        double thick = (7.5 + 0.17 * reach) * (1 - 0.62 * gone), full = reach - 11, nose = Math.Min(0.45, 26 / span);
        for (int k = 0; k <= turns; k++)
        {
            double z = tail + k * 0.25, v = Clamp(k * 0.25 / span), out_ = 0, broad = thick, p;
            switch (edge)
            {
                case SwingEdge.Tongues:
                    p = Part(z / 15);
                    out_ = 3.4 * (1 - p) * (0.5 + 0.5 * Some(Math.Floor(z / 15))) - 1.0;
                    break;
                case SwingEdge.Chips: out_ = -3.6 * Some(Math.Floor(z / 11)); break;
                case SwingEdge.Foam: out_ = 2.2 * Hump(Part(z / 12)) - 1.2; break;
                case SwingEdge.Petals: out_ = 3.0 * Hump(Part(z / 18)) - 2.0; break;
                case SwingEdge.Barbs: out_ = 0.6 - 3.0 * Part(z / 9); break;
                case SwingEdge.Jelly:
                    out_ = 1.7 * Math.Sin(z / 9) + 1.1 * Math.Sin(z / 4.1 + 1) - 1.0;
                    broad *= 0.92 + 0.16 * Math.Sin(z / 7 + 2);
                    break;
                case SwingEdge.Drops:
                    p = Math.Max(0, Math.Sin(z / 6.5));
                    broad *= 0.80 + 0.34 * p * p;
                    break;
                case SwingEdge.Spine: out_ = -5.0 + 6.4 * Clamp(1 - Math.Abs(Part(z / 9) - 0.5) * 4.4) * Clamp(v * 1.6); break;
                case SwingEdge.Facets:
                    p = Part(z / 19) - 0.5;
                    out_ = reach * Math.Cos(9.5 * Math.PI / 180) / Math.Cos(p * 19 * Math.PI / 180) - reach + 1.4;
                    break;
            }
            double shape;
            if (flies) shape = broad * Math.Pow(v, 1.15) + (full - broad) * Math.Pow(Clamp((v - 1 + nose) / nose), 1.7);
            else
            {
                double end = Clamp((v - 0.80) / 0.2001);
                shape = broad * Math.Pow(v, 0.85) * Math.Sqrt(Math.Max(0, 1 - end * end));
            }
            (edgeAt[k], broadAt[k]) = (reach + out_, shape);
        }
    }

    // Half a round, over a part from 0 to 1.
    static double Hump(double p) => Math.Sqrt(Math.Max(0, 1 - (2 * p - 1) * (2 * p - 1)));
}
