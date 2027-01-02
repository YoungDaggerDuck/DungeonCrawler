// What is thick, as magma is (LivingLook.Thick; OpenWater.cs is the hub): gas comes up in it here and there and swells to a dome, slowly, with light on its shoulder; the dome trembles and bursts, its skin flies apart in a few drops, and a ring goes out over the surface from there. And what stands in it has a line of
// heat round its foot, as the shore has. Where and when is by the clock and the place alone.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    // How much of its time a dome swells; after that it bursts.
    const double Swells = 0.84;

    // Which of them have burst this time round: so that each presses the surface once.
    bool[] burst = [];

    void Domes(Span<uint> low, Span<uint> over, float t)
    {
        int many = (int)(Tiled * look.Bubbles);
        if (burst.Length != many) burst = new bool[many];
        for (int n = 0; n < many; n++)
        {
            double own = Hash.Hash2(n, TileX * 31 + TileY, 0x3E60), lasts = 0.9 + 1.3 * own, now = t / lasts + own * 7, u = now - Math.Floor(now);
            // (Each time somewhere else, and one time in four nowhere.)
            int turn = (int)Math.Floor(now) & 0xFFFF;
            if (u < Swells) burst[n] = false;
            if (Hash.Below(n, turn, 0x3E61, 4) == 0) continue;
            int cx = (int)(Hash.Hash2(n, turn, 0x3E62) * Wide), cy = (int)(Hash.Hash2(n, turn, 0x3E63) * High);
            double size = Hash.Hash2(n, turn, 0x3E64);
            int most = 1 + (int)(5.99 * Math.Pow(size, 1.15));
            // (None where another square begins: half of it would be missing there.)
            if (Vast && (cx < (CoreX - TileX) * TS + 3 * most || cy < (CoreY - TileY) * TS + 3 * most + 5 || cx >= (CoreX - TileX + CoreWide) * TS - 3 * most || cy >= (CoreY - TileY + CoreHigh) * TS - 3 * most)) continue;
            if ((uint)cx >= (uint)Wide || (uint)cy >= (uint)High || far[cy * Wide + cx] < most + 5 || stone != null && stone[cy * Wide + cx] < most + 4) continue;
            if (u < Swells)
            {
                double k = Math.Min(1, u / (Swells * 0.74));
                // It trembles before it goes.
                bool tight = most > 2 && u > Swells * 0.88 && ((int)(t * 26) & 1) == 0;
                Dome(low, over, cx, cy, Math.Max(1, (int)Math.Round(most * (0.3 + 0.7 * k * (2 - k)))) + (tight ? 1 : 0));
                continue;
            }
            if (!burst[n])
            {
                burst[n] = true;
                if (most > 2) Surface?.Press(Left + cx, Top + cy, 0.12 * most, most * 0.8);
            }
            if (most > 2) Bursts(low, over, cx, cy, most, (u - Swells) / (1 - Swells), n + turn * 31);
        }
    }

    // A dome of it, so many pixels from its middle to its edge: along its upper left the light, along its lower right the shade, and one gleam.
    void Dome(Span<uint> low, Span<uint> over, int cx, int cy, int r)
    {
        int down = Math.Max(1, (int)Math.Round(r * 0.8));
        double a = r + 0.35, b = down + 0.35;
        Rgba lit = Palette.Between(look.Tints![0], look.Bright, 0.45), body = Palette.Between(look.Tints[0], look.Tints[1], 0.6), turnedOff = look.Tints[2], dark = Palette.Between(look.Tints[^1], look.Bank, 0.34);
        for (int y = -down; y <= down; y++)
            for (int x = -r; x <= r; x++)
            {
                double dx = x / a, dy = y / b, d = dx * dx + dy * dy, turned = 0.62 * dx + 0.78 * dy;
                if (d > 1 || !Shown(cx + x, cy + y, out int i)) continue;
                bool rim = d > 0.58;
                Solid(low, over, i, rim && turned < -0.22 ? lit : rim && turned > 0.34 ? dark : turned < 0.12 ? body : turnedOff);
            }
        if (r < 2) return;
        int gx = cx - (int)Math.Round(0.36 * r), gy = cy - (int)Math.Round(0.36 * down);
        if (Shown(gx, gy, out int g)) Solid(low, over, g, look.Bright);
        if (r > 3 && Shown(gx + 1, gy, out g)) Solid(low, over, g, look.Bright);
        if (r > 4 && Shown(gx, gy + 1, out g)) Solid(low, over, g, look.Bright);
    }

    // It has burst: for a moment one looks into it, what is left of its skin standing round that; then there is a broken ring, and drops of it go up and come down round about.
    void Bursts(Span<uint> low, Span<uint> over, int cx, int cy, int r, double v, int own)
    {
        int down = Math.Max(1, (int)Math.Round(r * 0.8)), out_ = v < 0.22 ? 0 : v < 0.48 ? 1 : 2;
        Rgba lit = Palette.Between(look.Tints![0], look.Bright, 0.6), dark = Palette.Between(look.Tints[^1], look.Bank, 0.26);
        if (v < 0.74)
        {
            double a = r + out_ + 0.35, b = down + out_ * 0.8 + 0.35;
            for (int y = -down - 2; y <= down + 2; y++)
                for (int x = -r - 2; x <= r + 2; x++)
                {
                    double dx = x / a, dy = y / b, d = dx * dx + dy * dy, inner = (a - 1) * (a - 1) / (a * a);
                    if (d > 1 || !Shown(cx + x, cy + y, out int i)) continue;
                    if (d < inner * 0.94)
                    {
                        if (out_ == 0) Solid(low, over, i, dark);
                        continue;
                    }
                    // (Which pieces of the ring are left: fewer as it goes out.)
                    double round = (Math.Atan2(dy, dx) / (2 * Math.PI) + 1) % 1;
                    if (Hash.Hash2((int)(round * 7), own, 0x3E66) > 0.16 + 0.34 * out_) Solid(low, over, i, out_ == 2 ? look.Tints[0] : lit);
                }
        }
        int drops = 2 + r / 2;
        for (int k = 0; k < drops; k++)
        {
            double a = 2 * Math.PI * (k + 0.7 * Hash.Hash2(k, own, 0x3E67)) / drops, goes = r * (0.6 + 1.5 * v * (0.7 + 0.6 * Hash.Hash2(k, own, 0x3E68))), high = (5 + 1.4 * r) * (0.6 + 0.7 * Hash.Hash2(k, own, 0x3E69)) * 4 * v * (1 - v);
            int x = cx + (int)Math.Round(goes * Math.Cos(a)), y = cy + (int)Math.Round(0.7 * goes * Math.Sin(a) - high);
            Rgba tone = v < 0.5 ? look.Bright : lit;
            if (Shown(x, y, out int i)) Solid(low, over, i, tone);
            if (r > 3 && v < 0.75 && Shown(x + 1, y, out int j)) Solid(low, over, j, tone);
            if (r > 4 && v < 0.5 && Shown(x, y + 1, out int m)) Solid(low, over, m, lit);
        }
    }

    // The line of heat round what stands in it, which laps a little; and a fainter one round that.
    void Heated(ref Vector4 c, float from, int x, int y, float t)
    {
        float lap = from - 0.4f + 0.5f * MathF.Sin((Left + x) / 2.7f + t * 2.3f) + 0.4f * MathF.Sin((Top + y) / 2.3f - t * 1.9f);
        if (lap < 1.3f) c = Wide4(look.Breaks!.Value);
        else if (lap < 3.2f && look.EdgeWithin is { } within) c = Vector4.Lerp(c, Wide4(within), 0.45f);
    }

    // True for a pixel of it that is being painted, and its place.
    bool Shown(int x, int y, out int i)
    {
        i = y * Wide + x;
        return x >= fromX && x < toX && y >= fromY && y < toY && water[i];
    }

    static void Solid(Span<uint> low, Span<uint> over, int i, Rgba tone) => (low[i], over[i]) = (tone.Packed, tone.Packed);
}
