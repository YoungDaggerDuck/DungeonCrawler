// Pieces that lie side by side, as rock breaks and as plates of a floor lie: points strewn one to a cell of a lattice, and each place is of the piece whose point is nearest. It says of a place which piece it is of and which lies across the nearest edge,
// how far that edge is and which way it lies, and where the middles of the two are; so a joint can be drawn with its light on one side, and both sides of it agree on what it is like. Pieces may be of different sizes: a point then counts as so much nearer.
//
// It comes round again at the edge of a sheet (Weave.cs). The lattice may lie aslant and its cells be longer than they are broad, so that the pieces are shards: it is given as four whole numbers, how many cells one goes across and down as one goes the
// sheet's breadth to the east (a, c) and to the south (b, d); whole, so that the sheet fits itself. Distances are measured in the lattice's own measure, in which a cell is a square of Size pixels.

using Engine;

namespace Game.Art.Terrain;

/// <summary>What a place is told of the pieces: its own piece's number and the next one's, from 0 to 1; how far the edge between them is, and which way it lies; where the place lies from the middle of its own; the two middles; and how large its own is.</summary>
public readonly record struct Piece(double Own, double Next, double Edge, double DirX, double DirY, double U, double V, double MidX, double MidY, double NextX, double NextY, double Large)
{
    /// <summary>More numbers out of a piece's one.</summary>
    public static double Number(double own, int k) => Fraction(own * (37.13 + 11.7 * k) + 0.37 * k);

    /// <summary>One that both sides of an edge agree on.</summary>
    public double Pair(int k = 0) => Fraction((Own + Next) * (53.7 + 9.1 * k));

    static double Fraction(double x) => x - Math.Floor(x);
}

public sealed class PieceField
{
    readonly int across, a, b, c, d, det, reach, i0, j0, wide, high;
    readonly double size;
    readonly Cell[] cells;

    readonly record struct Cell(float X, float Y, float Own, float Large);

    /// <summary>
    /// `size`: a cell's side, in its own measure. `jitter`: how much of a cell its point may lie anywhere in. `large` and `small`: for pieces of two sorts, how much nearer a point counts, from and to, and `share` how many are of the first. `beyond`: how far outside the sheet it may be asked, in pixels
    /// (whoever asks with a place moved a little).
    /// </summary>
    public PieceField(Weave weave, int salt, double size, double jitter, int a, int b, int c, int d, double share = 0, (double From, double To) large = default, (double From, double To) small = default, int beyond = 24)
    {
        (across, this.a, this.b, this.c, this.d, det, this.size) = (weave.Across, a, b, c, d, a * d - b * c, size);
        if (det <= 0) throw new ArgumentException("A lattice whose cells have no size, or lie the other way round.");
        reach = large.To > 0 ? 3 : 2;
        // The cells that any place of the sheet may be told of, worked out once.
        (int imin, int imax) = Bounds(a, b, beyond);
        (int jmin, int jmax) = Bounds(c, d, beyond);
        (i0, j0, wide, high) = (imin - reach, jmin - reach, imax - imin + 1 + 2 * reach, jmax - jmin + 1 + 2 * reach);
        cells = new Cell[wide * high];
        int from = weave.Salt + salt;
        for (int j = 0; j < high; j++)
            for (int i = 0; i < wide; i++)
            {
                // Which of the cells that come round again it is: by where its corner lies on the sheet, in whole parts of it.
                int ci = i + i0, cj = j + j0, nx = Weave.Wrap(d * ci - b * cj, det), ny = Weave.Wrap(-c * ci + a * cj, det);
                double x = ci + 0.5 + jitter * (Hash.Hash2(nx, ny, from) - 0.5), y = cj + 0.5 + jitter * (Hash.Hash2(nx, ny, from + 1) - 0.5), k = Hash.Hash2(nx, ny, from + 3);
                double r = large.To <= 0 ? 0 : Hash.Hash2(nx, ny, from + 2) < share ? large.From + (large.To - large.From) * k : small.From + (small.To - small.From) * k;
                cells[j * wide + i] = new Cell((float)(x * size), (float)(y * size), (float)Hash.Hash2(nx, ny, from + 4), (float)r);
            }
    }

    /// <summary>Upright, of about so many pixels across and down, as near to that as goes a whole number of times into the sheet.</summary>
    public static PieceField Upright(Weave weave, int salt, double size, double jitter, double flat = 1, double share = 0, (double From, double To) large = default, (double From, double To) small = default) =>
        new(weave, salt, size, jitter, Math.Max(1, (int)Math.Round(weave.Across / size)), 0, 0, Math.Max(1, (int)Math.Round(weave.Across * flat / size)), share, large, small);

    (int, int) Bounds(int over, int down, int beyond)
    {
        double low = double.MaxValue, high = double.MinValue;
        foreach (double x in (ReadOnlySpan<double>)[-beyond, across + beyond])
            foreach (double y in (ReadOnlySpan<double>)[-beyond, across + beyond])
            {
                double at = (over * x + down * y) / across;
                (low, high) = (Math.Min(low, at), Math.Max(high, at));
            }
        return ((int)Math.Floor(low), (int)Math.Floor(high));
    }

    public Piece At(double x, double y)
    {
        double p = (a * x + b * y) / across, q = (c * x + d * y) / across;
        int i = (int)Math.Floor(p) - i0, j = (int)Math.Floor(q) - j0;
        (p, q) = (p * size, q * size);
        double least = double.MaxValue;
        Cell own = default;
        for (int v = j - reach; v <= j + reach; v++)
            for (int u = i - reach; u <= i + reach; u++)
            {
                Cell at = cells[v * wide + u];
                double dx = p - at.X, dy = q - at.Y, far = dx * dx + dy * dy - at.Large * at.Large;
                if (far < least) (least, own) = (far, at);
            }
        double edge = double.MaxValue, wayX = 0, wayY = 0;
        Cell next = own;
        for (int v = j - reach; v <= j + reach; v++)
            for (int u = i - reach; u <= i + reach; u++)
            {
                Cell at = cells[v * wide + u];
                double gx = at.X - own.X, gy = at.Y - own.Y, g = Math.Sqrt(gx * gx + gy * gy);
                if (g <= 0.01) continue;
                double dx = p - at.X, dy = q - at.Y, t = (dx * dx + dy * dy - at.Large * at.Large - least) / (2 * g);
                if (t < edge) (edge, wayX, wayY, next) = (t, gx / g, gy / g, at);
            }
        return new Piece(own.Own, next.Own, edge, wayX, wayY, p - own.X, q - own.Y, own.X, own.Y, next.X, next.Y, own.Large);
    }

    /// <summary>For a lattice that lies aslant: a way in its own measure as a way on the sheet, a pixel long, and how many of its measure go into a pixel along it.</summary>
    public (double X, double Y, double Long) OnSheet(double wayX, double wayY)
    {
        double x = size * (a * wayX + c * wayY) / across, y = size * (b * wayX + d * wayY) / across, l = Math.Sqrt(x * x + y * y) + 1e-6;
        return (x / l, y / l, l);
    }

    /// <summary>Where a place of the lattice's own measure lies on the sheet.</summary>
    public (double X, double Y) Place(double u, double v)
    {
        double k = (double)across / det / size;
        return ((d * u - b * v) * k, (-c * u + a * v) * k);
    }
}
