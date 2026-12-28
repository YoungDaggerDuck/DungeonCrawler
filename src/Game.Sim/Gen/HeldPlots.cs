// Which plots are held for a broad place, a meadow or a barrow, so that the masses of harder rock keep off their middles (Masses.cs, decision 0181). Masses and places both take what is left of the land, and whichever comes first leaves the other little: with the
// masses first, three meadows in four had no room any more. So a place that a plot's roll gives it keeps its middle, whether or not it finds room there in the end, and the masses lie between.
//
// What a plot is held for is told from the seed and the map alone, without planning the plot and without asking after any mass: its biome is the one at its middle, where there will be none. It is kept as a cache, and never saved.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class HeldPlots
{
    // The least of a place there is a middle held for, in tiles across; how much of the most it may be laid is held to either side of the middle, and the least of that.
    const int Broad = 28, Least = 16;
    const double Share = 0.42;

    // A place under the sky holds every plot it is given; what somebody built, one plot of so many: it is the more common, and the smaller of them finds room beside a mass as well.
    const int BuiltOneIn = 2;

    readonly Plan plan;
    readonly (StructureRule Rule, double Half)[] broad;
    readonly Dictionary<(int X, int Y), double> held = [];

    public HeldPlots(Plan plan)
    {
        this.plan = plan;
        broad = [.. plan.Structures.All.Where(r => !r.OnBorder && r.InMass < 0 && r.Kind.PlotsAcross == 1 && r.Kind.Sites.Any(s => s.OneIn > 0) && StructureRules.Across(r.Kind) >= Broad).Select(r => (r, Math.Max(Least, Share * StructureRules.Across(r.Kind))))];
    }

    /// <summary>How far to either side of a plot's middle is held, in tiles; 0 if it is held for nothing.</summary>
    public double Half(int px, int py)
    {
        if (held.TryGetValue((px, py), out double known)) return known;
        double half = 0;
        (int x, int y) = (px * Plots.Size + Plots.Size / 2, py * Plots.Size + Plots.Size / 2);
        BiomeAt at = plan.Map.At(x, y);
        if (at.Zone != 0 && !at.Closing && plan.Rules.Biomes[at.Biome].Open != null)
            foreach ((StructureRule rule, double of) in broad)
                if (of > half && rule.Rolls(plan.Seed, px, py, at.Biome) && (rule.Kind.Form == StructureForm.Ringed || Hash.Below(px, py, plan.Seed ^ Parts.MassHeld, BuiltOneIn) == 0)) half = of;
        // (Where a valley runs through the middle there is no room for it anyway.)
        if (half > 0 && plan.Vales is { } vales && vales.FarFrom(x, y, half) < Least) half = 0;
        held[(px, py)] = half;
        return half;
    }

    /// <summary>How far a place lies from the nearest middle that is held, in tiles; `within` if none comes so near.</summary>
    public double FarFrom(double x, double y, double within)
    {
        double nearest = within, reach = within + Plots.Size / 2;
        for (int py = Plots.Of((int)Math.Floor(y - reach)); py <= Plots.Of((int)Math.Floor(y + reach)); py++)
            for (int px = Plots.Of((int)Math.Floor(x - reach)); px <= Plots.Of((int)Math.Floor(x + reach)); px++)
            {
                double dx = Math.Abs(x - (px + 0.5) * Plots.Size), dy = Math.Abs(y - (py + 0.5) * Plots.Size);
                if (Math.Max(dx, dy) - Plots.Size / 2 >= nearest || Half(px, py) is var half && half <= 0) continue;
                (dx, dy) = (Math.Max(0, dx - half), Math.Max(0, dy - half));
                nearest = Math.Min(nearest, Math.Sqrt(dx * dx + dy * dy));
            }
        return nearest;
    }
}
