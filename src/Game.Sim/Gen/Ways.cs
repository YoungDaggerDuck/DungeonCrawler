// Generation's third pass (ChunkGen.cs, decision 0045): the plan's chambers and passages open the rock they
// cover, and a slate chamber lays its floor. Their edges wander by noise, so that a chamber is not a circle nor
// a passage a straight line. Nothing opens in a zone's closing edge, and only tiles of the first zone, the first
// area, consult the plan's ways (the cave's 23 chambers and passages); a tile beyond it skips them by its zone.
// A zone may have ways of its own (Zone.Ways, decision 0047): one ridged field across the zone, so that a way
// runs on over a border between its biomes and joins their caves. Every way is planned: no pit is dug in one.

using Engine;
using Game.Content;

namespace Game.Gen;

public static class Ways
{
    /// <summary>Opens a tile the plan's chambers or passages cover.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (cell.Closing) return;
        if (cell.Biome.Zone != 0)
        {
            if (plan.Rules.Zones[cell.Biome.Zone].Ways is not { } ways || ways.Margin(x, y, plan.Seed) <= 0) return;
            cell.Planned = true;
            cell.OpenOnto(cell.Floor);
            return;
        }
        // How far an edge wanders here: chambers and passages are not circles and straight lines.
        double wander = (Noise.VNoise(x / 3.0, y / 3.0, plan.Seed ^ Parts.Wander) - 0.5) * 2.2;
        bool planned = false;
        ushort floor = cell.Floor;
        foreach (Chamber chamber in plan.Chambers)
        {
            double dx = x - chamber.X, dy = y - chamber.Y, reach = chamber.Radius + wander;
            if (dx * dx + dy * dy > reach * reach) continue;
            planned = true;
            if (chamber.Slate) floor = Tiles.StoneGround;
        }
        foreach (Passage passage in plan.Passages)
        {
            double reach = passage.Width / 2.0 + 0.35 + wander * 0.3;
            if (FromSegment(x, y, passage.X0, passage.Y0, passage.BendX, passage.BendY) > reach &&
                FromSegment(x, y, passage.BendX, passage.BendY, passage.X1, passage.Y1) > reach) continue;
            planned = true;
        }
        if (!planned) return;
        cell.Planned = true;
        cell.OpenOnto(floor);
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
