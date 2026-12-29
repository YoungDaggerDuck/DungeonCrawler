// Ore in the rock and on the floors of caves (milestone 26, decision 0187): where generation puts it, how much of it there is for whoever walks and for whoever digs, and that it is laid by the rules (Gen/Veins.cs, Gen/Lumps.cs). The numbers are printed, for the owner to judge the amount by.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class OreTests
{
    // What a square of tiles holds: rock with ore in it, and how much of that one sees from open ground; lumps; and open ground.
    sealed class Tally
    {
        public int Open, Ore, Seen, Lumps, Great, Rock;
        public void Add(Tally t) => (Open, Ore, Seen, Lumps, Great, Rock) = (Open + t.Open, Ore + t.Ore, Seen + t.Seen, Lumps + t.Lumps, Great + t.Great, Rock + t.Rock);
        public override string ToString() => $"{Open} open tiles, {Ore} blocks of ore in {Rock} of rock, {Seen} of them seen ({1000.0 * Seen / Math.Max(1, Open):0.0} to a thousand open tiles), {Lumps} lumps ({1000.0 * Lumps / Math.Max(1, Open):0.0}), {Great} of them great";
    }

    static Tally Count(Plan plan, int x0, int y0, int wide, int high, Func<int, int, bool>? within = null)
    {
        const int size = Chunk.Size;
        int cx0 = Num.FloorDiv(x0, size), cy0 = Num.FloorDiv(y0, size), cx1 = Num.FloorDiv(x0 + wide - 1, size), cy1 = Num.FloorDiv(y0 + high - 1, size);
        var world = new World(plan.Seed);
        for (int cy = cy0 - 1; cy <= cy1 + 1; cy++)
            for (int cx = cx0 - 1; cx <= cx1 + 1; cx++) world.AddChunk(ChunkGen.Make(plan, cx, cy));
        var tally = new Tally();
        for (int y = y0; y < y0 + high; y++)
            for (int x = x0; x < x0 + wide; x++)
            {
                if (within != null && !within(x, y)) continue;
                ushort wall = world.GetTile(TileLayer.Wall, x, y), obj = world.GetTile(TileLayer.Object, x, y);
                if (wall != Tiles.None)
                {
                    tally.Rock++;
                    if (!Tiles.IsOre(wall)) continue;
                    tally.Ore++;
                    if (!world.IsWall(x - 1, y) || !world.IsWall(x + 1, y) || !world.IsWall(x, y - 1) || !world.IsWall(x, y + 1)) tally.Seen++;
                    continue;
                }
                tally.Open++;
                if (!Tiles.IsLump(obj) || Tiles.IsBroad[obj] && Tiles.PartOf(obj, world.GetState(TileLayer.Object, x, y)).East > 0) continue;
                tally.Lumps++;
                if (Tiles.IsBroad[obj]) tally.Great++;
            }
        return tally;
    }

    [Test]
    public static void HowMuchOreThereIs()
    {
        var home = new Tally();
        var lands = new Dictionary<string, Tally> { ["mossdeep"] = new(), ["cinderways"] = new() };
        var near = new List<double>();
        for (int seed = 1; seed <= 12; seed++)
        {
            var plan = new Plan(seed);
            home.Add(Count(plan, -WorldShape.Centre, -WorldShape.Centre, 2 * WorldShape.Centre, 2 * WorldShape.Centre, (x, y) => x * x + y * y < WorldShape.Centre * WorldShape.Centre));
            foreach ((string land, Tally tally) in lands)
            {
                int biome = plan.Rules.IndexOf(land);
                (int X, int Y)? at = ChunkGen.OpenNear(plan, biome, 0, 0, 340, 300);
                if (at is not { } a) continue;
                tally.Add(Count(plan, a.X - 48, a.Y - 48, 96, 96, (x, y) => plan.Map.At(x, y).Biome == biome));
            }
        }
        Console.WriteLine($"    home, twelve worlds: {home}");
        foreach ((string land, Tally tally) in lands) Console.WriteLine($"    {land}: {tally}");
        Check.That(home.Seen > 0 && home.Lumps > 0, "There is ore at home.");
    }

    // The layers of the masses round home (decision 0203): how much of each rock is ore, how much of that is seen from their hollows, and what lies on the floors of those; and of the gems how many of each there are, for whoever has nowhere else to look.
    [Test]
    public static void HowMuchOreTheLayersHold()
    {
        const int worlds = 8;
        var rock = new SortedDictionary<string, int>();
        var ore = new SortedDictionary<string, (int Blocks, int Seen, int Lumps)>();
        int masses = 0, hollows = 0, fewestGems = int.MaxValue;
        for (int seed = 1; seed <= worlds; seed++)
        {
            var plan = new Plan(seed);
            var world = new World(seed);
            int gems = 0;
            foreach (Mass mass in plan.Masses!.In(-300, -300, 300, 300).Where(m => m.NearHome))
            {
                masses++;
                hollows += plan.Masses.HollowsOf(mass).Count;
                (int x0, int y0, int x1, int y1) = (mass.X0, mass.Y0, mass.X1, mass.Y1);
                for (int cy = Num.FloorDiv(y0 - 1, Chunk.Size); cy <= Num.FloorDiv(y1 + 1, Chunk.Size); cy++)
                    for (int cx = Num.FloorDiv(x0 - 1, Chunk.Size); cx <= Num.FloorDiv(x1 + 1, Chunk.Size); cx++)
                        if (world.GetChunk(cx, cy) == null) world.AddChunk(ChunkGen.Make(plan, cx, cy));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        if (plan.Masses.At(x, y) is not { } here || here.Mass != mass) continue;
                        ushort wall = world.GetTile(TileLayer.Wall, x, y), obj = world.GetTile(TileLayer.Object, x, y);
                        if (wall != Tiles.None)
                        {
                            string of = Tiles.Of(Tiles.RockOf(wall)).Name;
                            rock[of] = rock.GetValueOrDefault(of) + 1;
                            if (!Tiles.IsOre(wall)) continue;
                            bool seen = !world.IsWall(x - 1, y) || !world.IsWall(x + 1, y) || !world.IsWall(x, y - 1) || !world.IsWall(x, y + 1);
                            var had = ore.GetValueOrDefault(Tiles.Of(wall).Name);
                            ore[Tiles.Of(wall).Name] = (had.Blocks + 1, had.Seen + (seen ? 1 : 0), had.Lumps);
                            if (Tiles.OreOf(wall) == OreOf.Gem) gems++;
                        }
                        else if (Tiles.IsLump(obj) && !(Tiles.IsBroad[obj] && Tiles.PartOf(obj, world.GetState(TileLayer.Object, x, y)).East > 0))
                        {
                            string of = "lumps of " + Tiles.OreOf(obj).ToString().ToLowerInvariant();
                            var had = ore.GetValueOrDefault(of);
                            ore[of] = (had.Blocks, had.Seen, had.Lumps + 1);
                        }
                    }
            }
            fewestGems = Math.Min(fewestGems, gems);
        }
        Console.WriteLine($"    {worlds} worlds: {masses / (double)worlds:F1} masses round home with {hollows / (double)worlds:F1} hollows; rock of each layer to a world: {string.Join(", ", rock.Select(r => $"{r.Key} {r.Value / worlds}"))}");
        foreach ((string what, (int blocks, int seen, int lumps)) in ore)
            Console.WriteLine(lumps > 0 ? $"    {what}: {lumps / (double)worlds:F1} to a world" : $"    {what}: {blocks / (double)worlds:F1} blocks to a world, {seen / (double)worlds:F1} of them seen from a hollow or a cave; one in {rock[Tiles.Of(Tiles.RockOf(Tiles.Named(what)!.Id)).Name] / (double)blocks:F0} of its rock");
        Check.That(ore.Keys.Count(k => k.Contains("deeprock")) == Gems.Count, "Every gem there is lies somewhere round home, over eight worlds.");
        Check.That(fewestGems >= 12, $"In every world there are gems to be dug for round home ({fewestGems} in the poorest).");
        foreach (string metal in new[] { "rimstone-coal-wall", "rimstone-tin-wall", "slate-iron-wall", "slate-lodestone-wall" }) Check.That(ore.ContainsKey(metal) && ore[metal].Seen > 0, $"There is {metal} in the layers, and some of it is seen before anybody digs.");
    }

    // How far from where the player begins the nearest copper is that one sees without digging for it: rock with ore in it beside open ground, or a lump. In steps, over open ground alone; and as the crow flies.
    [Test]
    public static void CopperIsNearWhereOneBegins()
    {
        var steps = new List<int>();
        var flies = new List<int>();
        for (int seed = 1; seed <= 40; seed++)
        {
            var plan = new Plan(seed);
            const int half = 80;
            var world = new World(seed);
            for (int c = -half / 16; c < half / 16; c++)
                for (int d = -half / 16; d < half / 16; d++) world.AddChunk(ChunkGen.Make(plan, c, d));
            bool Copper(int x, int y) => Tiles.IsOre(world.GetTile(TileLayer.Wall, x, y)) || Tiles.IsLump(world.GetTile(TileLayer.Object, x, y));
            bool Open(int x, int y) => Math.Abs(x) < half && Math.Abs(y) < half && !world.IsWall(x, y) && !Tiles.NoFooting(world.GetTile(TileLayer.Ground, x, y)) && !Tiles.Of(world.GetTile(TileLayer.Object, x, y)).Blocks;
            int nearest = int.MaxValue;
            for (int y = -half + 1; y < half - 1; y++)
                for (int x = -half + 1; x < half - 1; x++)
                    if (Copper(x, y) && (Tiles.IsLump(world.GetTile(TileLayer.Object, x, y)) || Open(x - 1, y) || Open(x + 1, y) || Open(x, y - 1) || Open(x, y + 1))) nearest = Math.Min(nearest, (int)Math.Sqrt(x * x + y * y));
            flies.Add(nearest);
            var from = new Dictionary<(int, int), int> { [plan.Start] = 0 };
            var queue = new Queue<(int X, int Y)>([plan.Start]);
            int found = int.MaxValue;
            while (queue.Count > 0 && found == int.MaxValue)
            {
                (int x, int y) = queue.Dequeue();
                foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    if (Copper(x + dx, y + dy)) found = Math.Min(found, from[(x, y)] + 1);
                    if (Open(x + dx, y + dy) && from.TryAdd((x + dx, y + dy), from[(x, y)] + 1)) queue.Enqueue((x + dx, y + dy));
                }
            }
            steps.Add(found);
        }
        steps.Sort();
        flies.Sort();
        Console.WriteLine($"    the nearest copper one sees, forty worlds: {flies[0]} to {flies[^1]} tiles off, {flies[20]} in the middle; on foot over open ground {string.Join(' ', steps.Select(s => s == int.MaxValue ? "-" : s.ToString()))}");
        Check.That(flies[^1] < 70, $"In every world there is copper to be seen not far from where one begins ({flies[^1]} tiles at the most).");
    }

    // A map of a square of the world, four pixels to a tile: ore and lumps on it as one would mark them. For whoever judges how it lies: build/shots/ores/map-*.png.
    [Test]
    public static void MapsOfOre()
    {
        foreach ((string name, int seed, string at) in new[] { ("home-3", 3, ""), ("home-8", 8, ""), ("moss-3", 3, "mossdeep"), ("cinder-3", 3, "cinderways") })
        {
            var plan = new Plan(seed);
            (int X, int Y) mid = at.Length == 0 ? (0, 0) : ChunkGen.OpenNear(plan, plan.Rules.IndexOf(at), 0, 0, 340, 300)!.Value;
            const int half = 64, px = 5;
            var world = new World(seed);
            for (int cy = Num.FloorDiv(mid.Y - half, 16); cy <= Num.FloorDiv(mid.Y + half, 16); cy++)
                for (int cx = Num.FloorDiv(mid.X - half, 16); cx <= Num.FloorDiv(mid.X + half, 16); cx++) world.AddChunk(ChunkGen.Make(plan, cx, cy));
            var map = new global::Engine.Graphics.PixelCanvas(2 * half * px, 2 * half * px);
            for (int y = 0; y < 2 * half; y++)
                for (int x = 0; x < 2 * half; x++)
                {
                    int tx = mid.X - half + x, ty = mid.Y - half + y;
                    ushort wall = world.GetTile(TileLayer.Wall, tx, ty), obj = world.GetTile(TileLayer.Object, tx, ty), ground = world.GetTile(TileLayer.Ground, tx, ty);
                    string tone = Tiles.IsOre(wall) ? Tiles.OreOf(wall) switch { OreOf.Tin => "#e0f0ff", OreOf.Coal => "#b060ff", OreOf.Iron => "#ff5038", OreOf.Lodestone => "#40a0ff", OreOf.Gem => "#ffff60", _ => "#ff9a4a" } : wall == Tiles.StoneWall ? "#3a3650" : wall == Tiles.RimstoneWall ? "#1e3a3c" : wall != Tiles.None ? "#2c211c" : Tiles.IsLump(obj) ? "#ff3a2a"
                        : Tiles.NoFooting(ground) ? "#000000" : ground == Tiles.StoneGround ? "#8a88a8" : "#8a7460";
                    map.FillRect(x * px, y * px, px, px, global::Engine.Graphics.Rgba.Hex(tone));
                }
            Repo.SaveShot($"ores/map-{name}.png", map);
        }
    }
}
