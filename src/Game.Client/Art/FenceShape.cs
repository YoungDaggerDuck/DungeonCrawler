// The shape a fence takes from what stands round it (decision 0110): which of its sides it joins, whether it goes without a
// post, and how far off the next posts across the screen are. ObjectArt.Fences.cs draws one; TerrainPainter.Fences.cs casts
// its shadow. It reads the tiles within two of its own and no further, as every picture of the terrain does
// (TerrainPainter.Reads), so a change repaints it.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Art;

public readonly record struct FenceShape
{
    /// <summary>The sides it joins.</summary>
    public bool North { get; init; }
    public bool East { get; init; }
    public bool South { get; init; }
    public bool West { get; init; }

    /// <summary>True for a tile of a straight run that has no post.</summary>
    public bool Bare { get; init; }

    /// <summary>True on an odd tile across the screen: the boards and the weave run on over two tiles. Of a palisade, on every second tile whichever way it runs.</summary>
    public bool Odd { get; init; }

    /// <summary>How many tiles off the next post west and east is: one or two. Asked only of a kind with crosses.</summary>
    public int WestSpan { get; init; }
    public int EastSpan { get; init; }

    /// <summary>How many shapes there are.</summary>
    public const int Count = 256;

    /// <summary>The number of its picture. 0 is a post alone.</summary>
    public int Number => (North ? 1 : 0) | (East ? 2 : 0) | (South ? 4 : 0) | (West ? 8 : 0) | (Bare ? 16 : 0) | (Odd ? 32 : 0) | (WestSpan == 2 ? 64 : 0) | (EastSpan == 2 ? 128 : 0);

    public static FenceShape Of(int number) => new()
    {
        North = (number & 1) != 0, East = (number & 2) != 0, South = (number & 4) != 0, West = (number & 8) != 0,
        Bare = (number & 16) != 0, Odd = (number & 32) != 0, WestSpan = (number & 64) != 0 ? 2 : 1, EastSpan = (number & 128) != 0 ? 2 : 1,
    };

    /// <summary>The shape of the fence of a kind at a place.</summary>
    public static FenceShape At(World world, ushort kind, int x, int y)
    {
        FenceShape shape = Sides(world, kind, x, y);
        if (kind != Tiles.Fence) return shape;
        // The ranch's crosses run from post to post, so each half of one knows how far off the other post is.
        return shape with
        {
            WestSpan = shape.West && !shape.Bare && Is(world, kind, x - 1, y) && Sides(world, kind, x - 1, y).Bare ? 2 : 1,
            EastSpan = shape.East && !shape.Bare && Is(world, kind, x + 1, y) && Sides(world, kind, x + 1, y).Bare ? 2 : 1,
        };
    }

    /// <summary>The sides it joins and whether it is bare: from the tiles beside it alone.</summary>
    public static FenceShape Sides(World world, ushort kind, int x, int y)
    {
        bool north = Joined(world, x, y - 1), east = Joined(world, x + 1, y), south = Joined(world, x, y + 1), west = Joined(world, x - 1, y);
        bool across = east && west && !north && !south && Is(world, kind, x - 1, y) && Is(world, kind, x + 1, y);
        bool down = north && south && !east && !west && Is(world, kind, x, y - 1) && Is(world, kind, x, y + 1);
        bool bare = kind == Tiles.Fence ? (across && (x & 1) != 0) || (down && Num.FloorMod(y, 3) != 0) : across || down;
        return new() { North = north, East = east, South = south, West = west, Bare = bare, Odd = kind == Tiles.Palisade ? ((x + y) & 1) != 0 : (east || west) && (x & 1) != 0, WestSpan = 1, EastSpan = 1 };
    }

    static bool Is(World world, ushort kind, int x, int y) => world.GetTile(TileLayer.Object, x, y) == kind && !world.IsWall(x, y);

    /// <summary>True if a fence beside this place joins what is here: another fence, or a wall.</summary>
    static bool Joined(World world, int x, int y)
    {
        if (world.ChunkAt(x, y) == null) return false;
        if (world.IsWall(x, y)) return true;
        return Tiles.Of(world.GetTile(TileLayer.Object, x, y)).Joins;
    }
}
