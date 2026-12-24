// The sand in the room of the sun (decision 0126; the look is tools/mockups/keepers.py's): a real heap. A cell to two art pixels, and each gives to a lower one beside it whatever stands steeper than sand can. When the lid is struck off
// the grate what comes to it is gone, and the funnel goes out over the floor until the floor is bare. It is lit by how it slopes, with long waves where it lies still and grains running where it runs.
//
// The client's alone, and only looks: nobody's feet are slowed by it. Made once for a house that comes near; a step of it makes nothing new.

using Engine;
using Engine.Graphics;
using Game.Worlds;

namespace Game.Rendering;

public sealed class SandHeap
{
    const int TS = World.TS;

    /// <summary>The part of the house it lies on, in tiles from the middle of the hall's flower; and the grate, in art pixels from that part's corner.</summary>
    public const int West = 9, North = -4, TilesWide = 11, TilesHigh = 9;
    const double GrateX = (14 - West + 0.5) * TS, GrateY = (0 - North + 0.5) * TS;

    /// <summary>For how long it runs, and how many times a second it is moved on.</summary>
    public const double RunsFor = 6.5, Rate = 24;

    const int Wide = TilesWide * TS, High = TilesHigh * TS, CellsWide = Wide / 2, CellsHigh = High / 2;

    static readonly Rgba[] Sand = [.. new[] { "#6b4a3a", "#8c6248", "#b58557", "#d5ab6d", "#e9c88b", "#f7e1b0" }.Select(Rgba.Hex)];

    readonly bool[] inside = new bool[CellsWide * CellsHigh];
    readonly float[] grain = new float[CellsWide * CellsHigh], near = new float[CellsWide * CellsHigh], give = new float[CellsWide * CellsHigh];
    float[] depth = new float[CellsWide * CellsHigh];
    readonly float[] before = new float[CellsWide * CellsHigh], moved = new float[CellsWide * CellsHigh];
    readonly byte[] wave = new byte[Wide * High];

    /// <summary>Its picture, laid on the ground.</summary>
    public PixelCanvas Picture { get; } = new(Wide, High);

    /// <summary>True once it has all run away, or had when the house was come to.</summary>
    public bool Gone { get; private set; }

    int stepped;

