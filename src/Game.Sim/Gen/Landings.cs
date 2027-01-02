// Where goblins have come ashore (decision 0258): bare places on an island's strand, broad enough for a camp of theirs, as the clearings are inland (Structures.Sites.Folk.cs). The shore is told in squares of tiles, and so many of a hundred have one; which way round it lies, and where, is a matter of the seed and
// the square alone. Generation only keeps the place bare, whatever would lie loose there; what stands on it is set up and taken down as the camps are (Game.Sim's Camps).
//
// A square looks at places all over it in an order of its own, and takes the first that is dry sand all over, near the sea and not at its very edge; the sea brings nothing there (Washed.cs asks). It is asked by the tiles of the strand and by the camps, and what it finds is kept with the plan: never saved, never gone
// through in turn, and it decides nothing that asking again would not.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class Landings
{
    /// <summary>How many tiles a square is across; how many of a hundred have a landing, if they have room for it; how far inside it keeps; and how the places are spread that it looks at: so many each way, so far apart.</summary>
    public const int Across = 112, Share = 90, Inside = 3, Steps = 24, Step = 4;

    /// <summary>How far apart two of them lie at the least, middle to middle, in tiles: farther than one sees, so that no two camps stand side by side on one beach.</summary>
    public const int Apart = 80;

    // How far a valley keeps from it, in tiles.
    const double Around = 2;

    readonly Plan plan;
    readonly Island island;
    readonly int strand;
    readonly Dictionary<(int, int), Landing?> known = [];

    /// <summary>The landings of an island; nothing for a world that is none.</summary>
    public static Landings? Of(Plan plan)
    {
        ZoneRule? zone = plan.Rules.Zones.FirstOrDefault(z => z.Kind.Island != null);
        return zone == null || plan.Map.Island is not { } island ? null : new Landings(plan, zone, island);
    }

    Landings(Plan plan, ZoneRule zone, Island island) => (this.plan, this.island, strand) = (plan, island, zone.Strand);

    /// <summary>The square a tile lies in.</summary>
    public static (int X, int Y) SquareOf(int x, int y) => (Num.FloorDiv(x, Across), Num.FloorDiv(y, Across));

    /// <summary>The landing of a square; nothing for most, since most lie nowhere near the sea.</summary>
    public Landing? In(int sx, int sy)
    {
        if (known.TryGetValue((sx, sy), out Landing? found)) return found;
        return known[(sx, sy)] = Hash.Below(sx, sy, plan.Seed ^ Parts.LandingSquares, 100) < Share && Reaches(sx, sy) ? Seek(sx, sy) : null;
    }

    /// <summary>The landing a tile is of; nothing if it is of none.</summary>
    public Landing? At(int x, int y)
    {
        (int sx, int sy) = SquareOf(x, y);
        return In(sx, sy) is { } l && l.Holds(x, y) ? l : null;
    }

    /// <summary>The nearest landing to a tile, within so many squares each way; nothing if there is none.</summary>
    public Landing? Nearest(int x, int y, int squares)
    {
        (int sx, int sy) = SquareOf(x, y);
        Landing? best = null;
        long least = long.MaxValue;
        for (int ring = 0; ring <= squares; ring++)
        {
            long edge = Math.Max(0, (ring - 1) * (long)Across);
            if (best != null && edge * edge > least) break;
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i += Math.Abs(j) == ring || ring == 0 ? 1 : 2 * ring)
                {
                    if (In(sx + i, sy + j) is not { } l) continue;
                    long dx = l.X + l.Layout.Wide / 2 - x, dy = l.Y + l.Layout.High / 2 - y, far = dx * dx + dy * dy;
                    if (far < least) (least, best) = (far, l);
                }
        }
        return best;
    }

    // Whether any of a square can be a beach at all: most of the world is nowhere near one, and is done with here.
    bool Reaches(int sx, int sy)
    {
        int x = sx * Across, y = sy * Across, last = Across - 1;
        if (island.Home(x, y) && island.Home(x + last, y) && island.Home(x, y + last) && island.Home(x + last, y + last)) return false;
        return Math.Abs(island.Shore(x + Across / 2, y + Across / 2)) < Across * 0.75 + 20;
    }

    // Which of two squares beside each other comes first: the other keeps its distance from what that one has. (One after another of them may have to be asked, each ranked over the last: a few, and each once.)
    ulong Rank(int sx, int sy) => ((ulong)Hash.Bits(sx, sy, plan.Seed ^ Parts.LandingRanks) << 32) ^ ((ulong)(uint)sx << 16) ^ (uint)sy;

    // Its middle is looked for on a grid over the square, in an order of the square's own: first by how broad the beach is there and how far off the water, which costs little, and only then by the tiles themselves.
    Landing? Seek(int sx, int sy)
    {
        Span<(int X, int Y)> others = stackalloc (int, int)[8];
        int many = 0;
        ulong rank = Rank(sx, sy);
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= 1; i++)
                if ((i, j) != (0, 0) && Rank(sx + i, sy + j) > rank && In(sx + i, sy + j) is { } before) others[many++] = (before.X + before.Layout.Wide / 2, before.Y + before.Layout.High / 2);
        int first = (int)(Hash.Bits(sx, sy, plan.Seed ^ Parts.LandingWhere) & 0xFFFF), shape = CampPlan.Landing + (first >> 3 & 1), wide = CampPlan.Layouts[shape].Wide, high = CampPlan.Layouts[shape].High;
        for (int k = 0; k < Steps * Steps; k++)
        {
            // (The stride and the number of places have no part in common, so that every place is come to once.)
            int at = (first + k * 151) % (Steps * Steps), x = sx * Across + Inside + wide / 2 + at % Steps * Step, y = sy * Across + Inside + high / 2 + at / Steps * Step;
            bool near = false;
            foreach ((int X, int Y) o in others[..many]) near |= (o.X - x) * (o.X - x) + (o.Y - y) * (o.Y - y) < Apart * Apart;
            if (near) continue;
            double broad = island.Beach(x, y);
            if (broad < high + 2) continue;
            double far = island.Shore(x, y);
            if (far < high / 2 + 1 || far > broad - high / 2) continue;
            var there = new Landing(x - wide / 2, y - high / 2, shape);
            if (Bare(there, wide, high)) return there;
        }
        return null;
    }

    // Sand of the strand all over it and a tile round it, and no valley that comes down there: every other tile is asked, as a chessboard has them. (The map alone is asked and nothing that is planned, which would cost a hundred times as much. No plot has anything on the strand.)
    bool Bare(Landing at, int wide, int high)
    {
        for (int j = -1; j <= high; j++)
            for (int i = -1 + (j & 1); i <= wide; i += 2)
                if (plan.Map.At(at.X + i, at.Y + j).Biome != strand || plan.Vales?.At(at.X + i, at.Y + j).Deep > -Around) return false;
        return true;
    }

    /// <summary>Keeps the tiles of a landing bare.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (plan.Landings is { } landings && !cell.Laid && cell.Biome.Biome == landings.strand && landings.At(x, y) != null) cell.Laid = true;
    }
}
