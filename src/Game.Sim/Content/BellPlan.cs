// The place of the great bell (decision 0234; Game.Sim's Sites.Bell.cs): a round room in the rock, old paving in the middle of it gone to pieces, and the bell over it. What it is for one hears when one pulls the rope.

namespace Game.Content;

public static class BellPlan
{
    /// <summary>The tile the bell hangs over.</summary>
    public const int BellX = 9, BellY = 6;

    public static readonly string[] Rows =
    [
        "??????WWWWWWW??????",
        "???WWWWGGGGGWWWW???",
        "??WWGLGGGGGGGLGWW??",
        "?WWGIGGvvvvvGGIGWW?",
        "?WGGGvvvxvvvvvGGGW?",
        "WWGGvvvvvvvvvvvGGWW",
        "WLGGvxvvvvvvvvvGGLW",
        "WGGGvvvvvvvvvxvGGGW",
        "WWGGvvvvvvvvvvvGGWW",
        "?WGGGvvvvvvxvvGGGW?",
        "?WWGBGGvvvvvGGIGWW?",
        "??WWGLGGGGGGGLGWW??",
        "???WWWWGG@GGWWWW???",
        "??????WWG+GWW??????",
    ];

    public static readonly string[] Moss =
    [
        "...................",
        ".......553.........",
        "....54.............",
        "...................",
        "..............34...",
        "..4............55..",
        ".55................",
        ".4.................",
        "...................",
        "................4..",
        "..............55...",
        "....454............",
        "...................",
        "...................",
    ];

    public static (string Tile, (int X, int Y, int State)[] At)[] Sets =>
    [
        ("great-bell", [(BellX, BellY, 0)]), ("great-bell-side", [(BellX - 1, BellY, 0), (BellX + 1, BellY, 0)]),
        // (Somebody still sets lights at its foot; without them one hardly saw it.)
        ("hermit-candles", [(BellX - 2, BellY + 1, 0), (BellX + 2, BellY + 1, 0), (BellX + 3, BellY - 1, 0)]),
    ];
}
