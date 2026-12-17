// The pause menu (PauseMenu.cs, Layout.Pause.cs): a veil over the whole window, and a panel in the middle with
// its title and a raised button for each choice. The button under the pointer is lighter; the one the gamepad's
// focus is on has the focus's warm corners while the gamepad is in use. A choice that would change nothing (the
// interface already as large, or as small, as this window lets it be) is drawn flat, its words dim. Every face
// is drawn before any words, so the menu is a few batches.

using Engine;
using Engine.Graphics;
using Game.Art;

namespace Game.Ui;

public static class PauseView
{
    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Spot hover, Spot focus, bool padLast, int music, int sounds)
    {
        int s = layout.Scale;
        painter.FillRect(0, 0, layout.Width, layout.Height, InterfaceArt.Veil);
        BagView.Panel(painter, layout.PausePanel, s);
        for (int i = 0; i < layout.PauseButtons.Length; i++)
        {
            Rect at = layout.PauseButtons[i];
            bool lit = hover == Spot.PauseButton(i) || (padLast && focus == Spot.PauseButton(i));
            if (Does(layout, i)) Button(painter, at, s, lit);
            else Flat(painter, at, s);
        }
        if (padLast && focus.Kind == SpotKind.PauseButton) Corners(painter, layout.PauseButtons[focus.Index], s);
        Rect title = layout.PauseTitle;
        lettering.Write(painter, PauseMenu.Title, title.CenterX - lettering.Measure(PauseMenu.Title, s) / 2, title.Bottom - 4 * s, s, InterfaceArt.Letters);
        for (int i = 0; i < layout.PauseButtons.Length; i++)
        {
            Rect at = layout.PauseButtons[i];
            string words = PauseMenu.Words(i, music, sounds);
            lettering.Write(painter, words, at.CenterX - lettering.Measure(words, s) / 2, at.Bottom - 3 * s, s, Does(layout, i) ? InterfaceArt.Letters : InterfaceArt.Dim);
        }
    }

    /// <summary>True if choosing this button would change something: the size's two only while the scale can move that way.</summary>
    public static bool Does(Layout layout, int button) => PauseMenu.Choices[button].Choice switch
    {
        PauseChoice.Larger => layout.CanResize(1),
        PauseChoice.Smaller => layout.CanResize(-1),
        _ => true,
    };

    // A button that would do nothing: its face alone, flat, in the panel's own shade.
    static void Flat(IPainter painter, Rect at, int s) =>
        painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, InterfaceArt.ButtonFace.WithAlpha(110));

    /// <summary>A raised button: its face, lit along the top and left, in shade along the bottom and right; lighter when lit.</summary>
    public static void Button(IPainter painter, Rect at, int s, bool lit)
    {
        painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, lit ? InterfaceArt.ButtonHover : InterfaceArt.ButtonFace);
        painter.FillRect(at.X + s, at.Y, at.W - 2 * s, s, InterfaceArt.PanelLight);
        painter.FillRect(at.X, at.Y + s, s, at.H - 2 * s, InterfaceArt.PanelLight);
        painter.FillRect(at.X + s, at.Bottom - s, at.W - 2 * s, s, Palette.Stone[0]);
        painter.FillRect(at.Right - s, at.Y + s, s, at.H - 2 * s, Palette.Stone[0]);
    }

    /// <summary>The focus's warm corners round any rectangle, two pixels of the interface outside it, each arm four long.</summary>
    public static void Corners(IPainter painter, Rect at, int s)
    {
        Rect o = at.Inflate(2 * s);
        Rgba warm = Palette.Flame[4];
        double arm = 4 * s;
        for (int corner = 0; corner < 4; corner++)
        {
            bool left = corner % 2 == 0, top = corner < 2;
            double x = left ? o.X : o.Right - s, y = top ? o.Y : o.Bottom - s;
            painter.FillRect(left ? x : x - arm + s, y, arm, s, warm);
            painter.FillRect(x, top ? y : y - arm + s, s, arm, warm);
        }
    }
}
