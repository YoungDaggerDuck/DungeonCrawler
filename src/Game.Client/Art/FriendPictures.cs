// The pictures of one of those who can be hired, in a fight (decision 0148), unpacked from FriendDrawings.g.cs when they are first seen (ArtLibrary.Friend). A picture's place is the middle of their feet, as all pictures of the people are.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class FriendPictures
{
    const int Ways = 4, Poses = (int)FriendPose.Down1 + 1;

    readonly FolkPictures.Look[] looks;
    readonly byte[] which;

    public FriendPictures(Folk who)
    {
        byte[] raw = FolkPictures.Unpacked(FriendDrawings.Of(who));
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
    }

    public FolkPictures.Look Of(SpotWay way, FriendPose pose) => looks[which[(way switch { SpotWay.South => 0, SpotWay.East => 1, SpotWay.West => 2, _ => 3 }) * Poses + (int)pose]];
}
