// The Stranger risen, and his ravens (decision 0149), unpacked from StrangerDrawings.g.cs when they are first seen (ArtLibrary.Stranger). A picture's place is the middle of his feet, as all pictures of the people are; a raven's is the middle of it, over the floor.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class StrangerPictures
{
    readonly FolkPictures.Look[] him = Unpacked(StrangerDrawings.Him), ravens = Unpacked(StrangerDrawings.Ravens);

    // His second form (decision 0152): unpacked when it is first seen, which is as he goes down.
    FolkPictures.Look[]? king;

    // The sides in the order they are written: front, east, west, back.
    static int Side(SpotWay way) => way switch { SpotWay.South => 0, SpotWay.East => 1, SpotWay.West => 2, _ => 3 };

    public FolkPictures.Look Of(SpotWay way, StrangerPose pose) => him[Side(way) * StrangerDrawings.Poses + (int)pose];

    /// <summary>His second form from a side.</summary>
    public FolkPictures.Look King(SpotWay way, KingPose pose) => (king ??= Unpacked(KingDrawings.Him))[Side(way) * KingDrawings.Poses + (int)pose];

    /// <summary>One of his pictures as far as it is still over the floor, with so many of its rows gone into it; its foot stays where it was. Cut four rows at a time.</summary>
    public FolkPictures.Look Sunk(FolkPictures.Look of, int rows)
    {
        int cut = Math.Clamp(rows / 4 * 4, 0, of.Colour.Height - 1);
        if (cut == 0) return of;
        if (!sunk.TryGetValue((of.Colour, cut), out PixelCanvas? left)) sunk[(of.Colour, cut)] = left = Crop(of.Colour, of.Colour.Height - cut);
        return new FolkPictures.Look(left, of.OriginX, of.OriginY - cut);
    }
    readonly Dictionary<(PixelCanvas, int), PixelCanvas> sunk = [];

    static PixelCanvas Crop(PixelCanvas of, int high)
    {
        var left = new PixelCanvas(of.Width, high);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < of.Width; x++) left.SetPixel(x, y, of.GetPixel(x, y));
        return left;
    }

    /// <summary>A raven from a side, in one of the five beats of its wings; and the one with his eyes.</summary>
    public FolkPictures.Look Raven(SpotWay way, int beat, bool eyes = false) => ravens[((eyes ? 4 : 0) + Side(way)) * StrangerDrawings.Flaps + beat % StrangerDrawings.Flaps];

    readonly Dictionary<PixelCanvas, PixelCanvas> shines = [], blind = [];

    // What burns in him: his eyes, and nothing else of him has their colours.
    static bool Burns(Rgba tone) => tone.A != 0 && tone.R > 215 && tone.R - tone.B > 80;

    // And in his second form the eyes in his feathers, whose three tones nothing else of him has.
    static readonly IReadOnlyList<Rgba> coldEyes = [Rgba.Hex("#f4fbff"), Rgba.Hex("#9fc8ff"), Rgba.Hex("#4f7cf0")];
    static bool Glints(Rgba tone) => tone == coldEyes[0] || tone == coldEyes[1] || tone == coldEyes[2];

    /// <summary>His eyes alone, in one of his pictures or of his raven's: they are seen in any dark.</summary>
    public PixelCanvas Shine(PixelCanvas of)
    {
        if (shines.TryGetValue(of, out PixelCanvas? shine)) return shine;
        shine = new PixelCanvas(of.Width, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPixel(x, y) is var tone && (Burns(tone) || Glints(tone))) shine.SetPixel(x, y, tone);
        return shines[of] = shine;
    }

    // In his second form his skull is pale in any dark: one sees where he looks.
    static bool Pale(Rgba tone) => tone.A != 0 && tone.R >= 198 && tone.G - tone.R < 12;

    /// <summary>What is seen of him in the dark in his second form: his eyes, those in his feathers, and as by the moon his skull.</summary>
    public PixelCanvas KingShine(PixelCanvas of)
    {
        if (shines.TryGetValue(of, out PixelCanvas? shine)) return shine;
        shine = new PixelCanvas(of.Width, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
            {
                Rgba tone = of.GetPixel(x, y);
                if (Burns(tone) || Glints(tone)) shine.SetPixel(x, y, tone);
                else if (Pale(tone)) shine.SetPixel(x, y, new Rgba((byte)(tone.R * 0.80), (byte)(tone.G * 0.82), (byte)(tone.B * 0.88)));
            }
        return shines[of] = shine;
    }

    /// <summary>One of his pictures as in a mirror: so he goes round the other way (Scene.Dare.Whirl.cs).</summary>
    public FolkPictures.Look Mirrored(FolkPictures.Look of)
    {
        if (!mirrored.TryGetValue(of.Colour, out PixelCanvas? other))
        {
            mirrored[of.Colour] = other = new PixelCanvas(of.Colour.Width, of.Colour.Height);
            for (int y = 0; y < other.Height; y++)
                for (int x = 0; x < other.Width; x++) other.SetPixel(other.Width - 1 - x, y, of.Colour.GetPixel(x, y));
        }
        return new FolkPictures.Look(other, other.Width - 1 - of.OriginX, of.OriginY);
    }
    readonly Dictionary<PixelCanvas, PixelCanvas> mirrored = [];

    /// <summary>One of his pictures as if he were hardly there: every other pixel of it.</summary>
    public PixelCanvas Ghost(PixelCanvas of)
    {
        if (ghosts.TryGetValue(of, out PixelCanvas? ghost)) return ghost;
        ghost = new PixelCanvas(of.Width, of.Height);
        for (int y = 0; y < of.Height; y++)
            for (int x = y & 1; x < of.Width; x += 2) ghost.SetPixel(x, y, of.GetPixel(x, y));
        return ghosts[of] = ghost;
    }
    readonly Dictionary<PixelCanvas, PixelCanvas> ghosts = [];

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
