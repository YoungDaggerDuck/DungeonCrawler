// A TrueType font, read through stb_truetype: metrics, advances and kerning, and glyphs as small pictures.
//
// A glyph is painted at four times its size and shrunk, which gives it a quarter-pixel of placement and an
// outline of any width: the outline is everything within that distance of the glyph, found from a distance
// field at the larger size. A font marked Crisp (the default, for pixel fonts) then makes each pixel wholly
// there or wholly not, like the art.
//
// Each glyph is kept once for its size, quarter-pixel offset and outline width. Renderer2D draws them on the
// GPU from an atlas of their own (Renderer2D.Text.cs); Paint here draws them into a picture. Both lay a line
// out through Layout into a struct (IGlyphSink), so that writing a line makes nothing new.

using Engine.Graphics;
using StbTrueTypeSharp;

namespace Engine.Text;

/// <summary>One glyph as a picture: white, its coverage as alpha. Left and Top place it from the pen on the baseline.</summary>
public sealed class Glyph(PixelCanvas? picture, int left, int top)
{
    /// <summary>Nothing for a glyph with no ink, such as a space.</summary>
    public PixelCanvas? Picture { get; } = picture;
    public int Left { get; } = left;
    public int Top { get; } = top;
}

public sealed unsafe class Font : IDisposable
{
    const int Over = 4; // glyphs are painted this many times too large, then shrunk

    readonly StbTrueType.stbtt_fontinfo info;
    readonly Dictionary<(int Glyph, int Size64, int Quarter, int Outline16), Glyph> glyphs = [];
    readonly Dictionary<int, int> glyphOf = [];
    readonly int ascent, descent, lineGap;
    readonly double unitsToEm;

    /// <summary>Each pixel of a glyph is wholly there or wholly not. Set for pixel fonts; clear it for smooth text.</summary>
    public bool Crisp { get; init; } = true;

    public Font(byte[] data)
    {
        info = StbTrueType.CreateFont(data, 0) ?? throw new InvalidDataException("This is not a font that can be read.");
        int a, d, g;
        StbTrueType.stbtt_GetFontVMetrics(info, &a, &d, &g);
        (ascent, descent, lineGap) = (a, d, g);
        unitsToEm = StbTrueType.stbtt_ScaleForMappingEmToPixels(info, 1f);
    }

    public static Font Load(string path) => new(File.ReadAllBytes(path));

    public void Dispose() => info.Dispose();

    /// <summary>From the baseline up to the top of the tallest letters, in pixels, for a size in pixels to the em.</summary>
    public double Ascent(double size) => ascent * unitsToEm * size;

    /// <summary>From the baseline down to the lowest tail, as a positive number of pixels.</summary>
    public double Descent(double size) => -descent * unitsToEm * size;

    /// <summary>From one baseline to the next.</summary>
    public double LineHeight(double size) => (ascent - descent + lineGap) * unitsToEm * size;

    int GlyphIndex(int codepoint)
    {
        if (!glyphOf.TryGetValue(codepoint, out int index))
            glyphOf[codepoint] = index = StbTrueType.stbtt_FindGlyphIndex(info, codepoint);
        return index;
    }

    double Advance(int glyph, double size)
    {
        int advance, bearing;
        StbTrueType.stbtt_GetGlyphHMetrics(info, glyph, &advance, &bearing);
        return advance * unitsToEm * size;
    }

    double Kerning(int left, int right, double size) =>
        StbTrueType.stbtt_GetGlyphKernAdvance(info, left, right) * unitsToEm * size;

    /// <summary>How wide a line of text is, in pixels.</summary>
    public double Measure(string text, double size)
    {
        double width = 0;
        Layout(text, size, (_, _, _) => { }, ref width);
        return width;
    }

