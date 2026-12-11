// Text of the interface, on either painter (engine guide §9: a label is text with a dark outline, so it reads
// over anything). On the screen it is drawn by the renderer; on a picture of the CPU, for tests and the art
// lab, the font paints it straight in. Either way the letters are pale and ringed in Ink a pixel of the
// interface wide: the one dark outline in the game, and only round letters. A line sits on whole pixels of the
// interface's art, its baseline given.

using Engine.Graphics;
using Engine.Text;
using Game.Art;

namespace Game.Ui;

public sealed class Lettering(Font font)
{
    public Font Font => font;

    /// <summary>How wide a line is, in window pixels, at the interface's scale.</summary>
    public double Measure(string text, int scale) => font.Measure(text, Layout.TextSize * scale);

    /// <summary>
    /// Writes a line with the left end of its baseline at (x, baseline), in window pixels, ringed in Ink.
    /// `fade` from 0 to 1 lets a line fade out.
    /// </summary>
    public void Write(IPainter painter, string text, double x, double baseline, int scale, Rgba colour, double fade = 1)
    {
        if (text.Length == 0 || fade <= 0) return;
        byte alpha = (byte)Math.Round(255 * Math.Clamp(fade, 0, 1) * colour.A / 255.0);
        double size = Layout.TextSize * scale;
        x = Math.Round(x / scale) * scale;
        baseline = Math.Round(baseline / scale) * scale;
        Rgba ring = Palette.Ink.WithAlpha(alpha), letters = colour.WithAlpha(alpha);
        switch (painter)
        {
            case Renderer2D renderer:
                renderer.StrokeText(font, text, x, baseline, size, ring, scale);
                renderer.FillText(font, text, x, baseline, size, letters);
                break;
            case PixelCanvas canvas:
                font.Paint(canvas, text, x, baseline, size, ring, scale);
                font.Paint(canvas, text, x, baseline, size, letters);
                break;
            default:
                throw new ArgumentException($"Text cannot be written on a {painter.GetType().Name}.", nameof(painter));
        }
    }

    /// <summary>A line broken between words into lines no wider than a width, in window pixels, at the interface's scale.</summary>
    public List<string> Wrap(string text, double width, int scale)
    {
        var lines = new List<string>();
        string line = "";
        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            string longer = line.Length == 0 ? word : line + " " + word;
            if (line.Length > 0 && Measure(longer, scale) > width)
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
