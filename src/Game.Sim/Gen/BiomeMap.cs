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
//   3a A zone that is an island and its sea (Zone.Island, decision 0160; Island.cs) has no sectors. A tile out past its
//      shore is of the kind of sea that lies so far out; one within the breadth of the beach there is its strand; any
//      other is land, and its lands share it by one field across it, each to its side. Within the lands' blend of
//      where two meet, and within Blend tiles of a beach, a tile names the biome over the border and a weight toward
//      it, as in 4.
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
    readonly List<(int X, int Y)>?[] middles;
    Island? isle;

    public BiomeMap(BiomeRules rules, int seed)
    {
        this.rules = rules;
        this.seed = seed;
        middles = new List<(int X, int Y)>?[rules.Biomes.Count];
        turns = [.. rules.Zones.Select(z => Hash.Mix(seed, Parts.TurnOf(z.Kind.Name)) & (Bearing.Turn - 1))];
        // Past the first area the warp matters only if there is an edge or a border to move.
        warped = rules.Zones.Count > 2 || rules.Zones[1].Biomes.Length > 1;
    }

    /// <summary>How many tiles it has been asked for: a counter for tests of how much work a plot does (PlotTests).</summary>
    public long Asked { get; private set; }

    /// <summary>The island the world is, if its shape has one (decision 0160): worked out when first asked for, since the first area never asks.</summary>
    public Island? Island => isle ??= rules.Zones.FirstOrDefault(z => z.Kind.Island != null) is { } zone ? new Island(zone.Kind.Island!, seed) : null;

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
        if (z.Kind.Island != null) return Islanded(zone, x, y);
        bool closes = z.Closing > 0 && !z.Endless && moved2 >= Squared(z.Outer - z.Closing);
        return Sectors(zone, x, y, mx, my, wobbles: true, closes);
    }

    // The biome of a tile of an island and its sea: by how far it lies from the shore, and on land by the lands' field.
    BiomeAt Islanded(int zone, int x, int y)
    {
        ZoneRule z = rules.Zones[zone];
        Island island = Island!;
        // Near the centre it is land, with no shore near: nothing is asked of where the shore lies.
        if (island.Home(x, y)) return Landed(zone, z, island, x, y, far: IslandShape.Endless, beach: 0);
        double far = island.Shore(x, y);
        // A far land may have a shore of its own, which goes on some way past its edge (decision 0278).
        int cold = ShoreOf(z, island, x, y, out double into);
        if (far <= 0)
        {
            // The sea: the shallows as far out as they go here, and each kind after them as broad as its line says.
            int kind = 0;
            double shallows = island.Shallows(x, y);
            if (-far > shallows)
            {
                double past = -far - shallows + z.Sea[0].To - island.SeaWander(x, y);
                for (kind = 1; kind < z.Sea.Length - 1 && past > z.Sea[kind].To; kind++) { }
            }
            // Off a shore with no beach, rock of the coast stands in the shallows here and there (decision 0163).
            IslandShape shape = z.Kind.Island!;
            if (kind <= 1 && cold >= 0) return new BiomeAt(zone, kind == 0 ? z.FarShores[cold].Shallows : z.FarShores[cold].Shelf, kind == 0 ? z.FarShores[cold].Shallows : z.FarShores[cold].Shelf, 0, false) { Inside = (byte)Math.Clamp(into, 0, 255) };
            bool stack = kind == 0 && z.CoastWall != Tiles.None && island.IsleAt(x, y) < 0 && -far <= shape.RockOut && island.Beach(x, y) < 0.5 && island.Stack(x, y, -far);
            int water = kind == 0 && z.Isles.Length > 0 && island.IsleAt(x, y) is var round and >= 0 ? z.IsleShallows[round] : z.Sea[kind].Biome;
            return new BiomeAt(zone, water, water, 0, false, stack ? CoastOpen : (byte)0) { Inside = (byte)(kind == 0 && water != z.Sea[0].Biome ? Math.Clamp(-far, 0, 255) : 0) };
        }
        // (Where the sand ends is no line: the land behind reaches into it by lobes and the sand into the land, past the first tiles from the water.)
        double beach = BackOf(x, y);
        if (cold >= 0)
        {
            // (It has a beach everywhere, narrow where the island has none, and less and less of one toward where it ends.)
            beach = Math.Max(beach, (ColdLeast + ColdMore * Noise.VNoise(x / 17.0, y / 17.0, seed ^ Parts.FarShore)) * Num.Clamp((into + z.Kind.Island!.Far[cold].ShoreOut) / 9, 0, 1));
            if (far <= beach) return new BiomeAt(zone, z.FarShores[cold].Beach, z.FarShores[cold].Beach, 0, false) { Inside = (byte)Math.Clamp(Math.Min(far, into), 0, 255) };
        }
        if (far <= beach)
        {
            // (An isle may have a beach of its own sand.)
            int sand = z.Isles.Length > 0 && island.IsleAt(x, y) is var on and >= 0 ? z.IsleStrands[on] : z.Strand;
            return new BiomeAt(zone, sand, sand, 0, false) { Inside = (byte)(sand != z.Strand ? Math.Clamp(far, 0, 255) : 0) };
        }
        // An isle is one land, to its water: no border, no coast's rock but its own (decision 0272).
        if (z.Isles.Length > 0 && island.IsleAt(x, y) is var isle and >= 0) return new BiomeAt(zone, z.Isles[isle], z.Isles[isle], 0, false);
        return Landed(zone, z, island, x, y, far, beach, cold >= 0);
    }

    /// <summary>How far up the shore the island's own beach goes at a tile, in tiles from the water: its back is no line, it goes in and out by lobes.</summary>
    public double BackOf(int x, int y) => Island!.Beach(x, y) is var beach && beach > 3 ? Math.Max(3, beach + Lobed(x, y)) : beach;

    /// <summary>How far the back of a beach goes in and out, in tiles, from lobe to lobe.</summary>
    public const double Lobes = 7;

    double Lobed(int x, int y) => Lobes * (Noise.VNoise(x / 6.4, y / 6.4, seed ^ Parts.BeachBack) - 0.5) + 0.5 * Lobes * (Noise.VNoise(x / 2.7, y / 2.7, seed ^ Parts.BeachBackFine) - 0.5);

    /// <summary>How broad a far land's own beach is where the island has none, in tiles: at the least, and by how much more.</summary>
    const double ColdLeast = 7, ColdMore = 6;

    // Which far land's own shore a tile by the sea would be of (decision 0278), -1 for none; and how far inside that land's edge it lies, in tiles, under 0 outside of it. Where it ends the two shores lie in each other by lobes and by single tiles.
    int ShoreOf(ZoneRule z, Island island, int x, int y, out double into)
    {
        into = 0;
        if (!z.AnyFarShore) return -1;
        into = island.Cold(x, y, out int which);
        if (which < 0) return -1;
        double lobes = 9 * (Noise.VNoise(x / 7.0, y / 7.0, seed ^ Parts.FarShore) - 0.5) + 5 * (Noise.VNoise(x / 2.6, y / 2.6, seed ^ Parts.FarShoreFine) - 0.5);
        return into + lobes > -z.Kind.Island!.Far[which].ShoreOut ? which : -1;
    }

    /// <summary>True where a tile by the sea is of a far land's own shore, and not of the island's (decision 0278).</summary>
    public bool OfAFarShore(int x, int y) => rules.Zones[^1] is { AnyFarShore: true } z && Island is { } island && !island.Home(x, y) && ShoreOf(z, island, x, y, out _) >= 0;

    /// <summary>True where nothing is to be of sand: in a far land that keeps off it, or near enough to one (FarLand.Shore, decision 0278).</summary>
    public bool OffSand(int x, int y, double reach = 0)
    {
        ZoneRule z = rules.Zones[^1];
        if (!z.AnyFarShore || Island is not { } island || island.Home(x, y)) return false;
        double into = island.Cold(x, y, out int which);
        return which >= 0 && into > -(z.Kind.Island!.Far[which].ShoreOut + reach);
    }

    // The biome of a tile of an island's land, so far in from the shore, where the beach is so broad (none: 0).
    BiomeAt Landed(int zone, ZoneRule z, Island island, int x, int y, double far, double beach, bool cold = false)
    {
        // Its lands lie side by side across the island, each as broad as its share; and here and there a pocket of
        // one lies inside the land beside it.
        double ragged = island.Ragged(x, y);
        int land = LandOf(z, island, x, y, ragged, out double before, out double after);
        int biome = z.Lands[land], beside = biome;
        double away = double.MaxValue, half = 0, lobes = 0;
        if (z.Lands.Length > 1)
        {
            // The land beside it is the one over the nearer of its two borders. (A pocket's edge is moved from rock to rock as the lands' own is.)
            double border = Math.Min(before, after), pocket = island.Pocket(x, y) + ragged;
            beside = z.Lands[before <= after ? land - 1 : land + 1];
            // In a pocket the tile is of the land beside its own, and its border is the pocket's edge or the lands' own,
            // whichever is nearer; off one, the pocket's edge is a border as the lands' own is.
            if (pocket > 0) (biome, beside) = (beside, biome);
            // How far it lies from where the two run into each other, and how broad the belt is there in which they do (decision 0173): the lands' border, or the pocket's edge, whichever is the nearer.
            if (border < Meeting.Farthest * Island.SteepMost && border / island.Steep(x, y) is var off && off < Meeting.Farthest) (away, half, lobes) = (off, island.HalfBelt(x, y), Meeting.Lobes);
            if (Math.Abs(pocket) is var edge && edge < Math.Min(away, Meeting.PocketFarthest)) (away, half, lobes) = (edge, Meeting.PocketBelt, Meeting.PocketLobes);
        }
        // Out past those, a far land (decision 0271): a tile within its edge is its, and that edge is a border as the others are, if it is the nearest.
        if (z.Far.Length > 0 && !island.Home(x, y) && island.Far(x, y, ragged, out int which) is var into && which >= 0)
        {
            // (One that keeps off sand runs into the land beside it over a narrow belt: what of it lies strewn out there is never far out.)
            bool keeps = z.FarShores[which].Beach >= 0;
            double halfBelt = keeps ? z.Kind.Island!.Far[which].Meets / 2 : island.HalfBelt(x, y), lobed = keeps ? halfBelt * 0.6 : Meeting.Lobes;
            bool nearest = Math.Abs(into) < Math.Min(away, Meeting.Farthest);
            if (into > 0)
            {
                // (Of the lands round home only the one it runs into here is near it: their own borders end at its edge.)
                beside = biome;
                biome = z.Far[which];
                half = 0;
                if (into < Meeting.Farthest) (away, half, lobes) = (into, halfBelt, lobed);
            }
            else if (nearest) (beside, away, half, lobes) = (z.Far[which], -into, halfBelt, lobed);
        }
        var at = new BiomeAt(zone, biome, biome, 0, false);
        if (half > 0) at = Meeting.Strewn(rules, seed, x, y, at, Math.Min(biome, beside), Math.Max(biome, beside), biome > beside ? away : -away, half, lobes);
        // Toward a shore with no beach the caves close, so that rock stands at the water (decision 0163; a way that was planned still comes out through it). Toward a beach a cave is as anywhere: a mouth here, rock there.
        // (Generation 200 broke the rock up toward a beach, which left every beach backed by a band of open cave, dark beside the sand.)
        IslandShape shape = z.Kind.Island!;
        if (beach < RockyUnder && far < shape.RockyCloses)
        {
            double toward = MostRocky * (1 - far / shape.RockyCloses) * (1 - beach / RockyUnder);
            if (toward > at.Weight) at = at with { Other = Solid, Weight = toward };
        }
        // And near the water, or a beach's back, the rock is the coast's own: under the open sky for its first tiles, so that the rock at the water stands in the day and a cave's mouth is a pocket of sand; then
        // under the land's roof.
        byte coast = 0;
        if (z.CoastWall != Tiles.None && !cold && far - beach < shape.RockMost + Lobes)
        {
            double deep = island.RockDeep(x, y);
            // (A land that is open to the sky itself has no roof to lie under: its beach and it lie in one light.
            // And its sand ends by lobes as a beach's does.)
            bool open = Tiles.IsSky[rules.Biomes[at.Biome].Ground];
            if (open) deep = Math.Max(2, deep + Lobed(x, y));
            if (far - beach < deep) coast = open || far - beach < shape.RockOpen * deep ? CoastOpen : CoastRoofed;
        }
        return at with { Coast = coast };
    }

    /// <summary>How much of the damp one of two lands that run into each other there is at a tile, from 0 to 1 (decision 0173; a half on the line between them): 1 in the damp land away from the border, 0 in the dry one.</summary>
    public double Damp(int x, int y)
    {
        BiomeAt at = At(x, y);
        foreach (BorderRule border in rules.Borders)
            if (at.Cave == border.Damp || at.Cave == border.Dry) return at.Cave == border.Damp ? 1 - (at.Strewn ? at.Weight : 0) : at.Strewn ? at.Weight : 0;
        return 1;
    }

    /// <summary>What a tile names in place of the biome beside it where the caves blend toward solid rock (BiomeAt.Other).</summary>
    public const int Solid = -1;

    /// <summary>What BiomeAt.Coast says of a tile whose rock is the coast's own: that it lies under the land's roof, or under the open sky.</summary>
    public const byte CoastRoofed = 1, CoastOpen = 2;

    /// <summary>Under this many tiles of beach a shore counts as rock for its caves' closing, the less the broader; and how far toward solid rock they blend at the water itself.</summary>
    const double RockyUnder = 3, MostRocky = 0.62;

    // Which of an island's lands a tile lies in before any pocket, by its place in the zone's list, and how many tiles
    // off its borders with the land before it and the land after it lie (as far as can be where there is none).
    static int LandOf(ZoneRule z, Island island, int x, int y, double ragged, out double before, out double after)
    {
        int total = 0, land = 0;
        foreach (int share in z.LandShares) total += share;
        double lies = island.Land(x, y, ragged) * total, begins = 0;
        while (land < z.Lands.Length - 1 && lies >= begins + z.LandShares[land]) begins += z.LandShares[land++];
        before = land > 0 ? (lies - begins) / total / island.LandsFall : double.MaxValue;
        after = land < z.Lands.Length - 1 ? (begins + z.LandShares[land] - lies) / total / island.LandsFall : double.MaxValue;
        return land;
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
        if (z.Kind.Island != null)
        {
            // A land's middle is where it lies deepest in from the shore, from its borders and from its pockets, past the island's sure
            // land round the centre, where the great places stand; a beach's or a sea's, the nearest of it to the centre.
            // Looked for over the whole island, so what is found is kept: the same whenever it is asked, and it decides nothing.
            if (middles[biome] is { } kept) return [.. kept];
            Island island = Island!;
            (int X, int Y)? found = rules.Biomes[biome].Flat
                ? island.Seek((x, y) => At(x, y).Biome == biome)
                : island.Deepest((x, y) =>
                {
                    if (island.Home(x, y)) return 0;
                    BiomeAt at = At(x, y);
                    if (at.Zone != zone || at.Biome != biome) return 0;
                    if (Array.IndexOf(z.Isles, biome) >= 0) return island.Shore(x, y);
                    double farInto = island.Far(x, y, 0, out _);
                    if (Array.IndexOf(z.Far, biome) >= 0) return Math.Min(island.Shore(x, y), farInto) * (at.Weight > 0 ? 0.25 : 1);
                    LandOf(z, island, x, y, 0, out double before, out double after);
                    return Math.Min(Math.Min(island.Shore(x, y), farInto == 0 ? double.MaxValue : Math.Abs(farInto)), Math.Min(Math.Min(before, after), Math.Abs(island.Pocket(x, y)))) * (at.Weight > 0 ? 0.25 : 1);
                });
            middles[biome] = found is { } middle ? [middle] : [];
            return [.. middles[biome]!];
        }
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
