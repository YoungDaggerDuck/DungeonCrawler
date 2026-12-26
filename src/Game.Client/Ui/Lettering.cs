// Text of the interface, on either painter (engine guide §9: a label is text with a dark outline, so it reads
// over anything). On the screen it is drawn by the renderer; on a picture of the CPU, for tests and the art
// lab, the font paints it straight in. Either way the letters are pale and ringed in Ink a pixel of the
// interface wide: the one dark outline in the game, and only round letters. A line sits on whole pixels of the
// interface's art, its baseline given.
//
// A sentence too wide is broken between words into lines as even as they can be, so that no word is left
// alone on the last line when it need not be. The interface draws the same lines frame after frame, so what is
// broken and measured is kept, and made again only for new text: nothing is broken or measured twice a frame.

using Engine.Graphics;
using Engine.Text;
using Game.Art;

namespace Game.Ui;

public sealed class Lettering(Font font)
{
    public Font Font => font;

    /// <summary>How many broken sentences and measured lines are kept before all are forgotten at once.</summary>
    public const int Kept = 512;

    readonly Dictionary<(string Text, int Scale), double> measured = [];
    readonly Dictionary<(string Text, double Width, int Scale), (string Text, double Width)[]> wrapped = [];

    /// <summary>How wide a line is, in window pixels, at the interface's scale.</summary>
    public double Measure(string text, int scale)
    {
        if (measured.TryGetValue((text, scale), out double width)) return width;
        if (measured.Count >= Kept) measured.Clear();
        return measured[(text, scale)] = font.Measure(text, Layout.TextSize * scale);
    }

    /// <summary>
    /// Where the pen is before each character of a line and after the last, in window pixels from its start,
    /// at the interface's scale, into `pens`: the width of every beginning of the line, in one walk along it.
    /// </summary>
    public void Pens(string text, int scale, List<double> pens) => font.Pens(text, Layout.TextSize * scale, pens);

    /// <summary>
    /// Writes a line with the left end of its baseline at (x, baseline), in window pixels, ringed in Ink.
    /// `fade` from 0 to 1 lets a line fade out; what is written on paper has no ring.
    /// </summary>
    public void Write(IPainter painter, string text, double x, double baseline, int scale, Rgba colour, double fade = 1, bool ringed = true)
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
                if (ringed) renderer.StrokeText(font, text, x, baseline, size, ring, scale);
                renderer.FillText(font, text, x, baseline, size, letters);
                break;
            case PixelCanvas canvas:
                if (ringed) font.Paint(canvas, text, x, baseline, size, ring, scale);
                font.Paint(canvas, text, x, baseline, size, letters);
                break;
            default:
                throw new ArgumentException($"Text cannot be written on a {painter.GetType().Name}.", nameof(painter));
        }
    }

    /// <summary>
    /// A sentence broken between words into lines no wider than a width, in window pixels, at the interface's
    /// scale, each with how wide it is: as few lines as fit, and of those, the most even. A word wider than the
    /// width has a line of its own.
    /// </summary>
    public IReadOnlyList<(string Text, double Width)> Wrap(string text, double width, int scale)
    {
        if (wrapped.TryGetValue((text, width, scale), out var lines)) return lines;
        if (wrapped.Count >= Kept) wrapped.Clear();
        string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        List<string> greedy = Fill(words, width, scale);
        if (greedy.Count > 1)
        {
            // The narrowest width that needs no more lines than the widest does: found by halving, to a pixel.
            double low = 0, high = width;
            foreach (string word in words) low = Math.Max(low, Measure(word, scale));
            while (high - low > 1)
            {
                double middle = (low + high) / 2;
                if (Fill(words, middle, scale).Count <= greedy.Count) high = middle;
                else low = middle;
            }
            if (high < width) greedy = Fill(words, high, scale);
        }
        // A loop, not a lambda: a lambda that took the scale would be made each time this is asked, kept or not.
        var made = new (string Text, double Width)[greedy.Count];
        for (int i = 0; i < made.Length; i++) made[i] = (greedy[i], Measure(greedy[i], scale));
        return wrapped[(text, width, scale)] = made;
    }

    // Lines filled word by word, each as full as the width lets it be.
    List<string> Fill(string[] words, double width, int scale)
    {
        var lines = new List<string>();
        string line = "";
        foreach (string word in words)
        {
            string longer = line.Length == 0 ? word : line + " " + word;
            if (line.Length > 0 && font.Measure(longer, Layout.TextSize * scale) > width)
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
