// The tools, as the owner drew them (decision 0113): a square of sixteen each, its head to the upper left and its grip to the
// lower right, in a slot and in the hand alike. The rows are the owner's own shapes, written out by a script
// (ToolArt.g.cs); a material is another eight colours in the same places. A bow in use is seen from its side, drawn here.
//
// A tool is held by the bright band of its grip (HandX, HandY), and pointed by turning the picture over, never by turning
// it round, so that every pixel stays a pixel (FigureArt.Blows.cs).

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ToolArt
{
    /// <summary>The pixel of a tool's picture that is in the hand.</summary>
    public const int HandX = 9, HandY = 9;

    /// <summary>The tool an item is, or null for what is none.</summary>
    public static PixelCanvas? Paint(ushort item) => item switch
    {
        Items.WoodSword => Sprites.Sprite(WoodSwordRows, WoodTones()),
        Items.StoneSword => Sprites.Sprite(StoneSwordRows, StoneTones()),
        Items.WoodPick => Sprites.Sprite(WoodPickRows, WoodTones()),
        Items.StonePick => Sprites.Sprite(StonePickRows, StoneTones()),
        Items.WoodBow => Sprites.Sprite(WoodBowRows, WoodTones()),
        _ => null,
    };

    /// <summary>The middle of a bent bow's grip in its picture (BowInUse).</summary>
    public const int GripX = 5, GripY = 7;

    /// <summary>A bow in use, seen from its side: its string to the archer, its belly away to the right.</summary>
    public static PixelCanvas BowInUse() => Sprites.Sprite(
    [
        "lo.....",
        "srr....",
        "s.pr...",
        "s..pr..",
        "s..prr.",
        "s...prr",
        "s....yy",
        "s....yy",
        "s....yo",
        "s...prr",
        "s..prr.",
        "s..pr..",
        "s.pr...",
        "srr....",
        "lo.....",
    ], WoodTones());
}
