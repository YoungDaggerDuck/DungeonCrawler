// The goblins' camps (decision 0258; CampPlan.cs is the hub): what stands where in a clearing of each shape, and who is where. Their huts are of what the land has, and who throws coal is there in the ash. They sleep in their huts; the chief is in the third of them by day too.

namespace Game.Content;

public static partial class CampPlan
{
    static CampSetting GoblinsWide() => new(
    [
        new("goblin-hut", 3, 5, 1), new("camp-fire", 8, 8, 1), new("goblin-stake", 6, 12, 1), new("goblin-stake", 11, 12, 1),
        new("goblin-hut", 8, 4, 2), new("goblin-rack", 3, 9, 2),
        new("goblin-hut", 14, 5, 3), new("goblin-tower", 13, 11, 3), new("witch-fire", 6, 4, 3), new("goblin-loot", 16, 8, 3),
    ],
    [
        new("goblin", 1, 115, 139, SpotWay.East, CampAct.Sits) { Else = (64, 110), Hut = 1 },
        new("goblin", 1, 178, 139, SpotWay.West, CampAct.Sits) { Else = (150, 98), Hut = 1, Ash = "soot-goblin" },
        new("goblin-archer", 2, 146, 160, SpotWay.North, CampAct.Warms) { Else = (190, 160), Hut = 2, Ash = "soot-goblin" },
        new("goblin-runt", 2, 200, 92, SpotWay.North, CampAct.Rummages) { Else = (264, 156), Hut = 2 },
        new("goblin", 2, 126, 203, SpotWay.South, CampAct.Watches) { Else = (164, 203) },
        new("goblin-archer", 3, 0, 0, SpotWay.South, CampAct.Perches, Awake: true) { Else = (201, 203), Ash = "soot-goblin" },
        new("goblin-brute", 3, 72, 186, SpotWay.East, CampAct.Watches) { Hut = 3 },
        new("goblin-witch", 3, 104, 98, SpotWay.South, CampAct.Watches) { Else = (120, 112), Hut = 3 },
        new("goblin-chief", 3, 240, 109, SpotWay.South, CampAct.Within) { Hut = 3, Late = 0.9, Last = 2 },
    ], (11, 4));

    static CampSetting GoblinsLonger() => new(
    [
        new("goblin-hut", 17, 5, 1), new("camp-fire", 11, 7, 1), new("goblin-stake", 2, 11, 1), new("goblin-stake", 9, 11, 1),
        new("goblin-hut", 11, 4, 2), new("goblin-rack", 14, 9, 2),
        new("goblin-hut", 4, 5, 3), new("goblin-tower", 7, 9, 3), new("witch-fire", 8, 3, 3), new("goblin-loot", 17, 9, 3),
    ],
    [
        new("goblin", 1, 163, 123, SpotWay.East, CampAct.Sits) { Else = (288, 110), Hut = 1 },
        new("goblin", 1, 221, 123, SpotWay.West, CampAct.Sits) { Else = (190, 96), Hut = 1, Ash = "soot-goblin" },
        new("goblin-archer", 2, 212, 150, SpotWay.North, CampAct.Warms) { Else = (180, 142), Hut = 2, Ash = "soot-goblin" },
        new("goblin-runt", 2, 240, 92, SpotWay.North, CampAct.Rummages) { Else = (276, 140), Hut = 2 },
        new("goblin", 2, 104, 171, SpotWay.South, CampAct.Watches) { Else = (72, 171) },
        new("goblin-archer", 3, 0, 0, SpotWay.South, CampAct.Perches, Awake: true) { Else = (104, 158), Ash = "soot-goblin" },
        new("goblin-brute", 3, 48, 141, SpotWay.South, CampAct.Watches) { Hut = 3 },
        new("goblin-witch", 3, 136, 80, SpotWay.South, CampAct.Watches) { Else = (124, 100), Hut = 3 },
        new("goblin-chief", 3, 80, 109, SpotWay.South, CampAct.Within) { Hut = 3, Late = 0.9, Last = 2 },
    ], (14, 4));

    static CampSetting GoblinsRound() => new(
    [
        new("goblin-hut", 13, 5, 1), new("camp-fire", 9, 7, 1), new("goblin-stake", 2, 6, 1), new("goblin-stake", 2, 10, 1),
        new("goblin-hut", 8, 3, 2), new("goblin-rack", 14, 10, 2),
        new("goblin-hut", 5, 11, 3), new("goblin-tower", 4, 6, 3), new("witch-fire", 9, 11, 3), new("goblin-loot", 16, 7, 3),
    ],
    [
        new("goblin", 1, 131, 123, SpotWay.East, CampAct.Sits) { Else = (224, 110), Hut = 1 },
        new("goblin", 1, 189, 123, SpotWay.West, CampAct.Sits) { Else = (144, 80), Hut = 1, Ash = "soot-goblin" },
        new("goblin-archer", 2, 160, 146, SpotWay.North, CampAct.Warms) { Else = (200, 156), Hut = 2, Ash = "soot-goblin" },
        new("goblin-runt", 2, 192, 78, SpotWay.North, CampAct.Rummages) { Else = (264, 142), Hut = 2 },
        new("goblin", 2, 62, 143, SpotWay.West, CampAct.Watches) { Else = (62, 125) },
        new("goblin-archer", 3, 0, 0, SpotWay.South, CampAct.Perches, Awake: true) { Else = (86, 140), Ash = "soot-goblin" },
        new("goblin-brute", 3, 212, 190, SpotWay.West, CampAct.Watches) { Hut = 3 },
        new("goblin-witch", 3, 152, 206, SpotWay.South, CampAct.Watches) { Else = (170, 180), Hut = 3 },
        new("goblin-chief", 3, 96, 205, SpotWay.South, CampAct.Within) { Hut = 3, Late = 0.9, Last = 2 },
    ], (11, 3));

    // On the strand: half boats for huts, and no witch. The sea may lie on any side of it, so it is open all round.
    static CampSetting GoblinsAshore() => new(
    [
        new("goblin-hut", 1, 2, 1), new("camp-fire", 5, 5, 1), new("goblin-stake", 0, 8, 1), new("goblin-stake", 12, 8, 1),
        new("goblin-hut", 9, 2, 2), new("goblin-rack", 0, 6, 2),
        new("goblin-hut", 5, 1, 3), new("goblin-tower", 10, 7, 3), new("goblin-loot", 3, 7, 3),
    ],
    [
        new("shore-goblin", 1, 67, 91, SpotWay.East, CampAct.Sits) { Else = (22, 84), Hut = 1 },
        new("shore-goblin", 1, 130, 91, SpotWay.West, CampAct.Sits) { Else = (134, 64), Hut = 1 },
        new("goblin-archer", 2, 98, 112, SpotWay.North, CampAct.Warms) { Else = (138, 116), Hut = 2 },
        new("goblin-runt", 2, 192, 60, SpotWay.North, CampAct.Rummages) { Else = (178, 86), Hut = 2 },
        new("shore-goblin", 2, 64, 139, SpotWay.South, CampAct.Watches) { Else = (112, 139) },
        new("goblin-archer", 3, 0, 0, SpotWay.South, CampAct.Perches, Awake: true) { Else = (146, 134) },
        new("goblin-brute", 3, 40, 111, SpotWay.South, CampAct.Watches) { Hut = 3 },
        new("goblin-chief", 3, 96, 45, SpotWay.South, CampAct.Within) { Hut = 3, Late = 0.9, Last = 2 },
    ], (11, 2));
}
