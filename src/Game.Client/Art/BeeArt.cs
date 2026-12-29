// A bee (decision 0213): as small as one is beside a hive, gold and brown with a pale wing over it.

using Engine.Graphics;

namespace Game.Art;

static class BeeArt
{
    public static PixelCanvas Of(bool east, int beat)
    {
        var pal = new Pal { { 'y', Rgba.Hex("#ffd04c") }, { 'b', Rgba.Hex("#6a3c18") }, { 'o', Rgba.Hex("#d8891c") }, { 'w', Rgba.Hex("#fdf6e2") }, { 'v', Rgba.Hex("#c9d2de") } };
        string[] rows = (east, beat) switch
        {
            (true, 0) => [".w..", "wv..", "ybyb"], (true, _) => ["....", "wvw.", "ybyb"],
            (false, 0) => ["..w.", "..vw", "byby"], _ => ["....", ".wvw", "byby"],
        };
        return Sprites.Sprite(rows, pal);
    }
}
