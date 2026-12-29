// The pictures of the watchers (decision 0219; tools/mockups/watchers.py draws them, PropDrawings.g.cs has them): each of three bearings from four sides, and their eyes alone, which are lit only while nobody looks.

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public sealed class WatcherPictures
{
    static Picture Of(Drawing d) => new(d.Colour(), d.OriginX, d.OriginY);

    readonly Picture[] stone = [.. PropDrawings.Watchers.Select(Of)], eyes = [.. PropDrawings.WatcherEyes.Select(Of)];

    public Picture Stone(int pose, SpotWay looks) => stone[pose * 4 + (int)looks];

    /// <summary>Its eyes; null for one that looks away from us.</summary>
    public Picture? Eyes(int pose, SpotWay looks) => looks == SpotWay.North ? null : eyes[pose * 3 + (looks == SpotWay.South ? 0 : looks == SpotWay.East ? 1 : 2)];
}
