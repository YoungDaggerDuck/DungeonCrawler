// The meadow's animals (CreatureArt.cs is the hub; decision 0083), after the owner's pictures at three quarters of
// their size: a fawn, a fox, a rabbit (and a white one in the same rows), a bluebird, a butterfly, and the little
// creature of leaves the owner drew on 18 December. Each in three facings, the side one facing east, and in frames:
// standing, and stepping, hopping or flying. No outline: each ends in the darker steps of its own colours, never in
// black.

using Engine.Graphics;

namespace Game.Art;

public static partial class CreatureArt
{
    // A fawn's: warm brown from its shade to its light, a cream belly and tail, pale spots, dark hooves, eye and nose.
    static readonly IReadOnlyDictionary<char, Rgba> FawnPal = new Pal
    {
        { 'd', "#6b4226" }, { 'b', "#9a6234" }, { 'l', "#c08448" }, { 'c', "#e8d8b8" }, { 'w', "#f4ecd8" }, { 'k', "#46301f" },
    };

    // A fox's: orange from its shade to its light, white at its muzzle, chest and tail's tip, dark legs, ears and nose.
    static readonly IReadOnlyDictionary<char, Rgba> FoxPal = new Pal
    {
        { 'd', "#8a3c14" }, { 'o', "#d0682a" }, { 'l', "#ec9648" }, { 'w', "#f4ecdc" }, { 'k', "#4a2c1c" },
    };

    // A rabbit's: soft brown, a pale belly and tail, a pink inner ear; and a white rabbit's, in the same letters.
    static readonly IReadOnlyDictionary<char, Rgba> RabbitPal = new Pal
    {
        { 'd', "#6e5038" }, { 'b', "#9a7652" }, { 'l', "#bc9870" }, { 'c', "#e6dcc8" }, { 'k', "#3e2c22" }, { 'p', "#d8a0a0" },
    };

    static readonly IReadOnlyDictionary<char, Rgba> WhiteRabbitPal = new Pal
    {
        { 'd', "#b4b0c0" }, { 'b', "#e2e0ea" }, { 'l', "#ffffff" }, { 'c', "#ffffff" }, { 'k', "#4a3038" }, { 'p', "#f0a8b4" },
    };

    // A bluebird's: blue from its shade to its light, an orange breast, a pale belly, a yellow beak and feet.
    static readonly IReadOnlyDictionary<char, Rgba> BluebirdPal = new Pal
    {
        { 'B', "#2f5fa8" }, { 'b', "#4f86d8" }, { 'l', "#86b6f4" }, { 'o', "#e08a3c" }, { 'w', "#f0ece0" }, { 'k', "#2e3048" }, { 'y', "#e8b040" },
    };

    // A butterfly's: orange wings, paler within, a dark brown body.
    static readonly IReadOnlyDictionary<char, Rgba> ButterflyPal = new Pal
    {
        { 'O', "#f08a24" }, { 'o', "#c8601a" }, { 'y', "#ffc65a" }, { 'k', "#4a3020" },
    };

    // The leaf creature's: leaves from their shade to their light, twigs and legs of brown, a face of bone with one
    // dark hollow for an eye. Its edge is deep green and brown where the owner's picture has black.
    static readonly IReadOnlyDictionary<char, Rgba> LeafCreaturePal = new Pal
    {
        { 'g', "#3c7024" }, { 'G', "#5c9a2c" }, { 'L', "#8cc83c" }, { 'y', "#c8e060" }, { 't', "#6a4a30" }, { 'T', "#8a6440" },
        { 'd', "#4a3220" }, { 'f', "#f0e4c4" }, { 'F', "#d8c8a0" }, { 'k', "#3a2c22" },
    };

    // ---- The fawn: 17 by 21 from the side, 11 by 21 from in front and behind.

    static readonly string[] FawnSideBody =
    [
        "............l.l..", "...........lb.bl.", "...........lbbbb.", "...........bbkbbc", "...........bbbbck", "...........dbbcc.",
        "..........dbbb...", ".........dbbb....", ".lbbbbbbbbbbb....", "clbbwbbwbbbbb....", "cbbbbwbbbwbbb....", ".bbwbbbbbbbbd....",
        ".dbbbbbbbbbdd....", ".ddccccccccd.....",
    ];

