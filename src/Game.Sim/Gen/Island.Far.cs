// The far lands of the great island (decision 0271; the hub is Island.cs, Content's FarLand their lines): out past the two lands that share the rest of it, each in one great piece.
//
// Where they lie is drawn from the seed: one at a shore some way off, one out at the end over against it, one inland to a side of both. Some throws are drawn, and of those the one that has the most room for all of them is taken, since an island may be a narrow thing one
// way and a broad one another. From its middle each is then grown over the coarse field, a cell at a time, the nearest first, as a field of noise makes the way longer or shorter: until it is as large as its line says. So a far land is never less than was promised, and is
// never a disc.
//
// None comes nearer to home than IslandShape.FarFrom, and between two of them lies some of the lands round home. What a tile asks is how far inside the nearest one it lies, and which that is (Far): between the cells of the field, and moved by folds and by turns from rock to
// rock, so that the edge is nowhere a line. The map runs the two lands together there as it does along their own border (BiomeMap.Landed).

using Engine;

namespace Game.Gen;

public sealed partial class Island
{
    // How far inside the nearest far land each cell lies, in tiles, and under 0 outside of it; and which that is.
    float[] farInto = [];
    sbyte[] farOf = [];

    // The same of those alone that have a shore of their own and keep off sand (FarLand.Shore, decision 0278): one may lie behind another from where it is asked.
    float[] coldInto = [];
    sbyte[] coldOf = [];

    /// <summary>The middle each far land was grown from, in tiles, in the order of their lines.</summary>
    public IReadOnlyList<(int X, int Y)> FarMiddles
    {
        get
        {
            Field();
            return farMiddles;
        }
    }
    (int X, int Y)[] farMiddles = [];

    /// <summary>How many throws of where they lie are drawn.</summary>
    const int FarThrows = 16;

    // Grows them on the great island, whose cells are `great`, so many, each so far in from the shore.
    void GrowFar(bool[] great, int cells, float[] shore)
    {
        int many = shape.Far.Length;
        if (many == 0) return;
        var random = new Mulberry32(Hash.Mix(seed, Parts.IslandFar));
        double[] broad = [.. shape.Far.Select(f => Math.Sqrt(f.Share * cells) * Cell * 1.13)]; // (across, were it a disc)
        double most = -1;
        var middles = new int[many];
        var drawn = new int[many];
        for (int turn = 0; turn < FarThrows; turn++)
        {
            int toward = random.Below(Bearing.Turn), hand = random.Below(2) == 0 ? 1 : -1;
            double least = 1, all = 0;
            for (int k = 0; k < many; k++)
            {
                int bearing = shape.Far[k].Lies switch
                {
                    Content.FarLies.Shore => toward,
                    Content.FarLies.End => toward + Bearing.Turn / 2 + random.Between(-Bearing.Turn / 11, Bearing.Turn / 11),
                    _ => toward + hand * (Bearing.Turn / 4 + random.Between(-Bearing.Turn / 16, Bearing.Turn / 16)),
                };
                drawn[k] = MiddleAlong(bearing & (Bearing.Turn - 1), great, shore, broad[k] * shape.Far[k].Lies switch { Content.FarLies.Shore => 0.26, Content.FarLies.End => 0.42, _ => 0.60 });
                double room = drawn[k] < 0 ? 0 : Room(drawn[k], broad[k] * 0.72, great, drawn.AsSpan(0, k));
                (least, all) = (Math.Min(least, room), all + room);
            }
            if (least + 0.1 * all <= most) continue;
            most = least + 0.1 * all;
            drawn.CopyTo(middles, 0);
        }

        var of = new sbyte[side * side];
        Array.Fill(of, (sbyte)-1);
        var kept = new bool[side * side];
        farMiddles = new (int, int)[many];
        for (int k = 0; k < many; k++)
        {
            int middle = middles[k] >= 0 && great[middles[k]] && !kept[middles[k]] ? middles[k] : Anywhere(great, kept, shore);
            if (middle < 0) continue;
            farMiddles[k] = ((int)(corner + (middle % side + 0.5) * Cell), (int)(corner + (middle / side + 0.5) * Cell));
            Grow((sbyte)k, middle, (int)(shape.Far[k].Share * cells), great, kept, of);
        }
        // What lies shut in by one is of it.
        var reached = new bool[side * side];
        var edge = new Queue<int>();
        reached[0] = true;
        edge.Enqueue(0);
        while (edge.Count > 0)
        {
            int at = edge.Dequeue(), i = at % side, j = at / side;
            foreach ((int di, int dj) in Sides)
            {
                int ni = i + di, nj = j + dj, next = nj * side + ni;
                if (ni < 0 || nj < 0 || ni >= side || nj >= side || reached[next] || of[next] >= 0) continue;
                reached[next] = true;
                edge.Enqueue(next);
            }
        }
        for (int at = 1; at < of.Length; at++)
            if (of[at] < 0 && !reached[at]) of[at] = of[at - 1];
        // (The water off a far land, and the sand between, are of its side: its edge runs on out over the beach.)
        for (int ring = 0; ring < OutToSea; ring++)
        {
            sbyte[] was = [.. of];
            for (int at = side; at < of.Length - side; at++)
            {
                if (was[at] >= 0 || great[at]) continue;
                foreach (int beside in (ReadOnlySpan<int>)[at - 1, at + 1, at - side, at + side])
                    if (was[beside] >= 0) of[at] = was[beside];
            }
        }
        (farInto, farOf) = Into(of);
        if (shape.Far.Any(f => f.Shore.Length > 0)) (coldInto, coldOf) = Into([.. of.Select(k => k >= 0 && shape.Far[k].Shore.Length > 0 ? k : (sbyte)-1)]);
    }

