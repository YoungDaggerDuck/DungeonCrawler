// Grottos (Game.Gen's Grottos; decision 0169): how many an island has and where, that each is a room of sand closed all about, with the day coming down into it, a chest at its north wall and a way to the beach one can walk, or dig, and that the world has them as the plan says; that the compass and the console find them. Photographed in build/shots/grottos/.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GrottoTests
{
    const int TS = World.TS;

    static List<Grotto> Of(Plan plan)
    {
        int squares = (int)plan.Map.Island!.Reach / Grottos.Across + 1;
        var all = new List<Grotto>();
        for (int gy = -squares; gy <= squares; gy++)
            for (int gx = -squares; gx <= squares; gx++)
                if (plan.Grottos!.In(gx, gy) is { } g)
                {
                    Check.Equal((gx, gy), Grottos.SquareOf(g.X, g.Y), "A grotto lies in the square that has it.");
                    Check.Equal((gx, gy), Grottos.SquareOf(g.X + Grotto.Box - 1, g.Y + Grotto.Box - 1), "All of it.");
                    all.Add(g);
                }
        return all;
    }

    [Test]
    public static void AnIslandHasADozenEachARoomWithAChestAndAWayToTheBeach()
    {
        int all = 0, shut = 0, pools = 0, hidden = 0, tiles = 0;
        for (int seed = 1; seed <= 6; seed++)
        {
            var plan = new Plan(seed);
            List<Grotto> grottos = Of(plan);
            all += grottos.Count;
            ZoneRule zone = plan.Rules.Zones.First(z => z.Kind.Island != null);
            foreach (Grotto g in grottos)
            {
                string where = $"The grotto at ({g.Chest.X}, {g.Chest.Y}) of seed {seed}";
                if (g.Shut) shut++;
                if (g.Pool) pools++;
                Check.Equal('C', g.At(g.Chest.X, g.Chest.Y), $"{where} has its chest where it says.");
                Check.Equal('#', g.At(g.Chest.X, g.Chest.Y - 1), $"{where}: it stands with its back to the north wall.");
                Check.That(g.At(g.Chest.X, g.Chest.Y + 1) is '.' or 'o' or 'p', $"{where}: one can stand before it.");
                int light = 0, floor = 0;
                for (int y = g.Y; y < g.Y + Grotto.Box; y++)
                    for (int x = g.X; x < g.X + Grotto.Box; x++)
                    {
                        char c = g.At(x, y);
                        if (c == ' ') continue;
                        tiles++;
                        if (c == 'o' || c == '~') light++;
                        if (c != '#') floor++;
                        // What the plan says is what the passes lay.
                        (ushort ground, ushort wall, ushort thing) = ChunkGen.Tile(plan, x, y);
                        Check.Equal(c == '#' ? zone.CoastWall : Tiles.None, wall, $"{where}: the wall at ({x}, {y}).");
                        if (c != '#') Check.Equal(c == '~' ? Tiles.SpringWater : c == 'o' ? Tiles.ShoreSand : zone.CoastGround, ground, $"{where}: the ground at ({x}, {y}).");
                        Check.Equal(c switch { 'C' => Tiles.SeaChest, 'c' => Tiles.SeaCask, 'p' => Tiles.ShorePebbles, _ => Tiles.None }, thing, $"{where}: what stands at ({x}, {y}).");
                    }
                Check.That(light is >= 9 and <= 40, $"{where} has a hole in its roof, not a large one ({light} tiles).");
                Check.That(floor is >= 45 and < 170, $"{where} is a room and no hall ({floor} tiles).");

                // From the chest one walks out at its door and nowhere else; and where rock has fallen across the way, one does not.
                var seen = new HashSet<(int, int)> { (g.Chest.X, g.Chest.Y + 1) };
                var edge = new Queue<(int X, int Y)>(seen);
                bool outside = false;
                int through = 0;
                while (edge.TryDequeue(out var at) && seen.Count < 3000)
                    foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
                    {
                        (int x, int y) = (at.X + dx, at.Y + dy);
                        if (seen.Contains((x, y))) continue;
                        char c = g.At(x, y);
                        if (c is '#' or '~' or 'C' or 'c') continue;
                        if (c == ' ')
                        {
                            // Off the grotto: at its door on the beach, or where a way somebody planned goes on through the rock.
                            if (Math.Abs(x - g.Mouth.X) > 3 || Math.Abs(y - g.Mouth.Y) > 3)
                            {
                                Check.Equal(Tiles.None, ChunkGen.Tile(plan, x, y).Wall, $"{where} is open at ({x}, {y}), where a way was planned.");
                                through++;
                            }
                            outside = true;
                            continue;
                        }
                        seen.Add((x, y));
                        edge.Enqueue((x, y));
                    }
                if (through == 0) hidden++;
                Check.Equal(!g.Shut, outside, $"{where} is {(g.Shut ? "shut by fallen rock" : "open to the beach")}.");
            }
        }
        Console.WriteLine($"    an island has {all / 6.0:0.0} grottos on the mean; {shut} of {all} shut by fallen rock, {hidden} with no way in but from the beach, {pools} with a pool; {tiles} tiles looked at");
        Check.That(all / 6.0 is > 7 and < 26, $"An island has a dozen grottos or some more ({all / 6.0:0.0} on the mean).");
        Check.That(shut > 0 && shut < all && pools > 0 && pools < all, "Some are shut and some open, some with a pool and some dry.");
    }

    [Test]
    public static void OneThatIsShutIsDugOpenWithAPick()
    {
        // Every shut one of six islands: from the beach before it to the chest, through no more than some tiles of rock.
        int looked = 0, most = 0;
        for (int seed = 1; seed <= 6; seed++)
        {
            var plan = new Plan(seed);
            foreach (Grotto g in Of(plan).Where(g => g.Shut))
            {
                var cost = new Dictionary<(int, int), int> { [(g.Chest.X, g.Chest.Y + 1)] = 0 };
                var next = new PriorityQueue<(int X, int Y), int>();
                next.Enqueue((g.Chest.X, g.Chest.Y + 1), 0);
                int? found = null;
                while (next.TryDequeue(out var at, out int so) && found == null)
                {
                    if (g.At(at.X, at.Y) == ' ' && plan.Map.At(at.X, at.Y).Biome == plan.Rules.Zones.First(z => z.Kind.Island != null).Strand)
                    {
                        found = so;
                        break;
                    }
                    foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
                    {
                        (int x, int y) = (at.X + dx, at.Y + dy);
                        if (g.At(x, y) is '~' or 'C' or 'c') continue;
                        int c = so + (g.At(x, y) == '#' ? 1 : 0);
                        if (cost.TryGetValue((x, y), out int was) && was <= c) continue;
                        cost[(x, y)] = c;
                        next.Enqueue((x, y), c);
                    }
                }
                Check.That(found is >= 1 and <= 4, $"The grotto at ({g.Chest.X}, {g.Chest.Y}) of seed {seed} is behind {found} tiles of rock.");
                most = Math.Max(most, found ?? 0);
                looked++;
            }
        }
        Console.WriteLine($"    {looked} shut grottos: one digs through {most} tiles at the most");
        Check.That(looked > 2, "There are such grottos.");
    }

    [Test]
    public static void TheCompassPointsToOneUntilItsChestIsOpened()
    {
        GameSession s = NewGame.Start(1);
        s.Spawning.Quiet = true;
        s.Step();
        s.Orders.Add(Order.Command("/go grotto"));
        for (int k = 0; k < 30; k++) s.Step();
        (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        Grotto g = s.Generation.Plan!.Grottos!.Nearest(px, py, 3, static _ => true)!;
        Check.That(Math.Abs(px - g.Mouth.X) <= 6 && Math.Abs(py - g.Mouth.Y) <= 6, $"/go grotto stands the player before its door ({px}, {py}; {g.Mouth}).");
        Check.Equal((Tiles.SeaChest, Tiles.Sealed), (s.World.GetTile(TileLayer.Object, g.Chest.X, g.Chest.Y), s.World.GetState(TileLayer.Object, g.Chest.X, g.Chest.Y)), "Nobody has opened its chest.");
        s.Player.StandAt((g.Chest.X + 0.5) * TS, (g.Chest.Y + 1.6) * TS);
        s.Step();
        Check.Equal(g.Chest, s.Shore.Seek(g.Chest.X, g.Chest.Y + 1), "The compass points to its chest.");
        Check.That(s.Chests.Use(g.Chest.X, g.Chest.Y), "It is opened.");
        for (int k = 0; k < 40; k++) s.Step();
        Check.That(s.Chests.Shown, "One sees what is in it.");
        Check.That(s.Shore.Seek(g.Chest.X, g.Chest.Y + 1) != g.Chest, "And the compass points to something else from then on.");
        Check.Equal(1, s.Shore.TakenFrom, "That grotto is remembered as found.");
    }

    [GpuTest]
    public static void TheyArePhotographed(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        string folder = Repo.PathOf("build", "shots", "grottos");
        int n = 0;
        // A shut one, an open one, one with a pool and a dry one, of the first seeds that have them; the player beside the chest, not before it.
        foreach (int seed in (int[])[1, 2, 3])
        {
            var plan = new Plan(seed);
            foreach (Grotto g in Of(plan).OrderByDescending(g => g.Shut).Take(3))
            {
                var h = new Hands(NewGame.Start(seed), art);
                h.Session.Spawning.Quiet = true;
                h.Session.Orders.Add(Order.Command($"/go {g.Mouth.X} {g.Mouth.Y}"));
                h.For(1.5);
                using var shots = new WindowShots(renderer, art, h, folder);
                n++;
                shots.Save($"{n:00}a-its-door{(g.Shut ? "-shut" : "")}", pointer: false);
                h.Player.StandAt((g.Chest.X + (g.At(g.Chest.X + 1, g.Chest.Y + 1) is '.' or 'o' or 'p' ? 1.9 : -0.9)) * TS, (g.Chest.Y + 1.6) * TS);
                h.For(1.5);
                shots.Save($"{n:00}b-inside{(g.Pool ? "-a-pool" : "-dry")}", pointer: false);
            }
        }
    }
}