    // Its legs, standing, and in the two steps of a walk: apart, and crossed.
    static readonly string[][] FawnSideLegs =
    [
        [".db.db...bd.bd...", ".db.db...bd.bd...", ".d..d....b...d...", ".d..d....b...d...", ".d..d....b...d...", ".d..d....b...d...", ".k..k....k...k..."],
        [".db.db...bd.bd...", "db..db...bd..bd..", "d....d...b....d..", "d....d..b.....d..", "d....d..b......d.", "d.....d.b......d.", "k.....k.k......k."],
        [".db.db...bd.bd...", ".db.db...bd.bd...", "..d.d.....bd.....", "..dd......bd.....", "..dd......db.....", "..d.d.....d.b....", "..k.k.....k.k...."],
    ];

    static readonly string[] FawnFront =
    [
        ".l.......l.", "lbl.....lbl", "lbb.....bbl", ".bbbbbbbbb.", ".bkbbbbbkb.", ".bbbcccbbb.", "..bbckcbb..", "...bcccb...",
        "..dbbbbbd..", ".dbbcccbbd.", ".dbbcccbbd.", ".dbbcccbbd.", ".dbbbbbbbd.", ".dbbbbbbbd.",
    ];

    static readonly string[] FawnBack =
    [
        ".l.......l.", "lbl.....lbl", "lbb.....bbl", ".bbbbbbbbb.", ".bbbbbbbbb.", ".dbbbbbbbd.", "..dbbbbbd..", "...dbbbd...",
        "..bbwbbbb..", ".bbbbbwbbb.", ".bwbbbbbbb.", ".bbbbcbbwb.", ".dbbcccbbd.", ".dbbbcbbbd.",
    ];

    static readonly string[][] FawnFrontLegs =
    [
        [".db.....bd.", ".db.....bd.", ".d.......d.", ".d.......d.", ".d.......d.", ".d.......d.", ".k.......k."],
        [".db.....bd.", ".db.....bd.", ".d.......d.", ".d.......d.", ".d.......k.", ".d.........", ".k........."],
        [".db.....bd.", ".db.....bd.", ".d.......d.", ".d.......d.", ".k.......d.", ".........d.", ".........k."],
    ];

    // ---- The fox: 17 by 14 from the side, 10 by 14 from in front and behind.

    static readonly string[] FoxSideBody =
    [
        "............k..k.", "............ok.ok", "...........looooo", "...........lokoow", "..........looowwk", ".........loooww..",
        "..dlooooooooow...", ".doolooooooooo...", "wooooooooooood...", "wwoo.dooooood....", ".ww..ddwwwwdd....",
    ];

    static readonly string[][] FoxSideLegs =
    [
        [".....dk....dk....", ".....k.....k.....", ".....k.....k....."],
        ["....dk......dk...", "...k.........k...", "..k...........k.."],
        [".....dk....dk....", "......k...k......", "......k...k......"],
    ];

    static readonly string[] FoxFront =
    [
        "k........k", "ok......ko", "ooo....ooo", ".oooooooo.", ".okooooko.", ".woooooow.", ".wwwkkwww.", "..wwwwww..", "..owwwwo..", ".oowwwwoo.", ".oowwwwoo.",
    ];

    static readonly string[] FoxBack =
    [
        "k........k", "ok......ko", "ooo....ooo", ".oooooooo.", ".oooooooo.", ".dooooood.", "..oooooo..", "..oooooo..", ".oooooooo.", ".ooooooooo", ".dooooowww",
    ];

    static readonly string[][] FoxFrontLegs =
    [
        [".doo..ood.", ".dk....kd.", ".k......k."],
        [".doo..ood.", ".dk....kd.", ".k........"],
        [".doo..ood.", ".dk....kd.", "........k."],
    ];

    // ---- The rabbit: sitting, 11 by 10 from the side and 9 by 11 from in front; stretched in a hop.

    static readonly string[] RabbitSide = ["......l.l..", "......bpbp.", "......bpbp.", "......bbbb.", ".....lbbkbc", "..lbbbbbbbc", ".lbbbbbbbd.", "cbbbbbbbbd.", "cdbbbddbb..", ".dd.dd.dd.."];
    static readonly string[] RabbitSideHop = ["........l.l..", "........bpbp.", "........bbbb.", "..lbbbbbbbkbc", ".lbbbbbbbbbc.", "cbbbbbbbbd...", "cdd.....dd...", "d.........d.."];
    static readonly string[] RabbitFront = [".l.....l.", ".bp...pb.", ".bp...pb.", ".bb...bb.", "..bbbbb..", ".bkbbbkb.", ".bbbcbbb.", "..bcccb..", ".dbcccbd.", ".dbbcbbd.", ".dd...dd."];
    static readonly string[] RabbitFrontHop = [".l.....l.", ".bp...pb.", ".bb...bb.", "..bbbbb..", ".bkbbbkb.", ".bbbcbbb.", ".dbcccbd.", ".dbbcbbd.", "d.d...d.d"];
    static readonly string[] RabbitBack = [".l.....l.", ".bl...lb.", ".bl...lb.", ".bb...bb.", "..bbbbb..", ".bbbbbbb.", ".bbbbbbb.", "..bbbbb..", ".dbbbbbd.", ".dbbcbbd.", ".dd.c.dd."];
    static readonly string[] RabbitBackHop = [".l.....l.", ".bl...lb.", ".bb...bb.", "..bbbbb..", ".bbbbbbb.", ".bbbbbbb.", ".dbbcbbd.", ".dbbcbbd.", "d.d...d.d"];

