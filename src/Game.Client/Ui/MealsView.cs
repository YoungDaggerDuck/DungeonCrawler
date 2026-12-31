// What the player has eaten and drunk that still does something (decision 0157), beside their droplets: a small sign for each, and for how many minutes yet. The last minute it blinks. Before them, what ails the player (decision 0256), for as many seconds as it does.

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
        // (Beside a chest's window there is no room for them to the right: there they are under the droplets, one under the other.)
        bool under = layout.InARow < Layout.VitalsCount;
        double x = under ? layout.Droplets.X : layout.Droplets.Right + 6 * s, y = under ? layout.Droplets.Bottom + 3 * s : layout.Droplets.Y;
        // What ails them comes first, in seconds (decision 0256).
        for (int k = 1; k < Ailments.Count; k++)
            if (player.AilsFor((Ailment)k) is > 0 and var ails) Sign(art.Meals.Of((Ailment)k), ails, seconds: true, warns: true);
        if (player.MealFor > 0) Sign(art.Meals.Of(player.Meal), player.MealFor);
        if (player.Fed > 0) Sign(art.Meals.Bowl, player.Fed);
        if (player.Quick > 0) Sign(art.Meals.Pepper, player.Quick);
        // A draught out of a chest lasts no more than a minute or two, and says its seconds (decision 0236).
        for (int k = 1; k < Draughts.Count; k++)
            if (player.DraughtFor((Draught)k) is > 0 and var left) Sign(art.Meals.Of((Draught)k), left, seconds: true);

        void Sign(PixelCanvas sign, double for_, bool seconds = false, bool warns = false)
        {
            // (What ails somebody is there while it is there.)
            if (for_ < 10 && clock % 0.5 > 0.3 && !warns) return;
            painter.DrawImage(sign, x, y, sign.Width * s, sign.Height * s);
            string left = Figures.Of((int)Math.Ceiling(seconds ? for_ : for_ / 60));
            lettering.Write(painter, left, x + 11 * s, y + 7 * s, s, InterfaceArt.Letters);
            if (under) y += 11 * s;
            else x += 11 * s + lettering.Measure(left, s) + 6 * s;
        }
    }
}
