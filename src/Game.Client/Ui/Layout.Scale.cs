// The interface's scale (Layout.cs is the hub): window pixels to one of its art pixels, a whole number. It is
// the world's own scale (Camera.ScaleFor), moved by the interface-size setting, and never so large that the
// fullest set of things shown together would not fit. That needs 320 by 180 of its art pixels, so a window of
// the least size it is kept to (640 by 360) holds the interface at a scale of 2, and a full-HD one at 6. With
// the crafting window open beside the bag it needs 388 across (Layout.Crafting.cs): the same scale at every
// wide window, a step smaller at a squarer one while it is open.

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

    /// <summary>The same with the crafting window open beside the bag, which is wider (Layout.Crafting.cs).</summary>
    public static int FitsCrafting(int width, int height) => Math.Max(1, Math.Min(width / CraftingNeedWide, height / NeedHigh));

    /// <summary>The interface's scale for a window and a setting, and for the crafting window open if asked.</summary>
    public static int ScaleFor(int width, int height, int sizeSetting, bool forCrafting = false) =>
        Math.Min(forCrafting ? FitsCrafting(width, height) : Fits(width, height), Math.Max(1, Camera.ScaleFor(width, height) + Math.Clamp(sizeSetting, -MostSize, MostSize)));
}
