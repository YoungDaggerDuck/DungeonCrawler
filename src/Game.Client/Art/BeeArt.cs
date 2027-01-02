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

    /// <summary>A swarm as it hangs in the air at one moment: for whoever asks for a creature's picture and has no clock (the art lab).</summary>
    public static Picture Swarm()
    {
        var all = new PixelCanvas(26, 20);
        for (int n = 0; n < 14; n++)
        {
            double a = n * 2.4, r = 2.6 * Math.Sqrt(n);
            PixelCanvas bee = Of(n % 2 == 0, n / 2 % 2);
            int x = 11 + (int)Math.Round(r * Math.Cos(a)), y = 8 + (int)Math.Round(0.72 * r * Math.Sin(a));
            for (int j = 0; j < bee.Height; j++)
                for (int i = 0; i < bee.Width; i++)
                    if (bee.GetPixel(i, j).A > 0) all.SetPixel(x + i, y + j, bee.GetPixel(i, j));
        }
        return new Picture(all, 13, 20);
    }
}
