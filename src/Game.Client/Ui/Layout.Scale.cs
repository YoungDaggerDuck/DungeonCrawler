// The interface's scale (Layout.cs is the hub): window pixels to one of its art pixels, a whole number. It is
// the world's own scale (Camera.ScaleFor), moved by the interface-size setting, and never so large that the
// fullest set of things shown together would not fit. That needs 320 by 180 of its art pixels, so a window of
// the least size it is kept to (640 by 360) holds the interface at a scale of 2, and a full-HD one at 6.

using Game.Rendering;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>The room, in the interface's art pixels, that the fullest set of things shown together needs.</summary>
    public const int NeedWide = 320, NeedHigh = 180;

    /// <summary>The least window there is room for the interface in at a scale of 2, as the window is kept (WindowLimits).</summary>
    public const int LeastWidth = 640, LeastHeight = 360;

    /// <summary>The largest scale at which the fullest set of things shown together fits a window: 1 at least.</summary>
    public static int Fits(int width, int height) => Math.Max(1, Math.Min(width / NeedWide, height / NeedHigh));

    /// <summary>The interface's scale for a window and a setting.</summary>
    public static int ScaleFor(int width, int height, int sizeSetting) =>
        Math.Min(Fits(width, height), Math.Max(1, Camera.ScaleFor(width, height) + Math.Clamp(sizeSetting, -MostSize, MostSize)));
}
