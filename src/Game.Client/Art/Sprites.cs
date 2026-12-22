// The tools small pictures are made with (engine guide §6). A small picture is rows of letters and a palette:
// a letter is a pixel and '.' is empty. Pictures are drawn at true size, never shrunk.
//
//   Sprite(rows, palette)     makes the picture
//   Seam(picture, x, y)       darkens the pixel under the edge of a part laid over another
//
// There is no tool for outlines, because nothing has one (docs/art/style.md): a thing ends in a darker
// shade of its own colour, which is drawn as part of it.

using Engine.Graphics;

namespace Game.Art;

public static class Sprites
{
    /// <summary>A picture from rows of letters. Rows may differ in length; the picture is as wide as the longest.</summary>
    public static PixelCanvas Sprite(string[] rows, IReadOnlyDictionary<char, Rgba> palette)
    {
        var picture = new PixelCanvas(Math.Max(1, rows.Max(r => r.Length)), Math.Max(1, rows.Length));
        Stamp(picture, rows, palette, 0, 0);
        return picture;
    }

    /// <summary>Sets the pixels of rows of letters into a picture, the first letter at (x, y). Empty letters leave what is there.</summary>
    public static void Stamp(PixelCanvas into, string[] rows, IReadOnlyDictionary<char, Rgba> palette, int x, int y)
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

    /// <summary>The picture with every pixel of it drawn a share of the way to a colour; none of it is any less there.</summary>
    public static PixelCanvas Tinted(PixelCanvas picture, Rgba to, double share)
    {
        byte Mix(byte a, byte b) => (byte)Math.Round(a * (1 - share) + b * share);
        var tinted = new PixelCanvas(picture.Width, picture.Height);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                Rgba c = picture.GetPixel(x, y);
                if (c.A != 0) tinted.SetPixel(x, y, new Rgba(Mix(c.R, to.R), Mix(c.G, to.G), Mix(c.B, to.B), c.A));
            }
        return tinted;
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
