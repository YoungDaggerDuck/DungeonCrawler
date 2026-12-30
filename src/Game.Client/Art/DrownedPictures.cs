// The pictures of the drowned room that are no tile's (decision 0228; tools/mockups/drowned.py draws them): the stone out of its drain, weed, and the links of its chain.

using Engine.Graphics;

namespace Game.Art;

public sealed class DrownedPictures
{
    static Picture Of(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY, null);

    public readonly Picture Stopper = Of(PropDrawings.DrownedStoppers[0]);
    public readonly Picture[] Weeds = [.. PropDrawings.DrownedWeeds.Select(Of)];

    /// <summary>A link that lies flat, and one on its edge.</summary>
    public readonly PixelCanvas[] Links = [Link(true), Link(false)];

    static PixelCanvas Link(bool flat)
    {
        string[] rows = flat ? [".LLM.", "L...D", ".MDD."] : ["......", "LMMMD.", ".DDD.."];
        var c = new PixelCanvas(rows[0].Length, rows.Length);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] is not '.' and var tone) c.SetPixel(x, y, tone switch { 'L' => Rgba.Hex("#c6ccd4"), 'M' => Rgba.Hex("#8a909c"), _ => Rgba.Hex("#4c5260") });
        return c;
    }
}