    /// <summary>
    /// Where the pen is before each character of a line, and after its last, in pixels from where it began,
    /// into `pens` (one more than the line has characters): pens[i] is how wide text[..i] is, and text[a..b]
    /// drawn alone is pens[b] - pens[a] wide but for the kerning between text[a - 1] and text[a]. A running
    /// width, so that the parts of a long line are measured in one walk. The two halves of a character outside
    /// the basic plane share a pen.
    /// </summary>
    public void Pens(string text, double size, List<double> pens)
    {
        pens.Clear();
        double penX = 0;
        int previous = -1;
        for (int i = 0; i < text.Length;)
        {
            System.Text.Rune.DecodeFromUtf16(text.AsSpan(i), out System.Text.Rune rune, out int used);
            int glyph = GlyphIndex(rune.Value);
            for (int k = 0; k < Math.Max(1, used); k++) pens.Add(penX);
            if (previous >= 0) penX += Kerning(previous, glyph, size);
            penX += Advance(glyph, size);
            previous = glyph;
            i += Math.Max(1, used);
        }
        pens.Add(penX);
    }

    /// <summary>
    /// Walks a line of text from a pen position, telling the sink each glyph, the whole pixel the pen is on
    /// and its quarter-pixel offset; a glyph with no ink has no picture. Gives back where the pen ends. Makes
    /// nothing new once the line's glyphs are made.
    /// </summary>
    public double Layout<TSink>(string text, double size, double outline, double penX, ref TSink sink) where TSink : struct, IGlyphSink
    {
        int previous = -1;
        foreach (System.Text.Rune rune in text.EnumerateRunes())
        {
            int glyph = GlyphIndex(rune.Value);
            if (previous >= 0) penX += Kerning(previous, glyph, size);
            double whole = Math.Floor(penX);
            int quarter = Math.Min(Over - 1, (int)((penX - whole) * Over));
            sink.Place(GetGlyph(glyph, size, quarter, outline), (int)whole, quarter);
            penX += Advance(glyph, size);
            previous = glyph;
        }
        return penX;
    }

    void Layout(string text, double size, Action<int, int, int> each, ref double penX)
    {
        int previous = -1;
        foreach (System.Text.Rune rune in text.EnumerateRunes())
        {
            int glyph = GlyphIndex(rune.Value);
            if (previous >= 0) penX += Kerning(previous, glyph, size);
            double whole = Math.Floor(penX);
            int quarter = Math.Min(Over - 1, (int)((penX - whole) * Over));
            each(glyph, (int)whole, quarter);
            penX += Advance(glyph, size);
            previous = glyph;
        }
    }

    /// <summary>The picture of one glyph, by its index in the font. Kept once made.</summary>
    Glyph GetGlyph(int glyph, double size, int quarter, double outline)
    {
        var key = (glyph, (int)Math.Round(size * 64), quarter, (int)Math.Round(outline * 16));
        if (!glyphs.TryGetValue(key, out Glyph? made)) glyphs[key] = made = MakeGlyph(glyph, size, quarter, outline);
        return made;
    }

