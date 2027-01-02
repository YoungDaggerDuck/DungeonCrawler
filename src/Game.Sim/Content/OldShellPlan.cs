// The hollow an old shell sleeps in (milestone 29, decision 0229): a round room in the mossy rock, mushrooms all round, and in its middle a hill that is none. Its map.

namespace Game.Content;

public static class OldShellPlan
{
    public const int Wide = 18, High = 14;

    /// <summary>The middle of what sleeps there, by the corner of a tile: it lies on four tiles across and two down.</summary>
    public const int MiddleX = 9, MiddleY = 6;

    public static readonly string[] Rows =
    [
        "?????WWWWWWWW?????",
        "???WWGGGGGGGGWW???",
        "??WGGGGGGGGGGGGW??",
        "?WGGGGGGGGGGGGGGW?",
        "WGGGGGGGGGGGGGGGGW",
        "WGGGGGGGGGGGGGGGGW",
        "WGGGGGGGGGGGGGGGGW",
        "WGGGGGGGGGGGGGGGGW",
        "?WGGGGGGGGGGGGGGW?",
        "??WGGGGGGGGGGGGW??",
        "???WWGGGGGGGGWW???",
        "?????WWGGGGWW?????",
        "??????WG@GGW??????",
        "??????WGG+GW??????",
    ];

    public static (string Tile, (int X, int Y, int State)[] At)[] Sets =>
    [
        ("old-shell-side", [.. from y in Enumerable.Range(MiddleY - 1, 2) from x in Enumerable.Range(MiddleX - 2, 4) select (x, y, 0)]),
        // What it likes, and what one can feed it.
        ("mushrooms", [(4, 3, 0), (13, 4, 0), (3, 7, 0), (14, 8, 0), (6, 10, 0), (11, 2, 0)]), ("glowcap", [(2, 5, 0), (15, 6, 0), (6, 1, 0), (12, 10, 0)]),
        ("fern", [(3, 5, 0), (14, 3, 0), (5, 9, 0), (12, 1, 0), (4, 8, 0), (15, 5, 0)]), ("loose-stones", [(10, 9, 0), (6, 3, 0)]),
    ];
}
