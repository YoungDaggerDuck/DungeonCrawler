// A pass of generation (ChunkGen.cs): the rock round a place, where that is not the land's own (Content's Girdle, decisions 0185 and 0202): sandstone round an oasis, rock under grass round a meadow, a grove or a pond and along a green valley. It
// comes after what is laid, and changes no tile that is; nor does it open or shut any: rock stays rock and ground stays ground, each of the other kind, or only the rock where its line names no ground.
//
// How far a tile lies from what a structure writes is worked out once for each that has such rock, over its rectangle and as far round it as the rock goes, in thirds of a tile. A structure lies inside its plot by Plots.Reach, so that rock ends no farther than that
// past the plot's edge if it goes no farther than twice that from the structure (StructureRules says so). How far one lies from a valley the valleys tell (Vales.Past). A structure's rock comes before a valley's.

using Engine;
using Game.Content;

namespace Game.Gen;

public static class Girdles
{
    /// <summary>The farthest such rock may go from its structure, in tiles.</summary>
    public const int Farthest = 2 * Plots.Reach;

    const int Straight = 3, Corner = 4;

    /// <summary>The rock round a place that a tile lies in, and how far it lies from that place, in tiles; none for a tile in no such rock.</summary>
    public static (GirdleRule Rule, double Far)? At(Plan plan, int x, int y) => At(plan, plan.Map.At(x, y), x, y);

    static (GirdleRule Rule, double Far)? At(Plan plan, in BiomeAt biome, int x, int y)
    {
        if (plan.Structures.AnyGirdle)
        {
            if (biome.Zone == 0)
            {
                if (Of(plan, plan.Placed, x, y) is { } near) return near;
            }
            else
                for (int py = Plots.Of(y - Plots.Reach); py <= Plots.Of(y + Plots.Reach); py++)
                    for (int px = Plots.Of(x - Plots.Reach); px <= Plots.Of(x + Plots.Reach); px++)
                        if (Of(plan, plan.Plots.At(px, py).Placed, x, y) is { } near) return near;
        }
        if (biome.Zone == 0 || plan.Vales is not { } vales || plan.Rules.Biomes[biome.Biome].Vale is not { Girdle: { } along } vale) return null;
        return vales.Past(vale, x, y) is { } past && past <= Reach(plan, along, x, y) ? (along, past) : null;
    }

    // The same of a list of structures: the first whose rock goes as far as the tile.
    static (GirdleRule Rule, double Far)? Of(Plan plan, IReadOnlyList<Laid> placed, int x, int y)
    {
        for (int i = 0; i < placed.Count; i++)
        {
            if (plan.Structures.All[placed[i].Kind].Girdle is not { } girdle || !placed[i].Near(x, y, Farthest)) continue;
            double far = placed[i].Girded(x, y) / (double)Straight;
            if (far <= Reach(plan, girdle, x, y)) return (girdle, far);
        }
        return null;
    }

    // How far such rock goes at a place: from its least to its most, by a soft field.
    static double Reach(Plan plan, GirdleRule girdle, int x, int y) => girdle.Kind.Least + (girdle.Kind.Most - girdle.Kind.Least) * Noise.VNoise(x / 7.0, y / 7.0, plan.Seed ^ Parts.Girdles);

    /// <summary>How far in from its outer edge what is open lies under the fringe of such rock (Girdle.Fringe), in tiles.</summary>
    const double FringeDeep = 1.5;

    /// <summary>Gives a tile of the cave near a place that has rock of its own round it that rock.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        if (cell.Laid || cell.Vale || cell.Biome.Coast != 0 || plan.Rules.Biomes[cell.Biome.Biome].Open == null || At(plan, cell.Biome, x, y) is not var (girdle, far)) return;
        if (cell.Wall != Tiles.None) (cell.Wall, cell.Ground) = (girdle.Wall, girdle.Under);
        else if (girdle.Floor != Tiles.None && cell.Ground != Tiles.None && !Tiles.NoFooting(cell.Ground))
        {
            // Along its walls, and here and there, the stone may lie bare; else what the place has round it, the wind's sand or its grass, which thins out under the roof.
            bool bare = girdle.Kind.Bares && (far < 1.7 || Noise.VNoise(x / 4.0, y / 4.0, plan.Seed ^ Parts.GirdleFloors) > 0.56);
            cell.Ground = cell.Floor = bare ? girdle.Under : far > Reach(plan, girdle, x, y) - FringeDeep ? girdle.Fringe : girdle.Floor;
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
