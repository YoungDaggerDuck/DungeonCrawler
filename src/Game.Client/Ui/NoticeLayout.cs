// Where the notices are (engine guide §9): a record worked out from the window's size and the interface's
// scale, read by the drawing (NoticeView.cs). They stand in the middle at the top of the window, each wrapped
// to a share of its width, one under another, clear of the health bar.

using Engine;

namespace Game.Ui;

/// <param name="Scale">Window pixels to one pixel of the interface's art.</param>
/// <param name="Area">Where the notices may be, in window pixels: centred, below the top edge.</param>
public sealed record NoticeLayout(int Scale, Rect Area)
{
    /// <summary>The gap above the first notice, a line's height, the gap between two notices, and the text's size: in the interface's art pixels.</summary>
    public const int Top = 18, Line = 10, Between = 4, TextSize = 8;

    public static NoticeLayout For(int width, int height, int scale)
    {
        // Two thirds of the window wide, and never wider than 320 of the interface's pixels, on its grid.
        int wide = Math.Min(width / scale * 2 / 3, 320) * scale;
        int left = (width / scale * scale - wide) / 2 / scale * scale;
        return new NoticeLayout(scale, new Rect(left, Top * scale, wide, Math.Max(0, height - Top * scale)));
    }
}
