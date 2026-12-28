// A pass of generation (ChunkGen.cs): the rock round a place, where that is not the land's own (Content's Girdle, decision 0185): sandstone round an oasis. It comes after what is laid, and changes no tile that is; nor does it open or shut any: rock stays rock and
// ground stays ground, each of the other kind.
//
// How far a tile lies from what a structure writes is worked out once for each that has such rock, over its rectangle and as far round it as the rock goes, in thirds of a tile. A structure lies inside its plot by Plots.Reach, so that rock ends no farther than that
// past the plot's edge if it goes no farther than twice that from the structure (StructureRules says so).

using Engine;
using Game.Content;

namespace Game.Gen;

public static class Girdles
{
    /// <summary>The farthest such rock may go from its structure, in tiles.</summary>
    public const int Farthest = 2 * Plots.Reach;

    const int Straight = 3, Corner = 4;

    /// <summary>The rock round a place that a tile lies in, and how far it lies from that place, in tiles; none for a tile in no such rock.</summary>
    public static (GirdleRule Rule, double Far)? At(Plan plan, int x, int y)
    {
        if (!plan.Structures.AnyGirdle) return null;
        for (int py = Plots.Of(y - Plots.Reach); py <= Plots.Of(y + Plots.Reach); py++)
            for (int px = Plots.Of(x - Plots.Reach); px <= Plots.Of(x + Plots.Reach); px++)
            {
                IReadOnlyList<Laid> placed = plan.Plots.At(px, py).Placed;
                for (int i = 0; i < placed.Count; i++)
                {
                    if (plan.Structures.All[placed[i].Kind].Girdle is not { } girdle || !placed[i].Near(x, y, Farthest)) continue;
                    double far = placed[i].Girded(x, y) / (double)Straight, reach = girdle.Kind.Least + (girdle.Kind.Most - girdle.Kind.Least) * Noise.VNoise(x / 7.0, y / 7.0, plan.Seed ^ Parts.Girdles);
                    if (far <= reach) return (girdle, far);
                }
            }
        return null;
    }

    /// <summary>Gives a tile of the cave near a structure that has rock of its own round it that rock.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (cell.Laid || cell.Vale || cell.Biome.Zone == 0 || cell.Biome.Coast != 0 || plan.Rules.Biomes[cell.Biome.Biome].Open == null || At(plan, x, y) is not var (girdle, far)) return;
        if (cell.Wall != Tiles.None) (cell.Wall, cell.Ground) = (girdle.Wall, girdle.Ground);
        else if (cell.Ground != Tiles.None && !Tiles.NoFooting(cell.Ground))
        {
            // Along its walls, and here and there, the stone lies bare; else the wind has laid sand over it.
            cell.Ground = cell.Floor = far < 1.7 || Noise.VNoise(x / 4.0, y / 4.0, plan.Seed ^ Parts.GirdleFloors) > 0.56 ? girdle.Ground : girdle.Blown;
            cell.GroundState = 0;
        }
    }

    /// <summary>How far every tile of a rectangle grown by Farthest lies from what a structure writes in it, in thirds of a tile: a chamfer, two sweeps of it.</summary>
    internal static byte[] Around(Func<int, int, bool> writes, int width, int height)
    {
        int wide = width + 2 * Farthest, high = height + 2 * Farthest;
        const int most = 250;
        var far = new byte[wide * high];
        for (int j = 0; j < high; j++)
            for (int i = 0; i < wide; i++) far[j * wide + i] = i >= Farthest && j >= Farthest && i < Farthest + width && j < Farthest + height && writes(i - Farthest, j - Farthest) ? (byte)0 : (byte)most;
        for (int j = 0; j < high; j++)
            for (int i = 0; i < wide; i++)
            {
                int least = far[j * wide + i];
                if (i > 0) least = Math.Min(least, far[j * wide + i - 1] + Straight);
                if (j > 0) least = Math.Min(least, far[(j - 1) * wide + i] + Straight);
                if (i > 0 && j > 0) least = Math.Min(least, far[(j - 1) * wide + i - 1] + Corner);
                if (i < wide - 1 && j > 0) least = Math.Min(least, far[(j - 1) * wide + i + 1] + Corner);
                far[j * wide + i] = (byte)Math.Min(most, least);
            }
        for (int j = high - 1; j >= 0; j--)
            for (int i = wide - 1; i >= 0; i--)
            {
                int least = far[j * wide + i];
                if (i < wide - 1) least = Math.Min(least, far[j * wide + i + 1] + Straight);
                if (j < high - 1) least = Math.Min(least, far[(j + 1) * wide + i] + Straight);
                if (i < wide - 1 && j < high - 1) least = Math.Min(least, far[(j + 1) * wide + i + 1] + Corner);
                if (i > 0 && j < high - 1) least = Math.Min(least, far[(j + 1) * wide + i - 1] + Corner);
                far[j * wide + i] = (byte)Math.Min(most, least);
            }
        return far;
    }
}
