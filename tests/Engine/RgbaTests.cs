// Colour: reading hex, and premultiplying there and back.

using Engine.Graphics;
using Engine.Testing;

namespace Tests.Engine;

public static class RgbaTests
{
    [Test]
    public static void HexReadsThreeSixAndEightDigits()
    {
        Check.Equal(new Rgba(0x1a, 0x13, 0x20), Rgba.Hex("#1a1320"), "Six digits are red, green and blue.");
        Check.Equal(new Rgba(0xff, 0x00, 0x88), Rgba.Hex("f08"), "Three digits are each doubled.");
        Check.Equal(new Rgba(1, 2, 3, 4), Rgba.Hex("#01020304"), "Eight digits end with alpha.");
        Check.Throws<FormatException>(() => Rgba.Hex("#12"), "Two digits are not a colour.");
    }

    [Test]
    public static void OpaqueColoursPackUnchanged()
    {
        var c = new Rgba(10, 200, 30);
        Check.Equal(0xFF1EC80Au, c.Packed, "An opaque colour packs as R, G<<8, B<<16, A<<24.");
        Check.Equal(c, Rgba.Unpack(c.Packed), "An opaque colour unpacks to itself.");
    }

    [Test]
    public static void HalfClearColoursArePremultiplied()
    {
        var c = new Rgba(255, 128, 0, 128);
        uint p = c.Packed;
        Check.Equal(128u, p & 0xFF, "Red 255 at alpha 128 is stored as 128.");
        Check.Equal(64u, (p >> 8) & 0xFF, "Green 128 at alpha 128 is stored as 64.");
        Check.Equal(128u, p >> 24, "Alpha is stored as it is.");
        Check.Equal(0u, new Rgba(255, 255, 255, 0).Packed, "A clear pixel is all zero, whatever its colour.");
    }
}
