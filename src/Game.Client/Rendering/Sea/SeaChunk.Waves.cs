// A sea chunk's wave map (decision 0167; SeaChunk.cs is the hub): what the waves meet on their way in. For every pixel of the chunk, how much of a wave still comes there past the rock that stands farther out, and how much later it comes for
// having gone round that; and how near before rock it lies, where a wave is seen to rise that is on its way to strike. Where nothing stands within reach there is no map at all, and the waves come as they do on any open shore.
//
// It is read from the tiles and is of the place alone. From each place one looks out toward the open sea over a fan of ways, since the waves of a real sea come from a spread of them: a way with rock in it brings nothing. So close behind a
// rock it is still, and the farther in from there the more of the sea is open again, till the wave is whole. And what comes round has the longer way: that much later it is there, so that a line of foam bends in behind a rock and closes.
//
// What a line of foam makes of it is OpenSea.Surf.cs's, and what a wave does where it strikes OpenSea.Strikes.cs's.

using Game.Art;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class SeaChunk
{
    /// <summary>True if anything a wave breaks on stands near enough for the chunk to have a wave map: the four below, and EdgeAt, hold nothing without one.</summary>
    public bool Meets { get; private set; }

    /// <summary>For every pixel: how much of a wave comes there (255: all of it), and how much later for the way round what stands before it, in quarters of a pixel of a wave's way.</summary>
    public byte[] Comers { get; private set; } = [];
    public byte[] Late { get; private set; } = [];

    /// <summary>
    /// And how near it lies before rock that a wave there is on its way to: 0 with none within Rises of it, 255 right before one. There a wave is seen to rise before it strikes, wherever a line of foam would be too faint yet to be seen
    /// (the owner, 27 December 2026: "it seems waves break on rocks despite there being no visible wave").
    /// </summary>
    public byte[] Ahead { get; private set; } = [];
    public const float Rises = 56;

    /// <summary>And how much farther out it lies than Shore says, in half pixels: Shore ends at Farthest, which is as far as the water's look goes by it, and rock stands farther out than that now and then.</summary>
    public byte[] Farther { get; private set; } = [];

    /// <summary>How far out from a place anything can stand and still keep a wave from it, in pixels: what is farther than half of that counts less and less.</summary>
    public const float Reach = 9 * TS;

    // What stands in the way is held in cells of four pixels; the map is worked out at points four pixels apart, the chunk's own edges among them, so that two chunks side by side say the same where they meet.
    const int Cell = 4, Cells = Side * TS / Cell, Apart = 4, Points = Px / Apart + 1;

    // How many rows of points a step works out; and how many steps the map takes.
    const int PointRows = 13, PointSteps = (Points + PointRows - 1) / PointRows, WaveSteps = 2 + PointSteps;

    // The fan: so many ways to either side of straight out, so many degrees apart, and how much of a sea comes by each: a bell twelve degrees broad.
    const int Aside = 8;
    const float FanStep = 4.5f, FanBroad = 12;
    static readonly (float Cos, float Sin, float Share)[] Fan = MakeFan();

    // How much later a wave comes round a rock than the longer way alone would have it: what comes round an edge lags, by the full equation of waves run beside this map (decision 0167).
    const float Lags = 1.7f;

    static (float, float, float)[] MakeFan()
    {
        var fan = new (float Cos, float Sin, float Share)[2 * Aside + 1];
        float sum = 0;
        for (int k = 0; k < fan.Length; k++)
        {
            float degrees = (k - Aside) * FanStep, turn = degrees * MathF.PI / 180;
            fan[k] = (MathF.Cos(turn), MathF.Sin(turn), MathF.Exp(-degrees * degrees / (2 * FanBroad * FanBroad)));
            sum += fan[k].Share;
        }
        for (int k = 0; k < fan.Length; k++) fan[k].Share /= sum;
        return fan;
    }

    // True for a tile a wave breaks on and does not go through: rock in the sea, as a wall or as a thing. (Boards on posts let it through below them.)
    static bool Breaking(Work w, int k) => w.Kind[k] >= 0 && (w.Rock[k] || w.Stone[k]);

    // Whether the chunk has a wave map: anything that breaks a wave stands in the sea near enough to keep one from it (Reach, and a little), or rock lies at the water's edge in it or beside it, which the waves strike too.
    static bool AnyMet(Work w)
    {
        const int near = 12;
        for (int ly = -near; ly < Size + near; ly++)
            for (int lx = -near; lx < Size + near; lx++)
            {
                int k = T(lx, ly);
                if (Breaking(w, k)) return true;
                if (w.Rock[k] && lx >= -2 && ly >= -2 && lx < Size + 2 && ly < Size + 2 && (w.Kind[k - 1] >= 0 || w.Kind[k + 1] >= 0 || w.Kind[k - Side] >= 0 || w.Kind[k + Side] >= 0)) return true;
            }
        return false;
    }

    // A step of the map: first what stands in the way, and how much of a wave comes to each of those; then so many rows of points, with the pixels between them; and last what all that says of the rocks' own edges.
    void Waves(Work w, int stage)
    {
        if (stage == 0)
        {
            Stand(w);
            Fronts(w);
        }
        else if (stage <= PointSteps)
        {
            int from = (stage - 1) * PointRows, to = Math.Min(from + PointRows, Points);
            for (int j = from; j < to; j++)
                for (int i = 0; i < Points; i++) Point(w, i, j);
            for (int j = Math.Max(from - 1, 0); j < to - 1; j++) Fill(w, j);
        }
        else Weigh(w);
    }

    // What stands in the sea, by cell, and how far every other cell lies from it.
    void Stand(Work w)
    {
        float[] far = w.Clear;
        Array.Fill(far, 999f);
        const int per = TS / Cell;
        for (int ty = 0; ty < Side; ty++)
            for (int tx = 0; tx < Side; tx++)
            {
                int k = ty * Side + tx;
                if (!Breaking(w, k)) continue;
                if (w.Rock[k])
                {
                    for (int y = 0; y < per; y++) Array.Fill(far, 0f, (ty * per + y) * Cells + tx * per, per);
                    continue;
                }
                // A rock that is a thing: each cell that its foot covers most of.
                (Waterline line, int across, _) = w.Lines.At(w.Things[k], Cx * Size + tx - Margin, Cy * Size + ty - Margin);
                int footX = tx * TS + TS / 2 + across, footY = (ty + 1) * TS;
                for (int cy = Engine.Num.FloorDiv(footY + line.Top, Cell); cy <= Engine.Num.FloorDiv(footY + line.Top + line.High - 1, Cell); cy++)
                    for (int cx = Engine.Num.FloorDiv(footX + line.Left, Cell); cx <= Engine.Num.FloorDiv(footX + line.Left + line.Wide - 1, Cell); cx++)
                    {
                        if (cx < 0 || cy < 0 || cx >= Cells || cy >= Cells) continue;
                        int covered = 0;
                        for (int y = 0; y < Cell; y++)
                            for (int x = 0; x < Cell; x++)
                                if (line.Covers(cx * Cell + x - footX, cy * Cell + y - footY)) covered++;
                        if (covered * 2 >= Cell * Cell - 2) far[cy * Cells + cx] = 0;
                    }
            }
        const float straight = Cell, corner = Cell * 1.4f;
        for (int y = 0; y < Cells; y++)
            for (int x = 0; x < Cells; x++)
            {
                int i = y * Cells + x;
                float d = far[i];
                if (d <= 0) continue;
                if (x > 0) d = MathF.Min(d, far[i - 1] + straight);
                if (y > 0)
                {
                    d = MathF.Min(d, far[i - Cells] + straight);
                    if (x > 0) d = MathF.Min(d, far[i - Cells - 1] + corner);
                    if (x < Cells - 1) d = MathF.Min(d, far[i - Cells + 1] + corner);
                }
                far[i] = d;
            }
        for (int y = Cells - 1; y >= 0; y--)
            for (int x = Cells - 1; x >= 0; x--)
            {
                int i = y * Cells + x;
                float d = far[i];
                if (d <= 0) continue;
                if (x < Cells - 1) d = MathF.Min(d, far[i + 1] + straight);
                if (y < Cells - 1)
                {
                    d = MathF.Min(d, far[i + Cells] + straight);
                    if (x < Cells - 1) d = MathF.Min(d, far[i + Cells + 1] + corner);
                    if (x > 0) d = MathF.Min(d, far[i + Cells - 1] + corner);
                }
                far[i] = d;
            }
    }

    // How far a place lies from what stands in the sea, in pixels; the place in the pixels of the tiles that are read, from their corner.
    static float ClearAt(float[] far, float x, float y) => far[Math.Clamp((int)(y * (1f / Cell)), 0, Cells - 1) * Cells + Math.Clamp((int)(x * (1f / Cell)), 0, Cells - 1)];

    // How far one may go from a place in a way before something stands there, in pixels: as far as is asked if nothing does. From inside what stands one goes out of it first.
    static float Free(float[] far, float x, float y, float dx, float dy, float reach = Reach)
    {
        float r = 0;
        bool within = ClearAt(far, x, y) <= 0;
        while (r < reach)
        {
            float d = ClearAt(far, x + dx * r, y + dy * r);
            if (d <= 0)
            {
                if (!within) return r;
                r += Cell;
                continue;
            }
            within = false;
            r += MathF.Max(d * 0.9f - 1, 1.5f);
        }
        return reach;
    }

    // The same in a way so many degrees aside from one.
    static float Aslant(Work w, float x, float y, float vx, float vy, float degrees, float reach = Reach)
    {
        float turn = degrees * MathF.PI / 180, cos = MathF.Cos(turn), sin = MathF.Sin(turn);
        return Free(w.Clear, x, y, vx * cos - vy * sin, vy * cos + vx * sin, reach);
    }

    // How near a place lies before rock, as the wave goes: straight in from there, and less and less to either side, so that the crest that rises there has ends that taper.
    static float Nearing(Work w, float x, float y, float vx, float vy)
    {
        float near = 0;
        for (int k = -2; k <= 2; k++) near += (k == 0 ? 0.32f : k is -1 or 1 ? 0.22f : 0.12f) * (1 - Aslant(w, x, y, -vx, -vy, 9 * k, Rises) / Rises);
        return near;
    }

    // Which way the open sea lies at a place of the chunk, in its own pixels: between the corners of its tiles.
    (float X, float Y) Way(float x, float y)
    {
        float u = Math.Clamp(x / TS, 0, Size), v = Math.Clamp(y / TS, 0, Size);
        int i = Math.Min((int)u, Size - 1), j = Math.Min((int)v, Size - 1), k = j * (Size + 1) + i;
        (u, v) = (u - i, v - j);
        float wx = (WayX[k] * (1 - u) + WayX[k + 1] * u) * (1 - v) + (WayX[k + Size + 1] * (1 - u) + WayX[k + Size + 2] * u) * v, wy = (WayY[k] * (1 - u) + WayY[k + 1] * u) * (1 - v) + (WayY[k + Size + 1] * (1 - u) + WayY[k + Size + 2] * u) * v;
        float length = MathF.Sqrt(wx * wx + wy * wy);
        return length < 1 ? (0, 1) : (wx / length, wy / length);
    }

    // How much of a wave comes to a place, from 0 to 1: the share of the fan that is open from there, as a height. `gone` is given how far one may go by each of its ways.
    static float Opened(Work w, float x, float y, float vx, float vy, Span<float> gone)
    {
        float open = 0;
        for (int k = 0; k < gone.Length; k++)
        {
            (float cos, float sin, float share) = Fan[k];
            gone[k] = Free(w.Clear, x, y, vx * cos - vy * sin, vy * cos + vx * sin);
            open += share * (gone[k] >= Reach ? 1 : Smooth(0.5f * Reach, Reach, gone[k]));
        }
        return MathF.Sqrt(Math.Min(open, 1));
    }

    // For each tile of rock in the chunk or near it: how much of a wave comes to it past what stands farther out.
    void Fronts(Work w)
    {
        Span<float> gone = stackalloc float[2 * Aside + 1];
        for (int ly = -3; ly < Size + 3; ly++)
            for (int lx = -3; lx < Size + 3; lx++)
            {
                int k = T(lx, ly);
                w.Front[k] = 1;
                if (!Breaking(w, k)) continue;
                // From the middle of its foot.
                float x = lx * TS + TS / 2, y = ly * TS + TS / 2;
                if (!w.Rock[k])
                {
                    (Waterline line, int across, _) = w.Lines.At(w.Things[k], Cx * Size + lx, Cy * Size + ly);
                    (x, y) = (x + across + line.Left + line.Wide / 2f, (ly + 1) * TS + line.Top + line.High / 2f);
                }
                (float vx, float vy) = Way(x, y);
                w.Front[k] = Opened(w, x + Margin * TS, y + Margin * TS, vx, vy, gone);
            }
    }

    // A point of the map.
    void Point(Work w, int i, int j)
    {
        int at = j * Points + i;
        float x = i * Apart + Margin * TS, y = j * Apart + Margin * TS, near = ClearAt(w.Clear, x, y);
        (w.ComersAt[at], w.LateAt[at], w.AheadAt[at], w.FartherAt[at]) = (1, 0, 0, Beyond(w, i * Apart, j * Apart));
        // (With nothing near enough to stand in any of the ways there is nothing to look for.)
        if (near >= Reach) return;
        (float vx, float vy) = Way(i * Apart, j * Apart);
        bool inside = near <= 0;
        if (inside)
        {
            // Inside what stands: whole on its seaward half, where the wave comes up to it. On the other nothing comes, and what comes round is as late as right behind it.
            float before = 0, behind = 0;
            while (before < 40 && ClearAt(w.Clear, x + vx * before, y + vy * before) <= 0) before += Cell;
            while (behind < 40 && ClearAt(w.Clear, x - vx * behind, y - vy * behind) <= 0) behind += Cell;
            if (before <= behind)
            {
                w.AheadAt[at] = 1;
                return;
            }
            (x, y) = (x - vx * behind, y - vy * behind);
        }
        else if (near < Rises) w.AheadAt[at] = Nearing(w, x, y, vx, vy);
        Span<float> gone = stackalloc float[2 * Aside + 1];
        w.ComersAt[at] = Opened(w, x, y, vx, vy, gone);
        if (inside) w.ComersAt[at] = 0;
        float straight = gone[Aside];
        if (straight >= Reach) return;
        // Straight out something stands: round which side of it is the way shorter, and how much longer is it than straight in?
        float least = 999;
        for (int side = -1; side <= 1; side += 2)
        {
            int k = 1;
            while (k <= Aside && gone[Aside + side * k] < Reach) k++;
            float shut = (k - 1) * FanStep, clear = k * FanStep, edge = gone[Aside + side * (k - 1)];
            // (Close behind a rock all of the fan is shut: farther aside, then, as far as straight along it.)
            for (bool open = k <= Aside; !open && clear < 90; )
            {
                (shut, clear) = (MathF.Max(clear - FanStep, shut), MathF.Min(clear + 3 * FanStep, 90));
                float r = Aslant(w, x, y, vx, vy, side * clear);
                if (r >= Reach) open = true;
                else (shut, edge) = (clear, r);
            }
            for (int halved = 0; halved < 3; halved++)
            {
                float middle = (shut + clear) / 2, r = Aslant(w, x, y, vx, vy, side * middle);
                if (r >= Reach) clear = middle;
                else (shut, edge) = (middle, r);
            }
            least = MathF.Min(least, edge * (1 - MathF.Cos((shut + clear) / 2 * MathF.PI / 180)));
        }
        w.LateAt[at] = MathF.Min(least, 30) * Lags * (1 - Smooth(0.5f * Reach, Reach, straight));
    }

    // How much farther out a place of the chunk lies than as far as the water's look goes by it, in pixels: between the middles of the tiles.
    static float Beyond(Work w, float x, float y)
    {
        float u = x / TS - 0.5f, v = y / TS - 0.5f;
        int i = (int)MathF.Floor(u), j = (int)MathF.Floor(v);
        (u, v) = (u - i, v - j);
        float Off(int lx, int ly) => MathF.Max(w.Real[C(lx, ly)] - Farthest, 0);
        return (Off(i, j) * (1 - u) + Off(i + 1, j) * u) * (1 - v) + (Off(i, j + 1) * (1 - u) + Off(i + 1, j + 1) * u) * v;
    }

    // The rows of pixels between a row of points and the next.
    void Fill(Work w, int j)
    {
        for (int y = 0; y < Apart; y++)
        {
            float v = (y + 0.5f) / Apart;
            int row = (j * Apart + y) * Px, a = j * Points, b = a + Points;
            for (int i = 0; i < Points - 1; i++, a++, b++)
            {
                float w0 = w.ComersAt[a] + (w.ComersAt[b] - w.ComersAt[a]) * v, w1 = w.ComersAt[a + 1] + (w.ComersAt[b + 1] - w.ComersAt[a + 1]) * v, l0 = w.LateAt[a] + (w.LateAt[b] - w.LateAt[a]) * v, l1 = w.LateAt[a + 1] + (w.LateAt[b + 1] - w.LateAt[a + 1]) * v;
                float f0 = w.FartherAt[a] + (w.FartherAt[b] - w.FartherAt[a]) * v, f1 = w.FartherAt[a + 1] + (w.FartherAt[b + 1] - w.FartherAt[a + 1]) * v;
                float n0 = w.AheadAt[a] + (w.AheadAt[b] - w.AheadAt[a]) * v, n1 = w.AheadAt[a + 1] + (w.AheadAt[b + 1] - w.AheadAt[a + 1]) * v;
                for (int x = 0; x < Apart; x++)
                {
                    float u = (x + 0.5f) / Apart;
                    Comers[row + i * Apart + x] = (byte)(255 * (w0 + (w1 - w0) * u) + 0.5f);
                    Late[row + i * Apart + x] = (byte)Math.Min(4 * (l0 + (l1 - l0) * u) + 0.5f, 255);
                    Ahead[row + i * Apart + x] = (byte)(255 * (n0 + (n1 - n0) * u) + 0.5f);
                    Farther[row + i * Apart + x] = (byte)(2 * (f0 + (f1 - f0) * u) + 0.5f);
                }
            }
        }
    }
}
