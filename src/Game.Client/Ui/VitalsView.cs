// The player's hearts and their Glow (decision 0033), top left where the layout puts them (Layout.Hud.cs):
// a row of hearts, or two, each a share of the most health, and under it a row of droplets, each a share of the most
// Glow. A heart part full is its full picture cut off from the right over its empty one; a droplet part full
// is cut off from the top, as a liquid fills. Whole art pixels only.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class VitalsView
{
    /// <summary>How much health one heart shows at the least: a tenth of a new player's most.</summary>
    public const double HealthPerHeart = Player.MostHealth / Layout.VitalsCount;

    /// <summary>
    /// How much health one heart shows for a most health (decisions 0033, 0138 and 0205): HealthPerHeart, until the two rows
    /// there is room for are not enough; past that, a heart's share grows, so the two always show it all.
    /// </summary>
    public static double PerHeart(double mostHealth) => Math.Max(HealthPerHeart, mostHealth / Layout.HeartsMost);

    /// <summary>How many hearts a most health is shown in: one for each share, up to two rows of twelve.</summary>
    public static int HeartsFor(double mostHealth) =>
        Math.Clamp((int)Math.Ceiling(mostHealth / PerHeart(mostHealth) - 1e-9), 1, Layout.HeartsMost);

    /// <summary>How full a heart or a droplet is, from 0 to 1: the `index`th of a row in which each shows `per`.</summary>
    public static double Fill(double amount, double per, int index) => Math.Clamp((amount - index * per) / per, 0, 1);

    public static void Draw(IPainter painter, ArtLibrary art, Layout layout, Player player)
    {
        int s = layout.Scale;
        double health = player.Alive ? player.Health : 0;
        double per = PerHeart(player.MaxHealth);
        int hearts = HeartsFor(player.MaxHealth);
        for (int i = 0; i < hearts; i++)
            Cell(painter, art, layout.HeartCell(i), s, Fill(health, per, i), InterfacePicture.Heart, InterfacePicture.HeartEmpty, across: true);
        int droplets = Math.Min(Layout.VitalsCount, (int)Math.Ceiling(GlowStore.Most / GlowStore.PerDroplet));
        for (int i = 0; i < droplets; i++)
            Cell(painter, art, layout.Cell(layout.Droplets, i), s, Fill(player.Glow, GlowStore.PerDroplet, i), InterfacePicture.Droplet, InterfacePicture.DropletEmpty, across: false);
    }

    // One heart or droplet: the empty picture, and over it as much of the full one as it is full.
    static void Cell(IPainter painter, ArtLibrary art, Rect at, int s, double fill, InterfacePicture full, InterfacePicture empty, bool across)
    {
        PixelCanvas whole = art.Interface(full), none = art.Interface(empty);
        painter.DrawImage(none, at.X, at.Y, none.Width * s, none.Height * s);
        if (across)
        {
            int wide = Num.RoundToInt(whole.Width * fill);
            if (wide > 0) painter.DrawImage(whole, 0, 0, wide, whole.Height, at.X, at.Y, wide * s, whole.Height * s);
        }
        else
        {
            int high = Num.RoundToInt(whole.Height * fill), from = whole.Height - high;
            if (high > 0) painter.DrawImage(whole, 0, from, whole.Width, high, at.X, at.Y + from * s, whole.Width * s, high * s);
        }
    }
}
