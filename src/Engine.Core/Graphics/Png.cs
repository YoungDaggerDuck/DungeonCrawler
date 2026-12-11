// Writes and reads PNG files: 8 bits a channel, RGBA, not interlaced. Writing is for screenshots, review
// sheets and films; reading is for tests that compare a picture with an approved one. Only what .NET itself
// has is used (ZLibStream), with the checksum worked out here.

using System.Buffers.Binary;
using System.IO.Compression;

namespace Engine.Graphics;

public static class Png
{
    static readonly byte[] Signature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    static readonly uint[] CrcTable = MakeCrcTable();

    /// <summary>Saves a canvas, making the folder if it is not there.</summary>
    public static void Write(string path, PixelCanvas canvas)
    {
        string? folder = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);
        using FileStream file = File.Create(path);
        Write(file, canvas);
    }

    public static void Write(Stream stream, PixelCanvas canvas)
    {
        int w = canvas.Width, h = canvas.Height;
        stream.Write(Signature);

        Span<byte> header = stackalloc byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, w);
        BinaryPrimitives.WriteInt32BigEndian(header[4..], h);
        header[8] = 8;  // bits a channel
        header[9] = 6;  // RGBA
        header[10] = 0; // deflate
        header[11] = 0; // the five standard filters
        header[12] = 0; // not interlaced
        WriteChunk(stream, "IHDR", header);

        // Each row is a filter byte (0: none) and then straight RGBA.
        using var packed = new MemoryStream();
        using (var zlib = new ZLibStream(packed, CompressionLevel.Optimal, leaveOpen: true))
        {
            byte[] row = new byte[1 + w * 4];
            ReadOnlySpan<uint> pixels = canvas.Pixels;
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Rgba c = Rgba.Unpack(pixels[y * w + x]);
                    int i = 1 + x * 4;
                    row[i] = c.R;
                    row[i + 1] = c.G;
                    row[i + 2] = c.B;
                    row[i + 3] = c.A;
                }
                zlib.Write(row);
            }
        }
        WriteChunk(stream, "IDAT", packed.GetBuffer().AsSpan(0, (int)packed.Length));
        WriteChunk(stream, "IEND", []);
    }

    public static PixelCanvas Read(string path)
    {
        using FileStream file = File.OpenRead(path);
        return Read(file);
    }

    public static PixelCanvas Read(Stream stream)
    {
        Span<byte> eight = stackalloc byte[8];
        stream.ReadExactly(eight);
        if (!eight.SequenceEqual(Signature)) throw new InvalidDataException("This is not a PNG file.");

        int w = 0, h = 0, channels = 0;
        using var packed = new MemoryStream();
        while (true)
        {
            stream.ReadExactly(eight);
            int length = BinaryPrimitives.ReadInt32BigEndian(eight);
            string type = System.Text.Encoding.ASCII.GetString(eight[4..]);
            byte[] data = new byte[length];
            stream.ReadExactly(data);
            stream.ReadExactly(eight[..4]); // the checksum, not checked
            if (type == "IHDR")
            {
                w = BinaryPrimitives.ReadInt32BigEndian(data);
                h = BinaryPrimitives.ReadInt32BigEndian(data.AsSpan(4));
                channels = data[9] switch { 6 => 4, 2 => 3, _ => 0 };
                if (data[8] != 8 || channels == 0 || data[12] != 0)
                    throw new NotSupportedException("Only 8-bit RGB or RGBA PNG files that are not interlaced can be read.");
            }
            else if (type == "IDAT") packed.Write(data);
            else if (type == "IEND") break;
        }

        packed.Position = 0;
        int stride = w * channels;
        byte[] raw = new byte[(stride + 1) * h];
        using (var zlib = new ZLibStream(packed, CompressionMode.Decompress)) zlib.ReadExactly(raw);

        var canvas = new PixelCanvas(w, h);
        byte[] previous = new byte[stride];
        byte[] row = new byte[stride];
        for (int y = 0; y < h; y++)
        {
            int at = y * (stride + 1);
            byte filter = raw[at];
            raw.AsSpan(at + 1, stride).CopyTo(row);
            for (int i = 0; i < stride; i++)
            {
                int left = i >= channels ? row[i - channels] : 0;
                int up = previous[i];
                int upLeft = i >= channels ? previous[i - channels] : 0;
                row[i] = (byte)(row[i] + filter switch
                {
                    0 => 0,
                    1 => left,
                    2 => up,
                    3 => (left + up) / 2,
                    4 => Paeth(left, up, upLeft),
                    _ => throw new InvalidDataException("The PNG file has a filter that does not exist."),
                });
            }
            for (int x = 0; x < w; x++)
            {
                int i = x * channels;
                canvas.SetPixel(x, y, new Rgba(row[i], row[i + 1], row[i + 2], channels == 4 ? row[i + 3] : (byte)255));
            }
            (previous, row) = (row, previous);
        }
        return canvas;
    }

    static int Paeth(int a, int b, int c)
    {
        int p = a + b - c;
        int pa = Math.Abs(p - a), pb = Math.Abs(p - b), pc = Math.Abs(p - c);
        return pa <= pb && pa <= pc ? a : pb <= pc ? b : c;
    }

    static void WriteChunk(Stream stream, string type, ReadOnlySpan<byte> data)
    {
        Span<byte> four = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(four, data.Length);
        stream.Write(four);

        Span<byte> name = stackalloc byte[4];
        for (int i = 0; i < 4; i++) name[i] = (byte)type[i];
        stream.Write(name);
        stream.Write(data);

        uint crc = Crc(Crc(0xFFFFFFFFu, name), data) ^ 0xFFFFFFFFu;
        BinaryPrimitives.WriteUInt32BigEndian(four, crc);
        stream.Write(four);
    }

    static uint Crc(uint crc, ReadOnlySpan<byte> data)
    {
        foreach (byte b in data) crc = CrcTable[(crc ^ b) & 0xFF] ^ (crc >> 8);
        return crc;
    }

    static uint[] MakeCrcTable()
    {
        var table = new uint[256];
        for (uint n = 0; n < 256; n++)
        {
            uint c = n;
            for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
            table[n] = c;
        }
        return table;
    }
}
