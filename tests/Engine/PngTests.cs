// PNG: what is written reads back the same.

using Engine.Graphics;
using Engine.Testing;

namespace Tests.Engine;

public static class PngTests
{
    [Test]
    public static void AWrittenPictureReadsBackTheSame()
    {
        var picture = new PixelCanvas(13, 7);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                picture.SetPixel(x, y, new Rgba((byte)(x * 19), (byte)(y * 36), (byte)(x * y), (byte)((x + y) % 3 == 0 ? 255 : 255 - x * 19)));

        using var stream = new MemoryStream();
        Png.Write(stream, picture);
        stream.Position = 0;
        PixelCanvas back = Png.Read(stream);

        Check.Equal(picture.Width, back.Width, "The width survives.");
        Check.Equal(picture.Height, back.Height, "The height survives.");
        Check.That(picture.Pixels.SequenceEqual(back.Pixels), "Every pixel survives being written and read.");
    }

    [Test]
    public static void AFileStartsWithThePngSignature()
    {
        using var stream = new MemoryStream();
        Png.Write(stream, new PixelCanvas(1, 1));
        byte[] bytes = stream.ToArray();
        Check.That(bytes.AsSpan(0, 8).SequenceEqual<byte>([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]), "A PNG file opens with its eight signature bytes.");
        Check.Throws<InvalidDataException>(() => Png.Read(new MemoryStream(new byte[16])), "Reading something that is not a PNG fails clearly.");
    }
}
