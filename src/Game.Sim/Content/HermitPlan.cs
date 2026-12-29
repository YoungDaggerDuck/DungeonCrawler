// The hermit's hollow (milestone 29, decision 0215; picture 114, which the owner chose on 29 December 2026): a timber house of one room in the moss, with a bed, books and a stove; a kettle outside, and mushrooms behind a wattle fence. It is laid whole, and he goes
// about in it between the places below (Game.Sim's Hermit).

namespace Game.Content;

public static class HermitPlan
{
    public const int Wide = 20, High = 13;

    /// <summary>Its rows, the northmost first. H timber wall, i oak boards, D his door, w wattle fence, m mushrooms, c a glowcap, F a fern, n moss, a amber caps, x and y a log to sit by, K the kettle, T a torch.</summary>
    public static readonly string[] Rows =
    [
        "????WWWWWWWWWWWW????",
        "??WWWHHHHHHHHHHWWW??",
        "?WWWWHiiiiiiiiHWWWW?",
        "?WWGFHiiiiiiiiHcGWWW",
        "WWcGGHiiiiiiiiHGmGWW",
        "WGFnGHiiiiiiiiHGGFcW",
        "WGGGGHHHHDHHHHHGGGGW",
        "WGGGGGGGTG@wwwwwwGGW",
        "+GGGGGGGGGGmmcmmwGG+",
        "WmGGKGGGGGGGGGGGwGnW",
        "WWFGGGxyGGFwwwwwwcWW",
        "?WWcaGGGGcGGnGmFWWW?",
        "??WWWWWWWW+WWWWWWW??",
    ];

    /// <summary>What stands in his house, tile by tile, and which part of it each tile has.</summary>
    public static readonly (string Tile, (int X, int Y, int State)[] At)[] Sets =
    [
        ("hermit-stove", [(6, 2, 0)]), ("hermit-books", [(7, 2, 0), (8, 2, 1)]), ("hermit-candles", [(9, 2, 0)]), ("hermit-desk", [(10, 2, 0), (11, 2, 1)]),
        ("hermit-bed", [(12, 4, 0), (13, 4, 1), (12, 3, 2), (13, 3, 3), (12, 2, 4), (13, 2, 5)]), ("hermit-rug", [(8, 3, 0), (9, 3, 1), (10, 3, 2), (8, 4, 3), (9, 4, 4), (10, 4, 5)]), ("hermit-sack", [(6, 5, 0)]),
    ];

    /// <summary>Where his kettle stands, and where the door is, in tiles from the corner.</summary>
    public static readonly (int X, int Y) KettleAt = (4, 9), DoorAt = (9, 6);

    /// <summary>The places he can be at: the kettle first, and the stove, where he sleeps, last.</summary>
    public static readonly HermitSpot[] Spots =
    [
        new(72, 141, SpotWay.South, HermitAct.Stirs), new(177, 57, SpotWay.North, HermitAct.Writes), new(128, 57, SpotWay.North, HermitAct.Reads), new(216, 153, SpotWay.North, HermitAct.Weeds),
        new(184, 153, SpotWay.North, HermitAct.Weeds), new(152, 124, SpotWay.South, HermitAct.Looks), new(120, 62, SpotWay.South, HermitAct.Sleeps),
    ];

    /// <summary>From which hour he sleeps, and until which.</summary>
    public const double ToBed = 22, Up = 6.5;
}
