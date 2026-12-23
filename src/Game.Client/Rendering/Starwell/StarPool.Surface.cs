// The surface of a Starwell's water (StarPool.cs is the hub): a height for every two art pixels, moved on thirty times a second as deep water moves. The owner, 23 December 2026: "Work on actual ripple physics and like not just circles.
// See core keeper".
//
// Deep water is not a drum's skin. On a skin every wave runs at one speed, so a touch gives one ring. On water a long wave runs faster than a short one (its speed goes as the root of its length), so a touch falls apart into a train of
// rings, broad ones ahead and fine ones behind; and whatever moves over it leaves a wake: a fan of short waves to either side and long ones across it, whatever its speed. All of that comes out of one rule, and nothing here
// draws a ring or a wake.
//
// The rule: the surface is pulled back to level by its slope as a depth without end pulls it, which is the root of minus the Laplacian. As a sum over the cells round each cell it is one kernel, thirteen by thirteen, worked out once
// (Tessendorf's way, "Interactive Water Surfaces"). Off the water the height is kept at 0, so a wave that comes to the shore is thrown back.

using System.Numerics;
using System.Runtime.InteropServices;
using Engine;

namespace Game.Rendering;

public sealed partial class StarPool
{
    /// <summary>How many times a second it is moved on, and painted.</summary>
    public const double Rate = 30;

    const int Cell = 2;

    // How strongly water is pulled level, in cells a second a second: low, so that all of it is slow (a wave twelve pixels long runs two tiles a second, and what it carries half that). How much of a wave is left after a second, and how
    // much sooner the shortest die.
    const float Pull = 330, Kept = 0.62f, Thick = 0.05f;

    const int Round = 6, Across = 2 * Round + 1;

    static readonly float[] kernel = MakeKernel();

    // Something that goes in at a moment to come.
    struct Touch
    {
        public double At;
        public float X, Y, How, Wide;
    }

    readonly Touch[] waits = new Touch[128];
    int nextWait;

    int cellsWide, cellsHigh;
    float[] now = [], before = [], next = [], keeps = [], pulled = [];

    double steppedTo = double.NaN;

    /// <summary>Goes up each time it has moved, and so is to be painted again.</summary>
    public int Moment { get; private set; }

    // The kernel of the root of minus the Laplacian on whole cells: for each distance, the sum over waves of every length of how strongly each is pulled, the shortest let go softly.
    static float[] MakeKernel()
    {
        var k = new float[Across * Across];
        const double step = 0.002, soft = 0.2;
        for (int y = -Round; y <= Round; y++)
            for (int x = -Round; x <= Round; x++)
            {
                double r = Math.Sqrt(x * x + y * y), sum = 0;
                for (double q = step; q < 10; q += step) sum += q * q * Math.Exp(-soft * q * q) * Bessel0(q * r);
                k[(y + Round) * Across + x + Round] = (float)(sum * step / (2 * Math.PI));
            }
        // Level water stays level: what is left over after the edge of the kernel is taken from its middle.
        float over = k.Sum();
        k[Round * Across + Round] -= over;
        return k;
    }

    // The Bessel function of the first kind, of order 0, near enough (Abramowitz and Stegun, 9.4.1 and 9.4.3).
    static double Bessel0(double x)
    {
        x = Math.Abs(x);
        if (x <= 3)
        {
            double t = x / 3 * (x / 3);
            return 1 + t * (-2.2499997 + t * (1.2656208 + t * (-0.3163866 + t * (0.0444479 + t * (-0.0039444 + t * 0.0002100)))));
        }
        double u = 3 / x, f = 0.79788456 + u * (-0.00000077 + u * (-0.00552740 + u * (-0.00009512 + u * (0.00137237 + u * (-0.00072805 + u * 0.00013558))))),
            a = x - 0.78539816 + u * (-0.04166397 + u * (-0.00003954 + u * (0.00262573 + u * (-0.00054125 + u * (-0.00029333 + u * 0.00013558)))));
        return f * Math.Cos(a) / Math.Sqrt(x);
    }

    // The cells of the surface, once all of its water is known. There is room round them for the kernel, so that no cell need ask where the edge is.
    void MakeSurface()
    {
        (cellsWide, cellsHigh) = (Wide / Cell + 2 * Round, High / Cell + 2 * Round);
        int all = cellsWide * cellsHigh;
        (now, before, next, keeps, pulled) = (new float[all], new float[all], new float[all], new float[all], new float[all]);
        for (int y = 0; y < High / Cell; y++)
            for (int x = 0; x < Wide / Cell; x++)
                if (water[y * Cell * Wide + x * Cell] && water[(y * Cell + 1) * Wide + x * Cell + 1]) keeps[(y + Round) * cellsWide + x + Round] = 1;
    }

    /// <summary>Pushes the water down at a place (up, below 0), softly: how deep, and over how many art pixels. What goes down there comes up round it, so there is as much water after as before.</summary>
    public void Press(double x, double y, double how, double wide)
    {
        float i = (float)(x - Left) / Cell + Round, j = (float)(y - Top) / Cell + Round, r = Math.Max(1.1f, (float)wide / Cell);
        int a = (int)i, b = (int)j, reach = (int)(3 * r + 1);
        for (int v = Math.Max(1, b - reach); v <= Math.Min(cellsHigh - 2, b + reach); v++)
            for (int u = Math.Max(1, a - reach); u <= Math.Min(cellsWide - 2, a + reach); u++)
            {
                if (keeps[v * cellsWide + u] == 0) continue;
                float dx = u + 0.5f - i, dy = (v + 0.5f - j) * 1.2f, d = (dx * dx + dy * dy) / (r * r);
                now[v * cellsWide + u] -= (float)how * (1 - d) * MathF.Exp(-d);
            }
    }

