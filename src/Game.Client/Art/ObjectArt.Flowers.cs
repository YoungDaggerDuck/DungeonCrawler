// The meadow's flowers, as the owner drew them (ObjectArt.cs is the hub; decisions 0078, 0086 and 0087): a clump of
// several blooms on leafy stems, all of one colour, lying flat with the ground inside its own tile; the stems a clump
// picked leaves; and blue spikes, which stand. A colour is a kind (Tiles.FlowerKinds), so a patch strewn of one kind is
// a patch of one colour, and the grass itself holds no flower: each clump is a thing the player can pick.
//
// A clump is laid by rule from its design number: places for its blooms, none touching another, each on a stem that
// leans in to the clump's foot. Everything is lit from the upper left and never mirrored; side by side, two clumps take
// different designs by the chessboard (PictureAt).

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    /// <summary>How many designs a clump of flowers has (and so its stems), and how many the blue spikes have.</summary>
    public const int FlowerDesigns = 6, BlueSpikesDesigns = 3;

    /// <summary>The petals of a kind of flowers, from shade to lit, and the colour of its heart.</summary>
    public static (Rgba[] Petals, Rgba Heart) PetalsOf(ushort kind) => kind switch
    {
        Tiles.Flowers or Tiles.FlowerStems => (Palette.Buttercup, Palette.Peach[1]),
        Tiles.WhiteFlowers or Tiles.WhiteStems => ([Palette.Daisy[0], Palette.Daisy[0], Palette.Daisy[1], Palette.Daisy[2]], Palette.Buttercup[2]),
        Tiles.PinkFlowers or Tiles.PinkStems => (Palette.Rose, Palette.Buttercup[3]),
        Tiles.VioletFlowers or Tiles.VioletStems => (Palette.Lilac, Palette.Buttercup[2]),
        Tiles.MagentaFlowers or Tiles.MagentaStems => (Palette.Magenta, Palette.Buttercup[3]),
        Tiles.PeachFlowers or Tiles.PeachStems => (Palette.Peach, Palette.Buttercup[3]),
        _ => (Palette.Spire, Palette.Spire[4]),
    };

    // Where a clump's blooms are, by its design: five to seven, the top-left corner of each and whether it is a big one
    // (four across) or a small one (three). No two touch. Found by a hash, tried until a place is clear.
    static List<(int X, int Y, bool Big)> BloomsOf(int design)
    {
        var blooms = new List<(int X, int Y, bool Big)>();
        int want = 5 + design % 3, salt = 0xF10 + design * 31;
        for (int n = 0; n < 200 && blooms.Count < want; n++)
        {
            uint h = Hash.Bits(n, design, salt);
            bool big = blooms.Count < 3 || (h >> 20 & 1) == 0;
            int size = big ? 4 : 3;
            int x = (int)(h % (uint)(Look.TS - size + 1)), y = (int)((h >> 8) % (uint)(11 - size + 1));
            bool clear = true;
            foreach ((int ox, int oy, bool obig) in blooms)
            {
                int osize = obig ? 4 : 3;
                if (x < ox + osize + 1 && ox < x + size + 1 && y < oy + osize + 1 && oy < y + size + 1) clear = false;
            }
            if (clear) blooms.Add((x, y, big));
        }
        blooms.Sort((a, b) => a.Y != b.Y ? a.Y.CompareTo(b.Y) : a.X.CompareTo(b.X));
        return blooms;
    }

    // The stems and leaves of a clump: from under each bloom down to the foot, leaning in to the middle, with a leaf or
    // two low down. With no blooms on them (cut), each ends a little under where its bloom was, its tip pale.
    static void PaintStems(PixelCanvas into, List<(int X, int Y, bool Big)> blooms, int design, bool cut)
    {
        Rgba[] c = Palette.Canopy;
        const int Foot = Look.TS - 1;
        for (int i = 0; i < blooms.Count; i++)
        {
            (int bx, int by, bool big) = blooms[i];
            int size = big ? 4 : 3;
            double x = bx + size / 2;
            int top = by + size - 1 + (cut ? 2 : 0), foot = Math.Min(Foot, by + size + 2 + (int)(Hash.Bits(i, design, 0x57E) % 3));
            if (top > foot) top = foot;
            for (int y = top; y <= foot; y++)
            {
                int px = (int)Math.Round(x);
                into.SetPixel(px, y, cut && y == top ? c[5] : c[y == foot ? 2 : 3]);
                // A leaf low on the stem, to the side away from the middle, lit if it is on the left.
                if (y == foot - 1 - i % 2)
                {
                    int side = px < Look.TS / 2 ? -1 : 1;
                    if (px + side is >= 0 and < Look.TS) into.SetPixel(px + side, y, c[side < 0 ? 5 : 4]);
                    if (px + 2 * side is >= 0 and < Look.TS && i % 2 == 0) into.SetPixel(px + 2 * side, y - 1, c[side < 0 ? 5 : 4]);
                }
                if ((y - top) % 3 == 2) x += x < Look.TS / 2 - 1 ? 1 : x > Look.TS / 2 ? -1 : 0;
            }
        }
    }

    /// <summary>
    /// A clump of flowers of one colour (decisions 0078 and 0087), one of FlowerDesigns: five to seven blooms, three or
    /// four pixels across, each lit on its upper left with a heart of another colour, on stems that lean in to the
    /// clump's foot. It lies flat; a hand picks it and its stems flower again (decision 0086).
    /// </summary>
    public static Picture Flowers(ushort kind, int design)
    {
        design %= FlowerDesigns;
        var colour = new PixelCanvas(Look.TS, Look.TS);
        List<(int X, int Y, bool Big)> blooms = BloomsOf(design);
        PaintStems(colour, blooms, design, cut: false);
        (Rgba[] p, Rgba heart) = PetalsOf(kind);
        foreach ((int x, int y, bool big) in blooms)
        {
            if (big)
            {
                // Four across with no corners: lit petals up and to the left, shaded ones down and to the right.
                colour.SetPixel(x + 1, y, p[3]); colour.SetPixel(x + 2, y, p[2]);
                colour.SetPixel(x, y + 1, p[3]); colour.SetPixel(x + 1, y + 1, p[2]); colour.SetPixel(x + 2, y + 1, heart); colour.SetPixel(x + 3, y + 1, p[1]);
                colour.SetPixel(x, y + 2, p[2]); colour.SetPixel(x + 1, y + 2, heart); colour.SetPixel(x + 2, y + 2, p[1]); colour.SetPixel(x + 3, y + 2, p[0]);
                colour.SetPixel(x + 1, y + 3, p[1]); colour.SetPixel(x + 2, y + 3, p[0]);
            }
            else
            {
                colour.SetPixel(x + 1, y, p[3]);
                colour.SetPixel(x, y + 1, p[3]); colour.SetPixel(x + 1, y + 1, heart); colour.SetPixel(x + 2, y + 1, p[1]);
                colour.SetPixel(x + 1, y + 2, p[0]);
            }
        }
        return Flat(colour);
    }

    /// <summary>
    /// What a clump of flowers picked leaves (decisions 0076 and 0087): its stems and leaves, cut under where the blooms
    /// were. One picture for every colour, by the design; the kind remembers the colour. It lies flat.
    /// </summary>
    public static Picture FlowerStems(int design)
    {
        design %= FlowerDesigns;
        var colour = new PixelCanvas(Look.TS, Look.TS);
        PaintStems(colour, BloomsOf(design), design, cut: true);
        return Flat(colour);
    }

    /// <summary>
    /// Blue spikes (decision 0078), one of BlueSpikesDesigns: two or three tall spikes of small florets on leafy stems,
    /// each tapering to a pale tip, lit on the left. They stand, and a figure walks through them.
    /// </summary>
    public static Picture BlueSpikes(int design)
    {
        design %= BlueSpikesDesigns;
        const int Width = 20, Height = 24;
        var colour = new PixelCanvas(Width, Height);
        Rgba[] s = Palette.Spire, c = Palette.Canopy;
        (int X, int High)[] spikes = design switch
        {
            0 => [(5, 15), (10, 21), (15, 13)],
            1 => [(7, 20), (13, 16)],
            _ => [(4, 12), (9, 17), (14, 20)],
        };
        // Leaves at the foot first, behind the spikes: short blades fanned from each stem.
        for (int i = 0; i < spikes.Length; i++)
            for (int side = -1; side <= 1; side += 2)
                for (int k = 0; k < 4; k++)
                {
                    int x = spikes[i].X + side * (1 + k), y = Height - 1 - k - (k > 1 ? 1 : 0);
                    if (x is >= 0 and < Width) colour.SetPixel(x, y, c[side < 0 ? 4 : 2]);
                    if (x is >= 0 and < Width && k < 3) colour.SetPixel(x, y - 1, c[side < 0 ? 3 : 2]);
                }
        for (int i = 0; i < spikes.Length; i++)
        {
            (int x, int high) = spikes[i];
            int top = Height - 1 - high, bloom = high * 2 / 3;
            for (int y = top; y < Height; y++)
            {
                int k = y - top;
                if (k >= bloom) { colour.SetPixel(x, y, c[y == Height - 1 ? 1 : 2]); continue; }
                // The spike: a pixel at its tip, three across by its third row, five at its broadest, drawn in at its
                // foot; florets two rows high, each row's lit left, a dark gap under every second row on the right.
                int half = k == 0 ? 0 : k < 3 ? 1 : k >= bloom - 1 ? 1 : 2;
                for (int j = -half; j <= half; j++)
                {
                    int tone = k == 0 ? 4 : j < 0 ? 3 : j == 0 ? 2 : 1;
                    if (k % 3 == 2 && j >= 0) tone = Math.Max(0, tone - 1);
                    if (k % 3 == 0 && j == -half && k > 0) tone = 4;
                    colour.SetPixel(x + j, y, s[tone]);
                }
            }
        }
        return new Picture(colour, Width / 2, Height) { ShadowWidth = 14, ShadowHeight = 5, ShadowTone = Shade };
    }

    /// <summary>What blue spikes picked leave (decision 0087): their stems and leaves, cut short. It lies flat.</summary>
    public static Picture SpikeStems() => Stubble(Palette.Canopy, 11, 0xC1B);
}
