// Grottos (decision 0169; the owner, 27 December 2026: "Chests ideally not under water? Maybe in those grottos, places where it makes sense etc."): small rooms of sand in the rock behind a beach, each with a chest somebody left there. A pass of generation between what is laid and what the sea has brought (ChunkGen.cs).
//
// One is a room some ten tiles across, round and uneven, closed all about by the coast's own rock, whatever caves lie beside it; a way two tiles broad winds from it down to the beach, and comes out there as a cave's mouth. Across some of those ways rock has fallen: what one sees from the beach is a pocket of sand with a wall at its end, and a pick opens it. Part of its roof has
// fallen in, so that the day comes down into the middle of it; under that is a pool, or it is dry and casks stand about. The chest stands with its back to the north wall, where one sees it from the door.
//
// The shore is told in squares, one in so many with a grotto, and which, where and how is a matter of the seed and the square alone, whichever tile asks first (as Washed is). All of one lies inside its square, so a tile asks one square and no more. What is known of a square is kept with the plan: never saved, never gone through in turn.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class Grottos
{
    /// <summary>How many tiles a square is across; how many of a hundred have a grotto if there is room; how many of a hundred grottos rock has shut, and how many have a pool; and how often a square looks for a place.</summary>
    public const int Across = 96, Share = 34, ShutShare = 60, PoolShare = 60, Looks = 480, Digs = 30;

    /// <summary>How many tiles of its walls may be missing, where ways somebody planned go in and out of it: more, and it is a crossroads and no grotto.</summary>
    const int MostOpen = 24;

    const int Box = Grotto.Box, Half = Box / 2;

    readonly Plan plan;
    readonly Island island;
    readonly int strand;
    readonly ushort rock, sand, open;
    readonly Dictionary<(int, int), Grotto?> known = [];
    readonly Dictionary<(int, int), GrottoLook> looks = [];
    (int X, int Y) lastSquare = (int.MinValue, 0);
    Grotto? last;

    /// <summary>The grottos of an island's shore; nothing for a world that is none, or whose coast has no rock of its own.</summary>
    public static Grottos? Of(Plan plan)
    {
        ZoneRule? zone = plan.Rules.Zones.FirstOrDefault(z => z.Kind.Island != null);
        return zone == null || zone.CoastWall == Tiles.None || plan.Map.Island is not { } island ? null : new Grottos(plan, zone, island);
    }

    Grottos(Plan plan, ZoneRule zone, Island island) =>
        (this.plan, this.island, strand, rock, sand, open) = (plan, island, zone.Strand, zone.CoastWall, zone.CoastGround, plan.Rules.Biomes[zone.Strand].Ground);

    /// <summary>The square a tile lies in.</summary>
    public static (int X, int Y) SquareOf(int x, int y) => (Num.FloorDiv(x, Across), Num.FloorDiv(y, Across));

    /// <summary>The grotto of a square; nothing for most.</summary>
    public Grotto? In(int gx, int gy)
    {
        if (lastSquare == (gx, gy)) return last;
        if (!known.TryGetValue((gx, gy), out Grotto? grotto))
        {
            if (Drawn(gx, gy) && AtTheShore(gx, gy))
            {
                while (!Further(gx, gy)) { }
                grotto = known[(gx, gy)];
            }
            else known[(gx, gy)] = null;
        }
        (lastSquare, last) = ((gx, gy), grotto);
        return grotto;
    }

    /// <summary>
    /// Goes on a little with a square that is wanted (Wants): it digs one more in thought at the most, which is a small part of a tick. True once it is told whether there is one, and then In gives it at once. Whether a
    /// square is looked at so, a little at a time, or all at once, it has the same grotto.
    /// </summary>
    public bool Further(int gx, int gy)
    {
        if (!looks.TryGetValue((gx, gy), out GrottoLook? look))
            looks[(gx, gy)] = look = new GrottoLook { Chance = new Mulberry32(Hash.Bits(gx, gy, plan.Seed ^ Parts.GrottoWhere)), Digs = Digs, Asked = new byte[Across * Across] };
        if (!Seek(gx, gy, look)) return false;
        looks.Remove((gx, gy));
        known[(gx, gy)] = look.Best;
        return true;
    }

    /// <summary>The letter of the grotto a tile is of (Grotto); a space where there is none.</summary>
    public char At(int x, int y)
    {
        if (island.Home(x, y)) return ' ';
        (int gx, int gy) = SquareOf(x, y);
        return In(gx, gy)?.At(x, y) ?? ' ';
    }

    /// <summary>True for a square nobody has asked for yet and that it will take some work to tell of: it is to have a grotto, if there is room, and lies at the shore. For whoever plans ahead (Game.Sim's Generation).</summary>
    public bool Wants(int gx, int gy) => !known.ContainsKey((gx, gy)) && Drawn(gx, gy) && AtTheShore(gx, gy);

    /// <summary>The box of tiles all that is asked of a square lies in, and how the plots reach over it: the plots that are to be there first.</summary>
    public static (int Px0, int Py0, int Px1, int Py1) PlotsOf(int gx, int gy) =>
        (Plots.Of(gx * Across - Plots.Reach), Plots.Of(gy * Across - Plots.Reach), Plots.Of((gx + 1) * Across - 1 + Plots.Reach), Plots.Of((gy + 1) * Across - 1 + Plots.Reach));

    bool AtTheShore(int gx, int gy)
    {
        int x0 = gx * Across, y0 = gy * Across, end = Across - 1;
        if (island.Home(x0, y0) && island.Home(x0 + end, y0) && island.Home(x0, y0 + end) && island.Home(x0 + end, y0 + end)) return false;
        return island.Shore(x0 + Across / 2, y0 + Across / 2) is > -Across and < Across + 40;
    }

    bool Drawn(int gx, int gy) => Hash.Below(gx, gy, plan.Seed ^ Parts.GrottoSquares, 100) < Share;

    // The next places of a square that its generator gives, until one has a beach before it, room in the rock behind that, and nothing planned there: that one is dug in thought. True when the square has been looked at.
    bool Seek(int gx, int gy, GrottoLook look)
    {
        int x0 = gx * Across, y0 = gy * Across;
        for (; look.Looked < Looks; look.Looked++)
        {
            int x = x0 + Half + 1 + look.Chance.Below(Across - 2 * Half - 2), y = y0 + Half + 1 + look.Chance.Below(Across - 2 * Half - 2);
            double far = island.Shore(x, y);
            if (far is < 10 or > 70 || island.Home(x, y)) continue;
            double beach = island.Beach(x, y), deep = far - beach;
            if (beach < 4 || deep is < 7.5 or > 15 || plan.Map.OffSand(x, y, Half)) continue;
            double ax = island.Shore(x - 6, y) - island.Shore(x + 6, y), ay = island.Shore(x, y - 6) - island.Shore(x, y + 6), steep = Math.Sqrt(ax * ax + ay * ay);
            if (steep < 4) continue; // (a spit, with water to either side)
            // Of so many it digs in thought it takes the most hidden, the one in which the fewest ways somebody planned go in and out.
            asked = look.Asked;
            if (Dug(x, y, ax / steep, ay / steep, look.Chance) is { } grotto && (look.Best == null || grotto.Open < look.Best.Open)) look.Best = grotto;
            look.Looked++;
            return look.Best is { Open: 0 } || --look.Digs == 0;
        }
        return true;
    }

    // A grotto with its middle at a tile, the water lying that way; nothing if it does not come out right there.
    Grotto? Dug(int x, int y, double toX, double toY, Mulberry32 chance)
    {
        var g = new Grotto { X = x - Half, Y = y - Half };
        for (int j = 0; j < Box; j++)
            for (int i = 0; i < Box; i++) g.Of(i, j) = ' ';
        // The room: a round and a smaller one beside it, their edge uneven.
        double rx = 4.9 + 1.4 * chance.Next(), ry = 3.7 + 0.9 * chance.Next(), sx = (chance.Next() < 0.5 ? -1 : 1) * (3.2 + 1.8 * chance.Next()), sy = 2.6 * (chance.Next() - 0.5), qx = 3.0 + 1.0 * chance.Next(), qy = 2.5 + 0.8 * chance.Next();
        int salt = plan.Seed ^ Parts.GrottoShape;
        var room = new bool[Box * Box];
        for (int j = 0; j < Box; j++)
            for (int i = 0; i < Box; i++)
            {
                double dx = i - Half, dy = j - Half, a = dx * dx / (rx * rx) + dy * dy / (ry * ry), b = (dx - sx) * (dx - sx) / (qx * qx) + (dy - sy) * (dy - sy) / (qy * qy);
                room[j * Box + i] = Math.Min(a, b) + 0.5 * (Noise.VNoise((g.X + i) / 2.3, (g.Y + j) / 2.3, salt) - 0.5) < 1;
            }
        // The way to the beach, winding, a step of half a tile at a time; `step` is how far along it a tile lies.
        var step = new int[Box * Box];
        double px = Half, py = Half, lean = 0;
        int steps = 0, left = -1;
        for (; ; steps++)
        {
            if (steps > 60) return null;
            lean = Math.Clamp(lean + 0.5 * (chance.Next() - 0.5), -0.75, 0.75);
            double wx = toX - toY * lean, wy = toY + toX * lean, n = Math.Sqrt(wx * wx + wy * wy);
            (px, py) = (px + 0.5 * wx / n, py + 0.5 * wy / n);
            int ci = (int)Math.Floor(px + 0.5), cj = (int)Math.Floor(py + 0.5);
            if (ci < 2 || cj < 2 || ci >= Box - 2 || cj >= Box - 2) return null;
            if (left < 0 && !room[cj * Box + ci]) left = steps;
            if (plan.Map.At(g.X + ci, g.Y + cj).Biome == strand)
            {
                g.Mouth = (g.X + ci, g.Y + cj);
                break;
            }
            for (int j = cj - 1; j <= cj + 1; j++)
                for (int i = ci - 1; i <= ci + 1; i++)
                    if ((i - px) * (i - px) + (j - py) * (j - py) <= 1.02 && !room[j * Box + i] && step[j * Box + i] == 0) step[j * Box + i] = steps + 1;
        }
        if (left < 0 || steps - left < 7) return null; // too near the beach to be hidden
        g.Shut = chance.Below(100) < ShutShare;
        int fallen = left + (steps - left) / 2;
        for (int j = 0; j < Box; j++)
            for (int i = 0; i < Box; i++)
            {
                int k = j * Box + i;
                if (room[k]) g.Of(i, j) = '.';
                else if (step[k] > 0) g.Of(i, j) = '.';
            }
        // (As much of it as bars the way from wall to wall.)
        for (int thick = 3; g.Shut && thick < 12; thick++)
        {
            for (int k = 0; k < Box * Box; k++)
                if (step[k] - 1 >= fallen && step[k] - 1 < fallen + thick) g.Of(k % Box, k / Box) = 'X';
            if (!Passes(g)) break;
        }
        // Rock all about it, two tiles deep, but where it comes out.
        // (A way somebody planned that goes through it stays open: there it has no wall, and in it nothing stands in that way.)
        var planned = new bool[Box * Box];
        var rim = new List<(int, int)>();
        for (int j = 0; j < Box; j++)
            for (int i = 0; i < Box; i++)
                if (g.Of(i, j) != ' ')
                {
                    if (Asked(g, i, j) is not { } way) return null;
                    planned[j * Box + i] = way;
                    if (way) g.Of(i, j) = '.';
                }
        int missing = 0;
        for (int round = 0; round < 2; round++)
        {
            rim.Clear();
            for (int j = 1; j < Box - 1; j++)
                for (int i = 1; i < Box - 1; i++)
                {
                    if (g.Of(i, j) != ' ') continue;
                    bool beside = false;
                    for (int v = -1; v <= 1 && !beside; v++)
                        for (int u = -1; u <= 1 && !beside; u++) beside = round == 0 ? g.Of(i + u, j + v) is '.' or 'X' : g.Of(i + u, j + v) == '#';
                    if (!beside || plan.Rules.Biomes[plan.Map.At(g.X + i, g.Y + j).Biome].Flat) continue;
                    if (Asked(g, i, j) is not { } way) return null;
                    if (!way) rim.Add((i, j));
                    else if (++missing > MostOpen) return null;
                }
            foreach ((int i, int j) in rim) g.Of(i, j) = '#';
        }
        // Where the roof has fallen in, a little toward the north, so that the light falls before the chest; and the pool under it, which leaves a way round.
        double hx = Half + 1.6 * (chance.Next() - 0.5), hy = Half - 1.3 + 0.8 * (chance.Next() - 0.5), hw = 2.8 + 0.7 * chance.Next(), hh = 2.4 + 0.4 * chance.Next();
        g.Pool = chance.Below(100) < PoolShare;
        double pw = 2.2 + 0.6 * chance.Next(), ph = 1.5 + 0.4 * chance.Next(), pcx = hx + 0.5, pcy = hy + 1.5;
        for (int j = 1; j < Box - 1; j++)
            for (int i = 1; i < Box - 1; i++)
            {
                if (!room[j * Box + i]) continue;
                bool inside = true;
                for (int v = -1; v <= 1; v++)
                    for (int u = -1; u <= 1; u++) inside &= room[(j + v) * Box + i + u];
                if (g.Pool && inside && !planned[j * Box + i] && (i - pcx) * (i - pcx) / (pw * pw) + (j - pcy) * (j - pcy) / (ph * ph) <= 1) g.Of(i, j) = '~';
                else if ((i - hx) * (i - hx) / (hw * hw) + (j - hy) * (j - hy) / (hh * hh) <= 1) g.Of(i, j) = 'o';
            }
        g.Open = missing;
        // Rock has fallen across its way only if that is the one way there is.
        g.Shut &= missing == 0;
        for (int j = 0; j < Box; j++)
            for (int i = 0; i < Box; i++)
                if (g.Of(i, j) == 'X') g.Of(i, j) = g.Shut ? '#' : '.';
        if (!Furnish(g, room, planned, hx, hy, chance)) return null;
        return g;
    }

    // Whether one can walk from its middle to its door.
    static bool Passes(Grotto g)
    {
        var seen = new bool[Box * Box];
        var edge = new Queue<(int, int)>();
        edge.Enqueue((Half, Half));
        while (edge.TryDequeue(out (int I, int J) at))
        {
            if (Math.Abs(at.I + g.X - g.Mouth.X) <= 2 && Math.Abs(at.J + g.Y - g.Mouth.Y) <= 2) return true;
            foreach ((int u, int v) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                (int i, int j) = (at.I + u, at.J + v);
                if (i is < 1 or >= Box - 1 || j is < 1 or >= Box - 1 || seen[j * Box + i] || g.Of(i, j) != '.') continue;
                seen[j * Box + i] = true;
                edge.Enqueue((i, j));
            }
        }
        return false;
    }

    // Whether a way was planned at a tile of it; nothing where it may not be at all: in a valley, in what somebody built, at the edge of a zone.
    // (It is dear to ask, and the places a square tries lie over each other: each tile is asked once.)
    bool? Asked(Grotto g, int i, int j)
    {
        (int x, int y) = (g.X + i, g.Y + j);
        ref byte was = ref asked[Num.FloorMod(y, Across) * Across + Num.FloorMod(x, Across)];
        if (was == 0)
        {
            Cell cell = ChunkGen.Before(plan, x, y);
            was = cell.Laid || cell.Vale || cell.Closing || cell.Biome.Zone == 0 ? (byte)1 : cell.Planned ? (byte)2 : (byte)3;
        }
        return was == 1 ? null : was == 2;
    }

    byte[] asked = [];

    // The chest at the north wall, casks beside it, pebbles; and whether one can walk from the door to the chest.
    static bool Furnish(Grotto g, bool[] room, bool[] planned, double hx, double hy, Mulberry32 chance)
    {
        bool Floor(int i, int j) => g.Of(i, j) is '.' or 'o' && !planned[j * Box + i];
        bool Back(int i, int j) => room[j * Box + i] && Floor(i, j) && g.Of(i, j - 1) == '#' && Floor(i, j + 1);
        (int I, int J, double Score) best = (-1, 0, double.MaxValue);
        (int mi, int mj) = (g.Mouth.X - g.X, g.Mouth.Y - g.Y);
        for (int j = 1; j < Box - 1; j++)
            for (int i = 1; i < Box - 1; i++)
            {
                if (!Back(i, j) || !room[(j + 1) * Box + i]) continue;
                // Near the light, and not in the doorway.
                double off = Math.Abs(i - hx) + 0.4 * Math.Abs(j - hy), door = Math.Sqrt((double)(i - mi) * (i - mi) + (j - mj) * (j - mj));
                double score = off - 0.35 * door + chance.Next();
                if (score < best.Score) best = (i, j, score);
            }
        if (best.I < 0) return false;
        g.Of(best.I, best.J) = 'C';
        g.Chest = (g.X + best.I, g.Y + best.J);
        int casks = g.Pool ? chance.Below(2) : 2 + chance.Below(2);
        for (int d = 1; d <= 3 && casks > 0; d++)
            foreach (int side in (ReadOnlySpan<int>)[1, -1])
            {
                int i = best.I + side * d;
                for (int j = best.J - 1; j <= best.J + 1 && casks > 0; j++)
                    if (Back(i, j) && chance.Next() < 0.7)
                    {
                        g.Of(i, j) = 'c';
                        casks--;
                        break;
                    }
            }
        for (int k = 0; k < 14; k++)
        {
            int i = Half - 5 + chance.Below(11), j = Half - 4 + chance.Below(9);
            if (room[j * Box + i] && g.Of(i, j) == '.' && !planned[j * Box + i] && k % 4 == 0) g.Of(i, j) = 'p';
        }
        // From the door, over open floor and through what has fallen across the way.
        var seen = new bool[Box * Box];
        var edge = new Queue<(int, int)>();
        for (int v = -1; v <= 1; v++)
            for (int u = -1; u <= 1; u++)
                if (mi + u is > 0 and < Box - 1 && mj + v is > 0 and < Box - 1 && g.Of(mi + u, mj + v) == '.' && !seen[(mj + v) * Box + mi + u])
                {
                    seen[(mj + v) * Box + mi + u] = true;
                    edge.Enqueue((mi + u, mj + v));
                }
        while (edge.TryDequeue(out (int I, int J) at))
            foreach ((int u, int v) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                (int i, int j) = (at.I + u, at.J + v);
                if (i is < 1 or >= Box - 1 || j is < 1 or >= Box - 1 || seen[j * Box + i] || g.Of(i, j) is not ('.' or 'o' or 'p' or '#')) continue;
                // (Rock is dug through only where the way was: elsewhere one would leave it.)
                if (g.Of(i, j) == '#' && !(g.Shut && Fallen(g, i, j))) continue;
                seen[j * Box + i] = true;
                edge.Enqueue((i, j));
            }
        return seen[(best.J + 1) * Box + best.I];
    }

    // A tile of rock with the way on two sides of it, or with more such rock: what has fallen across it.
    static bool Fallen(Grotto g, int i, int j)
    {
        int open = 0;
        for (int v = -2; v <= 2; v++)
            for (int u = -2; u <= 2; u++)
                if (i + u is >= 0 and < Box && j + v is >= 0 and < Box && g.Of(i + u, j + v) == '.') open++;
        return open >= 2;
    }

    /// <summary>Lays what a grotto has on a tile, over whatever caves there are.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (plan.Grottos is not { } grottos) return;
        char what = grottos.At(x, y);
        if (what == ' ') return;
        cell.Laid = true;
        (cell.Object, cell.ObjectState, cell.Over) = (Tiles.None, 0, Tiles.None);
        if (what == '#')
        {
            (cell.Open, cell.Ground, cell.Wall) = (false, grottos.sand, grottos.rock);
            return;
        }
        cell.OpenOnto(what == '~' ? Tiles.SpringWater : what == 'o' ? grottos.open : grottos.sand);
        (cell.Object, cell.ObjectState) = what switch
        {
            'C' => (Tiles.SeaChest, Tiles.Sealed),
            'c' => (Tiles.SeaCask, (byte)0),
            'p' => (Tiles.ShorePebbles, (byte)0),
            _ => (Tiles.None, (byte)0),
        };
    }

    /// <summary>The nearest chest of a grotto to a tile, within so many squares each way, of those that are still to be opened; nothing if there is none.</summary>
    public Grotto? Nearest(int x, int y, int squares, Func<Grotto, bool> still)
    {
        (int gx, int gy) = SquareOf(x, y);
        Grotto? best = null;
        long least = long.MaxValue;
        for (int ring = 0; ring <= squares; ring++)
        {
            // Nothing in this ring or past it can be nearer than what has been found.
            long edge = Math.Max(0, (ring - 1) * (long)Across);
            if (best != null && edge * edge > least) break;
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i += Math.Abs(j) == ring || ring == 0 ? 1 : 2 * ring)
                {
                    if (!Drawn(gx + i, gy + j) || In(gx + i, gy + j) is not { } g) continue;
                    long dx = g.Chest.X - x, dy = g.Chest.Y - y, far = dx * dx + dy * dy;
                    if (far < least && still(g)) (least, best) = (far, g);
                }
        }
        return best;
    }
}
