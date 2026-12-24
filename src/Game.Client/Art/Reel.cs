// The frames of something that moves, as a script writes them (tools/mockups/export_grove.py): the first whole, and of every other only what is not as in the first. Made into pictures once.

using Engine.Graphics;

namespace Game.Art;

public sealed class Reel
{
    /// <summary>Each frame, and what of it shines; the pixel of them that sits on its place.</summary>
    public PixelCanvas[] Frames { get; }
    public PixelCanvas?[] Shine { get; }
    public int OriginX { get; }
    public int OriginY { get; }

    public int Count => Frames.Length;

    public Reel(Drawing[] drawings)
    {
        (OriginX, OriginY) = (drawings[0].OriginX, drawings[0].OriginY);
        (Frames, Shine) = (new PixelCanvas[drawings.Length], new PixelCanvas?[drawings.Length]);
        PixelCanvas first = drawings[0].Colour(), lit = drawings[0].Shining() ?? new PixelCanvas(first.Width, first.Height);
        for (int k = 0; k < drawings.Length; k++)
        {
            (PixelCanvas frame, PixelCanvas shine) = (first.Clone(), lit.Clone());
            if (k > 0) drawings[k].Over(frame, shine, OriginX, OriginY);
            Frames[k] = frame;
            Shine[k] = Any(shine) ? shine : null;
        }
    }

    static bool Any(PixelCanvas picture)
    {
        foreach (uint pixel in picture.Pixels)
            if (pixel != 0) return true;
        return false;
    }
}
