// The pictures of what is thrown and shot out of the far lands' chests (decision 0283), turned round as they fly: made once, when the first of them is asked for (ArtLibrary.FarFinds).

using Engine.Graphics;

namespace Game.Art;

public sealed class FarFindArt
{
    /// <summary>A ball out of the hand cannon.</summary>
    public PixelCanvas Ball { get; } = ItemArt.CannonBall();

    /// <summary>The disc, turning: eight pictures of one time round; and the two sticks the same way, the red one's first.</summary>
    public PixelCanvas[] Discus { get; } = [.. Enumerable.Range(0, 8).Select(static k => Disc(k * Math.PI / 4))];
    public PixelCanvas[] Sticks { get; } = [.. Turning(ItemArt.TwinRed()), .. Turning(ItemArt.TwinBlue())];

    static readonly Rgba[] gold = [Rgba.Hex("#8a5a22"), Rgba.Hex("#b8862c"), Rgba.Hex("#dca83e"), Rgba.Hex("#f2c858"), Rgba.Hex("#fdeea6")];

    // It lies flat as it flies: a round one looks down on, a ring cut into it, and the light that goes round with it.
    static PixelCanvas Disc(double turn)
    {
        const double Broad = 6.2, Deep = 4.9;
        var picture = new PixelCanvas(15, 13);
        for (int y = 0; y < 13; y++)
            for (int x = 0; x < 15; x++)
            {
                double u = (x - 7) / Broad, v = (y - 6) / Deep, r = Math.Sqrt(u * u + v * v);
                if (r > 1)
                {
                    // (Its rim, where one sees it from the side.)
                    double under = (y - 7.4) / Deep;
                    if (y > 6 && u * u + under * under <= 1) picture.SetPixel(x, y, gold[0]);
                    continue;
                }
                double away = Math.Abs(Math.IEEERemainder(Math.Atan2(v, u) - turn, Math.PI));
                int tone = r > 0.84 ? u + v < 0 ? 3 : 1 : r is > 0.50 and < 0.66 ? 1 : 2;
                if (away < 0.34 && r > 0.2) tone = Math.Min(4, tone + 2);
                picture.SetPixel(x, y, gold[tone]);
            }
        return picture;
    }

    static PixelCanvas[] Turning(PixelCanvas of)
    {
        var all = new PixelCanvas[8];
        for (int k = 0; k < all.Length; k++) all[k] = ToolArt.Round(of, of.Width / 2.0 + 0.01, of.Height / 2.0 + 0.01, 0, 2 * k, 19);
        return all;
    }
}
