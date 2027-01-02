// A trident as it flies, and as it stands in the sand (decision 0265): a long pole and three points, in thirty-two turns. Painted by rule, pixel by pixel, since it turns (the same as tools/mockups/foes/undead.py has it in a hand).

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class ForkArt
{
    /// <summary>How many turns there are, the first to the east and from there clockwise; how far its points are from the middle of a picture, and how far the other end; and how large a picture is.</summary>
    public const int Turns = 32, Reach = 8, Pole = 14, Side = 33;

    static readonly Rgba dark = Rgba.Hex("#4e3828"), wood = Rgba.Hex("#a67c50"), grip = Rgba.Hex("#7e5c3c"), bar = Rgba.Hex("#8a949c");
    static readonly Rgba[] steel = [Rgba.Hex("#a6b0b4"), Rgba.Hex("#dfe4e2"), Rgba.Hex("#ffffff")];

    public static PixelCanvas Of(int turn)
    {
        var picture = new PixelCanvas(Side, Side);
        double a = turn * Math.Tau / Turns, ux = Math.Cos(a), uy = Math.Sin(a), nx = -uy, ny = ux;
        void Put(double x, double y, Rgba tone)
        {
            int px = Side / 2 + (int)Math.Round(x), py = Side / 2 + (int)Math.Round(y);
            if (px >= 0 && py >= 0 && px < Side && py < Side) picture.SetPixel(px, py, tone);
        }
        for (int i = -Pole; i <= 1; i++)
        {
            Put(ux * i + (Math.Abs(ux) > 0.5 ? 0 : 1), uy * i + (Math.Abs(ux) > 0.5 ? 1 : 0), dark);
            Put(ux * i, uy * i, i % 5 == 0 ? grip : wood);
        }
        for (double q = -3; q <= 3.01; q += 0.5) Put(ux + nx * q, uy + ny * q, bar);
        for (int q = -1; q <= 1; q++)
            for (int i = 0; i < (q == 0 ? Reach - 1 : Reach - 2); i++) Put(ux * (i + 1) + nx * q * 3, uy * (i + 1) + ny * q * 3, steel[i > 4 ? 2 : i > 2 ? 1 : 0]);
        return picture;
    }

    /// <summary>One that has come down, its points in the ground and its pole aslant the way it came: from the left, or from the right.</summary>
    public static PixelCanvas Stuck(bool fromLeft)
    {
        var picture = new PixelCanvas(15, 17);
        int s = fromLeft ? -1 : 1, foot = 7;
        for (int i = 0; i < 14; i++)
        {
            int x = foot + (int)Math.Round(s * i * 0.44), y = 14 - i;
            if (x + 1 < 15) picture.SetPixel(x + 1, y, grip);
            picture.SetPixel(x, y, i % 5 == 0 ? grip : wood);
        }
        for (int x = -3; x <= 3; x++) picture.SetPixel(foot + x, 15, steel[0]);
        foreach (int x in (int[])[-3, 0, 3]) picture.SetPixel(foot + x, 16, bar);
        return picture;
    }
}
