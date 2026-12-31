// The spawn director (decision 0062): creatures come only where a line of the spawn table says, in the band of tiles
// round the player, never on a lit tile, never past a cap or into a crowd; a quiet world and a beat no line could pass
// draw no chance; nothing comes while time passes at once. On worlds made by hand, with tables made for the test.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SpawningTests
{
    const int TS = World.TS;

    // Two biomes felt from their own rock: earth to the west, stone to the east.
    static readonly BiomeKind Earthy = TestTables.Earthy with { Felt = new() { Counts = [("earth-wall", 1), ("earth-ground", 1)], AtLeast = 1500, Rank = 1 } };
    static readonly BiomeKind Stony = TestTables.Stony with { Felt = new() { Counts = [("stone-wall", 1), ("stone-ground", 1)], AtLeast = 1500, Rank = 1 } };

    // The two biomes in the ring, nothing else felt, and these lines.
    static WorldTables Tables(params SpawnRule[] lines)
    {
        WorldTables tables = TestTables.Ringed(1, Earthy, Stony);
        return tables with { Biomes = [.. tables.Biomes.Select(b => b.Zone == "ring" ? b : b with { Felt = null })], Spawns = lines };
    }

    // A mossback on earth in the earthy biome and a cinderback on stone in the stony one, at once and as often as can be.
    static readonly SpawnRule OnEarth = new() { Creature = "mossback", Biome = "earthy", On = ["earth-ground"], OneIn = 1, Cap = 8, Crowd = 8 };
    static readonly SpawnRule OnStone = new() { Creature = "cinderback", Biome = "stony", On = ["stone-ground"], OneIn = 1, Cap = 8, Crowd = 8 };

    // A cave of width × height tiles: earth to the west of the middle and stone to the east, a wall in five, a torch here
    // and there; the player at the middle unless a place is given.
    static TextMap Cave(int width = 96, int height = 96, (int X, int Y)? player = null)
    {
        (int px, int py) = player ?? (width / 2, height / 2);
        var rows = new string[height];
        for (int y = 0; y < height; y++)
        {
            var row = new char[width];
            for (int x = 0; x < width; x++)
            {
                uint h = Hash.Bits(x, y, 0x5EA);
                bool west = x < width / 2;
                row[x] = (x, y) == (px, py) ? '@' : h % 150 == 0 ? 't' : h % 5 == 0 ? (west ? 'e' : '#') : west ? '.' : ',';
            }
            rows[y] = new string(row);
        }
        return new TextMap(rows);
    }

    // Steps a session and hands each creature the director brought to `came` on the tick it came; lets them go after,
    // if asked, so that more can come.
    static void Watch(Play play, int ticks, Action<Mob> came, bool letGo = true)
    {
        GameSession s = play.Session;
        for (int t = 0; t < ticks; t++)
        {
            int next = s.Mobs.NextId;
            s.Step();
            foreach (Mob mob in s.Mobs.All.Where(m => m.Id >= next).ToList())
            {
                Check.That(mob.Roaming, "What the director brings roams.");
                came(mob);
                if (letGo) s.Mobs.LetGo(mob);
            }
        }
    }

    // Steps a session and hands each group the director brought (all that came on one tick: the first is its leader)
    // to `came` on the tick it came, then lets them go.
    static void WatchGroups(Play play, int ticks, Action<List<Mob>> came)
    {
        GameSession s = play.Session;
        for (int t = 0; t < ticks; t++)
        {
            int next = s.Mobs.NextId;
            s.Step();
            List<Mob> group = [.. s.Mobs.All.Where(m => m.Id >= next).OrderBy(m => m.Id)];
            if (group.Count == 0) continue;
            came(group);
            foreach (Mob mob in group) s.Mobs.LetGo(mob);
        }
    }

    // True if two tiles are joined by tiles feet can enter, 4-connected, within the square of GroupReach round the first.
    static bool Joined(World world, (int X, int Y) from, (int X, int Y) to)
    {
        var seen = new HashSet<(int, int)> { from };
        var queue = new Queue<(int X, int Y)>([from]);
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            if ((x, y) == to) return true;
            foreach ((int nx, int ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                if (Math.Abs(nx - from.X) <= Spawning.GroupReach && Math.Abs(ny - from.Y) <= Spawning.GroupReach && !Body.Blocked(world, nx, ny) && seen.Add((nx, ny)))
                    queue.Enqueue((nx, ny));
        }
        return false;
    }

    static (int X, int Y) TileOf(Mob mob) => (Num.FloorToInt(mob.Body.X / TS), Num.FloorToInt(mob.Body.Y / TS));

    static (int X, int Y) TileOf(Player player) => (Num.FloorToInt(player.Body.X / TS), Num.FloorToInt(player.Body.Y / TS));

    [Test]
    public static void CreaturesComeOnlyWhereARuleSays()
    {
        Play play = new Play(Cave(), tables: Tables(OnEarth with { GroupMost = 5 }, OnStone with { GroupMost = 5 })).Spawning();
        GameSession s = play.Session;
        int earthy = s.Rules.IndexOf("earthy"), stony = s.Rules.IndexOf("stony");
        var brought = new Dictionary<ushort, int>();
        Watch(play, 20_000, mob =>
        {
            (int x, int y) = TileOf(mob);
            bool mossback = mob.Kind.Id == Creatures.Mossback;
            Check.Equal(mossback ? Tiles.EarthGround : Tiles.StoneGround, s.World.GetTile(TileLayer.Ground, x, y), $"The {mob.Kind.Name} at ({x}, {y}) stands on its line's ground.");
            Check.Equal(mossback ? earthy : stony, s.Felt.At(x, y), $"The {mob.Kind.Name} at ({x}, {y}) is in its line's felt biome.");
            Check.That(!s.Census.Lit(x, y), $"The {mob.Kind.Name} at ({x}, {y}) is on a dark tile.");
            Check.That(Body.Blocked(s.World, x, y) == false, $"The {mob.Kind.Name} at ({x}, {y}) stands where feet can.");
            Check.Equal((x + 0.5) * TS, mob.Body.X, "It stands in the middle of its tile.");
            brought[mob.Kind.Id] = brought.GetValueOrDefault(mob.Kind.Id) + 1;
        });
        Console.WriteLine($"  spawning: {s.Spawning.Came} came in 20,000 ticks, of {s.Spawning.Tried} places tried");
        Check.That(brought.GetValueOrDefault(Creatures.Mossback) > 100 && brought.GetValueOrDefault(Creatures.Cinderback) > 100,
            $"Both lines brought many ({brought.GetValueOrDefault(Creatures.Mossback)} mossbacks, {brought.GetValueOrDefault(Creatures.Cinderback)} cinderbacks).");
    }

    [Test]
    public static void CreaturesComeOnlyInTheBand()
    {
        Play play = new Play(Cave(160, 160), tables: Tables(OnEarth with { GroupLeast = 5, GroupMost = 5 }, OnStone with { GroupLeast = 5, GroupMost = 5 })).Spawning();
        GameSession s = play.Session;
        int came = 0, nearest = int.MaxValue, farthest = 0;
        (int X, int Y)[] stands = [(80, 80), (60, 70), (100, 90), (75, 110)];
        foreach ((int sx, int sy) in stands)
        {
            play.Stand(sx + 0.5, sy + 0.5);
            Watch(play, 4_000, mob =>
            {
                (int x, int y) = TileOf(mob);
                (int px, int py) = TileOf(play.Player);
                int far = Math.Max(Math.Abs(x - px), Math.Abs(y - py));
                Check.That(far >= Spawning.Near && far <= Spawning.Far, $"A {mob.Kind.Name} came {far} tiles from the player, across or down: in the band of {Spawning.Near} to {Spawning.Far}.");
                (nearest, farthest) = (Math.Min(nearest, far), Math.Max(farthest, far));
                came++;
            });
        }
        Check.That(came > 200, $"Many came ({came}).");
        Check.That(nearest == Spawning.Near && farthest == Spawning.Far, $"They came across the whole band ({nearest} to {farthest}).");
    }

    [Test]
    public static void CapsAndCrowdsHold()
    {
        // Ten chunks wide, the player in the third: the ninth chunk is six away, loaded and not stepped.
        SpawnRule earth = OnEarth with { Cap = 6, Crowd = 3 }, stone = OnStone with { Cap = 4, Crowd = 3 };
        Play play = new Play(Cave(160, 96, (40, 48)), tables: Tables(earth, stone)).Spawning();
        GameSession s = play.Session;
        play.Step(GameSession.Tick);
        // Two roaming mossbacks in a chunk that is loaded but not stepped: they count to the cap and to the most.
        Mob[] frozen = [play.Spawn(Creatures.Mossback, 136.5, 40.5, roaming: true), play.Spawn(Creatures.Mossback, 138.5, 40.5, roaming: true)];
        Check.That(frozen.All(m => !s.Keeping.IsActive(m.Body.X, m.Body.Y)), "The two stand where creatures are not stepped.");
        // Guardians, far from where the lines come: they count to no cap (that they count to a crowd is
        // AGuardianCountsToACrowd's to show).
        for (int i = 0; i < 6; i++) play.Spawn(Creatures.Mossback, 10.5 + i * 2, 20.5);

        int most = 0, mossbacks = 0;
        // (Under 20 s, so that the two far away are not yet let go.)
        Watch(play, 1_150, mob =>
        {
            (int x, int y) = TileOf(mob);
            int crowd = s.Mobs.All.Count(m => m != mob && Math.Max(Math.Abs(TileOf(m).X - x), Math.Abs(TileOf(m).Y - y)) <= Spawning.CrowdReach);
            Check.That(crowd < 3, $"A {mob.Kind.Name} came at ({x}, {y}) with {crowd} creatures within {Spawning.CrowdReach} tiles: fewer than its crowd of 3.");
            int ofKind = s.Mobs.All.Count(m => m.Roaming && m.Kind == mob.Kind);
            int cap = mob.Kind.Id == Creatures.Mossback ? 6 : 4;
            Check.That(ofKind <= cap, $"No more than its cap of {cap} roaming {mob.Kind.Name}s ({ofKind}).");
            int roaming = s.Mobs.All.Count(m => m.Roaming);
            Check.That(roaming <= Spawning.Most, $"No more than {Spawning.Most} roaming in the world ({roaming}).");
            most = Math.Max(most, roaming);
            if (mob.Kind.Id == Creatures.Mossback) mossbacks = ofKind;
        }, letGo: false);
        Check.Equal(Spawning.Most, most, "The world filled to the most, counting the two not stepped.");
        Check.Equal(6, s.Mobs.All.Count(m => m.Roaming && m.Kind.Id == Creatures.Mossback), "Roaming mossbacks filled their cap, the two not stepped among them, the guardians not.");
        Check.Equal(4, s.Mobs.All.Count(m => m.Roaming && m.Kind.Id == Creatures.Cinderback), "Roaming cinderbacks filled theirs.");
        Check.Equal(12, s.Mobs.All.Count(m => m.Kind.Id == Creatures.Mossback), "Beside them, the six guardians.");
        Check.That(mossbacks > 0, "Mossbacks came.");

        // A line of five with room for three under its cap brings three.
        var cut = new Play(Cave(), tables: Tables(OnEarth with { GroupLeast = 5, GroupMost = 5, Cap = 3 })).Spawning();
        cut.Spawn(Creatures.Cinderback, 47.5, 47.5, roaming: true);
        Check.That(cut.StepUntil(() => cut.Session.Mobs.All.Count(m => m.Kind.Id == Creatures.Mossback) > 0, 5), "A group came.");
        Check.Equal(3, cut.Session.Mobs.All.Count(m => m.Roaming && m.Kind.Id == Creatures.Mossback), "A group of five is cut to the room its cap of 3 leaves.");
        cut.Step(10);
        Check.Equal(3, cut.Session.Mobs.All.Count(m => m.Roaming && m.Kind.Id == Creatures.Mossback), "And no more come.");
    }

    [Test]
    public static void AGuardianCountsToACrowd()
    {
        // The only ground the line takes is a field of earth in the band, east of the player; two guardians are shut in
        // pockets of rock inside it, each within the crowd's reach of every tile of it. A crowd of 2: with both there,
        // nothing may come.
        SpawnRule line = new() { Creature = "mossback", Biome = "", On = ["earth-ground"], OneIn = 1, Cap = 8, Crowd = 2 };
        var play = new Play(Dark(96, 96, (48, 48)), tables: Tables(line)).Spawning();
        GameSession s = play.Session;
        for (int y = 40; y <= 56; y++)
            for (int x = 80; x <= 90; x++) play.World.SetTile(TileLayer.Ground, x, y, Tiles.EarthGround);
        Mob Guard(int gx, int gy)
        {
            for (int y = gy - 1; y <= gy + 1; y++)
                for (int x = gx - 1; x <= gx + 1; x++)
                    if ((x, y) != (gx, gy)) play.World.SetTile(TileLayer.Wall, x, y, Tiles.StoneWall);
            return play.Spawn(Creatures.Mossback, gx + 0.5, gy + 0.5);
        }
        Mob[] guardians = [Guard(85, 44), Guard(85, 52)];
        Check.That(guardians.All(g => !g.Roaming), "Guardians do not roam: they count to no cap.");
        int triedBefore = s.Spawning.Tried;
        Watch(play, 6_000, mob => Check.That(false, $"With two guardians within {Spawning.CrowdReach} tiles, a line whose crowd is 2 brings nothing ({TileOf(mob)})."));
        Check.That(s.Spawning.Tried - triedBefore > 500, $"Many places were tried ({s.Spawning.Tried - triedBefore}).");
        Check.That(s.Mobs.All.Count == 2 && guardians.All(g => s.Mobs.All.Contains(g)), "The two guardians stand alone.");

        // One guardian let go: one creature round the field is fewer than the crowd, and the line brings its own there.
        s.Mobs.LetGo(guardians[0]);
        int came = 0;
        Watch(play, 6_000, mob =>
        {
            (int x, int y) = TileOf(mob);
            Check.That(x >= 80 && x <= 90 && y >= 40 && y <= 56, $"It came on the field of earth ({x}, {y}).");
            came++;
        });
        Check.That(came > 5, $"With one guardian left, creatures come ({came}).");
    }

    [Test]
    public static void AWallBesideAndTheLightAreKept()
    {
        // Stone walls stand only in the east of the cave, earth walls in the west; torches light a tile here and there.
        var beside = new Play(Cave(), tables: Tables(new SpawnRule { Creature = "mossback", Biome = "", Beside = "stone-wall", OneIn = 1, Cap = 8, Crowd = 8 })).Spawning();
        int besideCame = 0;
        Watch(beside, 6_000, mob =>
        {
            (int x, int y) = TileOf(mob);
            bool stone = false;
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                    stone |= (i != 0 || j != 0) && beside.World.GetTile(TileLayer.Wall, x + i, y + j) == Tiles.StoneWall;
            Check.That(stone, $"A line that asks for a stone wall beside brings its creature where one stands among the eight round ({x}, {y}).");
            besideCame++;
        });
        Check.That(besideCame > 50, $"It brought many ({besideCame}).");

        var lit = new Play(Cave(), tables: Tables(new SpawnRule { Creature = "mossback", Biome = "", Light = SpawnLight.Lit, OneIn = 1, Cap = 8, Crowd = 8 })).Spawning();
        int litCame = 0;
        Watch(lit, 12_000, mob =>
        {
            (int x, int y) = TileOf(mob);
            Check.That(lit.Session.Census.Lit(x, y), $"A line for lit places brings its creature only on a lit tile ({x}, {y}).");
            litCame++;
        });
        Check.That(litCame > 10, $"It brought some ({litCame}).");

        var any = new Play(Cave(), tables: Tables(new SpawnRule { Creature = "mossback", Biome = "", Light = SpawnLight.Any, OneIn = 1, Cap = 8, Crowd = 8 })).Spawning();
        int onLit = 0, onDark = 0;
        Watch(any, 12_000, mob =>
        {
            (int x, int y) = TileOf(mob);
            if (any.Session.Census.Lit(x, y)) onLit++;
            else onDark++;
        });
        Check.That(onLit > 0 && onDark > 0, $"A line for lit or dark places brings its creature on both ({onLit} lit, {onDark} dark).");
    }

    [Test]
    public static void WhereNothingIsFeltTheMapDecides()
    {
        // A generated world whose biomes have no felt rules: nothing is felt anywhere, so a line of the start's biome
        // can pass only by the map. A chunk where nothing is felt leaves every biome possible, and its beats draw.
        WorldTables unfelt = TestTables.Ringed(1, TestTables.Earthy, TestTables.Stony);
        unfelt = unfelt with
        {
            Biomes = [.. unfelt.Biomes.Select(b => b with { Felt = null })],
            Spawns = [new() { Creature = "mossback", Biome = "hollows", OneIn = 1, Cap = 8, Crowd = 8 }],
        };
        GameSession s = NewGame.Start(1, tables: unfelt);
        int hollows = s.Rules.IndexOf("hollows"), came = 0;
        Watch(s, 3_000, mob =>
        {
            (int x, int y) = TileOf(mob);
            Check.Equal(-1, s.Felt.Strongest(x, y), $"Nothing is felt where it came ({x}, {y}).");
            Check.Equal(hollows, s.Felt.At(x, y), $"The map says the hollows where it came ({x}, {y}).");
            came++;
        });
        Check.That(came > 5, $"A line of the map's biome brings its creatures where nothing is felt ({came}).");
    }

    [Test]
    public static void TheDirectorAsksWhatIsFeltWithoutThePlaces()
    {
        // A world of loam, felt as mossdeep, with a patch of sky grass on the corner tile of every chunk: felt with the
        // places' lines, each corner would be a meadow, and no chunk would say mossdeep. The director asks without them
        // (decision 0073: Felt.Strongest(…, gated: false)), so mossdeep is near and its line is tried.
        var rows = new string[96];
        for (int y = 0; y < 96; y++)
        {
            var row = new char[96];
            for (int x = 0; x < 96; x++)
            {
                int dx = Math.Abs(x - (x + 8) / 16 * 16), dy = Math.Abs(y - (y + 8) / 16 * 16);
                row[x] = (x, y) == (48, 40) ? '@' : dx <= 3 && dy <= 3 ? '^' : 'j';
            }
            rows[y] = new string(row);
        }
        SpawnRule line = new() { Creature = "mossback", Biome = "mossdeep", On = ["loam"], OneIn = 1, Cap = 8, Crowd = 8 };
        var play = new Play(new TextMap(rows), tables: WorldTables.Game with { Spawns = [line] }).Spawning();
        GameSession s = play.Session;
        int meadow = s.Rules.IndexOf("meadow"), mossdeep = s.Rules.IndexOf("mossdeep");
        for (int cy = 0; cy < 6; cy++)
            for (int cx = 0; cx < 6; cx++)
                Check.Equal(meadow, s.Felt.At(cx * 16, cy * 16), $"The corner tile of the chunk ({cx}, {cy}), on sky grass, is felt as the meadow.");
        Check.Equal(mossdeep, s.Felt.Strongest(48, 32, gated: false), "Without the places' lines it is mossdeep.");
        Check.Equal(mossdeep, s.Felt.At(56, 40), "The loam between is mossdeep.");
        play.Step(5);
        Check.That(s.Spawning.Tried > 0 && s.Spawning.Came > 0, $"The director finds mossdeep near and tries its line ({s.Spawning.Tried} tried, {s.Spawning.Came} came).");
    }

    [Test]
    public static void AQuietWorldSpawnsNothingAndDrawsNoChance()
    {
        var play = new Play(Cave(), tables: Tables(OnEarth, OnStone));
        uint random = play.Session.Random.State;
        play.Step(1_000 * GameSession.Tick);
        Check.Equal(random, play.Session.Random.State, "A world made by hand is quiet: over 1,000 ticks the director draws nothing.");
        Check.Equal(0, play.Session.Mobs.All.Count, "And nothing comes.");
        Check.Equal(0, play.Session.Spawning.Tried, "Nothing is tried.");

        play.Spawning();
        play.Step(1_000 * GameSession.Tick);
        Check.That(play.Session.Random.State != random && play.Session.Mobs.All.Count > 0, "Asked for, the same world draws and brings creatures at once.");
    }

    [Test]
    public static void ABeatNoLineCanPassDrawsNothing()
    {
        // The game's tables, in a cave of earth and stone felt as the hollows: before two minutes, no line can pass.
        var play = new Play(Cave()).Spawning();
        GameSession s = play.Session;
        uint random = s.Random.State;
        play.Step(119);
        Check.Equal(random, s.Random.State, "In the first area's first two minutes the director draws nothing: the ring's lines have no biome near, the hollows' waits.");
        Check.Equal(0, s.Spawning.Tried, "And tries nothing.");
        Check.That(play.StepUntil(() => s.Random.State != random, 30), "Past two minutes it draws.");
        Check.That(play.StepUntil(() => s.Mobs.All.Count > 0, 20 * 60), "And in time a mossback comes.");

        // With every line's cap full, nothing is drawn.
        var full = new Play(Cave(160, 96, (40, 48)), tables: Tables(OnEarth with { Cap = 2 }, OnStone with { Cap = 1 })).Spawning();
        full.Step(GameSession.Tick);
        Mob[] frozen = [full.Spawn(Creatures.Mossback, 136.5, 40.5, roaming: true), full.Spawn(Creatures.Mossback, 138.5, 40.5, roaming: true),
            full.Spawn(Creatures.Cinderback, 140.5, 40.5, roaming: true)];
        random = full.Session.Random.State;
        full.Step(10);
        Check.Equal(random, full.Session.Random.State, "With every line's kind at its cap, the beats draw nothing.");
        full.Session.Mobs.LetGo(frozen[2]);
        Check.That(full.StepUntil(() => full.Session.Random.State != random, 1), "With room under a cap again, a beat draws.");

        // In a new world, standing at the start, the director tries nothing for two minutes.
        GameSession start = NewGame.Start(1);
        for (int t = 0; t < 119 * 60; t++) start.Step();
        Check.Equal(0, start.Spawning.Tried, "At the start of a new world nothing is tried for two minutes.");
    }

    [Test]
    public static void WhileTimePassesNothingComes()
    {
        var play = new Play(Cave(), tables: Tables(OnEarth, OnStone)).Spawning();
        GameSession s = play.Session;
        s.Passing = 60;
        uint random = s.Random.State;
        play.Step(30);
        Check.That(s.Passing > 0, "Time is still passing.");
        Check.Equal(0, s.Mobs.All.Count, "While time passes at once, nothing comes, though a line would bring one at once.");
        Check.Equal(random, s.Random.State, "And nothing is drawn.");
        s.Passing = 0;
        Check.That(play.StepUntil(() => s.Mobs.All.Count > 0, 10 * Spawning.Every * GameSession.Tick), "Once it has passed, one comes within a few beats.");
    }
    // A line that brings five at once, on any ground, in any biome, as often as can be.
    static readonly SpawnRule Fives = new() { Creature = "mossback", Biome = "", GroupLeast = 5, GroupMost = 5, OneIn = 1, Cap = 8, Crowd = 8 };

    // A dark cave of stone floor, width × height, the player at a place, and rooms drawn into it.
    static TextMap Dark(int width, int height, (int X, int Y) player, params (int X0, int Y0, int X1, int Y1)[] rooms)
    {
        var rows = new char[height][];
        for (int y = 0; y < height; y++) rows[y] = [.. Enumerable.Repeat(',', width)];
        foreach ((int x0, int y0, int x1, int y1) in rooms)
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    rows[y][x] = x == x0 || x == x1 || y == y0 || y == y1 ? '#' : '.';
        rows[player.Y][player.X] = '@';
        return new TextMap([.. rows.Select(r => new string(r))]);
    }

    static bool InRoom((int X, int Y) tile, (int X0, int Y0, int X1, int Y1) room) =>
        tile.X > room.X0 && tile.X < room.X1 && tile.Y > room.Y0 && tile.Y < room.Y1;

    [Test]
    public static void EveryCreatureOfAGroupPassesWhatItsLeaderPasses()
    {
        // A lit room, walls one tile thick, its far wall 30 tiles from the player: inside it is nearer than the band, and
        // the dark ground just past that wall is in it.
        (int X0, int Y0, int X1, int Y1) room = (71, 20, 78, 76);
        var play = new Play(Dark(96, 96, (48, 48), room), tables: Tables(Fives)).Spawning();
        foreach (int y in new[] { 26, 36, 48, 60, 70 }) play.World.SetTile(TileLayer.Object, 75, y, Tiles.Torch);
        GameSession s = play.Session;
        int groups = 0, fives = 0, pastTheWall = 0;
        WatchGroups(play, 20_000, group =>
        {
            groups++;
            if (group.Count == 5) fives++;
            (int X, int Y) leader = TileOf(group[0]);
            foreach (Mob mob in group)
            {
                (int x, int y) = TileOf(mob);
                (int px, int py) = TileOf(play.Player);
                Check.That(!InRoom((x, y), room), $"No creature of a group stands in the lit room ({x}, {y}).");
                Check.That(!s.Census.Lit(x, y), $"No creature of a group stands on a lit tile ({x}, {y}).");
                Check.That(Math.Max(Math.Abs(x - px), Math.Abs(y - py)) >= Spawning.Near, $"No creature of a group stands nearer than the band ({x}, {y}).");
                Check.That(Joined(s.World, leader, (x, y)), $"The creature at ({x}, {y}) is joined to its leader at {leader} by open ground within {Spawning.GroupReach}.");
                if (x == room.X1 + 1 && y > room.Y0 && y < room.Y1) pastTheWall++;
            }
        });
        Console.WriteLine($"  spawning: {groups} groups, {fives} of five, {pastTheWall} creatures just past the room's wall");
        Check.That(groups > 200 && fives > groups / 2, $"Many groups came ({groups}), most of them five ({fives}).");
        Check.That(pastTheWall > 10, $"Groups came right beside the room's far wall ({pastTheWall}), where a member through it would be in the room.");
    }

    [Test]
    public static void NoCreatureOfAGroupComesOverABody()
    {
        // A strip of stone floor in the band, east of the player, the rest of the cave rock; guardians stand on one tile
        // in nine of it. Groups of five come among them, crowds not counted: none of them on a body.
        (int X0, int Y0, int X1, int Y1) strip = (77, 3, 93, 93);
        var rows = new string[96];
        for (int y = 0; y < 96; y++)
            rows[y] = new string([.. Enumerable.Range(0, 96).Select(x => (x, y) == (48, 48) ? '@' : InRoom((x, y), strip) ? ',' : '#')]);
        var play = new Play(new TextMap(rows), tables: Tables(Fives with { Crowd = 1_000 })).Spawning();
        GameSession s = play.Session;
        for (int y = strip.Y0 + 1; y < strip.Y1; y += 3)
            for (int x = strip.X0 + 1; x < strip.X1; x += 3) play.Spawn(Creatures.Mossback, x + 0.5, y + 0.5);
        int guardians = s.Mobs.All.Count, groups = 0, members = 0, besideOne = 0;
        static bool Over(Body a, Body b) =>
            a.X + a.HalfW > b.X - b.HalfW && a.X - a.HalfW < b.X + b.HalfW && a.Y + a.HalfH > b.Y - b.HalfH && a.Y - a.HalfH < b.Y + b.HalfH;
        WatchGroups(play, 6_000, group =>
        {
            groups++;
            members += group.Count - 1;
            foreach (Mob mob in group)
            {
                foreach (Mob other in s.Mobs.All)
                    if (other != mob) Check.That(!Over(mob.Body, other.Body), $"The creature that came at {TileOf(mob)} stands on no body ({other.Kind.Name} at {TileOf(other)}).");
                (int x, int y) = TileOf(mob);
                if (s.Mobs.All.Any(o => !o.Roaming && Math.Max(Math.Abs(TileOf(o).X - x), Math.Abs(TileOf(o).Y - y)) <= 1)) besideOne++;
            }
        });
        Console.WriteLine($"  spawning: {groups} groups among {guardians} guardians, {members} beside their first, {besideOne} creatures right beside a guardian");
        Check.That(groups > 20 && members > 3 * groups, $"Groups came among the guardians ({groups}, with {members} beside their first).");
        Check.That(besideOne > 50, $"Many came right beside a guardian ({besideOne}).");
    }

    [Test]
    public static void NothingComesOnALitTileOrInAHome()
    {
        // A closed room of earth floor 33 to 44 tiles east of the player, lit by a torch, in a dark cave of stone.
        (int X0, int Y0, int X1, int Y1) room = (81, 30, 92, 66);
        SpawnRule onEarth = Fives with { On = ["earth-ground"] };
        var play = new Play(Dark(96, 96, (48, 48), room), tables: Tables(onEarth)).Spawning();
        play.World.SetTile(TileLayer.Object, 86, 48, Tiles.Torch);
        GameSession s = play.Session;
        Watch(play, 6_000, mob => Check.That(false, $"Nothing comes in a lit, closed room, its dark corners too ({TileOf(mob)})."));
        Check.That(s.Spawning.Flooded > 20, $"Its places were tried, won and flooded ({s.Spawning.Flooded}).");

        // A door dug: it is no home, and creatures come on its dark tiles alone.
        play.World.SetTile(TileLayer.Wall, 81, 48, Tiles.None);
        int came = 0;
        Watch(play, 6_000, mob =>
        {
            (int x, int y) = TileOf(mob);
            Check.That(InRoom((x, y), room) && !s.Census.Lit(x, y), $"With a door, a creature comes on a dark tile of the room ({x}, {y}).");
            came++;
        });
        Check.That(came > 20, $"With a door dug, they come ({came}).");

        // A fence across the door: a door that holds. It is a home again.
        play.World.SetTile(TileLayer.Object, 81, 48, Tiles.Fence);
        Watch(play, 6_000, mob => Check.That(false, $"Nothing comes in a lit room closed by a fence ({TileOf(mob)})."));
    }

    [Test]
    public static void AGreatHallIsAHomeAndAGapAtACornerIsNot()
    {
        // A hall of 20 × 20 inside, 400 tiles, lit by one torch, one corner of its walls missing: walls that meet only at
        // a corner keep a flood in, as they keep feet.
        (int X0, int Y0, int X1, int Y1) hall = (69, 37, 90, 58);
        SpawnRule onEarth = Fives with { On = ["earth-ground"] };
        var play = new Play(Dark(96, 96, (40, 48), hall), tables: Tables(onEarth)).Spawning();
        play.World.SetTile(TileLayer.Object, 80, 48, Tiles.Torch);
        play.World.SetTile(TileLayer.Wall, hall.X1, hall.Y0, Tiles.None);
        play.World.SetTile(TileLayer.Wall, hall.X1 - 1, hall.Y0 + 1, Tiles.StoneWall);
        GameSession s = play.Session;
        Watch(play, 6_000, mob => Check.That(false, $"Nothing comes in a lit hall of 400 tiles, a corner of it open ({TileOf(mob)})."));
        Check.That(s.Spawning.Flooded > 20, $"Its places were flooded ({s.Spawning.Flooded}).");

        // A lit room open at the world's edge: a flood that comes to a tile in no chunk has not closed.
        (int X0, int Y0, int X1, int Y1) edge = (80, 30, 95, 66);
        var open = new Play(Dark(96, 96, (48, 48), edge), tables: Tables(onEarth)).Spawning();
        open.World.SetTile(TileLayer.Object, 88, 48, Tiles.Torch);
        for (int y = edge.Y0 + 1; y < edge.Y1; y++) open.World.SetTile(TileLayer.Wall, edge.X1, y, Tiles.None);
        int came = 0;
        Watch(open, 6_000, mob =>
        {
            (int x, int y) = TileOf(mob);
            Check.That(!open.Session.Census.Lit(x, y), $"In a room open to the world's edge, a creature comes on a dark tile ({x}, {y}).");
            came++;
        });
        Check.That(came > 20, $"A lit room open at the world's edge is no home ({came} came).");
    }

    [Test]
    public static void GroupsComeTogetherAndTimeAndDistanceAreKept()
    {
        SpawnRule far = OnEarth with { GroupLeast = 2, GroupMost = 5, Beyond = 50, After = 30 };
        SpawnRule near = OnStone with { GroupLeast = 2, GroupMost = 5, Inside = 90, After = 30 };
        Play play = new Play(Cave(), tables: Tables(far, near)).Spawning();
        GameSession s = play.Session;
        int groups = 0, together = 0;
        WatchGroups(play, 12_000, group =>
        {
            Check.That(s.Clock >= 30, $"Nothing comes before its wait of 30 s ({s.Clock:0.0} s).");
            groups++;
            if (group.Count > 1) together++;
            (int lx, int ly) = TileOf(group[0]);
            foreach (Mob mob in group)
            {
                (int x, int y) = TileOf(mob);
                Check.That(Math.Max(Math.Abs(x - lx), Math.Abs(y - ly)) <= Spawning.GroupReach, $"A group stands within {Spawning.GroupReach} of its first ({x}, {y}).");
                Check.Equal(group[0].Kind, mob.Kind, "A group is of one kind.");
                long far2 = (long)x * x + (long)y * y;
                if (mob.Kind.Id == Creatures.Mossback) Check.That(far2 >= 50 * 50, $"A mossback comes no nearer the centre than 50 tiles ({x}, {y}).");
                else Check.That(far2 <= 90 * 90, $"A cinderback comes no farther from the centre than 90 tiles ({x}, {y}).");
            }
        });
        Check.That(groups > 100 && together > groups / 2, $"Groups came ({groups}), most of more than one ({together}).");
    }
    [Test]
    public static void ARoamingCreatureFarAwayIsLetGo()
    {
        // Pockets of one tile each, so that what stands in them cannot wander; the player in the third chunk of ten.
        (int X, int Y) far = (100, 48), within = (85, 48), outer = (136, 48), dying = (140, 48), guardian = (102, 48), left = (20, 48), keptHere = (22, 48);
        (int, int, int, int) Pocket((int X, int Y) p) => (p.X - 1, p.Y - 1, p.X + 1, p.Y + 1);
        var play = new Play(Dark(160, 96, (40, 48), Pocket(far), Pocket(within), Pocket(outer), Pocket(guardian), Pocket(left), Pocket(keptHere), Pocket(dying)));
        GameSession s = play.Session;
        play.Step(GameSession.Tick);
        Mob farOne = play.Spawn(Creatures.Mossback, far.X + 0.5, far.Y + 0.5, roaming: true);
        Mob withinOne = play.Spawn(Creatures.Mossback, within.X + 0.5, within.Y + 0.5, roaming: true);
        Mob outerOne = play.Spawn(Creatures.Mossback, outer.X + 0.5, outer.Y + 0.5, roaming: true);
        Mob guardianOne = play.Spawn(Creatures.Mossback, guardian.X + 0.5, guardian.Y + 0.5);
        // One killed in the ring that is not stepped: it never ends its dying there, and would count to the most forever.
        Mob dyingOne = play.Spawn(Creatures.Mossback, dying.X + 0.5, dying.Y + 0.5, roaming: true);
        dyingOne.Health = 0;
        Check.That(!s.Keeping.IsActive(outerOne.Body.X, outerOne.Body.Y) && s.World.ChunkAt(outer.X, outer.Y) != null,
            "One stands in the ring that is loaded and not stepped.");
        Check.That(!s.Keeping.IsActive(dyingOne.Body.X, dyingOne.Body.Y) && !dyingOne.Alive, "So does one dying.");

        play.Step((Spawning.LetGoAfter - 1) * GameSession.Tick);
        Check.That(s.Mobs.All.Contains(farOne) && s.Mobs.All.Contains(outerOne), "Far away for 1,199 ticks, they are still there.");
        Check.Equal(Spawning.LetGoAfter - 1, farOne.FarFor, "Each tick far away is counted.");

        // What it has counted is kept by a save, to the bit.
        (List<Mob> back, _) = ThingsJson.ReadThings(ThingsJson.Things([farOne], []), new JsonNotes(), "test", () => 99, () => 99);
        Check.That(back[0].Roaming && back[0].FarFor == farOne.FarFor && Hashing.Mob(0, back[0]) == Hashing.Mob(0, farOne),
            "Whether it roams and how long it has been far come back from a save.");

        play.Step(GameSession.Tick);
        Check.That(!s.Mobs.All.Contains(farOne), "At 1,200 ticks more than 48 tiles from the player, a roaming creature is let go.");
        Check.That(!s.Mobs.All.Contains(outerOne), "So is one in the ring that is not stepped.");
        Check.That(!s.Mobs.All.Contains(dyingOne), "And one dying there.");
        Check.Equal(3, s.Spawning.LetGo, "Three were let go.");
        play.Step(30);
        Check.That(s.Mobs.All.Contains(withinOne) && withinOne.FarFor == 0, "One within 48 tiles is kept, and counts nothing.");
        Check.That(s.Mobs.All.Contains(guardianOne), "A guardian far away is never let go.");

        // The console's creatures never roam.
        play.Command("/spawn mossback");
        Mob spawned = s.Mobs.All[^1];
        Check.That(!spawned.Roaming, "A creature of /spawn does not roam.");

        // A chunk put away lets its roaming creatures go and keeps the rest.
        Mob leftOne = play.Spawn(Creatures.Mossback, left.X + 0.5, left.Y + 0.5, roaming: true);
        Mob keptOne = play.Spawn(Creatures.Mossback, keptHere.X + 0.5, keptHere.Y + 0.5);
        play.Stand(150.5, 48.5).Step(GameSession.Tick);
        var keeper = (KeptAside)s.Keeping.Keeper;
        List<Mob> kept = [.. keeper.All.SelectMany(k => k.Mobs)];
        Check.That(!s.Mobs.All.Contains(leftOne) && !kept.Contains(leftOne), "A roaming creature in a chunk put away is let go with it.");
        Check.That(kept.Contains(keptOne) && kept.Contains(spawned), "A guardian and a creature of /spawn in a chunk put away are kept with it.");
        Check.Equal(4, s.Spawning.LetGo, "It is counted with those let go.");
    }
    // Steps a session and hands each creature the director brought to `came` on the tick it came, then lets it go.
    static void Watch(GameSession s, int ticks, Action<Mob> came)
    {
        for (int t = 0; t < ticks; t++)
        {
            int next = s.Mobs.NextId;
            s.Step();
            foreach (Mob mob in s.Mobs.All.Where(m => m.Id >= next && m.Roaming).ToList())
            {
                came(mob);
                s.Mobs.LetGo(mob);
            }
        }
    }

    static void Go(GameSession s, string where)
    {
        s.Orders.Add(Order.Command(where));
        s.Step();
        while (s.Generation.Waiting > 0) s.Step();
    }

    [Test]
    public static void TheGamesLinesBringTheirCreaturesWhereTheySay()
    {
        // The game's own lines, each with a roll of 1 and no wait: what they say is tested, not how often. (The first line that passes wins, so the rarer backs, which stand before the commonest of their land, roll one in three: else none of the later ones would ever have its turn.)
        WorldTables eager = WorldTables.Game with { Spawns = [.. Spawns.All.Select(r => r with { OneIn = r.Creature.EndsWith("back", StringComparison.Ordinal) && r.Creature is not ("mossback" or "cinderback") ? 3 : 1, After = 0 })] };
        GameSession s = NewGame.Start(1, tables: eager);
        Plan plan = s.Generation.Plan!;
        int hollows = plan.Rules.IndexOf("hollows"), mossdeep = plan.Rules.IndexOf("mossdeep"), cinderways = plan.Rules.IndexOf("cinderways");
        int meadow = plan.Rules.IndexOf("meadow"), grove = plan.Rules.IndexOf("grove"), forest = plan.Rules.IndexOf("forest"), pond = plan.Rules.IndexOf("pond"), skywell = plan.Rules.IndexOf("skywell");
        var seen = new Dictionary<string, int>();
        void Came(Mob mob, string where)
        {
            (int x, int y) = TileOf(mob);
            int felt = s.Felt.At(x, y);
            ushort ground = s.World.GetTile(TileLayer.Ground, x, y);
            string name = Creatures.Of(mob.Kind.Id).Name;
            // The critters of places (decision 0074), which may come on a lit tile.
            if (felt == meadow || felt == grove || felt == forest)
            {
                // A grove's is the motewing; a meadow's are its animals (decision 0083), critters all, that keep to sky grass.
                if (felt == grove) Check.Equal(Creatures.Motewing, mob.Kind.Id, $"{where}: under the sky of a grove a motewing comes ({x}, {y}).");
                else Check.That(mob.Kind.Critter && mob.Kind.Keeps.Take(3).SequenceEqual(["sky-grass", "sky-dark-grass", "sky-earth"]), $"{where}: under the sky of a meadow or a wood one of its animals comes, not a {name} ({x}, {y}).");
                Check.That(felt != grove ? ground is Tiles.SkyGrass or Tiles.SkyDarkGrass or Tiles.SkyEarth : ground is Tiles.SkyGrass or Tiles.SkyPetalfall, $"{where}: on a meadow's own ground, or on a grove's sky grass or petalfall ({x}, {y}), not {Tiles.Of(ground).Name}.");
            }
            else if (felt == pond || felt == skywell)
            {
                Check.Equal(Creatures.Mudhop, mob.Kind.Id, $"{where}: on the bank of a pond or a skywell a mudhop comes ({x}, {y}).");
                Check.That(felt == pond ? ground == Tiles.Silt : ground is Tiles.SkySilt or Tiles.SkyGrass, $"{where}: on silt, or a skywell's sky silt or grass ({x}, {y}).");
            }
            else if (felt == hollows)
            {
                Check.Equal(Creatures.Mossback, mob.Kind.Id, $"{where}: in the hollows a mossback comes ({x}, {y}).");
                Check.That(ground is Tiles.EarthGround or Tiles.StoneGround, $"{where}: on earth or stone ({x}, {y}).");
                Check.That((long)x * x + (long)y * y >= 24 * 24 && !plan.Room.Covers(x, y), $"{where}: beyond 24 tiles of the centre, never in the start room ({x}, {y}).");
            }
            else if (mob.Kind.Id == Creatures.BoneSlime && felt == mossdeep)
            {
                // In a barrow, which is felt as the moss round it.
                Check.That(plan.PlacedIn(x, y, x, y).Any(l => plan.Structures.All[l.Kind].Kind.Name == "barrow"), $"{where}: a bone slime comes in a barrow ({x}, {y}).");
            }
            else if (felt == mossdeep)
            {
                Check.That(mob.Kind.Id is Creatures.Mossback or Creatures.Stoneback or Creatures.Plateback or Creatures.Hornback, $"{where}: in mossdeep one of its backs comes (decision 0170), not a {name} ({x}, {y}).");
                Check.That(ground is Tiles.Loam or Tiles.EarthGround, $"{where}: on loam or earth ({x}, {y}).");
            }
            else
            {
                Check.Equal(cinderways, felt, $"{where}: a {name} comes only where a line's biome is felt ({x}, {y}).");
                Check.That(mob.Kind.Id is Creatures.Cinderback or Creatures.Slagback or Creatures.Emberback or Creatures.Scorchback, $"{where}: in cinderways one of its backs comes, not a {name} ({x}, {y}).");
                Check.That(ground is Tiles.Ash or Tiles.StoneGround, $"{where}: on ash or stone ({x}, {y}).");
            }
            Check.That(mob.Kind.Id == Creatures.BoneSlime || mob.Kind.Critter || !s.Census.Lit(x, y), $"{where}: a creature that is no critter comes on a dark tile ({x}, {y}).");
            string key = $"{name} in {plan.Rules.Biomes[felt].Kind.Name}";
            seen[key] = seen.GetValueOrDefault(key) + 1;
        }
        Watch(s, 30 * 60, mob => Came(mob, "The first area"));
        Go(s, "/go mossdeep");
        Watch(s, 20 * 60, mob => Came(mob, "Mossdeep"));
        Go(s, "/go grove");
        Watch(s, 20 * 60, mob => Came(mob, "The grove"));
        // A place's critters come in the director's band, 30 to 44 tiles from the player: so the player stands some 36
        // tiles off a grove and off a pond, each way in turn until theirs have come. (Stood at a place's own door, whether
        // any of it lies in the band is as the world happens to lie.)
        void Off(string kind, string critter)
        {
            int k = plan.Structures.IndexOf(kind);
            (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
            Laid place = plan.PlacedIn(px - 480, py - 480, px + 480, py + 480).Where(l => l.Kind == k).MinBy(l => Math.Abs(l.X + l.Width / 2 - px) + Math.Abs(l.Y + l.Height / 2 - py))!;
            foreach ((int dx, int dy) in new[] { (36, 0), (-36, 0), (0, 36), (0, -36) })
            {
                if (seen.Keys.Any(key => key.StartsWith(critter, StringComparison.Ordinal))) return;
                Go(s, $"/go {place.X + place.Width / 2 + dx} {place.Y + place.Height / 2 + dy}");
                Watch(s, 15 * 60, mob => Came(mob, $"Off a {kind}"));
            }
        }
        Off("grove", "motewing");
        Off("pond", "mudhop");
        Go(s, "/go cinderways");
        // (One of its backs is as rare as one in a few hundred tries, and no more than one about: longer, until all have come.)
        for (int k = 0; k < 6 && !new[] { "slagback", "emberback", "scorchback" }.All(b => seen.ContainsKey(b + " in cinderways")); k++) Watch(s, 40 * 60, mob => Came(mob, "Cinderways"));
        Console.WriteLine($"  spawning: the game's lines, rolls of 1: {string.Join(", ", seen.Select(kv => $"{kv.Value} {kv.Key}"))}");
        foreach (string line in new[] { "mossback in hollows", "mossback in mossdeep", "stoneback in mossdeep", "plateback in mossdeep", "hornback in mossdeep", "cinderback in cinderways", "slagback in cinderways", "emberback in cinderways", "scorchback in cinderways" })
            Check.That(seen.GetValueOrDefault(line) > 0, $"Each line brought its creature where it says: a {line}.");
        Check.That(seen.Keys.Any(k => k.StartsWith("motewing", StringComparison.Ordinal)) && seen.Keys.Any(k => k.StartsWith("mudhop", StringComparison.Ordinal)),
            "Critters came at the places walked past.");
    }

    [Test]
    public static void HowOftenTheyComeToAPlayerStandingStill()
    {
        // For the owner, beside the walk's rates (WorldWalkTests): the game's own lines, a player standing still at the
        // start for ten minutes and where mossdeep and cinderways are felt for five, seeds 1 and 42. The player is kept
        // whole, so that what comes is counted, not how it fights. It asserts only the rules other tests hold: nothing
        // in the start's two minutes of calm, never more than the most of either purse (decision 0074).
        foreach (int seed in new[] { 1, 42 })
            foreach ((string where, int minutes) in new[] { ("start", 10), ("mossdeep", 5), ("cinderways", 5) })
            {
                GameSession s = NewGame.Start(seed);
                if (where != "start") Go(s, $"/go {where}");
                double from = s.Clock;
                var at = new List<int>();
                int most = 0, mostCritters = 0, critters = 0;
                for (int t = 0; t < minutes * 3600; t++)
                {
                    s.Player.Health = s.Player.MaxHealth;
                    int next = s.Mobs.NextId;
                    s.Step();
                    foreach (Mob mob in s.Mobs.All)
                        if (mob.Id >= next && mob.Roaming)
                        {
                            if (mob.Kind.Critter) critters++;
                            else at.Add((int)(s.Clock - from));
                        }
                    most = Math.Max(most, s.Mobs.All.Count(m => m.Roaming && !m.Kind.Critter));
                    mostCritters = Math.Max(mostCritters, s.Mobs.All.Count(m => m.Roaming && m.Kind.Critter));
                }
                int roaming = s.Mobs.All.Count(m => m.Roaming && !m.Kind.Critter);
                string kinds = string.Join(", ", s.Mobs.All.Where(m => m.Roaming && m.Kind.Critter).GroupBy(m => (m.Kind.Name, Felt: s.Felt.At(Num.FloorToInt(m.Body.X / TS), Num.FloorToInt(m.Body.Y / TS))))
                    .Select(g => $"{g.Count()} {g.Key.Name}s in {(g.Key.Felt >= 0 ? s.Rules.Biomes[g.Key.Felt].Kind.Name : "none")}"));
                Console.WriteLine($"  standing still: {where}, seed {seed}, {minutes} min: {at.Count} came" +
                    (at.Count > 0 ? $", at {string.Join(", ", at)} s" : "") + $"; {roaming} roaming at the end, {s.Spawning.LetGo} let go; {critters} critters came, {mostCritters} at most ({kinds})");
                if (where == "start") Check.That(at.All(second => second >= 120), $"At the start nothing comes in the two minutes of calm (seed {seed}).");
                Check.That(most <= Spawning.Most, $"Never more than {Spawning.Most} roaming that are not critters ({most}).");
                Check.That(mostCritters <= Spawning.MostCritters, $"Never more than {Spawning.MostCritters} roaming critters ({mostCritters}).");
            }
    }

    [Test]
    public static void AStructuresLineHoldsAcrossASaveAndAnOpening()
    {
        // A dark den in every plot of a test biome, and a line that brings mossbacks only inside one.
        StructureKind den = new()
        {
            Name = "test-den", Title = "Test den", Form = StructureForm.Stamp,
            Sites = [new() { Biome = "slate-test", OneIn = 1 }],
            Rows = ["%%%%%%%%%", "%GGGGGGG%", "%GGGGGGG%", "%GGG@GGG%", "%GGGGGGG%", "%GGGGGGG%", "%%%%+%%%%"],
        };
        WorldTables tables = TestTables.Ringed(1, TestTables.Earthy with { Share = 2 }, TestTables.Slate) with
        {
            Structures = [den],
            Spawns = [new() { Creature = "mossback", Biome = "", Structure = "test-den", GroupMost = 2, OneIn = 1, Cap = 4, Crowd = 8 }],
        };
        var plan = new Plan(1, tables);
        int kind = plan.Structures.IndexOf("test-den");
        Laid target = plan.PlacedIn(-TestTables.RingOuter, -TestTables.RingOuter, TestTables.RingOuter, TestTables.RingOuter).First();
        (double standX, double standY) = ((target.Go.X - 37 + 0.5) * TS, (target.Go.Y + 0.5) * TS);

        // A run that stands the player 37 tiles from a den and forgets the plots every tick.
        void Run(GameSession s, int from, int to, Action<Mob>? came = null)
        {
            for (int tick = from; tick < to; tick++)
            {
                if (tick == 0) s.Player.StandAt(standX, standY);
                s.Generation.Plan!.ForgetPlots();
                int next = s.Mobs.NextId;
                s.Step();
                if (came != null)
                    foreach (Mob mob in s.Mobs.All.Where(m => m.Id >= next)) came(mob);
            }
        }
        const int At = 900, End = 2400;
        GameSession straight = NewGame.Start(1, tables: tables);
        ulong atHash = 0;
        int inDens = 0;
        Run(straight, 0, At, mob =>
        {
            (int x, int y) = TileOf(mob);
            Check.Equal(kind, straight.Generation.Plan!.StructureAt(x, y), $"A mossback came at ({x}, {y}), inside a den.");
            inDens++;
        });
        atHash = straight.Hash();
        Run(straight, At, End);
        ulong end = straight.Hash();
        Check.That(inDens > 0, $"Mossbacks came inside dens ({inDens}).");

        using var temp = new TempFolder("spawning");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w", tables: tables);
        Run(first.Session, 0, At);
        Check.Equal(atHash, first.Session.Hash(), "A world being saved plays as one never saved.");
        Check.That(first.Saving.SaveNow().Done, "It is saved.");
        first.Dispose();
        using OpenedWorld again = SavedGame.Open(storage, "w", 2, tables);
        Check.Equal(atHash, again.Session.Hash(), "Opened again, it is the world played straight through, its plots not yet planned.");
        Run(again.Session, At, End);
        Check.Equal(end, again.Session.Hash(), "Saved, opened and played on, a structure's line ends as one played straight through.");
    }
}
