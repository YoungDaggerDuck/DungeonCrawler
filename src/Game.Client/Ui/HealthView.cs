// The player's health: a bar in the top-left corner of the window, as full as they are well, where the layout
// says (Layout.Hud.cs). It is drawn at the interface's own scale, on either painter.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Sim;

namespace Game.Ui;

public static class HealthView
{
    public static void Draw(IPainter painter, Layout layout, Player player)
    {
        int s = layout.Scale;
        Rect bar = layout.Health;
        // A dark panel with a rim, and inside it the part that is left, lighter along its top.
        painter.FillRect(bar.X, bar.Y, bar.W, bar.H, Palette.Stone[1].WithAlpha(230));
        painter.FillRect(bar.X + s, bar.Y + s, bar.W - 2 * s, bar.H - 2 * s, Palette.Ink.WithAlpha(215));
        double inside = Layout.HealthWide - 2, share = Num.Clamp(player.Health / player.MaxHealth, 0, 1);
        int filled = player.Alive ? Math.Max(1, Num.RoundToInt(inside * share)) : 0;
        if (filled == 0) return;
        painter.FillRect(bar.X + s, bar.Y + s, filled * s, bar.H - 2 * s, Palette.Copper[2]);
        painter.FillRect(bar.X + s, bar.Y + s, filled * s, s, Palette.Copper[3]);
    }
}
