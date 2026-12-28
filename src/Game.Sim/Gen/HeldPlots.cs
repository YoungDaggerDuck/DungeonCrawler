// Which plots have a broad place, a meadow or a barrow, that the masses of harder rock keep off (Masses.cs, decision 0181). Masses and places both take what is left of the land, and whichever comes first leaves the other little: with the masses first, three meadows
// in four had no room any more. So a broad place that a plot's roll gives it is laid first of all, as if there were no mass anywhere (Plot.Broad), and the masses lie between. The plot, when it is planned, takes the same one.
//
// A place under the sky is held wherever it finds room; of what somebody built, one plot of a few: it is the more common, and the smaller of them finds room beside a mass as well. It is the seed's, kept as a cache, and never saved.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed class HeldPlots
{
    // The least of a place that is held for, in tiles across; and in one plot of how many one that somebody built is.
    const int BroadLeast = 28, BuiltOneIn = 2;

    readonly Plan plan;
    readonly StructureRule[] broad;
    readonly Dictionary<(int X, int Y), Laid?> held = [];

    public HeldPlots(Plan plan)
    {
        this.plan = plan;
        broad = [.. plan.Structures.All.Where(r => !r.OnBorder && r.InMass < 0 && r.Kind.PlotsAcross == 1 && r.Kind.Sites.Any(s => s.OneIn > 0) && StructureRules.Across(r.Kind) >= BroadLeast)];
    }

    /// <summary>The broad place of a plot, if it has one.</summary>
    public Laid? Of(int px, int py)
    {
        if (held.TryGetValue((px, py), out Laid? known)) return known;
        return held[(px, py)] = Plot.Broad(plan, px, py, broad, rule => rule.Kind.Form == StructureForm.Ringed || Hash.Below(px, py, plan.Seed ^ Parts.MassHeld, BuiltOneIn) == 0);
    }

    /// <summary>
    /// How far a place lies from the nearest that is held, in tiles; `within` if none comes so near. Of plots that lie wholly within so far of the centre of the world alone, if a bound is given: what lies round home never asks where the shore is.
    /// </summary>
    public double FarFrom(double x, double y, double within, double inside = double.MaxValue)
    {
        double nearest = within;
        for (int py = Plots.Of((int)Math.Floor(y - within)); py <= Plots.Of((int)Math.Floor(y + within)); py++)
            for (int px = Plots.Of((int)Math.Floor(x - within)); px <= Plots.Of((int)Math.Floor(x + within)); px++)
            {
                double farX = Math.Max(Math.Abs(px), Math.Abs(px + 1.0)) * Plots.Size, farY = Math.Max(Math.Abs(py), Math.Abs(py + 1.0)) * Plots.Size;
                if (Math.Sqrt(farX * farX + farY * farY) >= inside || Of(px, py) is not { } laid) continue;
                double dx = Math.Max(0, Math.Max(laid.X - x, x - laid.X - laid.Width)), dy = Math.Max(0, Math.Max(laid.Y - y, y - laid.Y - laid.Height));
                nearest = Math.Min(nearest, Math.Sqrt(dx * dx + dy * dy));
            }
        return nearest;
    }
}
