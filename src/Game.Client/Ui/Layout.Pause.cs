// The pause menu (Layout.cs is the hub): a panel in the middle of the window, its title, and a button under
// another for each choice (PauseMenu.Choices), over a veil that covers the whole window.

using Engine;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>The pause panel's width, its title row's height, and a button's height, in art pixels.</summary>
    public const int PauseWide = 128, PauseTitleHigh = 12, ButtonHigh = 13;

    public Rect PausePanel { get; private set; }
    public Rect PauseTitle { get; private set; }

    /// <summary>The menu's buttons, in the order of its choices.</summary>
    public Rect[] PauseButtons { get; } = new Rect[PauseMenu.Choices.Length];

    void PlacePause()
    {
        int n = PauseButtons.Length, high = Pad + PauseTitleHigh + n * ButtonHigh + (n - 1) * Gap + Pad;
        int left = (gridW - PauseWide) / 2, top = (gridH - high) / 2;
        PausePanel = At(left, top, PauseWide, high);
        PauseTitle = At(left + Pad, top + Pad, PauseWide - 2 * Pad, PauseTitleHigh);
        for (int i = 0; i < n; i++)
            PauseButtons[i] = At(left + Pad, top + Pad + PauseTitleHigh + i * (ButtonHigh + Gap), PauseWide - 2 * Pad, ButtonHigh);
    }
}
