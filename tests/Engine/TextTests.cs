// Fonts and text: measuring, crisp glyphs, outlines, and the GPU drawing the same pixels as the CPU.

using Engine.Graphics;
using Engine.Testing;
using Engine.Text;

namespace Tests.Engine;

public static class TextTests
{
    static readonly Lazy<Font> tiny = new(() => Font.Load(Repo.PathOf("assets", "fonts", "Tiny5.ttf")));

    public static Font Tiny => tiny.Value;

    [Test]
    public static void EveryFontFileHasItsLicenceBesideIt()
    {
        string folder = Repo.PathOf("assets", "fonts");
        string[] fonts = [.. Directory.EnumerateFiles(folder).Where(f => f.EndsWith(".ttf", StringComparison.Ordinal) || f.EndsWith(".otf", StringComparison.Ordinal))];
        Check.That(fonts.Length > 0, "There is at least one font.");
        foreach (string font in fonts)
        {
            string licence = Path.Combine(folder, Path.GetFileNameWithoutExtension(font) + "-OFL.txt");
            Check.That(File.Exists(licence), $"{Path.GetFileName(font)} has its open licence beside it as {Path.GetFileName(licence)}.");
        }
        foreach (string file in Directory.EnumerateFiles(Repo.PathOf("assets"), "*", SearchOption.AllDirectories))
            Check.That(file.StartsWith(folder, StringComparison.Ordinal), $"The only asset files are fonts and their licences, but there is {Path.GetFileName(file)}.");
    }

    [Test]
    public static void TextHasAWidthAndTheWidthsAddUp()
    {
        double a = Tiny.Measure("Dig", 8), b = Tiny.Measure("Dig Dig", 8);
        Check.That(a > 4, "A word has a width.");
        Check.That(b > a * 2, "Two words and a space are wider than twice one word.");
        Check.Near(a * 2, Tiny.Measure("Dig", 16), 0.01, "At twice the size a word is twice as wide.");
        Check.Equal(0.0, Tiny.Measure("", 8), "No text has no width.");
        Check.That(Tiny.Ascent(8) > 3 && Tiny.Descent(8) >= 0 && Tiny.LineHeight(8) >= Tiny.Ascent(8), "The font knows its ascent, descent and line height.");
    }

    [Test]
    public static void APixelFontAtItsOwnSizeIsCrisp()
    {
        var picture = new PixelCanvas(40, 12);
        Tiny.Paint(picture, "Stone 12", 1, 9, 8, Rgba.White);
        int inked = 0;
        foreach (uint pixel in picture.Pixels)
        {
            Check.That(pixel == 0 || pixel == 0xFFFFFFFFu, "Every pixel of crisp text is wholly there or wholly not.");
            if (pixel != 0) inked++;
        }
        Check.That(inked > 40, "The text left ink.");
    }

    [Test]
    public static void AnOutlineSurroundsTheLetters()
    {
        var fill = new PixelCanvas(40, 14);
        Tiny.Paint(fill, "Torch", 3, 10, 8, Rgba.White);
        var stroke = new PixelCanvas(40, 14);
        Tiny.Paint(stroke, "Torch", 3, 10, 8, Rgba.White, outline: 1);

        int fillInk = 0, strokeInk = 0;
        for (int y = 0; y < fill.Height; y++)
        {
            for (int x = 0; x < fill.Width; x++)
            {
                bool f = fill.GetPacked(x, y) != 0, s = stroke.GetPacked(x, y) != 0;
                if (f) fillInk++;
                if (s) strokeInk++;
                Check.That(!f || s, "The outline covers every pixel of the letters.");
                if (f)
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            Check.That(stroke.GetPacked(x + dx, y + dy) != 0, "The outline covers every neighbour of a letter's pixel, corners included.");
            }
        }
        Check.That(strokeInk > fillInk * 2, "The outline is a good deal larger than the letters.");
    }

    [GpuTest]
    public static void TheGpuDrawsTheSameTextAsTheCpu(Renderer2D renderer)
    {
        var ground = new Rgba(50, 25, 75);
        var expected = new PixelCanvas(120, 40);
        expected.Fill(ground);
        Tiny.Paint(expected, "Stone x99 (5/7)", 4, 12, 8, new Rgba(25, 0, 25), outline: 1);
        Tiny.Paint(expected, "Stone x99 (5/7)", 4, 12, 8, new Rgba(250, 225, 150));
        Tiny.Paint(expected, "Torch", 4, 34, 16, new Rgba(250, 150, 50));

        using var canvas = new GpuCanvas(renderer, 120, 40);
        renderer.Begin(canvas);
        renderer.FillRect(0, 0, 120, 40, ground);
        renderer.StrokeText(Tiny, "Stone x99 (5/7)", 4, 12, 8, new Rgba(25, 0, 25));
        renderer.FillText(Tiny, "Stone x99 (5/7)", 4, 12, 8, new Rgba(250, 225, 150));
        renderer.Save();
        renderer.Scale(2, 2); // under a scale, glyphs are painted at the scaled size
        renderer.FillText(Tiny, "Torch", 2, 17, 8, new Rgba(250, 150, 50));
        renderer.Restore();
        renderer.End();

        PixelCanvas actual = canvas.Read();
        Repo.SaveShot("m2/text.png", Pixels.Enlarged(actual, 4));
        Pixels.Same(expected, actual, "Text drawn on the GPU has the same pixels as text painted on the CPU.");
    }

