// The relief of a picture (Relief.cs): a cell to a pixel, row by row from the top. It is for the processor alone, which works the light out; nothing of it goes to the GPU.

namespace Engine.Graphics;

public sealed class ReliefCanvas
{
    readonly uint[] cells;

    public int Width { get; }
    public int Height { get; }

    public ReliefCanvas(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
        (Width, Height) = (width, height);
        cells = new uint[width * height];
        cells.AsSpan().Fill(Relief.Flat);
    }

    /// <summary>The cells, for reading and for writing.</summary>
    public Span<uint> Cells => cells;

    /// <summary>The cell at a place; what lies flat past its edges.</summary>
    public uint At(int x, int y) => (uint)x < (uint)Width && (uint)y < (uint)Height ? cells[y * Width + x] : Relief.Flat;
}