    /// <summary>How many cells out over the water a far land's side is told.</summary>
    const int OutToSea = 8;

    // The outermost cell along a bearing that lies so many tiles in from the shore, past FarFrom; or the one that lies the farthest in, if none does; −1 if there is no land along it.
    int MiddleAlong(int bearing, bool[] great, float[] shore, double deep)
    {
        (int px, int py) = Bearing.Point(bearing, 4096);
        double length = Math.Sqrt((double)px * px + (double)py * py);
        int best = -1;
        float farthest = 0;
        for (double far = (side / 2 - 2) * Cell; far > shape.FarFrom + deep; far -= Cell)
        {
            int at = CellAt(px / length * far, py / length * far);
            if (at < 0 || !great[at]) continue;
            if (shore[at] >= deep) return at;
            if (shore[at] > farthest) (best, farthest) = (at, shore[at]);
        }
        return best;
    }

    // How much of a disc round a cell is land one may lie on, from 0 to 1, leaving out what lies nearer to the middle of one placed before it.
    double Room(int middle, double reach, bool[] great, ReadOnlySpan<int> others)
    {
        int cells = (int)(reach / Cell), all = 0, free = 0, mi = middle % side, mj = middle / side;
        for (int j = -cells; j <= cells; j += 3)
            for (int i = -cells; i <= cells; i += 3)
            {
                if (i * i + j * j > cells * cells) continue;
                all++;
                int ci = mi + i, cj = mj + j;
                if (ci < 0 || cj < 0 || ci >= side || cj >= side || !great[cj * side + ci]) continue;
                double x = corner + (ci + 0.5) * Cell, y = corner + (cj + 0.5) * Cell;
                if (x * x + y * y < (double)shape.FarFrom * shape.FarFrom) continue;
                bool nearer = false;
                foreach (int other in others)
                    if (other >= 0) nearer |= (ci - other % side) * (ci - other % side) + (cj - other / side) * (cj - other / side) < i * i + j * j;
                if (!nearer) free++;
            }
        return free / (double)Math.Max(1, all);
    }

    // The cell that lies deepest in the land where one may still lie: for an island so odd that no throw found room.
    int Anywhere(bool[] great, bool[] kept, float[] shore)
    {
        int best = -1;
        for (int at = 0; at < great.Length; at++)
            if (great[at] && !kept[at] && Off(at) >= shape.FarFrom && (best < 0 || shore[at] > shore[best])) best = at;
        return best;
    }

    double Off(int at)
    {
        double x = corner + (at % side + 0.5) * Cell, y = corner + (at / side + 0.5) * Cell;
        return Math.Sqrt(x * x + y * y);
    }

    int CellAt(double x, double y)
    {
        int i = (int)Math.Floor((x - corner) / Cell), j = (int)Math.Floor((y - corner) / Cell);
        return i < 0 || j < 0 || i >= side || j >= side ? -1 : j * side + i;
    }

