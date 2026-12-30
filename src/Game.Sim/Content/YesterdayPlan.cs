// The house of yesterday (milestone 29, decision 0227; picture 121, film 128): a hall in ruins, and on a stone in it a lantern in whose light the hall is as it once was: a fire on the hearth, food on the tables, people dancing. And a room beside it that is nothing but rubble now. Its map as it is, where everything stands in it, and who was there.
//
// What stands in the hall stands at the same places in both: whoever walks there walks round the same things in the ruin and at the feast. Places are art pixels from the corner of the map.

namespace Game.Content;

public static class YesterdayPlan
{
    const int TS = 16;

    public const int Wide = 30, High = 17;

    public static readonly string[] Rows =
    [
        "HHHHHHHHHHHHHHHHHHHHHHHHH?????",
        "HvvvvvvvvvvvvvvvvvvvxvvvH?????",
        "HvvvvvvvvvvvvvvvvvvvvvvvH?????",
        "HvvvvvvxvvvvvvvvvvvvvvvvH?????",
        "HvvvvvvvvvvvvvvvvvvvvvvvHHHHHH",
        "HvxvvvvvvvvvvvvvvvvvvvvvHvvvvH",
        "HvvvvvvvvvvvvvvvxvvvvvvvHvvvvH",
        "HvvvvvvvvvvvvvvvvvvvvvvvvvvvvH",
        "HvvvvvvvvvvvxvvvvvvvvvvvvvvvvH",
        "HvvvvvvvvvvvvvvvvvvvvvvvHvvvvH",
        "HvvvvvxvvvvvvvvvvvvvvvvvHHHHHH",
        "HvvvvvvvvvvvvvvvvvvvvxvvH?????",
        "HvvvvvvvvvvvvvvvvvvvvvvvH?????",
        "HvvvvvvvvvvvvvvxvvvvvvvvH?????",
        "HHHHHHHHHHHvvvHHHHHHHHHHH?????",
        "??????????Hv@vH???????????????",
        "??????????Hv+vH???????????????",
    ];

    /// <summary>How far the moss has grown on each of its tiles (StructureKind.Moss).</summary>
    public static readonly string[] Moss =
    [
        "..............................",
        ".4............................",
        ".53.....................5.....",
        ".2.....................54.....",
        ".........21............3......",
        "........132...................",
        ".........2....................",
        "..............................",
        ".3...............12...........",
        ".53.............1431..........",
        ".554.............22...........",
        ".45....................2......",
        ".3....................345.....",
        "......12..............4555....",
        "..............................",
        "..............................",
        "..............................",
    ];

    /// <summary>What stands there, in the order of its pictures (tools/mockups/yesterday.py): which, and where its foot is; what lies flat or hangs on the wall stops nobody.</summary>
    public static readonly (int What, int X, int Y)[] Things =
    [
        (0, 12 * TS + 8, 3 * TS), (1, 3 * TS + 4, 3 * TS), (2, 6 * TS + 8, 3 * TS), (3, 19 * TS + 8, 3 * TS), (4, TS + 8, 5 * TS), (4, 23 * TS + 8, 5 * TS), (4, TS + 8, 13 * TS), (4, 23 * TS + 8, 13 * TS),
        (5, 7 * TS, 8 * TS), (6, 7 * TS, 9 * TS - 3), (7, 5 * TS + 8, 13 * TS), (8, 21 * TS, 13 * TS - 1), (9, 21 * TS, 7 * TS), (10, 17 * TS + 2, 11 * TS + 6), (11, 9 * TS, TS + 1), (12, 16 * TS, TS + 1), (13, 22 * TS + 10, 3 * TS),
    ];

    /// <summary>Which of its pictures lies flat on the floor, and from which on they hang on the wall.</summary>
    public const int Carpet = 10, OnTheWall = 11, Hearth = 0;

    /// <summary>The tiles that all that stands there takes up: nobody walks through a table, laid or fallen in.</summary>
    static readonly (int X0, int Y0, int X1, int Y1)[] taken =
    [
        (10, 1, 14, 2), (2, 1, 4, 2), (6, 2, 6, 2), (18, 1, 20, 2), (1, 4, 1, 4), (23, 4, 23, 4), (1, 12, 1, 12), (23, 12, 23, 12), (4, 6, 9, 7), (5, 8, 9, 8), (4, 11, 7, 12), (20, 11, 21, 12), (20, 6, 21, 6), (21, 1, 23, 2),
    ];