    /// <summary>Something goes in at a moment of the game's clock.</summary>
    public void Drop(double at, double x, double y, double how, double wide)
    {
        waits[nextWait] = new Touch { At = at, X = (float)x, Y = (float)y, How = (float)how, Wide = (float)wide };
        nextWait = (nextWait + 1) % waits.Length;
    }

    /// <summary>Something moves through it, from one place to another: water is pushed up before it and falls in behind, which is all a wake is made of. How deep it lies in the water, and how broad it is.</summary>
    public void Plough(double fromX, double fromY, double toX, double toY, double how, double wide)
    {
        double dx = toX - fromX, dy = toY - fromY, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 0.01) return;
        (dx, dy) = (dx / far * wide * 0.8, dy / far * wide * 0.8);
        Press(toX + dx, toY + dy, -how * far, wide);
        Press(toX - dx, toY - dy, how * far, wide);
    }

    /// <summary>Moves it on to a moment of the game's clock. True if it moved, and is to be painted again.</summary>
    public bool Step(double clock)
    {
        if (double.IsNaN(steppedTo) || clock - steppedTo is > 1 or < 0) steppedTo = clock - 1 / Rate;
        bool moved = false;
        while (clock - steppedTo >= 1 / Rate - 1e-6)
        {
            steppedTo += 1 / Rate;
            for (int k = 0; k < waits.Length; k++)
                if (waits[k].How != 0 && waits[k].At <= steppedTo)
                {
                    Press(waits[k].X, waits[k].Y, waits[k].How, waits[k].Wide);
                    waits[k].How = 0;
                }
            Run();
            moved = true;
        }
        if (moved) Moment++;
        return moved;
    }

    void Run()
    {
        const float dt = (float)(1 / Rate);
        int w = cellsWide;
        ReadOnlySpan<float> k = kernel;
        for (int y = Round; y < cellsHigh - Round; y++)
        {
            Span<float> sum = pulled.AsSpan(y * w + Round, w - 2 * Round);
            sum.Clear();
            for (int j = -Round; j <= Round; j++)
                for (int i = -Round; i <= Round; i++)
                {
                    float by = k[(j + Round) * Across + i + Round];
                    ReadOnlySpan<float> from = now.AsSpan((y + j) * w + Round + i, sum.Length);
                    Span<Vector<float>> to = MemoryMarshal.Cast<float, Vector<float>>(sum);
                    ReadOnlySpan<Vector<float>> of = MemoryMarshal.Cast<float, Vector<float>>(from);
                    var each = new Vector<float>(by);
                    for (int n = 0; n < to.Length; n++) to[n] += of[n] * each;
                    for (int n = to.Length * Vector<float>.Count; n < sum.Length; n++) sum[n] += from[n] * by;
                }
        }
        float last = MathF.Pow(Kept, dt), pull = Pull * dt * dt;
        for (int y = Round; y < cellsHigh - Round; y++)
            for (int i = y * w + Round; i < y * w + w - Round; i++)
            {
                if (keeps[i] == 0) continue;
                float h = now[i], speed = h - before[i];
                // The shortest waves die soonest: a cell's speed is drawn a little toward that of those beside it.
                float beside = 0.25f * (now[i - 1] - before[i - 1] + now[i + 1] - before[i + 1] + now[i - w] - before[i - w] + now[i + w] - before[i + w]);
                next[i] = h + (speed + (beside - speed) * Thick * 4) * last - pull * pulled[i];
            }
        (now, before, next) = (next, now, before);
    }

    // ---- The chop: small waves of no one's making, always there, as a cave's air makes them. Two sheets of the same slopes slide over each other, slowly, so that no part of it is ever the same again. ----

    const int Sheet = 128;

    static readonly Vector2[] chop = MakeChop();

    // Slopes of a sheet of waves of six to sixteen art pixels, every one of them fitting the sheet a whole number of times, so that it has no seam.
    static Vector2[] MakeChop()
    {
        var chance = new Mulberry32(0x57AC);
        var waves = new List<(int X, int Y, double Phase, double High)>();
        for (int k = 0; k < 48; k++)
        {
            // Every way in turn, so that none is favoured, and of every length by chance.
            double way = (k + chance.Between(0.0, 1.0)) / 48 * 2 * Math.PI, n = chance.Between(7.0, 20.0);
            (int kx, int ky) = ((int)Math.Round(Math.Cos(way) * n * 0.9), (int)Math.Round(Math.Sin(way) * n * 1.1));
            waves.Add((kx, ky, chance.Between(0, 2 * Math.PI), 1 / (0.35 * n)));
        }
        var slopes = new Vector2[Sheet * Sheet];
        double most = 0;
        for (int y = 0; y < Sheet; y++)
            for (int x = 0; x < Sheet; x++)
            {
                double gx = 0, gy = 0;
                foreach ((int kx, int ky, double phase, double high) in waves)
                {
                    double c = high * Math.Cos(2 * Math.PI * (kx * x + ky * y) / Sheet + phase);
                    (gx, gy) = (gx + kx * c, gy + ky * c);
                }
                slopes[y * Sheet + x] = new Vector2((float)gx, (float)gy);
                most += gx * gx + gy * gy;
            }
        // Brought to one steepness: a root mean square of 1.
        float by = (float)(1 / Math.Sqrt(most / slopes.Length / 2));
        for (int i = 0; i < slopes.Length; i++) slopes[i] *= by;
        return slopes;
    }
}
