// A candle that burns blue (decision 0149): the same picture with the tones of its flame, and of the light the flame lays on what it stands on, turned cold. Whatever in a thing's picture shines is its flame.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class ColdArt
{
    // From the dark edge of a flame to the middle of it.
    static readonly IReadOnlyList<Rgba> flame = [Rgba.Hex("#2b3a9c"), Rgba.Hex("#3b5cf0"), Rgba.Hex("#6ea0ff"), Rgba.Hex("#cfe6ff"), Rgba.Hex("#ffffff")];

    /// <summary>The light a cold flame gives.</summary>
    public static readonly Rgba Light = new(112, 128, 255);

    public static Picture Of(Picture warm)
    {
        if (warm.Glow is not { } glow) return warm;
        PixelCanvas colour = warm.Colour.Clone(), cold = glow.Clone();
        for (int y = 0; y < glow.Height; y++)
            for (int x = 0; x < glow.Width; x++)
            {
                Rgba was = glow.GetPixel(x, y);
                if (was.A == 0) continue;
                Rgba now = flame[Math.Clamp((was.R + 2 * was.G + was.B) / 4 * flame.Count / 246, 0, flame.Count - 1)].WithAlpha(was.A);
                cold.SetPixel(x, y, now);
                if (colour.GetPixel(x, y).A != 0) colour.SetPixel(x, y, now.WithAlpha(255));
            }
        return warm with { Colour = colour, Glow = cold };
    }
}
