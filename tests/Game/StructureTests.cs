// Structures (decisions 0052 to 0054): a structure is a definition, laid into letters when it is placed, and every
// chunk it touches stamps its own part. A stamp is laid as it is written in any of its eight turnings; a letter
// means one thing wherever it is read; a structure across chunks is the same whichever chunk is made first; and
// every structure stands where its rules say.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Gen.Forms;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class StructureTests
{
    [Test]
    public static void AStampIsLaidAsItIsWritten()
    {
        // Each turning of rows that look different every way round, written out by hand.
        string[] rows = ["abc", "def"];
        string[][] turned =
        [
            ["abc", "def"], ["da", "eb", "fc"], ["fed", "cba"], ["cf", "be", "ad"],
            ["cba", "fed"], ["ad", "be", "cf"], ["def", "abc"], ["fc", "eb", "da"],
        ];
        for (int t = 0; t < Stamp.Turnings; t++)
            Check.That(Stamp.Turned(rows, t).SequenceEqual(turned[t]), $"Turning {t} is the rows turned a quarter clockwise {t % 4} times{(t >= 4 ? ", then mirrored" : "")}: {string.Join("/", Stamp.Turned(rows, t))}.");

        // The shrine laid each way: its letters are its rows turned, every tile it writes is what its letter means
        // in the biome, and its door turns with it, a way out across the edge it is on.
        var plan = new Plan(1);
        StructureRule shrine = plan.Structures.All[plan.Structures.IndexOf("shrine")];
        int hollows = plan.Rules.IndexOf("hollows");
        (int Dx, int Dy)[] outward = [(0, 1), (-1, 0), (0, -1), (1, 0), (0, 1), (1, 0), (0, -1), (-1, 0)];
        for (int t = 0; t < Stamp.Turnings; t++)
        {
            string[] letters = Stamp.Turned(shrine.Kind.Rows, t);
            var laid = new Laid(shrine, letters, 100, -40, hollows, plan.Rules.Biomes[hollows]);
            Check.Equal((letters[0].Length, letters.Length), (laid.Width, laid.Height), $"Turning {t}: the shrine is as wide and high as its turned rows.");
            for (int j = 0; j < laid.Height; j++)
                for (int i = 0; i < laid.Width; i++)
                    Check.Equal(Letters.Lay(letters[j][i], plan.Rules.Biomes[hollows], shrine.Kind.Legend), laid.At(100 + i, -40 + j), $"Turning {t}: the tile ({i}, {j}) is what its letter '{letters[j][i]}' means.");
            Check.Equal(1, laid.Doors.Count, $"Turning {t}: the shrine has its one door.");
            Door door = laid.Doors[0];
            Check.Equal(Letters.Door, letters[door.Y + 40][door.X - 100], $"Turning {t}: its door is where the turned rows have their '+'.");
            Check.Equal(outward[t], (door.Dx, door.Dy), $"Turning {t}: it opens out across the edge it is on.");
            Check.That(!laid.Covers(door.Out(1).X, door.Out(1).Y), $"Turning {t}: a step out of the door is outside the shrine.");
            Check.Equal(Letters.Go, letters[laid.Go.Y + 40][laid.Go.X - 100], $"Turning {t}: the place /go stands the player is its '@'.");
        }
    }

    [Test]
    public static void ALetterMeansOneThingWhereverItIsRead()
    {
        var plan = new Plan(1);
        BiomeRule hollows = plan.Rules.Biomes[plan.Rules.IndexOf("hollows")], mossdeep = plan.Rules.Biomes[plan.Rules.IndexOf("mossdeep")];
        int fixedLetters = 0;
        for (char c = ' '; c <= '~'; c++)
        {
            if (Letters.Fixed(c) is not { } meant) continue;
            fixedLetters++;
            Check.That(!Letters.IsRelative(c) && c != Letters.Keep, $"'{c}' is a fixed letter and nothing else.");
            Check.Equal(meant, TextMap.Meaning(c), $"The fixed letter '{c}' means in a text map what it means in the table.");
            Check.Equal(meant, Letters.Lay(c, null), $"And laid in no biome.");
            Check.Equal(meant, Letters.Lay(c, hollows), $"And laid in the first area.");
            Check.Equal(meant, Letters.Lay(c, mossdeep), $"And laid in mossdeep.");
        }
        Check.Equal(26, fixedLetters, "Every fixed letter of the text maps is in the table: natural places' seven grounds and the pool's water among them.");

        // Letters relative to a biome mean that biome's own, and in a text map are only marks on earth ground.
        Check.Equal((Tiles.EarthGround, Tiles.EarthWall, Tiles.None), Letters.Lay('W', hollows), "W is the first area's wall, earth on its own ground.");
        Check.Equal((Tiles.StoneGround, Tiles.StoneWall, Tiles.None), Letters.Lay('S', hollows), "S its seam, stone.");
        Check.Equal((Tiles.StoneGround, Tiles.None, Tiles.None), Letters.Lay('P', hollows), "P its patch, slate.");
        Check.Equal((Tiles.EarthGround, Tiles.None, Tiles.Torch), Letters.Lay('L', hollows), "L its light: it lays nothing that glows, so a torch.");
        Check.Equal((Tiles.Loam, Tiles.MossrockWall, Tiles.None), Letters.Lay('W', mossdeep), "In mossdeep, W is mossrock on loam.");
        Check.Equal((Tiles.Loam, Tiles.None, Tiles.Glowcap), Letters.Lay('L', mossdeep), "And L the glowcap it lays loose.");
        foreach (char c in Letters.Relative)
        {
            Check.Equal((Tiles.EarthGround, Tiles.None, Tiles.None), TextMap.Meaning(c), $"In a text map, '{c}' is a mark on earth ground.");
            string? said = null;
            try
            {
                Letters.Lay(c, null);
            }
            catch (InvalidOperationException e)
            {
                said = e.Message;
            }
            Check.That(said != null && said.Contains($"'{c}'", StringComparison.Ordinal) && said.EndsWith('.'), $"'{c}' laid in no biome is refused with a sentence: {said}");
        }
        foreach (char c in "CG+@")
            Check.Equal((hollows.Ground, Tiles.None, Tiles.None), Letters.Lay(c, hollows), $"'{c}' is the biome's ground.");
        Check.Equal(null, Letters.Lay(Letters.Keep, hollows), "'?' lays nothing: the cave stays.");
        string? unknown = null;
        try
        {
            Letters.Lay('q', hollows);
        }
        catch (InvalidOperationException e)
        {
            unknown = e.Message;
        }
        Check.That(unknown != null && unknown.EndsWith('.'), $"A letter of neither the table nor the structure is refused with a sentence: {unknown}");

        // A structure's own letter means what its legend says, in the biome it is laid in.
        StructureKind shrine = Structures.Named("shrine")!;
        Check.Equal((Tiles.StoneGround, Tiles.None, Tiles.LooseStones), Letters.Lay('s', hollows, shrine.Legend), "The shrine's 's' is loose stones on the first area's slate.");
        Check.Equal((Tiles.EarthGround, Tiles.None, Tiles.LooseStones), Letters.Lay('s', mossdeep, shrine.Legend), "And on mossdeep's earth patches in mossdeep.");
    }

    [Test]
    public static void AStructureAcrossChunksIsTheSameWhicheverChunkIsMadeFirst()
    {
        int across = 0, count = 0;
        foreach (int seed in new[] { 1, 42 })
        {
            var plan = new Plan(seed);
            var random = new Mulberry32((uint)seed);
            // Every placement in the golden area and in the border window.
            int tiles = GenTests.Chunks * Chunk.Size, window = GenTests.WindowChunks * Chunk.Size;
            (int wx, int wy) = GenTests.WindowCorner(plan);
            List<Laid> placements = [.. plan.PlacedIn(-tiles, -tiles, tiles - 1, tiles - 1), .. plan.PlacedIn(wx * Chunk.Size, wy * Chunk.Size, wx * Chunk.Size + window - 1, wy * Chunk.Size + window - 1)];
            foreach (Laid laid in placements.Distinct())
            {
                count++;
                // The chunks it touches, made alone, in five orders, by fresh plans: each holds its part as it was laid.
                List<(int Cx, int Cy)> chunks = [];
                for (int cy = Num.FloorDiv(laid.Y, Chunk.Size); cy <= Num.FloorDiv(laid.Y + laid.Height - 1, Chunk.Size); cy++)
                    for (int cx = Num.FloorDiv(laid.X, Chunk.Size); cx <= Num.FloorDiv(laid.X + laid.Width - 1, Chunk.Size); cx++)
                        chunks.Add((cx, cy));
                if (chunks.Count > 1) across++;
                for (int order = 0; order < 5; order++)
                {
                    for (int i = chunks.Count - 1; i > 0; i--)
                    {
                        int j = random.Below(i + 1);
                        (chunks[i], chunks[j]) = (chunks[j], chunks[i]);
                    }
                    var fresh = new Plan(seed);
                    var world = new World(seed);
                    foreach ((int cx, int cy) in chunks) world.AddChunk(ChunkGen.Make(fresh, cx, cy));
                    for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                        for (int x = laid.X; x < laid.X + laid.Width; x++)
                        {
                            if (laid.At(x, y) is not { } written) continue;
                            if (written.Ground != world.GetTile(TileLayer.Ground, x, y) || !Same(written.Wall, world.GetTile(TileLayer.Wall, x, y)) || !Same(written.Object, world.GetTile(TileLayer.Object, x, y)))
                                Check.That(false, $"Seed {seed}: the {plan.Structures.All[laid.Kind].Kind.Name} at ({laid.X}, {laid.Y}) is laid at ({x}, {y}) as its letters say, its chunks made in order {order}.");
                        }
                }
            }
        }
        Check.That(count >= 4, $"Seeds 1 and 42 have structures placed ({count}).");
        Check.That(across > 0, $"Some of them lie across chunks ({across}).");
    }

    // The same tile, or the same thing of crystal in another colour: which one a geode is of is the neighbourhood's, not its letters' (decision 0213).
    static bool Same(ushort says, ushort lies) => says == lies || ofCrystal.Any(first => Tiles.OfHues(says, first) && Tiles.OfHues(lies, first));
    static readonly ushort[] ofCrystal = [Tiles.GeodeWallFirst, Tiles.CrystalWallFirst, .. Tiles.All.ToArray().Where(k => k.Name.EndsWith("-rose", StringComparison.Ordinal)).Select(k => k.Id)];

    [Test]
    public static void EveryStructureStandsWhereItsRulesSay()
    {
        for (int seed = 1; seed <= 600; seed++)
        {
            var plan = new Plan(seed);
            // Every structure built by hand fits somewhere; a natural place, broad and round, may find no room in a seed's
            // first area (PlaceTests.EveryPlaceStandsWhereItsRulesSay holds how often it does).
            foreach (StructureRule rule in plan.Structures.All)
                foreach ((int biome, int count, _) in rule.Sites)
                    if (plan.Rules.Biomes[biome].Zone == 0)
                    {
                        int placed = plan.Placed.Count(l => l.Kind == rule.Index && l.Biome == biome);
                        if (rule.Kind.Form == StructureForm.Ringed) Check.That(placed <= count, $"Seed {seed}: the plan places at most {count} {rule.Kind.Name}s in {plan.Rules.Biomes[biome].Kind.Name}.");
                        else Check.Equal(count, placed, $"Seed {seed}: the plan places its {count} {rule.Kind.Name}s in {plan.Rules.Biomes[biome].Kind.Name}.");
                    }

            var doors = new HashSet<(int, int)>(plan.Placed.SelectMany(l => l.Doors).Select(d => d.Out(Plan.DoorStep)));
            foreach (Laid laid in plan.Placed.Where(l => !plan.Keys.Any(k => k.Laid == l)))
            {
                string name = $"Seed {seed}: the {plan.Structures.All[laid.Kind].Kind.Name} at ({laid.X}, {laid.Y})";
                StructureRule rule = plan.Structures.All[laid.Kind];
                for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                    for (int x = laid.X; x < laid.X + laid.Width; x++)
                    {
                        bool edge = x == laid.X || y == laid.Y || x == laid.X + laid.Width - 1 || y == laid.Y + laid.Height - 1;
                        if (edge && !rule.StandsIn(plan.Map.At(x, y).Biome)) Check.That(false, $"{name}: its edge ({x}, {y}) is in a biome it may stand in.");
                        if ((long)x * x + (long)y * y > (long)Plan.SitesWithin * Plan.SitesWithin) Check.That(false, $"{name}: its tile ({x}, {y}) is within {Plan.SitesWithin} tiles of the centre.");
                        if (Plan.NearStart(x, y, Plan.SitesFromStart)) Check.That(false, $"{name}: its tile ({x}, {y}) keeps {Plan.SitesFromStart} tiles from the start room.");
                        // No chamber nor passage of the cave, however far its edge wanders, reaches within 3 tiles of it.
                        foreach (Chamber chamber in plan.Chambers)
                            if (Math.Sqrt((x - chamber.X) * (x - chamber.X) + (y - chamber.Y) * (y - chamber.Y)) <= chamber.Radius + 1.1 + Plan.SitesFromWays)
                                Check.That(false, $"{name}: its tile ({x}, {y}) keeps {Plan.SitesFromWays} tiles from the chamber at ({chamber.X}, {chamber.Y}).");
                        foreach (Passage passage in plan.Passages)
                        {
                            if (doors.Contains((passage.X1, passage.Y1))) continue; // a passage to a structure's door
                            double reach = passage.Width / 2.0 + 0.35 + 0.33 + Plan.SitesFromWays;
                            if (Ways.FromSegment(x, y, passage.X0, passage.Y0, passage.BendX, passage.BendY) <= reach || Ways.FromSegment(x, y, passage.BendX, passage.BendY, passage.X1, passage.Y1) <= reach)
                                Check.That(false, $"{name}: its tile ({x}, {y}) keeps {Plan.SitesFromWays} tiles from the passage from ({passage.X0}, {passage.Y0}).");
                        }
                    }
                foreach (Laid other in plan.Placed)
                {
                    if (other == laid) continue;
                    int apart = Math.Max(Math.Max(other.X - (laid.X + laid.Width - 1), laid.X - (other.X + other.Width - 1)), Math.Max(other.Y - (laid.Y + laid.Height - 1), laid.Y - (other.Y + other.Height - 1)));
                    Check.That(apart > Plan.SitesApart, $"{name}: it stands {Plan.SitesApart} tiles clear of the one at ({other.X}, {other.Y}) ({apart}).");
                }
            }
        }
    }

    [Test]
    public static void EveryStructureOfAPlotStandsWhereItsRulesSay()
    {
        int shrines = 0, mossdeepPlots = 0;
        for (int seed = 1; seed <= 30; seed++)
        {
            var plan = new Plan(seed);
            for (int py = -6; py < 6; py++)
                for (int px = -6; px < 6; px++)
                {
                    Plot plot = plan.Plots.At(px, py);
                    // (Where something stands that there is a set number of near home, there is little room for a shrine: those plots are not counted, decisions 0053 and 0213.)
                    bool given = plot.Placed.Any(l => plan.Landmarks.Everywhere().Contains(l));
                    if (!given && plot.Biome == plan.Rules.IndexOf("mossdeep")) mossdeepPlots++;
                    foreach (Laid laid in plot.Placed)
                    {
                        StructureRule rule = plan.Structures.All[laid.Kind];
                        string name = $"Seed {seed}: the {rule.Kind.Name} at ({laid.X}, {laid.Y}) in the plot ({px}, {py})";
                        if (!given && rule.Kind.Name == "shrine") shrines++;
                        bool counted = rule.InWorld.Any(site => site.Biome == plot.Biome);
                        Check.That((counted || rule.OneInPlotsOf(plot.Biome) > 0) && laid.Biome == plot.Biome, $"{name} stands by plots in the plot's biome.");
                        // (Of a small place there may be more, by plots: decision 0213.)
                        if (counted && !rule.OnBorder && !(rule.Kind.Small && !plan.Landmarks.Everywhere().Contains(laid))) Check.That(plan.Landmarks.Everywhere().Contains(laid) && plot.Placed.TakeWhile(l => plan.Landmarks.Everywhere().Contains(l)).Contains(laid),
                            $"{name}, which there is a set number of in the world, is laid before any that is not.");
                        // One broader than a plot lies over so many beside each other (decision 0137), inside them all together by as much.
                        int first = laid.X - Plots.Reach, last = laid.X + laid.Width - 1 + Plots.Reach;
                        Check.That(plot.Inside(plot.X, laid.Y - Plots.Reach) && plot.Inside(plot.X, laid.Y + laid.Height - 1 + Plots.Reach) && Plots.Of(first) <= px && px <= Plots.Of(last) && Plots.Of(last) - Plots.Of(first) < rule.Kind.PlotsAcross,
                            $"{name} lies inside its plot by {Plots.Reach} tiles.");
                        for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                            for (int x = laid.X; x < laid.X + laid.Width; x++)
                            {
                                bool edge = x == laid.X || y == laid.Y || x == laid.X + laid.Width - 1 || y == laid.Y + laid.Height - 1;
                                if (edge && !rule.StandsIn(plan.Map.At(x, y).Biome)) Check.That(false, $"{name}: its edge ({x}, {y}) is in a biome it may stand in.");
                            }
                        foreach (Door door in laid.Doors)
                            Check.That(Plot.Ground(plan, door.Out(Plan.DoorStep).X, door.Out(Plan.DoorStep).Y), $"{name}: the passage to its door ends on ground a plot plans.");
                        foreach (Laid other in plot.Placed)
                            if (other != laid)
                                Check.That(other.X > laid.X + laid.Width - 1 + Plot.StructuresApart || laid.X > other.X + other.Width - 1 + Plot.StructuresApart ||
                                    other.Y > laid.Y + laid.Height - 1 + Plot.StructuresApart || laid.Y > other.Y + other.Height - 1 + Plot.StructuresApart, $"{name} stands clear of the one at ({other.X}, {other.Y}).");
                        foreach (Chamber hollow in plot.Hollows)
                            Check.That(Plan.FromRect(hollow.X, hollow.Y, laid.X, laid.Y, laid.X + laid.Width - 1, laid.Y + laid.Height - 1) > hollow.Radius + Ways.ChamberWanders + 2,
                                $"{name}: the hollow at ({hollow.X}, {hollow.Y}) keeps off it.");
                    }
                }
        }
        // One plot in six of mossdeep is given a shrine; a few find no place that fits.
        double share = shrines / (double)mossdeepPlots;
        Check.That(share > 1 / 12.0 && share <= 1 / 5.0, $"About one plot of mossdeep in six has a shrine ({shrines} in {mossdeepPlots}).");
    }

    [Test]
    public static void AGrownWarrenIsWholeAndHasADoor()
    {
        GrownRule rule = Structures.Named("warren")!.Grown!;
        int side = rule.Slots * rule.SlotSize, mostSteps = 0, allRooms = 0, lights = 0, places = 0;
        var roomsGrown = new HashSet<int>();
        for (uint n = 1; n <= 2000; n++)
        {
            string[] rows = Grown.Lay(rule, new Mulberry32(n), out int steps, out int rooms);
            mostSteps = Math.Max(mostSteps, steps);
            roomsGrown.Add(rooms);
            allRooms += rooms;
            lights += rows.Sum(r => r.Count(c => c == Letters.Light));
            places += rows.Sum(r => r.Count(c => c == Letters.Creature));
            Check.That(rooms >= rule.FewestRooms && rooms <= rule.MostRooms, $"Warren {n} grew {rooms} rooms, from {rule.FewestRooms} to {rule.MostRooms}.");
            Check.That(rows.Length == side && rows.All(r => r.Length == side), $"Warren {n} is {side} tiles square.");
            Check.Equal(1, rows.Sum(r => r.Count(c => c == Letters.Go)), $"Warren {n} has one place to stand.");
            List<(int X, int Y)> doors = [];
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                    if (rows[y][x] == Letters.Door) doors.Add((x, y));
            Check.Equal(1, doors.Count, $"Warren {n} has one door.");
            (int dx, int dy) = doors[0];
            Check.That((dx == 0 || dx == side - 1) != (dy == 0 || dy == side - 1), $"Warren {n}'s door ({dx}, {dy}) is on its edge, not at a corner.");

            // Whole: every tile of its rooms and ways is walked to from its door, through nothing it walls.
            bool Floor(int x, int y) => x >= 0 && y >= 0 && x < side && y < side && rows[y][x] is not (Letters.Wall or Letters.Keep);
            var reached = new Reach((0, 0, side - 1, side - 1), (x, y) => Floor(x, y) ? Reach.Free : Reach.Never, (dx, dy));
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                    if (Floor(x, y) && !reached.Reached((x, y))) Check.That(false, $"Warren {n}: its floor ({x}, {y}) is walked to from its door.");
            // And walled: no floor of it touches the cave it leaves.
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                    if (Floor(x, y) && rows[y][x] != Letters.Door && new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Any(o => x + o.Item1 < 0 || y + o.Item2 < 0 || x + o.Item1 >= side || y + o.Item2 >= side || rows[y + o.Item2][x + o.Item1] == Letters.Keep))
                        Check.That(false, $"Warren {n}: its floor ({x}, {y}) is walled from the cave, but at its door.");
        }
        Check.That(mostSteps <= Grown.MostSteps(rule.Slots), $"No walk took more than {Grown.MostSteps(rule.Slots)} steps ({mostSteps}).");
        Check.That(roomsGrown.Count >= 3, $"Warrens grow to several sizes ({string.Join(", ", roomsGrown.Order())} rooms).");
        Check.That(Math.Abs(lights / (double)allRooms - 1.0 / rule.LightOneIn) < 0.05, $"A light burns in about one room in {rule.LightOneIn} ({lights} in {allRooms}).");
        Check.That(Math.Abs(places / (double)allRooms - 1.0 / rule.LifeOneIn) < 0.05, $"A place for a creature is in about one room in {rule.LifeOneIn} ({places} in {allRooms}).");

        // Placed in the world, a warren can be walked into, every room of it, from where the passage to its door ends.
        int placed = 0;
        foreach (int seed in new[] { 1, 42 })
        {
            var plan = new Plan(seed);
            int warren = plan.Structures.IndexOf("warren"), far = RoundHome.Far + 16;
            foreach (Laid laid in plan.PlacedIn(-far, -far, far, far).Where(l => l.Kind == warren).Take(3))
            {
                placed++;
                Check.Equal(plan.Rules.IndexOf("cinderways"), laid.Biome, $"Seed {seed}: the warren at ({laid.X}, {laid.Y}) is laid in cinderways.");
                Reach reached = Walked(plan, laid);
                Check.That(reached.Reached(laid.Go), $"Seed {seed}: the warren at ({laid.X}, {laid.Y}) is walked into from its door, to ({laid.Go.X}, {laid.Go.Y}).");
                foreach ((int x, int y) in laid.Creatures)
                    Check.That(reached.Reached((x, y)), $"Seed {seed}: its place for a creature ({x}, {y}) is walked to.");
            }
        }
        Check.That(placed >= 4, $"Seeds 1 and 42 have warrens in cinderways ({placed} looked at).");
    }

    [Test]
    public static void JoinedPiecesMeetAtTheirDoorsAndNeverOverlap()
    {
        StructureKind barrow = Structures.Named("barrow")!;
        var plan = new Plan(1);
        BiomeRule mossdeep = plan.Rules.Biomes[plan.Rules.IndexOf("mossdeep")];
        var sizes = new HashSet<int>();
        int mostTries = 0;
        for (uint n = 1; n <= 2000; n++)
        {
            string[] rows = Joined.Lay(barrow, new Mulberry32(n), out var pieces, out var met, out int tries, out int opened);
            string name = $"Barrow {n}";
            sizes.Add(pieces.Count);
            mostTries = Math.Max(mostTries, tries);
            int across = rows[0].Length, down = rows.Length;
            Check.That(rows.All(r => r.Length == across) && across <= barrow.Spread && down <= barrow.Spread, $"{name} is a rectangle no more than {barrow.Spread} tiles a side ({across} by {down}).");
            Check.That(pieces.Count >= 1 && pieces.Count <= Joined.MostPieces, $"{name} joins from 1 to {Joined.MostPieces} pieces ({pieces.Count}).");
            Check.That(tries <= Joined.MostTries * opened, $"{name} gave each door at most {Joined.MostTries} pieces ({tries} tries for {opened} doors).");

            // No two pieces overlap; every door met lies beside the door that meets it; every piece is joined to the first.
            for (int a = 0; a < pieces.Count; a++)
                for (int b = a + 1; b < pieces.Count; b++)
                {
                    var (p, q) = (pieces[a], pieces[b]);
                    if (p.X < q.X + q.Width && q.X < p.X + p.Width && p.Y < q.Y + q.Height && q.Y < p.Y + p.Height)
                        Check.That(false, $"{name}: its pieces {a} and {b} overlap.");
                }
            foreach ((int ax, int ay, int bx, int by) in met)
                Check.Equal(1, Math.Abs(ax - bx) + Math.Abs(ay - by), $"{name}: the doors met at ({ax}, {ay}) and ({bx}, {by}) lie side by side.");
            Check.Equal(pieces.Count - 1, met.Count, $"{name}: each piece but the first was joined at one door.");

            // One door on its edge, one place to stand, and every floor of it walked to from its door, walled from the cave.
            List<(int X, int Y)> doors = [];
            for (int y = 0; y < down; y++)
                for (int x = 0; x < across; x++)
                    if (rows[y][x] == Letters.Door) doors.Add((x, y));
            Check.Equal(1, doors.Count, $"{name} has one door, its way in.");
            Check.That((doors[0].X == 0 || doors[0].X == across - 1) != (doors[0].Y == 0 || doors[0].Y == down - 1), $"{name}'s door is on its edge, not at a corner.");
            Check.Equal(1, rows.Sum(r => r.Count(c => c == Letters.Go)), $"{name} has one place to stand.");
            bool Floor(int x, int y) => x >= 0 && y >= 0 && x < across && y < down && rows[y][x] != Letters.Keep && Letters.Lay(rows[y][x], mossdeep, barrow.Legend) is { Wall: Tiles.None };
            var reached = new Reach((0, 0, across - 1, down - 1), (x, y) => Floor(x, y) ? Reach.Free : Reach.Never, doors[0]);
            for (int y = 0; y < down; y++)
                for (int x = 0; x < across; x++)
                {
                    if (!Floor(x, y)) continue;
                    if (!reached.Reached((x, y))) Check.That(false, $"{name}: its floor ({x}, {y}) is walked to from its door.");
                    if ((x, y) != doors[0] && new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Any(o => x + o.Item1 < 0 || y + o.Item2 < 0 || x + o.Item1 >= across || y + o.Item2 >= down || rows[y + o.Item2][x + o.Item1] == Letters.Keep))
                        Check.That(false, $"{name}: its floor ({x}, {y}) is walled from the cave, but at its door.");
                }
        }
        Check.That(sizes.Count >= 5 && sizes.Max() >= 8, $"Barrows join many numbers of pieces ({string.Join(", ", sizes.Order())}).");

        // Placed in the world, a barrow can be walked into, from where the passage to its door ends, to its place to stand
        // and every place for a creature.
        int placed = 0;
        foreach (int seed in new[] { 1, 42, 7 })
        {
            var world = new Plan(seed);
            int kind = world.Structures.IndexOf("barrow"), far = RoundHome.Far + 16;
            foreach (Laid laid in world.PlacedIn(-far, -far, far, far).Where(l => l.Kind == kind).Take(3))
            {
                placed++;
                Reach reached = Walked(world, laid);
                Check.That(reached.Reached(laid.Go), $"Seed {seed}: the barrow at ({laid.X}, {laid.Y}) is walked into from its door.");
                // Its floor is stone throughout: where the player stands, its guardians' places and its lights too.
                for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                    for (int x = laid.X; x < laid.X + laid.Width; x++)
                        if (laid.At(x, y) is { Wall: Tiles.None } floor && floor.Ground != Tiles.StoneGround)
                            Check.That(false, $"Seed {seed}: the barrow's floor at ({x}, {y}) is stone.");
                foreach ((int x, int y) in laid.Creatures)
                    Check.That(reached.Reached((x, y)), $"Seed {seed}: its place for a creature ({x}, {y}) is walked to.");
            }
        }
        Check.That(placed >= 3, $"Seeds 1, 42 and 7 have barrows in mossdeep ({placed} looked at).");
    }

    // Every tile walked to from where the passage to a structure's door ends, in the chunks round it as a fresh plan makes them.
    static Reach Walked(Plan plan, Laid laid)
    {
        var world = new World(plan.Seed);
        int cx0 = Num.FloorDiv(laid.X, Chunk.Size) - 1, cy0 = Num.FloorDiv(laid.Y, Chunk.Size) - 1;
        int cx1 = Num.FloorDiv(laid.X + laid.Width - 1, Chunk.Size) + 1, cy1 = Num.FloorDiv(laid.Y + laid.Height - 1, Chunk.Size) + 1;
        for (int cy = cy0; cy <= cy1; cy++)
            for (int cx = cx0; cx <= cx1; cx++)
                world.AddChunk(ChunkGen.Make(plan, cx, cy));
        var inside = (cx0 * Chunk.Size, cy0 * Chunk.Size, (cx1 + 1) * Chunk.Size - 1, (cy1 + 1) * Chunk.Size - 1);
        return new Reach(world, inside, digs: false, laid.Doors[0].Out(Plan.DoorStep));
    }

    [Test]
    public static void TheGroundRoundAStructureComesInBaysAndNeverInAPocketItWallsIn()
    {
        // A stamp walling in a '?' of its own, with a '?' at a corner that reaches its edge.
        var plan = new Plan(1);
        StructureRule shrine = plan.Structures.All[plan.Structures.IndexOf("shrine")];
        string[] rows = ["?WWWWW", "WW?W@W", "WWWWGW", "WWW+WW"];
        var laid = new Laid(shrine, rows, 40, 40, 0, plan.Rules.Biomes[0], 7);
        Check.That(laid.Shuts(42, 41) && laid.Shuts(41, 40) && !laid.Shuts(40, 40) && !laid.Shuts(46, 41),
            "It shuts what it writes and the '?' it walls in; not its '?' at a corner, which reaches its edge, nor the cave round it.");
        // Its bays, each a tile or two off its edge; a bay wide enough to cover it all opens none of what it shuts.
        Check.That(laid.Bays.Count >= 1 && laid.Bays.All(b => !laid.Covers(b.X, b.Y) && laid.Near(b.X, b.Y, Clearing.BayFarthest)),
            "It has its bays, each just off its edge.");
        var wide = new Laid(shrine, rows, 40, 40, 0, plan.Rules.Biomes[0], 7);
        for (int y = 38; y < 46; y++)
            for (int x = 38; x < 48; x++)
                if (wide.Shuts(x, y) && wide.Hugs(x, y, 9)) Check.That(false, $"Its bays open nothing it shuts ({x}, {y}).");

        // Over many structures, the ground just outside their walls is opened in a few bays, not all round: the rock comes
        // up to a wall in most places, and no run of open ground along a side is longer than a bay or two.
        int rim = 0, open = 0, structures = 0, longest = 0;
        for (int seed = 1; seed <= 12; seed++)
        {
            var world = new Plan(seed);
            int far = RoundHome.Far;
            foreach (Laid each in world.PlacedIn(-far, -far, far, far).Where(l => world.Keys.All(k => k.Laid != l)))
            {
                structures++;
                for (int y = each.Y - 1; y <= each.Y + each.Height; y++)
                    for (int x = each.X - 1; x <= each.X + each.Width; x++)
                    {
                        // A tile beside a wall of it, outside it: where a ditch would run.
                        if (each.Covers(x, y) || !new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Any(d => each.At(x + d.Item1, y + d.Item2) is { Wall: not Tiles.None })) continue;
                        rim++;
                        if (each.Hugs(x, y, Ways.Wander(world, x, y))) open++;
                    }
                // The runs of open ground along each side, a tile out.
                foreach ((int x0, int y0, int dx, int dy, int length) in new[] { (each.X, each.Y - 1, 1, 0, each.Width), (each.X, each.Y + each.Height, 1, 0, each.Width),
                    (each.X - 1, each.Y, 0, 1, each.Height), (each.X + each.Width, each.Y, 0, 1, each.Height) })
                {
                    int run = 0;
                    for (int k = 0; k < length; k++)
                    {
                        run = each.Hugs(x0 + dx * k, y0 + dy * k, Ways.Wander(world, x0 + dx * k, y0 + dy * k)) ? run + 1 : 0;
                        longest = Math.Max(longest, run);
                    }
                }
            }
        }
        double share = open / (double)rim;
        Console.WriteLine($"    the bays open {share:0.00} of the tiles beside {structures} structures' walls; the longest run of them along a side is {longest} tiles");
        Check.That(share >= 0.05 && share <= 0.35, $"Bays open some of the ground beside a structure's walls, not most of it ({share:0.00} of {rim} tiles).");
        Check.That(longest <= 16, $"No run of open ground along a structure's side is longer than 16 tiles, half a warren's side ({longest}).");
    }

    [Test]
    public static void StructuresThatWillNotDoAreRefusedWithASentence()
    {
        StructureKind shrine = Structures.Named("shrine")!;
        (string What, StructureKind Kind)[] wrong =
        [
            ("a biome that is not", shrine with { Sites = [new() { Biome = "nowhere", Count = 1 }] }),
            ("a band of solid rock", shrine with { Sites = [new() { Biome = "rimstone", OneIn = 3 }] }),
            ("a count in the ring", shrine with { Sites = [new() { Biome = "mossdeep", Count = 2 }] }),
            ("plots in the first area", shrine with { Sites = [new() { Biome = "hollows", OneIn = 2 }] }),
            ("a letter that means nothing", shrine with { Rows = ["WWW", "W@q", "W+W"] }),
            ("rows of two lengths", shrine with { Rows = ["WWW", "W@", "W+W"] }),
            ("no place to stand", shrine with { Rows = ["WWW", "WGW", "W+W"] }),
            ("two places to stand", shrine with { Rows = ["W@W", "W@W", "W+W"] }),
            ("no door", shrine with { Rows = ["WWW", "W@W", "WWW"] }),
            ("a door at a corner", shrine with { Rows = ["WWW", "W@W", "WW+"] }),
            ("a door inside", shrine with { Rows = ["WWWW", "W@+W", "WWWW"] }),
            ("a letter of its own that is a letter already", shrine with { Legend = [new() { Letter = 'W', Object = "torch" }] }),
            ("a letter of its own with a wall and a ground", shrine with { Legend = [new() { Letter = 's', Wall = "stone-wall", Ground = "loam" }] }),
            ("a letter of its own naming no tile", shrine with { Legend = [new() { Letter = 's', Object = "cheese" }] }),
            ("a letter of its own with a ground for a wall", shrine with { Legend = [new() { Letter = 's', Wall = "loam" }] }),
            ("a grown form with no rule", shrine with { Form = StructureForm.Grown, Sites = [new() { Biome = "cinderways", OneIn = 3 }] }),
            ("rooms larger than a slot holds", Structures.Named("warren")! with { Grown = new() { SlotSize = 6, Largest = 5 } }),
            ("no rooms", Structures.Named("warren")! with { Grown = new() { FewestRooms = 0, MostRooms = 0 } }),
            ("no pieces", Structures.Named("barrow")! with { Pieces = [] }),
            ("no piece to enter by", Structures.Named("barrow")! with { Pieces = [.. Structures.Named("barrow")!.Pieces.Where(p => !p.Entry)] }),
            ("a piece with no door", Structures.Named("barrow")! with { Pieces = [.. Structures.Named("barrow")!.Pieces, new() { Rows = ["###", "#,#", "###"] }] }),
            ("a piece with a wall inside its door", Structures.Named("barrow")! with { Pieces = [.. Structures.Named("barrow")!.Pieces, new() { Rows = ["#+#", "###", "#+#"] }] }),
            ("a piece to stand in that is not an entry", Structures.Named("barrow")! with { Pieces = [.. Structures.Named("barrow")!.Pieces, new() { Rows = ["#+#", "#@#", "#+#"] }] }),
            ("a floor that is no ground", shrine with { Floor = "stone-wall" }),
            ("a floor that is no tile", shrine with { Floor = "marble" }),
            ("a stamp wider than a plot holds, in plots", shrine with { Sites = [new() { Biome = "mossdeep", OneIn = 6 }], Rows = ["W" + new string('G', 55) + "W", "W" + new string('G', 27) + "@" + new string('G', 27) + "W", "WWW+" + new string('W', 53)] }),
            ("a stamp taller than a plot holds, in plots", shrine with { Sites = [new() { Biome = "mossdeep", OneIn = 6 }], Rows = [.. Enumerable.Repeat("WGW", 56), "W@W", "W+W"] }),
            ("a warren grown wider than a plot holds", Structures.Named("warren")! with { Grown = Structures.Named("warren")!.Grown! with { Slots = 8 } }),
            ("a barrow spread wider than a plot holds", Structures.Named("barrow")! with { Spread = 57 }),
        ];
        foreach ((string what, StructureKind kind) in wrong)
        {
            string? said = null;
            try
            {
                _ = new Plan(1, WorldTables.Game with { Structures = [kind], Keys = [], Masses = [] });
            }
            catch (InvalidOperationException e)
            {
                said = e.Message;
            }
            Check.That(said != null && said.StartsWith("The world's tables will not do: ", StringComparison.Ordinal) && said.EndsWith('.'), $"A structure with {what} is refused with a sentence: {said}");
        }
        string? twice = null;
        try
        {
            _ = new Plan(1, WorldTables.Game with { Structures = [shrine, shrine], Keys = [], Masses = [] });
        }
        catch (InvalidOperationException e)
        {
            twice = e.Message;
        }
        Check.That(twice != null && twice.Contains("Two structures", StringComparison.Ordinal), $"Two structures of one name are refused: {twice}");
        Check.That(new Plan(1, WorldTables.Game with { Structures = [], Keys = [], Masses = [] }).Placed.Count == 0, "A world of caves alone has no structures.");

        // A key place that will not do is refused too.
        StructureKind gate = Structures.Named("gate")!;
        (string What, WorldTables Tables)[] keys =
        [
            ("a structure that is not", WorldTables.Game with { Keys = [Structures.Keys[0] with { Structure = "tower" }] }),
            ("a zone with no band beyond it", WorldTables.Game with { Keys = [Structures.Keys[0] with { Zone = "ring" }] }),
            ("a gate that turns by itself", WorldTables.Game with { Structures = [.. Structures.All.Where(k => k.Name != "gate"), gate with { Turns = true }] }),
            ("a gate with one door", WorldTables.Game with { Structures = [.. Structures.All.Where(k => k.Name != "gate"), gate with { Rows = ["%+%", "S@S", "SSS"] }] }),
            ("more of them than fit round a turn", WorldTables.Game with { Keys = [Structures.Keys[0] with { Count = 4 }] }),
            ("more than fit round a turn with the room a bearing's error needs", WorldTables.Game with { Keys = [Structures.Keys[0] with { Count = 3, Apart = 115 }] }),
        ];
        foreach ((string what, WorldTables tables) in keys)
        {
            string? said = null;
            try
            {
                _ = new Plan(1, tables);
            }
            catch (InvalidOperationException e)
            {
                said = e.Message;
            }
            Check.That(said != null && said.StartsWith("The world's tables will not do: ", StringComparison.Ordinal) && said.EndsWith('.'), $"A key place with {what} is refused with a sentence: {said}");
        }
    }
}
