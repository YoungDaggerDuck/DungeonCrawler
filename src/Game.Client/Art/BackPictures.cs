// The pictures of one of the backs (decision 0170), unpacked from BackDrawings.g.cs when it is first seen (ArtLibrary.Back). Each is a sculpture looked at from four sides (tools/mockups/mossback.py), so none is another mirrored and the light on it is always from the same side. A picture's place is the middle of its feet;
// what shines of it, its eyes, the glowcaps on it, the fire between its cinders, is its glow.

using Engine;
using Engine.Graphics;
using Game.Sim;

namespace Game.Art;

public sealed class BackPictures
{
    const int Ways = 4, Poses = (int)BackPose.Charge5 + 1;

    /// <summary>How many steps a walk has, and a run.</summary>
    public const int Steps = 6;

    // How far under the middle of its body its feet are taken to stand, in pixels: half the box they are.
    const int Under = 5;

    readonly Picture[] looks;
    readonly byte[] which;

    public BackPictures(string name)
    {
        byte[] raw = FolkPictures.Unpacked(BackDrawings.Of(name));
        int at = 0;
        var tones = new (Rgba Tone, bool Shines)[raw[at++] + 1];
        for (int k = 1; k < tones.Length; k++, at += 4) tones[k] = (new Rgba(raw[at], raw[at + 1], raw[at + 2]), raw[at + 3] != 0);
        int count = raw[at++], heads = at;
        at += 4 * count;
        which = raw[at..(at + Ways * Poses)];
        at += Ways * Poses;
        looks = new Picture[count];
        for (int k = 0; k < count; k++)
        {
            int left = (sbyte)raw[heads + 4 * k], top = (sbyte)raw[heads + 4 * k + 1], w = raw[heads + 4 * k + 2], h = raw[heads + 4 * k + 3];
            PixelCanvas colour = new(w, h), glow = new(w, h);
            for (int p = 0; p < w * h; p++, at++)
            {
                if (raw[at] == 0) continue;
                colour.SetPixel(p % w, p / w, tones[raw[at]].Tone);
                if (tones[raw[at]].Shines) glow.SetPixel(p % w, p / w, tones[raw[at]].Tone);
            }
            looks[k] = new Picture(colour, -left, Under - top, glow) { ShadowWidth = BackArt.Broad };
        }
    }

    public Picture Of(Heading way, BackPose pose) => looks[which[(way switch { Heading.South => 0, Heading.East => 1, Heading.West => 2, _ => 3 }) * Poses + (int)pose]];
}
