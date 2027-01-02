// The raven thieves' camps (decision 0216; CampPlan.cs is the hub): what stands where in a clearing of each shape, and who is where.

namespace Game.Content;

public static partial class CampPlan
{
    static CampSetting RavensWide() => new(
    [
        new("raven-tent", 3, 5, 1), new("camp-fire", 8, 8, 1), new("camp-sack", 6, 4, 1),
        new("raven-tent", 8, 4, 2), new("camp-bench", 5, 7, 2), new("camp-chair", 13, 7, 2),
        new("raven-tent", 14, 5, 3), new("raven-banner", 1, 6, 3), new("camp-loot", 1, 8, 3), new("camp-dice", 17, 6, 3), new("camp-cage", 14, 9, 3), new("camp-bell", 5, 9, 3), new("camp-gate", 8, 11, 3),
        .. Row("palisade", 3, 6, 11, 3), .. Row("palisade", 10, 16, 11, 3),
    ],
    [
        new("raven-thief", 1, 115, 139, SpotWay.East, CampAct.Sits) { Else = (56, 110) },
        new("raven-bowman", 2, 178, 139, SpotWay.West, CampAct.Sits) { Else = (150, 91) },
        new("raven-thief", 2, 44, 154, SpotWay.North, CampAct.Rummages) { Else = (146, 108) },
        new("raven-captain", 3, 194, 93, SpotWay.South, CampAct.Watches) { Else = (170, 108) },
        new("raven-brute", 3, 209, 152, SpotWay.West, CampAct.Watches),
        new("raven-bowman", 3, 142, 203, SpotWay.South, CampAct.Watches, Awake: true) { Else = (118, 203) },
    ], (11, 4)) { Bell = (5, 9), Cage = (14, 9) };

    static CampSetting RavensLonger() => new(
    [
        new("raven-tent", 17, 5, 1), new("camp-fire", 11, 7, 1), new("camp-sack", 8, 3, 1),
        new("raven-tent", 11, 4, 2), new("camp-bench", 7, 7, 2), new("camp-chair", 9, 6, 2),
        new("raven-tent", 5, 4, 3), new("raven-banner", 3, 4, 3), new("camp-loot", 17, 9, 3), new("camp-dice", 19, 7, 3), new("camp-cage", 14, 8, 3), new("camp-bell", 3, 7, 3), new("camp-gate", 5, 9, 3),
        .. Row("palisade", 2, 3, 9, 3), .. Row("palisade", 7, 9, 9, 3),
    ],
    [
        new("raven-thief", 1, 163, 123, SpotWay.East, CampAct.Sits) { Else = (272, 107) },
        new("raven-bowman", 2, 216, 122, SpotWay.West, CampAct.Sits) { Else = (178, 93) },
        new("raven-thief", 2, 282, 138, SpotWay.South, CampAct.Rummages) { Else = (128, 98) },
        new("raven-captain", 3, 238, 92, SpotWay.South, CampAct.Watches) { Else = (256, 98) },
        new("raven-brute", 3, 201, 152, SpotWay.West, CampAct.Watches),
        new("raven-bowman", 3, 88, 176, SpotWay.South, CampAct.Watches, Awake: true) { Else = (70, 176) },
    ], (14, 4)) { Bell = (3, 7), Cage = (14, 8) };

    // (The way in is from the side: there is no gate, and the palisade runs up and down either side of it.)
    static CampSetting RavensRound() => new(
    [
        new("raven-tent", 13, 5, 1), new("camp-fire", 9, 7, 1), new("camp-sack", 6, 3, 1),
        new("raven-tent", 8, 3, 2), new("camp-bench", 6, 6, 2), new("camp-chair", 13, 8, 2),
        new("raven-tent", 4, 5, 3), new("raven-banner", 3, 6, 3), new("camp-loot", 16, 8, 3), new("camp-dice", 16, 6, 3), new("camp-cage", 11, 11, 3), new("camp-bell", 4, 10, 3),
        new("palisade", 2, 4, 3), new("palisade", 2, 5, 3), new("palisade", 2, 6, 3), new("palisade", 2, 10, 3), new("palisade", 2, 11, 3),
    ],
    [
        new("raven-thief", 1, 131, 123, SpotWay.East, CampAct.Sits) { Else = (224, 108) },
        new("raven-bowman", 2, 189, 123, SpotWay.West, CampAct.Sits) { Else = (152, 78) },
        new("raven-thief", 2, 272, 122, SpotWay.South, CampAct.Rummages) { Else = (200, 156) },
        new("raven-captain", 3, 84, 111, SpotWay.South, CampAct.Watches) { Else = (120, 88) },
        new("raven-brute", 3, 116, 186, SpotWay.East, CampAct.Watches),
        new("raven-bowman", 3, 52, 143, SpotWay.West, CampAct.Watches, Awake: true) { Else = (52, 126) },
    ], (11, 3)) { Bell = (4, 10), Cage = (11, 11) };
}
