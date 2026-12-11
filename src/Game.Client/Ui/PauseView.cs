// The pause menu (PauseMenu.cs, Layout.Pause.cs): a veil over the whole window, and a panel in the middle with
// its title and a raised button for each choice. The button under the pointer is lighter; the one the gamepad's
// focus is on has the focus's warm corners while the gamepad is in use.

using Engine;
using Engine.Graphics;
using Game.Art;

namespace Game.Ui;

public static class PauseView
{
    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Spot hover, Spot focus, bool padLast)
    {
        int s = layout.Scale;
        painter.FillRect(0, 0, layout.Width, layout.Height, InterfaceArt.Veil);
        BagView.Panel(painter, layout.PausePanel, s);
        Rect title = layout.PauseTitle;
        lettering.Write(painter, PauseMenu.Title, title.CenterX - lettering.Measure(PauseMenu.Title, s) / 2, title.Bottom - 4 * s, s, InterfaceArt.Letters);
        for (int i = 0; i < layout.PauseButtons.Length; i++)
        {
            Rect at = layout.PauseButtons[i];
            bool lit = hover == Spot.PauseButton(i) || (padLast && focus == Spot.PauseButton(i));
            Button(painter, at, s, lit);
            string words = PauseMenu.Choices[i].Words;
            lettering.Write(painter, words, at.CenterX - lettering.Measure(words, s) / 2, at.Bottom - 3 * s, s, InterfaceArt.Letters);
        }
        if (padLast && focus.Kind == SpotKind.PauseButton) Corners(painter, layout.PauseButtons[focus.Index], s);
    }

    /// <summary>A raised button: its face, lit along the top and left, in shade along the bottom and right; lighter when lit.</summary>
    public static void Button(IPainter painter, Rect at, int s, bool lit)
    {
        painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, lit ? InterfaceArt.ButtonHover : InterfaceArt.ButtonFace);
        painter.FillRect(at.X + s, at.Y, at.W - 2 * s, s, InterfaceArt.PanelLight);
        painter.FillRect(at.X, at.Y + s, s, at.H - 2 * s, InterfaceArt.PanelLight);
        painter.FillRect(at.X + s, at.Bottom - s, at.W - 2 * s, s, Palette.Stone[0]);
        painter.FillRect(at.Right - s, at.Y + s, s, at.H - 2 * s, Palette.Stone[0]);
    }

    /// <summary>The focus's warm corners round any rectangle, a pixel outside it.</summary>
    public static void Corners(IPainter painter, Rect at, int s)
    {
        Rect o = at.Inflate(2 * s);
        Rgba warm = Palette.Flame[4];
        double arm = 4 * s;
        foreach ((double x, double y, double sx, double sy) in new[] { (o.X, o.Y, 1.0, 1.0), (o.Right - s, o.Y, -1.0, 1.0), (o.X, o.Bottom - s, 1.0, -1.0), (o.Right - s, o.Bottom - s, -1.0, -1.0) })
        {
            painter.FillRect(sx > 0 ? x : x - arm + s, y, arm, s, warm);
            painter.FillRect(x, sy > 0 ? y : y - arm + s, s, arm, warm);
        }
    }
}
