// A frame of a Starwell's water (StarPool.cs is the hub). First what lies under it: its bed and its drift of colour, the roof's lights, the stars asleep on its bottom, the whales, less of them the deeper they are, with her own light in the
// water round her, and whoever stands on it, upside down. Then the surface, by its slopes alone: what is under a slope is seen moved by whole pixels, what leans from the light is a little darker, and where a slope is at its steepest there
// is a thin line of light, as pale as the light that falls there. A line is broken wherever the slope is less, so a ring is never whole.
//
// Only the part in view is painted. Pixels are four numbers: red, green, blue, and how much of itself it shines.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art;

namespace Game.Rendering;

public sealed partial class StarPool
{
    Vector4[] under = [];
    float[] height = [];
    float[] halo = [], halo2 = [];

    // How much is seen of what lies so many pixels down.
    static readonly float[] Seen = [.. Enumerable.Range(0, 260).Select(z => MathF.Exp(-z / 38f))];

    // The part being painted, in its own pixels.
    int ax, ay, bx, by;

    /// <summary>Paints the part of it inside a rectangle of the world's art pixels, as it is at a moment of the game's clock.</summary>
    public void Paint(PoolView view, double clock, double left, double top, double right, double bottom)
    {
        const int pad = 8;
        (ax, ay) = (Math.Max(2, (int)Math.Floor(left) - Left - pad), Math.Max(2, (int)Math.Floor(top) - Top - pad));
        (bx, by) = (Math.Min(Wide - 2, (int)Math.Ceiling(right) - Left + pad), Math.Min(High - 2, (int)Math.Ceiling(bottom) - Top + pad));
        if (ax >= bx || ay >= by) return;
        if (under.Length == 0) (under, height) = (new Vector4[Wide * High], new float[Wide * High]);
        for (int y = ay; y < by; y++) Array.Copy(floor, y * Wide + ax, under, y * Wide + ax, bx - ax);
        float t = (float)clock;
        Lights(view, t);
        Asleep(view, t);
        foreach (PoolView.Whale whale in view.Whales) Swimming(whale);
        Mirrored(view);
        Heights(clock);
        Surface(view, t);
    }

    bool In(int x, int y) => x >= ax && y >= ay && x < bx && y < by && water[y * Wide + x];

    void Brighten(int x, int y, Vector4 c, float shines)
    {
        if (!In(x, y)) return;
        ref Vector4 at = ref under[y * Wide + x];
        at = Vector4.Max(at, c with { W = shines });
    }

    // The roof's lights: each dims and brightens slowly, and the brightest have four faint points. They are dimmer while she is there.
    void Lights(PoolView view, float t)
    {
        float dim = 1 - 0.25f * (float)view.Blue;
        for (int i = 0; i < stars.Length; i++)
        {
            (int x, int y, float bright, byte tone) = stars[i];
            if (!In(x, y)) continue;
            float b = bright * (0.76f + 0.24f * MathF.Sin(t * 1.1f + i * 1.7f)) * dim;
            Brighten(x, y, Star[tone] * MathF.Min(1, 0.35f + b), MathF.Min(1, 0.4f + b));
            if (b < 0.70f) continue;
            Vector4 faint = Star[tone] * (0.42f * b);
            Brighten(x - 1, y, faint, 0.5f);
            Brighten(x + 1, y, faint, 0.5f);
            Brighten(x, y - 1, faint, 0.5f);
            Brighten(x, y + 1, faint, 0.5f);
        }
    }

    // Those that sleep: a dark star on the bottom, shut like a flower, brighter to whoever is near. Those that are up are seen in the water under them.
    void Asleep(PoolView view, float t)
    {
        foreach (PoolView.Sleeper q in view.Sleepers)
        {
            double cx = q.X - Left, cy = q.Y - Top + (q.Up ? q.H : 0);
            int r = q.Up ? 6 : 12;
            for (int y = (int)cy - r; y <= cy + r; y++)
                for (int x = (int)cx - r; x <= cx + r; x++)
                {
                    if (!In(x, y)) continue;
                    double dx = x + 0.5 - cx, dy = (y + 0.5 - cy) * 1.15, d = Math.Sqrt(dx * dx + dy * dy);
                    ref Vector4 at = ref under[y * Wide + x];
                    if (q.Up)
                    {
                        if (d < 5 && q.Bright > 0.05) at = Deep[d < 1.6 ? 7 : d < 3.2 ? 5 : 4] with { W = 0.8f * (float)q.Bright };
                        continue;
                    }
                    double a = Math.Atan2(dy, dx), reach = 4.6 + 6 * Math.Pow(Math.Abs(Math.Cos(a * 2.5 + q.Which)), 1.6);
                    if (d < 2.2) at = Deep[Math.Sin(t * 1.6 + q.Which) > 0 ? 6 : 5] with { W = 0.9f };
                    else if (d < reach) at = Deep[(Math.Cos(a - 3.9) > 0 ? 4 : 3) + (q.Bright > 0.6 ? 1 : 0)] with { W = 0.35f + 0.5f * (float)q.Bright };
                }
        }
    }