    // Grows one from its middle until it has so many cells, the nearest first by the way there, which a field makes longer or shorter; and keeps the others off it.
    void Grow(sbyte k, int middle, int wanted, bool[] great, bool[] kept, sbyte[] of)
    {
        var next = new PriorityQueue<int, (float Far, int At)>();
        var seen = new bool[side * side];
        seen[middle] = true;
        next.Enqueue(middle, (0, middle));
        int has = 0;
        while (has < wanted && next.TryDequeue(out int at, out var far))
        {
            of[at] = k;
            has++;
            int i = at % side, j = at / side;
            foreach ((int di, int dj) in Sides)
            {
                int ni = i + di, nj = j + dj, beside = nj * side + ni;
                if (ni < 1 || nj < 1 || ni >= side - 1 || nj >= side - 1 || seen[beside] || !great[beside] || kept[beside]) continue;
                seen[beside] = true;
                (int tx, int ty) = ((int)(corner + (ni + 0.5) * Cell), (int)(corner + (nj + 0.5) * Cell));
                (double bu, double bv) = Turned(tx, ty, 210);
                (double fu, double fv) = Aslant(tx, ty, 70);
                double broad = Noise.VNoise(bu, bv, seed ^ Parts.IslandFarBroad), fine = Noise.VNoise(fu, fv, seed ^ Parts.IslandFarFine);
                if (Off(beside) < shape.FarFrom + 110 * broad) continue; // (toward home its edge is no arc)
                // By how far it lies from the middle, rather than by the steps there, which would make it a diamond.
                double dx = ni - middle % side, dy = nj - middle / side;
                next.Enqueue(beside, ((float)(Math.Sqrt(dx * dx + dy * dy) * (0.55 + 0.75 * broad + 0.35 * fine)), beside));
            }
        }
        // Between it and the next lies some of the lands round home.
        int apart = shape.FarApart / Cell;
        for (int at = 0; at < of.Length; at++)
        {
            if (of[at] != k) continue;
            int i = at % side, j = at / side;
            if (of[at - 1] == k && of[at + 1] == k && of[at - side] == k && of[at + side] == k)
            {
                kept[at] = true;
                continue;
            }
            for (int dj = -apart; dj <= apart; dj++)
                for (int di = -apart; di <= apart; di++)
                    if (di * di + dj * dj <= apart * apart && i + di >= 0 && j + dj >= 0 && i + di < side && j + dj < side) kept[(j + dj) * side + i + di] = true;
        }
    }

    // For cells some of which are told to be of one thing or another (−1 for none): how far inside its own each lies, or under 0 how far outside the nearest; and which that is.
    (float[] Into, sbyte[] Of) Into(sbyte[] of)
    {
        const float none = float.MaxValue / 4;
        var from = new float[of.Length];
        var who = new sbyte[of.Length];
        for (int at = 0; at < of.Length; at++)
        {
            (from[at], who[at]) = (none, of[at]);
            int i = at % side, j = at / side;
            if (i == 0 || j == 0 || i == side - 1 || j == side - 1) continue;
            foreach (int beside in (ReadOnlySpan<int>)[at - 1, at + 1, at - side, at + side])
                if (of[beside] != of[at]) (from[at], who[at]) = (Cell / 2f, of[at] >= 0 ? of[at] : of[beside]);
        }
        ReadOnlySpan<(int Di, int Dj, float Far)> steps = [(-1, 0, Cell), (0, -1, Cell), (-1, -1, Cell * 1.41421356f), (1, -1, Cell * 1.41421356f), (-2, -1, Cell * 2.23606798f), (2, -1, Cell * 2.23606798f), (-1, -2, Cell * 2.23606798f), (1, -2, Cell * 2.23606798f)];
        for (int pass = 0; pass < 2; pass++)
            for (int n = 0; n < of.Length; n++)
            {
                int at = pass == 0 ? n : of.Length - 1 - n, i = at % side, j = at / side, turn = pass == 0 ? 1 : -1;
                foreach ((int di, int dj, float step) in steps)
                {
                    int ni = i + di * turn, nj = j + dj * turn, beside = nj * side + ni;
                    if (ni < 0 || nj < 0 || ni >= side || nj >= side || of[beside] != of[at] || from[beside] + step >= from[at]) continue;
                    (from[at], who[at]) = (from[beside] + step, who[beside]);
                }
            }
        for (int at = 0; at < of.Length; at++)
            if (of[at] < 0) from[at] = -from[at];
        return (from, who);
    }

    /// <summary>
    /// How far inside the nearest far land a tile lies, in tiles, or under 0 how far outside it; and which of the shape's it is (−1: there is none). Its edge is moved by folds of its own, and from rock to rock as the other lands' border is (`ragged`).
    /// </summary>
    public double Far(int x, int y, double ragged, out int which)
    {
        Field();
        return Inside(farInto, farOf, x, y, ragged, out which);
    }

    /// <summary>The same, of the nearest far land that has a shore of its own (decision 0278), whatever other lies between.</summary>
    public double Cold(int x, int y, out int which)
    {
        Field();
        return Inside(coldInto, coldOf, x, y, 0, out which);
    }

    double Inside(float[] inside, sbyte[] of, int x, int y, double ragged, out int which)
    {
        which = -1;
        if (of.Length == 0 || CellAt(x + 0.5, y + 0.5) is var at && at < 0) return -100000;
        which = of[at];
        double into = which < 0 ? -100000 : Read(inside, x, y, -100000);
        if (into is < -FarEdge or > FarEdge) return into;
        (double u, double v) = Turned(x, y, 62);
        return into + FarFolds * (Noise.Fbm(u, v, seed ^ Parts.IslandFarFolds, 2) - 0.5) + ragged;
    }

    /// <summary>How far its folds move a far land's edge from one end to the other, in tiles; and farther than this from it, nothing moves it that is asked.</summary>
    const double FarFolds = 76, FarEdge = 130;
}
