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

    // A block of mossy rock with a cleft in its front, and the water that falls out of it.
    static PixelCanvas SpringIcon() => Sprites.Sprite(
    [
        "................",
        "...HHgHHHgHH....",
        "..HHHgHHgHHHHg..",
        ".HgHHHHgHHHgHHg.",
        ".gHHgGHHHGgHHgG.",
        ".GgHGggHgggGHgG.",
        ".dGGdccccccdGGd.",
        ".RrrcWsWWsWcrrd.",
        ".RrrcWswWswcrrd.",
        ".rrdcswWswWcdrd.",
        ".RrrcWsWswWcrrd.",
        ".rrrcswWsWscrrd.",
        ".rdrcWWsWswcrdd.",
        ".rrrFFWFFWFFrrd.",
        "..dFFWFFFFWFFd..",
        "....FsFFFFsF....",
    ], new Pal
    {
        { 'H', Rgba.Hex("#7d9a4c") }, { 'g', Rgba.Hex("#5d7a3e") }, { 'G', Rgba.Hex("#42592f") }, { 'R', Rgba.Hex("#68745a") }, { 'r', Rgba.Hex("#525d47") }, { 'd', Rgba.Hex("#353d2f") }, { 'c', Rgba.Hex("#1d3f4c") },
        { 'w', Rgba.Hex("#55a5ae") }, { 's', Rgba.Hex("#84c9c8") }, { 'W', Rgba.Hex("#b6e4dc") }, { 'F', Rgba.Hex("#f2fbf8") },
    });

    // One of the flowers of the silver meadow, a small one, as it stands there (BorderDrawings.g.cs).
    static PixelCanvas HeartIcon(Drawing[] of)
    {
        PixelCanvas flower = of[3].Colour();
        var icon = new PixelCanvas(16, 16);
        icon.DrawImage(flower, (16 - flower.Width) / 2, Math.Max(16 - flower.Height, (16 - flower.Height) / 2));
        return icon;
    }
}
