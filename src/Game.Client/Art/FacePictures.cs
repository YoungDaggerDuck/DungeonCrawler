// The portrait of one of the tavern's people in all their moods (decision 0145), unpacked from FaceDrawings.g.cs when it is first seen. All of one person's are cut alike, so that one takes the other's place; their corner is told from the corner of the field all portraits are drawn on
// (FaceDrawings.Wide, High), whose foot is where they are cut at the chest.

using System.Buffers.Text;
using System.IO.Compression;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class FacePictures
{
    const int Moods = (int)FaceMood.Startled + 1;

    readonly PixelCanvas[] pictures = new PixelCanvas[Moods];

    /// <summary>Where on the field the pictures lie.</summary>
    public int Left { get; }
    public int Top { get; }

    public PixelCanvas Of(FaceMood mood) => pictures[(int)mood];

    public FacePictures(Folk who)
    {
        byte[] raw = Unpacked(FaceDrawings.Of(who));
        int at = 0;
        var tones = new Rgba[raw[at++] + 1];
        for (int k = 1; k < tones.Length; k++, at += 3) tones[k] = new Rgba(raw[at], raw[at + 1], raw[at + 2]);
        (Left, Top) = (raw[at], raw[at + 1]);
        int wide = raw[at + 2], high = raw[at + 3];
        at += 4;
        var plain = new PixelCanvas(wide, high);
        for (int p = 0; p < wide * high; p++) Set(plain, p % wide, p / wide, raw[at + p]);
        at += wide * high;
        pictures[0] = plain;
        // Of every other mood, only what is another in it: rows of pixels.
        for (int mood = 1; mood < Moods; mood++)
        {
            PixelCanvas picture = pictures[mood] = plain.Clone();
            for (int rows = raw[at++]; rows > 0; rows--)
            {
                (int y, int x, int many) = (raw[at], raw[at + 1], raw[at + 2]);
                at += 3;
                for (int k = 0; k < many; k++) Set(picture, x + k, y, raw[at++]);
            }
        }

        void Set(PixelCanvas into, int x, int y, byte tone) => into.SetPixel(x, y, tone == 0 ? Rgba.Clear : tones[tone]);
    }

    static byte[] Unpacked(ReadOnlySpan<byte> letters)
    {
        var packed = new byte[Base64.GetMaxDecodedFromUtf8Length(letters.Length)];
        Base64.DecodeFromUtf8(letters, packed, out _, out int length);
        using var from = new DeflateStream(new MemoryStream(packed, 0, length), CompressionMode.Decompress);
        using var to = new MemoryStream();
        from.CopyTo(to);
        return to.ToArray();
    }
}
