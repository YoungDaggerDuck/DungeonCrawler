// The meadow's undergrowth and what lies in its grass, as the owner drew it (ObjectArt.cs is the hub; decisions 0078 and
// 0086): (the fern is in ObjectArt.Plants.cs); lying flat with the ground inside their own tile, a clump of
// broad leaves, pebbles and mushrooms; and what each plant leaves when a hand or a pick takes it: stubble, a stub, a cut
// bush, spawn. The grass itself holds none of these: each is a thing on a tile of its own that the player can take away.
//
// Everything is lit from the upper left and never mirrored: a kind that lies side by side has more designs instead.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How many designs the leaf clump and the mushrooms have.</summary>
    public const int LeafClumpDesigns = 6, MushroomsDesigns = 6;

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
    /// Lily pads on the meadow's pool, as the owner chose them (decision 0089, after the mock-ups' first): designs 0 to 4
    /// a group of two or three small bright pads, each round with a nick cut in, lit on its upper left and dark along its
    /// foot, one of them budding yellow. They lie flat on the water and are never taken. Design 5 is the owner's licensed
    /// water lotus (decision 0100), which stands (Stands): Lotus.
    /// </summary>
    public static Picture LilyPads(int design)
    {
        design %= LilyPadsDesigns;
        if (design == LotusDesign) return Lotus();
        var colour = new PixelCanvas(Look.TS, Look.TS);
        // Each group: its pads' places, which bears the bud, and whether the pads are turned the other way.
        ((int X, int Y)[] Pads, int Bud, bool Turned) group = design switch
        {
            0 => ([(4, 4), (9, 7), (2, 10)], 0, false),
            1 => ([(5, 6), (10, 10)], 1, true),
            2 => ([(11, 4), (6, 7), (9, 11)], 2, true),
            3 => ([(5, 4), (8, 9)], 0, false),
            _ => ([(4, 9), (9, 5), (11, 11)], 1, false),
        };
        for (int i = 0; i < group.Pads.Length; i++)
            SmallPad(colour, group.Pads[i].X, group.Pads[i].Y, i == group.Bud, group.Turned ^ (i % 2 == 1));
        return Flat(colour);
    }

    /// <summary>The design of the lily pads that is the lotus.</summary>
    public const int LotusDesign = 5;

    /// <summary>
    /// The owner's water lotus (decision 0100; docs/art/licensed/04-lotus.png, pixel for pixel, written as code by
    /// tools/mockups/export_lotus.py into ObjectArt.Lotus.g.cs): a pink lotus open over its pads with two buds on stems, 31
    /// by 27, standing in the middle of its tile with its lowest pads a little past its foot. It casts no shadow.
    /// </summary>
    public static Picture Lotus()
    {
        PixelCanvas colour = Sprites.Sprite(LotusRows, LotusPal);
        return new Picture(colour, colour.Width / 2, colour.Height - 3);
    }

    /// <summary>
    /// True for a picture of a kind that lies flat which stands all the same (decision 0100): the lotus among the lily
    /// pads, too big to lie inside its tile. Its tile is in the list of what stands (ChunkBaker), and nothing of it is
    /// painted with the ground (FlatPicture).
    /// </summary>
    public static bool Stands(ushort kind, int picture) => kind == Tiles.LilyPads && picture % LilyPadsDesigns == LotusDesign;

    /// <summary>What of a kind that lies flat is painted with the ground: its picture, or nothing where it stands (Stands).</summary>
    public static Picture FlatPicture(ushort kind, int picture) => Stands(kind, picture) ? Flat(new PixelCanvas(Look.TS, Look.TS)) : Paint(kind, picture);

    // A small round pad, seven across and five down, a nick cut in its top; with a yellow bud on it, if asked.
    static void SmallPad(PixelCanvas canvas, int x0, int y0, bool bud, bool turned)
    {
        Rgba[] p = Palette.PondPad;
        for (int y = -2; y <= 2; y++)
            for (int x = -3; x <= 3; x++)
            {
                if (x * x * 55 + y * y * 100 > 550 || (x == (turned ? -1 : 1) && y == -2)) continue;
                Rgba c = x + y >= 2 || y == 2 ? (y == 2 || x == 3 ? p[0] : p[1]) : x + y <= -2 ? p[3] : p[2];
                Put(canvas, x0 + x, y0 + y, c);
            }
        if (!bud) return;
        Rgba[] b = Palette.PadBud;
        foreach ((int x, int y) in new[] { (0, -2), (-1, -1), (1, -1), (0, 0) }) Put(canvas, x0 + x, y0 + y, b[1]);
        Put(canvas, x0, y0 - 1, b[0]);
        Put(canvas, x0 - 1, y0 - 2, b[2]);
    }

    static void Put(PixelCanvas canvas, int x, int y, Rgba c)
    {
        if (x >= 0 && y >= 0 && x < canvas.Width && y < canvas.Height) canvas.SetPixel(x, y, c);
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
