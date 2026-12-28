// Generation's third pass (ChunkGen.cs, decisions 0045 and 0053): the plan's chambers and passages open the rock
// they cover, and a slate chamber lays its floor. Their edges wander by noise, so that a chamber is not a circle nor
// a passage a straight line. Nothing opens in a zone's closing edge, and only tiles of the first zone, the first
// area, consult the plan's ways (the cave's chambers and passages, and those to its structures' doors); a tile
// beyond it skips them by its zone. Past it, a zone may have ways of its own (Zone.Ways, decision 0047): one ridged
// field across the zone, so that a way runs on over a border between its biomes and joins their caves; a key place's
// way out (Plan.Keys.cs, decision 0054), the one kind of way that cuts a band of solid rock; and the plots within reach
// of a tile (at most four, Plots.cs) open their hollows and passages, a hollow floored with the biome's patch where
// it says so, never in a band. Every way is planned: no pit is dug in one.

using Engine;
using Game.Content;

namespace Game.Gen;

public static class Ways
{
    /// <summary>Opens a tile the plan's chambers or passages cover, or its zone's ways, or what its plots plan.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (cell.Closing) return;
        bool planned = false;
        ushort floor = cell.Floor;
        if (cell.Biome.Zone != 0)
        {
            // Past the first area: the zone's own ways, a key place's way out, which alone cuts a band, and what the
            // plots within reach plan, never in a band of rock.
            if (plan.Rules.Zones[cell.Biome.Zone].Ways is { } ways && ways.Margin(x, y, plan.Seed) > 0) planned = true;
            double wander = double.NaN;
            IReadOnlyList<Key> keys = plan.Keys;
            for (int i = 0; i < keys.Count && !planned; i++)
            {
                if (!Covers(keys[i].Way, x, y, MostWander)) continue; // a box round it as far as it can wander first
                if (double.IsNaN(wander)) wander = Wander(plan, x, y);
                planned = Covers(keys[i].Way, x, y, wander);
            }
            BiomeRule biome = plan.Rules.Biomes[cell.Biome.Biome];
            if (biome.Open != null)
            {
                bool patch = false;
                for (int py = Plots.Of(y - Plots.Reach); py <= Plots.Of(y + Plots.Reach); py++)
                    for (int px = Plots.Of(x - Plots.Reach); px <= Plots.Of(x + Plots.Reach); px++)
                    {
                        Plot plot = plan.Plots.At(px, py);
                        if (plot.Hollows.Count == 0 && plot.Passages.Count == 0 && plot.Placed.Count == 0) continue;
                        if (double.IsNaN(wander)) wander = Wander(plan, x, y);
                        planned |= plot.Opens(plan, x, y, wander, ref patch);
                    }
                // A way in to a mass of harder rock (Masses.cs, decision 0181).
                if (!planned && plan.Masses is { } masses) planned = masses.Leads(x, y, ref wander);
                // (Not where two lands lie strewn in each other: there is ground of the two there and of nothing else, decision 0173.)
                if (patch && biome.PatchGround != Tiles.None && !cell.Biome.Strewn) floor = biome.PatchGround;
            }
        }
        else
        {
            plan.CentreConsulted++;
            double wander = Wander(plan, x, y);
            IReadOnlyList<Chamber> chambers = plan.Chambers;
            for (int i = 0; i < chambers.Count; i++)
            {
                if (!Covers(chambers[i], x, y, wander)) continue;
                planned = true;
                if (chambers[i].Slate) floor = Tiles.StoneGround;
            }
            IReadOnlyList<Passage> passages = plan.Passages;
            for (int i = 0; i < passages.Count && !planned; i++)
                planned = Covers(passages[i], x, y, wander);
            // The ground round the first area's structures, and the clearings before their doors (Clearing.cs).
            IReadOnlyList<Chamber> clearings = plan.Clearings;
            for (int i = 0; i < clearings.Count && !planned; i++)
                planned = Covers(clearings[i], x, y, wander);
            IReadOnlyList<Laid> placed = plan.Placed;
            for (int i = 0; i < placed.Count && !planned; i++)
                planned = placed[i].Hugs(x, y, wander);
        }
        if (!planned) return;
        cell.Planned = true;
        cell.OpenOnto(floor);
    }

    /// <summary>The most the wander moves an edge, out or in.</summary>
    public const double MostWander = 1.1;

    /// <summary>How far a passage's edge reaches past half its width before the wander, and the share of the wander that moves it.</summary>
    public const double PassagePad = 0.35, PassageShare = 0.3;

    /// <summary>The farthest a chamber's (or a hollow's, or a clearing's) edge reaches past its radius, and a passage's past half its width.</summary>
    public const double ChamberWanders = MostWander, PassageWanders = PassagePad + PassageShare * MostWander;

    /// <summary>How far an edge wanders here: chambers, hollows and passages are not circles and straight lines. One field for the whole world.</summary>
    public static double Wander(Plan plan, int x, int y) => (Noise.VNoise(x / 3.0, y / 3.0, plan.Seed ^ Parts.Wander) - 0.5) * 2 * MostWander;

    /// <summary>
    /// True if a chamber (or a plot's hollow), its edge moved by so much wander, covers a tile. A box round it as far
    /// as its edge can wander is asked first, which changes nothing but the cost.
    /// </summary>
    public static bool Covers(Chamber chamber, int x, int y, double wander)
    {
        int dx = x - chamber.X, dy = y - chamber.Y, most = chamber.Radius + 2;
        if (dx > most || dx < -most || dy > most || dy < -most) return false;
        double reach = chamber.Radius + wander;
        return (double)dx * dx + (double)dy * dy <= reach * reach;
    }

    /// <summary>True if a passage, its edges moved by so much wander, covers a tile; a box round it asked first.</summary>
    public static bool Covers(Passage passage, int x, int y, double wander)
    {
        int pad = passage.Width / 2 + 2;
        if (x < Math.Min(passage.X0, Math.Min(passage.BendX, passage.X1)) - pad || x > Math.Max(passage.X0, Math.Max(passage.BendX, passage.X1)) + pad ||
            y < Math.Min(passage.Y0, Math.Min(passage.BendY, passage.Y1)) - pad || y > Math.Max(passage.Y0, Math.Max(passage.BendY, passage.Y1)) + pad) return false;
        double reach = passage.Width / 2.0 + PassagePad + wander * PassageShare;
        return FromSegment(x, y, passage.X0, passage.Y0, passage.BendX, passage.BendY) <= reach ||
            FromSegment(x, y, passage.BendX, passage.BendY, passage.X1, passage.Y1) <= reach;
    }

    /// <summary>How far a point is from the nearest point of a line from (x0, y0) to (x1, y1).</summary>
    public static double FromSegment(double px, double py, double x0, double y0, double x1, double y1)
    {
        double dx = x1 - x0, dy = y1 - y0, length2 = dx * dx + dy * dy;
        double t = length2 == 0 ? 0 : Num.Clamp(((px - x0) * dx + (py - y0) * dy) / length2, 0, 1);
        double nx = x0 + dx * t - px, ny = y0 + dy * t - py;
        return Math.Sqrt(nx * nx + ny * ny);
    }
}
