// The hall of the watchers (milestone 29, decision 0219; picture 122): a long hall of old stone, pillars down both its sides, six hooded figures behind them, and at its far end a chest. Its map, and where each of the six belongs.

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

    /// <summary>Where each of them belongs, and which way it looks there: along both sides, behind the pillars.</summary>
    public static readonly (int X, int Y, SpotWay Looks)[] Posts =
    [
        (1, 4, SpotWay.East), (14, 4, SpotWay.West), (1, 7, SpotWay.East), (14, 8, SpotWay.West), (1, 10, SpotWay.East), (14, 10, SpotWay.West),
    ];

    /// <summary>The lamps, in the order they go out once the chest is open: from the far end to the way out.</summary>
    public static readonly (int X, int Y)[] Lamps = [(5, 2), (10, 2), (5, 7), (10, 7), (5, 12), (10, 12)];

    /// <summary>The chest's west half, in the hall.</summary>
    public const int ChestX = 7, ChestY = 2;
}
