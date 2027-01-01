// Chests that lie about in the caves (decision 0212; ChunkGen.cs): somebody's, once. The caves are told in squares, as lumps of ore are (Lumps.cs), and some squares of some lands have a chest (Content's ChestLies.cs). It stands with its back to rock, open floor before it and nothing planned
// near, and of all the places its square's generator gives it has the most hidden one: a dead end, a corner, a side room, where nobody would look who did not go and look. Whichever tile asks first, a square has the same; what it has is kept with the plan, as plots are, never saved.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class Caches
{
    /// <summary>
    /// How many tiles a square is across, which is what one of the lumps' is (Lumps.cs), and how far past it all of this reads, which is no further than they do: so a chunk asks no more plots for its chests than for its lumps (Plots.For). How far inside a square a chest lies; at how many places it
    /// looks, from each up the screen to the next rock, so many tiles at the most; and how far round a place it looks for rock to hide in.
    /// </summary>
    public const int Across = Lumps.Across, Past = Lumps.Past, Inside = 2, Looks = 14, Up = 7, About = 3;

    /// <summary>How near to the line a way runs along one may stand.</summary>
    const double OffAWay = 2.6;

    readonly Plan plan;
    readonly int[] in_;
    readonly (int Kind, int Share)[]?[] of;
    readonly Dictionary<(int, int), Cache?> known = [];
    static readonly int restless = FoundChests.Of("restless");

    /// <summary>The chests of a world's caves; nothing for a world whose tables have none.</summary>
    public static Caches? Of(Plan plan) => plan.Tables.Chests.Count == 0 ? null : new Caches(plan);

    Caches(Plan plan)
    {
        this.plan = plan;
        (in_, of) = (new int[plan.Rules.Biomes.Count], new (int, int)[]?[plan.Rules.Biomes.Count]);
        foreach (ChestLies line in plan.Tables.Chests)
        {
            int biome = plan.Rules.IndexOf(line.Biome);
            if (biome < 0) throw new InvalidOperationException($"Chests lie in the biome '{line.Biome}', which there is not.");
            in_[biome] = line.In;
            of[biome] = [.. line.Of.Select(c => FoundChests.Of(c.Chest) is >= 0 and var kind ? (kind, c.Share) : throw new InvalidOperationException($"The chest '{c.Chest}' lies in '{line.Biome}', and there is no such line of FoundChests."))];
        }
    }

    /// <summary>The chest of a square; nothing for most.</summary>
    public Cache? In(int sx, int sy)
    {
        if (known.TryGetValue((sx, sy), out Cache? found)) return found;
        return known[(sx, sy)] = Seek(sx, sy);
    }

    Cache? Seek(int sx, int sy)
    {
        int drawn = Hash.Below(sx, sy, plan.Seed ^ Parts.CacheSquares, 100);
        bool any = false;
        foreach (int most in in_) any |= drawn < most;
        if (!any) return null;
        var chance = new Mulberry32(Hash.Bits(sx, sy, plan.Seed ^ Parts.CacheWhere));
        (int X, int Y, int Biome)? best = null;
        int hidden = -1;
        for (int look = 0; look < Looks; look++)
        {
            int x = sx * Across + Inside + chance.Below(Across - 2 * Inside - 1), y = sy * Across + Inside + chance.Below(Across - 2 * Inside), top = Math.Max(sy * Across + Inside, y - Up);
            Cell cell = ChunkGen.Before(plan, x, y);
            if (!cell.Open || cell.Wall != Tiles.None) continue;
            while (y > top && ChunkGen.Before(plan, x, y - 1) is { Open: true, Wall: Tiles.None } above) (y, cell) = (y - 1, above);
            int biome = cell.Biome.Biome;
            if (of[biome] == null || drawn >= in_[biome] || !Bare(cell) || !Fits(x, y, cell.Ground)) continue;
            int rock = 0;
            for (int j = -About; j <= About; j++)
                for (int i = -About; i <= About + 1; i++) rock += ChunkGen.Before(plan, x + i, y + j).Wall != Tiles.None ? 1 : 0;
            if (rock > hidden) (hidden, best) = (rock, (x, y, biome));
        }
        if (best is not { } at) return null;
        int all = 0, left = Hash.Below(sx, sy, plan.Seed ^ Parts.CacheKind, 1000);
        foreach ((_, int share) in of[at.Biome]!) all += share;
        left = left * all / 1000;
        foreach ((int kind, int share) in of[at.Biome]!)
            if ((left -= share) < 0) return new Cache(at.X, at.Y, kind, kind == restless);
        return null;
    }

    // (Nobody puts a chest down in water.)
    static bool Bare(in Cell cell) => cell.Open && !cell.Laid && !cell.Vale && cell.Wall == Tiles.None && cell.Object == Tiles.None && !Tiles.NoFooting(cell.Ground) && !Tiles.IsWade[cell.Ground] && cell.Biome.Border == 0;

    // Room for a chest: two tiles of one bare floor with rock behind both, open floor before them, no lump of ore beside, nobody who lives there, no way of somebody's along it.
    bool Fits(int x, int y, ushort floor)
    {
        for (int i = 0; i < 2; i++)
        {
            Cell under = ChunkGen.Before(plan, x + i, y);
            if (!Bare(under) || under.Ground != floor || ChunkGen.Before(plan, x + i, y - 1) is var behind && (behind.Wall == Tiles.None || behind.Laid) || !Bare(ChunkGen.Before(plan, x + i, y + 1))) return false;
        }
        foreach (Spawn lives in plan.Spawns)
            if (Math.Abs(lives.X - x) <= 2 && Math.Abs(lives.Y - y) <= 2) return false;
        if (Lumps.NearAWay(plan, x, y, 2, OffAWay)) return false;
        if (plan.Lumps is { } lumps)
            for (int sy = Num.FloorDiv(y - 2, Lumps.Across); sy <= Num.FloorDiv(y + 2, Lumps.Across); sy++)
                for (int sx = Num.FloorDiv(x - 3, Lumps.Across); sx <= Num.FloorDiv(x + 3, Lumps.Across); sx++)
                    foreach (Lumps.Lump lump in lumps.In(sx, sy))
                        if (Math.Abs(lump.Y - y) <= 2 && lump.X <= x + 3 && lump.X + lump.Wide >= x - 1) return false;
        if (plan.Grottos is { } grottos)
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 2; i++)
                    if (grottos.At(x + i, y + j) != ' ') return false;
        return true;
    }

    /// <summary>Lays the chest there is on a tile, and keeps the floor about one free of what lies loose.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (plan.Caches is not { } caches || !cell.Open || cell.Laid || cell.Vale || cell.Wall != Tiles.None) return;
        if (caches.In(Num.FloorDiv(x, Across), Num.FloorDiv(y, Across)) is not { } cache) return;
        int east = x - cache.X;
        if (y < cache.Y || y > cache.Y + 1 || east < -1 || east > 2) return;
        cell.Laid = true;
        if (cache.Runs || y != cache.Y || east is < 0 or > 1) return;
        ushort chest = caches.TileOf(cache.Kind);
        (cell.Object, cell.ObjectState) = (chest, east == 0 ? Tiles.PartState(chest, 0, 0) : Tiles.SealedState(chest, cache.Kind));
    }

    readonly ushort[] tiles = [.. FoundChests.All.Select(c => Tiles.Named(c.Chest + "-chest")?.Id ?? throw new InvalidOperationException($"The chest '{c.Name}' looks as '{c.Chest}', and there is no such chest."))];

    /// <summary>The tile a line of FoundChests looks as.</summary>
    public ushort TileOf(int line) => tiles[line];

    /// <summary>The nearest chest to a tile, within so many tiles, that is still what is asked for: squares from the nearest out.</summary>
    public Cache? Nearest(int x, int y, int within, Func<Cache, bool> still)
    {
        (int sx, int sy) = (Num.FloorDiv(x, Across), Num.FloorDiv(y, Across));
        Cache? best = null;
        long least = (long)within * within + 1;
        for (int ring = 0; ring <= within / Across + 1; ring++)
        {
            long edge = Math.Max(0, (ring - 1) * (long)Across);
            if (edge * edge > least) break;
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i += Math.Abs(j) == ring || ring == 0 ? 1 : 2 * ring)
                {
                    if (In(sx + i, sy + j) is not { } cache) continue;
                    long dx = cache.X - x, dy = cache.Y - y, far = dx * dx + dy * dy;
                    if (far < least && still(cache)) (least, best) = (far, cache);
                }
        }
        return best;
    }
}
