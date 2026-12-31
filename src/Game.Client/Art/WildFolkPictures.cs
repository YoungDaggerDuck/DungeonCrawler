// The pictures of one of those out in the world who are no beasts (decision 0215), unpacked from WildFolkDrawings.g.cs when they are first seen (ArtLibrary.Wild), as the tavern's friends are (FriendPictures.cs). A picture's place is the middle of their feet.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class WildFolkPictures
{
    // South, east, west, north, and up the screen to the east and to the west (FoePictures).
    const int Ways = 6, Poses = (int)WildPose.Talks + 1;

    readonly FolkPictures.Look[] looks;
    readonly byte[] which;

    public WildFolkPictures(WildFolk who)
    {
        byte[] raw = FolkPictures.Unpacked(WildFolkDrawings.Of(who));
        int at = 0;
        var tones = new Rgba[raw[at++] + 1];
        for (int k = 1; k < tones.Length; k++, at += 3) tones[k] = new Rgba(raw[at], raw[at + 1], raw[at + 2]);
        int count = raw[at++], heads = at;
        at += 4 * count;
        which = raw[at..(at + Ways * Poses)];
        at += Ways * Poses;
        looks = new FolkPictures.Look[count];
        for (int k = 0; k < count; k++)
        {
            int left = (sbyte)raw[heads + 4 * k], top = (sbyte)raw[heads + 4 * k + 1], w = raw[heads + 4 * k + 2], h = raw[heads + 4 * k + 3];
            var colour = new PixelCanvas(w, h);
            for (int p = 0; p < w * h; p++, at++)
                if (raw[at] != 0) colour.SetPixel(p % w, p / w, tones[raw[at]]);
            looks[k] = new FolkPictures.Look(colour, -left, -top);
        }
        Wide = looks[0].Colour.Width;
        Top = looks[0].OriginY;
    }

    /// <summary>How broad they are, stood toward us, and how high.</summary>
    public int Wide { get; }
    public int Top { get; }

    public FolkPictures.Look Of(SpotWay way, WildPose pose, bool up = false) => looks[which[(way switch { SpotWay.South => 0, SpotWay.East => up ? 4 : 1, SpotWay.West => up ? 5 : 2, _ => 3 }) * Poses + (int)pose]];

    /// <summary>The picture of a step, by how far they have come, in art pixels: a walk is as long as its legs.</summary>
    public static WildPose StepAt(double walked, double stride = 20) => WildPose.Walk0 + (int)(walked / stride * 6 % 6);
}
