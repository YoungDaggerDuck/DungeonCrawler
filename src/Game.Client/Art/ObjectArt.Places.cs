// What stands in natural places besides trees (ObjectArt.cs is the hub; decisions 0076 and 0078): a meadow's low bush
// and boulder and its tufts of tall grass, as the owner drew them, and the skywell's fanleaf at the water. (The fern and
// what lies flat in the grass are in ObjectArt.Undergrowth.cs.) Each is drawn at true size, lit from
// the upper left and shaded on the right, never mirrored and never built of mirrored halves, its edge a dark tone of its
// own ramp and never ink. Each has designs, chosen by its place (PictureAt).

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How many designs the bush, the boulder, the tall grass and the fanleaf have.</summary>
    public const int BushDesigns = 5, BoulderDesigns = 4, TallGrassDesigns = 3, FanleafDesigns = 2;

    /// <summary>
    /// A low bush as the owner drew it (decision 0078), one of BushDesigns: five lumps of leaf by the crown's painter,
    /// its top lump in the light, blades at its foot; three green, one in white bloom, one in pink. It stops feet; a shot
    /// flies over. Cut with a pick (decision 0086).
    /// </summary>
    public static Picture Bush(int design)
    {
        design %= BushDesigns;
        const int Width = 26, Height = 22;
        var colour = new PixelCanvas(Width, Height);
        int salt = 0xB05 + design * 11;
        (double X, double Y, double Rx, double Ry)[] places = [(13, 8, 7, 6), (7, 12, 6, 5), (19, 12, 6, 5), (11, 15, 6, 4.5), (17, 16, 5.5, 4)];
        var lumps = new Lump[places.Length];
        for (int i = 0; i < lumps.Length; i++)
        {
            uint h = Hash.Bits(i, design, salt);
            double x = design % 2 == 1 ? Width - places[i].X : places[i].X;
            lumps[i] = new Lump(x + (int)(h % 3) - 1, places[i].Y + (int)(h >> 4) % 2, places[i].Rx, places[i].Ry);
        }
        PaintFootGrass(colour, 4, Width - 5, Height - 1, salt + 7);
        int[] tone = PaintCrown(colour, lumps, 0, Palette.Canopy, salt);
        // In bloom: five small flowers on its upper lumps, where the leaves are lit.
        if (design >= 3)
        {
            Rgba[] petal = design == 3 ? Palette.Daisy : Palette.Rose;
            Rgba heart = design == 3 ? Palette.Buttercup[1] : Palette.Buttercup[2];
            int placed = 0;
            for (int k = 0; k < 40 && placed < 5; k++)
            {
                int x = 4 + Hash.Below(k, 1, salt + 9, Width - 9), y = 3 + Hash.Below(k, 2, salt + 9, 10);
                if (tone[y * Width + x] < 3 || tone[(y + 2) * Width + x + 2] < 0 || tone[y * Width + x + 2] < 0) continue;
                colour.SetPixel(x + 1, y, petal[^1]);
                colour.SetPixel(x, y + 1, petal[^1]);
                colour.SetPixel(x + 2, y + 1, petal[^2]);
                colour.SetPixel(x + 1, y + 2, petal[0]);
                colour.SetPixel(x + 1, y + 1, heart);
                placed++;
            }
        }
        return new Picture(colour, Width / 2, Height + 1) { ShadowWidth = 22, ShadowHeight = 8, ShadowTone = Shade };
    }

    // A stone of the field into a picture: an uneven round lit as a ball from the upper left, in Fieldstone's tones, its edge a tone of its own (never ink), a crack down its face and moss on its upper left.
    static void PaintStone(PixelCanvas into, double cx, double cy, double rx, double ry, int salt, bool mossy)
    {
        Rgba[] st = Palette.Fieldstone, moss = Palette.Canopy;
        for (int y = (int)(cy - ry) - 1; y <= (int)(cy + ry) + 1; y++)
            for (int x = (int)(cx - rx) - 1; x <= (int)(cx + rx) + 1; x++)
            {
                if (x < 0 || y < 0 || x >= into.Width || y >= into.Height) continue;
                double nx = (x + 0.5 - cx) / rx, ny = (y + 0.5 - cy) / ry, r = nx * nx + ny * ny;
                // The outline bulges and dips in cells of two pixels, so it is a stone and not an ellipse; flat at its foot.
                int lump = Hash.Below((x + 40) >> 1, (y + 40) >> 1, salt, 100);
                if (r > 0.86 + lump * 0.0028 || ny > 0.82) continue;
                double z = Math.Sqrt(Math.Max(0, 1 - Math.Min(1, r)));
                double lit = -(nx * 0.62 + ny * 0.78) * 0.75 + z * 0.42 - 0.04;
                // Mostly its middle and lower tones, as the owner's stones are: the light is a cap on its upper left.
                int t = lit > 0.78 ? 5 : lit > 0.52 ? 4 : lit > 0.18 ? 3 : lit > -0.16 ? 2 : 1;
                bool edge = r > 0.68 + lump * 0.0028 || ny > 0.66;
                if (edge) t = Math.Min(t, ny > 0.1 || nx > 0.3 ? 0 : 2);
                // Moss over its upper left, in whole patches a few pixels across, lit as the stone is.
                if (mossy && nx * 0.6 + ny < -0.12 && !edge && Noise.Lattice(x * 13 >> 2, y * 13 >> 2, 3, salt + 1) > 104)
                {
                    into.SetPixel(x, y, moss[lit > 0.6 ? 4 : lit > 0.3 ? 3 : 2]);
                    continue;
                }
                into.SetPixel(x, y, st[t]);
            }
        for (int k = 0; k < (int)ry; k++)
        {
            int x = (int)(cx + rx * 0.25) - k / 2, y = (int)(cy - ry * 0.35) + k;
            if (x >= 0 && y >= 0 && x < into.Width && y < into.Height && Palette.Fieldstone.Contains(into.GetPixel(x, y)) && into.GetPixel(x, y) != st[0]) into.SetPixel(x, y, st[1]);
        }
    }

    /// <summary>
    /// A boulder of the meadow (decision 0078), one of BoulderDesigns: two single stones and two clusters of two or
    /// three, a warm grey lit to near white, mossy towards the light, grass at the foot; one cluster with pink blooms
    /// in its moss. It stops feet and a shot flies over it. Broken with a stone pick (decision 0086).
    /// </summary>
    public static Picture Boulder(int design)
    {
        design %= BoulderDesigns;
        (int w, int h) = design switch { 0 => (27, 22), 1 => (24, 19), _ => (34, 26) };
        var colour = new PixelCanvas(w, h);
        int salt = 0xB0D + design * 17;
        (double X, double Y, double Rx, double Ry)[] stones = design switch
        {
            0 => [(13.5, 12, 12.5, 11)],
            1 => [(12, 10.5, 11, 9.5)],
            2 => [(22, 11, 9, 8.5), (10, 15, 9.5, 9), (24, 18, 8, 7)],
            _ => [(11, 11, 9, 8.5), (23, 15, 10, 9.5)],
        };
        for (int i = 0; i < stones.Length; i++)
            PaintStone(colour, stones[i].X, stones[i].Y + (h - 1 - stones.Max(s => s.Y + s.Ry * 0.82)), stones[i].Rx, stones[i].Ry, salt + i * 5, i != 1 || design == 3);
        if (design == 3)
        {
            Rgba[] rose = Palette.Rose;
            foreach ((int x, int y) in new[] { (6, 6), (11, 4), (19, 9) })
            {
                if (colour.GetPixel(x + 1, y + 1).A == 0) continue;
                colour.SetPixel(x + 1, y, rose[3]);
                colour.SetPixel(x, y + 1, rose[2]);
                colour.SetPixel(x + 2, y + 1, rose[2]);
                colour.SetPixel(x + 1, y + 2, rose[1]);
                colour.SetPixel(x + 1, y + 1, Palette.Buttercup[2]);
            }
        }
        PaintFootGrass(colour, 1, w - 2, h - 1, salt + 7);
        return new Picture(colour, w / 2, h + 1) { ShadowWidth = w, ShadowHeight = 8, ShadowTone = Shade };
    }

    /// <summary>
    /// A tuft of tall grass (decision 0078), one of TallGrassDesigns: five to eight blades from one root that lean and
    /// bend, in the grass's own tones, lit at the tip and on the west. A figure walks through it; a hand pulls it
    /// (decision 0086).
    /// </summary>
    public static Picture TallGrass(int design)
    {
        Rgba[] m = Palette.Meadow;
        const int Width = 12, Height = 12;
        var colour = new PixelCanvas(Width, Height);
        design %= TallGrassDesigns;
        int blades = 5 + design + Hash.Below(design, 0, 0x7A10, 2);
        for (int i = 0; i < blades; i++)
        {
            uint h = Hash.Bits(i, design, 0x7A11);
            double from = Width / 2.0 + (i - blades / 2.0) * 0.8, lean = ((int)(h % 9) - 4 + (i - blades / 2.0) * 1.1) / 10.0;
            int high = 6 + (int)(h >> 4) % 6;
            for (int k = 0; k < high; k++)
            {
                double s = k / (double)high;
                int x = (int)Math.Round(from + lean * high * s * s * 1.2), y = Height - 1 - k;
                if (x < 0 || x >= Width || y < 0) break;
                double lit = -(x - Width / 2.0) / Width * 1.2 + s * 0.8 - 0.15;
                int t = k == high - 1 ? 7 : lit > 0.5 ? 6 : lit > 0.2 ? 5 : lit > -0.1 ? 4 : 3;
                if (k < 2) t = 2;
                colour.SetPixel(x, y, m[t]);
            }
        }
        return new Picture(colour, Width / 2, Height + 1) { ShadowWidth = 8, ShadowTone = Shade };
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
