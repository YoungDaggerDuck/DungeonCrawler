// A frame of a pool's or a spring's water (OpenWater.cs is the hub): its bottom, the fish over it, and what stands by it or goes by it upside down, all seen through the slopes of its waves, moved by whole pixels; the opening overhead lying in
// it, pale; and the glints, thin lines where a wave leans to the light. It lies on the ground before the light falls, so the world's light is its light. Only the part in view is painted.

using System.Numerics;
using Engine.Graphics;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    Vector4[] under = [];
    uint[] shown = [];
    bool[] shownBurns = [];

    // The part of it that is worked out, and the part of that which is painted: the same but for a pixel's edge, or for what of a square is another's to paint.
    int ax, ay, bx, by, fromX, fromY, toX, toY;

    /// <summary>Paints the part of it inside a rectangle of the world's art pixels, as it is at a moment of the clock; `movers` what goes by it, which lies in it too.</summary>
    public void Paint(double clock, double left, double top, double right, double bottom, ReadOnlySpan<Mover> movers)
    {
        const int pad = 8;
        (ax, ay) = (Math.Max(2, (int)Math.Floor(left) - Left - pad), Math.Max(2, (int)Math.Floor(top) - Top - pad));
        (bx, by) = (Math.Min(Wide - 2, (int)Math.Ceiling(right) - Left + pad), Math.Min(High - 2, (int)Math.Ceiling(bottom) - Top + pad));
        if (Vast)
        {
            // (Of a square no more than its own and a tile about it.)
            (ax, ay, bx, by) = (Math.Max(ax, (CoreX - TileX - 1) * TS), Math.Max(ay, (CoreY - TileY - 1) * TS), Math.Min(bx, (CoreX - TileX + CoreWide + 1) * TS), Math.Min(by, (CoreY - TileY + CoreHigh + 1) * TS));
        }
        if (ax >= bx || ay >= by || Surface is not { } surface) return;
        (fromX, fromY, toX, toY) = (ax + 1, ay + 1, bx - 1, by - 1);
        if (Vast) (fromX, fromY, toX, toY) = (Math.Max(fromX, (CoreX - TileX) * TS), Math.Max(fromY, (CoreY - TileY) * TS), Math.Min(toX, (CoreX - TileX + CoreWide) * TS), Math.Min(toY, (CoreY - TileY + CoreHigh) * TS));
        room.Fit(Wide * High, 0);
        (under, shown, shownBurns) = (room.Under, room.Shown, room.ShownBurns);
        for (int y = ay; y < by; y++)
        {
            if (evening != null && Dusk > 0)
                for (int i = y * Wide + ax; i < y * Wide + bx; i++) under[i] = Vector4.Lerp(floor[i], evening[i], (float)Dusk);
            else Array.Copy(floor, y * Wide + ax, under, y * Wide + ax, bx - ax);
            Array.Copy(mirror, y * Wide + ax, shown, y * Wide + ax, bx - ax);
            Array.Copy(burns, y * Wide + ax, shownBurns, y * Wide + ax, bx - ax);
        }
        clock *= look.Pace;
        float t = (float)clock;
        Swim(t);
        DrawShades();
        if (look.Surf) Swell(clock);
        foreach (ref readonly Mover m in movers) Pass(m);
        if (Wades) foreach (ref readonly Mover m in movers) Sink(m);
        surface.Shape(ax, ay, bx, by, t, 0, 0, 0);
        DrawLights(surface, t);
        Lay(surface, t, movers);
    }

    // Something that moves, upside down as far below its place as it is above it.
    void Pass(in Mover m)
    {
        Pass(m, m.Picture, false);
        if (m.Glow is { } glow && m.Dims < 0.5) Pass(m, glow, true);
    }

    void Pass(in Mover m, PixelCanvas picture, bool glows)
    {
        // (Of whoever stands in it only what is over the water lies in it, from the water's own line down.)
        double x = m.X - m.OriginX, foot = m.Y - 1 - m.Sunk + Raised(m.X, m.Y - 2);
        if (x + picture.Width < Left + ax || x > Left + bx || foot + m.H + picture.Height < Top + ay || foot > Top + by) return;
        ReadOnlySpan<uint> pixels = picture.Pixels;
        int w = picture.Width, from = (int)Math.Floor(x) - Left, line = (int)Math.Round(foot) - Top, up = (int)Math.Round(m.H);
        for (int y = 0; y < picture.Height; y++)
        {
            if (y > m.OriginY - m.Sunk) break;
            int to = line + (m.OriginY - m.Sunk - 1 - y) + up;
            if (to < ay || to >= by) continue;
            for (int k = 0; k < w; k++)
            {
                uint p = pixels[y * w + k];
                int at = from + k;
                if (p >> 24 < 200 || at < ax || at >= bx) continue;
                (shown[to * Wide + at], shownBurns[to * Wide + at]) = (p, glows);
            }
        }
    }

    void Lay(WaterSurface surface, float t, ReadOnlySpan<Mover> movers)
    {
        (float[] leans, float[] broads, sbyte[] aside, sbyte[] along) = (surface.Leans, surface.Broads, surface.Aside, surface.Along);
        Span<uint> low = Under.Edit(), over = Over.Edit();
        Vector4 glint = Wide4(look.Glint), bright = Wide4(look.Bright), sky = Wide4(look.Sky);
        Vector4? rim = look.Rim is { } a ? Wide4(a) : null, rimLight = look.RimLight is { } b ? Wide4(b) : null;
        // Of an evening nothing on it is as bright as by day.
        if (evening != null && Dusk > 0)
        {
            float late = (float)Dusk;
            (glint, bright, sky) = (Vector4.Lerp(glint, new Vector4(168, 128, 176, 0), late), Vector4.Lerp(bright, new Vector4(214, 184, 208, 0), late), Vector4.Lerp(sky, new Vector4(196, 140, 178, 0), late));
            if (rimLight is { } whole) rimLight = Vector4.Lerp(whole, new Vector4(206, 166, 190, 0), late);
        }
        bool shines = false;
        for (int y = fromY; y < toY; y++)
            for (int x = fromX; x < toX; x++)
            {
                int i = y * Wide + x;
                if (!water[i])
                {
                    (low[i], over[i]) = (look.Surf ? Land(x, y, i, t) : banks != null ? banks[i] : 0, 0);
                    continue;
                }
                float lean = leans[i] * look.Calm, broad = broads[i] * look.Calm, out_ = far[i];
                if (look.Surf)
                {
                    // The long waves that come in to the shore, and lie down as they come.
                    float roller = (Rollers[((Top + y + (int)(t * 9)) & 255) * 256 + ((Left + x + (int)(t * 1.5f)) & 255)] + 0.7f * Rollers[((Top + y + (int)(t * 6.3f) + 97) & 255) * 256 + ((Left + x - (int)(t * 2) + 131) & 255)]) * Math.Clamp(out_ / 60, 0.25f, 1);
                    (lean, broad) = (lean + 0.016f * roller - 0.013f, broad + 0.022f * roller);
                }
                int near = Math.Min(3, (int)(out_ / 3));                                                     // at its very shore what is under it is hardly moved
                int u = Math.Clamp(x + aside[i] * near / 3, ax, bx - 1), v = Math.Clamp(y + along[i] * near / 3, ay, by - 1), from = v * Wide + u;
                Vector4 c = water[from] ? under[from] : under[i];
                float lamp = look.Lights ? c.W : 0;                                                          // (what shines of what is in it: OpenWater.Lights.cs)
                // The opening overhead: a pale patch or two that lies still while the waves break its edges.
                int sx = Left + x + aside[i] * 3, sy = (Top + y + along[i] * 2) * 2;
                float day = look.Overhead ? SkyAt(sx, sy) : 0;
                if (day > 0) c = Vector4.Lerp(c, sky, day * Math.Min(1, out_ / 14));
                // (Tongues of what is hotter that go through what glows, in two flat steps.)
                if (look.Tongues is { } hot && out_ > 5 && TongueAt(sx - aside[i] - (int)(t * look.TonguesGo), Top + y + along[i] + (int)(t * look.TonguesGo * 0.22f)) is > 0 and var much) c = Vector4.Lerp(c, Wide4(hot), much == 2 && out_ > 9 ? 0.42f : 0.20f);
                // What stands by it. Where a wave leans hard it is gone; the farther it hangs, the more it is pulled about.
                int mu = Math.Clamp(x + aside[i] + (int)MathF.Round(0.8f * MathF.Sin((Top + y) * 0.55f + t * 1.7f)), ax, bx - 1), mv = Math.Clamp(y + along[i], ay, by - 1), at = mv * Wide + mu;
                uint p = shown[at];
                float self = 0;
                if (p != 0 && MathF.Abs(lean) < 0.13f)
                {
                    var seen = new Vector4(p & 255, (p >> 8) & 255, (p >> 16) & 255, 0);
                    if (shownBurns[at])
                    {
                        c = Vector4.Lerp(c, seen, 0.85f);
                        self = 0.75f;
                    }
                    else c = Vector4.Lerp(c, seen * new Vector4(0.66f, 0.84f, 0.88f, 0) + new Vector4(4, 16, 20, 0), look.Mirrors * (MathF.Abs(lean) > 0.10f ? 0.5f : 1));
                }
                // The wave's own light and shade, soft and in steps.
                if (broad < -0.02f) c *= broad < -0.07f ? 0.80f : 0.91f;
                else if (broad > 0.02f) c *= broad > 0.07f ? 1.12f : 1.05f;
                // The glints: a line a pixel across along the crest of what leans to the light.
                bool crest = lean > 0.045f && ((leans[i] >= leans[i - Wide] && leans[i] > leans[i + Wide]) || (leans[i] >= leans[i - 1] && leans[i] > leans[i + 1] && lean > 0.095f));
                if (crest && out_ > 2) c = lean > 0.105f ? bright : Vector4.Lerp(c, glint, lean > 0.075f ? 0.75f : lean > 0.058f ? 0.42f : 0.16f);
                // Its shore: a soft line, and a bright one broken along it, that breathe very slowly.
                if (rim is { } edge && look.Flows > 0)
                {
                    // A brook has no foam: a broken line where it runs along its bank.
                    if (out_ < 1.2f && SkyRough(Left + x, Top + y - (int)(t * 9)) && SkyRough(Left + x + 31, Top + y - (int)(t * 7))) c = Vector4.Lerp(c, edge, 0.6f);
                }
                else if (rim is { } line2 && out_ < 2.2f + 0.7f * MathF.Sin(t * 0.5f + (Left + x) / 26f)) c = Vector4.Lerp(c, line2, 0.5f);
                if (rimLight is { } line && out_ < 1.1f && Rough[((Top + y) & 63) * 64 + ((Left + x) & 63)]) c = line;
                if (look.Surf)
                {
                    float whole = 1;
                    Foamed(ref c, ref whole, x, y, i, t);
                }
                if (laps != null && laps[i] && SkyRough(Left + x, Top + y - (int)(t * 12))) c = Vector4.Lerp(c, bright, 0.8f);
                // One clear edge, that laps: a line of light where it meets the land, and a fainter one within.
                if (look.Edge is { } clear)
                {
                    float lap = out_ - 1 + 0.8f * MathF.Sin((Left + x) / 5f + t * 1.3f) + 0.7f * MathF.Sin((Top + y) / 4.3f - t * 1.1f);
                    if (lap < look.EdgeBroad) c = Wide4(clear);
                    else if (lap < look.EdgeFar && look.EdgeWithin is { } within) c = Vector4.Lerp(c, Wide4(within), 0.28f);
                }
                if (stone != null) Stirred(ref c, i, x, y, t);
                if (lamp > 0) self = MathF.Max(self, lamp);
                if (look.Shines > 0) self = MathF.Max(self, Math.Clamp(look.Shines - out_ * 0.010f, look.ShinesDeep, look.Shines));
                c = Vector4.Clamp(c, Vector4.Zero, new Vector4(255));
                low[i] = (uint)c.X | ((uint)c.Y << 8) | ((uint)c.Z << 16) | 0xFF000000u;
                over[i] = self > 0 ? (uint)(c.X * self) | ((uint)(c.Y * self) << 8) | ((uint)(c.Z * self) << 16) | ((uint)(255 * self) << 24) : 0;
                shines |= self > 0;
            }
        if (Bathers.Count > 0 || wells.Count > 0) Stir(low, over, t);
        if (look.Bubbles > 0 && look.Thick) Domes(low, over, t);
        else if (look.Bubbles > 0) Bubble(low, over, t);
        if (Wades) foreach (ref readonly Mover m in movers) Ripple(m, low, over, t);
        Shines = shines;
    }

    static bool SkyRough(int x, int y) => Rough[(y & 63) * 64 + (x & 63)];

    static Vector4 Wide4(Rgba c) => new(c.R, c.G, c.B, 0);

    // The opening overhead as it lies in water, over a sheet of 256 pixels that fits itself: how strong at each pixel, in steps. And where the bright line of a shore is broken, over one of 64.
    static readonly byte[] SkySheet = MakeSky();
    static readonly bool[] Rough = MakeRough();

    static float SkyAt(int x, int y) => SkySheet[(y & 255) * 256 + (x & 255)] / 100f;

    static double Fitted(double x, double y, int cells, double cell, int salt)
    {
        double u = x / cell, v = y / cell;
        int i = (int)Math.Floor(u), j = (int)Math.Floor(v);
        (u, v) = (u - i, v - j);
        (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
        double At(int a, int b) => Engine.Hash.Hash2(a % cells, b % cells, salt);
        double top = At(i, j) + (At(i + 1, j) - At(i, j)) * u, low = At(i, j + 1) + (At(i + 1, j + 1) - At(i, j + 1)) * u;
        return top + (low - top) * v;
    }

    static byte[] MakeSky()
    {
        var sheet = new byte[256 * 256];
        for (int y = 0; y < 256; y++)
            for (int x = 0; x < 256; x++)
            {
                double f = 0.75 * Fitted(x, y, 5, 51.2, 0x5C1) + 0.25 * Fitted(x, y, 12, 256 / 12.0, 0x5C2), k = Math.Clamp((f - 0.50) / 0.18, 0, 1);
                sheet[y * 256 + x] = (byte)(17 * Math.Floor(k * k * (3 - 2 * k) * 3 + 0.3) / 3);
            }
        return sheet;
    }

    // The tongues: a sheet of 256 pixels that fits itself, long across and drawn out of line; 1 and 2 where there is one.
    static readonly Lazy<byte[]> TongueSheet = new(MakeTongues);

    static int TongueAt(int x, int y) => TongueSheet.Value[(y & 255) * 256 + (x & 255)];

    static byte[] MakeTongues()
    {
        static double Two(double x, double y, int across, int down, int salt)
        {
            double u = x / 256 * across, v = y / 256 * down;
            int i = (int)Math.Floor(u), j = (int)Math.Floor(v);
            (u, v) = (u - i, v - j);
            (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
            double At(int a, int b) => Engine.Hash.Hash2(Engine.Num.FloorMod(a, across), Engine.Num.FloorMod(b, down), salt);
            double top = At(i, j) + (At(i + 1, j) - At(i, j)) * u, low = At(i, j + 1) + (At(i + 1, j + 1) - At(i, j + 1)) * u;
            return top + (low - top) * v;
        }
        var sheet = new byte[256 * 256];
        for (int y = 0; y < 256; y++)
            for (int x = 0; x < 256; x++)
            {
                double wx = x + 34 * (Two(x, y, 4, 5, 0x5D1) - 0.5), wy = y + 26 * (Two(x, y, 3, 4, 0x5D2) - 0.5), f = 0.66 * Two(wx, wy, 4, 13, 0x5D3) + 0.34 * Two(wx, wy, 8, 24, 0x5D4);
                sheet[y * 256 + x] = (byte)(f > 0.70 ? 2 : f > 0.60 ? 1 : 0);
            }
        return sheet;
    }

    static bool[] MakeRough()
    {
        var sheet = new bool[64 * 64];
        for (int i = 0; i < sheet.Length; i++) sheet[i] = Fitted(i % 64, i / 64, 7, 64 / 7.0, 0x5C3) > 0.33;
        return sheet;
    }
}