    // ---- The bluebird: standing, pecking, and its wings up and down in flight.

    static readonly string[] BluebirdSide = ["....bb...", "...bbkby.", "..Bbbboo.", ".Bbblbow.", "BBbbbww..", "B..bww...", "....y.y.."];
    static readonly string[] BluebirdSidePeck = [".........", "..Bbbb...", ".Bbblbb..", "BBbbbobk.", "B..bwwoby", "....ww..y", "....y.y.."];
    static readonly string[] BluebirdSideUp = ["...lb......", "..lbb......", "..bbb.bb...", "BBbbbbbkby.", ".BBbboow...", "....ww....."];
    static readonly string[] BluebirdSideDown = ["...........", "......bb...", "BBbbbbbkby.", ".BBbbboow..", "..lbbww....", "..lb......."];
    static readonly string[] BluebirdFront = ["..bbb..", ".bkbkb.", ".bbybb.", ".boooB.", ".bowoB.", "..www..", "..y.y.."];
    static readonly string[] BluebirdFrontPeck = [".......", "..bbb..", ".bbbbb.", ".bkbkb.", ".boyoB.", "..wyw..", "..y.y.."];
    static readonly string[] BluebirdFrontUp = ["l.......l", "bl.bbb.lb", ".bbkbkbb.", "..bbybb..", "..boooB..", "...www..."];
    static readonly string[] BluebirdFrontDown = ["...bbb...", ".bbkbkbb.", "bbbbybbbb", "l.boooB.l", "...www...", "........."];
    static readonly string[] BluebirdBack = ["..bbb..", ".bbbbb.", ".blbbB.", ".bblbB.", ".BbbBB.", "..BBB..", "..y.y.."];
    static readonly string[] BluebirdBackUp = ["l.......l", "bl.bbb.lb", ".bbbbbbb.", "..blbbB..", "..BbbBB..", "...BBB..."];
    static readonly string[] BluebirdBackDown = ["...bbb...", ".bbbbbbb.", "bbblbbBbb", "l.BbbBB.l", "...BBB...", "........."];

    // ---- The butterfly: wings open, and closed over its back.

    static readonly string[] ButterflyOpen = ["OO.....OO", "OyO.k.OyO", "OyyOkOyyO", ".OyokoyO.", ".oOokoOo.", "..oo.oo.."];
    static readonly string[] ButterflyClosed = ["....O....", "...OyO...", "...OkO...", "...okO...", "...oko...", "....o...."];
    static readonly string[] ButterflySideOpen = ["..OO.....", ".OyyO....", ".OyyOO...", "..OyoOk..", "...kkkk..", "........."];
    static readonly string[] ButterflySideClosed = ["...O.....", "..OyO....", "..OyO....", "..oOo.k..", "...kkkk..", "........."];

    // ---- The leaf creature: 18 by 16 from the side, 15 by 16 from in front and behind.

    // Its antlers stand clear above its leaves, two pixels of twig wide, a leaf at each tip; its body is lumps of leaf with
    // lime lights and a tuft at its back; its face is a plate of bone under a hood of leaves, shaped as a skull is: from
    // the side a brow, one dark socket of two pixels by two at its back, high, and a snout running forward and down, shaded
    // along its foot and its tip; from in front a brow wider than its snout, the socket high on one side (art round 24: a
    // round plate with the hole in its middle read as an eye).
    static readonly string[] LeafSideBody =
    [
        "...Lg......tt..Lg.", "...tt......tt.tt..", "...ttT....tT.tt...", "....tTt...tTtt....", ".....tTt..tTt.....", "..gL..tTGGtTg.....", ".gLLg.GLLGGLLGg...",
        "gLyLgGLyLGLLGLLg..", "gGLLGLLLLGgfffffg.", ".gGGLLyLLGfkkffff.", "..gGLLLLGGfkkfffff", "..gGGLLGLGFfffffFF", "...gGGGGGggFFFFF..",
    ];

