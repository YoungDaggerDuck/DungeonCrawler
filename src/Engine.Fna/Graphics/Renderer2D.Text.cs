// Text on the GPU. A line is drawn with FillText, or StrokeText for its outline; a label that must read over
// anything is a stroke in a dark colour with a fill on top. The glyphs come from Engine.Core's Font, each kept
// once for its size, quarter-pixel offset and outline width, on an atlas of their own that starts over when
// full. The hub is Renderer2D.cs.
//
// Upright text sits on whole pixels: its baseline is rounded, and each glyph is painted for the quarter-pixel
// its pen falls on. Under a scale, glyphs are painted at the scaled size, so text is never stretched. Writing a
// line makes nothing new: the font lays it out into a struct (OntoScreen).

using Engine.Text;

namespace Engine.Graphics;

public sealed partial class Renderer2D
{
    /// <summary>Draws a line of text with the left end of its baseline at (x, y). Gives back how far the pen moved.</summary>
    public double FillText(Font font, string text, double x, double y, double size, Rgba colour) =>
        Text(font, text, x, y, size, colour, 0);

    /// <summary>Draws everything within `width` pixels of a line of text: its outline, filled in.</summary>
    public double StrokeText(Font font, string text, double x, double y, double size, Rgba colour, double width = 1) =>
        Text(font, text, x, y, size, colour, width);

    double Text(Font font, string text, double x, double y, double size, Rgba colour, double outline)
    {
        Affine m = Target.State.M;
        double scale = m.ScaleFactor;
        if (scale == 0 || text.Length == 0) return 0;
        double ox = m.ApplyX(x, y), oy = m.ApplyY(x, y);
        uint packed = colour.Packed;
        bool upright = m.IsAxisAligned && m.A > 0 && m.D > 0;

        double end;
        if (upright)
        {
            // Placed straight onto the screen's pixels.
            Target.State.M = Affine.Identity;
            var onto = new OntoScreen(this, Num.RoundToInt(oy), packed);
            end = font.Layout(text, size * scale, outline * scale, ox, ref onto) - ox;
        }
        else
        {
            // Turned or mirrored: laid out along a line and put through the transform without its scale.
            Target.State.M = new Affine(m.A / scale, m.B / scale, m.C / scale, m.D / scale, ox, oy);
            var onto = new OntoScreen(this, 0, packed);
            end = font.Layout(text, size * scale, outline * scale, 0, ref onto);
        }
        Target.State.M = m;
        return end / scale;
    }

    // The glyphs of a line put into the batch from the glyphs' atlas, the baseline at `baseline`. A struct, so
    // that writing a line makes nothing new (Engine.Core's IGlyphSink).
    readonly struct OntoScreen(Renderer2D renderer, int baseline, uint packed) : IGlyphSink
    {
        public void Place(Glyph glyph, int x, int quarter)
        {
            if (glyph.Picture is { } picture)
                renderer.SubmitImage(renderer.Glyphs, picture, 0, 0, picture.Width, picture.Height,
                    x + glyph.Left, baseline + glyph.Top, picture.Width, picture.Height, packed);
        }
    }
}
