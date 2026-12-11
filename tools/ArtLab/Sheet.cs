// A sheet of pictures to look at: each enlarged by a whole number, under its name, flowed into rows. The lab
// makes one for each group, ours beside the references.

using Engine.Graphics;
using Engine.Text;

namespace ArtLab;

public sealed class Sheet(int width, Rgba background)
{
    const int Gap = 10, TextSize = 16;

    static readonly Lazy<Font> font = new(() => Font.Load(Subjects.PathOf("assets", "fonts", "Tiny5.ttf")));

    readonly List<(string Text, PixelCanvas? Picture, int Scale, bool Heading)> items = [];

    /// <summary>A heading across the sheet. What follows starts a new row.</summary>
    public void Heading(string text) => items.Add((text, null, 1, true));

    /// <summary>A picture under its name, enlarged.</summary>
    public void Add(string name, PixelCanvas picture, int scale) => items.Add((name, picture, scale, false));

    public PixelCanvas Paint()
    {
        // Laid out twice: once to find the height, once to paint.
        int height = Lay(null);
        var sheet = new PixelCanvas(width, height);
        sheet.Fill(background);
        Lay(sheet);
        return sheet;
    }

    int Lay(PixelCanvas? sheet)
    {
        int x = Gap, y = Gap, rowHeight = 0;
        foreach (var (text, picture, scale, heading) in items)
        {
            if (heading)
            {
                if (x > Gap) (x, y, rowHeight) = (Gap, y + rowHeight + Gap, 0);
                if (sheet != null) font.Value.Paint(sheet, text, Gap, y + TextSize, TextSize, new Rgba(255, 236, 170));
                y += TextSize + Gap;
                continue;
            }
            int w = picture!.Width * scale, h = picture.Height * scale;
            int labelWidth = (int)Math.Ceiling(font.Value.Measure(text, TextSize / 2));
            int cell = Math.Max(w, labelWidth);
            if (x > Gap && x + cell + Gap > width) (x, y, rowHeight) = (Gap, y + rowHeight + Gap, 0);
            if (sheet != null)
            {
                font.Value.Paint(sheet, text, x, y + TextSize / 2, TextSize / 2, new Rgba(220, 220, 235));
                sheet.Blend = BlendMode.SourceOver;
                sheet.DrawImage(picture, x, y + TextSize / 2 + 4, w, h);
            }
            x += cell + Gap;
            rowHeight = Math.Max(rowHeight, h + TextSize / 2 + 4);
        }
        return y + rowHeight + Gap;
    }
}
