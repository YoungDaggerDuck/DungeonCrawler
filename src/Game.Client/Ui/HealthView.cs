// The player's health: a bar in the top-left corner of the window, as full as they are well. It is drawn at
// the interface's own whole-number scale, from the same kind of layout as the hotbar (engine guide §9).

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Sim;

namespace Game.Ui;

/// <param name="Bar">The whole bar, in window pixels.</param>
public sealed record HealthLayout(int Scale, Rect Bar)
{
    /// <summary>The bar's size and its gap from the window's corner, in the interface's art pixels.</summary>
    public const int Wide = 66, High = 7, Corner = 5;

    public static HealthLayout For(int scale) => new(scale, new Rect(Corner * scale, Corner * scale, Wide * scale, High * scale));
}

public sealed class HealthView
{
    public void Draw(Renderer2D renderer, HealthLayout layout, Player player)
    {
        int s = layout.Scale;
        Rect bar = layout.Bar;
        // A dark panel with a rim, and inside it the part that is left, lighter along its top.
        renderer.FillRect(bar.X, bar.Y, bar.W, bar.H, Palette.Stone[1].WithAlpha(230));
        renderer.FillRect(bar.X + s, bar.Y + s, bar.W - 2 * s, bar.H - 2 * s, Palette.Ink.WithAlpha(215));
        double inside = HealthLayout.Wide - 2, share = Num.Clamp(player.Health / player.MaxHealth, 0, 1);
        int filled = player.Alive ? Math.Max(1, Num.RoundToInt(inside * share)) : 0;
        if (filled == 0) return;
        renderer.FillRect(bar.X + s, bar.Y + s, filled * s, bar.H - 2 * s, Palette.Copper[2]);
        renderer.FillRect(bar.X + s, bar.Y + s, filled * s, s, Palette.Copper[3]);
    }
}
