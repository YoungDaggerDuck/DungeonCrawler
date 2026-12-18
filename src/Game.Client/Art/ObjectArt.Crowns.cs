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

    // The lumps of the first two designs of the broad tree, back to front, in a picture of 76 by 80: the plan's seeds.
    static readonly Lump[][] BroadSeeds =
    [
        [new(38, 17, 12, 10), new(22, 23, 12, 10), new(54, 24, 12, 10), new(12, 35, 10, 9), new(37, 32, 13, 10), new(62, 36, 10, 9),
         new(24, 44, 12, 9), new(51, 45, 12, 9), new(12, 49, 8, 7), new(37, 51, 12, 8), new(63, 50, 8, 7)],
        [new(34, 16, 12, 10), new(51, 20, 11, 10), new(19, 24, 12, 10), new(62, 32, 10, 9), new(37, 31, 13, 10), new(11, 37, 9, 9),
         new(51, 43, 12, 9), new(25, 44, 12, 9), new(64, 48, 8, 7), new(13, 50, 8, 7), new(38, 52, 12, 8)],
    ];

    /// <summary>
    /// The lumps of a design of the broad tree, back to front. The first two are the proven ones; the rest are grown
    /// from them, so each is a whole crown with no gap in it: one of the two laid the other way round across (the light
    /// is worked out afresh, so nothing is mirrored), drawn a little taller or broader, and every lump moved and made a
    /// little larger or smaller by the design.
    /// </summary>
    public static Lump[] BroadLumps(int design)
    {
        design %= LeafTreeDesigns;
        Lump[] seed = BroadSeeds[design % BroadSeeds.Length];
        if (design < BroadSeeds.Length) return seed;
        int salt = 0xC0A0 + design * 31;
        bool turned = design < 2 * BroadSeeds.Length;
        // Across by 0.94 to 1.04 and down by 0.96 to 1.06 of the seed, about the crown's own middle.
        double across = 0.94 + Hash.Below(design, 1, salt, 6) * 0.02, down = 0.96 + Hash.Below(design, 2, salt, 6) * 0.02;
        double middleX = BroadWidth / 2.0, middleY = seed.Average(l => l.Y), foot = seed.Max(l => l.Y + l.Ry);
        var lumps = new Lump[seed.Length];
        for (int i = 0; i < seed.Length; i++)
        {
            uint h = Hash.Bits(i, design, salt);
            double x = turned ? 2 * middleX - seed[i].X : seed[i].X;
            lumps[i] = new Lump(middleX + (x - middleX) * across + (int)(h & 7) % 5 - 2, middleY + (seed[i].Y - middleY) * down + (int)(h >> 3 & 7) % 5 - 2,
                seed[i].Rx + (int)(h >> 6 & 3) % 3 - 1, seed[i].Ry + ((h >> 8 & 3) == 0 ? 1 : 0));
        }
        // Its underside where the seed's was, so the trunk shows as much.
        double shift = foot - lumps.Max(l => l.Y + l.Ry);
        // And no wider than four tiles and a little: a lump that would reach past is moved in.
        return [.. lumps.Select(l => l with { X = Math.Clamp(l.X, 3.5 + l.Rx, BroadWidth - 3.5 - l.Rx), Y = l.Y + shift })];
    }

    // The ways a lump's rosette is turned: by none, 15 and 30 degrees, as a cosine and a sine each.
    static readonly (double C, double S)[] Turns = [(1, 0), (0.9659258, 0.2588190), (0.8660254, 0.5)];

    /// <summary>
    /// Paints a crown of lumps into a picture, back to front, moved `sway` pixels across, in the tones of a ramp (0 the
    /// darkest; a crown uses up to seven). Every pixel is wholly there or not. Gives back, for tests and for the shade a
    /// crown throws, which pixels are crown and each one's tone: −1 where there is none.
    /// </summary>
    public static int[] PaintCrown(PixelCanvas into, ReadOnlySpan<Lump> lumps, int sway, Rgba[] ramp, int salt)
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
            double stands = -(0.55 * (lump.X - midX) / halfX + 0.83 * (lump.Y - midY) / halfY) * 0.15;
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
                    // Leaves: the crease between two is a tone down, away from the lump's middle; and here and there a
                    // cell of three pixels by three is a tone up (the palest a glint in the sun), so the mass reads as
                    // leaves and not as cloth.
                    int cell = Hash.Below((x - sway + 64 + ((y + 64) / 3 & 1) * 2) / 3, (y + 64) / 3, salt + 3 + m, 100);
                    if (across > 0.74 && r > 0.42 && t >= 2) t--;
                    else if (t >= 2 && cell < 14) t = Math.Min(6, t + 1);
                    else if (t >= 3 && cell > 86) t--;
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
        const int Inside = -2;
        for (int y = 0; y < height; y++)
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
    static double PaintTrunk(PixelCanvas into, int footX, int bottom, int top, int lean, int wide, int flare, Rgba[] bark, int salt)
    {
        double X(int y)
        {
            double t = (bottom - y) / (double)Math.Max(1, bottom - top);
            return footX + lean * t * t;
        }
        const int flared = 11;
        for (int y = bottom; y >= top; y--)
        {
            int up = bottom - y;
            double f = up >= flared ? 0 : (flared - up) / (double)flared;
            double half = wide / 2.0 + (flare - wide) / 2.0 * f * f, x = X(y);
            int x0 = (int)Math.Round(x - half), x1 = (int)Math.Round(x + half) - 1;
            for (int px = x0; px <= x1; px++)
            {
                double u = (px + 0.5 - x) / half;
                int t = px == x0 ? 1 : px == x1 ? 0 : u < -0.7 ? 2 : u < -0.2 ? 3 : u < 0.35 ? 2 : 1;
                // Furrows run up the bark: here a cell a tone down, there one of the lit strip a tone up.
                int furrow = Hash.Below(px, (y + 64) / 3, salt, 77);
                if (furrow < 11 && t > 0) t--;
                else if (t == 3 && furrow >= 70) t = 4;
                into.SetPixel(px, y, bark[t]);
            }
        }
        // Root fingers: two either side, stepping out and down from the flare, lit on the left.
        int reach = flare / 2;
        foreach ((int side, int from, int length) in new[] { (-1, 4, 7), (-1, 1, 5), (1, 4, 8), (1, 1, 5) })
        {
            for (int k = 0; k < length; k++)
            {
                int px = footX + side * (reach + k) - (side > 0 ? 1 : 0), py = Math.Min(bottom, bottom - from + (k + 1) / 2);
                into.SetPixel(px, py, bark[side < 0 ? (k == length - 1 ? 2 : 3) : (k == length - 1 ? 0 : 1)]);
                if (py < bottom && k < length - 1) into.SetPixel(px, py + 1, bark[side < 0 ? 1 : 0]);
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
            if (blade >= 6 || x < 0 || x >= into.Width) continue;
            into.SetPixel(x, bottom, m[4]);
            if (blade < 3 && bottom > 0) into.SetPixel(x, bottom - 1, m[5]);
        }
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
        PaintBough(colour, top - 3, under + 9, top - 19, under - 7, 5, Palette.Bark);
        PaintBough(colour, top + 3, under + 8, top + 18, under - 7, 5, Palette.Bark);
        PaintBough(colour, top + (design % 2 == 0 ? 1 : -1), under + 5, top + (design % 2 == 0 ? 6 : -7), under - 8, 4, Palette.Bark);
        PaintFootGrass(colour, foot - flare / 2 - 4, foot + flare / 2 + 4, bottom, salt + 7);
        PaintCrown(colour, lumps, frame - 1, Palette.Canopy, salt);
        return new Picture(colour, foot, BroadHeight + 2) { ShadowWidth = 62, ShadowHeight = 22, ShadowTone = Shade };
    }
}