    // One of the two under the water: the deeper a part of her, the less is seen of it, and the bluer. Her own light stands in the water round her, in flat steps.
    void Swimming(PoolView.Whale whale)
    {
        StarWhale w = whale.Picture;
        ReadOnlySpan<uint> pixels = w.Picture.Pixels;
        int pw = w.Picture.Width, ph = w.Picture.Height, ox = w.Left - Left, oy = w.Top - Top;
        const int block = 8;
        int hw = Wide / block + 1, hh = High / block + 1;
        if (halo.Length == 0) (halo, halo2) = (new float[hw * hh], new float[hw * hh]);
        Array.Clear(halo);
        for (int y = 0; y < ph; y++)
            for (int x = 0; x < pw; x++)
            {
                if (pixels[y * pw + x] == 0) continue;
                int gx = x + ox, gy = y + oy;
                float z = w.Height[y * pw + x];
                if (z > 0.5f || (uint)gx >= (uint)Wide || (uint)gy >= (uint)High) continue;
                halo[gy / block * hw + gx / block] += Seen[Math.Min(259, (int)-z)] / (block * block);
            }
        for (int pass = 0; pass < 3; pass++)
        {
            for (int y = 1; y < hh - 1; y++)
                for (int x = 1; x < hw - 1; x++)
                {
                    int i = y * hw + x;
                    halo2[i] = 0.28f * halo[i] + 0.12f * (halo[i - 1] + halo[i + 1] + halo[i - hw] + halo[i + hw]) + 0.06f * (halo[i - hw - 1] + halo[i - hw + 1] + halo[i + hw - 1] + halo[i + hw + 1]);
                }
            (halo, halo2) = (halo2, halo);
        }
        var light = new Vector4(5, 30, 50, 0) * whale.Come;
        for (int y = ay; y < by; y++)
        {
            float v = (y + 0.5f) / block - 0.5f;
            int gy = Math.Clamp((int)v, 0, hh - 2);
            for (int x = ax; x < bx; x++)
            {
                int i = y * Wide + x;
                if (!water[i]) continue;
                float u = (x + 0.5f) / block - 0.5f;
                int gx = Math.Clamp((int)u, 0, hw - 2), at = gy * hw + gx;
                float fu = Math.Clamp(u - gx, 0, 1), fv = Math.Clamp(v - gy, 0, 1);
                float soft = (halo[at] * (1 - fu) + halo[at + 1] * fu) * (1 - fv) + (halo[at + hw] * (1 - fu) + halo[at + hw + 1] * fu) * fv;
                int steps = (int)(soft * 6 + 0.35f);
                if (steps > 0) under[i] += light * (steps / 6f);
            }
        }
        var tint = new Vector4(0.86f, 0.98f, 1.06f, 0);
        for (int y = 0; y < ph; y++)
            for (int x = 0; x < pw; x++)
            {
                uint p = pixels[y * pw + x];
                if (p == 0) continue;
                int gx = x + ox, gy = y + oy;
                float z = w.Height[y * pw + x];
                if (z > 2)
                {
                    // What is over the water throws its shade on it, a little to the east.
                    int sx = gx + 5, sy = gy + (int)(z * StarWhale.Up) + 3;
                    if (In(sx, sy)) under[sy * Wide + sx] *= new Vector4(0.90f, 0.92f, 0.94f, 1);
                    continue;
                }
                if (z > 0.5f || !In(gx, gy)) continue;
                float e = Seen[Math.Min(259, (int)-z)] * whale.Come;
                ref Vector4 at = ref under[gy * Wide + gx];
                var skin = new Vector4(p & 255, (p >> 8) & 255, (p >> 16) & 255, 0);
                float shines = MathF.Max(at.W, 0.22f + 0.55f * e);
                at = at * (1 - e * 0.96f) + skin * tint * ((0.35f + 0.62f * e) * e);
                at.W = shines;
            }
    }

    // Whoever stands on it, upside down under their feet.
    void Mirrored(PoolView view)
    {
        if (view.Figure is not { } figure) return;
        ReadOnlySpan<uint> pixels = figure.Pixels;
        int fx = (int)Math.Floor(view.FigureX) - Left - view.FeetX, fy = (int)Math.Floor(view.FigureY) - Top;
        for (int y = 0; y < view.FeetY; y++)
            for (int x = 0; x < figure.Width; x++)
            {
                uint p = pixels[y * figure.Width + x];
                if (p >> 24 < 200) continue;
                int gx = fx + x, gy = fy + view.FeetY - y;
                if (!In(gx, gy)) continue;
                ref Vector4 at = ref under[gy * Wide + gx];
                at = at * 0.40f + new Vector4((p & 255) * 0.34f, ((p >> 8) & 255) * 0.42f, ((p >> 16) & 255) * 0.60f, 0);
                at.W = 0.4f;
            }
    }

