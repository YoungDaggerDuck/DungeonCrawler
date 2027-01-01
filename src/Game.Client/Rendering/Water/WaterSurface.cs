// The surface of a sheet of water in the world (decisions 0125 and 0128): a sheet of deep water (Art/DeepWater.cs), what goes into it at a moment to come and what moves through it, and how it leans at every pixel, with the chop that is
// always on it. A Starwell's water has one (Starwell/StarPool.cs) and so has every pool and spring (OpenWater.cs); they say what lies under it and what colour its light is.
//
// It is the client's alone, and a frame of it makes nothing new.

using System.Numerics;
using Game.Art;

namespace Game.Rendering;

public sealed class WaterSurface
{
    const int Cell = DeepWater.Cell;

    // Something that goes in at a moment to come.
    struct Touch
    {
        public double At;
        public float X, Y, How, Wide;
    }

    readonly Touch[] waits = new Touch[128];
    int nextWait;
    readonly DeepWater sheet;
    double steppedTo = double.NaN;
    readonly int left, top, wide, high;
    readonly bool[] water;
    readonly WaterScratch room;
    readonly int rowsLong;

    /// <summary>How far each pixel leans to the light: wave and chop together, and the wave alone.</summary>
    public float[] Leans => room.Leans;
    public float[] Broads => room.Broads;

    /// <summary>How far aside what lies under a pixel is seen, in whole pixels.</summary>
    public sbyte[] Aside => room.Aside;
    public sbyte[] Along => room.Along;

    /// <summary>A surface over a rectangle of the world's art pixels, and which of them are water; and the room it works in, if it shares that with others: what it has worked out is then there only until the next of them does.</summary>
    public WaterSurface(int left, int top, int wide, int high, bool[] water, WaterScratch? shared = null)
    {
        (this.left, this.top, this.wide, this.high, this.water) = (left, top, wide, high, water);
        sheet = new DeepWater(wide, high, (x, y) => water[y * Cell * wide + x * Cell] && water[(y * Cell + 1) * wide + x * Cell + 1]);
        rowsLong = wide * (high / Cell + 8);
        room = shared ?? new WaterScratch();
        room.Fit(wide * high, rowsLong);
    }

    /// <summary>For a brook: how fast its small waves are carried south, in pixels a second.</summary>
    public float Flows { get; init; }

    /// <summary>How many times as long its small waves are, across (LivingLook.Long).</summary>
    public int Long { get; init; } = 1;

    /// <summary>Goes up each time it has moved, and so is to be painted again.</summary>
    public int Moment { get; private set; }

    /// <summary>Pushes the water down at a place in the world's art pixels (up, below 0), softly: how deep, and over how many of them.</summary>
    public void Press(double x, double y, double how, double broad) => sheet.Press(x - left, y - top, how, broad);

    /// <summary>Something goes in at a moment of the game's clock.</summary>
    public void Drop(double at, double x, double y, double how, double broad)
    {
        waits[nextWait] = new Touch { At = at, X = (float)x, Y = (float)y, How = (float)how, Wide = (float)broad };
        nextWait = (nextWait + 1) % waits.Length;
    }

