// A sword's blade on its way through a stroke (decision 0246; Fighting.cs is the hub): it hits each of those it comes to as it gets to them, whoever stands where it sets off first and whoever stands where it ends last, and nobody
// twice in one stroke. How it goes is Content's BladeWay; how far it reaches, and who is out of its way, is what it was when all of it was felt at once.

using Game.Content;

namespace Game.Sim;

public sealed partial class Fighting
{
    /// <summary>Hits everybody a blade has come to in a tick of its stroke and has not hit before; `hit` holds their numbers. It gives back how many that were.</summary>
    public int Blade(Being striker, BlowKind blow, double dirX, double dirY, int side, double tick, List<int> hit)
    {
        BladeWay way = blow.Blade!;
        return tick < way.SetsOff ? 0 : Felt(striker, blow, dirX, dirY, way.At(way.Share(tick)), side, hit);
    }

    // How far round a blade has to go until it is at the near edge of somebody, in degrees from where one aims. (sx, sy): where they are from the one who strikes; (dirX, dirY): where that one aims, one long.
    static double ComesTo(double sx, double sy, double dirX, double dirY, int side, double from, double radius)
    {
        double round = side * Math.Atan2(dirX * sy - dirY * sx, dirX * sx + dirY * sy) * 180 / Math.PI;
        if (round < from) round += 360;
        return round - Math.Asin(Math.Min(1, radius / Math.Max(1e-6, Math.Sqrt(sx * sx + sy * sy)))) * 180 / Math.PI;
    }
}
