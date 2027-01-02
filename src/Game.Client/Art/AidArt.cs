// The pictures of the useful things for iron and steel that are seen in the hand or on a line (decision 0286), each pointing to the right and to the left; the rest of the way they are turned as they are drawn (Mover.Turn). Made once, when the first of them is asked for (ArtLibrary.Aids).

using Engine.Graphics;

namespace Game.Art;

public sealed class AidArt
{
    public PixelCanvas[] Spyglass { get; } = [ItemArt.SpyglassOut(), Sprites.Mirrored(ItemArt.SpyglassOut())];
    public PixelCanvas[] Rod { get; } = [ItemArt.DowsingRodOut(), Sprites.Mirrored(ItemArt.DowsingRodOut())];

    /// <summary>What is seen of a bell that rings for a chest: arcs going out to the right, and to the left; by which of the three there are (1, 2, 4).</summary>
    public PixelCanvas[][] Tolls { get; } = [[.. Enumerable.Range(0, 8).Select(Toll)], [.. Enumerable.Range(0, 8).Select(static arcs => Sprites.Mirrored(Toll(arcs)))]];

    static PixelCanvas Toll(int arcs)
    {
        const int Wide = 24, High = 29;
        var made = new PixelCanvas(Wide, High);
        for (int k = 0; k < 3; k++)
            if ((arcs >> k & 1) != 0)
                for (int y = 0; y < High; y++)
                    for (int x = 0; x < Wide; x++)
                    {
                        // (Each arc is a pixel broad, a third of a quarter to either side, its middle the brightest.)
                        double far = Math.Sqrt(x * x + (y - High / 2) * (y - High / 2)), off = Math.Abs(y - High / 2) / Math.Max(1.0, x);
                        if (Math.Abs(far - (11 + 5 * k)) < 0.5 && off < 0.72) made.SetPixel(x, y, Rgba.Hex(off < 0.36 ? "#fff3bc" : "#f2c862"));
                    }
        return made;
    }

    /// <summary>The head of a grapnel, its claws the way it flies.</summary>
    public PixelCanvas[] GrapnelHead { get; } = [Sprites.Mirrored(ItemArt.GrapnelHead()), ItemArt.GrapnelHead()];
}
