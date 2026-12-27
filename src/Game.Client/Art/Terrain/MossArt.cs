// Moss (milestone 19, decision 0121; the owner's choice of tools/mockups/overgrowth.py): small round cushions, each a low dome lit on its upper left, that begin in the
// joints between slabs, swell round them, and at last lie over all of a floor so that its joints can only be guessed. It is worked out from the place and from how much
// grows there, so a tile of it can be painted by itself and meets its neighbours; and it is painted again whenever how much changes, so it is quick to paint.
//
// Over a floor how much grows is a number to a tile (Game.Content's Moss), run together between the tiles' middles; MossCover (Rendering) keeps the pictures. On a wall
// that is built it lies on the top and hangs down the face (Grown), painted once with the wall.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static class MossArt
{
    const int TS = Look.TS;

    /// <summary>How many tiles past the one being painted its amounts are read: a cushion that shows in a tile may have its middle past the next one's edge.</summary>
    public const int Reads = 2;

    /// <summary>The tiles whose amounts a picture is painted from: a square of so many, the tile itself in the middle.</summary>
    public const int Window = 2 * Reads + 1;

    // A tile and a pixel round it, so that every pixel knows whether the ones beside it are moss.
    const int Wide = TS + 2;

    static readonly uint[] tones = [.. Palette.Moss.Select(c => c.Packed)];

    // The thin shade moss throws on what it grows on: along its foot, and along its side away from the light.
    static readonly uint under = new Rgba(0, 0, 0).WithAlpha(87).Packed, beside = new Rgba(0, 0, 0).WithAlpha(46).Packed;

    interface IAmount
    {
        /// <summary>How much grows at a pixel of the world, from 0 to a little over 1. Under a fifth there is none.</summary>
        float At(float x, float y);
    }

    // Over a floor: the amounts of the tiles round it, run together, a little more along the joints, in lumps.
    readonly ref struct OnFloor(ReadOnlySpan<float> tiles, int tx, int ty) : IAmount
    {
        readonly ReadOnlySpan<float> tiles = tiles;
        readonly int x0 = (tx - Reads) * TS, y0 = (ty - Reads) * TS;

        public float At(float x, float y)
        {
            float u = Math.Clamp((x - x0 + 0.5f) / TS - 0.5f, 0, Window - 1.001f), v = Math.Clamp((y - y0 + 0.5f) / TS - 0.5f, 0, Window - 1.001f);
            int i = (int)u, j = (int)v;
            float a = u - i, b = v - j;
            float much = (tiles[j * Window + i] * (1 - a) + tiles[j * Window + i + 1] * a) * (1 - b) + (tiles[(j + 1) * Window + i] * (1 - a) + tiles[(j + 1) * Window + i + 1] * a) * b;
            if (much <= 0.01f) return 0;
            float joint = Math.Clamp(1 - Math.Min(ToJoint(x), ToJoint(y)) / 3.5f, 0, 1);
            return much * 1.1f - 0.30f + joint * 0.26f * Math.Min(1, much * 6) + ((float)Noise.VNoise(x / 13, y / 13, 0x3055) - 0.5f) * 0.75f * Math.Min(1, much * 2.4f);
        }

        // How far a pixel is from the nearest joint between two tiles.
        static float ToJoint(float x)
        {
            float d = x + 1 - MathF.Floor((x + 1) / TS) * TS;
            return Math.Min(d, TS - d);
        }
    }

    // In a patch in the ground itself (decision 0174): the same with no joints to run along.
    readonly ref struct OnGround(ReadOnlySpan<float> tiles, int tx, int ty) : IAmount
    {
        readonly ReadOnlySpan<float> tiles = tiles;
        readonly int x0 = (tx - Reads) * TS, y0 = (ty - Reads) * TS;

        public float At(float x, float y)
        {
            float u = Math.Clamp((x - x0 + 0.5f) / TS - 0.5f, 0, Window - 1.001f), v = Math.Clamp((y - y0 + 0.5f) / TS - 0.5f, 0, Window - 1.001f);
            int i = (int)u, j = (int)v;
            float a = u - i, b = v - j;
            float much = 1.12f * ((tiles[j * Window + i] * (1 - a) + tiles[j * Window + i + 1] * a) * (1 - b) + (tiles[(j + 1) * Window + i] * (1 - a) + tiles[(j + 1) * Window + i + 1] * a) * b) - 0.26f;
            return Math.Clamp(much + ((float)Noise.VNoise(x / 13, y / 13, 0x3056) - 0.5f) * 0.75f * Math.Clamp(much * 2.4f, 0, 1), 0, 0.94f);
        }
    }

    // On the top of a wall: in lumps some tiles across, so that long stretches of wall are bare.
    readonly struct OnTop : IAmount
    {
        public float At(float x, float y) => (float)Noise.VNoise(x / 26, y / 26, 0x3061) * 1.25f - 0.32f;
    }

    // Everywhere alike.
    readonly struct Even(float much) : IAmount
    {
        public float At(float x, float y) => much;
    }

    /// <summary>
    /// Paints the moss of one tile of floor into a picture a tile wide: `amounts` is how much grows on it and on the tiles round it, from 0 to 1, row by row, Window by
    /// Window. Where there is no moss the picture is empty, but for the shade it throws. It gives back whether there is any.
    /// </summary>
    public static bool Paint(Span<uint> into, int tx, int ty, ReadOnlySpan<float> amounts)
    {
        Span<float> tone = stackalloc float[Wide * Wide];
        Span<bool> on = stackalloc bool[Wide * Wide];
        Cushions(new OnFloor(amounts, tx, ty), tx * TS - 1, ty * TS - 1, Wide, Wide, tone, on, 0x30A0, 5f, snap: true, 0);
        bool any = false;
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
            {
                int at = (y + 1) * Wide + x + 1;
                bool grown = on[at];
                into[y * TS + x] = grown ? tones[(int)MathF.Round(tone[at])] : on[at - Wide] ? under : on[at - 1] ? beside : 0;
                any |= grown || on[at - Wide] || on[at - 1];
            }
        return any;
    }

    static readonly uint[] softTones = [.. Palette.SoftMoss.Select(c => c.Packed)];
    static readonly uint underSoft = new Rgba(0, 0, 0).WithAlpha(61).Packed, besideSoft = new Rgba(0, 0, 0).WithAlpha(31).Packed;

    /// <summary>
    /// The same in a patch in the ground itself: softer (the owner, 27 December 2026: "Maybe soften the moss on Loam New a tiny bit - as that is a little heavy"), in greens nearer the loam's own, its lights and shades drawn together. `amounts` as for Paint.
    /// </summary>
    public static bool PaintOnGround(Span<uint> into, int tx, int ty, ReadOnlySpan<float> amounts)
    {
        const float mean = 3.2f; // of a cushion's tones
        Span<float> tone = stackalloc float[Wide * Wide];
        Span<bool> on = stackalloc bool[Wide * Wide];
        int x0 = tx * TS - 1, y0 = ty * TS - 1;
        Cushions(new OnGround(amounts, tx, ty), x0, y0, Wide, Wide, tone, on, 0x30D0, 5f, snap: false, 0);
        bool any = false;
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
            {
                int at = (y + 1) * Wide + x + 1;
                bool grown = on[at];
                float t = grown ? 3 + 0.92f * (tone[at] - mean) + 1.8f * ((float)Noise.VNoise((x0 + 1 + x) / 26.0, (y0 + 1 + y) / 26.0, 0x30D8) - 0.5f) : 0;
                into[y * TS + x] = grown ? softTones[Math.Clamp((int)MathF.Round(t), 0, softTones.Length - 1)] : on[at - Wide] ? underSoft : on[at - 1] ? besideSoft : 0;
                any |= grown || on[at - Wide] || on[at - 1];
            }
        return any;
    }

    // Moss over a stretch of places from (x0, y0): which of them it covers, and the tone of each. `snap` for moss that runs along the joints of slabs.
    static void Cushions<T>(T amount, int x0, int y0, int wide, int high, Span<float> tone, Span<bool> on, int salt, float cell, bool snap, float dark) where T : struct, IAmount, allows ref struct
    {
        Span<float> top = stackalloc float[wide * high];
        top.Fill(-1);
        tone.Clear();
        on.Clear();
        int i0 = (int)MathF.Floor(x0 / cell) - 2, i1 = (int)MathF.Floor((x0 + wide) / cell) + 2, j0 = (int)MathF.Floor(y0 / cell) - 2, j1 = (int)MathF.Floor((y0 + high) / cell) + 2;
        for (int j = j0; j <= j1; j++)
        {
            for (int i = i0; i <= i1; i++)
            {
                uint h = Hash.Bits(i, j, salt), g = Hash.Bits(i, j, salt + 1);
                float cx = (i + Share(h, 0)) * cell, cy = (j + Share(h, 8)) * cell;
                if (snap)
                {
                    float q = MathF.Round((cx + 1) / TS) * TS - 1;
                    if (MathF.Abs(cx - q) < 3.2f) cx = q + (Share(h, 16) - 0.5f) * 2;
                    q = MathF.Round((cy + 1) / TS) * TS - 1;
                    if (MathF.Abs(cy - q) < 3.2f) cy = q + (Share(h, 24) - 0.5f) * 2;
                }
                if (cx < x0 - 7 || cy < y0 - 7 || cx > x0 + wide + 7 || cy > y0 + high + 7) continue;
                float much = amount.At(cx, cy);
                if (much < 0.20f) continue;
                float size = Share(g, 0), lift = Share(g, 8) * 1.4f;
                float r = 1.2f + 3.4f * Math.Clamp((much - 0.20f) / 0.6f, 0, 1) + (size - 0.45f) * (1 + 1.6f * Math.Clamp(much, 0, 1));
                if (r <= 0) continue;
                int left = Math.Max(0, (int)MathF.Ceiling(cx - r) - x0), right = Math.Min(wide - 1, (int)MathF.Floor(cx + r) - x0);
                int upper = Math.Max(0, (int)MathF.Ceiling(cy - r) - y0), lower = Math.Min(high - 1, (int)MathF.Floor(cy + r) - y0);
                for (int y = upper; y <= lower; y++)
                {
                    for (int x = left; x <= right; x++)
                    {
                        float dx = x0 + x - cx, dy = (y0 + y - cy) * 1.12f, d2 = dx * dx + dy * dy;
                        if (d2 >= r * r) continue;
                        int at = y * wide + x;
                        on[at] = true;
                        float z = MathF.Sqrt(r * r - d2) + lift;
                        if (z <= top[at]) continue;
                        top[at] = z;
                        float nx = dx / r, ny = dy / r, nz = MathF.Sqrt(1 - d2 / (r * r));
                        tone[at] = 3.0f + 2.2f * (-0.55f * nx - 0.62f * ny + 0.56f * nz - 0.42f) + (size - 0.5f) * 0.8f;
                    }
                }
            }
        }
        for (int y = 0; y < high; y++)
        {
            for (int x = 0; x < wide; x++)
            {
                int at = y * wide + x, wx = x0 + x, wy = y0 + y;
                bool joint = snap && (((wx + 1) & (TS - 1)) == 0 || ((wy + 1) & (TS - 1)) == 0);
                if (!on[at] && !joint) continue;
                float much = amount.At(wx, wy);
                uint h = Hash.Bits(wx, wy, salt + 2);
                if (!on[at])
                {
                    if (much <= 0.27f) continue; // between two cushions the joint itself is green
                    on[at] = true;
                    tone[at] = 1.7f + (Share(h, 0) > 0.6f ? 1 : 0);
                }
                // A carpet is calm: where much grows the domes sink into it, and only the swell of the whole and a few tips are left.
                float calm = Math.Clamp((much - 0.62f) / 0.35f, 0, 0.72f), t = tone[at];
                if (calm > 0) t = t * (1 - calm) + calm * (3.35f + ((float)Noise.VNoise(wx / 11.0, wy / 11.0, salt + 3) - 0.5f) * 1.7f);
                float speck = Share(h, 8);
                tone[at] = t + (speck > 0.93f ? 1.1f : speck < 0.07f ? -0.8f : 0) + ((float)Noise.VNoise(wx / 23.0, wy / 23.0, salt + 4) - 0.5f) * 1.3f - dark;
            }
        }
        // Its outline: dark along its foot, light along its top and its lit side.
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                int at = y * wide + x;
                if (!on[at]) continue;
                bool foot = y < high - 1 && !on[at + wide];
                tone[at] = Math.Clamp(tone[at] - (foot ? 1.4f : 0) + (y > 0 && !on[at - wide] ? 0.7f : 0) + (x > 0 && !foot && !on[at - 1] ? 0.3f : 0), 0, 6);
            }
    }

    static float Share(uint h, int shift) => (h >> shift & 255) / 256f;

    /// <summary>
    /// Moss on one tile of a wall that is built, over what is painted of it already: cushions on its top, and where they reach its edge tongues of it down its face.
    /// `cell` begins at the top's first pixel, `rows` of it are top, and a face a tile high is under it if it is faced.
    /// </summary>
    public static void OnWall(Span<uint> cell, int stride, int tx, int ty, int rows, bool faced)
    {
        const int high = TS;
        Span<float> tone = stackalloc float[Wide * (high + 2)];
        Span<bool> on = stackalloc bool[Wide * (high + 2)];
        int x0 = tx * TS - 1, y0 = ty * TS - Look.TopRise - 1;
        Cushions(new OnTop(), x0, y0, Wide, rows + 2, tone, on, 0x30B0, 5f, snap: false, 0);
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < TS; x++)
            {
                int at = (y + 1) * Wide + x + 1;
                if (on[at]) cell[y * stride + x] = tones[(int)MathF.Round(tone[at])];
                else if (on[at - Wide] || on[at - 1]) cell[y * stride + x] = Darker(cell[y * stride + x], on[at - Wide] ? 168 : 210);
            }
        if (!faced) return;
        Span<int> hang = stackalloc int[Wide];
        for (int x = 0; x < Wide; x++)
        {
            bool lip = on[rows * Wide + x] || on[(rows - 1) * Wide + x];
            hang[x] = lip ? (int)MathF.Round(2.5f + 8.5f * Math.Clamp((float)Noise.VNoise((x0 + x) / 4.2, ty * 3.7, 0x3071) * 1.5f - 0.35f, 0, 1)) : 0;
        }
        Span<float> down = stackalloc float[Wide * TS];
        Span<bool> over = stackalloc bool[Wide * TS];
        Cushions(new Even(0.62f), x0, ty * TS, Wide, TS, down, over, 0x30C0, 4.2f, snap: false, 0.35f);
        for (int v = 0; v < TS; v++)
            for (int x = 0; x < TS; x++)
            {
                ref uint pixel = ref cell[(rows + v) * stride + x];
                int long_ = hang[x + 1], at = v * Wide + x + 1;
                if (v < long_)
                {
                    float t = (over[at] ? down[at] : 2.2f) - 1.3f * Math.Min(1, v / 9f);
                    pixel = tones[Math.Clamp((int)MathF.Round(v == long_ - 1 ? 1 : t), 0, 6)];
                }
                else if (long_ > 0 && v < long_ + 2 || v < hang[x]) pixel = Darker(pixel, v < long_ + 2 && long_ > 0 ? 159 : 205);
            }
    }

    static uint Darker(uint c, int by) => (c & 0xFF000000) | ((c & 0xFF) * (uint)by >> 8) | ((c >> 8 & 0xFF) * (uint)by >> 8) << 8 | ((c >> 16 & 0xFF) * (uint)by >> 8) << 16;
}
