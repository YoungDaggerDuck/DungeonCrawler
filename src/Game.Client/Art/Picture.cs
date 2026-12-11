// A picture of something that stands, with what the renderer needs to place it: which of its pixels sits on
// the thing's place on the ground (the middle of its feet), and, if it has one, the picture of its lit
// pixels, which is drawn after the light so that the dark never dims it (engine guide §5.10).

using Engine.Graphics;

namespace Game.Art;

public sealed record Picture(PixelCanvas Colour, int OriginX, int OriginY, PixelCanvas? Glow = null)
{
    public int Width => Colour.Width;
    public int Height => Colour.Height;
}
