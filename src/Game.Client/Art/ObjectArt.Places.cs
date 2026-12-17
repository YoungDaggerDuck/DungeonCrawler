// What stands in natural places besides trees (ObjectArt.cs is the hub; decision 0076, review 1): a meadow's low bush
// and boulder and its clumps of tall grass, and the skywell's fanleaf at the water. Each is drawn at true size, lit from
// the upper left and shaded on the right, never mirrored and never built of mirrored halves, its edge a dark tone of its
// own ramp and never ink. Each has designs, chosen by its place (PictureAt).

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How many designs the bush, the boulder, the tall grass and the fanleaf have.</summary>
    public const int BushDesigns = 2, BoulderDesigns = 2, TallGrassDesigns = 3, FanleafDesigns = 2;

    // A bush's masses in a picture of 20 by 13: a low round clump, heavier to one side.
    static readonly Mass[][] BushMasses =
    [
        [new(12, 7, 6, 4), new(7, 8, 5, 4), new(10, 5, 5, 4), new(15, 9, 4, 3)],
        [new(8, 7, 6, 4), new(13, 6, 5, 4), new(5, 9, 4, 3), new(11, 9, 6, 3)],
    ];

    /// <summary>A low bush, one of BushDesigns: a clump of leaf lit from the upper left. It stops feet; a shot flies over.</summary>
    public static Picture Bush(int design)
    {
        var colour = new PixelCanvas(20, 13);
        Crown(colour, BushMasses[design % BushDesigns], 0, Palette.Leaf, 0xB05 + design * 11);
        return new Picture(colour, 10, colour.Height + 1) { ShadowWidth = 14 };
    }

    /// <summary>
    /// A boulder, one of BoulderDesigns: a rounded stone of uneven outline, lit from the upper left, darker underneath,
    /// with a crack and a little moss on its top. It stops feet.
    /// </summary>
    public static Picture Boulder(int design)
    {
        Rgba[] st = Palette.Stone, l = Palette.Leaf;
        (int w, int h, double rx, double ry) = design % BoulderDesigns == 0 ? (16, 12, 7.2, 5.4) : (13, 11, 5.8, 4.9);
        var colour = new PixelCanvas(w, h);
        double cx = w / 2.0 - 0.3, cy = h - ry - 0.6;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                double nx = (x + 0.5 - cx) / rx, ny = (y + 0.5 - cy) / ry, r = nx * nx + ny * ny;
                // The outline bulges and dips in cells of two pixels, so it is a stone and not an ellipse.
                int lump = Hash.Below((x + 40) >> 1, (y + 40) >> 1, 0xB0D + design, 100);
                if (r > 0.84 + lump * 0.003 || (y == h - 1 && Math.Abs(nx) > 0.7)) continue;
                double z = Math.Sqrt(Math.Max(0, 1 - Math.Min(1, r)));
                double lit = -(nx * 0.62 + ny * 0.78) * 0.75 + z * 0.4 - 0.05;
                int t = lit > 0.42 ? 5 : lit > 0.12 ? 4 : lit > -0.2 ? 3 : 2;
                bool edge = r > 0.7 + lump * 0.003;
                if (edge) t = Math.Min(t, ny > 0 || nx > 0.2 ? 2 : 3);
                colour.SetPixel(x, y, st[t]);
            }
        // A crack down its face, and moss on its top towards the light.
        for (int k = 0; k < 4; k++)
        {
            int x = (int)cx + 2 - k / 2, y = (int)(cy - ry * 0.2) + k;
            if (colour.GetPixel(x, y).A > 0) colour.SetPixel(x, y, st[2]);
        }
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
            {
                if (colour.GetPixel(x, y).A == 0) continue;
                if (y > 0 && colour.GetPixel(x, y - 1).A > 0) break;
                if (Hash.Below(x, design, 0xB0E, 3) == 0 || x > cx + 1) break;
                colour.SetPixel(x, y, l[3]);
                if (y + 1 < h && Hash.Below(x, y, 0xB0F, 2) == 0) colour.SetPixel(x, y + 1, l[2]);
                break;
            }
        return new Picture(colour, w / 2, h + 1) { ShadowWidth = w };
    }

    /// <summary>
    /// A clump of tall grass, one of TallGrassDesigns: blades from one root that lean and bend, the western ones lit, a
    /// few with seed heads. A figure walks through it.
    /// </summary>
    public static Picture TallGrass(int design)
    {
        Rgba[] l = Palette.Leaf, w = Palette.Wood;
        const int Width = 13, Height = 17;
        var colour = new PixelCanvas(Width, Height);
        int blades = 7 + design % TallGrassDesigns;
        for (int i = 0; i < blades; i++)
        {
            uint h = Hash.Bits(i, design, 0x7A11);
            double from = Width / 2.0 + (i - blades / 2.0) * 0.9, lean = ((int)(h % 9) - 4 + (i - blades / 2.0) * 0.8) / 10.0;
            int high = 9 + (int)(h >> 4 & 7);
            bool head = (h >> 8 & 3) == 0;
            for (int k = 0; k < high; k++)
            {
                double s = k / (double)high;
                int x = (int)Math.Round(from + lean * high * s * s * 1.4), y = Height - 1 - k;
                if (x < 0 || x >= Width || y < 0) break;
                // Lit on the west of the clump and towards the top; the base in the clump's own shade.
                double lit = -(x - Width / 2.0) / Width * 1.2 + s * 0.6 - 0.2;
                int t = lit > 0.45 ? 5 : lit > 0.15 ? 4 : lit > -0.15 ? 3 : 2;
                if (k < 2) t = 2;
                colour.SetPixel(x, y, l[t]);
                if (head && k >= high - 3) colour.SetPixel(x, y, k == high - 1 ? w[4] : w[3]);
            }
        }
        return new Picture(colour, Width / 2, Height + 1) { ShadowWidth = 8 };
    }

    /// <summary>
    /// The skywell's fanleaf, one of FanleafDesigns: broad fans of leaf on short stems from one root, their ribs showing,
    /// lit from the upper left. A figure walks through it.
    /// </summary>
    public static Picture Fanleaf(int design)
    {
        Rgba[] l = Palette.Leaf;
        const int Width = 16, Height = 12;
        var colour = new PixelCanvas(Width, Height);
        // Each fan: the way its stem leans (degrees, 90 up), how long, and the fan's radius.
        (int Angle, int Stem, double Radius)[] fans = design % FanleafDesigns == 0
            ? [(118, 4, 4.2), (70, 5, 3.6), (150, 2, 3.4), (35, 3, 3.0)]
            : [(100, 5, 4.4), (140, 3, 3.8), (52, 3, 3.4)];
        (double X, double Y) root = (Width / 2.0, Height - 1);
        foreach ((int angle, int stem, double radius) in fans)
        {
            double a = angle * Math.PI / 180, dx = Math.Cos(a), dy = -Math.Sin(a);
            for (int k = 0; k < stem; k++) colour.SetPixel((int)Math.Round(root.X + dx * k), (int)Math.Round(root.Y + dy * k), l[2]);
            (double fx, double fy) = (root.X + dx * (stem + radius * 0.6), root.Y + dy * (stem + radius * 0.6));
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                {
                    double ox = x + 0.5 - fx, oy = y + 0.5 - fy, r = Math.Sqrt(ox * ox + oy * oy);
                    if (r > radius) continue;
                    // A fan opens away from its stem: nothing on the stem's side of its middle.
                    if (ox * dx + oy * dy < -radius * 0.35) continue;
                    double lit = -(ox * 0.62 + oy * 0.78) / radius * 0.8 + 0.1;
                    int t = lit > 0.42 ? 5 : lit > 0.1 ? 4 : lit > -0.25 ? 3 : 2;
                    // Its ribs run out from where the stem meets it, a tone darker.
                    double along = Math.Atan2(oy, ox) * 7;
                    if (r > 1.2 && Math.Abs(along - Math.Round(along)) < 0.12) t = Math.Max(2, t - 1);
                    if (r > radius - 0.9) t = Math.Min(t, 3);
                    colour.SetPixel(x, y, l[t]);
                }
        }
        return new Picture(colour, Width / 2, Height + 1) { ShadowWidth = 10 };
    }
}
