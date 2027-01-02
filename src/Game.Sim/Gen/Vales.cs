// The valleys of an island (decision 0165; Content's ValeShape has the numbers, ValeKinds what one is made of in each land): ways nobody built, open to the sky, walked out of the seed.
//
// Each is a line laid a step at a time from where it begins. It keeps its way, turning a little at every step by a soft field, so that it winds; near the shore it turns toward the water; and it is as broad at each step as
// another soft field says, now narrow and now a dell, closing at its ends. One begins where each key place's way out of home ends, heading away from the middle of the world. The rest begin by chance, one to a square of the
// island at the most, somewhere in it, heading any way; of those begun some way in from the shore, some make for the sea and come out on a beach.
//
// What lies within the island's sure land round home (IslandShape.HomeLand) is laid without asking where the shore is, as everything there is; and no valley crosses the edge of that land, from either side, so a tile asks only
// for the valleys of its own side. Past it they are laid a square's surroundings at a time, when a tile there is first asked after: a valley is no longer than so many squares, so a tile's are those begun in the squares round
// its own, and whichever tile asks first they are the same.
//
// A tile asks how deep in a valley it lies (At): over 0 under its sky, the more the nearer its middle line; a little under 0 in its rim. The pass (Apply: after the ways, before the pits; ChunkGen.cs) opens the tile onto
// the valley's ground, wears its way bare along the middle, and lays what the tile's plot strewed over it (Plot.Vale, Forms/ValeStrewing.cs).
//
// Only + − × ÷ and square roots: a turn is a step across the way it goes, the way then made a tile long again, never an angle. Nothing here is saved: it is the seed's.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class Vales
{
    /// <summary>The squares its lines are kept by for asking, in tiles a side.</summary>
    const int Bucket = 32;

    /// <summary>How far a valley's edge is moved by the wander every chamber's edge is moved by, as a share of it; and how far past a line's breadth its tiles may lie at the most (its rim, and that).</summary>
    public const double EdgeWanders = 0.8;
    const double Reaches = 6;

    /// <summary>How far from its sky, once its edge has wandered as it does, a valley can still be told of a tile whatever that edge does there.</summary>
    public const double TellsTo = Reaches - EdgeWanders * Ways.MostWander;

    /// <summary>Within this many tiles of its middle line a valley's way may be worn bare, and within so many nothing is strewn: the way down it is clear.</summary>
    public const double WayHalf = 0.78, WayClear = 1.6;

    readonly Plan plan;
    readonly ValeShape shape;
    readonly Island island;
    readonly int seed, around;
    readonly double band, bandEdge, innerTo, outerFrom;
    readonly long sure;
    readonly List<Line> lines = [];
    readonly Dictionary<long, List<int>> buckets = [];
    readonly HashSet<long> squares = [], rounds = [];
    bool home;

    // A piece of a valley's line, from one of its points to the next: where each lies and how broad the valley is there, from its middle to the edge of its sky.
    readonly record struct Line(float X0, float Y0, float H0, float X1, float Y1, float H1);

    /// <summary>How many valleys have been laid so far, and how many of them come out by the sea: for tests, and for what is printed of an island.</summary>
    public int Laid { get; private set; }
    public int ToTheSea { get; private set; }

    /// <summary>The points of every valley laid so far, each with how broad it is there: for tests and for the map of a seed. Their order is the order they were asked for in, which decides nothing.</summary>
    public IReadOnlyList<IReadOnlyList<(double X, double Y, double Half)>> Walked => walked;
    readonly List<IReadOnlyList<(double X, double Y, double Half)>> walked = [];

    public Vales(Plan plan, int zone)
    {
        ZoneRule z = plan.Rules.Zones[zone];
        IslandShape of = z.Kind.Island!;
        (this.plan, shape, island, seed) = (plan, of.Vales!, plan.Map.Island!, plan.Seed);
        bandEdge = z.Inner + WorldShape.Warp;
        band = bandEdge + shape.OffTheBand;
        (innerTo, outerFrom) = (of.HomeLand - shape.OffHomeLand, of.HomeLand + shape.OffHomeLand);
        // Nearer the middle of the world than this no valley begun past the sure land comes within asking: such a tile asks only after those begun within it, and so never where the shore is.
        double within = outerFrom - shape.HalfMost - Reaches;
        sure = (long)(within * within);
        // A valley begun in a square reaches no further from it than its length and its breadth: so many squares.
        around = (Math.Max(shape.LengthMost, shape.LengthToSea) + (int)shape.HalfMost + (int)Reaches) / shape.Square + 1;
    }

    static long Key(int a, int b) => ((long)a << 32) | (uint)b;

    /// <summary>How deep in a valley a tile lies, and how far from the nearest valley's middle line; ValeAt.None for a tile none is near.</summary>
    public ValeAt At(int x, int y)
    {
        if ((long)x * x + (long)y * y < sure) LayHome();
        else Round(Num.FloorDiv(x, shape.Square), Num.FloorDiv(y, shape.Square));
        if (!buckets.TryGetValue(Key(Num.FloorDiv(x, Bucket), Num.FloorDiv(y, Bucket)), out List<int>? near)) return ValeAt.None;
        double best = -1e9, mid = 1e9, px = x + 0.5, py = y + 0.5;
        foreach (int i in near)
        {
            Line l = lines[i];
            double ax = l.X1 - l.X0, ay = l.Y1 - l.Y0, length2 = ax * ax + ay * ay;
            double t = length2 <= 0 ? 0 : Num.Clamp(((px - l.X0) * ax + (py - l.Y0) * ay) / length2, 0, 1);
            double nx = l.X0 + ax * t - px, ny = l.Y0 + ay * t - py, far = Math.Sqrt(nx * nx + ny * ny), deep = l.H0 + (l.H1 - l.H0) * t - far;
            // (Each of its own line: where two valleys run into one another, the deepest sky is one's and the nearest middle may be the other's.)
            (best, mid) = (Math.Max(best, deep), Math.Min(mid, far));
        }
        // (Further than this from any valley's sky a tile is told nothing, whatever lines its square happens to hold: so what one tile is told never depends on what was asked before.)
        return best <= -Reaches ? ValeAt.None : new ValeAt(best, mid);
    }

    /// <summary>
    /// How far a place lies from the sky of the nearest valley, in tiles, before its edge wanders; `within` if none comes so near. Every valley that may is laid first, whatever has been asked before.
    /// </summary>
    public double FarFrom(double x, double y, double within)
    {
        // (In the sure land round home that is those begun there, and no other comes so near one that asks: Masses keeps off the edge of that land as valleys do.)
        double edge = (innerTo + outerFrom) / 2;
        int half = shape.Square / 2;
        if (x * x + y * y < edge * edge) LayHome();
        else for (double dy = -within; ; dy = Math.Min(within, dy + half))
        {
            for (double dx = -within; ; dx = Math.Min(within, dx + half))
            {
                At((int)Math.Floor(x + dx), (int)Math.Floor(y + dy));
                if (dx >= within) break;
            }
            if (dy >= within) break;
        }
        double nearest = within;
        for (int by = Num.FloorDiv((int)Math.Floor(y - within), Bucket); by <= Num.FloorDiv((int)Math.Floor(y + within), Bucket); by++)
            for (int bx = Num.FloorDiv((int)Math.Floor(x - within), Bucket); bx <= Num.FloorDiv((int)Math.Floor(x + within), Bucket); bx++)
            {
                if (!buckets.TryGetValue(Key(bx, by), out List<int>? near)) continue;
                foreach (int i in near)
                {
                    Line l = lines[i];
                    nearest = Math.Min(nearest, Ways.FromSegment(x, y, l.X0, l.Y0, l.X1, l.Y1) - Math.Max(l.H0, l.H1));
                }
            }
        return nearest;
    }

    /// <summary>How far round a place the nearest valley is looked for (Nearest), in tiles.</summary>
    public const int Seeks = 512;

    /// <summary>
    /// The tile of a valley's middle line nearest a place, within Seeks tiles of it, where the valley is as broad as valleys are; nothing if none comes so near. For the console, which may not go by what happens
    /// to have been asked before: every valley that comes so near is laid first.
    /// </summary>
    public (int X, int Y)? Nearest(int x, int y)
    {
        for (int j = -Seeks; j <= Seeks; j += shape.Square)
            for (int i = -Seeks; i <= Seeks; i += shape.Square) At(x + i, y + j);
        (int X, int Y)? nearest = null;
        double least = (double)Seeks * Seeks;
        foreach (IReadOnlyList<(double X, double Y, double Half)> line in walked)
            foreach ((double lx, double ly, double half) in line)
            {
                double far = (lx - x - 0.5) * (lx - x - 0.5) + (ly - y - 0.5) * (ly - y - 0.5);
                if (half < shape.HalfLeast || far > least || (far == least && nearest != null)) continue;
                // (A far land and an isle have no valleys: the line is walked there all the same, and nothing is laid along it, decision 0271.)
                (int tx, int ty) = ((int)Math.Floor(lx), (int)Math.Floor(ly));
                if (plan.Rules.Biomes[plan.Map.At(tx, ty).Biome].Vale == null) continue;
                (nearest, least) = ((tx, ty), far);
            }
        return nearest;
    }

    /// <summary>True if a valley may come within a few tiles of a square of tiles from (x, y), so many across: a plot asks, to strew nothing where none is.</summary>
    public bool Near(int x, int y, int across)
    {
        // (Whatever any tile of the square would ask for is laid first: its corners ask, and a place every half square of the island between them.)
        for (int j = 0; j < across + shape.Square / 2; j += shape.Square / 2)
            for (int i = 0; i < across + shape.Square / 2; i += shape.Square / 2)
                At(x + Math.Min(i, across - 1), y + Math.Min(j, across - 1));
        for (int by = Num.FloorDiv(y, Bucket); by <= Num.FloorDiv(y + across - 1, Bucket); by++)
            for (int bx = Num.FloorDiv(x, Bucket); bx <= Num.FloorDiv(x + across - 1, Bucket); bx++)
                if (buckets.ContainsKey(Key(bx, by))) return true;
        return false;
    }

    // The valleys of the island's sure land: one from each key place's way out, and those of the squares that begin one there. Laid once, with nothing asked of the shore.
    void LayHome()
    {
        if (home) return;
        home = true;
        IReadOnlyList<Key> keys = plan.Keys;
        for (int k = 0; k < keys.Count; k++)
        {
            (int ex, int ey) = keys[k].End;
            double far = Math.Sqrt((double)ex * ex + (double)ey * ey);
            if (far < 1) continue;
            var random = new Mulberry32(Hash.Mix(Hash.Mix(seed, Parts.ValeGates), k));
            Walk(0x6A7E + k, ex + 0.5, ey + 0.5, ex / far, ey / far, random.Between(shape.GateLeast, shape.GateMost), inner: true, toSea: false, fromAWay: true);
        }
        int reach = (int)innerTo / shape.Square + 1;
        for (int sy = -reach - 1; sy <= reach; sy++)
            for (int sx = -reach - 1; sx <= reach; sx++) Square(sx, sy, homeOnly: true);
    }

    // The valleys a tile of a square past the sure land may lie in: those begun in the squares round it, as far as one reaches.
    void Round(int sx, int sy)
    {
        if (!rounds.Add(Key(sx, sy))) return;
        LayHome();
        for (int j = -around; j <= around; j++)
            for (int i = -around; i <= around; i++) Square(sx + i, sy + j, homeOnly: false);
    }

    // A square of the island: whether a valley begins in it, and if so the valley, laid once. With homeOnly, only if it begins within the sure land: any other is laid when the shore may be asked after.
    void Square(int sx, int sy, bool homeOnly)
    {
        long key = Key(sx, sy);
        if (squares.Contains(key)) return;
        if (Hash.Below(sx, sy, seed ^ Parts.ValeSquares, 100) >= shape.Chance)
        {
            squares.Add(key);
            return;
        }
        double x = (sx + Hash.Hash2(sx, sy, seed ^ Parts.ValeBeginsX)) * shape.Square, y = (sy + Hash.Hash2(sx, sy, seed ^ Parts.ValeBeginsY)) * shape.Square, from = Math.Sqrt(x * x + y * y);
        bool inner = from < innerTo - shape.HalfMost - Reaches, outer = from > outerFrom + shape.HalfMost + Reaches;
        if (outer && homeOnly) return;
        squares.Add(key);
        if ((!inner && !outer) || from < band + shape.HalfMost + Reaches) return;
        (int wx, int wy) = Bearing.Point(Hash.Below(sx, sy, seed ^ Parts.ValeWay, Bearing.Turn), 4096);
        double way = Math.Sqrt((double)wx * wx + (double)wy * wy);
        int length = shape.LengthLeast + Hash.Below(sx, sy, seed ^ Parts.ValeLength, shape.LengthMost - shape.LengthLeast + 1), id = (int)(Hash.Bits(sx, sy, seed ^ Parts.ValeSquares) >> 12);
        bool toSea = false;
        if (outer)
        {
            // Begun on land, well off any beach; and of those begun some way in from the shore, some make for the sea.
            (int tx, int ty) = ((int)Math.Floor(x), (int)Math.Floor(y));
            double shore = island.Shore(tx, ty);
            if (shore - island.Beach(tx, ty) < shape.HalfMost + Reaches + 4) return;
            toSea = shore >= shape.SeaFrom && shore <= shape.SeaTo && Hash.Below(sx, sy, seed ^ Parts.ValeToSea, 100) < shape.SeaChance;
            if (toSea) length = shape.LengthToSea;
        }
        Walk(id, x, y, wx / way, wy / way, length, inner, toSea, fromAWay: false);
    }

    // Walks a valley out from a place, a way, for a length; and lays it, if it is long enough to be one.
    void Walk(int id, double x, double y, double dx, double dy, int length, bool inner, bool toSea, bool fromAWay)
    {
        var points = new List<(double X, double Y)> { (x, y) };
        bool atTheSea = false;
        for (int k = 0; k < length / shape.Step && !atTheSea; k++)
        {
            // It turns a little, by a soft field over the place: across the way it goes, by so much of a step.
            double turn = shape.Turn * 2 * (Noise.VNoise(x / shape.Winds + id * 0.37, y / shape.Winds - id * 0.21, seed ^ Parts.ValeTurns) - 0.5);
            (dx, dy) = (dx - turn * dy, dy + turn * dx);
            if (fromAWay)
            {
                // The one from a gate leads away from home.
                double out_ = Math.Sqrt(x * x + y * y);
                (dx, dy) = (dx + shape.GatePull * x / out_, dy + shape.GatePull * y / out_);
            }
            if (!inner)
            {
                // And toward the water, if it makes for the sea or the sea is near: the way the shore lies is the way the land falls away fastest.
                (int tx, int ty) = ((int)Math.Floor(x), (int)Math.Floor(y));
                double shore = island.Shore(tx, ty);
                if (toSea || shore < shape.Near)
                {
                    const int apart = 8;
                    double gx = island.Shore(tx + apart, ty) - island.Shore(tx - apart, ty), gy = island.Shore(tx, ty + apart) - island.Shore(tx, ty - apart), g = Math.Sqrt(gx * gx + gy * gy);
                    double pull = toSea ? shape.SeaPull : shape.NearPull;
                    if (g > 1e-9) (dx, dy) = (dx - pull * gx / g, dy - pull * gy / g);
                }
            }
            double long_ = Math.Sqrt(dx * dx + dy * dy);
            (dx, dy) = (dx / long_, dy / long_);
            double nx = x + dx * shape.Step, ny = y + dy * shape.Step, from = Math.Sqrt(nx * nx + ny * ny);
            // It stops short of the band round home (the one from a gate, which begins at the band, only at the band itself), and of the edge of the sure land, from either side.
            if (from < (fromAWay ? bandEdge : band + shape.HalfMost) || (inner ? from > innerTo : from < outerFrom)) break;
            if (!inner)
            {
                // At a beach, or at the water of a shore with none, it has come out by the sea: its last step ends there.
                (int tx, int ty) = ((int)Math.Floor(nx), (int)Math.Floor(ny));
                double shore = island.Shore(tx, ty);
                if (shore < 1) break;
                atTheSea = shore - island.Beach(tx, ty) < 2;
            }
            (x, y) = (nx, ny);
            points.Add((x, y));
        }
        if (points.Count < shape.FewestSteps) return;

        // How broad it is at each of its points: a gorge for a stretch and a dell for a stretch, by a soft field along it; closing at its ends, but for an end that comes out on a beach or begins at a way out of home.
        var all = new (double X, double Y, double Half)[points.Count];
        for (int k = 0; k < points.Count; k++)
        {
            double field = Noise.VNoise(k / shape.Swells + id * 0.731, id * 0.173 + 0.5, seed ^ Parts.ValeBroad);
            double t = Num.Clamp((field - shape.Gorge) / (0.84 - shape.Gorge), 0, 1), half = shape.HalfLeast + (shape.HalfMost - shape.HalfLeast) * t * t;
            double begins = fromAWay ? 1 : Math.Min(1, (k + 0.6) / 3.0), ends = atTheSea ? 1 : Math.Min(1, (points.Count - 1 - k + 0.6) / 3.0);
            all[k] = (points[k].X, points[k].Y, Math.Max(0.9, half * Math.Min(begins, ends)));
        }
        for (int k = 0; k + 1 < all.Length; k++)
        {
            var line = new Line((float)all[k].X, (float)all[k].Y, (float)all[k].Half, (float)all[k + 1].X, (float)all[k + 1].Y, (float)all[k + 1].Half);
            double pad = Math.Max(line.H0, line.H1) + Reaches;
            int index = lines.Count;
            lines.Add(line);
            for (int by = Num.FloorDiv((int)Math.Floor(Math.Min(line.Y0, line.Y1) - pad), Bucket); by <= Num.FloorDiv((int)Math.Floor(Math.Max(line.Y0, line.Y1) + pad), Bucket); by++)
                for (int bx = Num.FloorDiv((int)Math.Floor(Math.Min(line.X0, line.X1) - pad), Bucket); bx <= Num.FloorDiv((int)Math.Floor(Math.Max(line.X0, line.X1) + pad), Bucket); bx++)
                {
                    if (!buckets.TryGetValue(Key(bx, by), out List<int>? list)) buckets[Key(bx, by)] = list = [];
                    list.Add(index);
                }
        }
        walked.Add(all);
        Laid++;
        if (atTheSea) ToTheSea++;
    }

    /// <summary>How deep in a valley of a land's kind a tile lies once its edge has wandered as it does there: over 0 under its sky, down to minus the kind's rim at its edge; and nothing for a tile that is in none.</summary>
    public (double Deep, double Mid)? In(ValeRule kind, int x, int y)
    {
        ValeAt at = At(x, y);
        if (at.Deep <= -kind.Rim - EdgeWanders * Ways.MostWander) return null;
        if (kind.Sandy && plan.Map.OffSand(x, y)) return null; // (one of sand ends short of the snow)
        double deep = at.Deep + EdgeWanders * Ways.Wander(plan, x, y);
        return deep <= -kind.Rim ? null : (deep, at.Mid);
    }

    /// <summary>How far past the edge of a valley of a land's kind a tile lies, in tiles, once that edge has wandered as it does there: over 0 outside it; and nothing for a tile inside one, or one no valley is near.</summary>
    public double? Past(ValeRule kind, int x, int y)
    {
        double deep = At(x, y).Deep;
        if (deep <= -Reaches || kind.Sandy && plan.Map.OffSand(x, y)) return null;
        double past = -kind.Rim - deep - EdgeWanders * Ways.Wander(plan, x, y);
        return past >= 0 ? past : null;
    }

    /// <summary>
    /// Generation's pass for the valleys, after the ways and before the pits: a tile of an island's land that lies in a valley is open ground of its land's kind of valley, whatever the cave or a way made of it; its way is
    /// worn bare along its middle; and what its plot strewed over it is laid. No pit is dug in it and nothing lies loose in it.
    /// </summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (cell.Closing || cell.Biome.Zone == 0 || plan.Rules.Biomes[cell.Biome.Biome].Vale is not { } kind || plan.Vales is not { } vales) return;
        if (vales.In(kind, x, y) is not var (deep, mid)) return;
        ushort ground = kind.Grounds[kind.BandAt(deep)], thing = Tiles.None;
        // What its plot laid there: a patch or a pool in place of the valley's own ground, and what stands or lies. Where a way was planned (a passage, a hollow, the zone's own), nothing of it is in the way: no water
        // there, and nothing that stops feet; and a thing that lies over tiles in a row, a log, lies whole or not at all, so it is left out if a way was planned on any tile of it.
        if (plan.Plots.At(Plots.Of(x), Plots.Of(y)).Vale is { } stamp)
        {
            (ushort laid, ushort stands) = stamp.At(x, y);
            bool water = laid != Tiles.None && Tiles.NoFooting(laid), stops = stands != Tiles.None && Tiles.Of(stands).Blocks, inTheWay = cell.Planned && (water || stops);
            if (!inTheWay && stops && Tiles.Of(stands).Piece is >= 0 and var piece)
                for (int i = 0, west = x - piece; i < 3 && !inTheWay; i++)
                {
                    if (i == piece || Plots.Of(west + i) != Plots.Of(x)) continue;
                    ushort other = stamp.At(west + i, y).Object;
                    if (other == Tiles.None || Tiles.Of(other).Piece != i) break;
                    inTheWay = PlannedAt(plan, west + i, y);
                }
            if (!inTheWay)
            {
                if (laid != Tiles.None) ground = laid;
                thing = stands;
            }
        }
        // Its way: the ground under its sky worn bare along its middle, for stretches, where nothing was laid.
        if (thing == Tiles.None && ground == kind.Sky && kind.Way != Tiles.None && mid < WayHalf && Worn(plan, kind, x, y)) ground = kind.Way;
        cell.OpenOnto(ground);
        (cell.Planned, cell.Vale, cell.Object) = (true, true, thing);
    }

    // True if a way was planned at a tile: the passes up to the ways, worked out for it alone.
    static bool PlannedAt(Plan plan, int x, int y)
    {
        var cell = new Cell { Biome = plan.Map.At(x, y) };
        Cave.Apply(plan, x, y, ref cell);
        Ways.Apply(plan, x, y, ref cell);
        return cell.Planned;
    }

    // True where a valley's way is worn bare at a tile along its middle: for stretches, by a soft field.
    static bool Worn(Plan plan, ValeRule kind, int x, int y) => Noise.VNoise(x / 7.0, y / 7.0, plan.Seed ^ Parts.ValeWorn) < kind.Kind.WayShare;
}
