// The masses of harder rock in an island's land (decision 0181; Gen/Masses.cs): that there are as many as there should be and of every kind near home, that they leave the places under the sky their room, that their layers lie one within the other, that nothing is closed
// off by one, that a way in to one can be walked, and that a tile is the same whichever is asked first. How they look is in HollowLookTests.cs and LayerRockTests.cs.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class MassTests
{
    static bool IsLand(Plan plan, int x, int y) => plan.Map.At(x, y) is var here && here.Zone != 0 && !here.Closing && plan.Rules.Biomes[here.Biome].Open != null;

    [Test]
    public static void AThirdOfTheLandIsHarderRockAndThePlacesUnderTheSkyKeepTheirRoom()
    {
        const int seeds = 5, far = 480;
        var with = new SortedDictionary<string, int[]>();
        double rock = 0, land = 0;
        for (int seed = 1; seed <= seeds; seed++)
            for (int k = 0; k < 2; k++)
            {
                var plan = new Plan(seed, k == 0 ? WorldTables.Game with { Masses = [] } : WorldTables.Game);
                foreach (Laid laid in plan.PlacedIn(-far, -far, far, far))
                {
                    string name = plan.Structures.All[laid.Kind].Kind.Name;
                    if (!with.TryGetValue(name, out int[]? of)) with[name] = of = new int[2];
                    of[k]++;
                }
                if (k == 0) continue;
                for (int y = -far; y <= far; y += 9)
                    for (int x = -far; x <= far; x += 9)
                        if (x * x + y * y > 170 * 170 && IsLand(plan, x, y))
                        {
                            land++;
                            if (plan.Masses!.At(x, y) != null) rock++;
                        }
            }
        double share = rock / land;
        Console.WriteLine($"  masses are {share:P1} of the land; places without and with them: " + string.Join(", ", with.Select(w => $"{w.Key} {w.Value[0] / (double)seeds:0.0} {w.Value[1] / (double)seeds:0.0}")));
        Check.That(share is > 0.22 and < 0.36, $"About a third or a quarter of the land is masses of harder rock ({share:P1}).");
        int before = 0, now = 0;
        foreach (string place in (ReadOnlySpan<string>)["meadow", "grove", "skywell"]) (before, now) = (before + with[place][0], now + with[place][1]);
        Check.That(now >= before * 7 / 10, $"At least seven places under the sky in ten are where they were without the masses ({now} of {before}).");
    }

    [Test]
    public static void EveryWorldHasMarbleAndARoomOfEachKindNearHome()
    {
        for (int seed = 1; seed <= 24; seed++)
        {
            var plan = new Plan(seed);
            Masses masses = plan.Masses!;
            List<Mass> home = [.. masses.In(-360, -360, 360, 360).Where(m => m.NearHome)];
            foreach (string kind in (ReadOnlySpan<string>)["white-mass", "rose-mass", "slate-mass", "great-mass", "small-mass"])
                Check.That(home.Exists(m => m.Rule.Kind.Name == kind), $"There is a {kind} near home in world {seed}.");
            foreach (string hollow in (ReadOnlySpan<string>)["stone-forest", "stone-garden", "white-marble-hall", "rose-marble-hall", "mother-lode", "blind-lake"])
            {
                int rule = plan.Structures.IndexOf(hollow);
                Check.That(home.Exists(m => masses.HollowsOf(m).Any(h => h.Rule.Index == rule)), $"There is a {hollow} near home in world {seed}.");
            }
            // And of what each layer is known for one that is not far.
            foreach (string hollow in (ReadOnlySpan<string>)["rimstone-pools", "slate-hollow", "deeprock-hollow"])
                Check.That(masses.Nearest(plan.Structures.IndexOf(hollow), 0, 0, 480) != null, $"There is a {hollow} within 480 tiles of home in world {seed}.");
        }
    }

    [Test]
    public static void ItsLayersLieOneWithinTheOther()
    {
        // From outside in: nobody comes to slate but through rimstone, nor to deeprock but through slate; and a mass's own hollows never lead from one to the other.
        for (int seed = 1; seed <= 3; seed++)
        {
            var plan = new Plan(seed);
            foreach (Mass mass in plan.Masses!.In(-300, -300, 300, 300).Where(m => m.NearHome).Take(14))
            {
                int w = mass.X1 - mass.X0 + 3, h = mass.Y1 - mass.Y0 + 3;
                var layer = new int[w * h];
                for (int j = 0; j < h; j++)
                    for (int i = 0; i < w; i++)
                        layer[j * w + i] = plan.Masses.At(mass.X0 - 1 + i, mass.Y0 - 1 + j) is var (_, deep) ? 1 + plan.Masses.LayerAt(mass, deep, mass.X0 - 1 + i, mass.Y0 - 1 + j) : 0;
                for (int j = 1; j < h; j++)
                    for (int i = 1; i < w; i++)
                        foreach (int beside in (ReadOnlySpan<int>)[layer[j * w + i - 1], layer[(j - 1) * w + i]])
                            Check.That(Math.Abs(beside - layer[j * w + i]) <= 1, $"No layer of a mass is missing between two at {mass.X0 - 1 + i}, {mass.Y0 - 1 + j} in world {seed}.");
            }
        }
    }

    [Test]
    public static void AWayInToOneCanBeWalked()
    {
        int ways = 0, masses = 0;
        for (int seed = 1; seed <= 4; seed++)
        {
            var plan = new Plan(seed);
            foreach (Mass mass in plan.Masses!.In(-300, -300, 300, 300).Where(m => m.NearHome))
            {
                masses++;
                IReadOnlyList<MassHollow> hollows = plan.Masses.HollowsOf(mass);
                if (mass.Mouth is not { } mouth) continue;
                ways++;
                // From the cave it begins in to the middle of the hollow, on foot, over what generation makes of the tiles about it.
                int x0 = Math.Min(mouth.X0, mouth.X1) - 24, y0 = Math.Min(mouth.Y0, mouth.Y1) - 24, w = Math.Abs(mouth.X1 - mouth.X0) + 49, h = Math.Abs(mouth.Y1 - mouth.Y0) + 49;
                var open = new bool[w * h];
                for (int j = 0; j < h; j++)
                    for (int i = 0; i < w; i++)
                        open[j * w + i] = ChunkGen.Tile(plan, x0 + i, y0 + j) is var cell && cell.Wall == Tiles.None && !Tiles.NoFooting(cell.Ground);
                var todo = new Queue<(int X, int Y)>([(mouth.X1 - x0, mouth.Y1 - y0)]);
                var seen = new HashSet<(int X, int Y)>(todo);
                bool there = false;
                MassHollow into = hollows.First(k => k.X == mouth.X0 && k.Y == mouth.Y0);
                while (todo.TryDequeue(out (int X, int Y) at) && !there)
                {
                    there = into.Laid(plan) is { } laid && laid.At(at.X + x0, at.Y + y0) is { Wall: Tiles.None };
                    foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
                        if ((X: at.X + dx, Y: at.Y + dy) is var next && next.X >= 0 && next.Y >= 0 && next.X < w && next.Y < h && open[next.Y * w + next.X] && seen.Add(next)) todo.Enqueue(next);
                }
                Check.That(there, $"The way in to the mass at {mass.Discs[0].X:0}, {mass.Discs[0].Y:0} leads from the cave at {mouth.X1}, {mouth.Y1} to its hollow at {into.X}, {into.Y} in world {seed}.");
            }
        }
        Console.WriteLine($"  {ways} of {masses} masses near home have a way in");
        Check.That(ways * 8 >= masses, $"One mass in eight at the least has a way in ({ways} of {masses}).");
    }

    [Test]
    public static void ATileIsTheSameWhicheverIsAskedFirst()
    {
        Plan one = new(7), other = new(7);
        List<(int X, int Y)> tiles = [.. from y in Enumerable.Range(-14, 29) from x in Enumerable.Range(-14, 29) select (x * 61, y * 61)];
        List<(ushort Ground, ushort Wall, ushort Object)> first = [.. tiles.Select(t => ChunkGen.Tile(one, t.X, t.Y))];
        List<(ushort Ground, ushort Wall, ushort Object)> second = [.. tiles.AsEnumerable().Reverse().Select(t => ChunkGen.Tile(other, t.X, t.Y)).Reverse()];
        for (int i = 0; i < tiles.Count; i++)
            Check.That(first[i] == second[i], $"The tile at {tiles[i]} is what it was when it was asked in another order.");
    }
}
