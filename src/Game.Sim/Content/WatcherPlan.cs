// The hall of the watchers (milestone 29, decision 0239; picture 122): a long hall of old stone, pillars down both its sides, six hooded figures behind them, and at its far end a chest. Its map, and where each of the six belongs.

namespace Game.Content;

public static class WatcherPlan
{
    public const int Wide = 16, High = 16;

    public static readonly string[] Rows =
    [
        "HHHHHHHHHHHHHHHH",
        "HvvvvvvvvvvvvvvH",
        "Hvvvvlv12vlvvvvH",
        "HvvIvvvvvvvvIvvH",
        "HvvvvvvvvxvvvvvH",
        "HvvvvvvvvvvvvvvH",
        "HvvIvvxvvvvvBvvH",
        "HvvvvlvvvvlvvsvH",
        "HvvvvvvvvvvvvvvH",
        "HvvIvvvvvxvvIvvH",
        "HvvvvvvvvvvvvvvH",
        "HvvvvvxvvvvvvvvH",
        "HpvIvlvvvvlvIvvH",
        "HHHHHHvvvvHHHHHH",
        "?????Hvv@vH?????",
        "?????Hvv+vH?????",
    ];

    /// <summary>How far the moss has grown on each of its tiles (StructureKind.Moss).</summary>
    public static readonly string[] Moss =
    [
        "................",
        "..............2.",
        "..............3.",
        "..............1.",
        "................",
        "................",
        ".2..............",
        ".43.............",
        ".542............",
        ".32.............",
        "..............2.",
        "............2453",
        "............1564",
        "................",
        "................",
        "................",
    ];

    /// <summary>The tiles inside its walls, and what of its way in belongs to it: none of them ever goes any farther.</summary>
    public static bool Within(int x, int y) => x is > 0 and < Wide - 1 && y is > 0 and < High - 3;

    /// <summary>Where each of them belongs, and which way it looks there: each behind its lamp, with its eyes on that; two and two, in the order they are woken, from the chest to the door.</summary>
    public static readonly (int X, int Y, SpotWay Looks)[] Posts =
    [
        (4, 2, SpotWay.East), (11, 2, SpotWay.West), (4, 7, SpotWay.East), (11, 7, SpotWay.West), (4, 12, SpotWay.East), (11, 12, SpotWay.West),
    ];

    /// <summary>The lamp of each of them, in the same order: its light is what wakes it.</summary>
    public static readonly (int X, int Y)[] Lamps = [(5, 2), (10, 2), (5, 7), (10, 7), (5, 12), (10, 12)];

    /// <summary>The chest's west half, in the hall.</summary>
    public const int ChestX = 7, ChestY = 2;
}
