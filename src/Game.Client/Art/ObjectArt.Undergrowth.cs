// What lies flat on the ground or the water (ObjectArt.cs is the hub): the lily pads and the owner's lotus among them, and which kinds
// that lie flat stand all the same. What grows low, and what is left of it when it is cut, is in ObjectArt.Plants.cs (decision 0134).
//
// Everything is lit from the upper left and never mirrored: a kind that lies side by side has more designs instead.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ObjectArt
{
    // A flat picture: its origin so that it lies in the middle of its tile (FlatSpot).
    static Picture Flat(PixelCanvas colour) => new(colour, colour.Width / 2, colour.Height + (Look.TS - colour.Height) / 2);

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
    /// True for a picture of a kind that lies flat which stands all the same: the lotus among the lily pads (decision 0100), and every
    /// low plant (decision 0134: mushrooms, moss, roots, stubs), too big to lie inside its tile. It is walked over as before. Its tile is in the list of what stands (ChunkBaker), and nothing of it is
    /// painted with the ground (FlatPicture).
    /// </summary>
    public static bool Stands(ushort kind, int picture) => IsPlant(kind) || Tiles.IsHarvested(kind) || kind is Tiles.CutEmberheart or Tiles.CutMoonheart || (kind == Tiles.LilyPads && picture % LilyPadsDesigns == LotusDesign);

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

}
