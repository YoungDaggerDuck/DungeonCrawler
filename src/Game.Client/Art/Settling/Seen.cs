// A picture of somebody and where their feet are in it, whoever painted it: all that is asked of anybody on whom something settles (decision 0178).

using Engine.Graphics;

namespace Game.Art;

public readonly record struct Seen(PixelCanvas Colour, int OriginX, int OriginY, PixelCanvas? Glow = null)
{
    public int Width => Colour.Width;
    public int Height => Colour.Height;

    public static implicit operator Seen(Picture picture) => new(picture.Colour, picture.OriginX, picture.OriginY, picture.Glow);
}
