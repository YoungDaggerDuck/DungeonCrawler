// Where everything of the interface is (engine guide §9): one record of every position, worked out from the
// window's size and the interface-size setting, and kept until either changes (Interface.LayoutFor). Drawing,
// clicking and the gamepad's focus all read this same record, so a slot is always where it looks.
//
// It is pixel art at a whole-number scale of its own (Layout.Scale.cs): by default the world's, smaller when
// the fullest set of things shown at once would not fit. Every place is on the interface's own grid of art
// pixels, counted from the window's top-left corner. The parts are in files by subject: the heads-up display
// (Layout.Hud.cs), the bag and the page above it (Layout.Bag.cs), the crafting window beside them
// (Layout.Crafting.cs), the windows for talking (Layout.Talk.cs) and trading (Layout.Trade.cs), the chat (Layout.Chat.cs), the pause menu (Layout.Pause.cs), what is under a point and
// what the focus moves between (Layout.Spots.cs), and the part of the window left to the world, where the
// player is drawn (Layout.World.cs). All places are in window pixels.

using Engine;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>
    /// In the interface's art pixels: the gap from the window's edges, a slot's side and the gap between two,
    /// the gap under the hotbar, the size of text, and the height of a line of it.
    /// </summary>
    public const int Edge = 5, SlotSize = 20, Gap = 2, Foot = 5, TextSize = 8, Line = 10;

    /// <summary>The setting moves the scale by up to this many steps either way.</summary>
    public const int MostSize = 2;

    public int Width { get; }
    public int Height { get; }

    /// <summary>Window pixels to one of the interface's art pixels: a whole number.</summary>
    public int Scale { get; }

    /// <summary>The interface-size setting this was made for, from −2 to 2.</summary>
    public int SizeSetting { get; }

    /// <summary>True for a layout made while the crafting window is open: its scale leaves room for it beside the bag.</summary>
    public bool ForCrafting { get; }

    /// <summary>True for a layout made while the window for trading is open, which is higher than the bag's.</summary>
    public bool ForTrade { get; }

    // The window's size in the interface's art pixels, whole ones only.
    readonly int gridW, gridH;

    /// <summary>The layout of a window of this size, for an interface-size setting; one for the crafting window if asked.</summary>
    public static Layout For(int width, int height, int sizeSetting = 0, bool forCrafting = false, bool forTrade = false) => new(width, height, sizeSetting, forCrafting, forTrade);

    /// <summary>True if this layout is the one a window of this size and this setting would have.</summary>
    public bool IsFor(int width, int height, int sizeSetting, bool forCrafting = false, bool forTrade = false) =>
        width == Width && height == Height && Math.Clamp(sizeSetting, -MostSize, MostSize) == SizeSetting && forCrafting == ForCrafting && forTrade == ForTrade;

    Layout(int width, int height, int sizeSetting, bool forCrafting, bool forTrade)
    {
        (Width, Height) = (Math.Max(1, width), Math.Max(1, height));
        SizeSetting = Math.Clamp(sizeSetting, -MostSize, MostSize);
        (ForCrafting, ForTrade) = (forCrafting, forTrade);
        Scale = ScaleFor(Width, Height, SizeSetting, forCrafting, forTrade);
        (gridW, gridH) = (Width / Scale, Height / Scale);
        PlaceHud();
        PlaceBag();
        PlaceCrafting();
        PlaceTalk();
        PlaceTrade();
        PlaceChat();
        PlacePause();
        PlaceTitle();
    }

    // A rectangle given in the interface's art pixels, as window pixels.
    Rect At(int x, int y, int w, int h) => new(x * Scale, y * Scale, w * Scale, h * Scale);
}
