// The meadow's undergrowth and what lies in its grass, as the owner drew it (ObjectArt.cs is the hub; decisions 0078 and
// 0086): a fern, which stands and is walked through; and, lying flat with the ground inside their own tile, a clump of
// broad leaves, pebbles and mushrooms; and what each plant leaves when a hand or a pick takes it: stubble, a stub, a cut
// bush, spawn. The grass itself holds none of these: each is a thing on a tile of its own that the player can take away.
//
// Everything is lit from the upper left and never mirrored: a kind that lies side by side has more designs instead.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How many designs the fern, the leaf clump, the pebbles and the mushrooms have.</summary>
    public const int FernDesigns = 3, LeafClumpDesigns = 6, PebblesDesigns = 6, MushroomsDesigns = 6;

    /// <summary>
    /// A fern (decision 0078), one of FernDesigns: five or seven fronds from one root, fanned from low on one side over
    /// the top to low on the other, each a whole toothed blade that droops and tapers to its tip, brighter than the grass,
    /// the side away from the light a tone down. A figure walks through it; a hand pulls it and it grows back (decision 0086).
    /// </summary>
    public static Picture Fern(int design)
    {
        design %= FernDesigns;
        const int Width = 24, Height = 26;
        var colour = new PixelCanvas(Width, Height);
        Rgba[] c = Palette.Canopy;
        int fronds = 5 + design % 2 * 2, salt = 0xFE2 + design * 13;
        (double X, double Y) root = (Width / 2.0, Height - 1);
        // From the outermost, which lie lowest and behind, to the upright ones in the middle, in front.
        var order = Enumerable.Range(0, fronds).OrderByDescending(i => Math.Abs(i - (fronds - 1) / 2.0)).ToArray();
        foreach (int i in order)
        {
            uint h = Hash.Bits(i, design, salt);
            double out_ = (i - (fronds - 1) / 2.0) / ((fronds - 1) / 2.0);   // −1 the leftmost frond, 1 the rightmost
            // No angle is taken (a square root is the same on every machine, a sine may not be): the frond leans by a
            // slope, most at the sides.
            double lean = out_ * 1.35 + ((int)(h % 7) - 3) * 0.05, long_ = Math.Sqrt(1 + lean * lean);
            double length = 21 - Math.Abs(out_) * 8 + (int)(h >> 4) % 3, droop = 0.10 + Math.Abs(out_) * 0.22;
            double dx = lean / long_, dy = -1 / long_;
            // A frond is a blade of leaflets, as broad across its own line as it is anywhere (so one that leans is no
            // thinner than one that stands): broadest in its lower half, toothed (every third step a pixel narrower),
            // tapering to its tip. Walked in half steps, so a leaning blade has no holes.
            int steps = (int)length * 2;
            for (int k2 = 0; k2 <= steps; k2++)
            {
                int k = k2 / 2;
                double t = k2 / (double)steps, along = k2 / 2.0;
                double x = root.X + dx * along, y = root.Y + dy * along + droop * length * t * t;
                bool broad = k % 3 != 2;
                int most = Math.Abs(out_) < 0.3 ? 3 : 2;
                int half = t < 0.08 ? 0 : t > 0.92 ? 0 : t > 0.75 ? 1 : broad ? most : most - 1;
                for (int j2 = -half * 2; j2 <= half * 2; j2++)
                {
                    double j = j2 / 2.0;
                    int px = (int)Math.Round(x - dy * j), py = (int)Math.Round(y + dx * j);
                    if (px < 0 || py < 0 || px >= Width || py >= Height) continue;
                    // Brighter than the grass it stands in, or it is lost in it: a whole blade in the canopy's
                    // lightest tones, its rib and the side away from the light a tone down, the row under each pair
                    // of leaflets a tone down again (toothed in outline, ribbed in tone), the foot in its own shade.
                    int tone = j2 < 0 ? 6 : 5;
                    if (!broad && j2 != 0) tone--;
                    if (j2 == half * 2 && half > 1) tone = 4;
                    if (t > 0.92) tone = 6;
                    if (out_ > 0.3 && tone > 4) tone--;
                    if (t < 0.18) tone = Math.Min(tone, 2);
                    colour.SetPixel(px, py, c[tone]);
                }
            }
        }
        return new Picture(colour, Width / 2, Height) { ShadowWidth = 16, ShadowHeight = 6, ShadowTone = Shade };
    }

    // A flat picture: its origin so that it lies in the middle of its tile (FlatSpot).
    static Picture Flat(PixelCanvas colour) => new(colour, colour.Width / 2, colour.Height + (Look.TS - colour.Height) / 2);

    /// <summary>
    /// A clump of broad leaves on the ground (decision 0078), one of LeafClumpDesigns: three or four round leaves from one
    /// middle, each lit along its upper edge. The even designs are dark and the odd ones light, so that side by side a
    /// dark clump lies by a light one (the chessboard). It lies flat; a hand clears it for good (decision 0086).
    /// </summary>
    public static Picture LeafClump(int design)
    {
        design %= LeafClumpDesigns;
        const int Size = 12;
        var colour = new PixelCanvas(Size, Size);
        Rgba[] c = Palette.Canopy;
        int low = design % 2 == 0 ? 1 : 3, salt = 0x1EA + design * 7, leaves = 3 + design / 2 % 2;
        for (int i = 0; i < leaves; i++)
        {
            uint h = Hash.Bits(i, design, salt);
            // Round the middle, a quarter turn apart and a little more by the design; no angle is needed for four places.
            (double X, double Y) = ((i + design) % 4) switch { 0 => (-2.6, -1.4), 1 => (2.4, -2.0), 2 => (2.8, 2.2), _ => (-2.2, 2.6) };
            double cx = Size / 2.0 + X + (int)(h % 3) - 1, cy = Size / 2.0 + Y, r = 2.4 + (h >> 4) % 2 * 0.6;
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    double nx = (x + 0.5 - cx) / r, ny = (y + 0.5 - cy) / (r * 0.85), d = nx * nx + ny * ny;
                    if (d > 1) continue;
                    int t = nx + ny > 0.7 ? low : ny < -0.45 || nx + ny < -0.8 ? low + 2 : low + 1;
                    colour.SetPixel(x, y, c[t]);
                }
        }
        return Flat(colour);
    }

    /// <summary>
    /// Pebbles (decision 0078), one of PebblesDesigns: two to four small stones of the field, each lit from the upper
    /// left. They lie flat; a hand takes them for a stone (decision 0086).
    /// </summary>
    public static Picture Pebbles(int design)
    {
        design %= PebblesDesigns;
        var colour = new PixelCanvas(14, 11);
        Rgba[] st = Palette.Fieldstone;
        // Rounded stones three to five pixels across, a group of two or three, each lit on its top and dark at its foot.
        (int X, int Y, int Wide)[] stones = design switch
        {
            0 => [(1, 2, 5), (7, 5, 4)],
            1 => [(2, 5, 4), (7, 2, 5), (10, 7, 3)],
            2 => [(1, 4, 4), (6, 6, 5)],
            3 => [(3, 1, 4), (8, 4, 4), (2, 6, 3)],
            4 => [(2, 3, 5), (8, 6, 4)],
            _ => [(1, 6, 4), (6, 2, 4), (10, 5, 3)],
        };
        foreach ((int x0, int y0, int w) in stones)
        {
            int high = w >= 5 ? 4 : 3;
            for (int y = 0; y < high; y++)
                for (int x = 0; x < w; x++)
                {
                    bool corner = (x == 0 || x == w - 1) && (y == 0 || y == high - 1);
                    if (corner) continue;
                    int t = y == high - 1 ? 1 : x == w - 1 ? 2 : y == 0 ? 5 : x == 0 || y == 1 && x < w / 2 ? 4 : 3;
                    colour.SetPixel(x0 + x, y0 + y, st[t]);
                }
        }
        return Flat(colour);
    }

    // A mushroom into a picture: a cap so wide, lit from the upper left, with a dark row under it, on a pale stem.
    static void PaintMushroom(PixelCanvas into, int cx, int bottom, int wide, int stem)
    {
        Rgba[] m = Palette.Mushroom;
        int high = Math.Max(2, wide * 3 / 5), top = bottom - stem - high + 1;
        for (int y = 0; y < high; y++)
        {
            // A dome: narrow at its top, full at its foot.
            int half = (int)Math.Round(wide / 2.0 * Math.Sqrt(1 - (high - 1 - y) * (high - 1 - y) / (double)(high * high)));
            for (int x = -half; x < Math.Max(1, half); x++)
            {
                int t = y == high - 1 ? 0 : x >= half - 1 ? 1 : y == 0 || x < -half / 3 ? 3 : 2;
                into.SetPixel(cx + x, top + y, m[t]);
            }
        }
        int thick = wide >= 8 ? 3 : wide >= 5 ? 2 : 1;
        for (int y = bottom - stem + 1; y <= bottom; y++)
            for (int x = 0; x < thick; x++) into.SetPixel(cx - thick / 2 + x, y, x == thick - 1 && thick > 1 ? Palette.Mushroom[3] : m[4]);
    }

    /// <summary>
    /// Mushrooms (decision 0078), one of MushroomsDesigns: one large, a large one with a small one (twice), three small,
    /// two middling (twice), tan caps on pale stems. They lie flat within their tile; a hand picks them, and they fruit
    /// again from their spawn (decision 0086).
    /// </summary>
    public static Picture Mushrooms(int design)
    {
        design %= MushroomsDesigns;
        var colour = new PixelCanvas(15, 12);
        (int X, int Wide, int Stem, int Up)[] caps = design switch
        {
            0 => [(7, 10, 5, 0)],
            1 => [(5, 9, 5, 0), (12, 5, 2, 0)],
            2 => [(9, 9, 4, 1), (3, 5, 2, 0)],
            3 => [(3, 5, 2, 2), (8, 5, 3, 0), (12, 4, 2, 1)],
            4 => [(4, 7, 3, 0), (11, 6, 3, 1)],
            _ => [(10, 7, 4, 0), (4, 6, 2, 1)],
        };
        foreach ((int x, int wide, int stem, int up) in caps) PaintMushroom(colour, x, 11 - up, wide, stem);
        return Flat(colour);
    }

    // What is left of blades or fronds cut near the ground: a few short stubs of a ramp's tones.
    static Picture Stubble(Rgba[] ramp, int wide, int salt)
    {
        var colour = new PixelCanvas(wide, 4);
        for (int x = 0; x < wide; x++)
        {
            int high = Hash.Below(x, 0, salt, 5);
            if (high >= 3 || (x & 1) == 1 && high == 0) continue;
            for (int k = 0; k <= high; k++) colour.SetPixel(x, 3 - k, ramp[k == high ? 4 : 2]);
        }
        return Flat(colour);
    }

    /// <summary>What tall grass pulled leaves (decision 0086): stubble, from which it grows back. It lies flat.</summary>
    public static Picture CutGrass() => Stubble(Palette.Meadow, 9, 0xC07);

    /// <summary>What a fern pulled leaves (decision 0086): the stubs of its fronds, from which it grows back. It lies flat.</summary>
    public static Picture CutFern() => Stubble(Palette.Canopy, 11, 0xC0F);

    /// <summary>How many designs amber caps have.</summary>
    public const int AmberCapsDesigns = 3;

    /// <summary>
    /// Amber caps (decision 0085), one of AmberCapsDesigns: two or three small mushrooms whose caps glow a warm orange,
    /// on pale stems. They lie flat within their tile and are a light: the caps are its glow, and a warm halo stands
    /// over them. With Look.AmberCaps off they are plain mushrooms.
    /// </summary>
    public static Picture AmberCaps(int design)
    {
        design %= AmberCapsDesigns;
        var colour = new PixelCanvas(15, 12);
        var glow = new PixelCanvas(15, 12);
        Rgba[] f = Palette.Flame, m = Palette.Mushroom;
        (int X, int Wide, int Stem, int Up)[] caps = design switch
        {
            0 => [(5, 7, 4, 0), (11, 5, 2, 1)],
            1 => [(9, 7, 3, 0), (4, 5, 3, 1), (13, 3, 1, 0)],
            _ => [(4, 5, 2, 0), (9, 7, 4, 0), (13, 4, 2, 2)],
        };
        foreach ((int x, int wide, int stem, int up) in caps)
        {
            int bottom = 11 - up, high = Math.Max(2, wide * 3 / 5), top = bottom - stem - high + 1;
            for (int y = 0; y < high; y++)
            {
                int half = (int)Math.Round(wide / 2.0 * Math.Sqrt(1 - (high - 1 - y) * (high - 1 - y) / (double)(high * high)));
                for (int dx = -half; dx < Math.Max(1, half); dx++)
                {
                    Rgba tone = y == high - 1 ? f[2] : dx >= half - 1 ? f[3] : y == 0 || dx < -half / 3 ? f[5] : f[4];
                    colour.SetPixel(x + dx, top + y, tone);
                    if (y < high - 1) glow.SetPixel(x + dx, top + y, tone);
                }
            }
            for (int y = bottom - stem + 1; y <= bottom; y++) colour.SetPixel(x, y, m[4]);
        }
        Picture flat = Flat(colour);
        return new Picture(colour, flat.OriginX, flat.OriginY, glow);
    }

    /// <summary>What amber caps picked leave (decision 0085): their spawn, from which they fruit again. It lies flat.</summary>
    public static Picture AmberSpawn() => MushroomSpawn();

    /// <summary>What reeds pulled leave (decision 0086): their stubble, from which they grow back. It lies flat.</summary>
    public static Picture CutReeds() => Stubble(Palette.Leaf, 9, 0xC13);

    /// <summary>What a fanleaf pulled leaves (decision 0086): the stubs of its stalks, from which it grows back. It lies flat.</summary>
    public static Picture CutFanleaf() => Stubble(Palette.Leaf, 11, 0xC17);

    /// <summary>How many designs the lily pads have.</summary>
    public const int LilyPadsDesigns = 6;

    /// <summary>
    /// Lily pads on the meadow's pool (decision 0081), one of LilyPadsDesigns: three or four round pads of several sizes in a
    /// loose group, the larger with a notch, lit on the upper left with a dark rim to the lower right; three designs carry
    /// a pink lily and one a peach bud. They lie flat on the water, give no light (the day lights this water), and are never taken.
    /// </summary>
    public static Picture LilyPads(int design)
    {
        design %= LilyPadsDesigns;
        var colour = new PixelCanvas(Look.TS, Look.TS);
        Rgba[] p = Palette.Pad;
        // Round pads of several sizes in a loose group, the larger first: each its middle and its radius in half pixels
        // (a pad is a little wider than it is high, seen from above and to the south).
        (int X, int Y, int R)[] pads = design switch
        {
            0 => [(5, 5, 7), (11, 10, 5), (12, 3, 3)],
            1 => [(10, 6, 7), (4, 11, 5), (3, 4, 3), (13, 13, 3)],
            2 => [(6, 9, 7), (12, 4, 5), (13, 12, 4)],
            3 => [(9, 5, 6), (5, 11, 6), (13, 11, 3)],
            4 => [(5, 6, 6), (11, 9, 7), (4, 13, 3), (12, 2, 3)],
            _ => [(10, 9, 7), (4, 5, 5), (4, 12, 4)],
        };
        for (int i = 0; i < pads.Length; i++)
        {
            (int cx, int cy, int r2) = pads[i];
            for (int y = 0; y < Look.TS; y++)
                for (int x = 0; x < Look.TS; x++)
                {
                    // In half pixels from the pad's middle, its height counted five for four.
                    int dx = 2 * (x - cx), dy = 2 * (y - cy) * 5 / 4, d = dx * dx + dy * dy;
                    if (d > r2 * r2) continue;
                    // The notch: a pixel or two cut from the rim towards the middle, to the lower right or the lower left.
                    int side = i % 2 == 0 ? dx : -dx;
                    if (r2 >= 5 && dy > 0 && side > 0 && Math.Abs(side - dy) <= 1 && d > r2) continue;
                    int tone = d * 2 > r2 * r2 && dx + dy > r2 / 2 ? 0 : dx + dy < -r2 / 2 ? 3 : dx + dy < r2 / 3 ? 2 : 1;
                    colour.SetPixel(x, y, p[tone]);
                }
        }
        if (design is 1 or 2 or 4)
        {
            // A pink lily on the first pad: a cup of petals, pale at its top, with a gold heart.
            (int cx, int cy, _) = pads[0];
            Rgba[] r = Palette.Rose;
            colour.SetPixel(cx - 1, cy - 3, r[3]); colour.SetPixel(cx, cy - 3, r[3]); colour.SetPixel(cx + 1, cy - 3, r[2]);
            colour.SetPixel(cx - 2, cy - 2, r[3]); colour.SetPixel(cx - 1, cy - 2, r[2]); colour.SetPixel(cx, cy - 2, Palette.Buttercup[2]); colour.SetPixel(cx + 1, cy - 2, r[2]); colour.SetPixel(cx + 2, cy - 2, r[1]);
            colour.SetPixel(cx - 2, cy - 1, r[2]); colour.SetPixel(cx - 1, cy - 1, r[2]); colour.SetPixel(cx, cy - 1, r[1]); colour.SetPixel(cx + 1, cy - 1, r[1]); colour.SetPixel(cx + 2, cy - 1, r[0]);
            colour.SetPixel(cx - 1, cy, r[1]); colour.SetPixel(cx, cy, r[0]); colour.SetPixel(cx + 1, cy, r[0]);
        }
        if (design == 3)
        {
            // A peach bud, closed, on the second pad.
            (int cx, int cy, _) = pads[1];
            Rgba[] b = Palette.Peach;
            colour.SetPixel(cx, cy - 3, b[3]); colour.SetPixel(cx - 1, cy - 2, b[3]); colour.SetPixel(cx, cy - 2, b[2]); colour.SetPixel(cx + 1, cy - 2, b[1]);
            colour.SetPixel(cx - 1, cy - 1, b[2]); colour.SetPixel(cx, cy - 1, b[1]); colour.SetPixel(cx + 1, cy - 1, b[0]);
        }
        return Flat(colour);
    }

    /// <summary>What mushrooms picked leave (decision 0086): their spawn, pale threads and a button or two. It lies flat.</summary>
    public static Picture MushroomSpawn()
    {
        var colour = new PixelCanvas(9, 5);
        Rgba[] m = Palette.Mushroom;
        foreach ((int x, int y, int t) in new[] { (1, 3, 4), (2, 3, 3), (4, 1, 4), (5, 2, 3), (7, 3, 4), (4, 4, 2), (6, 4, 2) }) colour.SetPixel(x, y, m[t]);
        return Flat(colour);
    }

    /// <summary>
    /// What a bush cut leaves (decision 0086): its cut stems, a few leaves still on them. It stops feet as the bush did,
    /// lets a shot over, and is a bush again in time.
    /// </summary>
    public static Picture CutBush()
    {
        const int Width = 18, Height = 10;
        var colour = new PixelCanvas(Width, Height);
        Rgba[] b = Palette.Bark, c = Palette.Canopy;
        for (int i = 0; i < 6; i++)
        {
            uint h = Hash.Bits(i, 0, 0xCB5);
            int x = 3 + i * 2 + (int)(h % 2), high = 3 + (int)(h >> 3) % 5, lean = i < 3 ? -1 : 1;
            for (int k = 0; k < high; k++)
            {
                int px = x + lean * (k / 3), py = Height - 1 - k;
                colour.SetPixel(px, py, b[k == high - 1 ? 4 : i < 3 ? 3 : 2]);
            }
            if ((h >> 6) % 2 == 0) colour.SetPixel(x + lean * (high / 3) - lean, Height - high, c[i < 3 ? 4 : 2]);
        }
        PaintFootGrass(colour, 1, Width - 2, Height - 1, 0xCB6);
        return new Picture(colour, Width / 2, Height + 1) { ShadowWidth = 14, ShadowHeight = 5, ShadowTone = Shade };
    }
}
