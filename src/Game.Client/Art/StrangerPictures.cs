// The Stranger risen, and his ravens (decision 0149), unpacked from StrangerDrawings.g.cs when they are first seen (ArtLibrary.Stranger). A picture's place is the middle of his feet, as all pictures of the people are; a raven's is the middle of it, over the floor.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class StrangerPictures
{
    readonly FolkPictures.Look[] him = Unpacked(StrangerDrawings.Him), ravens = Unpacked(StrangerDrawings.Ravens);

    // The sides in the order they are written: front, east, west, back.
    static int Side(SpotWay way) => way switch { SpotWay.South => 0, SpotWay.East => 1, SpotWay.West => 2, _ => 3 };

    public FolkPictures.Look Of(SpotWay way, StrangerPose pose) => him[Side(way) * StrangerDrawings.Poses + (int)pose];

    /// <summary>A raven from a side, in one of the five beats of its wings; and the one with his eyes.</summary>
    public FolkPictures.Look Raven(SpotWay way, int beat, bool eyes = false) => ravens[((eyes ? 4 : 0) + Side(way)) * StrangerDrawings.Flaps + beat % StrangerDrawings.Flaps];

    readonly Dictionary<PixelCanvas, PixelCanvas> shines = [], blind = [];

    // What burns in him: his eyes, and nothing else of him has their colours.
    static bool Burns(Rgba tone) => tone.A != 0 && tone.R > 215 && tone.R - tone.B > 80;

    /// <summary>His eyes alone, in one of his pictures or of his raven's: they are seen in any dark.</summary>
    public PixelCanvas Shine(PixelCanvas of)
    {
        if (shines.TryGetValue(of, out PixelCanvas? shine)) return shine;
        shine = new PixelCanvas(of.Width, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPixel(x, y) is var tone && Burns(tone)) shine.SetPixel(x, y, tone);
        return shines[of] = shine;
    }

    /// <summary>The same with its eyes shut: a feather's tone where they were.</summary>
    public PixelCanvas Blind(PixelCanvas of)
    {
        if (blind.TryGetValue(of, out PixelCanvas? shut)) return shut;
        shut = of.Clone();
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (Burns(of.GetPixel(x, y))) shut.SetPixel(x, y, Rgba.Hex("#48648c"));
        return blind[of] = shut;
    }

    static FolkPictures.Look[] Unpacked(ReadOnlySpan<byte> letters)
    {
        byte[] raw = FolkPictures.Unpacked(letters);
        int at = 0;
        var tones = new Rgba[raw[at++] + 1];
        for (int k = 1; k < tones.Length; k++, at += 3) tones[k] = new Rgba(raw[at], raw[at + 1], raw[at + 2]);
        int count = raw[at++], heads = at;
        at += 4 * count;
        var looks = new FolkPictures.Look[count];
        for (int k = 0; k < count; k++)
        {
            int left = (sbyte)raw[heads + 4 * k], top = (sbyte)raw[heads + 4 * k + 1], w = raw[heads + 4 * k + 2], h = raw[heads + 4 * k + 3];
            var colour = new PixelCanvas(w, h);
            for (int p = 0; p < w * h; p++, at++)
                if (raw[at] != 0) colour.SetPixel(p % w, p / w, tones[raw[at]]);
            looks[k] = new FolkPictures.Look(colour, -left, -top);
        }
        return looks;
    }
}
