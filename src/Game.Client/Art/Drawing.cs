// A picture written out as rows of letters by a script (tools/mockups/export_temple.py), with the colour each letter stands for and which of them
// shine: how a thing the owner chose from a mock-up comes into the game pixel for pixel. TempleDrawings.g.cs and SlabDesigns.g.cs hold them; ObjectArt.Temple.cs
// and StoneArt.cs make pictures of them.

using Engine.Graphics;

namespace Game.Art;

/// <summary>Rows of letters, '.' for nothing; its foot from its top-left corner; `Tones` a letter and six hexadecimal digits for each colour; `Glow` the letters that shine.</summary>
public sealed record Drawing(int OriginX, int OriginY, string[] Rows, string Tones, string Glow)
{
    public int Width => Rows[0].Length;
    public int Height => Rows.Length;

    /// <summary>All of it; or, with `rows`, its topmost so many.</summary>
    public PixelCanvas Colour(int rows = int.MaxValue) => Painted(rows, false)!;

    /// <summary>What of it shines; nothing if nothing does.</summary>
    public PixelCanvas? Shining(int rows = int.MaxValue) => Glow.Length == 0 ? null : Painted(rows, true);

    PixelCanvas? Painted(int rows, bool shining)
    {
        var tones = new Rgba[128];
        foreach (string tone in Tones.Split(' ')) tones[tone[0]] = Rgba.Hex("#" + tone[1..]);
        rows = Math.Min(rows, Height);
        var canvas = new PixelCanvas(Width, rows);
        bool any = false;
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < Width; x++)
            {
                char letter = Rows[y][x];
                if (letter == '.' || (shining && !Glow.Contains(letter))) continue;
                canvas.SetPixel(x, y, tones[letter]);
                any = true;
            }
        return any || !shining ? canvas : null;
    }
}
