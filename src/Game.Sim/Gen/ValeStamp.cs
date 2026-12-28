// What a plot strewed over the stretches of valley that lie in it (Forms/ValeStrewing.cs; Plot.Vale): for each of its tiles, the ground laid in place of the valley's own (a patch, a pool) and the thing that stands or lies
// there, or none of either.

using Game.Content;

namespace Game.Gen;

public sealed class ValeStamp(int x0, int y0)
{
    readonly ushort[] ground = new ushort[Plots.Size * Plots.Size], thing = new ushort[Plots.Size * Plots.Size];

    /// <summary>How many tiles it lays anything on.</summary>
    public int Count { get; private set; }

    internal void Put(int x, int y, ushort onGround, ushort obj)
    {
        int at = (y - y0) * Plots.Size + x - x0;
        if (ground[at] == Tiles.None && thing[at] == Tiles.None && (onGround != Tiles.None || obj != Tiles.None)) Count++;
        (ground[at], thing[at]) = (onGround, obj);
    }

    /// <summary>What it lays at a tile of its plot: a ground in place of the valley's own, and a thing; none of either for most.</summary>
    public (ushort Ground, ushort Object) At(int x, int y)
    {
        int at = (y - y0) * Plots.Size + x - x0;
        return (ground[at], thing[at]);
    }
}
