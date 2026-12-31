// The camps (milestone 29, decisions 0216 and 0258; the owner, 29 December 2026: "Maybe they come with either tents, campfires, benches, etc. whatever makes sense as for the type of enemies. If you slay them but don't remove their camp, they / it their type may reappear after some in game days. If you
// remove camp, maybe new camps can appear on the world where certain criteria are met.. to keep the work alive and not turn stale over time!"; pictures 118, 253 and 257). The world has clearings in it with an old fireplace, more of them than there are camps, in three shapes, each either way round. A folk settles in one, and its camp grows by the day through three stages:
//
//       the raven thieves                                                        goblins
//   1   one thief, a tent and a fire                                             two of them, a hut, a fire, and skulls on stakes where what is theirs begins
//   2   a second tent, a log and a chair, a chest, and a bowman                  a second hut, a rack, a chest, an archer, a runt with its horn, and one that is meant to keep watch
//   3   a captain with a strongbox and its key about him, a brute, a third       a chief in the third hut with the key about it, a brute, a witch by her green fire, what they have taken,
//       tent, a palisade with a gate, a bell and somebody to ring it, a cage     and a tower with an archer up in it
//
// What stands where, and who is where, is in CampPlan.Ravens.cs and CampPlan.Goblins.cs; what comes of it is Game.Sim's Camps.

namespace Game.Content;

public static partial class CampPlan
{
    /// <summary>From how many days on a camp is in its second stage, and in its third; how many a camp that was beaten lies still, and how many more until all of them are back; how long after a camp was torn down another settles somewhere, and for how long not where they were driven out if there is anywhere else.</summary>
    public const double Second = 2, Third = 5, Still = 2, Back = 1, Settles = 1, Shuns = 6;

    /// <summary>In how many of the clearings near home a folk lives as a world begins, and at the most.</summary>
    public const int NearHome = 4;

    public const int Stages = 3;

    // The clearings, as generation lays them: rock (W) round open ground (G), the old fireplace (x and y), and the way in.
    static readonly string[] wide =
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
    ];

    static readonly string[] longer =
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
    ];

    static readonly string[] round =
    [
        "?????WWWWWWWWW?????",
        "???WWWGGGGGGGWWW???",
        "??WWGGGGGGGGGGGWW??",
        "?WWGGGGGGGGGGGGGWW?",
        "?WGGGGGGGGGGGGGGGW?",
        "WWGGGGGGGGGGGGGGGWW",
        "WGGGGGGGGGGGGGGGGGW",
        "GGGGGGGGGxyGGGGGGGW",
        "+@GGGGGGGGGGGGGGGGW",
        "GGGGGGGGGGGGGGGGGGW",
        "WWGGGGGGGGGGGGGGGWW",
        "?WGGGGGGGGGGGGGGGW?",
        "?WWWGGGGGGGGGGGWWW?",
        "???WWWWGGGGGWWWW???",
        "?????WWWWWWWWW?????",
    ];

    // A place on the strand is no clearing that anybody lays: it is kept bare (Gen/Landings.cs), and only its size is told here.
    static readonly string[] ashore = [.. Enumerable.Repeat(new string('G', 13), 9)];

    /// <summary>Every shape, and the same the other way round: the clearings first, which generation lays as structures, and then the places on the strand.</summary>
    public static readonly CampLayout[] Layouts = All();

    /// <summary>The first of them that is ashore; the other is the same the other way round.</summary>
    public const int Landing = 6;

    static CampLayout[] All()
    {
        CampLayout one = new("clearing", wide, RavensWide(), GoblinsWide()), two = new("clearing-long", longer, RavensLonger(), GoblinsLonger()), three = new("clearing-round", round, RavensRound(), GoblinsRound()), shore = new("landing", ashore, null, GoblinsAshore());
        return [one, one.Turned("clearing-east"), two, two.Turned("clearing-long-east"), three, three.Turned("clearing-round-east"), shore, shore.Turned("landing-east")];
    }

    // A row of them from here to there.
    static IEnumerable<CampThing> Row(string tile, int from, int to, int y, int stage) => Enumerable.Range(from, to - from + 1).Select(x => new CampThing(tile, x, y, stage));

    /// <summary>Which layout a structure of this name is; -1 for none.</summary>
    public static int Of(string structure)
    {
        // (A loop and no search by a rule written here: the map asks it for each of its places, each frame.)
        for (int k = 0; k < Layouts.Length; k++)
            if (Layouts[k].Name == structure) return k;
        return -1;
    }

    /// <summary>What a camp of a folk is called on the map, at the hermit's and at the console.</summary>
    public static string NameOf(CampFolk folk) => folk == CampFolk.Goblins ? "goblin-camp" : "raven-camp";

    /// <summary>Which line of FoundChests their chest is, by the camp's stage: until their leader is there anybody may open it.</summary>
    public static string ChestOf(CampFolk folk, int stage) => folk == CampFolk.Goblins ? stage >= Stages ? "goblin-hoard" : "goblin" : stage >= Stages ? "strongbox" : "raven";
}
