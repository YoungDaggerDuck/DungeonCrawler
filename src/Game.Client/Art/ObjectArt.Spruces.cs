// The meadow's spruces, as the owner drew them (ObjectArt.cs is the hub; decision 0078; the broad trees are in
// ObjectArt.Crowns.cs): a point on top and tiers down from it, each a skirt of drooping boughs that ends in points,
// broader than the one over it and in its shade for two rows; the darkest tree of the meadow, in Needle, each tier lit
// along its top where it faces the light, which comes from the upper left. And what a felled tree leaves, its stump.
//
// A spruce's designs come from a design number: how many tiers, how broad at the foot, how tall, which way it leans.
// The young spruce has three, one of them squat and round as the short conifers of the study of light and foliage are.
// A spruce sways as every tree does: its upper tiers a pixel left, in the middle, a pixel right. Never mirrored.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>The designs of the spruce and of its young.</summary>
    public const int SpruceDesigns = 4, YoungSpruceDesigns = 3;

    /// <summary>A spruce's picture and a young one's: so wide and high, the trunk's foot at the middle of the bottom.</summary>
    public const int SpruceWidth = 46, SpruceHeight = 80, YoungSpruceWidth = 30, YoungSpruceHeight = 46;

    /// <summary>
    /// Paints a spruce's tiers into a picture, from its tip down to the row its lowest boughs hang to: so many tiers, the
    /// lowest so wide at its hem (half of it), `round` for tiers that are rounded lumps and not skirts. The upper tiers are
    /// moved `sway` across. Gives back each pixel's tier, −1 where there is none, for tests.
    /// </summary>
    public static int[] PaintSpruce(PixelCanvas into, int cx, int tip, int hem, int tiers, int half, int sway, bool round, int salt)
    {
        Rgba[] n = Palette.Needle;
        int width = into.Width, height = into.Height, total = hem - tip;
        var tier = new int[width * height];
        Array.Fill(tier, -1);
        // From the lowest tier up: each over the top of the one under it.
        for (int k = tiers - 1; k >= 0; k--)
        {
            int top = tip + k * total / tiers - (k == 0 ? 0 : 3), bottom = tip + (k + 1) * total / tiers, high = bottom - top;
            double wide = 5 + k * (half - 5) / (double)Math.Max(1, tiers - 1);
            // No tier sits square on the one under it: each is a pixel off to one side or the other, by the design.
            int mid = cx + (k < tiers / 2 ? sway : 0) + Hash.Below(k, 7, salt + 2, 3) - 1;
            for (int y = top; y <= bottom + 4; y++)
            {
                double down = Math.Min(1.0, (y - top) / (double)high);
                // A skirt widens from half its hem at its top; a round tier bulges.
                double reach = round ? wide * Math.Sqrt(Math.Max(0, 1 - (down * 2 - 1.1) * (down * 2 - 1.1) * 0.75)) : wide * (0.50 + 0.50 * down);
                if (k == 0 && y - top < 4) reach = Math.Min(reach, 1 + (y - top) * 0.6);   // the tip, two wide
                for (int x = mid - (int)wide - 1; x <= mid + (int)wide + 1; x++)
                {
                    if (x < 0 || x >= width || y < 0 || y >= height) continue;
                    int dx = x - mid, bough = Num.FloorMod(dx + 2, 5);
                    // The hem ends in points, one to a bough of five pixels, the longest at its middle: 2 to 4 long;
                    // and it droops: its outer boughs hang a row or two lower than those by the trunk.
                    int point = round ? (bough == 2 ? 2 : bough is 1 or 3 ? 1 : 0) : (bough == 2 ? 3 + Hash.Below(Num.FloorDiv(dx + 2, 5), k, salt, 2) : bough is 1 or 3 ? 2 : 0);
                    int droop = round ? 0 : (int)((dx > 0 ? 3.5 : 2.5) * dx * dx / (wide * wide)) - 1;
                    if (y > bottom + point + droop || Math.Abs(dx) + 0.5 > reach) continue;
                    int at = y * width + x;
                    // Boughs run out and down from the trunk: a rib every fourth pixel along that slant is a tone up.
                    // The tier is lit at its top and on its left, and darkens to its hem.
                    bool rib = Num.FloorMod(Math.Abs(dx) - (y - top) / 2, 4) == 0, left = dx < wide / 5;
                    // The light is from the upper left: the left third a tone up, all right of the trunk a tone down, and
                    // the ribs of the left boughs brighter than those of the right. (So its halves are never mirrors.)
                    int side = dx < -wide / 3 ? 1 : dx > wide / 8 ? -1 : 0;
                    int tone = (down < 0.3 ? 3 : down < 0.6 ? 2 : 1) + side + (rib ? (dx < 0 ? 2 : 1) - (down < 0.6 ? 0 : 1) : 0);
                    if (y >= bottom + droop - 2) tone = Math.Min(tone, 1);            // the hem is in its own shade
                    if (y - top < 3 && k > 0) tone = y - top < 2 && left ? 5 : 4;     // its top catches the light
                    tier[at] = k;
                    into.SetPixel(x, y, n[Math.Clamp(tone, 1, 5)]);
                }
            }
        }
        // A tier lies in the shade of the one over it for two rows under that one's hem; and the whole is dark only on
        // the edge that faces down or right, never ringed.
        for (int y = 1; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int at = y * width + x, mine = tier[at];
                if (mine < 0) continue;
                for (int up = 1; up <= 3 && y - up >= 0; up++)
                {
                    int over = tier[at - up * width];
                    if (over == mine) continue;
                    if (over >= 0 && over < mine) into.SetPixel(x, y, n[0]);
                    break;
                }
                bool right = x == width - 1 || tier[at + 1] < 0, below = y == height - 1 || tier[at + width] < 0;
                if (right || below) into.SetPixel(x, y, n[below && !right ? 1 : 0]);
                else if (tier[at - width] < 0) into.SetPixel(x, y, n[x <= cx ? 5 : 4]);   // an edge that faces up catches the light
            }
        return tier;
    }

    /// <summary>
    /// A spruce (decision 0078), one of SpruceDesigns, in one of SwayFrames: two tall, five tiers and nearly the
    /// picture's height, and two of middle size. It stands and stops feet.
    /// </summary>
    public static Picture Spruce(int design, int frame)
    {
        design %= SpruceDesigns;
        var colour = new PixelCanvas(SpruceWidth, SpruceHeight);
        int salt = 0x5B0 + design * 29, foot = SpruceWidth / 2, bottom = SpruceHeight - 1;
        bool tall = design < 2;
        int tiers = tall ? 5 : 4, half = tall ? 20 + design : 14 + (design - 2) * 2, tip = tall ? 3 + design * 5 : 32 - (design - 2) * 4;
        PaintTrunk(colour, foot, bottom, bottom - 9, 0, 5, 9, Palette.Bark, salt, flared: 4, root: 3);
        PaintFootGrass(colour, foot - 7, foot + 7, bottom, salt + 7);
        PaintSpruce(colour, foot, tip, bottom - 7, tiers, half, frame - 1, false, salt);
        return new Picture(colour, foot, SpruceHeight + 2) { ShadowWidth = tall ? 36 : 26, ShadowHeight = tall ? 13 : 10, ShadowTone = Shade, Thins = bottom - 4 };
    }

    /// <summary>
    /// A young spruce, one of YoungSpruceDesigns, in one of SwayFrames: three or four tiers; the third design squat and
    /// round. It stands and stops feet.
    /// </summary>
    public static Picture YoungSpruce(int design, int frame)
    {
        design %= YoungSpruceDesigns;
        var colour = new PixelCanvas(YoungSpruceWidth, YoungSpruceHeight);
        int salt = 0x5C0 + design * 23, foot = YoungSpruceWidth / 2, bottom = YoungSpruceHeight - 1;
        bool squat = design == 2;
        PaintTrunk(colour, foot, bottom, bottom - 6, 0, 3, 5, Palette.Bark, salt, flared: 2, root: 2);
        PaintFootGrass(colour, foot - 5, foot + 5, bottom, salt + 7);
        PaintSpruce(colour, foot, squat ? 15 : 4 + design * 4, bottom - 4, squat ? 3 : 4 - design, squat ? 13 : 11 + design, frame - 1, squat, salt);
        return new Picture(colour, foot, YoungSpruceHeight + 2) { ShadowWidth = 20, ShadowHeight = 8, ShadowTone = Shade };
    }

    /// <summary>
    /// What a felled tree leaves (decision 0086): a stump, cut level, its top a pale round of rings lit from the upper
    /// left, bark below with roots into the grass. It stops feet and a shot flies over it. (Its own picture after the
    /// owner's comes with the logs.)
    /// </summary>
    public static Picture TreeStump()
    {
        const int width = 22, height = 16;
        var colour = new PixelCanvas(width, height);
        Rgba[] b = Palette.Bark;
        int cx = width / 2;
        // The bark: a short drum, flaring into roots.
        for (int y = 5; y < height; y++)
        {
            int half = 7 + (y > height - 4 ? y - (height - 4) : 0) + (y == height - 1 ? 1 : 0);
            for (int x = cx - half; x < cx + half; x++)
            {
                if (x < 0 || x >= width) continue;
                double u = (x + 0.5 - cx) / half;
                int t = u < -0.75 ? 2 : u < -0.2 ? 3 : u < 0.4 ? 2 : u < 0.8 ? 1 : 0;
                if (Hash.Below(x, y / 3, 0x57, 7) == 0 && t > 0) t--;
                colour.SetPixel(x, y, b[t]);
            }
        }
        // The cut: an oval of pale wood with a ring and a heart.
        for (int y = 0; y < 9; y++)
            for (int x = 0; x < width; x++)
            {
                double nx = (x + 0.5 - cx) / 7.5, ny = (y + 0.5 - 4.5) / 4.2, r = nx * nx + ny * ny;
                if (r > 1) continue;
                int t = r > 0.72 ? (nx + ny > 0.2 ? 3 : 4) : r is > 0.3 and < 0.45 ? 4 : r < 0.06 ? 3 : 5;
                colour.SetPixel(x, y, b[t]);
            }
        return new Picture(colour, cx, height) { ShadowWidth = 22, ShadowHeight = 7, ShadowTone = Shade };
    }
}
