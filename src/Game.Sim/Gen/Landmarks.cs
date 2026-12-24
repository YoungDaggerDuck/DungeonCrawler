// The structures there are a set number of in a world (StructureSite.InWorld; decision 0120): the temple. A place as large as that finds no room in many plots, and one worth looking for is neither to be missing from a
// world nor to stand round every corner; so its plots are chosen once for the whole world, from the seed alone: every plot of its biome gets a cost by its place, and the cheapest that have room for it take it, each some plots from the
// last. A plot that has one lays it before anything else (Plot.PlaceStructures). One broader than a plot lies over several beside each other (StructureKind.PlotsAcross, decision 0137), each of which lays its own part of it.
//
// It is worked out when the first plot is planned and kept, as the plots are: a function of the seed, never saved.

using Engine;

namespace Game.Gen;

public sealed class Landmarks(Plan plan)
{
    Dictionary<(int, int), List<Laid>>? chosen;

    /// <summary>Every one of the world's, in the order they were chosen: by the table, then by cost.</summary>
    public IReadOnlyList<Laid> All { get; private set; } = [];

    /// <summary>Those that stand in a plot, in the order of the table: none in most.</summary>
    internal IReadOnlyList<Laid> In(int px, int py) => (chosen ??= Choose()).TryGetValue((px, py), out List<Laid>? here) ? here : [];

    /// <summary>All of them, worked out now if they are not yet.</summary>
    public IReadOnlyList<Laid> Everywhere()
    {
        chosen ??= Choose();
        return All;
    }

    Dictionary<(int, int), List<Laid>> Choose()
    {
        var found = new Dictionary<(int, int), List<Laid>>();
        var all = new List<Laid>();
        foreach (StructureRule rule in plan.Structures.All)
        {
            foreach ((int biome, int many, int apart) in rule.InWorld)
            {
                int outer = plan.Rules.Zones[plan.Rules.Biomes[biome].Zone].Outer, last = Plots.Of(outer) + 1;
                var plots = new List<(int Cost, int Px, int Py)>();
                for (int py = -last; py <= last; py++)
                    for (int px = -last; px <= last; px++) plots.Add((Hash.Below(px, py, plan.Seed ^ rule.Cost, 1 << 20), px, py));
                plots.Sort();
                var taken = new List<(int Px, int Py)>();
                foreach ((_, int px, int py) in plots)
                {
                    if (taken.Count == many) break;
                    if (taken.Exists(t => Math.Max(Math.Abs(t.Px - px), Math.Abs(t.Py - py)) < apart)) continue;
                    var beside = new List<Laid>();
                    for (int k = 0; k < rule.Kind.PlotsAcross; k++)
                        if (found.TryGetValue((px + k, py), out List<Laid>? there)) beside.AddRange(there);
                    if (Plot.RoomFor(plan, px, py, rule, biome, beside) is not { } laid) continue;
                    taken.Add((px, py));
                    for (int k = 0; k < rule.Kind.PlotsAcross; k++)
                    {
                        if (!found.TryGetValue((px + k, py), out List<Laid>? here)) found[(px + k, py)] = here = [];
                        here.Add(laid);
                    }
                    all.Add(laid);
                }
            }
        }
        All = all;
        return found;
    }
}
