// The raven thieves' camps (milestone 29, decision 0216; the owner, 29 December 2026: "Maybe they come with either tents, campfires, benches, etc. whatever makes sense as for the type of enemies. If you slay them but don't remove their camp, they / it their type may reappear after some in game days. If you
// remove camp, maybe new camps can appear on the world where certain criteria are met.. to keep the work alive and not turn stale over time!"; and picture 118). The world has clearings in it with an old fireplace, more of them than there are camps; a camp settles in one, and grows by the day through three stages:
//
//   1    one thief, a tent and a fire
//   2    a second tent, a log and a chair, a chest, and a bowman
//   3    a captain with a strongbox and its key about him, a brute, a third tent, a palisade from rock to rock with a gate in it, a bell and somebody to ring it, what they have carried together, and a cage
//
// What stands where, and who is where, is below; what comes of it is Game.Sim's Camps.

namespace Game.Content;

public static class CampPlan
{
    /// <summary>From how many days on a camp is in its second stage, and in its third; how many a camp that was beaten lies still, and how many more until all of them are back; how long after a camp was torn down another settles somewhere, and for how long not where they were driven out if there is anywhere else.</summary>
    public const double Second = 2, Third = 5, Still = 2, Back = 1, Settles = 1, Shuns = 6;

    /// <summary>How many clearings there are to a camp, near home: of all of them so many are lived in as a world begins, and at the most.</summary>
    public const int NearHome = 4;

    public const int Stages = 3;

    static readonly CampLayout wide = new("raven-camp",
    [
        "????WWWWWWWWWWW?????",
        "??WWWWWWWWWWWWWWW???",
        "?WWWGGGGGGGGGGGWWW??",
        "WWGGGGGGGGGGGGGGGWW?",
        "WGGGGGGGGGGGGGGGGGW?",
        "WGGGGGGGGGGGGGGGGGW?",
        "WGGGGGGGGGGGGGGGGGW?",
        "WGGGGGGGGGGGGGGGGGW?",
        "WGGGGGGGxyGGGGGGGGW?",
        "WWGGGGGGGGGGGGGGGGW?",
        "?WGGGGGGGGGGGGGGGWW?",
        "?WWGGGGGGGGGGGGGGW??",
        "??WGGGGGGGGGGGGGGW??",
        "???GGGGG@GGGGGGG????",
        "?????GGG+GGGG???????",
    ],
    [
        new("raven-tent", 3, 5, 1), new("camp-fire", 8, 8, 1), new("camp-sack", 6, 4, 1),
        new("raven-tent", 8, 4, 2), new("camp-bench", 5, 7, 2), new("camp-chair", 13, 7, 2),
        new("raven-tent", 14, 5, 3), new("raven-banner", 1, 6, 3), new("camp-loot", 1, 8, 3), new("camp-dice", 17, 6, 3), new("camp-cage", 14, 9, 3), new("camp-bell", 5, 9, 3), new("camp-gate", 8, 11, 3),
        .. Fence(3, 6, 11), .. Fence(10, 16, 11),
    ],
    [
        new("raven-thief", 1, 115, 139, SpotWay.East, CampAct.Sits) { Else = (56, 110) },
        new("raven-bowman", 2, 178, 139, SpotWay.West, CampAct.Sits) { Else = (150, 91) },
        new("raven-thief", 2, 44, 154, SpotWay.North, CampAct.Rummages) { Else = (146, 108) },
        new("raven-captain", 3, 194, 93, SpotWay.South, CampAct.Watches) { Else = (170, 108) },
        new("raven-brute", 3, 209, 152, SpotWay.West, CampAct.Watches),
        new("raven-bowman", 3, 142, 203, SpotWay.South, CampAct.Watches, Awake: true) { Else = (118, 203) },
    ], (5, 9), (14, 9));

    static readonly CampLayout longer = new("raven-camp-long",
    [
        "?????WWWWWWWWWWWW?????",
        "???WWWWWWWWWWWWWWWW???",
        "??WWWGGGGGGGGGGGGWWW??",
        "?WWGGGGGGGGGGGGGGGGWW?",
        "WWGGGGGGGGGGGGGGGGGGWW",
        "WGGGGGGGGGGGGGGGGGGGGW",
        "WGGGGGGGGGGGGGGGGGGGGW",
        "WGGGGGGGGGGxyGGGGGGGWW",
        "WWGGGGGGGGGGGGGGGGGGW?",
        "?WGGGGGGGGWWGGGGGGGWW?",
        "?WGGGGGGGGWWWWWWWWWW??",
        "??GGG@GGGGGWWWWWWW????",
        "???GG+GGG?????????????",
    ],
    [
        new("raven-tent", 17, 5, 1), new("camp-fire", 11, 7, 1), new("camp-sack", 8, 3, 1),
        new("raven-tent", 11, 4, 2), new("camp-bench", 7, 7, 2), new("camp-chair", 9, 6, 2),
        new("raven-tent", 5, 4, 3), new("raven-banner", 3, 4, 3), new("camp-loot", 17, 9, 3), new("camp-dice", 19, 7, 3), new("camp-cage", 14, 8, 3), new("camp-bell", 3, 7, 3), new("camp-gate", 5, 9, 3),
        .. Fence(2, 3, 9), .. Fence(7, 9, 9),
    ],
    [
        new("raven-thief", 1, 163, 123, SpotWay.East, CampAct.Sits) { Else = (272, 107) },
        new("raven-bowman", 2, 216, 122, SpotWay.West, CampAct.Sits) { Else = (178, 93) },
        new("raven-thief", 2, 282, 138, SpotWay.South, CampAct.Rummages) { Else = (128, 98) },
        new("raven-captain", 3, 238, 92, SpotWay.South, CampAct.Watches) { Else = (256, 98) },
        new("raven-brute", 3, 201, 152, SpotWay.West, CampAct.Watches),
        new("raven-bowman", 3, 88, 176, SpotWay.South, CampAct.Watches, Awake: true) { Else = (70, 176) },
    ], (3, 7), (14, 8));

    // A palisade from here to there along a row: from the rock to the gate, or from the gate to the rock.
    static IEnumerable<CampThing> Fence(int from, int to, int y) => Enumerable.Range(from, to - from + 1).Select(x => new CampThing("palisade", x, y, 3));

    /// <summary>Where the chest of a camp stands, from its second stage: its west tile. In the third it is a strongbox.</summary>
    static readonly Dictionary<string, (int X, int Y)> chests = new() { ["raven-camp"] = (11, 4), ["raven-camp-east"] = (20 - 11 - 2, 4), ["raven-camp-long"] = (14, 4), ["raven-camp-long-east"] = (22 - 14 - 2, 4) };

    public static readonly CampLayout[] Layouts = [wide, wide.Turned("raven-camp-east"), longer, longer.Turned("raven-camp-long-east")];

    public static (int X, int Y) ChestOf(CampLayout layout) => chests[layout.Name];

    /// <summary>Which layout a structure of this name is; -1 for none.</summary>
    public static int Of(string structure)
    {
        // (A loop and no search by a rule written here: the map asks it for each of its places, each frame.)
        for (int k = 0; k < Layouts.Length; k++)
            if (Layouts[k].Name == structure) return k;
        return -1;
    }
}
