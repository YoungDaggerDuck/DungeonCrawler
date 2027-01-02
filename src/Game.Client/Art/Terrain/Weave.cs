// What the sheets of ground and of rock are woven of (PlainLook.cs, RockSheet.cs): smooth fields of noise, places strewn evenly, shapes that lie side by side. Every one of them comes round again at the sheet's edge, so that a sheet laid beside itself
// shows no seam. A weave is a sheet's breadth in pixels and the salt its chances are drawn from; a number of one's own is added to that for each thing asked of it, so that no two follow each other.

using Engine;

namespace Game.Art.Terrain;

public readonly record struct Weave(int Across, int Salt)
{
    public static double Smooth(double from, double to, double x)
    {
        x = Math.Clamp((x - from) / (to - from), 0, 1);
        return x * x * (3 - 2 * x);
    }

    public static int Wrap(int i, int n) => ((i % n) + n) % n;

    /// <summary>A smooth field from 0 to 1, its lumps about so many pixels across and down: as near to that as goes a whole number of times into the sheet.</summary>
    public double Field(double x, double y, double across, double down, int salt)
    {
        int nx = Math.Max(1, (int)Math.Round(Across / across)), ny = Math.Max(1, (int)Math.Round(Across / down));
        double u = x * nx / Across, v = y * ny / Across;
        int i = (int)Math.Floor(u), j = (int)Math.Floor(v), from = Salt + salt;
        (u, v) = (u - i, v - j);
        (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
        double At(int a, int b) => Hash.Hash2(Wrap(a, nx), Wrap(b, ny), from);
        double top = At(i, j) + (At(i + 1, j) - At(i, j)) * u, low = At(i, j + 1) + (At(i + 1, j + 1) - At(i, j + 1)) * u;
        return top + (low - top) * v;
    }

    public double Field(double x, double y, double size, int salt) => Field(x, y, size, size, salt);

    /// <summary>The same from −1 to 1.</summary>
    public double Bit(double x, double y, double size, int salt) => 2 * (Field(x, y, size, size, salt) - 0.5);

    /// <summary>Which of many points, strewn one to a square of about `size`, a place is nearest to: how far that one lies and how far the next, a number of its own for the nearest, and which way the place lies from it. `flat` over 1 for shapes broader than they are deep.</summary>
    public readonly record struct Near(double Nearest, double Next, double Own, double U, double V)
    {
        /// <summary>How far in from the line between two of them, in pixels.</summary>
        public double Edge => (Next - Nearest) / 2;
    }

    /// <summary>reach: how many cells off one may lie that is still asked. With one, a shape whose middle is strewn nearly all over its own cell is now and then cut straight where the cells meet: no matter in what is fine, but plain to see in what is as large as a plate of crust.</summary>
    public Near Shapes(double x, double y, double size, double jitter, double flat, int salt, int reach = 1)
    {
        int nx = Math.Max(1, (int)Math.Round(Across / size)), ny = Math.Max(1, (int)Math.Round(Across * flat / size));
        double sx = (double)Across / nx, sy = (double)Across / ny;
        int i = (int)Math.Floor(x / sx), j = (int)Math.Floor(y / sy);
        double a = double.MaxValue, b = double.MaxValue, own = 0, u = 0, v = 0;
        for (int q = -reach; q <= reach; q++)
            for (int p = -reach; p <= reach; p++)
            {
                int wi = Wrap(i + p, nx), wj = Wrap(j + q, ny);
                double dx = x - (i + p + 0.5 + jitter * (Hash.Hash2(wi, wj, Salt + salt) - 0.5)) * sx, dy = (y - (j + q + 0.5 + jitter * (Hash.Hash2(wi, wj, Salt + salt + 1) - 0.5)) * sy) * flat, d = Math.Sqrt(dx * dx + dy * dy);
                if (d < a) (b, a, own, u, v) = (a, d, Hash.Hash2(wi, wj, Salt + salt + 2), dx, dy);
                else if (d < b) b = d;
            }
        return new Near(a, b, own, u, v / flat);
    }

    /// <summary>Places strewn evenly over the sheet, none nearer to another than `apart`, and in no rows.</summary>
    public List<(int X, int Y)> Spread(double apart, int salt)
    {
        var luck = new Mulberry32(Salt + salt);
        int n = Math.Max(1, (int)(Across / apart));
        var cells = new List<(double X, double Y)>?[n * n];
        var all = new List<(int X, int Y)>();
        double least = apart * apart;
        for (int tries = (int)(8.8 * Across * Across / least); tries > 0; tries--)
        {
            double x = luck.Next() * Across, y = luck.Next() * Across;
            int a = (int)(x * n / Across), b = (int)(y * n / Across);
            bool free = true;
            for (int q = -2; q <= 2 && free; q++)
                for (int p = -2; p <= 2 && free; p++)
                {
                    if (cells[Wrap(b + q, n) * n + Wrap(a + p, n)] is not { } there) continue;
                    foreach ((double u, double v) in there)
                    {
                        double dx = Math.Abs(u - x), dy = Math.Abs(v - y);
                        (dx, dy) = (Math.Min(dx, Across - dx), Math.Min(dy, Across - dy));
                        if (dx * dx + 1.2 * dy * dy < least) free = false;
                    }
                }
            if (!free) continue;
            (cells[b * n + a] ??= []).Add((x, y));
            all.Add(((int)x, (int)y));
        }
        return all;
    }

    /// <summary>A body, and few grains: a step lighter or a step darker, one to each of so many places.</summary>
    public sbyte[] Grain(double apart, int salt)
    {
        var grain = new sbyte[Across * Across];
        int k = 0;
        foreach ((int x, int y) in Spread(apart, salt)) grain[y * Across + x] = (sbyte)(Hash.Hash2(k++, 1, Salt + salt) < 0.5 ? 1 : -1);
        return grain;
    }
}
