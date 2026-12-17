// The spawn director (decision 0062): creatures come only where a line of the spawn table says, in the band of tiles
// round the player, never on a lit tile, never past a cap or into a crowd; a quiet world and a beat no line could pass
// draw no chance; nothing comes while time passes at once. On worlds made by hand, with tables made for the test.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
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

    static (int X, int Y) TileOf(Mob mob) => (Num.FloorToInt(mob.Body.X / TS), Num.FloorToInt(mob.Body.Y / TS));

    static (int X, int Y) TileOf(Player player) => (Num.FloorToInt(player.Body.X / TS), Num.FloorToInt(player.Body.Y / TS));

    [Test]
    public static void CreaturesComeOnlyWhereARuleSays()
    {
        Play play = new Play(Cave(), tables: Tables(OnEarth, OnStone)).Spawning();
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
        Play play = new Play(Cave(160, 160), tables: Tables(OnEarth, OnStone)).Spawning();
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
        // Ten chunks wide, the player in the third: the eighth chunk is five away, loaded and not stepped.
        SpawnRule earth = OnEarth with { Cap = 6, Crowd = 3 }, stone = OnStone with { Cap = 4, Crowd = 3 };
        Play play = new Play(Cave(160, 96, (40, 48)), tables: Tables(earth, stone)).Spawning();
        GameSession s = play.Session;
        play.Step(GameSession.Tick);
        // Two roaming mossbacks in a chunk that is loaded but not stepped: they count to the cap and to the most.
        Mob[] frozen = [play.Spawn(Creatures.Mossback, 120.5, 40.5, roaming: true), play.Spawn(Creatures.Mossback, 122.5, 40.5, roaming: true)];
        Check.That(frozen.All(m => !s.Keeping.IsActive(m.Body.X, m.Body.Y)), "The two stand where creatures are not stepped.");
        // Guardians: they count to a crowd and not to a cap.
        for (int i = 0; i < 6; i++) play.Spawn(Creatures.Mossback, 10.5 + i * 2, 20.5);

        int most = 0, mossbacks = 0;
        Watch(play, 4_000, mob =>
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
        Mob[] frozen = [full.Spawn(Creatures.Mossback, 120.5, 40.5, roaming: true), full.Spawn(Creatures.Mossback, 122.5, 40.5, roaming: true),
            full.Spawn(Creatures.Cinderback, 124.5, 40.5, roaming: true)];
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
}
