// The pictures of the old shell (decision 0229), unpacked from OldShellDrawings.g.cs when it is first seen: a sculpture looked at from its four sides, asleep, waking, up and walking. Its foot is the middle of it on the ground. What shines of it, its eyes and the glowcaps on it, is its glow.

using Engine;
using Engine.Graphics;
using Game.Sim;

namespace Game.Art;

public sealed class OldShellPictures
{
    /// <summary>What it is seen doing, in the order they are written out in (tools/mockups/oldshell.py, ACTS).</summary>
    public enum Pose
    {
        Sleep, Breath, Peek, Look, Chew, Rise, Stand, Walk, Walk1, Walk2, Walk3, Walk4, Walk5,
    }

    const int Ways = 4, Poses = (int)Pose.Walk5 + 1;

    /// <summary>How many steps its walk has.</summary>
    public const int Steps = 6;

    /// <summary>Which step of its walk it is at, so far along.</summary>
    public static int StepAt(double walked) => (int)(walked / OldShells.Stride * Steps) % Steps;

    /// <summary>How far whoever sits on its back is from where they sit while it stands, in a step of its walk: to the side and down the screen, in art pixels.</summary>
    public (int X, int Y) Seat(Heading way, int step)
    {
        int at = 2 * ((way switch { Heading.South => 0, Heading.East => 1, Heading.West => 2, _ => 3 }) * Steps + step);
        return (OldShellDrawings.Seats[at], OldShellDrawings.Seats[at + 1]);
    }

    readonly Picture[] looks;
    readonly byte[] which;

    public OldShellPictures()
    {
        byte[] raw = FolkPictures.Unpacked(OldShellDrawings.All);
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
            looks[k] = new Picture(colour, -left, -top, glow);
        }
    }

    public Picture Of(Heading way, Pose pose) => looks[which[(way switch { Heading.South => 0, Heading.East => 1, Heading.West => 2, _ => 3 }) * Poses + (int)pose]];
}
