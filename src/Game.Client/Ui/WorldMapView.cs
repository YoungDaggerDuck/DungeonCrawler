// The map of a world with the names of its biomes (decision 0047): the map Rendering's WorldMap paints, and over
// it, at the middle of each stretch of each biome, its title, centred and kept inside the map, in the
// interface's letters; a biome without end, in the map's lower right corner. Of an island (decision 0160) its lands
// are named where each lies deepest, and of its sea only the last kind, which is what lies in the corner: its strand
// and the kinds of sea by its shore lie side by side in a few tiles, where their names would lie over each other.
// --overview draws it into a picture; a map in play can draw it later.

using Engine.Graphics;
using Game.Art;
using Game.Gen;
using Game.Rendering;

namespace Game.Ui;

public static class WorldMapView
{
    /// <summary>
    /// Draws a map painted for a plan, its centre `radius` pixels in from its corner, at (0, 0) of a painter,
    /// and over it the titles of the plan's biomes, at `scale` times the interface's text.
    /// </summary>
    public static void Draw(IPainter painter, Lettering lettering, PixelCanvas map, Plan plan, int radius = 0, int scale = 2)
    {
        if (radius <= 0) radius = WorldMap.RadiusOf(plan);
        painter.DrawImage(map, 0, 0);
        for (int b = 0; b < plan.Rules.Biomes.Count; b++)
        {
            // A biome of places is on no map: its places are outlined as structures are (decision 0073).
            if (plan.Rules.Biomes[b].OfPlaces) continue;
            string title = plan.Rules.Biomes[b].Kind.Title;
            double width = lettering.Measure(title, scale), high = Layout.TextSize * scale;
            // A biome without end (the sea past all its other kinds) is everything round the map's corners: its name
            // goes in the lower right corner, where nothing else is (the review of milestone 12, N4).
            ZoneRule zone = plan.Rules.Zones[plan.Rules.Biomes[b].Zone];
            bool last = zone.Kind.Island == null || zone.Sea[^1].Biome == b;
            if (zone.Kind.Island != null && !last && plan.Rules.Biomes[b].Flat) continue;
            if (zone.Endless && last)
            {
                lettering.Write(painter, title, map.Width - width - 4, map.Height - 4, scale, InterfaceArt.Letters);
                continue;
            }
            // Centred on each middle, and kept inside the map.
            foreach ((int x, int y) in plan.Map.MiddlesOf(b))
                lettering.Write(painter, title, Math.Clamp(x + radius - width / 2, 2, map.Width - width - 2),
                    Math.Clamp(y + radius + high / 2, high + 2, map.Height - 2), scale, InterfaceArt.Letters);
        }
    }
}
