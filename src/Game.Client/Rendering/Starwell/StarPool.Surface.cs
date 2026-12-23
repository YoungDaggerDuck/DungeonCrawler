// The surface of a Starwell's water (StarPool.cs is the hub): a sheet of deep water (Art/DeepWater.cs), what goes into it at a moment to come, what moves through it, and a chop of small waves of its own.

using System.Numerics;
using Engine;
using Game.Art;

namespace Game.Rendering;

public sealed partial class StarPool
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
    DeepWater? sheet;
    double steppedTo = double.NaN;

    /// <summary>Goes up each time it has moved, and so is to be painted again.</summary>
    public int Moment { get; private set; }

    /// <summary>Pushes the water down at a place in the world's art pixels (up, below 0), softly: how deep, and over how many of them.</summary>
    public void Press(double x, double y, double how, double wide) => sheet?.Press(x - Left, y - Top, how, wide);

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
            sheet?.Run();
            moved = true;
        }
        if (moved) Moment++;
        return moved;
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
