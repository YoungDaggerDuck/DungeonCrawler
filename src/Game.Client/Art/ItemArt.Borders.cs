// What the border of Mossdeep and the Cinderways gives (milestone 24, Game.Content's Items.Borders.cs), drawn as the other items are, on a square of sixteen in a few flat tones (decision 0115). ItemArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class ItemArt
{
    // One column of basalt: its head, and three of its six sides.
    static PixelCanvas ColumnsIcon() => Sprites.Sprite(
    [
        "................",
        ".....HHHHHH.....",
        "...HHttttttHH...",
        "..HttttttttttM..",
        "..HttttttttttM..",
        "..lMttttttttMd..",
        "..llMMttttMMdd..",
        "..lllmMMMMmddd..",
        "..lllmmmmmmddd..",
        "..lkllmmmmmddd..",
        "..lllmmmmkmddd..",
        "..lllmmmmmmdkd..",
        "..llkmmmmmmddd..",
        "...llmmmmmmdd...",
        "....lmmmmmmd....",
        "......mmmm......",
    ], new Pal
    {
        { 'H', Rgba.Hex("#bdbbce") }, { 't', Rgba.Hex("#8d8ba1") }, { 'M', Rgba.Hex("#676579") }, { 'l', Rgba.Hex("#605e71") }, { 'm', Rgba.Hex("#4b495a") }, { 'd', Rgba.Hex("#383644") }, { 'k', Rgba.Hex("#2f2d39") },
    });
}
