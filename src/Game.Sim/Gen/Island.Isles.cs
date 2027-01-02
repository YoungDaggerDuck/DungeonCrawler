// The islands out at sea (decision 0272; the hub is Island.cs, Content's IsleShape their lines): each a land of its own, round the great island, with so much sea between that from one shore the other is not seen.
//
// Each is thrown a way out from the middle of the world, and lies as near along it as leaves it its sea: the broadest first. Its shore is its own two fields', over the same coarse field as the great island's: so how far a tile lies from the water, its beach, the shallows and
// every kind of sea after them are told of an isle as of anything else.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed partial class Island
{
    // Which isle's each cell is, and the water round it: its place in the shape's list, or −1.
    sbyte[] isleOf = [];

    /// <summary>The isles there are: which line of the shape each is of, where its middle lies and how broad it was asked to be, in tiles.</summary>
    public IReadOnlyList<(int Line, int X, int Y, int Across)> Isles
    {
        get
        {
            Field();
            return isles;
        }
    }
    readonly List<(int Line, int X, int Y, int Across)> isles = [];

    // How far past the great island's own field they may lie.
    double IslesReach => shape.Isles.Length == 0 ? 0 : shape.Isles.Max(i => i.Off + 1.5 * i.Across) + 40;

    /// <summary>How many ways out are drawn for one, of which the nearest that has room is taken.</summary>
    const int IsleThrows = 10;

    void LayIsles(float[] sum, bool[] land)
    {
        if (shape.Isles.Length == 0) return;
        isleOf = new sbyte[side * side];
        Array.Fill(isleOf, (sbyte)-1);
        var random = new Mulberry32(Hash.Mix(seed, Parts.IslandIsles));
        // The shore of what is there, a cell in so many: what one is kept off.
        var shores = new List<(double X, double Y)>();
        int seen = 0;
        for (int at = side; at < land.Length - side; at++)
            if (land[at] && at % side is > 0 && at % side < side - 1 && (!land[at - 1] || !land[at + 1] || !land[at - side] || !land[at + side]) && seen++ % 3 == 0)
                shores.Add((corner + (at % side + 0.5) * Cell, corner + (at / side + 0.5) * Cell));
        int[] lines = [.. Enumerable.Range(0, shape.Isles.Length).SelectMany(l => Enumerable.Repeat(l, shape.Isles[l].Count)).OrderByDescending(l => shape.Isles[l].Across).ThenBy(l => l)];
        foreach (int line in lines)
        {
            IsleShape isle = shape.Isles[line];
            double half = isle.Across * 0.5, keeps = half * 1.12 + isle.Off, nearest = double.MaxValue;
            (double X, double Y) lies = (0, 0);
            for (int turn = 0; turn < IsleThrows; turn++)
            {
                (int px, int py) = Bearing.Point(random.Below(Bearing.Turn), 4096);
                double length = Math.Sqrt((double)px * px + (double)py * py), edge = side / 2 * Cell - half * 1.3 - 4 * Cell;
                // In from the field's rim, as far as it may come; where it stands off a round island it lies round it, where off a bay it lies in its mouth.
                double found = -1;
                for (double far = edge; far > 0; far -= 2 * Cell)
                {
                    double x = px / length * far, y = py / length * far;
                    if (Math.Abs(x) > edge || Math.Abs(y) > edge) continue;
                    if (shores.Exists(s => (s.X - x) * (s.X - x) + (s.Y - y) * (s.Y - y) < keeps * keeps) ||
                        isles.Exists(o => (o.X - x) * (o.X - x) + (o.Y - y) * (o.Y - y) < (keeps + 0.56 * o.Across) * (keeps + 0.56 * o.Across))) break;
                    found = far;
                }
                // (Not always the nearest of them: some lie farther out.)
                double counts = found * random.Between(0.8, 1.2);
                if (found < 0 || counts >= nearest) continue;
                (nearest, lies) = (counts, (px / length * found, py / length * found));
            }
            if (nearest == double.MaxValue) continue;
            isles.Add((line, (int)lies.X, (int)lies.Y, isle.Across));
            Raise((sbyte)line, lies.X, lies.Y, half, random.Between(0.82, 1.18), random.Between(-0.5, 0.5), sum, land);
        }
    }

    // One isle, as broad as was asked and as uneven as its fields make it: its cells are land.
    void Raise(sbyte line, double x, double y, double half, double squeezed, double leans, float[] sum, bool[] land)
    {
        int middle = CellAt(x, y), cells = (int)(half * 1.5 / Cell) + 2, mi = middle % side, mj = middle / side;
        var mine = new HashSet<int>();
        for (int j = Math.Max(1, mj - cells); j <= Math.Min(side - 2, mj + cells); j++)
            for (int i = Math.Max(1, mi - cells); i <= Math.Min(side - 2, mi + cells); i++)
            {
                double wx = corner + (i + 0.5) * Cell, wy = corner + (j + 0.5) * Cell, dx = wx - x, dy = wy - y;
                (dx, dy) = ((dx + leans * dy) * squeezed, (dy - leans * dx) / squeezed);
                (double bu, double bv) = Aslant((int)Math.Floor(wx), (int)Math.Floor(wy), 0.36 * half);
                (double cu, double cv) = Turned((int)Math.Floor(wx), (int)Math.Floor(wy), 0.13 * half + 12);
                double stands = 0.96 - Math.Sqrt(dx * dx + dy * dy) / half + 0.62 * (Noise.VNoise(bu, bv, seed ^ Parts.IslandIsleBays) - 0.5) + 0.20 * (Noise.VNoise(cu, cv, seed ^ Parts.IslandIsleCoves) - 0.5);
                sum[j * side + i] = Math.Max(sum[j * side + i], (float)stands);
                if (stands > 0) mine.Add(j * side + i);
            }
        // The piece of it round its middle, which is land whatever the fields say there.
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                mine.Add(middle + dj * side + di);
                sum[middle + dj * side + di] = Math.Max(sum[middle + dj * side + di], 0.2f);
            }
        var edge = new Queue<int>([middle]);
        var reached = new HashSet<int> { middle };
        while (edge.Count > 0)
        {
            int at = edge.Dequeue();
            (land[at], isleOf[at]) = (true, line);
            foreach (int beside in (ReadOnlySpan<int>)[at - 1, at + 1, at - side, at + side])
                if (mine.Contains(beside) && reached.Add(beside)) edge.Enqueue(beside);
        }
        // And the water round it, as far as its beach and its shallows are asked after.
        foreach (int at in reached)
            for (int dj = -IsleRound; dj <= IsleRound; dj++)
                for (int di = -IsleRound; di <= IsleRound; di++)
                {
                    int i = at % side + di, j = at / side + dj;
                    if (i >= 0 && j >= 0 && i < side && j < side && isleOf[j * side + i] < 0) isleOf[j * side + i] = line;
                }
    }

    /// <summary>How many cells round an isle are its water.</summary>
    const int IsleRound = 3;

    /// <summary>Which line of the shape's isles a tile is of, or lies in the water round (two isles of one kind have the same); −1 for the great island and the open sea. Near the middle of the world nothing of the coarse field is asked for it.</summary>
    public int IsleAt(int x, int y)
    {
        if (Home(x, y)) return -1;
        Field();
        return isleOf.Length == 0 || CellAt(x + 0.5, y + 0.5) is var at && at < 0 ? -1 : isleOf[at];
    }
}
