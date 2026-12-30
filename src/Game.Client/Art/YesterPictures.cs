// The pictures of the house of yesterday (decision 0227; tools/mockups/yesterday.py draws them, PropDrawings.g.cs has them): all that stands in its hall, as it was and as it is, by YesterdayPlan.Things; its hearth, burning; and the lantern.

using Engine.Graphics;

namespace Game.Art;

public sealed class YesterPictures
{
    static Picture Of(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY, d.Shining());

    public readonly Picture[] Were = [.. PropDrawings.YesterWere.Select(Of)], Are = [.. PropDrawings.YesterAre.Select(Of)], Fires = [.. PropDrawings.YesterFires.Select(Of)];

    public readonly Picture Lantern = Of(PropDrawings.YesterLanterns[0]);

    /// <summary>The lantern with its light out.</summary>
    public readonly PixelCanvas LanternDark = Sprites.Tinted(PropDrawings.YesterLanterns[0].Colour(), Rgba.Hex("#2c2436"), 0.55);
}
