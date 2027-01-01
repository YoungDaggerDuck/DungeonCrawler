// What the floor says of something heavy that is about to come down on it (decision 0263): a round of the size that will be felt, seen from high up and so two thirds as deep as it is wide. There are two pictures to a size: the line round it, and all of what
// lies within it in one flat tone. The line stands still; the round within it grows until it reaches the line, and then whatever it is has come. Nothing else is drawn for it: no strokes, no dots.
// Every size is made once, ahead of the first time it is wanted (MakeReady).

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class WarnArt(string edge = "#ff9c58", string fill = "#d9532a")
{
    /// <summary>The largest round there is, in art pixels from its middle; and how deep one is for its width.</summary>
    public const int Largest = 72;
    public const double Deep = 0.66;

    readonly Rgba line = Rgba.Hex(edge), within = Rgba.Hex(fill);

    readonly PixelCanvas?[] rings = new PixelCanvas?[Largest + 1], rounds = new PixelCanvas?[Largest + 1];

    /// <summary>The line round a place, so far from its middle.</summary>
    public PixelCanvas Ring(double radius) => rings[Of(radius)] ??= Paint(Of(radius), true);

    /// <summary>All of what lies within it.</summary>
    public PixelCanvas Round(double radius) => rounds[Of(radius)] ??= Paint(Of(radius), false);

    static int Of(double radius) => Math.Clamp((int)Math.Round(radius), 1, Largest);

    /// <summary>Every size of both.</summary>
    public void MakeReady()
    {
        for (int k = 1; k <= Largest; k++) (rings[k], rounds[k]) = (rings[k] ?? Paint(k, true), rounds[k] ?? Paint(k, false));
    }

    PixelCanvas Paint(int radius, bool line_)
    {
        int high = (int)Math.Ceiling(radius * Deep);
        var picture = new PixelCanvas(2 * radius + 1, 2 * high + 1);
        bool In(int x, int y)
        {
            double across = (x - radius) / (radius + 0.3), down = (y - high) / (radius * Deep + 0.3);
            return across * across + down * down <= 1;
        }
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                if (In(x, y) && (!line_ || !In(x - 1, y) || !In(x + 1, y) || !In(x, y - 1) || !In(x, y + 1))) picture.SetPixel(x, y, line_ ? line : within);
        return picture;
    }
}
