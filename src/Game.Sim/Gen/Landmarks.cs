// The structures there are a set number of in a world (StructureSite.InWorld; decision 0120): the temple. A place as large as that finds no room in many plots, and one worth looking for is neither to be missing from a
// world nor to stand round every corner; so its plots are chosen once for the whole world, from the seed alone: every plot of its biome gets a cost by its place, and the cheapest that have room for it take it, each some plots from the
// last. One that lies by a gate (StructureSite.ByTheGate, decision 0140) is chosen before the others, and the cost of a plot is how far it is from where the nearest gate's way out ends. A plot that has one lays it before anything else (Plot.PlaceStructures). One broader than a plot lies over several beside each other (StructureKind.PlotsAcross, decision 0137), each of which lays its own part of it.
//
// They are chosen in two goes (decision 0213). The great ones first, as if there were no harder rock, and the masses of that keep off them (Masses.cs); then the small ones (StructureKind.Small), where the masses have left ground, as anything else that stands in a plot: there are many of them, and if the
// masses had to keep off each, a world would have no room for a great one.
//
// It is worked out when the first plot is planned and kept, as the plots are: a function of the seed, never saved.

using Engine;

namespace Game.Gen;

public sealed class Landmarks(Plan plan)
{
    /// <summary>
    /// How many tiles one of them keeps from every other: more than twice as far as a place is felt from (Feeling's
    /// reach), so that no ground lies within the feel of two of them, and far enough that one is out of sight before
    /// the next is come to.
    /// </summary>
    public const int Apart = 24;

    /// <summary>How many a small one keeps from the others where the land leaves no room for that: they are met one right after another, but each is there.</summary>
    public const int Nearer = 12;

    Dictionary<(int, int), List<Laid>>? great, chosen;
    IReadOnlyList<Laid> allGreat = [];

    /// <summary>Every one of the world's, in the order they were chosen: the great ones by the table, then by cost; then the small.</summary>
    public IReadOnlyList<Laid> All { get; private set; } = [];

    /// <summary>Those that stand in a plot, in the order they were chosen: none in most.</summary>
    internal IReadOnlyList<Laid> In(int px, int py)
    {
        Everywhere();
        return chosen!.TryGetValue((px, py), out List<Laid>? here) ? here : [];
    }

    /// <summary>All of them, worked out now if they are not yet.</summary>
    public IReadOnlyList<Laid> Everywhere()
    {
        if (chosen != null) return All;
        Great();
        (Dictionary<(int, int), List<Laid>> found, List<Laid> all) = Choose(small: true, great!.ToDictionary(static g => g.Key, static g => new List<Laid>(g.Value)), [.. allGreat]);
        (chosen, All) = (found, all);
        return All;
    }

    /// <summary>The great ones alone, which know of no harder rock: what the masses of it ask, and what is held for a broad place.</summary>
    internal IReadOnlyList<Laid> Great()
    {
        if (great == null) (great, allGreat) = Choose(small: false, [], []);
        return allGreat;
    }

    /// <summary>Those of them that stand in a plot.</summary>
    internal IReadOnlyList<Laid> GreatIn(int px, int py)
    {
        Great();
        return great!.TryGetValue((px, py), out List<Laid>? here) ? here : [];
    }

    (Dictionary<(int, int), List<Laid>> Found, List<Laid> All) Choose(bool small, Dictionary<(int, int), List<Laid>> found, List<Laid> all)
    {
        // By the gate first; then the broadest first, which have the fewest plots to choose from; then as the table has them.
        foreach (StructureRule rule in plan.Structures.All.Where(r => r.Kind.Small == small).OrderBy(static r => r.ByTheGate ? 0 : 1).ThenByDescending(static r => r.Kind.PlotsAcross).ThenByDescending(r => small ? StructureRules.Across(r.Kind) : 0))
        {
            foreach ((int biome, int many, int apart) in rule.InWorld)
            {
                // As far out as its zone goes; on an island, within its sure land round the centre (decision 0160): what a
                // world has a set number of stands near home, as it did when the world was a ring, every tile of its plots within that.
                ZoneRule zone = plan.Rules.Zones[plan.Rules.Biomes[biome].Zone];
                int home = zone.Kind.Island?.HomeLand ?? 0, outer = home > 0 ? home : zone.Outer, last = Plots.Of(outer) + 1;
                var plots = new List<(int Cost, int Px, int Py)>();
                for (int py = -last; py <= last; py++)
                    for (int px = -last; px <= last; px++)
                    {
                        if (home > 0 && !Within(px, py, rule.Kind.PlotsAcross, home)) continue;
                        plots.Add((rule.ByTheGate ? FromAGate(px, py, rule.Kind.PlotsAcross) : Hash.Below(px, py, plan.Seed ^ rule.Cost, 1 << 20), px, py));
                    }
                plots.Sort();
                var taken = new List<(int Px, int Py)>();
                // Where the land gives no room for them all so far apart, the rest are looked for again, harder and a plot nearer each other at a time: how many a world has is sure, how far apart is not.
                // (A small one is looked for as hard as that the second time, and four times as hard the third: the masses have left what they have left. From the fourth time on it may stand nearer to the others, and is grown anew each time: another of its kind may fit where the first did not.)
                for (int near = apart, pass = 0; taken.Count < many && (small ? pass < 7 : near > 0); near = Math.Max(small ? 1 : 0, near - 1), pass++)
                    foreach ((_, int px, int py) in plots)
                    {
                        if (taken.Count == many) break;
                        if (taken.Exists(t => Math.Max(Math.Abs(t.Px - px), Math.Abs(t.Py - py)) < near)) continue;
                        // Clear of every one chosen before it, in its own plots and in those round them.
                        var beside = new List<Laid>();
                        for (int j = -1; j <= 1; j++)
                            for (int k = -1; k <= rule.Kind.PlotsAcross; k++)
                                if (found.TryGetValue((px + k, py + j), out List<Laid>? there))
                                    foreach (Laid other in there)
                                        if (!beside.Contains(other)) beside.Add(other);
                        if (Plot.RoomFor(plan, px, py, rule, biome, beside, small && pass > 2 ? Nearer : Apart, harder: pass) is not { } laid) continue;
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
        return (found, all);
    }

    // True if every tile of so many plots beside each other, from a plot, lies within so many tiles of the centre.
    static bool Within(int px, int py, int across, int tiles)
    {
        long x0 = px * Plots.Size, y0 = py * Plots.Size, x1 = x0 + across * Plots.Size - 1, y1 = y0 + Plots.Size - 1;
        long farX = Math.Max(Math.Abs(x0), Math.Abs(x1)), farY = Math.Max(Math.Abs(y0), Math.Abs(y1));
        return farX * farX + farY * farY <= (long)tiles * tiles;
    }

    // How far the middle of so many plots beside each other is from where the nearest gate's way out ends, squared.
    int FromAGate(int px, int py, int across)
    {
        int x = px * Plots.Size + across * Plots.Size / 2, y = py * Plots.Size + Plots.Size / 2, least = int.MaxValue;
        foreach (Key key in plan.Keys) least = Math.Min(least, (key.End.X - x) * (key.End.X - x) + (key.End.Y - y) * (key.End.Y - y));
        return least;
    }
}
