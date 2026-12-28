// The colours the crystals of deeprock come in (decision 0182): rose, violet, aqua and gold. A thing of crystal is four kinds of tile, and of item, one number after another in this order (Tiles.Hollows.cs, Items.Hollows.cs), and is drawn from four lists of pictures alike.
//
// It is a class of its own so that the tables of tiles and items, which are made in files of theirs, find it made.

using Engine.Graphics;

namespace Game.Content;

public static class Hues
{
    public const int Count = 4;

    /// <summary>As names of tiles and items have them, and as the player reads them.</summary>
    public static readonly string[] Names = ["rose", "violet", "aqua", "gold"], Titles = ["Rose", "Violet", "Aqua", "Gold"];

    /// <summary>The light each gives, where it gives any.</summary>
    public static readonly Rgba[] Lights = [new(156, 66, 92), new(104, 72, 158), new(44, 134, 146), new(158, 108, 48)];

    /// <summary>A light of one of them, dimmer: so many of eight parts of it.</summary>
    public static Rgba Dimmed(int hue, int eighths) => new((byte)(Lights[hue].R * eighths / 8), (byte)(Lights[hue].G * eighths / 8), (byte)(Lights[hue].B * eighths / 8));
}
