// The meadow's trees, as the owner drew them (ObjectArt.cs is the hub; decision 0078; docs/art/style.md): a crown of
// a few big round lumps of leaf laid like shingles, a cauliflower's, each with a cap of light of its own towards the
// upper left and dark beneath, its outline gently scalloped, with dark pockets between the lumps; a stout trunk that
// flares into roots at the foot and forks into the crown; grass across its foot; a deep green shade on the grass. Two picture pixels of the owner's are one art pixel, so a broad tree is four tiles across.
//
// A tree's designs are grown by rule from a design number: the first two of the broad tree are written out (BroadSeeds,
// eleven lumps each), and every other is one of those laid the other way round, stretched, each lump moved and resized
// by the design, so variety is cheap and no crown has a gap in its middle.
//
// The light: every lump is a rounded mass lit from the upper left, in the ramp's tones 1 to 6 with an underside of 0. The edge of the whole crown is dark only where it faces down or right; where it faces up or left it
// keeps its lit tone, or a step more, a rim of light. That is what the owner's second picture and the study of light and
// foliage show, and it is never an outline (docs/art/style.md, rule 1). The ramps turn hue with the light: their dark
// steps are the bluer greens and their light ones the yellow, so leaves in shade are cool and dull.
//
// A crown sways as every tree's does (WorldRenderer.ObjectFrame): its lumps a pixel left, in the middle, a pixel right,
// over the same trunk. Trees are never mirrored, which would light them from the upper right.
//
// The blossom tree keeps the older painter (Crown, in ObjectArt.Trees.cs).

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>A lump of a crown: its middle and its half sizes across and down, in pixels of the picture.</summary>
    public readonly record struct Lump(double X, double Y, double Rx, double Ry);

    /// <summary>The shade a tree throws on the grass under its crown: a deep green, as the owner's is, where another thing's shadow is the ink's plum.</summary>
    public static readonly Rgba Shade = Rgba.Hex("#0f3a16");

    /// <summary>How many designs the broad tree in leaf has.</summary>
    public const int LeafTreeDesigns = 6;

    /// <summary>The broad tree's picture: so wide and high, its trunk's foot at the middle of the bottom.</summary>
    public const int BroadWidth = 76, BroadHeight = 80;

    // The crowns the broad tree's designs are grown from, back to front, in a picture of 76 by 80, as the owner's
    // three: a dome (their tree a), a wide crown (b) and a crown in tiers, narrow at its top (c).
    static readonly Lump[][] BroadSeeds =
    [
        [new(38, 17, 12, 10), new(22, 23, 12, 10), new(54, 24, 12, 10), new(12, 35, 10, 9), new(37, 32, 13, 10), new(62, 36, 10, 9),
         new(24, 44, 12, 9), new(51, 45, 12, 9), new(12, 49, 8, 7), new(37, 51, 12, 8), new(63, 50, 8, 7)],
        [new(34, 20, 12, 9), new(52, 23, 11, 9), new(18, 27, 12, 9), new(63, 33, 10, 8), new(37, 33, 13, 9), new(10, 38, 9, 8),
         new(52, 43, 12, 8), new(24, 44, 12, 8), new(65, 46, 8, 7), new(11, 49, 8, 6), new(38, 50, 12, 7)],
        [new(38, 13, 10, 9), new(28, 23, 10, 9), new(48, 24, 10, 9), new(18, 35, 10, 9), new(38, 34, 12, 9), new(58, 36, 10, 9),
         new(26, 46, 11, 8), new(50, 47, 11, 8), new(13, 48, 7, 6), new(38, 52, 11, 7), new(63, 49, 7, 6)],
    ];

    // A design of the broad tree: the crown it is grown from, whether that is laid the other way round across, how
    // much broader and deeper it is drawn, and how far its crown is lifted off the fork, so that no two designs are
    // one silhouette (review 1, S2).
    static readonly (int Seed, bool Turned, double Across, double Down, int Lift)[] BroadDesigns =
    [
        (0, false, 1.00, 0.86, 2), (1, false, 1.02, 0.92, 9), (2, false, 0.96, 1.04, 3),
        (1, true, 0.90, 1.10, 2), (2, true, 1.04, 0.90, 7), (0, true, 0.86, 1.06, 4),
    ];

    /// <summary>
    /// The lumps of a design of the broad tree, back to front. Each is grown from one of three whole crowns, so none has
    /// a gap in it: laid as it is or the other way round across (the light is worked out afresh, so nothing is
    /// mirrored), drawn broader or deeper, lifted more or less off the fork, and every lump moved and made a little
    /// larger or smaller by the design.
    /// </summary>
    public static Lump[] BroadLumps(int design)
    {
        design %= LeafTreeDesigns;
        (int from, bool turned, double across, double down, int lift) = BroadDesigns[design];
        Lump[] seed = BroadSeeds[from];
        int salt = 0xC0A0 + design * 31;
        double middleX = BroadWidth / 2.0, foot = seed.Max(l => l.Y + l.Ry);
        var lumps = new Lump[seed.Length];
        for (int i = 0; i < seed.Length; i++)
        {
            uint h = Hash.Bits(i, design, salt);
            double x = turned ? 2 * middleX - seed[i].X : seed[i].X;
            // Moved by up to a pixel either way, evenly; its radius across a pixel more or less.
            lumps[i] = new Lump(middleX + (x - middleX) * across + (int)(h % 3) - 1, foot + (seed[i].Y - foot) * down + (int)(h >> 4) % 3 - 1,
                seed[i].Rx * (across + 1) / 2 + (int)(h >> 8) % 3 - 1, seed[i].Ry * (down + 1) / 2);
        }
        // Its underside where the seed's was, less the design's lift, so the fork shows as much as the design says; its
        // top never off the picture.
        double shift = foot - lift - lumps.Max(l => l.Y + l.Ry), top = lumps.Min(l => l.Y - l.Ry * 1.1) + shift;
        if (top < 1) shift += 1 - top;
        // And no wider than four tiles and a little: a lump that would reach past is moved in.
        return [.. lumps.Select(l => l with { X = Math.Clamp(l.X, 2.5 + l.Rx, BroadWidth - 2.5 - l.Rx), Y = l.Y + shift })];
    }

    // The ways a lump's rosette is turned: by none, 15 and 30 degrees, as a cosine and a sine each.
    static readonly (double C, double S)[] Turns = [(1, 0), (0.9659258, 0.2588190), (0.8660254, 0.5)];

    /// <summary>
    /// Paints a crown of lumps into a picture, back to front, moved `sway` pixels across, in the tones of a ramp (0 the
    /// darkest; a crown uses up to seven). Every pixel is wholly there or not. Gives back, for tests and for the shade a
    /// crown throws, which pixels are crown and each one's tone: −1 where there is none.
    /// </summary>
    public static int[] PaintCrown(PixelCanvas into, ReadOnlySpan<Lump> lumps, int sway, Rgba[] ramp, int salt, bool whole = true)
    {
        int width = into.Width, height = into.Height;
        var owner = new int[width * height];
        var tone = new int[width * height];
        Array.Fill(owner, -1);
        // The crown's own middle and half sizes: a lump up and left in the crown stands in the light, one down and right
        // in the crown's own shade.
        double west = double.MaxValue, east = double.MinValue, north = double.MaxValue, south = double.MinValue;
        foreach (Lump l in lumps)
            (west, east, north, south) = (Math.Min(west, l.X - l.Rx), Math.Max(east, l.X + l.Rx), Math.Min(north, l.Y - l.Ry), Math.Max(south, l.Y + l.Ry));
        double midX = (west + east) / 2, midY = (north + south) / 2, halfX = Math.Max(1, (east - west) / 2), halfY = Math.Max(1, (south - north) / 2);
        for (int m = 0; m < lumps.Length; m++)
        {
            Lump lump = lumps[m];
            double cx = lump.X + sway;
            // The crown as a whole is lit from above and a little from the left: its top lumps a tone brighter, its
            // lowest a tone darker, as the owner's tiered tree glows at its top and sinks to blue-green below.
            double stands = -(0.35 * (lump.X - midX) / halfX + 0.94 * (lump.Y - midY) / halfY) * 0.24;
            // A lump is a rosette of eight leaves round a lit middle, turned one of three ways so that no two lumps
            // side by side point alike, each leaf its own length.
            (double turnC, double turnS) = Turns[Hash.Below(m, 0, salt, Turns.Length)];
            for (int y = (int)(lump.Y - lump.Ry * 1.3) - 2; y <= (int)(lump.Y + lump.Ry * 1.3) + 2; y++)
            {
                for (int x = (int)(cx - lump.Rx * 1.3) - 2; x <= (int)(cx + lump.Rx * 1.3) + 2; x++)
                {
                    if (x < 0 || y < 0 || x >= width || y >= height) continue;
                    double nx = (x + 0.5 - cx) / lump.Rx, ny = (y + 0.5 - lump.Y) / lump.Ry, r = Math.Sqrt(nx * nx + ny * ny);
                    // Which leaf of the rosette the pixel lies in, and how far across it: 0 along its middle, 1 at the
                    // crease between it and the next. Eight leaves, by the slopes of 22.5 and 67.5 degrees; no angle is taken.
                    double a = nx * turnC + ny * turnS, b = -nx * turnS + ny * turnC, wide = Math.Abs(a), tall = Math.Abs(b);
                    const double slope = 0.41421356;
                    int leaf;
                    double across;
                    if (tall < slope * wide) (leaf, across) = (a > 0 ? 0 : 4, tall / (slope * wide));
                    else if (wide < slope * tall) (leaf, across) = (b > 0 ? 2 : 6, wide / (slope * tall));
                    else (leaf, across) = (a > 0 ? (b > 0 ? 1 : 7) : b > 0 ? 3 : 5, Math.Abs(tall - wide) / ((tall + wide) * slope));
                    // The lump's edge: each leaf reaches its own length and ends in a round, so the lump's outline is gently
                    // scalloped, a cauliflower's and not a thistle's; the whole in clumps of two pixels by two, a little
                    // in or out, so no two leaves are cut alike.
                    double reach = 0.94 + Hash.Below(leaf, m, salt + 1, 5) * 0.03;
                    double edge = reach * (0.90 + 0.12 * (1 - across * across)) + (Hash.Below((x - sway + 64) >> 1, (y + 64) >> 1, salt + 2 + m, 3) - 1) * 0.03;
                    if (r > edge) continue;

                    // A rounded mass, lit from the upper left; where the lump stands in the crown moves it all.
                    double z = Math.Sqrt(1 - Math.Min(1, r * r));
                    // Each lump has a cap of light of its own on its upper left, the owner's cauliflower: the crown reads as
                    // lumps because every one goes from lime to deep green, not because the top of the tree is pale.
                    double lit = -(0.45 * nx + 0.80 * ny) * 0.80 + 0.5 * z + stands;
                    int t = lit > 0.90 ? 6 : lit > 0.72 ? 5 : lit > 0.64 ? 4 : lit > 0.30 ? 3 : lit > 0.06 ? 2 : 1;
                    // Leaves: the crease between two of the rosette's is a tone down, away from the lump's middle.
                    // And the mass is leaves, laid like scales four pixels by three, each row moved two across: a leaf's
                    // upper left is a tone up and its lower right a tone down, one leaf in four lit all over and one in
                    // six in shade. So a cap of light is several pale leaf shapes with a toothed edge, not one flat
                    // band, and a lump is never smooth (review 1, S9).
                    int ly = y + 64 + m * 5, row = ly / 3, lx = x - sway + 64 + m * 3 + (row & 1) * 2, u = lx & 3, v = ly % 3;
                    int leafy = Hash.Below(lx >> 2, row, salt + 3 + m, 12);
                    int turn = (v == 0 && u is 1 or 2) || (v == 1 && u == 0) ? 1 : (v == 1 && u == 3) || (v == 2 && u is 1 or 2) ? -1 : 0;
                    if (across > 0.74 && r > 0.42 && t >= 2) t--;
                    else if (t >= 2 && leafy < 3) t = Math.Min(6, t + (turn < 0 ? 0 : 1));
                    else if (t >= 3 && leafy < 5) t -= turn > 0 ? 0 : 1;
                    else if (t >= 2) t = Math.Clamp(t + turn, 2, 6);
                    // Its underside is in its own shade.
                    if (ny > 0.05 && r > edge - 0.16) t = 0;
                    else if (ny > 0.05 && r > edge - 0.32) t = Math.Min(t, 1);
                    owner[y * width + x] = m;
                    tone[y * width + x] = t;
                }
            }
        }

        // What is left open inside the crown, with crown on both sides of it across and over and under it, is the dark
        // inside of the tree, not a hole to see the grass through: a lump of its own behind all the others. Where a
        // bough is painted there already, the bough shows.
        // (A crown of lumps that stand apart, a birch's, is not whole: its trunk and the sky show between them. And a
        // ramp shorter than seven gives its last tone for the rest.)
        const int Inside = -2;
        for (int y = 0; whole && y < height; y++)
        {
            int first = -1, last = -1;
            for (int x = 0; x < width; x++)
                if (owner[y * width + x] >= 0) (first, last) = (first < 0 ? x : first, x);
            for (int x = first + 1; x < last; x++)
            {
                if (owner[y * width + x] != -1 || into.GetPacked(x, y) != 0) continue;
                bool over = false, under = false;
                for (int v = y - 1; v >= 0 && !over; v--) over = owner[v * width + x] >= 0;
                for (int v = y + 1; v < height && !under; v++) under = owner[v * width + x] >= 0 || into.GetPacked(x, v) != 0;
                if (over && under) owner[y * width + x] = Inside;
            }
        }
        for (int at = 0; at < owner.Length; at++)
            if (owner[at] == Inside) (owner[at], tone[at]) = (0, 0);

        // A lump shades the lump behind it for four rows under its lower edge: the dark gap between lumps.
        var shaded = (int[])tone.Clone();
        for (int y = 1; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int at = y * width + x, mine = owner[at];
                if (mine < 0) continue;
                // How many rows up the nearest lump in front of this one is, of four.
                for (int up = 1; up <= 4 && y - up >= 0; up++)
                {
                    int over = owner[at - up * width];
                    if (over == mine) continue;
                    if (over > mine) shaded[at] = Math.Min(tone[at], up <= 2 ? 0 : up == 3 ? 1 : 2);
                    break;
                }
            }
        }

        // The edge of the whole crown: dark where it faces down or right, away from the light; where it faces up or left
        // it keeps its own tone, and a step more unless it lies in deep shade: a rim of light, never an outline.
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int at = y * width + x;
                if (owner[at] < 0) { tone[at] = -1; continue; }
                bool below = y == height - 1 || owner[at + width] < 0, right = x == width - 1 || owner[at + 1] < 0;
                bool over = y == 0 || owner[at - width] < 0, left = x == 0 || owner[at - 1] < 0;
                int t = shaded[at];
                if (below || right) t = over || left ? 1 : 0;
                else if (over || left) t = tone[at] >= 2 ? tone[at] + 1 : tone[at];
                tone[at] = Math.Clamp(t, 0, ramp.Length - 1);
                into.SetPixel(x, y, ramp[tone[at]]);
            }
        }
        return tone;
    }

    /// <summary>
    /// Paints a trunk from the middle of its foot at (footX, bottom) up to a row (which a crown then covers), bending by
    /// `lean` pixels towards its top, so wide, flaring at the foot into root fingers, lit on its left third and
    /// furrowed, in the tones of a bark ramp. Gives back where its top is across.
    /// </summary>
    static double PaintTrunk(PixelCanvas into, int footX, int bottom, int top, int lean, int wide, int flare, Rgba[] bark, int salt, int flared = 11, int root = 8)
    {
        double X(int y)
        {
            double t = (bottom - y) / (double)Math.Max(1, bottom - top);
            return footX + lean * t * t;
        }
        for (int y = bottom; y >= top; y--)
        {
            int up = bottom - y;
            double f = up >= flared ? 0 : (flared - up) / (double)flared;
            double half = wide / 2.0 + (flare - wide) / 2.0 * f * f, x = X(y);
            int x0 = (int)Math.Round(x - half), x1 = (int)Math.Round(x + half) - 1;
            for (int px = x0; px <= x1; px++)
            {
                double u = (px + 0.5 - x) / half;
                int t = px == x0 && wide > 4 ? 1 : px == x1 ? 0 : u < -0.7 ? 2 : u < -0.2 ? 3 : u < 0.35 ? 2 : 1;
                // Furrows run up the bark: here a cell a tone down, there one of the lit strip a tone up.
                int furrow = Hash.Below(px, (y + 64) / 3, salt, 77);
                if (furrow < 11 && t > 0) t--;
                else if (t == 3 && furrow >= 70) t = 4;
                into.SetPixel(px, y, bark[t]);
            }
        }
        // Roots: a wedge either side, running out from the flare along the ground and tapering from three pixels high
        // to one, lit on the left; and a shorter one under each (review 1: lines a pixel thick read as a spider's legs).
        int reach = flare / 2;
        foreach ((int side, int length, int high) in new[] { (-1, root, root >= 6 ? 3 : 2), (1, root + 1, root >= 6 ? 3 : 2) })
        {
            for (int k = 0; k < length; k++)
            {
                int px = footX + side * (reach + k) - (side > 0 ? 1 : 0), rows = Math.Max(1, high - k * high / length);
                if (px < 0 || px >= into.Width) continue;
                for (int j = 0; j < rows; j++)
                    into.SetPixel(px, bottom - j, bark[j == rows - 1 ? (side < 0 ? 3 : 2) : side < 0 ? 2 : j == 0 ? 0 : 1]);
            }
        }
        return X(top);
    }

    // A bough from a place on the trunk to a place in the crown: a line so thick at its foot and one thinner at its end,
    // lit along its upper left.
    static void PaintBough(PixelCanvas into, double fromX, double fromY, double toX, double toY, int thick, Rgba[] bark)
    {
        int steps = (int)Math.Max(Math.Abs(toX - fromX), Math.Abs(toY - fromY));
        for (int s = 0; s <= steps; s++)
        {
            double t = s / (double)Math.Max(1, steps);
            int x = (int)Math.Round(fromX + (toX - fromX) * t), y = (int)Math.Round(fromY + (toY - fromY) * t), wide = t < 0.5 ? thick : thick - 1;
            for (int i = 0; i < wide; i++)
            {
                int px = x + i - wide / 2;
                if (px < 0 || px >= into.Width || y < 0 || y >= into.Height) continue;
                into.SetPixel(px, y, bark[i == 0 ? (toX < fromX ? 3 : 2) : i == wide - 1 ? 0 : 1]);
            }
        }
    }

    // Blades of grass across the foot of a thing, over the lowest rows of what is painted there: they seat it in the
    // meadow. From `left` to `right` across, on the row `bottom` and the one above.
    static void PaintFootGrass(PixelCanvas into, int left, int right, int bottom, int salt)
    {
        Rgba[] m = Palette.Meadow;
        for (int x = left; x <= right; x++)
        {
            int blade = Hash.Below(x, 0, salt, 10);
            // Few, and in the grass's lower tones: the foot of a tree is in its own shade, not behind a bright stripe.
            if (blade >= 3 || x < 0 || x >= into.Width) continue;
            into.SetPixel(x, bottom, m[2]);
            if (blade == 0 && bottom > 0) into.SetPixel(x, bottom - 1, m[3]);
        }
    }

    /// <summary>The designs of the meadow's other trees.</summary>
    public const int YoungTreeDesigns = 4, BirchDesigns = 4;

    /// <summary>A young tree's picture, and a birch's: so wide and high, the trunk's foot at the middle of the bottom.</summary>
    public const int YoungWidth = 38, YoungHeight = 50, BirchWidth = 46, BirchHeight = 86;

    // Lumps round a middle for a small crown: one on top, a row of two or three under it, one or two at the foot, each
    // moved and resized by the design. `wide` and `high` are the crown's half sizes.
    static Lump[] SmallLumps(int design, int salt, double cx, double cy, double wide, double high, double rx, bool bushy)
    {
        var lumps = new List<Lump>();
        (double X, double Y)[] places = bushy
            ? [(0, -0.8), (-0.6, -0.3), (0.6, -0.25), (-0.75, 0.35), (0, 0.1), (0.75, 0.4), (-0.3, 0.75), (0.35, 0.8)]
            : [(0.05, -0.75), (-0.55, -0.15), (0.55, -0.1), (0, 0.15), (-0.45, 0.6), (0.45, 0.65)];
        for (int i = 0; i < places.Length; i++)
        {
            uint h = Hash.Bits(i, design, salt);
            lumps.Add(new Lump(cx + places[i].X * (wide - rx) + (int)(h % 3) - 1, cy + places[i].Y * (high - rx * 0.8) + (int)(h >> 4) % 3 - 1, rx + (int)(h >> 8) % 2, rx * 0.82));
        }
        return [.. lumps];
    }

    /// <summary>
    /// A young tree (decision 0078), one of YoungTreeDesigns, in one of SwayFrames: the broad tree small, two tiles
    /// across, a crown of six lumps a step lighter than its elders' on a thin trunk; two of the designs bushier and
    /// darker, as the owner's second picture has them. It stands and stops feet.
    /// </summary>
    public static Picture YoungTree(int design, int frame)
    {
        design %= YoungTreeDesigns;
        var colour = new PixelCanvas(YoungWidth, YoungHeight);
        bool bushy = design >= 2;
        int salt = 0x7E0 + design * 41, foot = YoungWidth / 2, bottom = YoungHeight - 1;
        double wide = bushy ? 20 : 18 + design, high = bushy ? 16 : 15;
        int showing = bushy ? 10 : 13;
        Lump[] lumps = SmallLumps(design, salt, foot, bottom - showing - high + 1, wide, high, bushy ? 7 : 8, bushy);
        int under = (int)lumps.Max(l => l.Y + l.Ry) - 3;
        double top = PaintTrunk(colour, foot, bottom, under - 3, Hash.Below(design, 3, salt, 3) - 1, 4, 8, Palette.Bark, salt, flared: 5, root: 3);
        PaintBough(colour, top - 1, under + 4, top - 7, under - 3, 2, Palette.Bark);
        PaintBough(colour, top + 1, under + 3, top + 7, under - 3, 2, Palette.Bark);
        PaintFootGrass(colour, foot - 7, foot + 7, bottom, salt + 7);
        PaintCrown(colour, lumps, frame - 1, bushy ? Palette.Canopy : Palette.Canopy[1..], salt);
        return new Picture(colour, foot, YoungHeight + 2) { ShadowWidth = 28, ShadowHeight = 10, ShadowTone = Shade, Dappled = true };
    }

    /// <summary>
    /// A birch, or one turned gold (decision 0078), one of BirchDesigns, in one of SwayFrames: a tall white trunk with
    /// dark marks, forking near its top, and four or five lumps of leaf that stand apart with the trunk between them. The
    /// golden birch is the same shapes in another ramp, so that a stand that generation turns gold agrees. It stands
    /// and stops feet.
    /// </summary>
    public static Picture Birch(int design, int frame, bool golden)
    {
        design %= BirchDesigns;
        var colour = new PixelCanvas(BirchWidth, BirchHeight);
        int salt = 0xB1C + design * 37, foot = BirchWidth / 2, bottom = BirchHeight - 1;
        int lean = Hash.Below(design, 1, salt, 5) - 2;
        // The lumps: one on top over the trunk, then two or three to either side going down, the lowest well up the trunk.
        int tall = 5 + design % 2;
        var lumps = new Lump[tall];
        double topY = 12 + design % 3 * 2;
        // A narrow, upright crown of separate lumps that rise up the trunk, left and right by turns, with the white
        // trunk and its boughs seen between them (review 2, S9: one dense crown on a stick was a broad tree on a pole).
        (double X, double Y, double R)[] places = [(0, 0, 10), (-10, 12, 9), (10, 17, 9), (-10, 28, 9), (9, 34, 8), (-6, 43, 7)];
        for (int i = 0; i < tall; i++)
        {
            uint h = Hash.Bits(i, design, salt);
            double side = design >= 2 ? -places[i].X : places[i].X;
            lumps[i] = new Lump(foot + lean + side + (int)(h % 3) - 1, topY + places[i].Y + (int)(h >> 4) % 3 - 1, places[i].R + (int)(h >> 8) % 2, places[i].R * 0.92);
        }
        // Back to front: the lower lumps in front.
        Array.Sort(lumps, (a, b) => a.Y.CompareTo(b.Y));
        int crownTop = (int)topY + 2;
        double top = PaintTrunk(colour, foot, bottom, crownTop, lean, 5, 9, Palette.Birchbark, salt, flared: 6, root: 3);
        // Its marks: dark dashes two or three long, every three to five rows, on alternate sides.
        double X(int y)
        {
            double t = (bottom - y) / (double)Math.Max(1, bottom - crownTop);
            return foot + lean * t * t;
        }
        bool left = true;
        for (int y = bottom - 4; y > crownTop + 2; y -= 3 + Hash.Below(y, design, salt + 1, 3))
        {
            int x = (int)Math.Round(X(y)) + (left ? -3 : 0), length = 2 + Hash.Below(y, design, salt + 2, 2);
            for (int i = 0; i < length; i++) colour.SetPixel(x + i, y, Palette.Birchbark[0]);
            left = !left;
        }
        // White boughs from the trunk up and out into each side lump: seen where the lumps stand apart.
        foreach (Lump lump in lumps)
        {
            if (Math.Abs(lump.X - (foot + lean)) < 4) continue;
            PaintBough(colour, X((int)lump.Y + 9), lump.Y + 9, lump.X, lump.Y + 1, 2, Palette.Birchbark);
        }
        PaintFootGrass(colour, foot - 8, foot + 8, bottom, salt + 7);
        PaintCrown(colour, lumps, frame - 1, golden ? Palette.Gold : Palette.Canopy[1..], salt, whole: false);
        return new Picture(colour, foot, BirchHeight + 2) { ShadowWidth = 30, ShadowHeight = 11, ShadowTone = Shade, Dappled = true, Thins = (int)lumps.Max(l => l.Y + l.Ry) + 1 };
    }

    /// <summary>
    /// A meadow's broad tree in leaf, one of LeafTreeDesigns, in one of SwayFrames (decision 0078): four tiles across,
    /// a crown of eleven lumps over a trunk that flares and forks. It stands and stops feet.
    /// </summary>
    public static Picture LeafTree(int design, int frame)
    {
        design %= LeafTreeDesigns;
        var colour = new PixelCanvas(BroadWidth, BroadHeight);
        Lump[] lumps = BroadLumps(design);
        int salt = 0x1EAF + design * 53, foot = BroadWidth / 2, bottom = BroadHeight - 1;
        // The crown's underside, where the trunk goes in, and the lumps it forks towards on either side.
        int under = (int)lumps.Max(l => l.Y + l.Ry) - 5;
        int lean = Hash.Below(design, 5, salt, 7) - 3, flare = 24 + Hash.Below(design, 6, salt, 5);
        double top = PaintTrunk(colour, foot, bottom, under - 4, lean, 12, flare, Palette.Bark, salt);
        // It forks under the crown: a bough up and out to either side and one between, into the crown's lowest lumps.
        // The fork begins well under the crown, so the boughs are seen going up into it.
        PaintBough(colour, top - 3, under + 13, top - 20, under - 5, 5, Palette.Bark);
        PaintBough(colour, top + 3, under + 12, top + 19, under - 5, 5, Palette.Bark);
        PaintBough(colour, top + (design % 2 == 0 ? 1 : -1), under + 8, top + (design % 2 == 0 ? 6 : -7), under - 8, 4, Palette.Bark);
        PaintFootGrass(colour, foot - flare / 2 - 10, foot + flare / 2 + 10, bottom, salt + 7);
        PaintCrown(colour, lumps, frame - 1, Palette.Canopy, salt);
        return new Picture(colour, foot, BroadHeight + 2) { ShadowWidth = 62, ShadowHeight = 22, ShadowTone = Shade, Dappled = true, Thins = under + 5 };
    }
}
