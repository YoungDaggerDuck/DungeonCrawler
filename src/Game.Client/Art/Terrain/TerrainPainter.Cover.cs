// What grows on rock or lies on it: moss, ash, turf (decision 0190; CoverLook.cs says what each is like). The walls' hub is TerrainPainter.Walls.cs. The lab it was drawn in is tools/mockups/relief (kinds.c, `cover`).
//
// It is laid on a front after that is carved and before it is coloured (TerrainPainter.Carving.cs), a column of pixels at a time: along every line of it that looks up, the brim first and then each ledge, lie cushions, which are told by
// their place along the world, so they run on from one wall into the next. A cushion covers the rock and what is seen of the wall's top behind it, and the rock just under it lies in its shade. On the top it lies in patches of its own.
//
// And where grass grows before a wall, some of its blades stand up over the wall's foot, whatever rock that is: so rock stands in a meadow and not on it.

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // How many lines a column can have, how far over its line a cushion can stand and how far under it hang.
    const int CoverLines = 5, CoverUp = 4, CoverDown = 12;

    // How steeply a place looks up that something can lie on.
    const float LooksUp = -0.9f;

    // Value noise, from 0 to 1.
    static float Value(float x, float y, int salt) => 0.5f + 0.5f * Waver(x, y, salt);

    static void Cover(CoverLook k, int tx, int ty, in Carving c)
    {
        int first = tx * TS - CarveSide;
        Span<int> lines = stackalloc int[CoverLines];
        for (int u = 0; u < CarveWide; u++)
        {
            int x = first + u, many = 0;
            bool was = false;
            for (int v = -CarveOver; v < FrontHigh - 1 && many < CoverLines; v++)
            {
                int at = (v + CarveOver) * CarveWide + u;
                if (c.Part[at] == NoPart)
                {
                    was = false;
                    continue;
                }
                bool up = c.South[at] < LooksUp;
                if (many == 0) (lines[many++], up) = (v, true);
                else if (up && !was && v > lines[0] + 3) lines[many++] = v;
                was = up;
            }
            for (int q = 0; q < many; q++)
            {
                (float share, float shorter) = q == 0 ? (k.Brim, 1f) : (k.Ledges, k.FromLedge);
                if (share <= 0) continue;
                for (int v = Math.Max(lines[q] - CoverUp, -CarveOver); v < Math.Min(lines[q] + CoverDown, CarveHigh - CarveOver); v++)
                {
                    int at = (v + CarveOver) * CarveWide + u;
                    byte part = c.Part[at];
                    if (part >= SunkPart && part != CoverPart || part == NoPart && (q > 0 || v > lines[0])) continue;
                    if (Cushion(k, ty * 8 + q, x, v - lines[q] + 0.5f, share, shorter, out float east, out float south, out float tone, out bool shade))
                        c.Set(at, CoverPart, Math.Max(c.Out[at], 2) + 1.2f, east, south, tone);
                    else if (k.Icicles > 0 && q == 0 && Spike(k, ty * 8 + q, x, v - lines[q] + 0.5f, out east, out south, out tone))
                        c.Set(at, CoverPart, Math.Max(c.Out[at], 2) + 1.2f, east, south, tone);
                    else if (shade && part is BlockPart or StuckPart) c.Mark[at] = Shady;
                }
            }
        }
    }

    // Ice that hangs from the brim: spikes three pixels broad that end in one, each from where the cushion over it ends; light on the side the light is on.
    static bool Spike(CoverLook k, int line, int x, float down, out float east, out float south, out float tone)
    {
        (east, south, tone) = (0, 0, 0);
        for (int mid = x - 1; mid <= x + 1; mid++)
        {
            if (Of(mid, line, 3311) >= k.Icicles / 3 || Of(mid - 1, line, 3311) < k.Icicles / 3 || Of(mid - 2, line, 3311) < k.Icicles / 3) continue;
            float ends = 0;
            for (float q = 0.5f; q < CoverDown - 2; q++)
                if (Cushion(k, line, mid, q, k.Brim, 1, out _, out _, out _, out _)) ends = q + 0.5f;
            float length = Of(mid, line, 3312, k.Spikes), into = (down - ends) / length, wide = into < 0.45f ? 1.5f : 0.5f;
            if (into is < 0 or >= 1 || Math.Abs(x - mid) >= wide) continue;
            (east, south, tone) = (x < mid ? -0.9f : x > mid ? 0.9f : -0.1f, into < 0.45f ? -0.1f : -0.5f, 0.4f);
            return true;
        }
        return false;
    }

    // What of a cushion is at a place `down` under its line, and which way that faces. If none is: whether the place lies right under one.
    static bool Cushion(CoverLook k, int line, int x, float down, float share, float shorter, out float east, out float south, out float tone, out bool shade)
    {
        (east, south, tone, shade) = (0, 0, 0, false);
        float px = x + 0.5f, best = 0, across = 0, low = 0, over = 0;
        int which = 0, j0 = (int)MathF.Floor(px / k.Pitch);
        for (int j = j0 - 1; j <= j0 + 1; j++)
        {
            float middle = (j + 0.5f + Of(j, line, 3302, -0.30f, 0.30f)) * k.Pitch;
            if (Value(middle / k.Patch, line * 3.1f, 3301) > share) continue;
            float u = (px - middle) / Of(j, line, 3303, k.Broad);
            if (MathF.Abs(u) >= 1) continue;
            float round = MathF.Sqrt(1 - u * u);
            if (round <= best) continue;
            float hangs = Of(j, line, 3304);
            hangs = (k.Hangs.From + (k.Hangs.To - k.Hangs.From) * hangs * hangs) * shorter;
            (best, across, which, low, over) = (round, u, j, hangs * (0.40f + 0.60f * round), -k.Over * round);
        }
        if (best <= 0) return false;
        if (k.Teeth > 0) low += k.Teeth * (Of(x, line, 3305) - 0.35f) * (Of(x, line, 3306) < 0.75f ? 1 : 1.7f);
        if (down < over) return false;
        if (down > low)
        {
            shade = down < low + (k.Teeth > 0 ? 2 : 1);
            return false;
        }
        // Round: where it turns back over the edge a little darker, then its light side, then down into its own shade.
        float deep = low - over, t = (down - over) / (deep + 0.01f);
        east = 0.95f * across;
        south = deep < 2.6f ? t < 0.6f ? -1 : 0 : down - over < 0.8f && deep > 4.5f ? -0.45f : t < 0.22f ? -1.05f : -1.15f + 2 * (t - 0.22f);
        if (deep >= 2.6f && low - down < 1) south = 0.95f;
        tone = Of(which, line, 3307);
        if (k.Teeth > 0)
        {
            // Grass: light where it bends over the edge, and from there each blade goes its own way down into the shade.
            south = t < 0.20f ? -1.05f : -0.85f + 1.75f * (t - 0.20f) / 0.80f;
            tone = 0.5f * tone + 1.7f * Of(x, line, 3308) - 0.6f;
        }
        return true;
    }

    // Whether the top of a wall has some at a place, and what that looks like: cushions side by side, each light on the side that looks up and to the left, dark where it dips to the next.
    static bool Patch(CoverLook k, int wx, int wy, bool front, float into, float ex, out uint colour, out uint form)
    {
        const float wide = 5.5f, high = 3.6f;
        (colour, form) = (0, 0);
        if (Value(wx / (k.Patch * 0.55f), wy / (k.Patch * 0.55f), 3331) > k.Brim * 0.98f) return false;
        float x = wx + 0.5f, y = wy + 0.5f, best = 9, east = 0, south = 0, tone = 0;
        int i0 = (int)MathF.Floor(x / wide), j0 = (int)MathF.Floor(y / high);
        for (int j = j0 - 1; j <= j0 + 1; j++)
            for (int i = i0 - 1; i <= i0 + 1; i++)
            {
                float u = (x - (i + 0.5f + 0.5f * (j & 1) + Of(i, j, 3340, -0.28f, 0.28f)) * wide) / wide * 1.5f, v = (y - (j + 0.5f + Of(i, j, 3341, -0.25f, 0.25f)) * high) / high * 1.5f, d = u * u + v * v;
                if (d < best) (best, east, south, tone) = (d, 0.9f * u, v - 0.1f, Of(i, j, 3342));
            }
        float n = MathF.Sqrt(east * east + south * south + 1), light = (0.35f - 0.42f * east - 0.55f * south) / n;
        // The tips of its blades, over the side of the wall: dark where they hang away from the light.
        if (k.Teeth > 0 && into < 1.6f && !front) light += ex > 0.6f ? -0.85f : ex < -0.6f ? 0.35f : 0;
        colour = Pack(k.Tones[Math.Clamp((int)MathF.Floor(1.75f + 1.5f * light + k.Vary * (tone - 0.5f)), 0, k.Tones.Length - 1)]);
        form = Relief.Drawn(0.5f * east / n, 0.5f * south / n, 1, 1, front, steps: true);
        return true;
    }

    // The blades of the grass before a wall that stand up over its foot.
    static void Skirt(Rgba[] tones, int tx, int ty, in Carving c, Span<uint> cell, Span<uint> form, int stride)
    {
        const float share = 0.75f;
        for (int lx = 0; lx < TS; lx++)
        {
            int x = tx * TS + lx, foot = CarveHigh - CarveOver - 1;
            while (foot > 4 && c.Part[(foot + CarveOver) * CarveWide + lx + CarveSide] == NoPart) foot--;
            if (foot <= 4 || Of(x, ty, 3351) > share * (0.55f + 0.9f * Value(x / 5.0f, ty * 1.3f, 3352))) continue;
            int high = 1 + (int)(3.2f * Of(x, ty, 3353) * Of(x, ty, 3354) + 0.55f), own = Of(x, ty, 3355) < 0.5f ? 1 : 2;
            for (int v = foot - high + 1; v <= foot; v++)
            {
                int at = (v + BandHigh) * stride + lx;
                (cell[at], form[at]) = (Pack(tones[v == foot - high + 1 ? own + 1 : own]), Relief.FlatFront);
            }
        }
    }
}