    void Surface(PoolView view, float t)
    {
        Span<uint> low = Under.Edit(), over = Over.Edit();
        float wx = (float)(view.WarmX - Left), wy = (float)(view.WarmY - Top), warm = (float)view.Warm, ux = (float)(view.BlueX - Left), uy = (float)(view.BlueY - Top), blue = (float)view.Blue;
        for (int y = ay; y < by; y++)
            for (int x = ax; x < bx; x++)
            {
                int i = y * Wide + x;
                if (!water[i]) { low[i] = over[i] = 0; continue; }
                float hw = height[i - 1], he = height[i + 1], hn = height[i - Wide], hs = height[i + Wide], gx = (he - hw) * 0.5f, gy = (hs - hn) * 0.5f;
                Vector4 c = under[i];
                // What is under a slope is seen from beside it.
                if (gx * gx + gy * gy > 0.0004f)
                {
                    int px = Math.Clamp(x + (int)MathF.Round(Math.Clamp(gx * 26, -5, 5)), ax, bx - 1), py = Math.Clamp(y + (int)MathF.Round(Math.Clamp(gy * 26, -4, 4)), ay, by - 1);
                    if (water[py * Wide + px]) c = under[py * Wide + px];
                }
                float lean = -gx * 0.72f - gy;
                if (lean < -0.016f) c *= new Vector4(0.86f, 0.86f, 0.86f, 1);
                if (lean < -0.05f) c *= new Vector4(0.86f, 0.86f, 0.86f, 1);
                if (lean > 0.014f)
                {
                    c += Line[0] * (lean > 0.05f ? 1.3f : 0.65f);
                    // A line: where the slope is at its steepest across it, and nowhere beside.
                    float above = Lean(i - Wide), below = Lean(i + Wide);
                    bool top = lean >= below && lean > above;
                    if (!top && MathF.Abs(gx) > MathF.Abs(gy) * 1.3f) top = lean >= Lean(i + 1) && lean > Lean(i - 1);
                    if (top && lean > 0.021f)
                    {
                        int k = lean > 0.105f ? 3 : lean > 0.050f ? 2 : 1;
                        float dw = MathF.Sqrt((x - wx) * (x - wx) + (y - wy) * (y - wy)) / 96, du = MathF.Sqrt((x - ux) * (x - ux) + (y - uy) * (y - uy)) / 150;
                        var light = new Vector4(0.50f, 0.64f, 0.78f, 0);
                        if (dw < 1) light += new Vector4(1.10f, 0.76f, 0.46f, 0) * (warm * 0.8f * (1 - dw));
                        if (du < 1) light += new Vector4(0.12f, 0.46f, 0.62f, 0) * (blue * (1 - du));
                        Vector4 line = Line[k] * Vector4.Min(light, new Vector4(1.25f));
                        c = Vector4.Max(c, line) with { W = MathF.Max(c.W, 0.30f + 0.17f * k) };
                    }
                }
                foreach (PoolView.Foam foam in view.Foams) White(foam, x, y, ref c);
                c = Vector4.Clamp(c, Vector4.Zero, new Vector4(255, 255, 255, 1));
                low[i] = (uint)c.X | ((uint)c.Y << 8) | ((uint)c.Z << 16) | 0xFF000000u;
                float g = c.W;
                over[i] = (uint)(c.X * g) | ((uint)(c.Y * g) << 8) | ((uint)(c.Z * g) << 16) | ((uint)(255 * g) << 24);
            }
    }

    float Lean(int i) => -(height[i + 1] - height[i - 1]) * 0.36f - (height[i + Wide] - height[i - Wide]) * 0.5f;

    /// <summary>For how long white water lies where something fell in.</summary>
    public const double FoamLasts = 2.6;

    // White water: a patch that opens, comes apart in holes and is gone.
    void White(in PoolView.Foam foam, int x, int y, ref Vector4 c)
    {
        double u = foam.Since / FoamLasts;
        if (u is <= 0 or >= 1) return;
        double dx = x + Left - foam.X, dy = (y + Top - foam.Y) * 1.55, reach = foam.Reach * (0.45 + 0.75 * Math.Sqrt(u)), r = Math.Sqrt(dx * dx + dy * dy) / reach;
        if (r > 1.15) return;
        double n = Field(x + Left, (y + Top) * 1.5, 7, 21) * 0.62 + Field(x + Left + 5, (y + Top) * 1.5, 3.4, 22) * 0.38, ring = Math.Exp(-(r - 0.80) * (r - 0.80) / 0.0676);
        double k = (r < 1 ? 0.36 * Math.Pow(1 - u, 1.2) : 0) + 0.42 * ring * (1 - u) + (n - 0.5) * 0.9;
        int tone = k > 0.84 ? 3 : k > 0.58 ? 2 : k > 0.38 ? 1 : 0;
        if (tone > 0) c = (Line[tone] * (tone > 1 ? 1 : 0.8f)) with { W = 0.35f + 0.17f * tone };
    }
}
