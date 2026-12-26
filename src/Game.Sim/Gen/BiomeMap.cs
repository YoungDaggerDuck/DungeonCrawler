// Generation's first pass (ChunkGen.cs, decisions 0045 and 0047): the zone and the biome of a tile, from the seed
// and the tables alone. It belongs to the plan, and reads nothing but the place. It is where things begin: what
// generation makes at a place. The biome a place is felt to be once played, from the tiles round it, is milestone
// 14's (decision 0047); nothing at run time decides by this map but tools that find a biome's ground.
//
//   1  A tile within the first zone's radius is in it, exactly: the first area is a disc, with no warp and no
//      noise.
//   2  Past it, the tile's place is moved by a warp: two fields of noise across and down, the vector clamped to
//      WorldShape.Warp tiles, so that an edge moves by at most that in any direction. The tile is in the first
//      zone (after the first) whose outer edge is beyond the moved place.
//   3  In a zone of several biomes, its sectors go round Rounds times, each biome taking its share in table
//      order, turned by the seed (a turn of its own for each zone, from the hash of its name). The sector comes
//      from the bearing of the moved place (Bearing.cs: whole numbers, no arctangent), with a wobble of its own
//      added: a third field of noise, WorldShape.Wobble tiles at most.
//   4  A border is where the biome changes, not where a sector ends: two sectors of one biome side by side
//      have none between them. Within WorldShape.Blend tiles of a border, the tile also names the biome over it
//      and a weight toward it, over which the cave's openness blends (Cave.cs).
// Distances along the ring are turned into bearing units by the bearing's own slope at the place
// (Bearing.UnitsPerTile), so a wobble and a blend are their stated tiles all round. Only + − × ÷, square root and
// floor are used, which IEEE makes exact.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class BiomeMap
{
    readonly BiomeRules rules;
    readonly int seed;
    readonly int[] turns;
    readonly bool warped;

    public BiomeMap(BiomeRules rules, int seed)
    {
        this.rules = rules;
        this.seed = seed;
        turns = [.. rules.Zones.Select(z => Hash.Mix(seed, Parts.TurnOf(z.Kind.Name)) & (Bearing.Turn - 1))];
        // Past the first area the warp matters only if there is an edge or a border to move.
        warped = rules.Zones.Count > 2 || rules.Zones[1].Biomes.Length > 1;
    }

    /// <summary>How many tiles it has been asked for: a counter for tests of how much work a plot does (PlotTests).</summary>
    public long Asked { get; private set; }

    /// <summary>How far a zone's sectors are turned, in bearing units: where its first sector begins, unwobbled.</summary>
    public int TurnOf(int zone) => turns[zone];

    /// <summary>The zone and the biome of a tile.</summary>
    public BiomeAt At(int x, int y)
    {
        Asked++;
        long far2 = (long)x * x + (long)y * y;
        ZoneRule first = rules.Zones[0];
        if (far2 < (long)first.Outer * first.Outer)
        {
            bool closing = first.Closing > 0 && far2 >= (long)(first.Outer - first.Closing) * (first.Outer - first.Closing);
            return Sectors(0, x, y, x, y, wobbles: false, closing);
        }
        if (!warped) return Sectors(1, x, y, x, y, wobbles: false, closing: false);
        (double mx, double my) = Moved(x, y);
        double moved2 = mx * mx + my * my;
        int zone = 1;
        while (zone < rules.Zones.Count - 1 && moved2 >= Squared(rules.Zones[zone].Outer)) zone++;
        ZoneRule z = rules.Zones[zone];
        bool closes = z.Closing > 0 && !z.Endless && moved2 >= Squared(z.Outer - z.Closing);
        return Sectors(zone, x, y, mx, my, wobbles: true, closes);
    }

    /// <summary>
    /// The middle of a biome, unwarped and unwobbled: halfway across its zone (the centre for the first), at the
    /// middle bearing of its first run of sectors. For finding a biome (the console's /go, the art lab), not for
    /// deciding a tile: what is there is read from the tiles.
    /// </summary>
    public (int X, int Y) MiddleOf(int biome) => MiddlesOf(biome)[0];

    /// <summary>
    /// The middles of every stretch of a biome round its zone, the first first: one for each run of its sectors
    /// side by side (two for a biome of a ring of four sectors, A B A B). For a map's names.
    /// </summary>
    public List<(int X, int Y)> MiddlesOf(int biome)
    {
        int zone = rules.Biomes[biome].Zone;
        if (zone < 0) return []; // a biome of places is on no map (decision 0073)
        if (zone == 0) return [(0, 0)];
        ZoneRule z = rules.Zones[zone];
        double radius = z.Endless ? z.Inner + 2 * WorldShape.Warp : (z.Inner + z.Outer) / 2.0;
        int slots = z.Rounds * z.TotalShare;
        var runs = new List<(long Begins, long Ends)>();
        if (Enumerable.Range(0, slots).All(slot => BiomeOf(z, slot) == biome)) runs.Add((0, Bearing.Turn));
        else
            for (int first = 0; first < slots; first++)
            {
                // A run begins where the sector before it is another biome's; it may run on past the last sector.
                if (BiomeOf(z, first) != biome || BiomeOf(z, first - 1) == biome) continue;
                int last = first;
                while (BiomeOf(z, last + 1) == biome) last++;
                long begins = Begins(first, slots), ends = Begins(last + 1, slots);
                if (ends <= begins) ends += Bearing.Turn;
                runs.Add((begins, ends));
            }
        return [.. runs.Select(run => Bearing.Point((int)(((run.Begins + run.Ends) / 2 + turns[zone]) & (Bearing.Turn - 1)), radius))];
    }

    /// <summary>
    /// The nearest tile of a biome to a tile, as the map has it, within so many tiles (across or down): looked for
    /// in squares growing outwards, a tile at a time near, then two, then four apart, on until no further square can
    /// hold a tile nearer than the best (Engine.Nearest's stop); then the tiles round the best are looked over one
    /// by one. Nearest to within the gap it looked with far out, a few tiles: a poke of the biome between the tiles
    /// looked at may be missed. Ties go to the lower row, then the column further west. For the console's /find: it
    /// reads the map, never the tiles, and makes nothing.
    /// </summary>
    public (int X, int Y)? NearestOf(int biome, int x, int y, int within)
    {
        if (rules.Biomes[biome].OfPlaces) return null; // on no map (decision 0073)
        if (At(x, y).Biome == biome) return (x, y);
        (int X, int Y, long Far)? best = null;
        int foundWith = 1;
        for (int r = 1; r <= within; r++)
        {
            // Every tile of this square and those beyond is at least r away (the review of milestone 12, N10).
            if (best is { } settled && (long)r * r > settled.Far) break;
            int stride = Stride(r);
            if (r % stride != 0) continue;
            for (int j = -r; j <= r; j += stride)
                for (int i = -r; i <= r; i += stride)
                {
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) != r || At(x + i, y + j).Biome != biome) continue;
                    var was = best;
                    Better(ref best, x + i, y + j, x, y);
                    if (best != was) foundWith = stride;
                }
        }
        if (best is not { } found) return null;
        // Looked for a few tiles apart: the tiles round what was found may be nearer still.
        for (int j = -foundWith; j <= foundWith; j++)
            for (int i = -foundWith; i <= foundWith; i++)
                if (At(found.X + i, found.Y + j).Biome == biome) Better(ref best, found.X + i, found.Y + j, x, y);
        return best is { } nearest ? (nearest.X, nearest.Y) : null;
    }

    /// <summary>How far apart NearestOf looks at the square r tiles out: a tile at a time near, then two, then four.</summary>
    public static int Stride(int r) => r <= 16 ? 1 : r <= 64 ? 2 : 4;

    // Keeps the nearer of two tiles to (x, y), by Engine.Nearest's rule.
    static void Better(ref (int X, int Y, long Far)? best, int tx, int ty, int x, int y)
    {
        long far = Nearest.Far(tx, ty, x, y);
        if (best is not { } b || Nearest.Before(far, tx, ty, b.Far, b.X, b.Y)) best = (tx, ty, far);
    }

    /// <summary>A tile's place moved by the warp: at most WorldShape.Warp tiles, in any direction.</summary>
    public (double X, double Y) Moved(int x, int y)
    {
        double wx = (Noise.Fbm(x / WorldShape.WarpWavelength, y / WorldShape.WarpWavelength, seed ^ Parts.WarpX, 2) - 0.5) * 2 * WorldShape.Warp;
        double wy = (Noise.Fbm(x / WorldShape.WarpWavelength, y / WorldShape.WarpWavelength, seed ^ Parts.WarpY, 2) - 0.5) * 2 * WorldShape.Warp;
        double length2 = wx * wx + wy * wy;
        if (length2 > WorldShape.Warp * WorldShape.Warp)
        {
            double shorter = WorldShape.Warp / Math.Sqrt(length2);
            wx *= shorter;
            wy *= shorter;
        }
        return (x + wx, y + wy);
    }

    // The biome of a tile of a zone, by its sector, and the biome over the nearest border within the blend.
    BiomeAt Sectors(int zone, int x, int y, double mx, double my, bool wobbles, bool closing)
    {
        ZoneRule z = rules.Zones[zone];
        if (z.Biomes.Length == 1) return new BiomeAt(zone, z.Biomes[0], z.Biomes[0], 0, closing);

        long bx = (long)Math.Floor(mx + 0.5), by = (long)Math.Floor(my + 0.5);
        double units = Bearing.UnitsPerTile(bx, by);
        long bearing = Bearing.Of(bx, by);
        if (wobbles)
        {
            double wobble = (Noise.Fbm(x / WorldShape.WobbleWavelength, y / WorldShape.WobbleWavelength, seed ^ Parts.Wobble, 2) - 0.5) * 2 * WorldShape.Wobble;
            bearing += (long)Math.Floor(wobble * units + 0.5);
        }
        long along = (bearing - turns[zone]) & (Bearing.Turn - 1);
        int slots = z.Rounds * z.TotalShare, slot = (int)(along * slots >> 16);
        int biome = BiomeOf(z, slot);

        // The run of sectors of this biome round its own, and the borders at its two ends.
        int start = slot, end = slot;
        for (int step = 1; step < slots && BiomeOf(z, start - 1) == biome; step++) start--;
        if (BiomeOf(z, start - 1) == biome) return new BiomeAt(zone, biome, biome, 0, closing); // one biome all round
        for (int step = 1; step < slots && BiomeOf(z, end + 1) == biome; step++) end++;
        long fromStart = Wrap(along - Begins(start, slots)), toEnd = Wrap(Begins(end + 1, slots) - along);
        (long near, int other) = fromStart <= toEnd ? (fromStart, BiomeOf(z, start - 1)) : (toEnd, BiomeOf(z, end + 1));
        double tiles = near / units;
        if (tiles >= WorldShape.Blend) return new BiomeAt(zone, biome, biome, 0, closing);
        return new BiomeAt(zone, biome, other, 0.5 * (1 - tiles / WorldShape.Blend), closing);
    }

    // The biome of a sector, counted round from the turn; sectors before the first or past the last wrap round.
    static int BiomeOf(ZoneRule zone, int slot)
    {
        int total = zone.TotalShare;
        int within = ((slot % total) + total) % total;
        for (int i = 0; i < zone.Biomes.Length; i++)
        {
            if (within < zone.Shares[i]) return zone.Biomes[i];
            within -= zone.Shares[i];
        }
        return zone.Biomes[^1];
    }

    // Where a sector begins, in bearing units from the turn: the first whole unit whose sector it is.
    static long Begins(int slot, int slots)
    {
        long k = ((slot % slots) + slots) % slots;
        return (k * Bearing.Turn + slots - 1) / slots;
    }

    // A difference of bearings brought into one turn, 0 to 65535.
    static long Wrap(long units) => units & (Bearing.Turn - 1);

    static double Squared(int radius) => radius == Zone.Endless ? double.MaxValue : (double)radius * radius;
}
