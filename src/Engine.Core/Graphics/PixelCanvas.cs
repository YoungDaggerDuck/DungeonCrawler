// A picture in memory: premultiplied pixels packed R | G<<8 | B<<16 | A<<24, which is what a texture takes,
// so a picture goes to the GPU as it is. Version goes up on every change; that is how the GPU's copy knows
// it is out of date.

namespace Engine.Graphics;

public sealed class PixelCanvas
{
    readonly uint[] pixels;

    public int Width { get; }
    public int Height { get; }

    /// <summary>Goes up on every change.</summary>
    public int Version { get; private set; }

    public PixelCanvas(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
        Width = width;
        Height = height;
        pixels = new uint[width * height];
    }

    /// <summary>The pixels, row by row from the top, premultiplied and packed. For reading.</summary>
    public ReadOnlySpan<uint> Pixels => pixels;

    /// <summary>The pixels for writing in bulk. Asking for them counts as a change.</summary>
    public Span<uint> Edit()
    {
        Version++;
        return pixels;
    }

    /// <summary>The straight colour at a place. Outside the picture it is clear.</summary>
    public Rgba GetPixel(int x, int y) =>
        (uint)x < (uint)Width && (uint)y < (uint)Height ? Rgba.Unpack(pixels[y * Width + x]) : Rgba.Clear;

    /// <summary>Sets one pixel to a straight colour, replacing what was there. Outside the picture nothing happens.</summary>
    public void SetPixel(int x, int y, Rgba colour)
    {
        if ((uint)x >= (uint)Width || (uint)y >= (uint)Height) return;
        pixels[y * Width + x] = colour.Packed;
        Version++;
    }

    /// <summary>Makes every pixel one colour.</summary>
    public void Fill(Rgba colour)
    {
        pixels.AsSpan().Fill(colour.Packed);
        Version++;
    }
}
