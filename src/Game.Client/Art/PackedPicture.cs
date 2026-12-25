// A picture written into the source as letters (tools/mockups/export_wares.py, export_board.py): how many colours, the colours, its breadth and height, and a colour's number to a pixel, 0 for none; deflated, and spelled in base 64.

using System.Buffers.Text;
using System.IO.Compression;
using Engine;
using Engine.Graphics;

namespace Game.Art;

static class PackedPicture
{
    public static PixelCanvas Of(ReadOnlySpan<byte> letters)
    {
        var packed = new byte[Base64.GetMaxDecodedFromUtf8Length(letters.Length)];
        Base64.DecodeFromUtf8(letters, packed, out _, out int length);
        using var from = new DeflateStream(new MemoryStream(packed, 0, length), CompressionMode.Decompress);
        using var to = new MemoryStream();
        from.CopyTo(to);
        byte[] raw = to.ToArray();
        int count = raw[0], at = 1 + 3 * count, wide = raw[at] | raw[at + 1] << 8, high = raw[at + 2] | raw[at + 3] << 8;
        var picture = new PixelCanvas(wide, high);
        for (int p = 0; p < wide * high; p++)
            if (raw[at + 4 + p] is > 0 and var tone) picture.SetPixel(p % wide, p / wide, new Rgba(raw[1 + 3 * (tone - 1)], raw[2 + 3 * (tone - 1)], raw[3 + 3 * (tone - 1)]));
        return picture;
    }
}
