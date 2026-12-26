// Draws the name of the biome felt where the player stands (PlaceName.cs) at the top of the window, centred in the
// band the layout gives it (Layout.Hud.cs): in letters twice the interface's size where they fit, else its own, ringed
// dark as all the interface's text is, fading out at the end; and only where it fits above any open window.

using Engine.Graphics;
using Game.Art;

namespace Game.Ui;

public static class PlaceNameView
{
    /// <summary>True if the name is drawn this frame: it shows, and fits above any window open (`bottom`).</summary>
    public static bool Drawn(Layout layout, PlaceName place, double bottom) => place.Showing && layout.PlaceName.Bottom <= bottom;

    public static void Draw(IPainter painter, Lettering lettering, Layout layout, PlaceName place, double bottom)
    {
        if (!Drawn(layout, place, bottom)) return;
        int s = layout.Scale, size = 2 * s;
        double wide = lettering.Measure(place.Text, size);
        if (wide > layout.PlaceName.W)
        {
            size = s;
            wide = lettering.Measure(place.Text, size);
        }
        lettering.Write(painter, place.Text, layout.PlaceName.CenterX - wide / 2, layout.PlaceName.Y + Layout.Line * size - 2 * size, size, InterfaceArt.Letters, place.Fade);
    }
}
