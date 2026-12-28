// One source's light in fine: how much of it comes to each point of the floor, four points to a tile each way, and from where (decision 0190). The hub is LightStamp.cs.
//
// A flame has a breadth. So a point sees all of it, or a part of it past the corner of a rock, or none: a shadow's edge is sharp where the rock is near and soft farther off. It is looked at from five places in the flame, its middle and Broad pixels to each side. From each, once, how far one sees every way to the first
// thing that stops light (Rays ways, told apart by how much of the way is across and how much down, which is as good as an angle and needs no sine); a point is seen from there if it is not farther off than that.
//
// What was found is then made softer, every point the mean of those near it that no wall parts it from (Soften): light in a cave has no hard edge (the owner, 28 December 2026: "light should have a little bit of a softer effect").
//
// Light that comes to a point has a way: toward the flame, along the ground. Right under the flame it comes from above, and has none; so the way counts the more, the farther off the point is (Overhead).

using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class LightStamp
{
    /// <summary>How many points there are to a tile, each way, and how many art pixels lie between two.</summary>
    public const int Fine = 4, FineStep = World.TS / Fine;

    /// <summary>For every point of the stamp's square, Size times Fine each way, row by row: the share of the light that comes to it, and that share times the way it comes from, east and south. A wall's have none.</summary>
    public float[] Near { get; private set; } = [];
    public float[] East { get; private set; } = [];
    public float[] South { get; private set; } = [];

    // How broad a flame is to each side of its middle, in art pixels; and how far off from it, in art pixels, half of its light comes along the ground.
    const float Broad = 5, Overhead = 14;

    // A point is seen if it lies no farther past what stops the light than Slack pixels; and one on the floor of a shut door, which is what stops it, no farther than that tile is across.
    const float Slack = 0.7f, DoorSlack = 23;

    // The ways one looks in, once round: of a source that reaches less far every second or fourth of them.
    const int Rays = 1024;
    static readonly float[] rayX = new float[Rays], rayY = new float[Rays];

    static LightStamp()
    {
        for (int k = 0; k < Rays; k++)
        {
            (float x, float y) = Way((k + 0.5f) * 4 / Rays);
            float length = MathF.Sqrt(x * x + y * y);
            (rayX[k], rayY[k]) = (x / length, y / length);
        }
    }

    // A way by its number, from 0 to 4 once round: a point of the square that stands on its corner. And the number of a way.
    static (float X, float Y) Way(float q) => q < 1 ? (1 - q, q) : q < 2 ? (1 - q, 2 - q) : q < 3 ? (q - 3, 2 - q) : (q - 3, q - 4);

    static float NumberOf(float x, float y)
    {
        float p = y / (Math.Abs(x) + Math.Abs(y));
        return x >= 0 ? y >= 0 ? p : 4 + p : 2 - p;
    }

    float[] sees = [];

    // `x`, `y`: the source within the stamp's square, and its reach, all in art pixels.
    void MakeFine(double x, double y, double reach, bool soft)
    {
        const int ts = World.TS;
        int wide = Size * Fine, many = wide * wide, every = reach <= 2 * ts ? 4 : reach <= 4 * ts ? 2 : 1, rays = Rays / every;
        if (Near.Length < many) (Near, East, South) = (new float[many], new float[many], new float[many]);
        if (sees.Length < 5 * Rays) sees = new float[5 * Rays];
        // The places in it that it is looked at from: its middle, and those to each side that do not lie in a wall.
        ReadOnlySpan<(float X, float Y)> places = [(0, 0), (Broad, 0), (-Broad, 0), (0, Broad), (0, -Broad)];
        Span<(float X, float Y)> eyes = stackalloc (float, float)[5];
        int from = 0;
        foreach ((float dx, float dy) in soft ? places[..1] : places)
        {
            float ex = (float)x + dx, ey = (float)y + dy;
            int tx = (int)MathF.Floor(ex / ts), ty = (int)MathF.Floor(ey / ts);
            if (from > 0 && ((uint)tx >= (uint)Size || (uint)ty >= (uint)Size || stops[ty * Size + tx])) continue;
            eyes[from] = (ex, ey);
            See(ex, ey, (float)reach, every, sees.AsSpan(from * Rays, rays));
            from++;
        }
        for (int j = 0; j < wide; j++)
        {
            float py = (j + 0.5f) * FineStep, dy = (float)y - py;
            for (int i = 0; i < wide; i++)
            {
                int at = j * wide + i, tile = j / Fine * Size + i / Fine;
                float px = (i + 0.5f) * FineStep, dx = (float)x - px, d = MathF.Sqrt(dx * dx + dy * dy);
                if (d >= reach || walls[tile])
                {
                    (Near[at], East[at], South[at]) = (0, 0, 0);
                    continue;
                }
                int seen = 0;
                float slack = stops[tile] ? DoorSlack : Slack;
                for (int k = 0; k < from; k++)
                {
                    float ax = px - eyes[k].X, ay = py - eyes[k].Y, off = MathF.Sqrt(ax * ax + ay * ay);
                    if (off < 1 || off <= sees[k * Rays + Math.Min(rays - 1, (int)(NumberOf(ax, ay) * (rays / 4)))] + slack) seen++;
                }
                float near = seen == 0 ? 0 : (float)LightKind.Curve(d / reach) * seen / from, along = d < 0.01f ? 0 : near / (d + Overhead);
                (Near[at], East[at], South[at]) = (near, along * dx, along * dy);
            }
        }
        foreach (float[] row in (ReadOnlySpan<float[]>)[Near, East, South]) Soften(row, wide);
    }

    // How many points to each side of one its mean is taken over; twice along the rows and twice down them, which is as soft as a round brush.
    const int Softly = 2;

    float[] sums = [], line = [];

    void Soften(float[] of, int wide)
    {
        if (sums.Length < wide + 1) (sums, line) = (new float[wide + 1], new float[wide]);
        for (int turn = 0; turn < 2; turn++)
        {
            for (int j = 0; j < wide; j++) Along(of, j * wide, 1, wide, j / Fine * Size, 1);
            for (int i = 0; i < wide; i++) Along(of, i, wide, wide, i / Fine, Size);
        }
    }

    // One row or column of points: from `first`, `step` apart; and its tiles, likewise. A wall parts it, and so does the floor of a shut door from what is before and behind it.
    void Along(float[] of, int first, int step, int many, int tile, int nextTile)
    {
        int Kind(int k) => tile + k / Fine * nextTile is var t && walls[t] ? 0 : stops[t] ? 2 : 1;
        for (int from = 0; from < many;)
        {
            int kind = Kind(from), to = from + Fine;
            while (to < many && Kind(to) == kind) to += Fine;
            if (kind != 0)
            {
                sums[from] = 0;
                for (int k = from; k < to; k++)
                {
                    line[k] = of[first + k * step];
                    sums[k + 1] = sums[k] + line[k];
                }
                if (sums[to] != 0)
                    for (int k = from; k < to; k++)
                    {
                        int a = Math.Max(from, k - Softly), b = Math.Min(to, k + Softly + 1);
                        of[first + k * step] = (sums[b] - sums[a]) / (b - a);
                    }
            }
            from = to;
        }
    }

    // How far one sees from a place, every way, to the first tile that stops light. The place's own tile does not count: a light set in a wall still shines.
    void See(float x, float y, float reach, int every, Span<float> far)
    {
        const int ts = World.TS;
        int tx0 = (int)MathF.Floor(x / ts), ty0 = (int)MathF.Floor(y / ts);
        for (int k = 0; k < far.Length; k++)
        {
            float dx = rayX[k * every + every / 2], dy = rayY[k * every + every / 2];
            int tx = tx0, ty = ty0, stepX = dx > 0 ? 1 : -1, stepY = dy > 0 ? 1 : -1;
            float overX = MathF.Abs(1 / dx), overY = MathF.Abs(1 / dy); // (no way is quite straight: rays run between the numbers)
            float atX = (dx > 0 ? (tx + 1) * ts - x : x - tx * ts) * overX, atY = (dy > 0 ? (ty + 1) * ts - y : y - ty * ts) * overY, d;
            while (true)
            {
                if (atX < atY) (d, atX, tx) = (atX, atX + ts * overX, tx + stepX);
                else (d, atY, ty) = (atY, atY + ts * overY, ty + stepY);
                if (d >= reach || (uint)tx >= (uint)Size || (uint)ty >= (uint)Size)
                {
                    d = float.MaxValue;
                    break;
                }
                if (stops[ty * Size + tx]) break;
            }
            far[k] = d;
        }
    }
}
