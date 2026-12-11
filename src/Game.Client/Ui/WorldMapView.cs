// The map of a world with the names of its biomes (decision 0047): the map Rendering's WorldMap paints, and over
// it, at the middle of each stretch of each biome, its title, centred and kept inside the map, in the
// interface's letters. --overview
// draws it into a picture; a map in play can draw it later.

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
    public static void Draw(IPainter painter, Lettering lettering, PixelCanvas map, Plan plan, int radius = WorldMap.Radius, int scale = 2)
    {
        painter.DrawImage(map, 0, 0);
        for (int b = 0; b < plan.Rules.Biomes.Count; b++)
        {
            string title = plan.Rules.Biomes[b].Kind.Title;
            double width = lettering.Measure(title, scale), high = Layout.TextSize * scale;
            // Centred on each middle, and kept inside the map where a middle lies near its edge (the great wall's).
            foreach ((int x, int y) in plan.Map.MiddlesOf(b))
                lettering.Write(painter, title, Math.Clamp(x + radius - width / 2, 2, map.Width - width - 2),
                    Math.Clamp(y + radius + high / 2, high + 2, map.Height - 2), scale, InterfaceArt.Letters);
        }
    }
}
