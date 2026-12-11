// Draws the notices (Notices.cs) where their layout says (NoticeLayout.cs): each a few lines of text with a
// dark outline, so it reads over anything (engine guide §9), centred, the newest first. A notice fades out in
// its last second. Lines are broken between words to fit the layout's width.

using Engine.Graphics;
using Engine.Text;
using Game.Art;

namespace Game.Ui;

public sealed class NoticeView(Font font)
{
    public void Draw(Renderer2D renderer, NoticeLayout layout, Notices notices)
    {
        int s = layout.Scale, i = 0;
        double size = NoticeLayout.TextSize * s, y = layout.Area.Y + NoticeLayout.Line * s;
        foreach (string text in notices.Showing)
        {
            byte alpha = (byte)Math.Round(255 * notices.Fade(i++));
            foreach (string line in Lines(text, size, layout.Area.W))
            {
                double x = layout.Area.X + (layout.Area.W - font.Measure(line, size)) / 2;
                x = Math.Round(x / s) * s;
                renderer.StrokeText(font, line, x, y, size, Palette.Ink.WithAlpha(alpha), s);
                renderer.FillText(font, line, x, y, size, Palette.Bone[3].WithAlpha(alpha));
                y += NoticeLayout.Line * s;
            }
            y += NoticeLayout.Between * s;
        }
    }

    /// <summary>A notice broken between words into lines no wider than a width, at a size.</summary>
    public List<string> Lines(string text, double size, double width)
    {
        var lines = new List<string>();
        string line = "";
        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string longer = line.Length == 0 ? word : line + " " + word;
            if (line.Length > 0 && font.Measure(longer, size) > width)
            {
                lines.Add(line);
                line = word;
            }
            else line = longer;
        }
        if (line.Length > 0) lines.Add(line);
        return lines;
    }
}
