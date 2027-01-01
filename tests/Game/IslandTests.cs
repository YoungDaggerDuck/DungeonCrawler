// The island a world is (decisions 0160 and 0161): one piece of land round home with the sea all round it; home well
// inland; a beach along most of its shore and rock standing in the sea along the rest; the sea in kinds from its
// shallows, which are waded, out to the dark, each lying past the last; its lands meeting by home, so that each is near.
// Its sizes and shares are printed for the owner, who judges them from the ten islands.

using System.Diagnostics;
using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class IslandTests
{
    static readonly int[] Seeds = [.. Enumerable.Range(1, 24)];

    [Test]
    public static void HomeLiesWellInlandOnAnIslandOfTheSizeAsked()
    {
        IslandShape shape = WorldTables.Game.Zones[^1].Island!;
        int band = WorldTables.Game.Zones[^2].Outer + (int)WorldShape.Warp;
        double least = double.MaxValue, slowest = 0;
        int smallest = int.MaxValue, largest = 0, narrowest = int.MaxValue, broadest = 0;
        foreach (int seed in Seeds)
        {
            // (Its shore is worked out when it is first asked after: here, by asking how far it reaches.)
            var clock = Stopwatch.StartNew();
            var island = new Island(shape, seed);
            int reach = island.Reach;
            slowest = Math.Max(slowest, clock.Elapsed.TotalMilliseconds);
            (smallest, largest) = (Math.Min(smallest, reach), Math.Max(largest, reach));
            (narrowest, broadest) = (Math.Min(narrowest, island.Broad), Math.Max(broadest, island.Broad));
            Check.That(island.Broad >= shape.Across * 0.8 && island.Broad <= shape.Across * 1.25, $"Seed {seed}: the island is {island.Broad} tiles across: about the {shape.Across} asked.");
            Check.That(island.Reach >= shape.Across * 0.3 && island.Reach <= shape.Across * 0.8 + shape.Isles.Max(i => i.Off + 1.3 * i.Across),
                $"Seed {seed}: the island and the isles off it reach {island.Reach} tiles from the centre at the most, across or down: it is about {shape.Across} tiles across.");
            // Round the band's outer edge, and a screen further out: land, far from any shore.
            for (int b = 0; b < Bearing.Turn; b += Bearing.Turn / 256)
            {
                (int x, int y) = Bearing.Point(b, band + 30);
                double far = island.Shore(x, y);
                least = Math.Min(least, far);
                if (far < 60) Check.Fail($"Seed {seed}: ({x}, {y}), a screen past the band round home, lies {far:0} tiles from the shore: home is well inland.");
                // And as far as the island's sure land goes, where the map asks nothing of the shore (Island.Home), no shore is near:
                // further off than a beach is broad and a blend toward it reaches, so the map is the same as if it had asked.
                (x, y) = Bearing.Point(b, shape.HomeLand);
                double sure = island.Shore(x, y);
                if (sure < 40 || !island.Home(x * 99 / 100, y * 99 / 100)) Check.Fail($"Seed {seed}: ({x}, {y}), at the edge of the sure land round home, lies {sure:0} tiles from the shore.");
            }
            Check.That(island.Shore(island.Reach + 40, 0) < 0 && island.Shore(0, -island.Reach - 40) < 0 && island.Shore(-island.Reach - 300, island.Reach + 300) < 0, $"Seed {seed}: past its reach there is only sea.");
        }
        Console.WriteLine($"    {Seeds.Length} islands of {shape.Across} tiles: they are {narrowest} to {broadest} tiles across and reach {smallest} to {largest} tiles from the centre; home's band lies {least:0} tiles from the shore at the least; the slowest was made in {slowest:0} ms.");
        Check.That(slowest < 1500, $"An island is made in well under a second and a half, once, as a world opens ({slowest:0} ms at the most).");
    }

    [Test]
    public static void TheCoastsOwnRockStandsAtTheWater()
    {
        // Decision 0163. Along lines across six islands: near the water the land's rock is the coast's own, on the beach's sand under the open sky first and on the same sand under the land's roof after; hard by a
        // shore with no beach nothing is open that was not planned; and rock stands in the shallows only off such a shore, never far out.
        IslandShape shape = WorldTables.Game.Zones[^1].Island!;
        int rock = 0, open = 0, roofed = 0, stacks = 0, mouths = 0, rocky = 0;
        foreach (int seed in Seeds.Take(6))
        {
            var plan = new Plan(seed, WorldTables.Game);
            ZoneRule zone = plan.Rules.Zones[^1];
            Island island = plan.Map.Island!;
            int reach = island.Reach + 20;
            ushort beachSand = plan.Rules.Biomes[zone.Strand].Ground;
            Check.That(zone.CoastWall == Tiles.SaltstoneWall && zone.CoastGround == Tiles.DriftSand && beachSand == Tiles.ShoreSand, "The island's coast is saltstone, on the shore's sand and on the same sand under a roof.");
            for (int line = -reach; line <= reach; line += 37)
                foreach (bool down in new[] { false, true })
                    for (int k = -reach; k <= reach; k++)
                    {
                        (int x, int y) = down ? (line, k) : (k, line);
                        if (island.Home(x, y)) continue;
                        double far = island.Shore(x, y);
                        if (far < -shape.RockOut - 2 || far > shape.RockMost + 40 || island.IsleAt(x, y) >= 0 || plan.Map.OfAFarShore(x, y)) continue; // (an isle has its own rock at the water, decision 0272, and a far land a shore of its own, decision 0278)
                        BiomeAt at = plan.Map.At(x, y);
                        BiomeRule biome = plan.Rules.Biomes[at.Biome];
                        Cell cell = ChunkGen.Cell(plan, x, y);
                        // (What a structure lays is its own, written in the land's rock; and a valley that comes down to the coast is its own ground, through the coast's rock: decision 0165.)
                        if (cell.Laid || cell.Vale) continue;
                        if (biome.Flat)
                        {
                            if (cell.Wall == Tiles.None) continue;
                            stacks++;
                            if (cell.Wall != zone.CoastWall || !Tiles.IsWade[cell.Ground] || -far > shape.RockOut + 0.01 || island.Beach(x, y) >= 0.5)
                                Check.Fail($"Seed {seed}: the rock in the sea at ({x}, {y}) is the coast's, in the shallows, within {shape.RockOut} tiles of a shore with no beach ({Tiles.Of(cell.Wall).Name} on {Tiles.Of(cell.Ground).Name}, {-far:0.0} tiles out, a beach of {island.Beach(x, y):0.0}).");
                            continue;
                        }
                        // (A beach's back goes in and out by lobes; and so does the coast's sand in a land that is open to the sky itself.)
                        double beach = plan.Map.BackOf(x, y), from = far - beach;
                        bool sky = Tiles.IsSky[biome.Ground];
                        if (at.Coast == 0)
                        {
                            if (from < (sky ? 2 : shape.RockLeast) - 0.01) Check.Fail($"Seed {seed}: ({x}, {y}), {from:0.0} tiles from the water or the beach's back, has the coast's rock: it goes in {shape.RockLeast} at the least.");
                        }
                        else
                        {
                            if (from >= shape.RockMost + (sky ? 0.75 * BiomeMap.Lobes : 0)) Check.Fail($"Seed {seed}: ({x}, {y}), {from:0.0} tiles in, has the land's own rock: the coast's goes in {shape.RockMost} at the most.");
                            ushort sand = at.Coast == BiomeMap.CoastOpen ? beachSand : zone.CoastGround;
                            if (cell.Wall != Tiles.None)
                            {
                                rock++;
                                if ((cell.Wall != zone.CoastWall && Tiles.RockOf(cell.Wall) != plan.Rules.Biomes[at.Of].SeamWall) || cell.Ground != sand)
                                    Check.Fail($"Seed {seed}: the rock at ({x}, {y}) is the coast's, or a seam in it, on its sand ({Tiles.Of(cell.Wall).Name} on {Tiles.Of(cell.Ground).Name}).");
                            }
                            else if (cell.Ground != Tiles.None)
                            {
                                if (at.Coast == BiomeMap.CoastOpen) open++;
                                else roofed++;
                                if (cell.Ground != sand && cell.Ground != biome.PatchGround && !plan.Rules.Biomes[at.On].Grounds.Any(g => g.Ground == cell.Ground)) Check.Fail($"Seed {seed}: the floor at ({x}, {y}) among the coast's rock is its sand ({Tiles.Of(cell.Ground).Name}).");
                            }
                        }
                        if (beach > 0 || far >= 2) continue;
                        rocky++;
                        if (cell.Wall != Tiles.None || cell.Ground == Tiles.None) continue;
                        mouths++;
                        if (!cell.Planned) Check.Fail($"Seed {seed}: ({x}, {y}), hard by a shore with no beach, is open and no way was planned there: the land's caves close toward such a shore.");
                    }
        }
        Console.WriteLine($"    six islands, along lines 37 tiles apart: {rock} tiles of the coast's rock, {open} of its sand open under the sky and {roofed} under the roof; {stacks} tiles of rock in the shallows; of {rocky} tiles hard by a shore with no beach, {mouths} are open, each where a way was planned");
        Check.That(rock > 2000 && open > 200 && roofed > 200 && stacks > 40 && rocky > 300 && mouths * 3 < rocky, "The coast's rock, its sand under the sky and under the roof, and rock in the shallows are all met; and most of a shore with no beach is rock.");
    }

    // The kinds of a plan's sea, by biome, in their order from the shore out; -1 for the strand, -2 for land.
    static int SeaKind(Plan plan, int x, int y)
    {
        ZoneRule zone = plan.Rules.Zones[^1];
        int biome = plan.Map.At(x, y).Biome;
        if (biome == zone.Strand || zone.FarShores.Any(s => s.Beach == biome)) return -1;
        if (zone.FarShores.Any(s => s.Shelf == biome)) return 1; // (and off a far land's own shore the shelf too, decision 0278)
        if (zone.IsleShallows.Contains(biome) || zone.FarShores.Any(s => s.Shallows == biome)) return 0; // (round an isle the shallows may be of a kind of their own, decision 0272)
        return Array.FindIndex(zone.Sea, k => k.Biome == biome) is >= 0 and int kind ? kind : -2;
    }

    [Test]
    public static void TheSeaGoesFromItsShallowsOutToTheDarkAKindAtATime()
    {
        // Along lines across each island, tile by tile: no two tiles side by side are two kinds of sea apart, land and
        // strand are never beside any sea but the shallows, and every kind is met. And what generation lays is that kind's
        // ground, with nothing on it.
        foreach (int seed in Seeds.Take(8))
        {
            var plan = new Plan(seed);
            ZoneRule zone = plan.Rules.Zones[^1];
            int reach = plan.Map.Island!.Reach + 120;
            var met = new HashSet<int>();
            int looked = 0;
            for (int line = -reach; line <= reach; line += 97)
                foreach (bool down in new[] { false, true })
                {
                    int before = SeaKind(plan, down ? line : -reach, down ? -reach : line);
                    for (int k = -reach + 1; k <= reach; k++)
                    {
                        (int x, int y) = down ? (line, k) : (k, line);
                        int kind = SeaKind(plan, x, y);
                        met.Add(kind);
                        looked++;
                        if (Math.Max(kind, before) >= 1 && Math.Abs(kind - before) > 1)
                            Check.Fail($"Seed {seed}: at ({x}, {y}) the sea goes from its kind {before} to its kind {kind} in one tile (the strand is -1, land -2, the shallows 0).");
                        before = kind;
                        if (kind < 0 || (k & 7) != 0) continue;
                        (ushort ground, ushort wall, ushort thing) = ChunkGen.Tile(plan, x, y);
                        // (In the shallows rock of the coast may stand, a rock or a crag, a clam or a chest that sank: decisions 0163, 0164 and 0168. Nothing stands past them.)
                        bool bare = wall == Tiles.None && thing == Tiles.None, rocks = kind == 0 && (wall == Tiles.None ? thing is Tiles.SeaRock or Tiles.SeaCragWest or Tiles.SeaCragEast or Tiles.CoralClam or Tiles.VioletClam or Tiles.RedCoral or Tiles.BrainCoral or Tiles.TubeCoral : wall == zone.CoastWall && thing == Tiles.None);
                        // (Off a far land's own shore ice swims, in the shallows and out on the shelf: decision 0278.)
                        rocks |= kind <= 1 && wall == Tiles.None && thing is Tiles.Floe or Tiles.GreatFloe or Tiles.Iceberg && plan.Map.OfAFarShore(x, y);
                        // (And off the isle of fire its own black rock stands: decision 0280.)
                        rocks |= kind == 0 && wall == Tiles.None && ground == Tiles.CinderShallows && thing is Tiles.BlackRock or Tiles.BlackCrag;
                        if (ground != plan.Rules.Biomes[plan.Map.At(x, y).Biome].Ground || !(bare || rocks))
                            Check.Fail($"Seed {seed}: the tile ({x}, {y}) of the sea's kind {kind} is its water, with nothing in it but rock and finds in the shallows.");
                    }
                }
            Check.That(Enumerable.Range(-2, zone.Sea.Length + 2).All(met.Contains), $"Seed {seed}: land, strand and every kind of sea were met ({looked} tiles looked at).");
        }
        Check.That(Tiles.IsWade[Tiles.SeaShallows] && !Tiles.NoFooting(Tiles.SeaShallows), "The shallows are waded: feet stand in them.");
        foreach (ushort deep in new[] { Tiles.SeaShelf, Tiles.SeaDeep, Tiles.SeaDusk, Tiles.SeaDark, Tiles.SeaNight })
            Check.That(Tiles.NoFooting(deep) && !Tiles.IsWade[deep], $"Past them no feet stand ({Tiles.Of(deep).Name}).");
    }

    [Test]
    public static void ACragStandsWholeOverItsTwoTiles()
    {
        // Decision 0164. Where eight lines from home meet the shore of four islands, the chunks round the place: every crag's west piece has its east piece on the next tile and the other way round, both
        // in the bare shallows, whichever chunk each lies in; a crag stands only in a square that rocks stand by handfuls in; and the strand's boulders are its own.
        int crags = 0, rocks = 0, boulders = 0, parted = 0;
        foreach (int seed in Seeds.Take(4))
        {
            var plan = new Plan(seed, WorldTables.Game);
            Island island = plan.Map.Island!;
            for (int way = 0; way < 8; way++)
            {
                (int dx, int dy) = way switch { 0 => (1, 0), 1 => (1, 1), 2 => (0, 1), 3 => (-1, 1), 4 => (-1, 0), 5 => (-1, -1), 6 => (0, -1), _ => (1, -1) };
                int out_ = 400;
                while (island.Shore(dx * out_, dy * out_) > 0 && out_ < island.Reach + 40) out_ += 4;
                int cx = Num.FloorDiv(dx * out_, Chunk.Size), cy = Num.FloorDiv(dy * out_, Chunk.Size);
                for (int j = -2; j <= 2; j++)
                    for (int i = -2; i <= 2; i++)
                    {
                        Chunk chunk = ChunkGen.Make(plan, cx + i, cy + j);
                        ushort[] things = chunk.Tiles(TileLayer.Object), grounds = chunk.Tiles(TileLayer.Ground);
                        for (int at = 0; at < things.Length; at++)
                        {
                            ushort thing = things[at];
                            if (thing == Tiles.SeaRock) rocks++;
                            if (thing == Tiles.StrandBoulder)
                            {
                                boulders++;
                                // (On the strand's sand, or on a dry valley's where one comes down to the coast: decision 0165.)
                                if (grounds[at] is not (Tiles.ShoreSand or Tiles.SkySilt)) Check.Fail($"Seed {seed}: a boulder of the strand lies on {Tiles.Of(grounds[at]).Name}.");
                            }
                            if (thing is not (Tiles.SeaCragWest or Tiles.SeaCragEast)) continue;
                            int x = chunk.TileX + at % Chunk.Size, y = chunk.TileY + at / Chunk.Size;
                            bool west = thing == Tiles.SeaCragWest;
                            (ushort ground, ushort wall, ushort other) = ChunkGen.Tile(plan, west ? x + 1 : x - 1, y);
                            if (grounds[at] != Tiles.SeaShallows || ground != Tiles.SeaShallows || wall != Tiles.None || other != (west ? Tiles.SeaCragEast : Tiles.SeaCragWest))
                                Check.Fail($"Seed {seed}: the crag's {(west ? "west" : "east")} piece at ({x}, {y}) has its other piece beside it, both in the bare shallows ({Tiles.Of(other).Name} on {Tiles.Of(ground).Name}).");
                            if (!west) continue;
                            crags++;
                            if ((x + 1) % Chunk.Size == 0) parted++;
                        }
                    }
            }
        }
        Check.That(crags >= 12 && rocks >= 3 * crags && boulders >= 10, $"Crags, rocks and boulders were met ({crags}, {rocks} and {boulders}), the rocks many to a crag.");
        Check.That(parted >= 1, $"Among them a crag whose two tiles lie in two chunks ({parted}).");
        Console.WriteLine($"    over the shores of four islands: {crags} crags ({parted} over two chunks), {rocks} rocks in the sea, {boulders} boulders on the strand");
        Check.That(Tiles.Of(Tiles.SeaCragWest).Piece == 0 && Tiles.Of(Tiles.SeaCragEast).Piece == 1, "A crag's pieces count on from its west end, so that a stroke that breaks one takes both.");
    }

    [Test]
    public static void MostOfTheShoreIsBeachAndTheRestIsRockInTheSea()
    {
        // Round each island's shore, a place every few tiles: where the land beside the water is strand, and how broad.
        double leastShare = 1, mostShare = 0;
        foreach (int seed in Seeds.Take(12))
        {
            var plan = new Plan(seed);
            Island island = plan.Map.Island!;
            int strand = plan.Rules.Zones[^1].Strand, reach = island.Reach + 16, shore = 0, sandy = 0;
            double breadth = 0;
            for (int y = -reach; y <= reach; y += 5)
                for (int x = -reach; x <= reach; x += 5)
                {
                    double far = island.Shore(x, y);
                    if (far <= 0 || far > 2.5) continue; // a tile of land at the water
                    shore++;
                    if (plan.Map.At(x, y).Biome != strand) continue;
                    sandy++;
                    breadth += island.Beach(x, y);
                }
            double share = sandy / (double)shore;
            (leastShare, mostShare) = (Math.Min(leastShare, share), Math.Max(mostShare, share));
            Console.WriteLine($"    seed {seed}: {shore} places along the shore, {share:P0} of them beach, {breadth / Math.Max(1, sandy):0.0} tiles broad on the mean");
            Check.That(shore > 300, $"Seed {seed}: the shore is long ({shore} places looked at).");
            Check.That(share > 0.4 && share < 0.9, $"Seed {seed}: there is beach along most of the shore, and rock in the sea along a good part of it ({share:P0} beach).");
            Check.That(plan.Map.MiddlesOf(strand).Count == 1, $"Seed {seed}: the strand has a place nearest home, where /go strand goes.");
        }
        Console.WriteLine($"    beach along {leastShare:P0} to {mostShare:P0} of a shore");
    }

    [Test]
    public static void TheLandsMeetByHome()
    {
        // The border between the island's lands goes by home (Island.Land): each land has open ground within a few
        // screens of the band, whichever way the seed turns the island, and a good part of what lies round home is its.
        int band = WorldTables.Game.Zones[^2].Outer + (int)WorldShape.Warp, furthest = 0;
        double leastShare = 1;
        foreach (int seed in Seeds)
        {
            var plan = new Plan(seed);
            var held = new Dictionary<int, int>();
            int round = 0;
            for (int y = -RoundHome.Far; y <= RoundHome.Far; y += 8)
                for (int x = -RoundHome.Far; x <= RoundHome.Far; x += 8)
                {
                    if ((long)x * x + (long)y * y < (long)(band + 8) * (band + 8)) continue;
                    round++;
                    int biome = plan.Map.At(x, y).Biome;
                    held[biome] = held.GetValueOrDefault(biome) + 1;
                }
            foreach (int land in plan.Rules.Zones[^1].Lands)
            {
                double share = held.GetValueOrDefault(land) / (double)round;
                leastShare = Math.Min(leastShare, share);
                Check.That(share >= 0.12, $"Seed {seed}: {plan.Rules.Biomes[land].Kind.Title} holds a good part of what lies within {RoundHome.Far} tiles of home ({share:P0}).");
            }
            foreach (int land in plan.Rules.Zones[^1].Lands)
            {
                int nearest = int.MaxValue;
                for (int b = 0; b < Bearing.Turn && nearest > band + 16; b += Bearing.Turn / 128)
                    for (int r = band + 16; r < Math.Min(nearest, band + 260); r += 8)
                    {
                        (int x, int y) = Bearing.Point(b, r);
                        if (plan.Map.At(x, y) is { Weight: 0 } at && at.Biome == land) nearest = r;
                    }
                furthest = Math.Max(furthest, nearest - band);
                Check.That(nearest <= band + 200, $"Seed {seed}: {plan.Rules.Biomes[land].Kind.Title} lies within 200 tiles of the band round home ({(nearest == int.MaxValue ? "not found" : $"{nearest - band} tiles")}).");
            }
        }
        Console.WriteLine($"    each land lies within {furthest} tiles of the band round home, and holds {leastShare:P0} at the least of what lies within {RoundHome.Far} tiles of it, in {Seeds.Length} worlds");
    }

    [Test]
    public static void ABorderOfTheLandsIsComeToFromBothSides()
    {
        // Two tiles side by side in two lands, at a pocket of one land in the other too: both lie in the belt where the two are strewn in each other (decision 0173), so the caves of the one blend with the other's and neither rock nor floor changes at a line; and
        // over the borders of an island as many tiles are of the land across as of their own, or nearly.
        int borders = 0, across = 0;
        foreach (int seed in Seeds.Take(6))
        {
            var plan = new Plan(seed);
            int[] lands = plan.Rules.Zones[^1].Lands;
            int reach = plan.Map.Island!.Reach;
            for (int line = -reach; line <= reach; line += 61)
            {
                BiomeAt before = plan.Map.At(-reach, line);
                for (int x = -reach + 1; x <= reach; x++)
                {
                    BiomeAt at = plan.Map.At(x, line);
                    // (By a beach a land leans toward its sand instead, Blend tiles in from it.)
                    if (at.Biome != before.Biome && lands.Contains(at.Biome) && lands.Contains(before.Biome) && lands.Contains(at.Other) && lands.Contains(before.Other))
                    {
                        borders++;
                        if (at.Of != at.Biome) across++;
                        if (!at.Strewn || !before.Strewn || Math.Abs(at.Weight - before.Weight) > 0.25)
                            Check.Fail($"Seed {seed}: at ({x}, {line}) two lands meet, strewn in each other on both sides of the line, their caves blending ({before.Weight:0.00} and {at.Weight:0.00}).");
                    }
                    before = at;
                }
            }
        }
        Check.That(borders > 40, $"Borders between the lands were crossed ({borders}).");
        Check.That(across > borders / 4 && across < borders * 3 / 4, $"At the line a tile's rock is of the one land as often as of the other, or nearly ({across} of {borders} of the one across).");
    }

    [Test]
    public static void TheShallowsAreWadedAndBuiltOnlyOverBoards()
    {
        // A strip of sand, shallows and the shelf past them, laid by hand: feet go into the shallows and stop at the
        // shelf; nothing stands in the water but on a floor laid there; no fire burns on it.
        var play = new Play(new TextMap(
            "........",
            ".@......",
            "........"));
        World world = play.World;
        for (int y = 0; y < 3; y++)
        {
            world.SetTile(TileLayer.Ground, 3, y, Tiles.ShoreSand);
            world.SetTile(TileLayer.Ground, 4, y, Tiles.SeaShallows);
            world.SetTile(TileLayer.Ground, 5, y, Tiles.SeaShallows);
            world.SetTile(TileLayer.Ground, 6, y, Tiles.SeaShelf);
            world.SetTile(TileLayer.Ground, 7, y, Tiles.SeaDeep);
        }
        Building building = play.Session.Building;
        TileKind torch = Tiles.Of(Tiles.Torch), wall = Tiles.Of(Tiles.EarthWall), boards = Tiles.Named("oak-floor")!;
        Check.That(building.CanPlace(torch, 3, 1) && building.CanPlace(wall, 3, 1), "On the sand one builds as on any ground.");
        Check.That(!building.CanPlace(torch, 4, 1) && !building.CanPlace(wall, 4, 1), "Nothing stands in the shallows.");
        Check.That(building.CanPlace(boards, 4, 1) && building.Place(boards, 4, 1), "But boards are laid over them.");
        Check.That(building.CanPlace(torch, 4, 1) && building.CanPlace(wall, 4, 1), "And on the boards one builds.");
        Check.That(!building.CanPlace(boards, 6, 1) && !building.CanPlace(torch, 6, 1), "Past the shallows nothing is laid: no feet stand there.");

        play.Session.Fires.Light(5.5 * World.TS, 1.5 * World.TS);
        Check.Equal(0, play.Session.Fires.All.Count, "No fire burns on the water.");
        play.Session.Fires.Light(3.5 * World.TS, 1.5 * World.TS);
        Check.Equal(1, play.Session.Fires.All.Count, "One burns on the sand.");

        play.Stand(1.5, 2.5).Walk(1, 0).Step(4);
        double x = play.Player.Body.X / World.TS;
        Check.That(x > 5.2 && x < 6.01, $"Walking east the player wades out through the shallows and stops where the shelf begins ({x:0.00}).");
        Check.That(Tiles.IsWade[world.GetTile(TileLayer.Ground, (int)x, 2)], "They stand in the shallows.");
    }
}
