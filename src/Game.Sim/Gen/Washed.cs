// What the sea has washed up, and what lies hidden at it (decision 0168; Finds.cs has the table): generation's last pass before what lies loose (ChunkGen.cs). The shore is told in squares of tiles, and each has one find on its sand or none, and one in its shallows or none: so that finds are strewn
// along a shore as they come, never two side by side, and which there is where is a matter of the seed and the square alone, whichever tile asks first.
//
// A square's hash says whether it has a find and of which kind; then it looks for a tile by a generator of its own, a few dozen times, and takes the first that is as far from the water as the kind asks, on bare ground with bare ground all round it, as the passes before left it. If there is none, there
// is nothing: another kind is never laid in its stead, so that whoever looks for one kind (a letter for a cross) can pass by every square that is not of it.
//
// It is asked by the tiles of the strand and the shallows, by a letter and by a compass. What it finds of a square is kept with the plan, as plots are: never saved, never gone through in turn, and it decides nothing that asking again would not.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class Washed
{
    /// <summary>How many tiles a square is across; how far inside it its finds keep, so that no two of two squares are nearer to each other than twice that; and how many times it looks for a place.</summary>
    public const int Across = 24, Inside = 4, Looks = 48;

    readonly Plan plan;
    readonly Island island;
    readonly int strand, shallows;
    readonly ushort sand, water;
    readonly ushort[] tiles;
    readonly Dictionary<(int, int, FindLies), Find?> known = [];

    /// <summary>What the sea has brought to an island's shore; nothing for a world that is none.</summary>
    public static Washed? Of(Plan plan)
    {
        ZoneRule? zone = plan.Rules.Zones.FirstOrDefault(z => z.Kind.Island != null);
        return zone == null || plan.Map.Island is not { } island ? null : new Washed(plan, zone, island);
    }

    Washed(Plan plan, ZoneRule zone, Island island)
    {
        (this.plan, this.island, strand, shallows) = (plan, island, zone.Strand, zone.Sea[0].Biome);
        (sand, water) = (plan.Rules.Biomes[strand].Ground, plan.Rules.Biomes[shallows].Ground);
        tiles = [.. Finds.All.Select(f => Tiles.Named(f.Tile)?.Id ?? throw new InvalidOperationException($"The find '{f.Name}' is the tile '{f.Tile}', which there is not."))];
    }

    /// <summary>How many tiles of a thing so many wide lie to the west of the one it itself is on.</summary>
    public static int Lead(int wide) => (wide - 1) / 2;

    /// <summary>The square a tile lies in.</summary>
    public static (int X, int Y) SquareOf(int x, int y) => (Num.FloorDiv(x, Across), Num.FloorDiv(y, Across));

    /// <summary>What lies in a square, on its sand or in its shallows; nothing for most.</summary>
    public Find? In(int sx, int sy, FindLies lies)
    {
        if (known.TryGetValue((sx, sy, lies), out Find? found)) return found;
        found = KindOf(sx, sy, lies) is { } which && Reaches(sx, sy, which) ? Seek(sx, sy, which, 0) : null;
        return known[(sx, sy, lies)] = found;
    }

    /// <summary>Which kind of find a square has, if it has room for it: by its hash alone. Nothing for one that has none.</summary>
    public int? KindOf(int sx, int sy, FindLies lies)
    {
        if (Hash.Below(sx, sy, plan.Seed ^ (lies == FindLies.Sand ? Parts.WashedUp : Parts.WashedOut), 100) >= (lies == FindLies.Sand ? Finds.OnSand : Finds.InShallows)) return null;
        return Drawn(lies, Hash.Below(sx, sy, plan.Seed ^ Parts.WashedKind ^ (int)lies, 100), again: false);
    }

    // The kind at a place of a hundred, by the kinds' shares of it; or, for what comes again, of those that do.
    static int? Drawn(FindLies lies, int at, bool again)
    {
        int whole = 0;
        foreach (FindKind f in Finds.All) whole += f.Lies == lies && (!again || f.ComesAgain) ? f.Share : 0;
        double left = (at + 0.5) / 100 * whole;
        for (int k = 0; k < Finds.All.Length; k++)
        {
            FindKind f = Finds.All[k];
            if (f.Lies != lies || (again && !f.ComesAgain)) continue;
            left -= f.Share;
            if (left < 0) return k;
        }
        return null;
    }

    // Whether any of a square can be so far from the water as a kind asks: most of the world is nowhere near the shore, and is done with here.
    bool Reaches(int sx, int sy, int which)
    {
        int x = sx * Across, y = sy * Across, last = Across - 1;
        if (island.Home(x, y) && island.Home(x + last, y) && island.Home(x, y + last) && island.Home(x + last, y + last)) return false;
        double far = island.Shore(x + Across / 2, y + Across / 2), slack = Across * 0.75 + 6;
        FindKind f = Finds.All[which];
        return f.Lies == FindLies.Sand ? far > f.From - slack && far < f.To + slack : -far > f.From - slack && -far < f.To + slack;
    }

    /// <summary>What the sea brings to the sand of a square in place of what was taken there, the so-many-th time (Shore.Washes.cs): one of the small things, somewhere else in it. Nothing if there is no room as generation made the ground; whether the world has any now is for whoever asks to see.</summary>
    public Find? Again(int sx, int sy, int times) =>
        Drawn(FindLies.Sand, Hash.Below(sx * 31 + times, sy, plan.Seed ^ Parts.WashedAgain, 100), again: true) is { } which && Reaches(sx, sy, which) ? Seek(sx, sy, which, times) : null;

    // A tile for a kind in a square: the first of those its generator gives that will do.
    Find? Seek(int sx, int sy, int which, int times)
    {
        FindKind f = Finds.All[which];
        var chance = new Mulberry32(Hash.Bits(sx, sy * 7 + (int)f.Lies, plan.Seed ^ Parts.WashedWhere) + (uint)times * 0x9E3779B9u);
        for (int k = 0; k < Looks; k++)
        {
            int x = sx * Across + Inside + chance.Below(Across - 2 * Inside), y = sy * Across + Inside + chance.Below(Across - 2 * Inside);
            double far = island.Shore(x, y) * (f.Lies == FindLies.Sand ? 1 : -1);
            if (far >= f.From && far <= f.To && Bare(f, x, y)) return new Find(which, x, y);
        }
        return null;
    }

    // Whether the tiles a thing would lie over are bare ground of its own, and those all round them open ground of the shore: as every pass before this one leaves them.
    bool Bare(FindKind f, int x, int y)
    {
        int west = x - Lead(f.Wide), own = f.Lies == FindLies.Sand ? strand : shallows;
        for (int j = -1; j <= 1; j++)
            for (int i = -1; i <= f.Wide; i++)
            {
                if (plan.Landings?.At(west + i, y + j) != null) return false;
                Cell cell = ChunkGen.Before(plan, west + i, y + j);
                bool under = j == 0 && i >= 0 && i < f.Wide;
                if (cell.Laid || cell.Vale || cell.Wall != Tiles.None || cell.Object != Tiles.None) return false;
                if (under ? cell.Biome.Biome != own || cell.Ground != (f.Lies == FindLies.Sand ? sand : water) : cell.Ground != sand && cell.Ground != water) return false;
            }
        return true;
    }

    /// <summary>Lays what lies on a tile of the strand or the shallows; and keeps the tiles round it free of what lies loose.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (plan.Washed is not { } washed || cell.Laid || cell.Vale) return;
        FindLies lies;
        if (cell.Biome.Biome == washed.strand) lies = FindLies.Sand;
        else if (cell.Biome.Biome == washed.shallows) lies = FindLies.Shallows;
        else return;
        (int sx, int sy) = SquareOf(x, y);
        // (What lies at the water's edge keeps the first of the shallows free too, and the other way about.)
        for (int k = 0; k < 2; k++)
        {
            if (washed.In(sx, sy, (FindLies)k) is not { } find) continue;
            FindKind f = find.Kind;
            int i = x - find.X + Lead(f.Wide), j = y - find.Y;
            if (i < -1 || i > f.Wide || j < -1 || j > 1) continue;
            cell.Laid = true;
            if (f.Lies != lies || j != 0 || i < 0 || i >= f.Wide) continue;
            bool itself = x == find.X;
            (cell.Object, cell.ObjectState) = (itself ? washed.tiles[find.Which] : Tiles.FindSide, itself ? (byte)0 : (byte)(Tiles.SideMiddle + x - find.X));
        }
    }

    /// <summary>
    /// The nearest find of those asked for to a tile, by its square, within so many squares each way; nothing if there is none. Squares are gone through from the nearest out, and only those of a kind that is asked for are looked into, so that a long way costs little.
    /// </summary>
    public Find? Nearest(int x, int y, int squares, Func<FindKind, bool> asked, Func<Find, bool> still)
    {
        (int sx, int sy) = SquareOf(x, y);
        Find? best = null;
        long least = long.MaxValue;
        for (int ring = 0; ring <= squares; ring++)
        {
            // Nothing in this ring or past it can be nearer than what has been found.
            long edge = Math.Max(0, (ring - 1) * (long)Across);
            if (best != null && edge * edge > least) break;
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i += Math.Abs(j) == ring || ring == 0 ? 1 : 2 * ring)
                    for (int k = 0; k < 2; k++)
                    {
                        if (KindOf(sx + i, sy + j, (FindLies)k) is not { } which || !asked(Finds.All[which]) || In(sx + i, sy + j, (FindLies)k) is not { } find || !still(find)) continue;
                        long dx = find.X - x, dy = find.Y - y, far = dx * dx + dy * dy;
                        if (far < least) (least, best) = (far, find);
                    }
        }
        return best;
    }
}
