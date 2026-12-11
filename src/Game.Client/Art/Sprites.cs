// The tools small pictures are made with (engine guide §6). A small picture is rows of letters and a palette:
// a letter is a pixel and '.' is empty. Pictures are drawn at true size, never shrunk.
//
//   Sprite(rows, palette)     makes the picture
//   AddOutline(picture, ink)  an icon's outline, in one colour
//   AddTintedOutline(picture) a figure's or a creature's outline: each empty pixel beside the drawing takes
//                             its darkest neighbour's colour, darkened towards indigo
//   Seam(picture, x, y)       darkens the pixel under the edge of a part laid over another

using Engine.Graphics;

namespace Game.Art;

public static class Sprites
{
    /// <summary>A picture from rows of letters. Rows may differ in length; the picture is as wide as the longest.</summary>
    public static PixelCanvas Sprite(string[] rows, Pal palette)
    {
        var picture = new PixelCanvas(Math.Max(1, rows.Max(r => r.Length)), Math.Max(1, rows.Length));
        Stamp(picture, rows, palette, 0, 0);
        return picture;
    }

    /// <summary>Sets the pixels of rows of letters into a picture, the first letter at (x, y). Empty letters leave what is there.</summary>
    public static void Stamp(PixelCanvas into, string[] rows, Pal palette, int x, int y)
    {
        for (int j = 0; j < rows.Length; j++)
        {
            string row = rows[j];
            for (int i = 0; i < row.Length; i++)
            {
                char letter = row[i];
                if (letter is '.' or ' ') continue;
                if (!palette.TryGetValue(letter, out Rgba colour))
                    throw new ArgumentException($"The letter '{letter}' in the row \"{row}\" has no colour in the palette.");
                into.SetPixel(x + i, y + j, colour);
            }
        }
    }

    /// <summary>Gives every empty pixel that touches the drawing (side to side or up and down) one colour.</summary>
    public static void AddOutline(PixelCanvas picture, Rgba ink)
    {
        PixelCanvas before = picture.Clone();
        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                if (before.GetPacked(x, y) != 0) continue;
                if (before.GetPacked(x - 1, y) != 0 || before.GetPacked(x + 1, y) != 0 ||
                    before.GetPacked(x, y - 1) != 0 || before.GetPacked(x, y + 1) != 0)
                    picture.SetPixel(x, y, ink);
            }
        }
    }

    /// <summary>
    /// A figure's outline: each empty pixel beside the drawing takes its darkest neighbour's colour
    /// times (0.34, 0.26, 0.36) plus (8, 5, 12).
    /// </summary>
    public static void AddTintedOutline(PixelCanvas picture)
    {
        PixelCanvas before = picture.Clone();
        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                if (before.GetPacked(x, y) != 0) continue;
                Rgba? darkest = null;
                Consider(x - 1, y);
                Consider(x + 1, y);
                Consider(x, y - 1);
                Consider(x, y + 1);
                if (darkest is { } d) picture.SetPixel(x, y, d.Scaled(87, 67, 92, 8, 5, 12));

                void Consider(int nx, int ny)
                {
                    if (before.GetPacked(nx, ny) == 0) return;
                    Rgba c = before.GetPixel(nx, ny);
                    if (darkest is not { } now || Brightness(c) < Brightness(now)) darkest = c;
                }
            }
        }
    }

    /// <summary>Darkens one pixel into a seam: times (0.45, 0.40, 0.50). For the pixels under the edge of a part laid over another.</summary>
    public static void Seam(PixelCanvas picture, int x, int y)
    {
        if (picture.GetPacked(x, y) == 0) return;
        picture.SetPixel(x, y, picture.GetPixel(x, y).Scaled(115, 102, 128));
    }

    /// <summary>The same picture facing the other way.</summary>
    public static PixelCanvas Mirrored(PixelCanvas picture)
    {
        var flipped = new PixelCanvas(picture.Width, picture.Height);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                flipped.SetPixel(picture.Width - 1 - x, y, picture.GetPixel(x, y));
        return flipped;
    }

    /// <summary>A white shape of everything in the picture that is more than half there: what a flash is drawn with.</summary>
    public static PixelCanvas Silhouette(PixelCanvas picture, Rgba colour)
    {
        var shape = new PixelCanvas(picture.Width, picture.Height);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                if (picture.GetPacked(x, y) >> 24 > 127) shape.SetPixel(x, y, colour);
        return shape;
    }

    /// <summary>How bright a colour looks, from 0 to about 255 000: for comparing two colours.</summary>
    public static int Brightness(Rgba c) => c.R * 299 + c.G * 587 + c.B * 114;
}