    [GpuTest]
    public static void AGlyphIsUploadedOnceHoweverOftenItIsDrawn(Renderer2D renderer)
    {
        using var canvas = new GpuCanvas(renderer, 64, 16);
        renderer.Begin(canvas);
        renderer.FillText(Tiny, "aaaa", 2, 10, 8, Rgba.White);
        renderer.End();
        renderer.Begin(canvas);
        double moved = renderer.FillText(Tiny, "aaaaaaaa", 2, 10, 8, Rgba.White);
        renderer.End();
        Check.Equal(0, renderer.Uploads, "A glyph drawn before is not uploaded again.");
        Check.Equal(1, renderer.Batches, "A line of text is one batch.");
        Check.Near(Tiny.Measure("aaaaaaaa", 8), moved, 0.001, "FillText gives back how far the pen moved.");
    }

    [GpuTest]
    public static void TheFontReviewSheet(Renderer2D renderer)
    {
        using var canvas = new GpuCanvas(renderer, 200, 96);
        var ink = Rgba.Hex("#1a1320");
        renderer.Begin(canvas);
        renderer.FillRect(0, 0, 200, 96, Rgba.Hex("#504a64"));
        renderer.FillRect(100, 0, 100, 96, Rgba.Hex("#c8945a"));
        string[] lines = ["The quick brown fox jumps over", "the lazy dog. 0123456789", "Dig! Stone x99  Torch 12  HP 73/100", "+5  -12  (crit)  [E] pick up?"];
        for (int i = 0; i < lines.Length; i++)
        {
            renderer.StrokeText(Tiny, lines[i], 4, 12 + i * 12, 8, ink);
            renderer.FillText(Tiny, lines[i], 4, 12 + i * 12, 8, Rgba.Hex("#f6eedc"));
        }
        renderer.StrokeText(Tiny, "Sandbox 16", 4, 72, 16, ink);
        renderer.FillText(Tiny, "Sandbox 16", 4, 72, 16, Rgba.Hex("#ffd27a"));
        renderer.FillText(Tiny, "no outline, size 8", 4, 88, 8, Rgba.Hex("#f6eedc"));
        renderer.End();
        // The review sheet for the font: at the game's size first, and enlarged second.
        PixelCanvas sheet = canvas.Read();
        Repo.SaveShot("m2/font-review.png", Pixels.Column(8, sheet, Pixels.Enlarged(sheet, 4)));
    }

    // The ring as it was worked out before decision 0252: each place looks at all of the square round it.
    static byte[] LookedForAllRound(byte[] ink, int w, int h, double reach)
    {
        int r = (int)Math.Ceiling(reach) + 1;
        byte[] wide = new byte[ink.Length];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int best = int.MaxValue;
                for (int v = Math.Max(0, y - r); v <= Math.Min(h - 1, y + r); v++)
                    for (int u = Math.Max(0, x - r); u <= Math.Min(w - 1, x + r); u++)
                        if (ink[v * w + u] >= 128) best = Math.Min(best, (u - x) * (u - x) + (v - y) * (v - y));
                wide[y * w + x] = best == 0 ? (byte)255 : best == int.MaxValue ? ink[y * w + x] : (byte)Math.Max(ink[y * w + x], (int)(global::Engine.Num.Clamp(reach + 1 - Math.Sqrt(best), 0, 1) * 255 + 0.5));
            }
        return wide;
    }

    [Test]
    public static void ALettersRingIsWhatItWasAndSoonMade()
    {
        var random = new global::Engine.Mulberry32(5);
        for (int turn = 0; turn < 60; turn++)
        {
            int w = random.Between(1, 60), h = random.Between(1, 60);
            double share = turn % 3 == 0 ? 0.004 : turn % 3 == 1 ? 0.05 : 0.5, reach = random.Between(0.5, 14.0);
            byte[] ink = [.. Enumerable.Range(0, w * h).Select(_ => random.Chance(share) ? (byte)random.Between(100, 255) : (byte)random.Between(0, 90))];
            Check.That(Widening.Of(ink, w, h, reach).AsSpan().SequenceEqual(LookedForAllRound(ink, w, h, reach)), $"A ring of {reach:F2} round {w} by {h} pixels is the same to the last bit.");
        }
        // A place's name as it comes up in a full-HD window: ten letters, eight times their size, with a ring as broad round them. It is written in the frame in which somebody walks over a border.
        var fresh = Font.Load(Repo.PathOf("assets", "fonts", "Tiny5.ttf"));
        long start = System.Diagnostics.Stopwatch.GetTimestamp();
        fresh.Paint(new PixelCanvas(700, 90), "Cinderways", 10, 70, 64, Rgba.White, 8);
        double took = System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        Console.WriteLine($"    a place's name, written for the first time: {took:F1} ms");
        Check.That(took < 60, $"A place's name is written for the first time in well under the tenth of a second it took ({took:F1} ms).");
    }
}
