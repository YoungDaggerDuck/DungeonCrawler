// The interface's scale (Layout.cs is the hub): window pixels to one of its art pixels, a whole number. It is
// the world's own scale (Camera.ScaleFor), moved by the interface-size setting, and never so large that the
// fullest set of things shown together would not fit. That needs 320 by 180 of its art pixels, so a window of
// the least size it is kept to (640 by 360) has room for the interface at a scale of 2, and a full-HD one at up
// to 6; at the world's own scale it is 2 and 4. The pause menu's choices step the setting only as far as the
// scale changes (NextSetting), and one that would change nothing is drawn dim. With the bag open it needs more
// (Layout.Bag.cs, Layout.Crafting.cs): the same scale at most windows, a step smaller at some while it is open.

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

    /// <summary>The same with the bag open: with crafting to its left, and arrows, coins and what is worn to its right (Layout.Bag.cs), and all of it clear of the player, who is drawn in the middle of the window.</summary>
    public static int FitsBag(int width, int height) => Math.Max(1, (int)Math.Min(Math.Min(width / (double)BagNeedWide, height / (double)BagNeedHigh), UnderFeet(width, height) / BagHigh));

    // How much of a window is under the player's feet, in window pixels.
    static double UnderFeet(int width, int height) => height / 2.0 - FigureDown * Camera.ScaleFor(width, height);

    /// <summary>The interface's scale for a window and a setting, and for the bag open if asked.</summary>
    public static int ScaleFor(int width, int height, int sizeSetting, bool forBag = false, Open forWide = Open.None, int moreHearts = 0) =>
        Math.Min(forWide == Open.Trade ? FitsTrade(width, height) : forWide == Open.Board ? FitsBoard(width, height) : forWide == Open.Chest ? FitsChest(width, height, moreHearts) : forBag ? FitsBag(width, height) : Fits(width, height), Math.Max(1, Camera.ScaleFor(width, height) + Math.Clamp(sizeSetting, -MostSize, MostSize)));

    /// <summary>
    /// The setting a step larger (way 1) or smaller (way −1) than this one: the nearest that changes the scale
    /// of this window, or this one if none does. So no choice of the pause menu changes the setting and not
    /// what is seen.
    /// </summary>
    public int NextSetting(int way)
    {
        for (int next = SizeSetting + way; next >= -MostSize && next <= MostSize; next += way)
            if (ScaleFor(Width, Height, next, ForBag, ForWide, MoreHearts) != Scale) return next;
        return SizeSetting;
    }

    /// <summary>True if the interface can be made larger (way 1) or smaller (way −1) in this window.</summary>
    public bool CanResize(int way) => NextSetting(way) != SizeSetting;
}
