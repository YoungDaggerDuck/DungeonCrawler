// The trees of natural places (ObjectArt.cs is the hub; decision 0076): the blossom tree, the bare tree it becomes when
// its blossoms are gathered, and the skywell's greatfern. Each is drawn at true size from a line of action, never from
// circles and never as mirrored halves (engine guide §6): a trunk that leans and bends, and a crown of a few uneven
// masses whose edges are clumps of blossom, lit from the upper left, each mass a sphere of light with its shaded
// underside, its edge a darker rose and never ink.
//
// Measured against references 09, 10 and 11 (docs/art/log.md, round K): a tree there is two to two and a half figures
// across and about twice a figure high, its crown some 70 % of its height, its trunk and root flare the rest. So a
// blossom tree is 32 to 34 pixels across and 42 high against our figure's 16 by 24.
//
// A tree has three designs, chosen by its place (PictureAt), and never mirrored, which would light it from the upper
// right. A blossom tree and a greatfern have three frames of sway, the crown a pixel to the left, in the middle and a
// pixel to the right over the same trunk (WorldRenderer.ObjectFrame picks one by the clock); the bare tree stands still.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How many designs a tree has, and how many frames a crown that sways.</summary>
    public const int TreeDesigns = 3, SwayFrames = 3;

    /// <summary>A tree's picture: so wide and high, its trunk's foot at the middle of the bottom.</summary>
    public const int TreeWidth = 36, TreeHeight = 44;

    // A mass of the crown: its middle and its half sizes across and down, in pixels of the picture.
    readonly record struct Mass(int X, int Y, int Rx, int Ry);

    // A design: the trunk's foot, how far its top leans, where it splits into boughs, and the masses, back to front.
    readonly record struct TreeDesign(int Lean, int Split, (int X, int Y)[] Boughs, Mass[] Crown);

    static readonly TreeDesign[] TreeDesignsTable =
    [
        // Leaning a little east, a broad crown heavier on the west.
        new(3, 26, [(9, 14), (24, 12), (28, 22)],
            [new(13, 12, 9, 8), new(23, 10, 8, 7), new(28, 19, 6, 6), new(9, 21, 7, 6), new(18, 22, 10, 6)]),
        // Leaning west, a taller crown in three tiers.
        new(-3, 25, [(11, 8), (25, 14), (8, 20)],
            [new(17, 8, 8, 6), new(10, 15, 7, 7), new(25, 15, 8, 7), new(15, 22, 9, 6), new(26, 23, 6, 5)]),
        // Nearly straight, a crown wide and low, split by a gap the boughs show through.
        new(1, 27, [(7, 18), (19, 9), (29, 17)],
            [new(19, 10, 9, 7), new(9, 17, 7, 6), new(29, 16, 6, 7), new(14, 23, 8, 5), new(24, 23, 8, 5)]),
    ];

    /// <summary>
    /// A tree in bloom (decision 0076), one of TreeDesigns, in one of SwayFrames: a leaning trunk with a flare of roots,
    /// boughs, and a crown of uneven masses of blossom over it, lit from the upper left. It stands and stops feet.
    /// </summary>
    public static Picture BlossomTree(int design, int frame)
    {
        var colour = new PixelCanvas(TreeWidth, TreeHeight);
        TreeDesign d = TreeDesignsTable[design % TreeDesigns];
        Trunk(colour, d, bare: false);
        Crown(colour, d, frame - 1);
        return new Picture(colour, TreeWidth / 2, TreeHeight + 2) { ShadowWidth = 20 };
    }

    /// <summary>A tree whose blossoms were gathered (decision 0076): the same trunk, its boughs bare, a few buds. It stops feet.</summary>
    public static Picture BareTree(int design)
    {
        var colour = new PixelCanvas(TreeWidth, TreeHeight);
        TreeDesign d = TreeDesignsTable[design % TreeDesigns];
        Trunk(colour, d, bare: true);
        return new Picture(colour, TreeWidth / 2, TreeHeight + 2) { ShadowWidth = 14 };
    }

    // The trunk from its foot to where it splits, its roots flaring at the foot, and its boughs: lit on the left.
    static void Trunk(PixelCanvas into, TreeDesign d, bool bare)
    {
        Rgba[] w = Palette.Wood;
        int foot = TreeWidth / 2, bottom = TreeHeight - 1;
        (int X, int Y) top = (foot + d.Lean, d.Split);
        for (int y = bottom; y >= d.Split; y--)
        {
            double t = (bottom - y) / (double)(bottom - d.Split);
            // A bend: the lean comes mostly in the upper half, as a trunk reaches for the light.
            int x = foot + (int)Math.Round(d.Lean * t * t);
            int half = y > bottom - 3 ? 3 : 2;
            for (int i = -half; i < half; i++)
            {
                // The bark lit a pixel in from its left edge, its edges a darker step: no outline, but no bright rim either.
                Rgba tone = i == -half ? w[2] : i == -half + 1 ? w[3] : i == half - 1 ? w[1] : w[2];
                if (y > bottom - 2 && (i == -half || i == half - 1)) tone = i < 0 ? w[2] : w[1]; // the flare is shaded
                into.SetPixel(x + i, y, tone);
            }
            if (y % 5 == 2 && y < bottom - 3) into.SetPixel(x, y, w[1]); // the bark's furrows
        }
        // Roots: two short spurs either side of the foot.
        foreach ((int dx, Rgba tone) in new[] { (-4, w[2]), (-5, w[1]), (3, w[1]), (4, w[1]) })
            into.SetPixel(foot + dx, bottom, tone);
        into.SetPixel(foot - 4, bottom - 1, w[3]);
        into.SetPixel(foot + 3, bottom - 1, w[1]);

        // Boughs from the top of the trunk out to the masses, two pixels thick near the trunk and one further out.
        foreach ((int bx, int by) in d.Boughs)
        {
            int steps = Math.Max(Math.Abs(bx - top.X), Math.Abs(by - top.Y));
            for (int s = 0; s <= steps; s++)
            {
                int x = top.X + (bx - top.X) * s / Math.Max(1, steps), y = top.Y + (by - top.Y) * s / Math.Max(1, steps);
                into.SetPixel(x, y, s < steps / 2 ? w[2] : w[1]);
                if (s < steps / 3) into.SetPixel(x - 1, y, w[3]);
            }
            if (bare)
            {
                // Twigs off the end, and buds on them.
                Rgba[] b = Palette.Blossom;
                into.SetPixel(bx - 1, by - 1, w[1]);
                into.SetPixel(bx + 1, by - 1, w[1]);
                into.SetPixel(bx - 2, by - 2, b[3]);
                into.SetPixel(bx + 2, by - 2, b[4]);
                into.SetPixel(bx, by - 1, b[3]);
            }
        }
    }

    // The crown, moved `sway` pixels across: masses back to front, each a sphere of light from the upper left, its edge
    // in clumps of two pixels, a front mass shading the one behind along its top, and the edge of the whole a darker rose.
    static void Crown(PixelCanvas into, TreeDesign d, int sway)
    {
        Rgba[] b = Palette.Blossom;
        var owner = new int[TreeWidth * TreeHeight];
        var tone = new int[TreeWidth * TreeHeight];
        Array.Fill(owner, -1);
        for (int m = 0; m < d.Crown.Length; m++)
        {
            Mass mass = d.Crown[m];
            int cx = mass.X + sway;
            for (int y = mass.Y - mass.Ry - 2; y <= mass.Y + mass.Ry + 2; y++)
            {
                for (int x = cx - mass.Rx - 2; x <= cx + mass.Rx + 2; x++)
                {
                    if (x < 0 || y < 0 || x >= TreeWidth || y >= TreeHeight) continue;
                    double nx = (x - cx + 0.5) / mass.Rx, ny = (y - mass.Y + 0.5) / mass.Ry, r = nx * nx + ny * ny;
                    // The edge in clumps: a cell of two by two pixels reaches out or falls short of the mass's round.
                    int clump = Hash.Below((x + 64) >> 1, (y + 64) >> 1, 0x7EE0 + m * 7 + d.Split, 100);
                    if (r > 0.78 + clump * 0.0045) continue;
                    double z = Math.Sqrt(Math.Max(0, 1 - Math.Min(1, r)));
                    double lit = -(nx * 0.62 + ny * 0.78) * 0.7 + z * 0.45 - 0.08;
                    int t = lit > 0.36 ? 4 : lit > -0.08 ? 3 : lit > -0.4 ? 2 : 1;
                    // Blossom in clusters of a few pixels: here and there a cluster a tone lighter, and between them
                    // darker gaps, most on the shaded side, so the crown reads as many blossoms and not as cloth. The
                    // palest tone is for the brightest clusters in the sun alone.
                    int cell = Hash.Below((x + 64 + (y / 3 & 1)) / 3, (y + 64) / 3, 0x7EE5 + m, 100);
                    if (cell < 26 && t >= 2) t = t == 4 && cell < 4 ? 5 : Math.Min(4, t + 1);
                    else if (cell > 70 && t <= 4 && ((x + y) & 1) == 0) t = Math.Max(1, t - 1);
                    int at = y * TreeWidth + x;
                    // A front mass's top shades the one behind for a pixel.
                    if (owner[at] >= 0 && owner[at] != m && y > 0 && (y - 1 < 0 || owner[at - TreeWidth] != m)) t = Math.Max(1, Math.Min(t, 3) - 1);
                    owner[at] = m;
                    tone[at] = t;
                }
            }
        }
        for (int y = 0; y < TreeHeight; y++)
            for (int x = 0; x < TreeWidth; x++)
            {
                int at = y * TreeWidth + x;
                if (owner[at] < 0) continue;
                bool edge = x == 0 || y == 0 || x == TreeWidth - 1 || y == TreeHeight - 1
                    || owner[at - 1] < 0 || owner[at + 1] < 0 || owner[at - TreeWidth] < 0 || owner[at + TreeWidth] < 0;
                int t = tone[at];
                // The edge of the whole: the blossom's plum, never ink.
                if (edge) t = 1;
                into.SetPixel(x, y, b[t]);
            }
    }

    /// <summary>
    /// The skywell's tree (decision 0076), in one of SwayFrames: a short scaled trunk and arching fronds of leaf. Its
    /// fronds sway a pixel either way over the same trunk. It stands and stops feet.
    /// </summary>
    public static Picture Greatfern(int frame)
    {
        Rgba[] l = Palette.Leaf, w = Palette.Wood;
        var pal = new Pal { { 'g', l[1] }, { 'G', l[2] }, { 'L', l[3] }, { 'a', l[4] }, { 'A', l[5] }, { 't', w[1] }, { 'T', w[2] }, { 'B', w[3] } };
        string[] rows =
        [
            "........aA.Aa........",
            "......aALa.aLAa......",
            "....aALLG...GLLAa....",
            "...aLLGg..L..gGLLa...",
            "..aLGg...aLa...gGLa..",
            "..LGg...aLGLa...gGL..",
            ".aLg...aLGgGLa...gLa.",
            ".LG...aLG.T.GLa...GL.",
            ".Gg..aLG.tBT.GLa..gG.",
            ".g...LG..tBT..GL...g.",
            "....LG...tTB...GL....",
            "....G....tBT....G....",
            ".........tTB.........",
            ".........tBT.........",
            "........ttTBT........",
        ];
        int sway = frame - 1;
        var colour = new PixelCanvas(rows[0].Length, rows.Length);
        // The trunk first, then the fronds over it, moved across by the sway (the topmost rows furthest).
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] is 't' or 'T' or 'B') colour.SetPixel(x, y, pal[rows[y][x]]);
        for (int y = 0; y < rows.Length; y++)
        {
            int dx = y < 10 ? sway : 0;
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] is 'g' or 'G' or 'L' or 'a' or 'A' && x + dx >= 0 && x + dx < colour.Width) colour.SetPixel(x + dx, y, pal[rows[y][x]]);
        }
        return new Picture(colour, colour.Width / 2, colour.Height + 2) { ShadowWidth = 14 };
    }

    /// <summary>How many petals a kind sheds into the air at once (decision 0076): a blossom tree three, else none.</summary>
    public static int Sheds(ushort kind) => kind == Game.Content.Tiles.BlossomTree ? 3 : 0;

    /// <summary>How many looks a petal in the air has.</summary>
    public const int PetalLooks = 2;

    /// <summary>A petal in the air: two or three pixels across and two down, in two of the blossom's tones, hard-edged.</summary>
    public static PixelCanvas Petal(int look)
    {
        Rgba[] b = Palette.Blossom;
        var pal = new Pal { { 'P', b[5] }, { 'p', b[4] }, { 'r', b[3] } };
        return Sprites.Sprite(look % PetalLooks == 0 ? ["Pp", "pr"] : ["Pp.", ".pr"], pal);
    }

    /// <summary>
    /// Where a petal shed by a tree at (x, y) is at a moment (decision 0076), in art pixels from the middle of the tree's
    /// foot: across, how far south of the foot it will land (its base line), how high above that it is, and whether it
    /// shows. Each falls from the crown with a sway from side to side in a loop of four to six seconds, out of step with
    /// the next by a hash, and is hidden for the last part of the loop, when it would lie on the grass. A function of the
    /// clock and the place: nothing is stored.
    /// </summary>
    public static (double Across, double South, double Height, bool Shown) PetalAt(int x, int y, int petal, double clock)
    {
        uint h = Hash.Bits(x * 3 + petal, y, 0x9E7A);
        double period = 4 + (h & 0xFF) / 128.0, phase = (h >> 8 & 0xFF) / 255.0;
        double t = clock / period + phase;
        int loop = (int)Math.Floor(t);
        t -= loop;
        uint l = Hash.Bits(x * 3 + petal, y + loop * 7919, 0x9E7B);
        double from = (int)(l % 25) - 12, south = (int)(l >> 5 & 15) - 4, top = 20 + (l >> 9 & 7);
        const double Falls = 0.85;
        if (t >= Falls) return (from, south, 0, false);
        double f = t / Falls;
        double across = from + (from >= 0 ? 4 : -4) * f + 2.5 * Math.Sin((f * 2.2 + phase) * Math.Tau);
        return (Math.Round(across), south, Math.Round(top * (1 - f)), true);
    }
}
