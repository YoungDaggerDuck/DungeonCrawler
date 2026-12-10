// A picture in memory: premultiplied pixels packed R | G<<8 | B<<16 | A<<24, which is what a texture takes,
// so a picture goes to the GPU as it is. Version goes up on every change; that is how the GPU's copy knows
// it is out of date.
//
// This file is the hub: the pixels and reading and writing them one at a time, as straight RGBA, for art
// made a pixel at a time. PixelCanvas.Painting.cs makes it a painter (IPainter): rectangles, circles,
// pictures, the transform, the clip and the blend modes.

namespace Engine.Graphics;

public sealed partial class PixelCanvas : IPainter
{
    readonly uint[] pixels;

    public int Width { get; }
    public int Height { get; }

    /// <summary>Goes up on every change.</summary>
    public int Version { get; private set; }

    /// <summary>For the GPU half of the engine alone: where this picture's copy on the GPU is (GpuImages).</summary>
    public object? GpuSlot;

    public PixelCanvas(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(height, 1);
        Width = width;
        Height = height;
        pixels = new uint[width * height];
        state.ClipX1 = width;
        state.ClipY1 = height;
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

    /// <summary>The packed, premultiplied pixel at a place. Outside the picture it is 0.</summary>
    public uint GetPacked(int x, int y) =>
        (uint)x < (uint)Width && (uint)y < (uint)Height ? pixels[y * Width + x] : 0;

    /// <summary>Sets one pixel to a straight colour, replacing what was there. Outside the picture nothing happens.</summary>
    public void SetPixel(int x, int y, Rgba colour)
    {
        if ((uint)x >= (uint)Width || (uint)y >= (uint)Height) return;
        pixels[y * Width + x] = colour.Packed;
        Version++;
    }

    /// <summary>Makes every pixel one colour, whatever the clip.</summary>
    public void Fill(Rgba colour)
    {
        pixels.AsSpan().Fill(colour.Packed);
        Version++;
    }

    /// <summary>A copy that shares nothing with this one. Its painter state starts afresh.</summary>
    public PixelCanvas Clone()
    {
        var copy = new PixelCanvas(Width, Height);
        pixels.CopyTo(copy.pixels, 0);
        return copy;
    }

    /// <summary>True when both pictures have the same size and the same pixels.</summary>
    public bool SamePixels(PixelCanvas other) =>
        Width == other.Width && Height == other.Height && pixels.AsSpan().SequenceEqual(other.pixels);
}