    /// <summary>Something moves through it, from one place to another: water is pushed up before it and falls in behind, which is all a wake is made of. How deep it lies in the water, and how broad it is.</summary>
    public void Plough(double fromX, double fromY, double toX, double toY, double how, double broad)
    {
        double dx = toX - fromX, dy = toY - fromY, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 0.01) return;
        (dx, dy) = (dx / far * broad * 0.8, dy / far * broad * 0.8);
        Press(toX + dx, toY + dy, -how * far, broad);
        Press(toX - dx, toY - dy, how * far, broad);
    }

    /// <summary>Moves it on to a moment of the game's clock. True if it moved, and is to be painted again.</summary>
    public bool Step(double clock)
    {
        if (double.IsNaN(steppedTo) || clock - steppedTo is > 1 or < 0) steppedTo = clock - 1 / DeepWater.Rate;
        bool moved = false;
        while (clock - steppedTo >= 1 / DeepWater.Rate - 1e-6)
        {
            steppedTo += 1 / DeepWater.Rate;
            for (int k = 0; k < waits.Length; k++)
                if (waits[k].How != 0 && waits[k].At <= steppedTo)
                {
                    Press(waits[k].X, waits[k].Y, waits[k].How, waits[k].Wide);
                    waits[k].How = 0;
                }
            sheet.Run();
            moved = true;
        }
        if (moved) Moment++;
        return moved;
    }

    /// <summary>Works out how it leans over a part of it, in its own pixels; near a lamp (its place in them, and how strong) it is seen by the lamp's light, else by the light from the north.</summary>
    public void Shape(int ax, int ay, int bx, int by, float t, float lampX, float lampY, float lamp)
    {
        Heights(ax, ay, bx, by);
        Slopes(ax, ay, bx, by, t, lampX, lampY, lamp);
    }

    // The height at every pixel, from the cells' own, with no corner in it (Catmull and Rom's weights: a pixel lies a quarter of a cell from its own cell's middle).
    void Heights(int ax, int ay, int bx, int by)
    {
        const float a0 = -0.0234375f, a1 = 0.8671875f, a2 = 0.2265625f, a3 = -0.0703125f;
        const int Round = DeepWater.Round;
        float[] now = sheet.Heights, rows = room.Rows, height = room.Height;
        int w = sheet.CellsWide, cellsHigh = sheet.CellsHigh, y0 = ay / Cell - 2, y1 = by / Cell + 2, x0 = ax / Cell - 1, x1 = bx / Cell + 1;
        for (int y = Math.Max(-Round + 2, y0); y <= Math.Min(cellsHigh - Round - 3, y1); y++)
        {
            int row = (y + Round) * w + Round, to = (y + 3) * wide;
            if (to < 0 || to + wide > rowsLong) continue;
            for (int x = Math.Max(0, x0); x <= Math.Min(wide / Cell - 1, x1); x++)
            {
                float m = now[row + x - 1], h = now[row + x], p = now[row + x + 1];
                rows[to + 2 * x] = a0 * now[row + x - 2] + a2 * m + a1 * h + a3 * p;
                rows[to + 2 * x + 1] = a3 * m + a1 * h + a2 * p + a0 * now[row + x + 2];
            }
        }
        for (int y = ay - 1; y <= by; y++)
        {
            int c = y / Cell + 3, side = (y & 1) == 0 ? -1 : 1;
            for (int x = ax - 1; x <= bx; x++)
                height[y * wide + x] = a0 * rows[(c + 2 * side) * wide + x] + a2 * rows[(c + side) * wide + x] + a1 * rows[c * wide + x] + a3 * rows[(c - side) * wide + x];
        }
    }

    // How steep the chop is by itself: enough for a faint stroke here and there. A wave under it lifts it.
    const float Choppy = 0.031f;

    void Slopes(int ax, int ay, int bx, int by, float t, float lampX, float lampY, float lamp)
    {
        // Two sheets of the chop, each on its own way.
        int ox1 = (int)MathF.Floor(t * 5.1f), oy1 = (int)MathF.Floor(t * (2.3f - Flows)), ox2 = (int)MathF.Floor(-t * 3.7f), oy2 = (int)MathF.Floor(t * (3.1f - Flows * 0.75f));
        const int mask = DeepWater.Sheet - 1;
        float[] height = room.Height, Leans = room.Leans, Broads = room.Broads;
        sbyte[] Aside = room.Aside, Along = room.Along;
        for (int y = ay; y < by; y++)
            for (int x = ax; x < bx; x++)
            {
                int i = y * wide + x;
                if (!water[i]) { Leans[i] = -1; continue; }
                float gx = (height[i + 1] - height[i - 1]) * 0.5f, gy = (height[i + wide] - height[i - wide]) * 0.5f, steep = MathF.Abs(gx) + MathF.Abs(gy);
                // The chop rides on the wave: it is carried along by it, and stands steeper on a slope. However steep the wave, it gives no slab of light by itself: past a slope the chop must lean with it.
                int cx = (left + x) / Long + (int)(gx * 40), cy = top + y + (int)(gy * 40);
                Vector2 one = DeepWater.Chop[((cy + oy1) & mask) * DeepWater.Sheet + ((cx + ox1) & mask)], other = DeepWater.Chop[((cy + oy2) & mask) * DeepWater.Sheet + ((ox2 - cx) & mask)];
                var small = new Vector2(one.X - other.X, one.Y + other.Y); // the second sheet is laid the other way about, so the strokes of the two cross
                float ride = Choppy * (1 + Math.Min(2, steep * 8)), held = 1 / (1 + steep * 5);
                // How far the slope leans to the light: to the north, where the cave's roof is lightest; and near a lamp to the lamp.
                float dx = -0.10f, dy = -0.99f;
                if (lamp > 0)
                {
                    float ux = lampX - x, uy = (lampY - y) * 1.25f, d = ux * ux + uy * uy;
                    if (d < 90 * 90)
                    {
                        float far = MathF.Sqrt(d) + 0.5f, k = Math.Min(1, 2 * (1 - far / 90)) * lamp;
                        (dx, dy) = (dx + (ux / far - dx) * k, dy + (uy / far - dy) * k);
                    }
                }
                float broad = (gx * dx + gy * dy) * held;
                Broads[i] = broad;
                Leans[i] = broad + (small.X * dx + small.Y * dy) * ride;
                Aside[i] = (sbyte)MathF.Round(Math.Clamp(gx * 34 + small.X * 0.38f, -6, 6));
                Along[i] = (sbyte)MathF.Round(Math.Clamp(gy * 34 + small.Y * 0.30f, -5, 5));
            }
    }
}
