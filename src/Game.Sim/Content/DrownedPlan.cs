// The drowned room (milestone 29, decision 0228; picture 115: "Pull the plug. The water sinks, ring by ring, and what lay under it is dry"): a hall with a basin in it, a ledge all round, and a post on the ledge with a chain on it. Its map; what lies under the water; and in which order the basin falls dry, which is one number for each of its pixels, so that the simulation and what is seen agree.

namespace Game.Content;

public static class DrownedPlan
{
    const int TS = 16;

    public const int Wide = 20, High = 17;

    public static readonly string[] Rows =
    [
        "HHHHHHHHHHHHHHHHHHHH",
        "HvvvvvvvxvvvvvvvvvvH",
        "HvvvvvvvvvvvvvvvxvvH",
        "HvvvvvvvvvvvvvvvvvvH",
        "HxvvvvvvvvvvvvvvvvvH",
        "HvvvvvvvvvvvvvvvvvvH",
        "HvvvvvvvvvvvvvvvvvvH",
        "HvvvvvvvvvvvvvvvvvxH",
        "HvvvvvvvvvvvvvvvvvvH",
        "HvvvvvvvvvvvvvvvvvvH",
        "HvvvvvvvvvvvvvvvvvvH",
        "HvvvvvvvvvvvvvvvvvvH",
        "HvvvvxvvvvvvvvvvvvvH",
        "HvvvvvvvvvvvvvvxvvvH",
        "HHHHHHHHvvvvHHHHHHHH",
        "???????Hvv@vH???????",
        "???????Hvv+vH???????",
    ];

    /// <summary>How far the moss has grown on each of its tiles (StructureKind.Moss).</summary>
    public static readonly string[] Moss =
    [
        "....................",
        ".5321...........134.",
        ".42..............24.",
        ".1................2.",
        "....................",
        "....................",
        "....................",
        "....................",
        "....................",
        ".1..................",
        ".2..................",
        ".3................2.",
        ".431.............34.",
        ".5532..........2455.",
        "....................",
        "....................",
        "....................",
    ];

    /// <summary>The corner of the basin on the map, how large it is, in tiles; and the post, by its tile. Over its first row one sees the wall at its far side (decision 0243): nobody walks there.</summary>
    public const int BasinX = 3, BasinY = 3, BasinWide = 14, BasinHigh = 9, PostX = 13, PostY = 12;

    /// <summary>How high that wall is, and how high the water stands in it when it is full, in art pixels.</summary>
    public const int FaceHigh = TS, Deep = 13;

    /// <summary>The middle of the drain, in art pixels from the basin's corner.</summary>
    public const double DrainX = BasinWide * TS / 2.0, DrainY = FaceHigh + (BasinHigh * TS - FaceHigh) / 2.0;

    /// <summary>The chest under the water, over two tiles, by the western of them.</summary>
    public const int ChestX = 9, ChestY = 4;

    /// <summary>What else lies under it and breaks, a tile each; the name of its tile.</summary>
    public static readonly (string Tile, int X, int Y)[] Pots = [("pot-tall", 4, 4), ("pot-small", 5, 4), ("pot-wide", 15, 4), ("pot-small", 16, 5), ("pot-small", 3, 10), ("pot-tall", 16, 10)];

    /// <summary>Where coins lie in it, the first time; and where fish are left, once a day.</summary>
    public static readonly (int X, int Y)[] Coins = [(11, 6), (15, 7), (5, 9), (12, 10), (7, 6)], Fish = [(6, 5), (13, 9), (9, 10), (5, 7)];

    /// <summary>Where a puddle slime lies among the puddles.</summary>
    public static readonly (int X, int Y)[] Slimes = [(6, 8), (13, 6)];

    /// <summary>What is laid tile by tile: the water, whose state says which tile of the floor's picture is under it; four pillars that stand in it; and what gives a little light round it.</summary>
    public static (string Tile, (int X, int Y, int State)[] At)[] Sets =>
    [
        ("drowned-water", [.. Enumerable.Range(0, BasinWide * BasinHigh).Select(static k => (BasinX + k % BasinWide, BasinY + k / BasinWide, k))]),
        ("temple-pillar", [(2, 4, 0), (17, 4, 0), (2, 11, 0), (17, 11, 0)]), ("drowned-post", [(PostX, PostY, 0)]),
        ("glowcap", [(1, 1, 0), (18, 13, 0)]), ("pale-lily", [(2, 13, 0), (18, 2, 0), (1, 11, 0)]), ("fern", [(1, 12, 0), (17, 13, 0), (18, 1, 0)]),
    ];

    /// <summary>How full it is when a pixel falls dry: from the rim in to the drain, by no straight line. All of it lies under water while it is Full.</summary>
    public const double Full = 1.18;

    // While more than this is in it, it only sinks, and one sees that at the walls; the last of it is a film that runs together to the drain.
    const double Last = 0.30;

    /// <summary>How high the water stands with so much in it, from 1 to none, in art pixels: nothing once only a film is left; and how far that film reaches (Order).</summary>
    public static double Height(double level) => Math.Max(0, level - Last) / (1 - Last) * Deep;
    public static double Film(double level) => Math.Min(1, level / Last) * Full;

    public static double Order(double x, double y)
    {
        double ax = Math.Abs(x - DrainX) / DrainX, ay = Math.Abs(y - DrainY) / (BasinHigh * TS - DrainY), e = Math.Max(ax, ay), h = Math.Sqrt(ax * ax + ay * ay);
        // (Never under nothing: with no water left there is none, in the drain either.)
        return Math.Max(0.004, 0.94 * (0.62 * e + 0.36 * h) + 0.16 * (Rough(x, y, 15, 0x9E61) - 0.5) + 0.05 * (Rough(x, y, 6, 0x9E62) - 0.5));
    }

    /// <summary>Rough from place to place, from 0 to 1, with no step in it: how many pixels from one hill of it to the next.</summary>
    public static double Rough(double x, double y, double across, int salt)
    {
        double u = x / across + 40, v = y / across + 40;
        int i = (int)u, j = (int)v;
        (u, v) = (u - i, v - j);
        (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
        double a = Engine.Hash.Hash2(i, j, salt), b = Engine.Hash.Hash2(i + 1, j, salt), c = Engine.Hash.Hash2(i, j + 1, salt), d = Engine.Hash.Hash2(i + 1, j + 1, salt);
        return (a + (b - a) * u) * (1 - v) + (c + (d - c) * u) * v;
    }

    /// <summary>When each of its tiles falls dry, by its middle; below nothing for those of its first row, which never do.</summary>
    public static readonly double[] TileOrder = [.. Enumerable.Range(0, BasinWide * BasinHigh).Select(static k => k < BasinWide ? -1 : Order((k % BasinWide + 0.5) * TS, (k / BasinWide + 0.5) * TS))];

    /// <summary>The tile that falls dry last.</summary>
    public static readonly int LastTile = Array.IndexOf(TileOrder, TileOrder.Where(static o => o > 0).Min());

    /// <summary>True on the map inside the hall, the basin and the ledge.</summary>
    public static bool Within(int x, int y) => x > 0 && y > 0 && x < Wide - 1 && y < High - 3;
}
