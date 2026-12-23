// A frame of a Starwell's water (StarPool.cs is the hub). First what lies under it: its bed and its drift of colour, the roof's lights, the stars asleep on its bottom, the whales, less of them the deeper they are, with her own light in the
// water round her, and whoever stands on it, upside down. Then the surface, by its slopes alone: what is under a slope is seen moved by whole pixels, what leans from the light is a little darker, and what leans to it
// far enough gives a glint, in the colour of the light that falls there. There is always a chop on it, too low to give more than a glint here and there; a wave under it lifts it over, so a wave is seen as a gathering of broken
// glints that runs over the water, bright by a lamp and all but gone in the dark, as in the reference (docs/art/references/cohesive/03).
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
    float[] halo = [], halo2 = [];

    // How much is seen of what lies so many pixels down.
    static readonly float[] Seen = [.. Enumerable.Range(0, 260).Select(z => MathF.Exp(-z / 38f))];

    // The part being painted, in its own pixels.
    int ax, ay, bx, by;

    /// <summary>Paints the part of it inside a rectangle of the world's art pixels, as it is at a moment of the game's clock.</summary>
    public void Paint(PoolView view, double clock, double left, double top, double right, double bottom, Func<double, double, Rgba> lightAt)
    {
        const int pad = 8;
        (ax, ay) = (Math.Max(2, (int)Math.Floor(left) - Left - pad), Math.Max(2, (int)Math.Floor(top) - Top - pad));
        (bx, by) = (Math.Min(Wide - 2, (int)Math.Ceiling(right) - Left + pad), Math.Min(High - 2, (int)Math.Ceiling(bottom) - Top + pad));
        if (ax >= bx || ay >= by) return;
        if (under.Length == 0) under = new Vector4[Wide * High];
        for (int y = ay; y < by; y++) Array.Copy(floor, y * Wide + ax, under, y * Wide + ax, bx - ax);
        float t = (float)clock;
        Lights(view, t);
        Asleep(view, t);
        foreach (PoolView.Whale whale in view.Whales) Swimming(whale);
        Mirrored(view);
        Fallen(view, lightAt);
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

    // The light that falls on it, a colour to each eight pixels: what the world's light is there, and hers.
    const int Block = 8;
    Vector4[] fallen = [];

    void Fallen(PoolView view, Func<double, double, Rgba> lightAt)
    {
        int wide = Wide / Block + 2, high = High / Block + 2;
        if (fallen.Length == 0) fallen = new Vector4[wide * high];
        for (int y = ay / Block; y <= Math.Min(high - 1, by / Block + 1); y++)
            for (int x = ax / Block; x <= Math.Min(wide - 1, bx / Block + 1); x++)
            {
                double wx = Left + x * Block, wy = Top + y * Block, dx = wx - view.BlueX, dy = (wy - view.BlueY) * 1.2;
                Rgba c = lightAt(wx / TS, wy / TS);
                float blue = (float)(view.Blue * Math.Max(0, 1 - Math.Sqrt(dx * dx + dy * dy) / 130));
                fallen[y * wide + x] = new Vector4(c.R, c.G, c.B, 0) * (1.15f / 255) + new Vector4(0.10f, 0.34f, 0.50f, 0) * blue + new Vector4(0.20f, 0.31f, 0.46f, 0);
            }
    }

    void Surface(PoolView view, float t)
    {
        surface!.Shape(ax, ay, bx, by, t, (float)(view.WarmX - Left), (float)(view.WarmY - Top), (float)view.Warm);
        (float[] leans, float[] broads, sbyte[] aside, sbyte[] along) = (surface.Leans, surface.Broads, surface.Aside, surface.Along);
        Span<uint> low = Under.Edit(), over = Over.Edit();
        int wideBlocks = Wide / Block + 2;
        for (int y = ay + 1; y < by - 1; y++)
        {
            float fv = (y & (Block - 1)) / (float)Block;
            int blockRow = y / Block * wideBlocks;
            for (int x = ax + 1; x < bx - 1; x++)
            {
                int i = y * Wide + x;
                if (!water[i]) { low[i] = over[i] = 0; continue; }
                // What is under a slope is seen from beside it: by the wave, and a very little by the chop.
                Vector4 c = under[i];
                if ((aside[i] | along[i]) != 0)
                {
                    int u = Math.Clamp(x + aside[i], ax, bx - 1), v = Math.Clamp(y + along[i], ay, by - 1);
                    if (water[v * Wide + u]) c = under[v * Wide + u];
                }
                float lean = leans[i], broad = broads[i];
                // The wave's own light and shade, soft and in steps.
                if (broad < -0.02f) c *= broad < -0.07f ? new Vector4(0.66f, 0.68f, 0.72f, 1) : new Vector4(0.84f, 0.85f, 0.87f, 1);
                // The glints: thin strokes along the crest of what leans to the light, each a pixel across, that run into each other and break off.
                bool crest = lean > 0.045f && ((lean >= leans[i - Wide] && lean > leans[i + Wide]) || (lean >= leans[i - 1] && lean > leans[i + 1] && lean > 0.095f));
                if (crest || broad > 0.02f)
                {
                    int at = blockRow + x / Block;
                    float fu = (x & (Block - 1)) / (float)Block;
                    Vector4 light = Vector4.Lerp(Vector4.Lerp(fallen[at], fallen[at + 1], fu), Vector4.Lerp(fallen[at + wideBlocks], fallen[at + wideBlocks + 1], fu), fv);
                    if (broad > 0.02f) c += light * new Vector4(22, 40, 56, 0) * (broad > 0.10f ? 1.3f : broad > 0.055f ? 0.85f : 0.4f);
                    if (crest)
                    {
                        float glint = lean > 0.185f ? 1 : lean > 0.135f ? 0.70f : lean > 0.095f ? 0.46f : lean > 0.066f ? 0.28f : 0.14f;
                        Vector4 bright = Vector4.Min(light * new Vector4(232, 244, 255, 0), new Vector4(250, 252, 255, 0));
                        float shines = MathF.Max(c.W, 0.30f + 0.6f * glint);
                        c += (bright - c) * glint;
                        c.W = shines;
                    }
                }
                foreach (PoolView.Foam foam in view.Foams) White(foam, x, y, ref c);
                c = Vector4.Clamp(c, Vector4.Zero, new Vector4(255, 255, 255, 1));
                low[i] = (uint)c.X | ((uint)c.Y << 8) | ((uint)c.Z << 16) | 0xFF000000u;
                float g = c.W;
                over[i] = (uint)(c.X * g) | ((uint)(c.Y * g) << 8) | ((uint)(c.Z * g) << 16) | ((uint)(255 * g) << 24);
            }
        }
    }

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
