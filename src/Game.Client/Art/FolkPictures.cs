// All pictures of one of the tavern's people (decision 0142), unpacked from FolkDrawings.g.cs when they are first seen: from four sides in everything they do. A picture's place is the middle of their feet. export_folk.py says how they are packed.

using System.Buffers.Text;
using System.IO.Compression;
using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class FolkPictures
{
    /// <summary>How many pictures what is only theirs has.</summary>
    public const int OwnCount = 6;

    const int Ways = 4, Acts = (int)FolkAct.Own + OwnCount;

    /// <summary>A picture, and which of its pixels is the middle of their feet.</summary>
    public readonly record struct Look(PixelCanvas Colour, int OriginX, int OriginY);

    readonly Look[] looks;
    readonly byte[] which;

    /// <summary>True for one who has something only theirs to do, from the front.</summary>
    public bool HasOwn { get; }

    /// <summary>How high the top of them is over their feet as they stand; how high their chin is; how broad they stand.</summary>
    public int Top { get; }
    public int Chin { get; }
    public int Wide { get; }

    /// <summary>What is seen of them in a bed or a tub: their head, eyes shut and open; its place is their chin.</summary>
    public Look Asleep { get; }
    public Look Awake { get; }

    public FolkPictures(Folk who)
    {
        byte[] raw = Unpacked(FolkDrawings.Of(who));
        int at = 0;
        var tones = new Rgba[raw[at++] + 1];
        for (int k = 1; k < tones.Length; k++, at += 3) tones[k] = new Rgba(raw[at], raw[at + 1], raw[at + 2]);
        int count = raw[at++], heads = at;
        at += 4 * count;
        which = raw[at..(at + Ways * Acts)];
        at += Ways * Acts;
        (Chin, Wide) = (-(sbyte)raw[at], raw[at + 1]);
        at += 2;
        looks = new Look[count];
        for (int k = 0; k < count; k++)
        {
            int left = (sbyte)raw[heads + 4 * k], top = (sbyte)raw[heads + 4 * k + 1], w = raw[heads + 4 * k + 2], h = raw[heads + 4 * k + 3];
            var colour = new PixelCanvas(w, h);
            for (int p = 0; p < w * h; p++, at++)
                if (raw[at] != 0) colour.SetPixel(p % w, p / w, tones[raw[at]]);
            looks[k] = new Look(colour, -left, -top);
        }
        Look front = Of(SpotWay.South, FolkAct.Stand);
        Top = front.OriginY;
        HasOwn = Index(SpotWay.South, FolkAct.Own) != Index(SpotWay.South, FolkAct.Stand) || Index(SpotWay.South, FolkAct.Own1) != Index(SpotWay.South, FolkAct.Stand);
        (Asleep, Awake) = (Head(Of(SpotWay.South, FolkAct.Shut)), Head(front));
    }

    /// <summary>What a script has written in letters, as the bytes it was.</summary>
    internal static byte[] Unpacked(ReadOnlySpan<byte> letters)
    {
        var packed = new byte[Base64.GetMaxDecodedFromUtf8Length(letters.Length)];
        Base64.DecodeFromUtf8(letters, packed, out _, out int length);
        using var from = new DeflateStream(new MemoryStream(packed, 0, length), CompressionMode.Decompress);
        using var to = new MemoryStream();
        from.CopyTo(to);
        return to.ToArray();
    }

    // The sides in the order they are written: front, east, west, back.
    int Index(SpotWay way, FolkAct act) => which[(way switch { SpotWay.South => 0, SpotWay.East => 1, SpotWay.West => 2, _ => 3 }) * Acts + (int)act];

    /// <summary>Them from a side, doing something.</summary>
    public Look Of(SpotWay way, FolkAct act) => looks[Index(way, act)];

    Look Head(Look whole)
    {
        int rows = Math.Clamp(whole.OriginY - Chin, 1, whole.Colour.Height);
        var colour = new PixelCanvas(whole.Colour.Width, rows);
        for (int y = 0; y < rows; y++)
            for (int x = 0; x < colour.Width; x++) colour.SetPixel(x, y, whole.Colour.GetPixel(x, y));
        return new Look(colour, whole.OriginX, rows);
    }
}