    public SandHeap(World world, int homeX, int homeY, bool gone)
    {
        Gone = gone;
        if (gone) return;
        for (int y = 0; y < CellsHigh; y++)
            for (int x = 0; x < CellsWide; x++)
            {
                int i = y * CellsWide + x, tx = homeX + West + x * 2 / TS, ty = homeY + North + y * 2 / TS;
                inside[i] = !world.IsWall(tx, ty) && tx >= homeX + 9 && ty >= homeY - 4 && ty <= homeY + 4;
                // Deepest in the corner where the wall came down.
                double px = x * 2 + 1, py = y * 2 + 1, a = px / TS - 9.5, b = (py / TS - 6.5) * 1.05, c = px / TS - 9, d = py / TS - 2.5;
                double far = Math.Min(Math.Sqrt(a * a + b * b), Math.Sqrt(c * c + d * d) + 0.8), n = Field(px, py, 26, 5) * 2.6 + Field(px, py, 9, 6) * 0.9;
                depth[i] = inside[i] ? (float)Math.Clamp((8.9 - far + n - 1.8) * 5, 0, 15) : 0;
                grain[i] = (float)(1 + 0.35 * (Field(px, py, 14, 77) - 0.5) * 2);
                near[i] = (float)(Math.Sqrt((px - GrateX) * (px - GrateX) + (py - GrateY) * (py - GrateY)) / 2);
            }
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++)
            {
                double w = Math.Sin((x * 0.35 + y * 0.9 + 9 * Field(x, y, 30, 8)) * 0.62);
                wave[y * Wide + x] = (byte)(w > 0.5 ? 2 : w < -0.5 ? 0 : 1);
            }
        Paint(0);
    }

    /// <summary>Moves it on to so long after the lid came off, in seconds. Before that it lies still.</summary>
    public void Run(double since)
    {
        if (Gone || since <= 0) return;
        int until = (int)(Math.Min(since, RunsFor) * Rate);
        if (until <= stepped) return;
        // Where it has not been watched it is not made up for, more than a little: it runs from where it was.
        if (until - stepped > 4) stepped = until - 4;
        while (stepped < until) Step(++stepped);
        Paint(since);
        if (since >= RunsFor) Gone = true;
    }

    void Step(int f)
    {
        depth.CopyTo(before, 0);
        double u = Math.Clamp(f / (Rate * 5.0), 0, 1), went = -6 + 62 * u * u * (3 - 2 * u);
        for (int i = 0; i < depth.Length; i++) depth[i] = Math.Min(depth[i], (float)(0.60 * grain[i] * Math.Max(0, near[i] - 6 - went)));
        // It shakes itself flatter as it goes.
        float lie = 0.62f * (float)Math.Clamp(1.15 - f / (Rate * 5.0), 0.015, 1);
        for (int pass = 0; pass < 40; pass++)
        {
            Array.Clear(give);
            for (int y = 1; y < CellsHigh - 1; y++)
                for (int x = 1; x < CellsWide - 1; x++)
                {
                    int i = y * CellsWide + x;
                    if (!inside[i]) continue;
                    if (near[i] < 3.6f) { depth[i] = 0; continue; }
                    float h = depth[i];
                    if (h <= 0) continue;
                    float steep = lie * grain[i];
                    Give(i, i - 1, h, steep);
                    Give(i, i + 1, h, steep);
                    Give(i, i - CellsWide, h, steep);
                    Give(i, i + CellsWide, h, steep);
                }
            for (int i = 0; i < depth.Length; i++) depth[i] += give[i];
        }
        for (int i = 0; i < depth.Length; i++) moved[i] = Math.Abs(depth[i] - before[i]);
    }

    void Give(int from, int to, float h, float steep)
    {
        if (!inside[to]) return;
        float more = (h - depth[to] - steep) * 0.22f;
        if (more <= 0) return;
        give[from] -= more;
        give[to] += more;
    }

    // Between the cells' middles.
    float At(float[] of, int x, int y)
    {
        int cx = x >> 1, cy = y >> 1, sx = (x & 1) == 0 ? -1 : 1, sy = (y & 1) == 0 ? -1 : 1;
        float Of(int i, int j) => of[Math.Clamp(j, 0, CellsHigh - 1) * CellsWide + Math.Clamp(i, 0, CellsWide - 1)];
        return 0.5625f * Of(cx, cy) + 0.1875f * (Of(cx + sx, cy) + Of(cx, cy + sy)) + 0.0625f * Of(cx + sx, cy + sy);
    }

    void Paint(double since)
    {
        Span<uint> pixels = Picture.Edit();
        pixels.Clear();
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int cell = (y >> 1) * CellsWide + (x >> 1);
                if (!inside[cell]) continue;
                float h = At(depth, x, y);
                // Thin sand lets the floor through, a grain at a time.
                if (h < 0.5f || (h < 1.5f && Hash.Hash2(x, y, 0x5A0B) > h - 0.4)) continue;
                float gx = (At(depth, x + 2, y) - At(depth, x - 2, y)) * 0.25f, gy = (At(depth, x, y + 2) - At(depth, x, y - 2)) * 0.25f, run = At(moved, x, y);
                double tone = 2.9 + Math.Clamp((gx * 0.6 + gy * 0.8) * 4.6, -2.2, 2), chance = Hash.Hash2(x, y, 0x5A09);
                if (run < 0.02f) tone += 0.7 * (wave[y * Wide + x] - 1);
                else
                {
                    double dx = x - GrateX, dy = y - GrateY, r = Math.Sqrt(dx * dx + dy * dy);
                    if (Hash.Hash2((int)Math.Floor(Math.Atan2(dy, dx) * 34) + 200, (int)Math.Floor((r + since * 70) / 5), 0x5A07) > 0.80) tone += 1.2;
                }
                tone += chance > 0.96 ? 0.8 : chance < 0.04 ? -0.8 : 0;
                if (At(depth, x, y + 1) < 0.5f) tone = 1;
                else if (At(depth, x, y - 1) < 0.5f) tone = Math.Max(tone, 4);
                pixels[y * Wide + x] = Sand[Math.Clamp((int)Math.Round(tone), 0, 5)].Packed;
            }
    }

    static double Field(double x, double y, double cell, int salt)
    {
        (x, y) = (x / cell, y / cell);
        int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
        double u = x - ix, v = y - iy;
        (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
        double a = Hash.Hash2(ix, iy, 0x5B00 + salt), b = Hash.Hash2(ix + 1, iy, 0x5B00 + salt), c = Hash.Hash2(ix, iy + 1, 0x5B00 + salt), e = Hash.Hash2(ix + 1, iy + 1, 0x5B00 + salt);
        return (a + (b - a) * u) * (1 - v) + (c + (e - c) * u) * v;
    }
}
