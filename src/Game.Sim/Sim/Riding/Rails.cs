// How rails lie (decision 0214): from the tiles alone, each by its neighbours, as fences join. A tile of rail runs toward every side where there is another; with one it runs straight, with none across. The client draws it by the same answer (TerrainPainter.Rails.cs), and a
// cart goes by it (Riding.cs).

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Rails
{
    /// <summary>The four ways, by number: east, south, west, north.</summary>
    public static readonly (int X, int Y)[] Ways = [(1, 0), (0, 1), (-1, 0), (0, -1)];

    /// <summary>True for a tile with rail on it and no rock.</summary>
    public static bool At(World world, int x, int y) => world.GetTile(TileLayer.Floor, x, y) == Tiles.Rail && !world.IsWall(x, y);

    /// <summary>Which sides of a tile have rail beside them, a bit to a way.</summary>
    public static int Joins(World world, int x, int y)
    {
        int joins = 0;
        for (int way = 0; way < 4; way++)
            if (At(world, x + Ways[way].X, y + Ways[way].Y)) joins |= 1 << way;
        return joins;
    }

    /// <summary>The sides a tile of rail runs to, a bit to a way: those with rail, or straight on from the only one, or across.</summary>
    public static int Runs(int joins) => joins switch
    {
        0 => 0b0101,
        0b0001 or 0b0100 => 0b0101,
        0b0010 or 0b1000 => 0b1010,
        _ => joins,
    };

    /// <summary>Which way one goes out of a tile who came into it going some way: straight on if the rail does, else round the corner, the side `leans` says if there are two; nothing where it ends. Never back.</summary>
    public static int? Out(World world, int x, int y, int way, int leans = -1)
    {
        int joins = Joins(world, x, y), back = (way + 2) & 3;
        bool Has(int k) => (joins >> k & 1) != 0;
        if (leans >= 0 && leans != back && leans != way && Has(leans)) return leans;
        if (Has(way)) return way;
        int left = (way + 3) & 3, right = (way + 1) & 3;
        return Has(right) ? right : Has(left) ? left : null;
    }

    /// <summary>How a cart that stands on a tile of rail is turned, in eighths of half a turn from one that stands on rails that run across: 0 across, 4 down, 2 and 6 on a corner.</summary>
    public static byte YawAt(World world, int x, int y) => Runs(Joins(world, x, y)) switch
    {
        0b1010 => 4,
        0b0011 or 0b1100 => 6,
        0b0110 or 0b1001 => 2,
        _ => 0,
    };
}
