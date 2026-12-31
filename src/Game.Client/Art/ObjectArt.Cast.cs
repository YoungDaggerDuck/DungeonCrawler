// The shadow the light casts from a thing that stands (decision 0091; ObjectArt.cs is the hub). It is made from the
// thing's own picture, never drawn into it, and the renderer lays it on the ground under what stands (WorldRenderer,
// pass 2), as it lays a tree's dappled shade. The light is at the upper left, so each pixel of the thing falls from its
// height over its foot down and to the right: deep along the foot, lighter beyond, its edge soft and its corners
// rounded. One rule for every thing, so a stone, a flower and a stump all lie in the same light.

using Engine.Graphics;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How far a pixel's shadow falls for each pixel of its height: to the right, and down the screen.</summary>
    public const double CastAcross = 0.6, CastDown = 0.32;

    /// <summary>How strong the cast shadow is, as alphas: along the foot, the rest of it, and the two steps in which it goes out.</summary>
    public const byte CastDeep = 138, CastLight = 104, CastEdge = 66, CastRim = 32;

    /// <summary>
    /// The shadow a picture casts, in the trees' shade green with an alpha for each pixel: a canvas whose top-left corner is
    /// the picture's, reaching past its right and lower edges as far as the shadow falls. Each column's foot is its lowest
    /// pixel; a pixel at height h over it falls to (x + 0.6 h, foot + 1 + 0.32 h). With a reach, only the pixels so high
    /// over the foot or lower cast: tall grass, which the light passes through. On stone the shade is plum, not green (`tone`).
    /// </summary>
    public static PixelCanvas Cast(PixelCanvas picture, int reach = 0, Rgba? tone = null)
    {
        int w = picture.Width, h = picture.Height;
        int tallest = 0;
        var feet = new int[w];
        var tops = new int[w];
        for (int x = 0; x < w; x++)
        {
            (feet[x], tops[x]) = (-1, -1);
            for (int y = 0; y < h; y++)
                if (picture.GetPixel(x, y).A != 0)
                {
                    if (tops[x] < 0) tops[x] = y;
                    feet[x] = y;
                }
            if (feet[x] >= 0) tallest = Math.Max(tallest, feet[x] - tops[x]);
        }
        int cw = w + (int)Math.Ceiling(tallest * CastAcross) + 3, ch = h + (int)Math.Ceiling(tallest * CastDown) + 3;
        var deep = new bool[cw * ch];
        var shadow = new bool[cw * ch];
        for (int x = 0; x < w; x++)
        {
            if (feet[x] < 0) continue;
            for (int height = 0; height <= feet[x] - tops[x]; height++)
            {
                if (reach > 0 && height > reach) break; // a thing seen through casts from its foot alone
                if (height > 0 && picture.GetPixel(x, feet[x] - height).A == 0) continue;
                int sx = (int)Math.Round(x + CastAcross * height + 0.5), sy = (int)Math.Round(feet[x] + 1 + CastDown * height);
                if (sx < 0 || sy < 0 || sx >= cw || sy >= ch) continue;
                shadow[sy * cw + sx] = true;
                if (height <= 2) deep[sy * cw + sx] = true;
            }
        }
        // Whole: each row filled from its first pixel to its last, then a pixel with one above and one below filled.
        for (int y = 0; y < ch; y++)
        {
            int first = -1, last = -1;
            for (int x = 0; x < cw; x++)
                if (shadow[y * cw + x]) (first, last) = (first < 0 ? x : first, x);
            for (int x = first; x >= 0 && x <= last; x++) shadow[y * cw + x] = true;
        }
        var grown = (bool[])shadow.Clone();
        for (int y = 1; y < ch - 1; y++)
            for (int x = 0; x < cw; x++)
                if (shadow[(y - 1) * cw + x] && shadow[(y + 1) * cw + x]) grown[y * cw + x] = true;
        shadow = grown;
        bool On(int x, int y) => x < w && y < h && picture.GetPixel(x, y).A != 0;
        // Round: a corner pixel (open on two sides that meet) goes, twice over, but where the thing stands or along its foot.
        for (int round = 0; round < 2; round++)
        {
            var cut = (bool[])shadow.Clone();
            for (int y = 1; y < ch - 1; y++)
                for (int x = 1; x < cw - 1; x++)
                {
                    int i = y * cw + x;
                    if (!shadow[i] || On(x, y) || deep[i]) continue;
                    bool across = !shadow[i - 1] || !shadow[i + 1], down = !shadow[i - cw] || !shadow[i + cw];
                    if (across && down) cut[i] = false;
                }
            shadow = cut;
        }
        return Softened(shadow, deep, cw, ch, tone ?? ArtLibrary.ShadeGreen);
    }

    // How much of what lies round a pixel is in shadow, each neighbour by how near it is: whole within, and less and less over its edge.
    static readonly int[] near = [1, 3, 4, 3, 1], below = [1, 2, 1];

    // A shade as it is laid on the ground: in flat steps, each wholly itself, and paler toward its edge, which is round and lies a pixel past what is in shadow. (Its edge was frayed, every other pixel of it; on bright sand that was a row of tacks. The owner, 31 December 2026: "The tacks etc. don't seem natural! Soften and improve".)
    static PixelCanvas Softened(bool[] shadow, bool[] deep, int wide, int high, Rgba tone)
    {
        const int Past = 2;
        var canvas = new PixelCanvas(wide + Past, high + Past);
        double Share(bool[] of, int x, int y)
        {
            int all = 0, on = 0;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -2; dx <= 2; dx++)
                {
                    int weighs = near[dx + 2] * below[dy + 1], nx = x + dx, ny = y + dy;
                    all += weighs;
                    if (nx >= 0 && ny >= 0 && nx < wide && ny < high && of[ny * wide + nx]) on += weighs;
                }
            return (double)on / all;
        }
        for (int y = 0; y < canvas.Height; y++)
            for (int x = 0; x < canvas.Width; x++)
            {
                byte alpha = Share(shadow, x, y) switch { >= 0.86 => Share(deep, x, y) >= 0.55 ? CastDeep : CastLight, >= 0.60 => CastEdge, >= 0.34 => CastRim, _ => 0 };
                if (alpha > 0) canvas.SetPixel(x, y, tone.WithAlpha(alpha));
            }
        return canvas;
    }

    /// <summary>
    /// The shade of a thing that is round itself, a hut or half a boat, as a tree's is: one soft round on the ground, to its right and a little down the screen, in the same steps. All of it is told in the picture's own pixels: its middle, and how far it goes to a side and to its near edge.
    /// </summary>
    public static PixelCanvas RoundShade(double x, double y, double across, double down, Rgba tone)
    {
        int wide = (int)Math.Ceiling(x + across) + 1, high = (int)Math.Ceiling(y + down) + 1;
        var canvas = new PixelCanvas(wide, high);
        for (int py = 0; py < high; py++)
            for (int px = 0; px < wide; px++)
            {
                double dx = (px + 0.5 - x) / across, dy = (py + 0.5 - y) / down;
                byte alpha = Math.Sqrt(dx * dx + dy * dy) switch { < 0.62 => CastLight, < 0.84 => CastEdge, < 1 => CastRim, _ => 0 };
                if (alpha > 0) canvas.SetPixel(px, py, tone.WithAlpha(alpha));
            }
        return canvas;
    }
}
