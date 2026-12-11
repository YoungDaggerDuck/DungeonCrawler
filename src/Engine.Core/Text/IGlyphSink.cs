// What a line of text is laid out into (Font.Layout): told each glyph in turn as the pen reaches it. A struct
// that is one is handed over by reference, so that laying out a line makes nothing new for the collector: the
// interface writes its labels every frame (decision 0028). Renderer2D (Renderer2D.Text.cs) puts the glyphs on
// the GPU; Font.Paint puts them into a picture.

namespace Engine.Text;

public interface IGlyphSink
{
    /// <summary>One glyph of the line, the whole pixel the pen is on, and the quarter of a pixel past it.</summary>
    void Place(Glyph glyph, int x, int quarter);
}
