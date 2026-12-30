// The place of five fires (milestone 29, decision 0240; picture 121): a round hall of old stone with five bowls of coals about a chest that nobody can force. Its map; where the fires stand; and what comes out of each as it is lit, by how many burn then.

namespace Game.Content;

public static class VigilPlan
{
    public const int Wide = 25, High = 18;

    /// <summary>The chest's tile, in the middle of what is cut into the floor.</summary>
    public const int MiddleX = 12, MiddleY = 8;

    /// <summary>How many tiles across and down that is (tools/mockups/vigil.py).</summary>
    public const int RingAcross = 15, RingDown = 11;

    public static readonly string[] Rows =
    [
        "????????HHHHHHHHH????????",
        "?????HHHHvvvvvvvHHHH?????",
        "????HHvvIvvvvvvvIvvHH????",
        "??HHHvvvvvvvvvvvvvvvHHH??",
        "??HvvBvvvvvvvvvvvvvIvvH??",
        "?HHvvvvvvvvvvvvvvvvvvvHH?",
        "?HvvvvvvvvvvvvvvvvvvvvvH?",
        "?HvvvvvvvvvvvvvvvvvvvvvH?",
        "?HvvvvvvvvvvvvvvvvvvvvvH?",
        "?HvvvvvvvvvvvvvvvvvvvvvH?",
        "?HvxvvvvvvvvvvvvvvvvvvvH?",
        "?HHvvvvvvvvvvvvvvvvvvvHH?",
        "??HvIvvvvvvvvvvvvvvvBvH??",
        "??HHHvvvvvvvvvvvvvvvHHH??",
        "????HHvvsvvvvvvvvxvHH????",
        "?????HHHHvvvvvvvHHHH?????",
        "????????HHHv@vHHH????????",
        "??????????Hv+vH??????????",
    ];

    /// <summary>How far the moss has grown on each of its tiles (StructureKind.Moss): along its walls, away from where the fires were.</summary>
    public static readonly string[] Moss =
    [
        ".........................",
        ".........5321............",
        "......54.................",
        ".....53............3.....",
        "...54...............44...",
        "...4.................55..",
        "..3...................4..",
        "......................2..",
        ".........................",
        "..2......................",
        "..4......................",
        "...53................2...",
        "...5................54...",
        ".....42............45....",
        "......5...........4......",
        ".........25....33........",
        ".........................",
        ".........................",
    ];

    /// <summary>The five bowls, from the one at the back and round with the sun: tiles of the map.</summary>
    public static readonly (int X, int Y)[] Fires = [(12, 4), (18, 7), (16, 12), (8, 12), (6, 7)];

    /// <summary>The five waves, each another kind of fight: three that go straight for one; a pack that rings one in, and a stone in the middle of it; some that go off, and some that bite between them; people who work together, two of them from far off; and the worst there is.</summary>
    public static readonly (string Creature, int Count)[][] Waves =
    [
        [("mossback", 3)],
        [("plateback", 7), ("stoneback", 1)],
        [("cinderback", 3), ("ember-slime", 4)],
        [("raven-brute", 1), ("raven-thief", 3), ("raven-bowman", 2)],
        [("raven-captain", 1), ("scorchback", 2), ("raven-bowman", 1), ("ember-slime", 3)],
    ];

    /// <summary>What is laid tile by tile: the bowls, the chest and what stands beside it, and the ground with the rings in it, each with which part of them it is.</summary>
    public static (string Tile, (int X, int Y, int State)[] At)[] Sets =>
    [
        ("brazier", [.. Fires.Select(static f => (f.X, f.Y, 0))]), ("vigil-chest", [(MiddleX, MiddleY, 0)]), ("vigil-chest-side", [(MiddleX - 1, MiddleY, 0), (MiddleX + 1, MiddleY, 0)]),
        ("vigil-ring", [.. Enumerable.Range(0, RingAcross * RingDown).Select(static k => (MiddleX - RingAcross / 2 + k % RingAcross, MiddleY - RingDown / 2 + k / RingAcross, k)).Where(static p => Rows[p.Item2][p.Item1] is 'v' or 'x')]),
    ];

    /// <summary>True inside its walls.</summary>
    public static bool Within(int x, int y) => x >= 0 && y >= 0 && x < Wide && y < High - 2 && Rows[y][x] is not ('H' or '?');
}