    // What has grown there since: it is in nobody's way, and is not there in the light.
    static readonly (string Tile, (int X, int Y, int State)[] At)[] grown =
    [
        ("pale-lily", [(1, 13, 0), (2, 10, 0), (22, 9, 0), (23, 13, 0), (9, 3, 0), (15, 13, 0)]), ("fern", [(2, 9, 0), (22, 13, 0), (16, 4, 0), (3, 4, 0), (10, 13, 0)]), ("mushrooms", [(23, 10, 0), (8, 4, 0)]),
    ];

    /// <summary>The stone with the lantern on it, and the chest of the room beside the hall, two tiles broad, by the western of them.</summary>
    public const int PlinthX = 12, PlinthY = 11, ChestX = 26, ChestY = 6;

    /// <summary>What is rubble now, and was open: the way into that room, and all of it.</summary>
    public static readonly (int X, int Y)[] Rubble = [(24, 7), (24, 8), .. Enumerable.Range(0, 20).Select(static k => (25 + k % 4, 5 + k / 4))];

    /// <summary>What stood on a tile of that room in the light: the chest over two of them, or nothing.</summary>
    public static ushort Then(int x, int y) => y != ChestY ? Tiles.None : x == ChestX ? Tiles.YesterChest : x == ChestX + 1 ? Tiles.YesterThing : Tiles.None;

    /// <summary>What is laid tile by tile.</summary>
    public static (string Tile, (int X, int Y, int State)[] At)[] Sets =>
    [
        ("yester-thing", [.. taken.SelectMany(static t => from y in Enumerable.Range(t.Y0, t.Y1 - t.Y0 + 1) from x in Enumerable.Range(t.X0, t.X1 - t.X0 + 1) select (x, y, 0))]),
        ("yester-plinth", [(PlinthX, PlinthY, 0)]), ("yester-rubble", [.. Rubble.Select(static r => (r.X, r.Y, 0))]), .. grown,
    ];

    /// <summary>True where something has grown there since.</summary>
    public static bool IsGrown(int x, int y) => grown.Any(g => g.At.Contains((x, y, 0)));

    /// <summary>Who was there that evening: what they do, where, and which way they look.</summary>
    public static readonly (Folk Who, YesterDoing Does, int X, int Y, SpotWay Way)[] Guests =
    [
        (Folk.Ebbe, YesterDoing.Plays, 17 * TS, 6 * TS, SpotWay.South), (Folk.Signe, YesterDoing.Sits, 5 * TS, 6 * TS + 12, SpotWay.South), (Folk.Balder, YesterDoing.Sits, 7 * TS, 6 * TS + 12, SpotWay.South), (Folk.Nanna, YesterDoing.Sits, 9 * TS, 6 * TS + 12, SpotWay.South),
        (Folk.Theo, YesterDoing.Sits, 4 * TS + 10, 11 * TS + 12, SpotWay.South), (Folk.Bo, YesterDoing.Sits, 6 * TS + 10, 11 * TS + 12, SpotWay.South), (Folk.Ida, YesterDoing.Dances, 15 * TS + 6, 10 * TS + 6, SpotWay.East), (Folk.Emil, YesterDoing.Dances, 17 * TS + 6, 10 * TS + 6, SpotWay.West),
        (Folk.Rosa, YesterDoing.Dances, 19 * TS + 8, 11 * TS, SpotWay.South), (Folk.Magnus, YesterDoing.Talks, 19 * TS + 2, 7 * TS, SpotWay.East), (Folk.Freja, YesterDoing.Talks, 22 * TS + 14, 7 * TS, SpotWay.West), (Folk.Yrsa, YesterDoing.Chair, 21 * TS, 12 * TS + 12, SpotWay.South),
        (Folk.Liv, YesterDoing.Runs, 12 * TS, 9 * TS, SpotWay.East), (Folk.Viggo, YesterDoing.Warms, 15 * TS + 6, 3 * TS + 10, SpotWay.North),
    ];

    /// <summary>True inside its walls, the room beside it too.</summary>
    public static bool Within(int x, int y) => x > 0 && y > 0 && x < Wide - 1 && y < High - 3 && Rows[y][x] is not ('H' or '?');
}
