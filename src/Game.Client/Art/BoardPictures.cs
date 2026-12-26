// The pictures of the tavern's notice board as the window shows it (decision 0147): the board, the sheets that hang on it with the shade each casts, the one that is held up, and what is drawn on them. Made once, when somebody first reads it (ArtLibrary.Board).

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class BoardPictures
{
    readonly PixelCanvas?[] sketches = new PixelCanvas?[Enum.GetValues<TavernSketch>().Length];

    public PixelCanvas Board { get; } = BoardDrawings.Board();
    public PixelCanvas Large { get; } = BoardDrawings.Large();
    public PixelCanvas[] Sheets { get; } = BoardDrawings.Sheets();

    /// <summary>What each sheet, and the large one, darkens behind it: the same shape in black, to be drawn thin.</summary>
    public PixelCanvas[] Shades { get; }
    public PixelCanvas LargeShade { get; }

    public BoardPictures()
    {
        Shades = [.. Sheets.Select(Shade)];
        LargeShade = Shade(Large);
    }

    public PixelCanvas Sketch(TavernSketch sketch) => sketches[(int)sketch] ??= BoardSketches.Of(sketch);

    static PixelCanvas Shade(PixelCanvas of)
    {
        var shade = new PixelCanvas(of.Width, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPixel(x, y).A > 0) shade.SetPixel(x, y, new Rgba(20, 10, 16));
        return shade;
    }
}