    Glyph MakeGlyph(int glyph, double size, int quarter, double outline)
    {
        float scale = (float)(unitsToEm * size * Over);
        int x0, y0, x1, y1;
        StbTrueType.stbtt_GetGlyphBitmapBoxSubpixel(info, glyph, scale, scale, quarter, 0, &x0, &y0, &x1, &y1);
        if (x1 <= x0 || y1 <= y0) return new Glyph(null, 0, 0);

        // A box round the ink, with room for the outline, on whole pixels of the final size.
        int reach = (int)Math.Ceiling(outline * Over) + 1;
        int bx0 = Num.FloorDiv(x0 - reach, Over) * Over, by0 = Num.FloorDiv(y0 - reach, Over) * Over;
        int bx1 = -Num.FloorDiv(-(x1 + reach), Over) * Over, by1 = -Num.FloorDiv(-(y1 + reach), Over) * Over;
        int bw = bx1 - bx0, bh = by1 - by0;

        byte[] big = new byte[bw * bh];
        fixed (byte* p = big)
            StbTrueType.stbtt_MakeGlyphBitmapSubpixel(info, p + (y0 - by0) * bw + (x0 - bx0), x1 - x0, y1 - y0, bw, scale, scale, quarter, 0, glyph);

        if (outline > 0) big = Widen(big, bw, bh, outline * Over);

        int w = bw / Over, h = bh / Over;
        var picture = new PixelCanvas(w, h);
        Span<uint> pixels = picture.Edit();
        bool any = false;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int sum = 0;
                for (int j = 0; j < Over; j++)
                    for (int i = 0; i < Over; i++)
                        sum += big[(y * Over + j) * bw + x * Over + i];
                uint a = (uint)((sum + Over * Over / 2) / (Over * Over));
                if (Crisp) a = a >= 128 ? 255u : 0u;
                if (a != 0) any = true;
                pixels[y * w + x] = a | (a << 8) | (a << 16) | (a << 24);
            }
        }
        return any ? new Glyph(picture, bx0 / Over, by0 / Over) : new Glyph(null, 0, 0);
    }

    // Everything within `reach` of the ink, from the distance to the nearest inked pixel.
    static byte[] Widen(byte[] ink, int w, int h, double reach)
    {
        int r = (int)Math.Ceiling(reach) + 1;
        byte[] wide = new byte[ink.Length];
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (ink[y * w + x] >= 128)
                {
                    wide[y * w + x] = 255;
                    continue;
                }
                int best = int.MaxValue;
                int ya = Math.Max(0, y - r), yb = Math.Min(h - 1, y + r), xa = Math.Max(0, x - r), xb = Math.Min(w - 1, x + r);
                for (int v = ya; v <= yb; v++)
                {
                    int dy = v - y;
                    for (int u = xa; u <= xb; u++)
                    {
                        if (ink[v * w + u] < 128) continue;
                        int dx = u - x, d2 = dx * dx + dy * dy;
                        if (d2 < best) best = d2;
                    }
                }
                if (best == int.MaxValue)
                {
                    wide[y * w + x] = ink[y * w + x];
                    continue;
                }
                double cover = Num.Clamp(reach + 1 - Math.Sqrt(best), 0, 1);
                wide[y * w + x] = (byte)Math.Max(ink[y * w + x], (int)(cover * 255 + 0.5));
            }
        }
        return wide;
    }

    /// <summary>
    /// Draws a line of text into a picture. (x, y) is the left end of the baseline, in the picture's own
    /// pixels; the baseline sits on a whole pixel. With an outline, everything within that many pixels of
    /// the letters is drawn instead of the letters themselves.
    /// </summary>
    public double Paint(PixelCanvas target, string text, double x, double y, double size, Rgba colour, double outline = 0)
    {
        var into = new IntoPicture(target, Num.RoundToInt(y), colour.Packed);
        return Layout(text, size, outline, x, ref into);
    }

    // The glyphs of a line painted into a picture, over what is there, at the colour given (Paint).
    readonly struct IntoPicture(PixelCanvas target, int baseline, uint packed) : IGlyphSink
    {
        public void Place(Glyph glyph, int x, int quarter)
        {
            if (glyph.Picture is not { } picture) return;
            int tw = target.Width, th = target.Height;
            ReadOnlySpan<uint> source = picture.Pixels;
            Span<uint> into = target.Edit();
            for (int j = 0; j < picture.Height; j++)
            {
                int ty = baseline + glyph.Top + j;
                if ((uint)ty >= (uint)th) continue;
                for (int i = 0; i < picture.Width; i++)
                {
                    int tx = x + glyph.Left + i;
                    if ((uint)tx >= (uint)tw) continue;
                    uint cover = source[j * picture.Width + i] >> 24;
                    if (cover == 0) continue;
                    ref uint d = ref into[ty * tw + tx];
                    d = Blending.Blend(BlendMode.SourceOver, Blending.Scale(packed, cover), d);
                }
            }
        }
    }
}
