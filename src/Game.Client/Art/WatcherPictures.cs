// The pictures of the watchers (decision 0239; tools/mockups/watchers.py draws them, PropDrawings.g.cs has them): asleep on their slabs, and awake, in a few pictures of a walk and of the one blow they have; each from four sides. What shines of them is a picture of its own: their eyes, and the light in the cracks of one that is awake.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class WatcherPictures
{
    /// <summary>The pictures of one that is awake: it stands; the first of four of a walk, a foot down in the first and the third of them; it lifts its arms; it has them over its hood; and down on the floor.</summary>
    public const int Stands = 0, Walks = 1, Lifts = 5, High = 6, Down = 7;

    static Picture Of(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY);

    readonly Picture[] stone = [.. PropDrawings.Watchers.Select(Of)], awake = [.. PropDrawings.WatchersAwake.Select(Of)];
    readonly PixelCanvas[] eyes, shines;

    public WatcherPictures()
    {
        // (What shines is written out as small as it is: here it is laid where it belongs in the picture it shines in.)
        eyes = [.. PropDrawings.WatcherEyes.Select((d, i) => In(Of(d), stone[Whose(i)]))];
        shines = [.. PropDrawings.WatchersAwakeEyes.Select((d, i) => In(Of(d), awake[i / 3 * 4 + Whose(i % 3)]))];
    }

    static PixelCanvas In(Picture small, Picture whole)
    {
        var laid = new PixelCanvas(whole.Width, whole.Height);
        for (int y = 0; y < small.Height; y++)
            for (int x = 0; x < small.Width; x++)
            {
                (int tx, int ty) = (x - small.OriginX + whole.OriginX, y - small.OriginY + whole.OriginY);
                if (small.Colour.GetPixel(x, y) is { A: > 0 } tone && tx >= 0 && ty >= 0 && tx < whole.Width && ty < whole.Height) laid.SetPixel(tx, ty, tone);
            }
        return laid;
    }

    /// <summary>What one has stepped down from.</summary>
    public Picture Slab { get; } = Of(PropDrawings.WatcherSlab[0]);

    /// <summary>One asleep on its slab, and its eyes, which are out until there is light in it.</summary>
    public Picture Asleep(SpotWay looks) => stone[(int)looks];
    public PixelCanvas? AsleepEyes(SpotWay looks) => looks == SpotWay.North ? null : eyes[Shown(looks)];

    /// <summary>One awake, and what shines of it.</summary>
    public Picture Awake(int pose, SpotWay looks) => awake[pose * 4 + (int)looks];
    public PixelCanvas? Shines(int pose, SpotWay looks) => looks == SpotWay.North ? null : shines[pose * 3 + Shown(looks)];

    // (There is no picture of the eyes of one that looks away.)
    static int Shown(SpotWay looks) => looks == SpotWay.South ? 0 : looks == SpotWay.East ? 1 : 2;
    static int Whose(int shown) => shown == 0 ? (int)SpotWay.South : shown == 1 ? (int)SpotWay.East : (int)SpotWay.West;
}
