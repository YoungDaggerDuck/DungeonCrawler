// How a door stands in what is round it (decision 0117): across the screen, seen from the front, or down it, seen end on; alone
// or as one half of a double door; and to which side an end-on one swings. ObjectArt.Doors.cs draws one. It reads the tiles
// within two of its own and no further, as every picture that a change repaints does (TerrainPainter.Reads).

using Game.Content;
using Game.Worlds;

namespace Game.Art;

public readonly record struct DoorShape
{
    /// <summary>True for a door in a wall that runs down the screen, seen end on.</summary>
    public bool EndOn { get; init; }

    /// <summary>For one seen from the front: 0 alone, 1 the left half of a double door, 2 the right.</summary>
    public int Half { get; init; }

    /// <summary>For one seen end on: true if it swings to the west, there being something in its way to the east.</summary>
    public bool West { get; init; }

    /// <summary>How many shapes there are.</summary>
    public const int Count = 6;

    public int Number => EndOn ? (West ? 4 : 3) : Half;

    public static DoorShape Of(int number) => number >= 3 ? new() { EndOn = true, West = number == 4 } : new() { Half = number };

    public static DoorShape At(World world, int x, int y)
    {
        int across = Holds(world, x - 1, y) + Holds(world, x + 1, y), down = Holds(world, x, y - 1) + Holds(world, x, y + 1);
        if (down > across) return new() { EndOn = true, West = Stands(world, x + 1, y) && !Stands(world, x - 1, y) };
        // Two side by side are a double door; three in a row are three doors.
        bool west = IsDoor(world, x - 1, y), east = IsDoor(world, x + 1, y);
        if (east && !west && !IsDoor(world, x + 2, y)) return new() { Half = 1 };
        if (west && !east && !IsDoor(world, x - 2, y)) return new() { Half = 2 };
        return default;
    }

    // A door hangs between walls, and beside another door.
    static int Holds(World world, int x, int y) => world.IsWall(x, y) || IsDoor(world, x, y) ? 1 : 0;

    static bool IsDoor(World world, int x, int y) => Tiles.IsDoor(world.GetTile(TileLayer.Object, x, y)) && !world.IsWall(x, y);

    static bool Stands(World world, int x, int y) => world.IsWall(x, y) || world.GetTile(TileLayer.Object, x, y) != Tiles.None;
}
