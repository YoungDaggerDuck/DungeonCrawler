// The island a world is (decision 0160; IslandShape.cs has its numbers): its shore, from the seed alone.
//
// It is a few round lobes run together, the first round the world's centre, and its outline is where their sum with
// three fields of noise comes to nothing: a function of the place, so any tile can be asked. What the bands of a shore
// need besides is how far a tile lies from the water, and that no one tile can say; so the island is worked out once,
// coarsely, a cell of Cell tiles at a time: which cells are land (the piece the centre is in, with no sea shut inside
// it), then how far each lies from the shore, begun at the shore's own cells by how steeply the sum falls there and
// carried on from cell to cell; and how much of what lies round each is land, which is high in a bay and low on a cape.
// A tile reads both between the four cells round it, and the last turns of the shore come from two small fields more.
//
// Worked out when it is first asked for, since a world's first area never asks. Only + − × ÷ and square roots: the
// same on every machine. Nothing here is saved: it is the seed's.
//
//   Island.cs        its shore, its bands, and the two lands that share it
//   Island.Far.cs    the far lands, each a great piece of it out past those two (decision 0271)
//   Island.Isles.cs  the islands out at sea (decision 0272)

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed partial class Island
{
    /// <summary>How many tiles a cell of its coarse field is across.</summary>
    public const int Cell = 8;

    readonly IslandShape shape;
    readonly int seed;
    readonly (double X, double Y, double R)[] drawn;
    readonly double wayX, wayY, landsAtCentre, turnsAtCentre;

    // Its coarse field, worked out when the shore is first asked after (Field): its lobes in tiles, once it has been
    // made as broad as was asked; how many cells the field is across and where its first begins; how far each cell lies
    // from the shore, how much of a bay it lies in; and how far the land reaches and how broad it is.
    (double X, double Y, double R)[] lobes = [];
    int side;
    double corner;
    float[]? inland, bay;
    int reach, broad;

    /// <summary>True once its shore has been asked after and its coarse field worked out: a figure for tests that what lies round home never asks.</summary>
    public bool Asked => inland != null;

    /// <summary>No land lies further from the centre than this, across or down, in tiles: no isle's either.</summary>
    public int Reach
    {
        get
        {
            Field();
            return reach;
        }
    }

    /// <summary>How many tiles across it is, shore to shore, the broader way of across and down.</summary>
    public int Broad
    {
        get
        {
            Field();
            return broad;
        }
    }

    public Island(IslandShape shape, int seed)
    {
        (this.shape, this.seed) = (shape, seed);
        var random = new Mulberry32(Hash.Mix(seed, Parts.Island));

        // Its lobes, as shares of its size: the first round the centre, the others some way off it each its own way.
        int count = 1 + random.Between(shape.FewestLobes, shape.MostLobes);
        drawn = new (double X, double Y, double R)[count];
        drawn[0] = (0, 0, 0.60);
        for (int k = 1; k < count; k++)
        {
            (int px, int py) = Bearing.Point(random.Below(Bearing.Turn), 4096);
            double length = Math.Sqrt((double)px * px + (double)py * py), off = random.Between(0.24, 0.56);
            drawn[k] = (px / length * off, py / length * off, random.Between(0.36, 0.56));
        }

        // Which way its wet side lies: its lands share it across that way (Land).
        (int wx, int wy) = Bearing.Point(random.Below(Bearing.Turn), 4096);
        double way = Math.Sqrt((double)wx * wx + (double)wy * wy);
        (wayX, wayY) = (wx / way, wy / way);
        landsAtCentre = Noise.Fbm(0, 0, seed ^ Parts.IslandLands, shape.Lands.Octaves);
        turnsAtCentre = Noise.VNoise(0, 0, seed ^ Parts.IslandLandsFine);
    }

    // Its lobes in tiles, each so many times what was drawn.
    (double X, double Y, double R)[] Sized(double size) => [.. drawn.Select(l => (l.X * size, l.Y * size, l.R * size))];

    // What says where land is: over 0 where lobes of such sizes and the fields of noise leave land at a place, the
    // more the further in. (Each field is turned out of line with the tiles, so that no shore runs dead straight
    // along a field's own grid.)
    double Summed((double X, double Y, double R)[] sized, double x, double y)
    {
        double scale = shape.Across / 2000.0, most = double.MinValue;
        foreach ((double lx, double ly, double r) in sized) most = Math.Max(most, 1 - Math.Sqrt((x - lx) * (x - lx) + (y - ly) * (y - ly)) / r);
        (int tx, int ty) = ((int)Math.Floor(x), (int)Math.Floor(y));
        (double ru, double rv) = Aslant(tx, ty, 760 * scale);
        (double bu, double bv) = Turned(tx, ty, 540 * scale);
        (double yu, double yv) = Aslant(tx, ty, 220 * scale);
        (double cu, double cv) = Turned(tx, ty, 80 * scale);
        double ragged = shape.Ragged + shape.MoreRagged * Num.Clamp((Noise.VNoise(ru, rv, seed ^ Parts.IslandRagged) - 0.35) / 0.3, 0, 1);
        double noise = 0.46 * (Noise.VNoise(bu, bv, seed ^ Parts.IslandBroad) - 0.5)
            + 0.24 * (Noise.VNoise(yu, yv, seed ^ Parts.IslandBays) - 0.5)
            + 0.10 * (Noise.VNoise(cu, cv, seed ^ Parts.IslandCoves) - 0.5);
        return most + ragged * noise - 0.10;
    }

    // How far out a field must go to hold all the land lobes of such sizes and the noise can make, in tiles each way.
    static double FarOf((double X, double Y, double R)[] sized)
    {
        double far = 0;
        foreach ((double x, double y, double r) in sized) far = Math.Max(far, Math.Max(Math.Abs(x), Math.Abs(y)) + 1.5 * r);
        return far;
    }

    // How broad the island of lobes of such sizes is, shore to shore, the broader way of across and down: the piece of
    // its land the centre lies in, looked at a large cell at a time. For making it as broad as was asked.
    int Measured((double X, double Y, double R)[] sized)
    {
        const int cell = 32;
        int across = 2 * ((int)Math.Floor(FarOf(sized) / cell) + 3);
        double first = -across / 2 * (double)cell;
        var land = new bool[across * across];
        var reached = new bool[across * across];
        for (int j = 0; j < across; j++)
            for (int i = 0; i < across; i++)
                land[j * across + i] = Summed(sized, first + (i + 0.5) * cell, first + (j + 0.5) * cell) > 0;
        var edge = new Queue<int>();
        int middle = across / 2 * across + across / 2;
        reached[middle] = true;
        edge.Enqueue(middle);
        int west = across, east = 0, north = across, south = 0;
        while (edge.Count > 0)
        {
            int at = edge.Dequeue(), i = at % across, j = at / across;
            (west, east, north, south) = (Math.Min(west, i), Math.Max(east, i), Math.Min(north, j), Math.Max(south, j));
            foreach ((int di, int dj) in Sides)
            {
                int ni = i + di, nj = j + dj, next = nj * across + ni;
                if (ni < 0 || nj < 0 || ni >= across || nj >= across || reached[next] || !land[next]) continue;
                reached[next] = true;
                edge.Enqueue(next);
            }
        }
        return (Math.Max(east - west, south - north) + 1) * cell;
    }

    /// <summary>How many times its lobes are made larger or smaller together, at the most, until it is as broad as was asked to within a few hundredths.</summary>
    const int Fittings = 4;

    /// <summary>How many tiles past its sure land round the centre (IslandShape.HomeLand) no shore comes: more than a beach is broad and a blend toward it reaches.</summary>
    const int HomeShore = 64;

    /// <summary>True for a tile so near the centre that it is land whatever the seed, with no shore near it: nothing of the coarse field is asked for it.</summary>
    public bool Home(int x, int y) => (long)x * x + (long)y * y < (long)shape.HomeLand * shape.HomeLand;

    readonly Lock working = new();

    /// <summary>
    /// Has the coarse field worked out on a quiet thread ahead of the first who asks (the window does, as a world opens): it takes a tenth of a second, and would be missed as so many frames just as somebody comes near a far land. What it comes to is the same whoever works it out;
    /// whoever asks before it is done waits for what is left of it.
    /// </summary>
    public void Foresee()
    {
        if (inland == null) Task.Run(Field);
    }

    // Works out the coarse field, once, when the shore is first asked after: a plan that looks no further than home never does.
    void Field()
    {
        if (Volatile.Read(ref inland) != null) return;
        lock (working)
            if (inland == null) Work();
    }

    void Work()
    {

        // Its lobes in tiles: all of them made larger or smaller together until the island they make with the noise is
        // as broad as was asked. The first guess is by the lobes' own breadth.
        double west = 0, east = 0, north = 0, south = 0;
        foreach ((double x, double y, double r) in drawn)
            (west, east, north, south) = (Math.Min(west, x - 0.9 * r), Math.Max(east, x + 0.9 * r), Math.Min(north, y - 0.9 * r), Math.Max(south, y + 0.9 * r));
        double size = shape.Across / Math.Max(east - west, south - north);
        for (int fitting = 0; fitting < Fittings; fitting++)
        {
            int measured = Measured(Sized(size));
            if (Math.Abs(measured - shape.Across) <= 0.03 * shape.Across) break;
            size *= 1 + 0.9 * ((double)shape.Across / measured - 1);
        }
        lobes = Sized(size);

        // The coarse field: far enough out that no land the noise can make lies past it, nor any isle.
        double own = FarOf(lobes);
        side = 2 * ((int)Math.Floor((own + IslesReach) / Cell) + 5);
        corner = -side / 2 * (double)Cell;
        var sum = new float[side * side];
        for (int j = 0; j < side; j++)
            for (int i = 0; i < side; i++)
            {
                double x = corner + (i + 0.5) * Cell, y = corner + (j + 0.5) * Cell;
                if (Math.Abs(x) > own + Cell || Math.Abs(y) > own + Cell)
                {
                    sum[j * side + i] = -1; // (nothing of the great island comes so far out)
                    continue;
                }
                // Round the centre there is land whatever the noise says, and some screens past it.
                double home = 0.5 * (1 - Math.Sqrt(x * x + y * y) / (shape.HomeLand + HomeShore));
                sum[j * side + i] = (float)Math.Max(Summed(lobes, x, y), home);
            }

        // Land is the piece of it the centre lies in; and no sea is shut inside it.
        var land = new bool[side * side];
        var edge = new Queue<int>();
        void Spread(Func<int, bool> into, bool[] reached)
        {
            while (edge.Count > 0)
            {
                int at = edge.Dequeue(), i = at % side, j = at / side;
                foreach ((int di, int dj) in Sides)
                {
                    int ni = i + di, nj = j + dj, next = nj * side + ni;
                    if (ni < 0 || nj < 0 || ni >= side || nj >= side || reached[next] || !into(next)) continue;
                    reached[next] = true;
                    edge.Enqueue(next);
                }
            }
        }
        int middle = side / 2 * side + side / 2;
        land[middle] = true;
        edge.Enqueue(middle);
        Spread(at => sum[at] > 0, land);
        var open = new bool[side * side];
        for (int k = 0; k < side; k++)
            foreach (int at in (ReadOnlySpan<int>)[k, (side - 1) * side + k, k * side, k * side + side - 1])
                if (!land[at] && !open[at])
                {
                    open[at] = true;
                    edge.Enqueue(at);
                }
        Spread(at => !land[at], open);
        int mainland = 0;
        (int left, int right, int top, int bottom) = (side, 0, side, 0);
        for (int at = 0; at < land.Length; at++)
        {
            land[at] = !open[at];
            if (!land[at]) continue;
            mainland++;
            (left, right, top, bottom) = (Math.Min(left, at % side), Math.Max(right, at % side), Math.Min(top, at / side), Math.Max(bottom, at / side));
        }
        // Its far lands grow on it; and then the isles come up out of the sea round it.
        bool[] great = [.. land];
        LayIsles(sum, land);

        // How far each cell lies from the shore. A cell at the shore begins with how far the sum's own fall puts it
        // (the sum over how steeply it falls), at most a cell; then the nearest way is carried from cell to cell, by
        // steps across, cornerwise and as a knight goes, forth and back.
        const float none = float.MaxValue / 4;
        var from = new float[side * side];
        Array.Fill(from, none);
        for (int j = 1; j < side - 1; j++)
            for (int i = 1; i < side - 1; i++)
            {
                int at = j * side + i;
                if (land[at] == land[at - 1] && land[at] == land[at + 1] && land[at] == land[at - side] && land[at] == land[at + side]) continue;
                double gx = (sum[at + 1] - sum[at - 1]) / (2.0 * Cell), gy = (sum[at + side] - sum[at - side]) / (2.0 * Cell), steep = Math.Sqrt(gx * gx + gy * gy);
                bool asSummed = (sum[at] > 0) == land[at] && steep > 1e-6;
                from[at] = (float)(asSummed ? Num.Clamp(Math.Abs(sum[at]) / steep, 0.5, Cell) : Cell / 2.0);
            }
        ReadOnlySpan<(int Di, int Dj, float Far)> steps =
        [
            (-1, 0, Cell), (0, -1, Cell), (-1, -1, Cell * 1.41421356f), (1, -1, Cell * 1.41421356f),
            (-2, -1, Cell * 2.23606798f), (2, -1, Cell * 2.23606798f), (-1, -2, Cell * 2.23606798f), (1, -2, Cell * 2.23606798f),
        ];
        for (int pass = 0; pass < 2; pass++)
            for (int n = 0; n < side * side; n++)
            {
                int at = pass == 0 ? n : side * side - 1 - n, i = at % side, j = at / side, turn = pass == 0 ? 1 : -1;
                float least = from[at];
                foreach ((int di, int dj, float step) in steps)
                {
                    int ni = i + di * turn, nj = j + dj * turn;
                    // Only from a cell of its own kind: the way to the shore does not cross it.
                    if (ni < 0 || nj < 0 || ni >= side || nj >= side || land[nj * side + ni] != land[at]) continue;
                    least = Math.Min(least, from[nj * side + ni] + step);
                }
                from[at] = least;
            }
        var signed = new float[side * side];
        int cells = 0;
        for (int at = 0; at < signed.Length; at++)
        {
            signed[at] = land[at] ? Math.Min(from[at], none) : -Math.Min(from[at], none);
            if (!land[at]) continue;
            cells = Math.Max(cells, Math.Max(Math.Abs(at % side - side / 2), Math.Abs(at / side - side / 2)) + 2);
        }
        (reach, broad) = (cells * Cell, (Math.Max(right - left, bottom - top) + 1) * Cell);

        // How much of what lies within BayCells of each cell is land: sums of sums, so each is four reads.
        var sums = new int[(side + 1) * (side + 1)];
        for (int j = 0; j < side; j++)
            for (int i = 0; i < side; i++)
                sums[(j + 1) * (side + 1) + i + 1] = (land[j * side + i] ? 1 : 0) + sums[j * (side + 1) + i + 1] + sums[(j + 1) * (side + 1) + i] - sums[j * (side + 1) + i];
        var bayed = new float[side * side];
        for (int j = 0; j < side; j++)
            for (int i = 0; i < side; i++)
            {
                int i0 = Math.Max(0, i - BayCells), j0 = Math.Max(0, j - BayCells), i1 = Math.Min(side, i + BayCells + 1), j1 = Math.Min(side, j + BayCells + 1);
                int inside = sums[j1 * (side + 1) + i1] - sums[j0 * (side + 1) + i1] - sums[j1 * (side + 1) + i0] + sums[j0 * (side + 1) + i0];
                bayed[j * side + i] = inside / (float)((2 * BayCells + 1) * (2 * BayCells + 1));
            }
        GrowFar(great, mainland, signed);
        bay = bayed;
        Volatile.Write(ref inland, signed); // (last of all: it says that the rest is there)
    }

    /// <summary>How far round a cell its land is counted for how much of a bay it lies in, in cells.</summary>
    const int BayCells = 12;

    static readonly (int, int)[] Sides = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    // A coarse field at a tile, read between the four cells round it; `past` for a tile off the field.
    double Read(float[] field, int x, int y, double past)
    {
        double u = (x + 0.5 - corner) / Cell - 0.5, v = (y + 0.5 - corner) / Cell - 0.5;
        if (u < 0 || v < 0 || u >= side - 1 || v >= side - 1) return past;
        int i = (int)u, j = (int)v, at = j * side + i;
        double a = u - i, b = v - j;
        return (field[at] * (1 - a) + field[at + 1] * a) * (1 - b) + (field[at + side] * (1 - a) + field[at + side + 1] * a) * b;
    }

    /// <summary>How far a tile lies from the shore, in tiles: inland over 0, out at sea under it. The shore itself has its small turns from two fields more, which matter only near it.</summary>
    public double Shore(int x, int y)
    {
        Field();
        double far = Read(inland!, x, y, -100000);
        if (far > Near || far < -Near) return far;
        return far + 2.4 * (Noise.Fbm(x / 23.0, y / 23.0, seed ^ Parts.IslandShore, 2) - 0.5) * 2 + 0.8 * (Noise.VNoise(x / 5.0, y / 5.0, seed ^ Parts.IslandShoreFine) - 0.5) * 2;
    }

    /// <summary>Within this many tiles of the shore its small turns are worked out; further off they move nothing that is asked.</summary>
    public const double Near = 96;

    /// <summary>
    /// True if a square of tiles, from (x, y) so many across, holds no land: it lies past the island's reach, or every
    /// place looked at in it, a few apart, lies further out at sea than any land between them could be. A plot asks, to
    /// plan nothing where there is only sea; of a square that comes near the centre nothing is looked up.
    /// </summary>
    public bool NoLand(int x, int y, int across)
    {
        long nearX = Math.Max(Math.Max(x, 0), -(x + across - 1)), nearY = Math.Max(Math.Max(y, 0), -(y + across - 1));
        if (nearX * nearX + nearY * nearY < (long)shape.HomeLand * shape.HomeLand) return false;
        Field();
        if (nearX > reach || nearY > reach) return true;
        const int apart = 32;
        for (int j = 0; j <= across; j += apart)
            for (int i = 0; i <= across; i += apart)
                if (Read(inland!, x + Math.Min(i, across - 1), y + Math.Min(j, across - 1), -100000) > -(apart * 0.75 + 6)) return false;
        return true;
    }

    /// <summary>How much of a bay a tile lies in: about a half on a straight shore, more in a bay, less on a cape.</summary>
    public double Bay(int x, int y)
    {
        Field();
        return Read(bay!, x, y, 0);
    }

    /// <summary>
    /// How broad the beach is at the shore by a tile, in tiles: broader the deeper in a bay; nothing on a cape, where rock
    /// stands in the sea, nor along the rocky stretches a field of its own marks, but for a pocket of sand here and there
    /// among the rock. Sand runs out toward rock over a few tiles, never at a line.
    /// </summary>
    public double Beach(int x, int y)
    {
        if (IsleAt(x, y) is var isle and >= 0) return shape.Isles[isle].Beach * Num.Clamp(0.2 + 1.7 * Noise.Fbm(x / 46.0, y / 46.0, seed ^ Parts.IslandBeach, 2), 0, 1.6);
        double bayed = Bay(x, y);
        // How much of a beach's own breadth the shore has here: all of it in a bay, none on a cape or a rocky stretch.
        double sandy = Num.Clamp((bayed - Cape) / 0.06, 0, 1);
        if (sandy > 0 && bayed < DeepBay)
        {
            double rocky = Noise.Fbm(x / 170.0, y / 170.0, seed ^ Parts.IslandRocky, 2);
            sandy = Math.Min(sandy, Math.Max(Num.Clamp((rocky - shape.Rocky) / 0.03, 0, 1), Num.Clamp((bayed - (DeepBay - 0.05)) / 0.05, 0, 1)));
        }
        double broad = sandy <= 0 ? 0 : sandy * Math.Max(0, shape.Beach + shape.BayBeach * Num.Clamp(bayed - 0.46, 0, 0.4) + 5 * (Noise.Fbm(x / 60.0, y / 60.0, seed ^ Parts.IslandBeach, 2) - 0.5));
        if (sandy >= 1) return broad;
        // Among the rock, a pocket of sand: broadest at its middle, nothing at its ends.
        double pocket = Noise.Fbm(x / 34.0, y / 34.0, seed ^ Parts.IslandSand, 2);
        return Math.Max(broad, shape.PocketBeach * Num.Clamp((pocket - shape.SandPockets) / 0.10, 0, 1));
    }

    /// <summary>How many tiles in from the water, or from a beach's back, the coast's own rock goes at a tile (decision 0163): between the shape's least and most, by a field.</summary>
    public double RockDeep(int x, int y) => shape.RockLeast + (shape.RockMost - shape.RockLeast) * Noise.Fbm(x / 21.0, y / 21.0, seed ^ Parts.IslandRock, 2);

    /// <summary>
    /// True if rock of the coast stands in the sea at a tile so many tiles out from a shore with no beach: in small groups, more of them the nearer the shore, none at the water's very edge, so that
    /// there is a way to wade between rock and land.
    /// </summary>
    public bool Stack(int x, int y, double far) =>
        far > 1.2 && far <= shape.RockOut && 0.7 * Noise.VNoise(x / 4.5, y / 4.5, seed ^ Parts.IslandStacks) + 0.3 * Noise.VNoise(x / 11.0, y / 11.0, seed ^ Parts.IslandStacksBroad) > 0.60 + 0.02 * far;

    /// <summary>Under this much of a bay a shore is a cape, with no beach of its own; over the other it is a bay deep enough that sand lies all along it.</summary>
    const double Cape = 0.36, DeepBay = 0.56;

    /// <summary>How far out from the shore the shallows go by a tile, in tiles: broader in a bay, and wandering.</summary>
    public double Shallows(int x, int y) =>
        Math.Max(4, shape.Sea[0].To + shape.BayShallows * Num.Clamp(Bay(x, y) - 0.40, 0, 0.4) + 7 * (Noise.Fbm(x / 70.0, y / 70.0, seed ^ Parts.IslandShallows, 2) - 0.5));

    /// <summary>How far an edge between two kinds of sea is moved at a tile, in tiles, out or in.</summary>
    public double SeaWander(int x, int y) => 3 * (Noise.Fbm(x / 44.0, y / 44.0, seed ^ Parts.IslandSea, 2) - 0.5);

    /// <summary>
    /// Where a tile lies between the island's dry side and its wet one, from 0 to 1, by which its lands share it: how
    /// many tiles it lies along the island's own way across, from a line through the centre, and how far the border
    /// wanders there, as a share of the island's breadth. At the centre it is a half, and the wander is counted from
    /// what it is there and held back near it: the border goes by home, and each land lies to a side of it there.
    /// The last few tiles of its wander, from rock to rock, are given (Ragged), since a pocket's edge has them too.
    /// </summary>
    public double Land(int x, int y, double ragged)
    {
        double across = x * wayX + y * wayY;
        (double u, double v) = Turned(x, y, shape.Lands.Scale);
        (double fu, double fv) = Aslant(x, y, LandsTurnsScale);
        double wander = shape.LandsWander * (Noise.Fbm(u, v, seed ^ Parts.IslandLands, shape.Lands.Octaves) - landsAtCentre)
            + shape.LandsTurns * (Noise.VNoise(fu, fv, seed ^ Parts.IslandLandsFine) - turnsAtCentre);
        double off = Math.Sqrt((double)x * x + (double)y * y);
        double folds = 0, folded = Num.Clamp((off - FoldsFrom) / FoldsFrom, 0, 1);
        if (folded > 0)
        {
            (double cu, double cv) = Turned(x, y, FoldsScale);
            folds = folded * shape.LandsFolds * (Noise.Fbm(cu, cv, seed ^ Parts.IslandFolds, 2) - 0.5);
        }
        return Num.Clamp(0.5 + (across + wander * Math.Min(1, off / LandsStraightWithin) + folds + ragged) / shape.Across, 0, 1);
    }

    /// <summary>How many tiles a border between lands is moved at a tile, either way, from rock to rock: so that it is nowhere a line.</summary>
    public double Ragged(int x, int y) => shape.LandsRagged * (Noise.Fbm(x / LandsRaggedScale, y / LandsRaggedScale, seed ^ Parts.IslandLandsRagged, 2) - 0.5);

    // A tile's place in a field of a scale, the field turned out of line with the tiles: a field of noise runs level
    // along the lines of its own grid, and a border that followed one for a stretch would run dead straight across or
    // down. Turned by a whole-number triangle (3, 4, 5; and 5, 12, 13 for Aslant), so the sums are exact; the centre stays the centre.
    static (double U, double V) Turned(int x, int y, double scale) => ((4.0 * x + 3.0 * y) / (5 * scale), (4.0 * y - 3.0 * x) / (5 * scale));
    static (double U, double V) Aslant(int x, int y, double scale) => ((12.0 * x - 5.0 * y) / (13 * scale), (12.0 * y + 5.0 * x) / (13 * scale));

    /// <summary>
    /// The scale of the border's finer turns, in tiles, and of its turns from rock to rock; and within this many tiles of
    /// the centre it wanders less, the nearer the less: so that each land has a good part of what lies round home.
    /// </summary>
    const double LandsTurnsScale = 240, LandsRaggedScale = 15, LandsStraightWithin = 800;

    /// <summary>The scale of its folds, and how many tiles from the centre they begin: over as many again they come to their own. So each of the two ways out of the first area leads into a land of its own.</summary>
    const double FoldsScale = 104, FoldsFrom = 130;

    /// <summary>
    /// How fast the lands' border is come nearer to at a tile, as a share of what Land says of it: Land counts the wander of a border as well as the way across,
    /// so a tile that it says is ninety tiles off may be thirty. From how Land changes over some tiles east and south.
    /// </summary>
    public double Steep(int x, int y)
    {
        const int step = 9;
        double here = Land(x, y, 0), east = Land(x + step, y, 0) - here, south = Land(x, y + step, 0) - here;
        return Num.Clamp(Math.Sqrt(east * east + south * south) * shape.Across / step, 0.7, SteepMost);
    }

    /// <summary>The most Steep says.</summary>
    public const double SteepMost = 7;

    /// <summary>Half the breadth of the belt in which two lands lie strewn in each other, by a tile, in tiles (decision 0173).</summary>
    public double HalfBelt(int x, int y)
    {
        (double u, double v) = Aslant(x, y, 130);
        double broad = Num.Clamp(0.5 + 1.4 * (Noise.VNoise(u, v, seed ^ Parts.MeetingBroad) - 0.5), 0, 1);
        return (shape.BeltLeast + (shape.BeltMost - shape.BeltLeast) * broad) / 2;
    }

    /// <summary>How much Land changes over a tile across the island's own way: so a share of it tells how many tiles off a border lies.</summary>
    public double LandsFall => 1.0 / shape.Across;

    /// <summary>
    /// How far inside a pocket a tile lies, in tiles (over 0), or how far off the nearest one (under it): here and there
    /// a little of one land lies far inside the other, where a field of its own is over PocketOver.
    /// </summary>
    public double Pocket(int x, int y)
    {
        (double u, double v) = Aslant(x, y, PocketScale);
        double pocket = (Noise.Fbm(u, v, seed ^ Parts.IslandPockets, 2) - PocketOver) / PocketFall;
        // None near home: there each land keeps to its side, whole, with room for what a world has a set number of. A
        // pocket that lies across that line is as much smaller as it lies inside it.
        long near2 = (long)x * x + (long)y * y;
        return near2 >= (long)PocketsFrom * PocketsFrom ? pocket : pocket - (PocketsFrom - Math.Sqrt(near2));
    }

    /// <summary>Within this many tiles of the centre there are no pockets: past the island's sure land, where its great places stand.</summary>
    const int PocketsFrom = 200;

    /// <summary>
    /// The pockets' field: its scale in tiles; over this much of it a tile is in a pocket (a field of two octaves is,
    /// over about a twelfth of the ground); and about how much it changes over a tile.
    /// </summary>
    const double PocketScale = 96, PocketOver = 0.72, PocketFall = 0.006;

    /// <summary>
    /// A tile for which something holds, looked for cell by cell in squares growing out from the centre: the nearest
    /// such cell's middle, to within a cell. Nothing if no cell of the field has one.
    /// </summary>
    public (int X, int Y)? Seek(Func<int, int, bool> holds, int step = 2)
    {
        Field();
        for (int r = 0; r < side / 2; r += step)
            for (int j = -r; j <= r; j += step)
                for (int i = -r; i <= r; i += step)
                {
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) != r) continue;
                    int x = i * Cell + Cell / 2, y = j * Cell + Cell / 2;
                    if (holds(x, y)) return (x, y);
                }
        return null;
    }

    /// <summary>
    /// The land cell, of those looked at a few apart, for which a depth is greatest (over 0): its middle. For the middle
    /// of a land (BiomeMap.MiddlesOf), by how far in from its edges a cell lies.
    /// </summary>
    public (int X, int Y)? Deepest(Func<int, int, double> depth, int step = 3)
    {
        Field();
        (int X, int Y)? best = null;
        double most = 0;
        for (int j = 0; j < side; j += step)
            for (int i = 0; i < side; i += step)
            {
                if (inland![j * side + i] <= 0) continue;
                int x = (int)(corner + (i + 0.5) * Cell), y = (int)(corner + (j + 0.5) * Cell);
                double d = depth(x, y);
                if (d > most) (best, most) = ((x, y), d);
            }
        return best;
    }
}
