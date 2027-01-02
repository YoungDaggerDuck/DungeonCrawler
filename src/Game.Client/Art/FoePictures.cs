// The pictures of one of the enemies of the wide world (decision 0256), unpacked from FoeDrawings.g.cs when it is first seen (ArtLibrary.Foe). Each is drawn from four sides or six (tools/mockups/foes), so none is another mirrored; what shines of it is its glow. A figure
// has only the poses it needs: for one it has not, the nearest to it is shown (Instead).

using Engine;
using Engine.Graphics;
using Game.Sim;

namespace Game.Art;

public sealed class FoePictures
{
    // South, east, west, north; and up the screen to the east and to the west, half from behind (tools/mockups/foes/aslant.py; decision 0261): whoever has no pictures from there has those from its side again.
    const int Ways = 6;

    /// <summary>How many steps a walk has, and how many pictures a fall.</summary>
    public const int Steps = 8, Falls = 12;

    static readonly int poses = Enum.GetValues<FoePose>().Length;

    readonly Picture[] looks;
    readonly int[] which;

    /// <summary>How high it stands, in pixels, up from its feet: where a mark over its head goes.</summary>
    public int Top { get; }

    /// <summary>All of them of one, by its name. Called up by somebody (decision 0256), what is of fire in it, its eyes and its candle, is of a hexer's cold light instead.</summary>
    public FoePictures(string name, bool called = false)
    {
        ReadOnlySpan<byte> packed = FoeDrawings.Of(name);
        if (packed.IsEmpty) throw new ArgumentException($"There are no pictures of '{name}'.");
        byte[] raw = FolkPictures.Unpacked(packed);
        int at = 0;
        var tones = new (Rgba Tone, bool Shines)[raw[at++] + 1];
        for (int k = 1; k < tones.Length; k++, at += 4)
        {
            (Rgba tone, bool shines) = (new Rgba(raw[at], raw[at + 1], raw[at + 2]), raw[at + 3] != 0);
            tones[k] = (called && shines && tone.R > tone.B + 40 ? Cold(tone) : tone, shines);
        }
        int said = raw[at] | raw[at + 1] << 8;
        FoePose[] own = [.. System.Text.Encoding.ASCII.GetString(raw, at + 2, said).Split(',').Select(static pose => Enum.Parse<FoePose>(pose))];
        at += 2 + said;
        int count = raw[at] | raw[at + 1] << 8, heads = at + 2;
        at = heads + 4 * count;
        which = new int[Ways * poses];
        Array.Fill(which, -1);
        for (int way = 0; way < Ways; way++)
            foreach (FoePose pose in own)
            {
                which[way * poses + (int)pose] = raw[at] | raw[at + 1] << 8;
                at += 2;
            }
        for (int k = 0; k < which.Length; k++)
        {
            int pose = k % poses;
            for (int tries = 0; which[k] < 0 && tries < 16; tries++) which[k] = which[k - k % poses + (pose = (int)Instead((FoePose)pose))];
            if (which[k] < 0) which[k] = which[k - k % poses + (int)own[0]];
        }
        looks = new Picture[count];
        for (int k = 0; k < count; k++)
        {
            int left = (sbyte)raw[heads + 4 * k], top = (sbyte)raw[heads + 4 * k + 1], w = raw[heads + 4 * k + 2], h = raw[heads + 4 * k + 3];
            PixelCanvas colour = new(w, h);
            PixelCanvas? glow = null;
            for (int p = 0; p < w * h; p++, at++)
            {
                if (raw[at] == 0) continue;
                colour.SetPixel(p % w, p / w, tones[raw[at]].Tone);
                if (tones[raw[at]].Shines) (glow ??= new PixelCanvas(w, h)).SetPixel(p % w, p / w, tones[raw[at]].Tone);
            }
            looks[k] = new Picture(colour, -left, -top, glow);
        }
        Top = looks[which[0]].OriginY;
    }

    // A tone of fire as one of a hexer's light, as bright as it was.
    static Rgba Cold(Rgba tone) => (0.299 * tone.R + 0.587 * tone.G + 0.114 * tone.B) switch { > 215 => Rgba.Hex("#e2fff8"), > 165 => Rgba.Hex("#a0f0de"), > 120 => Rgba.Hex("#58d4c4"), _ => Rgba.Hex("#26a8a2") };

    /// <summary>One of them. `up` is whether it looks up the screen while it looks to a side (Mob.Upward).</summary>
    public Picture Of(Heading way, FoePose pose, bool up = false) => looks[which[(way switch { Heading.South => 0, Heading.East => up ? 4 : 1, Heading.West => up ? 5 : 2, _ => 3 }) * poses + (int)pose]];

    // What is shown for a pose a figure has no picture of.
    static FoePose Instead(FoePose pose) => pose switch
    {
        FoePose.Ready0 => FoePose.Ready,
        FoePose.Strike0 or FoePose.Strike2 => FoePose.Strike1,
        FoePose.Other0 => FoePose.Ready,
        FoePose.Other1 => FoePose.Strike1,
        FoePose.Strike1 => FoePose.Ready,
        FoePose.Out => FoePose.Lies,
        FoePose.Lies => FoePose.Down11,
        // (One that goes over on its back does it in four.)
        > FoePose.Down3 and <= FoePose.Down11 => pose - 1,
        >= FoePose.Walk0 and <= FoePose.Walk7 => FoePose.Fly1,
        FoePose.Stand => FoePose.Fly1,
        _ => FoePose.Stand,
    };
}
