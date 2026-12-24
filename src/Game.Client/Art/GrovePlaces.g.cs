// Written by tools/mockups/export_grove.py from the mock-up the owner approved (23 December 2026). Never edited by hand: change the
// mock-ups and run the script again. Rendering/Scene.Grove.cs uses it.

namespace Game.Art;

static class GrovePlaces
{
    /// <summary>The cords of paper lanterns: from where to where, how far one sags, the line it hangs over; and where on it which lanterns hang.</summary>
    public static readonly (int X0, int Y0, int X1, int Y1, int Sag, int Line, (int X, int Y, int Kind)[] Hangs)[] Cords =
    [
        (528, 703, 656, 703, 13, 774, [(540, 709, 2), (561, 714, 0), (582, 717, 1), (602, 717, 2), (623, 714, 0), (644, 709, 1)]),
        (694, 286, 810, 162, 18, 266, [(702, 283, 1), (717, 274, 2), (731, 263, 0), (745, 250, 1), (759, 235, 2), (773, 218, 0), (787, 199, 1), (802, 177, 2)]),
        (836, 142, 902, 126, 8, 192, [(869, 143, 1), (890, 135, 2)]),
        (302, 344, 376, 364, 9, 414, [(316, 354, 1), (339, 364, 2), (362, 367, 0)]),
        (376, 364, 458, 398, 10, 448, [(388, 375, 0), (407, 387, 1), (427, 395, 2), (446, 399, 0)]),
    ];

    /// <summary>The lanterns under the old cherry: where each thread comes out of its crown, how long it is, which lantern.</summary>
    public static readonly (int X, int Y, int Long, int Kind)[] Hung = [(506, 304, 25, 1), (536, 302, 30, 0), (644, 295, 36, 2), (676, 295, 32, 1), (562, 298, 26, 2), (620, 303, 22, 0)];

    /// <summary>The two by his door.</summary>
    public static readonly (int X, int Y, int Kind)[] Eaves = [(201, 350, 1), (247, 350, 0)];

    /// <summary>The lights on the water, and which kind each is.</summary>
    public static readonly (int X, int Y, int Kind)[] Boats = [(812, 444, 0), (852, 496, 1), (962, 502, 1), (1002, 494, 0), (972, 416, 1), (788, 474, 1), (1062, 436, 1), (1044, 200, 1), (928, 172, 0)];

    /// <summary>Where the brook falls down out of the rock.</summary>
    public static readonly (int X, int Y) Source = (775, 43);

    /// <summary>The old cherry's foot.</summary>
    public static readonly (int X, int Y) Tree = (592, 360);

    /// <summary>The table under it.</summary>
    public static readonly (int X, int Y) Table = (592, 432);

    /// <summary>The middle of the hot spring.</summary>
    public static readonly (int X, int Y) Spring = (986, 186);

    /// <summary>The shrine's foot.</summary>
    public static readonly (int X, int Y) Shrine = (430, 92);

    /// <summary>The altar's.</summary>
    public static readonly (int X, int Y) Altar = (430, 112);

    /// <summary>The middle of the ring of bells.</summary>
    public static readonly (int X, int Y) Bells = (888, 652);

    /// <summary>The north-west corner of the tea house.</summary>
    public static readonly (int X, int Y) House = (48, 176);

    /// <summary>Its door.</summary>
    public static readonly (int X, int Y) Door = (224, 368);

    /// <summary>The bamboo's foot.</summary>
    public static readonly (int X, int Y) Spout = (824, 382);

    /// <summary>The hammock's.</summary>
    public static readonly (int X, int Y) Hammock = (400, 674);

    /// <summary>The swing's.</summary>
    public static readonly (int X, int Y) Swing = (496, 374);

    /// <summary>The middle of the bridge.</summary>
    public static readonly (int X, int Y) Bridge = (912, 457);

    /// <summary>The red gates' feet, the middle of each.</summary>
    public static readonly (int X, int Y)[] Gates = [(442, 354), (426, 297), (434, 240)];
}
