// The far lands of the great island and the isles out at sea (decisions 0271 and 0272): that each is there in every world, as large as its line says, as far from home and from the others as it should be, and that every isle has what it is to have a number of.
// Who lives in them is FarLivesTests', what their shores are made of FarShoreTests'.

using Engine.Testing;
using Game.Content;
using Game.Gen;

namespace Tests.Game;

public static class FarLandTests
{
    static readonly int[] Seeds = [1, 2, 3, 5, 8, 13, 21, 34];

    const int Step = 12;

    [Test]
    public static void EachFarLandIsAsLargeAsItsLineSaysAndFarFromHome()
    {
        IslandShape shape = WorldTables.Game.Zones[^1].Island!;
        double least = double.MaxValue, most = 0, near = double.MaxValue;
        foreach (int seed in Seeds)
        {
            var plan = new Plan(seed);
            Island island = plan.Map.Island!;
            int[] far = [.. shape.Far.Select(f => plan.Rules.IndexOf(f.Biome))], held = new int[far.Length];
            double[] home = [.. far.Select(static _ => double.MaxValue)];
            int land = 0;
            for (int y = -island.Reach; y <= island.Reach; y += Step)
                for (int x = -island.Reach; x <= island.Reach; x += Step)
                {
                    if (island.Shore(x, y) <= 0 || island.IsleAt(x, y) >= 0) continue;
                    land++;
                    int which = Array.IndexOf(far, plan.Map.At(x, y).Biome);
                    if (which < 0) continue;
                    held[which]++;
                    home[which] = Math.Min(home[which], Math.Sqrt((double)x * x + (double)y * y));
                }
            for (int k = 0; k < far.Length; k++)
            {
                double of = held[k] / (double)land / shape.Far[k].Share;
                (least, most, near) = (Math.Min(least, of), Math.Max(most, of), Math.Min(near, home[k]));
                Check.That(of is >= 0.7 and <= 1.35, $"Seed {seed}: {shape.Far[k].Biome} is {held[k] / (double)land:P1} of the island's land; its line says {shape.Far[k].Share:P0}.");
                // (Its edge runs into the land beside it, so a tongue of it may lie a little nearer than its middle part.)
                Check.That(home[k] >= shape.FarFrom - 60, $"Seed {seed}: {shape.Far[k].Biome} comes to {home[k]:0} tiles from the middle of the world; none comes nearer than about {shape.FarFrom}.");
            }
        }
        Console.WriteLine($"    a far land is {least:P0} to {most:P0} of what its line says, and none lies nearer to home than {near:0} tiles, in {Seeds.Length} worlds");
    }

    [Test]
    public static void EveryIsleLiesOutInItsSea()
    {
        IslandShape shape = WorldTables.Game.Zones[^1].Island!;
        double closest = double.MaxValue, widest = 0, smallest = double.MaxValue, largest = 0;
        foreach (int seed in Seeds)
        {
            var plan = new Plan(seed);
            Island island = plan.Map.Island!;
            for (int line = 0; line < shape.Isles.Length; line++)
                Check.Equal(shape.Isles[line].Count, island.Isles.Count(i => i.Line == line), $"Seed {seed}: how many isles of the kind {shape.Isles[line].Biome} there are.");
            // Of two isles of one kind a tile is of the one whose middle is nearer.
            int Which(int x, int y)
            {
                int line = island.IsleAt(x, y), best = -1;
                for (int k = 0; k < island.Isles.Count; k++)
                    if (island.Isles[k].Line == line && (best < 0 || Off(k) < Off(best))) best = k;
                return best;
                double Off(int k) => (island.Isles[k].X - (double)x) * (island.Isles[k].X - (double)x) + (island.Isles[k].Y - (double)y) * (island.Isles[k].Y - (double)y);
            }
            // The land there is, whose it is, and for each isle how far it is to the nearest that is not its own.
            var land = new List<(int X, int Y, int Of)>();
            for (int y = -island.Reach; y <= island.Reach; y += Step)
                for (int x = -island.Reach; x <= island.Reach; x += Step)
                    if (island.Shore(x, y) > 0) land.Add((x, y, Which(x, y)));
            for (int k = 0; k < island.Isles.Count; k++)
            {
                (int line, int mx, int my, int across) = island.Isles[k];
                IsleShape isle = shape.Isles[line];
                Check.Equal(isle.Biome, plan.Rules.Biomes[plan.Map.At(mx, my).Biome].Kind.Name, $"Seed {seed}: what lies in the middle of an isle.");
                (int X, int Y)[] own = [.. land.Where(l => l.Of == k).Select(static l => (l.X, l.Y))];
                double size = own.Length * (double)(Step * Step) / (Math.PI / 4 * across * across), sea = double.MaxValue;
                // (Its shore wanders by tens of tiles whatever its size, so a small isle's share of a round one's ground differs more.)
                (smallest, largest) = (Math.Min(smallest, size), Math.Max(largest, size));
                Check.That(size is >= 0.5 and <= 2, $"Seed {seed}: the isle {isle.Biome} is {size:P0} of what a round one {across} tiles across would be.");
                int reach = across + isle.Off;
                foreach ((int x, int y, int of) in land)
                    if (of != k && Math.Abs(x - mx) < reach && Math.Abs(y - my) < reach)
                        foreach ((int ox, int oy) in own) sea = Math.Min(sea, (double)(x - ox) * (x - ox) + (double)(y - oy) * (y - oy));
                sea = Math.Sqrt(sea);
                closest = Math.Min(closest, sea);
                if (sea < 4000) widest = Math.Max(widest, sea);
                Check.That(sea >= isle.Off * 0.6, $"Seed {seed}: between the isle {isle.Biome} and the land nearest to it lie {sea:0} tiles of sea; it asks for about {isle.Off}.");
            }
        }
        Console.WriteLine($"    the sea between an isle and what lies nearest to it is {closest:0} to {widest:0} tiles broad, and an isle has {smallest:P0} to {largest:P0} of a round one's ground, in {Seeds.Length} worlds");
    }

    [Test]
    public static void EveryIsleHasWhatItIsToHave()
    {
        IslandShape shape = WorldTables.Game.Zones[^1].Island!;
        int placed = 0;
        foreach (int seed in Seeds[..4])
        {
            var plan = new Plan(seed);
            Laid[] all = [.. plan.IsleMarks.Everywhere()];
            placed += all.Length;
            for (int rule = 0; rule < plan.Structures.All.Count; rule++)
                foreach ((int biome, int many) in plan.Structures.All[rule].OnIsle)
                {
                    int isles = shape.Isles.Where(i => plan.Rules.IndexOf(i.Biome) == biome).Sum(static i => i.Count), there = all.Count(l => l.Kind == rule);
                    Check.Equal(isles * many, there, $"Seed {seed}: how many of {plan.Structures.All[rule].Kind.Name} there are on {plan.Rules.Biomes[biome].Kind.Title}.");
                }
        }
        Console.WriteLine($"    {placed} places on the isles of four worlds");
    }
}
