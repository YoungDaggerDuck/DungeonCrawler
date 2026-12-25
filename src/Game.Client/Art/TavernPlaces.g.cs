// Written by tools/mockups/export_tavern.py from the mock-up shown to the owner (24 December 2026). Never edited by hand: change the
// mock-ups and run the script again. Rendering/Scene.Tavern.cs uses it.

namespace Game.Art;

static class TavernPlaces
{
    /// <summary>The strings of lights: from where to where, how far one sags, the line it hangs over; and where on it which jars hang.</summary>
    public static readonly (int X0, int Y0, int X1, int Y1, int Sag, int Line, (int X, int Y, int Kind)[] Hangs)[] Cords =
    [
        (134, 461, 346, 458, 13, 503, [(148, 465, 0), (171, 469, 1), (194, 472, 2), (217, 474, 0), (240, 474, 1), (263, 473, 2), (286, 471, 0), (309, 467, 1), (332, 463, 2)]),
        (131, 621, 349, 618, 14, 663, [(145, 626, 1), (169, 630, 2), (193, 633, 0), (216, 634, 1), (240, 635, 2), (264, 634, 0), (287, 631, 1), (311, 628, 2), (335, 623, 0)]),
        (134, 461, 131, 621, 6, 663, [(134, 480, 1), (134, 508, 2), (133, 535, 0), (133, 561, 1), (132, 586, 2), (132, 609, 0)]),
        (346, 458, 349, 618, 6, 660, [(346, 477, 2), (346, 505, 0), (347, 532, 1), (347, 558, 2), (348, 583, 0), (348, 606, 1)]),
        (346, 458, 426, 330, 8, 500, [(353, 450, 0), (366, 432, 1), (379, 413, 2), (392, 393, 0), (405, 370, 1), (418, 346, 2)]),
    ];

    /// <summary>The jars that hang in the maple.</summary>
    public static readonly (int X, int Y, int Kind)[] Hung = [(481, 425, 0), (497, 434, 1), (543, 435, 2), (559, 426, 0), (527, 438, 1)];

    /// <summary>The great hearth's foot.</summary>
    public static readonly (int X, int Y) Hearth = (568, 122);

    /// <summary>The mole's.</summary>
    public static readonly (int X, int Y) Mole = (626, 146);

    /// <summary>The stove's in the kitchen.</summary>
    public static readonly (int X, int Y) Stove = (177, 118);

    /// <summary>The oven's.</summary>
    public static readonly (int X, int Y) Oven = (257, 124);

    /// <summary>The kettle's.</summary>
    public static readonly (int X, int Y) Kettle = (194, 392);

    /// <summary>The open vat's.</summary>
    public static readonly (int X, int Y) Vat = (252, 376);

    /// <summary>The boiler's.</summary>
    public static readonly (int X, int Y) Boiler = (698, 254);

    /// <summary>The stove's in the snug.</summary>
    public static readonly (int X, int Y) SnugStove = (289, 239);

    /// <summary>And in the long room.</summary>
    public static readonly (int X, int Y) LongStove = (1030, 534);

    /// <summary>The lute's stand.</summary>
    public static readonly (int X, int Y) Lute = (600, 276);

    /// <summary>The fire in the yard.</summary>
    public static readonly (int X, int Y) Fire = (416, 656);

    /// <summary>The sign.</summary>
    public static readonly (int X, int Y) Sign = (592, 358);

    /// <summary>The donkey.</summary>
    public static readonly (int X, int Y) Donkey = (792, 641);

    /// <summary>The jar that hangs in its stall.</summary>
    public static readonly (int X, int Y) ShedLight = (815, 597);

    /// <summary>The old maple.</summary>
    public static readonly (int X, int Y) Tree = (522, 467);

    /// <summary>The house's door.</summary>
    public static readonly (int X, int Y) Door = (520, 336);

    /// <summary>Its north-west corner.</summary>
    public static readonly (int X, int Y) House = (144, 80);

    /// <summary>The two tubs, the stalls, and the lamps on posts.</summary>
    public static readonly (int X, int Y)[] Tubs = [(704, 308), (754, 308)], Stalls = [(454, 566), (611, 566)], Lamps = [(426, 371), (614, 371), (502, 554), (486, 669), (589, 749), (394, 586), (694, 614), (912, 675), (582, 515)];

    /// <summary>Where the hens go about.</summary>
    public static readonly (int X, int Y)[] Hens = [(774, 691), (826, 701), (749, 710), (864, 698)];
}
