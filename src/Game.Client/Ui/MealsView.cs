// What the player has eaten and drunk that still does something (decision 0157), beside their droplets: a small sign for each, and for how many minutes yet. The last minute it blinks.

using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class MealsView
{
    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Player player, double clock)
    {
        if (!player.Alive) return;
        int s = layout.Scale;
        double x = layout.Droplets.Right + 6 * s, y = layout.Droplets.Y;
        if (player.MealFor > 0) Sign(art.Meals.Of(player.Meal), player.MealFor);
        if (player.Fed > 0) Sign(art.Meals.Bowl, player.Fed);
        if (player.Quick > 0) Sign(art.Meals.Pepper, player.Quick);

        void Sign(PixelCanvas sign, double seconds)
        {
            if (seconds < 10 && clock % 0.5 > 0.3) return;
            painter.DrawImage(sign, x, y, sign.Width * s, sign.Height * s);
            string left = Figures.Of((int)Math.Ceiling(seconds / 60));
            lettering.Write(painter, left, x + 11 * s, y + 7 * s, s, InterfaceArt.Letters);
            x += 11 * s + lettering.Measure(left, s) + 6 * s;
        }
    }
}