    static readonly string[][] LeafSideLegs =
    [
        ["....tTt..tTt......", "....tT....tT......", "....dd....dd......"],
        ["....tTt..tTt......", "...tT......tT.....", "...dd......dd....."],
        ["....tTt..tTt......", ".....tT..tT.......", ".....dd..dd......."],
    ];

    static readonly string[] LeafFront =
    [
        ".Lg.........gL.", ".tt.........tt.", ".ttT...L...Ttt.", "..tTt.gLg.tTt..", "...tTtGGGtTt...", "..gLLGGLGGLLg..", ".gLyLGLLGGGLyLg",
        "gLLGgffffffgGLg", "gGLgfkkfffffFGg", "gGLgfkkffffFFGg", "gGGLgfffffFFGGg", ".gGGLgfFffFgGg.", "..gGGgFFFgGGg..",
    ];

    static readonly string[] LeafBack =
    [
        ".Lg.........gL.", ".tt.........tt.", ".ttT...L...Ttt.", "..tTt.gLg.tTt..", "...tTtGGGtTt...", "..gLLGGLGGLLg..", ".gLyLGLLGGGLyLg",
        "gLLGLLyLGGLGGLg", "gGLLGLLLGLLGGLg", "gGLyLGGLLGGGLGg", "gGGLLGLyLGGGGGg", ".gGGGLLGGGLGGg.", "..gGGgGLGgGGg..",
    ];

    static readonly string[][] LeafFrontLegs =
    [
        ["...tTt...tTt...", "...tT.....tT...", "...dd.....dd..."],
        ["...tTt...tTt...", "...tT.....tT...", "...dd.........."],
        ["...tTt...tTt...", "...tT.....tT...", "..........dd..."],
    ];

    /// <summary>How often a walking animal's step changes, a rabbit hops and how high, a bluebird's and a butterfly's wings beat, and how high a bird flies.</summary>
    public const double StepEvery = 0.18, RabbitHopEvery = 0.35, RabbitHopHigh = 4, BirdBeats = 8, ButterflyBeats = 5, BirdFlies = 14;

    // A body over its legs: the rows of the one and then of the other.
    static string[] Over(string[] body, string[] legs) => [.. body, .. legs];

    // The rows of one of the meadow's animals, by its figure, facing and frame; nothing for another figure.
    static (string[] Rows, int Shadow)? MeadowRows(string figure, Facing facing, int frame) => figure switch
    {
        "fawn" => (facing switch { Facing.Side => Over(FawnSideBody, FawnSideLegs[frame]), Facing.Front => Over(FawnFront, FawnFrontLegs[frame]), _ => Over(FawnBack, FawnFrontLegs[frame]) }, 12),
        "fox" => (facing switch { Facing.Side => Over(FoxSideBody, FoxSideLegs[frame]), Facing.Front => Over(FoxFront, FoxFrontLegs[frame]), _ => Over(FoxBack, FoxFrontLegs[frame]) }, 12),
        "rabbit" => ((facing, frame) switch
        {
            (Facing.Side, 0) => RabbitSide, (Facing.Side, _) => RabbitSideHop, (Facing.Front, 0) => RabbitFront, (Facing.Front, _) => RabbitFrontHop, (_, 0) => RabbitBack, _ => RabbitBackHop,
        }, 8),
        "bluebird" => ((facing, frame) switch
        {
            (Facing.Side, 0) => BluebirdSide, (Facing.Side, 1) => BluebirdSidePeck, (Facing.Side, 2) => BluebirdSideUp, (Facing.Side, _) => BluebirdSideDown,
            (Facing.Front, 0) => BluebirdFront, (Facing.Front, 1) => BluebirdFrontPeck, (Facing.Front, 2) => BluebirdFrontUp, (Facing.Front, _) => BluebirdFrontDown,
            (_, 0) or (_, 1) => BluebirdBack, (_, 2) => BluebirdBackUp, _ => BluebirdBackDown,
        }, 6),
        "butterfly" => ((facing, frame) switch { (Facing.Side, 0) => ButterflySideOpen, (Facing.Side, _) => ButterflySideClosed, (_, 0) => ButterflyOpen, _ => ButterflyClosed }, 5),
        "leaf-creature" => (facing switch { Facing.Side => Over(LeafSideBody, LeafSideLegs[frame]), Facing.Front => Over(LeafFront, LeafFrontLegs[frame]), _ => Over(LeafBack, LeafFrontLegs[frame]) }, 12),
        _ => null,
    };
}
