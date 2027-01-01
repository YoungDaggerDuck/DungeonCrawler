// What each isle has a number of (milestone 30; StructureSite.OnIsle): a lighthouse by its shore, a great fig in its middle. As the world's own (Landmarks.cs) their plots are chosen from the seed alone, every plot of the isle with a cost by its place, the cheapest that has room taken; but an isle is asked only once somebody
// is near it, for where isles lie is known from the island's coarse field, and nothing that looks round home may ask for that (Island.cs).
//
// It is a function of the seed, kept as the plots are and never saved. To choose them all takes some ten milliseconds and more, so as somebody comes near an isle it is done a try at a time (Generation asks Further each tick); whoever needs them before that has them all at once.

using Engine;

namespace Game.Gen;

public sealed class IsleMarks(Plan plan)
{
    // What has been chosen for an isle so far, and the rest of the choosing; none once it is done.
    sealed class Choosing
    {
        public Dictionary<(int, int), List<Laid>> Chosen { get; } = [];
        public IEnumerator<bool>? Rest { get; set; }
    }

    readonly Dictionary<int, Choosing> known = [];
    readonly bool any = plan.Structures.All.Any(static r => r.OnIsle.Length > 0);

    /// <summary>Those that stand in a plot; none in most.</summary>
    internal IReadOnlyList<Laid> In(int px, int py)
    {
        // (Within the great island's own land there are no isles: nothing of the field is asked there.)
        if (!any || plan.Map.Island is not { } island || island.Home(px * Plots.Size, py * Plots.Size) || island.Home((px + 1) * Plots.Size - 1, (py + 1) * Plots.Size - 1)) return [];
        int x = px * Plots.Size + Plots.Size / 2, y = py * Plots.Size + Plots.Size / 2;
        for (int k = 0; k < island.Isles.Count; k++)
        {
            (_, int ix, int iy, int across) = island.Isles[k];
            if (Math.Abs(x - ix) > across || Math.Abs(y - iy) > across) continue;
            if (Of(island, k).TryGetValue((px, py), out List<Laid>? here)) return here;
        }
        return [];
    }

    /// <summary>All of them, on every isle there is: for the console, which is asked by name.</summary>
    public IEnumerable<Laid> Everywhere()
    {
        if (!any || plan.Map.Island is not { } island) yield break;
        for (int k = 0; k < island.Isles.Count; k++)
            foreach (List<Laid> here in Of(island, k).Values)
                foreach (Laid laid in here) yield return laid;
    }

    /// <summary>From how far off an isle's shore, in tiles, it is looked at, for somebody on their way to it.</summary>
    const int From = 260;

    /// <summary>A few tries more for the isles somebody is near, if there is anything left to choose there; and whether there was.</summary>
    public bool Further(int x, int y, int tries)
    {
        if (!any || plan.Map.Island is not { } island || island.Home(x, y)) return false;
        for (int k = 0; k < island.Isles.Count; k++)
        {
            (_, int ix, int iy, int across) = island.Isles[k];
            if (Math.Abs(x - ix) > across + From || Math.Abs(y - iy) > across + From) continue;
            Choosing at = Begun(island, k);
            if (at.Rest is not { } rest) continue;
            for (int t = 0; t < tries; t++)
                if (!rest.MoveNext())
                {
                    at.Rest = null;
                    break;
                }
            return true;
        }
        return false;
    }

    Choosing Begun(Island island, int isle)
    {
        if (known.TryGetValue(isle, out Choosing? found)) return found;
        var begun = new Choosing();
        begun.Rest = Chooses(island, isle, begun.Chosen);
        return known[isle] = begun;
    }

    IReadOnlyDictionary<(int, int), List<Laid>> Of(Island island, int isle)
    {
        Choosing at = Begun(island, isle);
        while (at.Rest is { } rest)
            if (!rest.MoveNext()) at.Rest = null;
        return at.Chosen;
    }

    // One step to each plot that is tried.
    IEnumerator<bool> Chooses(Island island, int isle, Dictionary<(int, int), List<Laid>> chosen)
    {
        (_, int ix, int iy, int across) = island.Isles[isle];
        int biome = plan.Map.At(ix, iy).Biome;
        int x0 = Plots.Of(ix - across), x1 = Plots.Of(ix + across), y0 = Plots.Of(iy - across), y1 = Plots.Of(iy + across);
        foreach (StructureRule rule in plan.Structures.All)
            foreach ((int of, int many) in rule.OnIsle)
            {
                if (of != biome) continue;
                var plots = new List<(int Cost, int Px, int Py)>();
                for (int py = y0; py <= y1; py++)
                    for (int px = x0; px <= x1; px++) plots.Add((Hash.Below(px, py, plan.Seed ^ rule.Cost, 1 << 20), px, py));
                plots.Sort();
                int taken = 0;
                // Looked for harder and harder, and another way each time: there is one, if there is room for it anywhere.
                for (int harder = 0; harder < 6 && taken < many; harder++)
                    foreach ((_, int px, int py) in plots)
                    {
                        if (taken == many) break;
                        if (chosen.TryGetValue((px, py), out List<Laid>? there) && there.Exists(l => l.Kind == rule.Index)) continue;
                        var beside = new List<Laid>();
                        for (int j = -1; j <= 1; j++)
                            for (int i = -1; i <= 1; i++)
                                if (chosen.TryGetValue((px + i, py + j), out List<Laid>? near)) beside.AddRange(near);
                        if (Plot.RoomFor(plan, px, py, rule, biome, beside, Landmarks.Nearer, harder) is { } laid)
                        {
                            if (there == null) chosen[(px, py)] = there = [];
                            there.Add(laid);
                            taken++;
                        }
                        yield return true;
                    }
            }
    }
}
