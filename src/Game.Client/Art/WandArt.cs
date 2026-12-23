// What the two wands and what they throw look like (decision 0124). Simple on purpose: a wand is a stick with one thing on its end; a seed is a spark; the flower it opens into is eight petals in two tones; the whale of
// the other wand is the Starwell's own, small (StarWhale), and where it comes down a ring of water runs out, slowly.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class WandArt
{
    // A wand points up and to the left, as every tool is drawn (ToolArt).
    static readonly string[] BloomRows =
    [
        "................",
        "...pp...........",
        "..pPPpp.........",
        ".pPPyPPp........",
        ".pPyYyPp........",
        "..pPyPPpg.......",
        "..ppPPpgG.......",
        "...pppgGl.......",
        ".....gGlw.......",
        "......glmw......",
        ".......wmlw.....",
        "........wmlw....",
        ".........wmlw...",
        "..........wmld..",
        "...........wdd..",
        "................",
    ];

    static readonly string[] BreachRows =
    [
        "................",
        "..tT............",
        "..tTT...tT......",
        "..ttTT.tTT......",
        "...ttTTTTt......",
        "....tTTTt.......",
        "...tTTTTt.......",
        "..tTTttTTs......",
        ".tTTt..tsSs.....",
        ".tTt....sSsw....",
        "..t......swmw...",
        "..........wmlw..",
        "...........wmlw.",
        "............wmd.",
        ".............dd.",
        "................",
    ];

    /// <summary>A wand's picture, or null for what is none.</summary>
    public static PixelCanvas? Paint(ushort item) => item switch
    {
        Items.BloomWand => Sprites.Sprite(BloomRows, new Pal { { 'p', "#c2508a" }, { 'P', "#f48cb4" }, { 'y', "#ffd25a" }, { 'Y', "#fff3b0" }, { 'g', "#2f7a4a" }, { 'G', "#6cc06a" }, { 'd', "#4b2c26" }, { 'w', "#6e4330" }, { 'm', "#9a6640" }, { 'l', "#c99355" } }),
        Items.BreachWand => Sprites.Sprite(BreachRows, new Pal { { 't', "#2652a6" }, { 'T', "#62a4e2" }, { 's', "#8fa8c8" }, { 'S', "#e2f2fc" }, { 'd', "#1d2348" }, { 'w', "#323c70" }, { 'm', "#4f5f9c" }, { 'l', "#7f93c8" } }),
        _ => null,
    };

    // The part of a number after its point, from 0 to 1.
    static double Part(double v) => v - Math.Floor(v);

    static readonly Rgba[] Petal = [.. new[] { "#b8407c", "#ee7fae", "#ffc2d8" }.Select(Rgba.Hex)], Heart = [.. new[] { "#d98a2a", "#ffd25a", "#fff6c4" }.Select(Rgba.Hex)], Leaf = [.. new[] { "#2c7a50", "#63bd68" }.Select(Rgba.Hex)];

    /// <summary>How many pictures the flower has as it opens, and as it comes apart.</summary>
    public const int Opening = 5, Closing = 5;

    /// <summary>The flower a seed opens into, seen from as high up as everything is: eight petals round a gold heart, four leaves behind them. It opens out of its middle, and at its end its petals thin and are gone.</summary>
    public static PixelCanvas Flower(int frame)
    {
        double open = frame < Opening ? new[] { 0.30, 0.62, 0.88, 1.06, 1.0 }[frame] : 1, gone = frame < Opening ? 0 : (frame - Opening + 1) / (double)(Closing + 1);
        const int wide = 53, high = 45;
        var picture = new PixelCanvas(wide, high);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                double dx = x - wide / 2, dy = (y - high / 2) / 0.84, r = Math.Sqrt(dx * dx + dy * dy) / open, a = Math.Atan2(dy, dx) / (2 * Math.PI);
                if (gone > 0 && Hash.Hash2(x, y, 0xB100) < gone * 1.05) continue;
                double petal = Math.Abs(Part(a * 8 + 0.5) - 0.5) * 2, leaf = Math.Abs(Part(a * 4 + 0.625) - 0.5) * 2; // 0 down the middle of one, 1 between two
                double reach = 21.5 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(petal, 2.6)));
                Rgba? tone = null;
                if (r < 6.2) tone = Heart[r < 2.6 ? 2 : dy < 1 ? 1 : 0];
                else if (r < reach) tone = r > reach - 1.7 && petal > 0.25 ? Petal[0] : Petal[petal < 0.20 && r < 17 ? 2 : 1];
                else if (r < 25.5 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(leaf * 1.7, 2)))) tone = Leaf[leaf < 0.16 ? 1 : 0];
                if (tone is { } t) picture.SetPixel(x, y, t);
            }
        return picture;
    }

    /// <summary>A seed in the air: a spark with four points, in two sizes by turns.</summary>
    public static PixelCanvas Seed(int frame) => Sprites.Sprite(frame % 2 == 0 ? ["..y..", ".yYy.", "yYWYy", ".yYy.", "..y.."] : [".....", "..Y..", ".YWY.", "..Y..", "....."], new Pal { { 'y', "#f29ab8" }, { 'Y', "#ffd98a" }, { 'W', "#fffbe6" } });

    /// <summary>A star of a Starwell, up out of its water (decision 0125): white in its middle, its arms going to blue.</summary>
    public static PixelCanvas Twinkle() => Sprites.Sprite(
        ["....b....", "....b....", "....c....", "...bWb...", "bbcWWWcbb", "...bWb...", "....c....", "....b....", "....b...."], new Pal { { 'b', "#4f93b8" }, { 'c', "#a4d8f6" }, { 'W', "#f4ffff" } });

    /// <summary>How many pictures a ring on the ground has.</summary>
    public const int Rings = 16;

    static readonly Rgba[] Water = [.. new[] { "#2c5f86", "#4f93b8", "#8fd0e6", "#d4f2fa" }.Select(Rgba.Hex)];

    /// <summary>The ring that runs out where the small whale comes down: a thin line that slows as it widens, dims from pale to deep blue, and comes apart in long pieces; and one more, later, inside it.</summary>
    public static PixelCanvas Ring(int frame)
    {
        const int wide = 61, high = 39;
        double u = (frame + 1.0) / Rings;
        var picture = new PixelCanvas(wide, high);
        for (int k = 0; k < 2; k++)
        {
            double v = (u - 0.22 * k) / (1 - 0.22 * k); // how far on this ring is
            if (v <= 0) continue;
            double r0 = 4 + (24 - 7 * k) * (1 - (1 - v) * (1 - v));
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                {
                    double dx = x - wide / 2, dy = (y - high / 2) / 0.62, r = Math.Sqrt(dx * dx + dy * dy), a = Math.Atan2(dy, dx) / (2 * Math.PI);
                    if (Math.Abs(r - r0) >= 0.75 || Part(a * 3 + 0.17 * Math.Sin(a * 13 + k) + 0.4 * k) > 1.35 - v) continue;
                    int tone = (v < 0.22 ? 3 : v < 0.5 ? 2 : v < 0.8 ? 1 : 0) - k - (dy > 0 && v > 0.2 ? 1 : 0);
                    picture.SetPixel(x, y, Water[Math.Max(0, tone)]);
                }
        }
        return picture;
    }

    /// <summary>How many ways the small whale is drawn, and how many moments of a leap.</summary>
    public const int Ways = 16, Moments = 9;

    static StarWhale? calf;

    /// <summary>The small whale at a moment of its leap: on its way up, level, and coming down again, for one of sixteen ways (0 is east, then as the clock turns). The pixel it is held by is the middle of the picture.</summary>
    public static PixelCanvas Calf(int way, int moment)
    {
        calf ??= new StarWhale(33, 1.5);
        double turn = way * 2 * Math.PI / Ways, at = (moment + 0.5) / Moments;
        // Bent along an arc of its own, its snout ahead of its middle and its tail behind: lower than the one it flies, so that it is a whale and not a stick on its way up and down.
        Span<Vector3> spine = stackalloc Vector3[StarWhale.Joints];
        Span<float> roll = stackalloc float[StarWhale.Joints];
        const double reach = 42, bend = 15;
        double middle = 4 * at * (1 - at), over = 25 * middle;
        for (int i = 0; i < StarWhale.Joints; i++)
        {
            double s = StarWhale.First + (StarWhale.Last - StarWhale.First) * i / (StarWhale.Joints - 1), u = at + (0.5 - s) * 0.66, along = (u - at) * reach;
            spine[i] = new Vector3((float)(Math.Cos(turn) * along), (float)(Math.Sin(turn) * along / StarWhale.Flat), (float)(bend * (4 * u * (1 - u) - middle)));
            roll[i] = (float)(Math.Cos(turn) >= 0 ? -0.55 : 0.55);
        }
        calf.Paint(spine, roll, new StarWhale.Pose(0, 1.5, 0.5, moment < 3 ? -0.5 : moment > 5 ? 0.4 : 0, 0.35));
        const int side = 61;
        var picture = new PixelCanvas(side, side);
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                (int px, int py) = (x - side / 2 - calf.Left, y - side / 2 - calf.Top);
                uint p = calf.Picture.GetPacked(px, py);
                if (p != 0 && calf.Height[py * calf.Picture.Width + px] + over > -2) picture.SetPixel(x, y, Rgba.Unpack(p)); // what is still under the ground is not seen
            }
        return picture;
    }
}
