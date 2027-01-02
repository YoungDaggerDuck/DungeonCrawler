// What the far lands give, as it lies in the bag (decision 0282). Written by tools/mockups/export_harvest.py from harvest.py. Never edited by hand.

#nullable enable

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    // One of them by its number, as they stand in Items.Harvest.cs; null for what is none.
    static PixelCanvas? Harvest(ushort item) => !Items.IsHarvest(item) ? null : (item - Items.Snowball) switch
    {
        0 => Snowball(),
        1 => Ice(),
        2 => FrostShard(),
        3 => Fur(),
        4 => FrostDust(),
        5 => PenguinDown(),
        6 => Frostberries(),
        7 => Saffron(),
        8 => FirResin(),
        9 => Peat(),
        10 => Amber(),
        11 => Cattail(),
        12 => CottonGrass(),
        13 => StriderQuill(),
        14 => LanternBulb(),
        15 => SporeDust(),
        16 => GlowWing(),
        17 => Fiddleheads(),
        18 => StalkWood(),
        19 => CapLeather(),
        20 => SnailSilver(),
        21 => Charwood(),
        22 => Obsidian(),
        23 => Pumice(),
        24 => Sulphur(),
        25 => IvoryStone(),
        26 => CypressWood(),
        27 => MarbleDust(),
        28 => OldGold(),
        29 => Bananas(),
        30 => Pineapple(),
        31 => Coconut(),
        32 => Coral(),
        33 => ParrotFeather(),
        34 => Apple(),
        35 => Pear(),
        36 => Plum(),
        37 => GrilledPineapple(),
        38 => CoconutMilk(),
        39 => IceArrow(),
        _ => null,
    };

    static PixelCanvas Snowball() => Sprites.Sprite(
    [
        "......edc.......",
        "....efeeeec.....",
        "...ffffeeedc....",
        "..ffffffeedcb...",
        "..ffffffeedcb...",
        ".effffffeedcbb..",
        ".effffffeeddbb..",
        ".efffffedddcaa..",
        ".eefffeedddcaa..",
        ".deeeeeeddcaaa..",
        "..ddeeeddccaa...",
        "..cdddddccbba...",
        "...ccdcccbba....",
        "....bbbbbaa.....",
        "......aba.......",
        "................",
    ], new Pal { { 'a', "#7f9cc8" }, { 'b', "#a3bfe0" }, { 'c', "#c6daf0" }, { 'd', "#e2eefa" }, { 'e', "#f6fbff" }, { 'f', "#ffffff" } });

    static PixelCanvas Ice() => Sprites.Sprite(
    [
        "..hhhhhhhhhhhh..",
        ".hhhhhhhhhhhhhe.",
        "hhhhhhhhhhhhhhhe",
        "hhhhhehhhhhhehhe",
        "hhehhfehhehhfhee",
        "fefehffeefeeffeb",
        "fgffefddffffddcb",
        "fgfffddddffdddcb",
        "ffffdddddddddccb",
        "fdddddddgfdddccb",
        "fdddffdggfddcccb",
        "fddfgfdgfdddccbb",
        "fddffddddddcccbb",
        "fddddddcdddcccbb",
        "ddcdddccccdccbba",
        ".cccbcccbbcbbba.",
    ], new Pal { { 'a', "#34669a" }, { 'b', "#4884bc" }, { 'c', "#68aadb" }, { 'd', "#8ccbee" }, { 'e', "#c6d6f0" }, { 'f', "#b6e8fb" }, { 'g', "#f0fcff" }, { 'h', "#ffffff" } });

    static PixelCanvas FrostShard() => Sprites.Sprite(
    [
        "................",
        "........fe......",
        ".......gfeb.....",
        "......ggfebb....",
        "......fffebb....",
        ".....efffebb....",
        ".....eeefebb.fff",
        "dd...eddddbbffff",
        "eedd.edddcacfffd",
        "eeeccedddcaeeffb",
        "eeebbddddbbeeeeb",
        "eeecbddddceeeec.",
        ".cccbdddcceeeea.",
        "..ccccddcceeea..",
        "..cc...dc..da...",
        "................",
    ], new Pal { { 'a', "#2f5f9a" }, { 'b', "#4a86bf" }, { 'c', "#6fabd8" }, { 'd', "#97cbe8" }, { 'e', "#c2e6f4" }, { 'f', "#e8f8fc" }, { 'g', "#ffffff" } });

    static PixelCanvas Fur() => Sprites.Sprite(
    [
        "...ee......ee...",
        "..edda....edda..",
        ".edddde..edddda.",
        ".adddddeeddddca.",
        "..aeddbdddbdca..",
        "...edbddcddba...",
        "..eddddbddddca..",
        ".eddbddcddbddca.",
        ".eddddbddbdddca.",
        ".edbdddcdddbdca.",
        "..eddbdddbddca..",
        "..eddddbddddca..",
        ".eddbdddddbddca.",
        "eddddaeddaedddca",
        "addda..eca.addca",
        ".aaa...aa...aaa.",
    ], new Pal { { 'a', "#7480a2" }, { 'b', "#aab4cc" }, { 'c', "#b8c0d6" }, { 'd', "#e8ecf6" }, { 'e', "#ffffff" } });

    static PixelCanvas FrostDust() => Sprites.Sprite(
    [
        "................",
        "....c....b......",
        "...cec..........",
        "....c......c....",
        "...........e....",
        "..b....b..cec...",
        "...........e....",
        ".......ab..c....",
        ".....abdda......",
        "....addedba..b..",
        "...adeddddba....",
        "..addddedddba...",
        "..adedddddedba..",
        ".abddddeddddbba.",
        "..aabbbbbbbbaa..",
        "................",
    ], new Pal { { 'a', "#4f7fb4" }, { 'b', "#7fb4dc" }, { 'c', "#a8dcf4" }, { 'd', "#c0e4f6" }, { 'e', "#ffffff" } });

    static PixelCanvas PenguinDown() => Sprites.Sprite(
    [
        "..........aa....",
        ".........abba...",
        "........abbca...",
        ".......abccba...",
        "......abccbba...",
        ".....abcbbba....",
        ".....acbbbad....",
        "....abbbbadd....",
        "...d.abaaded....",
        "..d.ddddeeed....",
        "...deedeeed.....",
        "...deeeeed.d....",
        "..ddeeedd.......",
        "...dedd.d.......",
        "..c.d...........",
        "................",
    ], new Pal { { 'a', "#3c4568" }, { 'b', "#5c688e" }, { 'c', "#8f9cc0" }, { 'd', "#c8d4e8" }, { 'e', "#ffffff" } });

    static PixelCanvas Frostberries() => Sprites.Sprite(
    [
        "..........gg....",
        ".....gg..geec...",
        "....geeggeec....",
        "....ceeeeec.ii..",
        ".....ceeeb.iiih.",
        "...ii..cb.fiihd.",
        "..iiih..b.fdhdd.",
        ".ffihd.bbbfddda.",
        ".fddddb..b.faa..",
        ".fddda...b......",
        "..aaa..fiiid....",
        ".......fihhd....",
        ".......fdddda...",
        ".......fdddaa...",
        "........aaaa....",
        "................",
    ], new Pal { { 'a', "#8c1f38" }, { 'b', "#6a4a3c" }, { 'c', "#35684c" }, { 'd', "#d63a44" }, { 'e', "#5c9c5c" }, { 'f', "#ff8a7c" }, { 'g', "#9ccf86" }, { 'h', "#c6d6f0" }, { 'i', "#ffffff" } });

    static PixelCanvas Saffron() => Sprites.Sprite(
    [
        "...a..c..a......",
        "....a.c.a..a....",
        "....ac.ca.a.....",
        ".....cacca......",
        ".....acaca......",
        "......cac.......",
        ".....deded......",
        ".....bdbdb......",
        "......cac.......",
        ".....acaca......",
        "....caccaca.....",
        "...ac.cac.ca....",
        "...c.ac.ca.c....",
        "..a.c..c..c.a...",
        "....a..a..a.....",
        "................",
    ], new Pal { { 'a', "#b03418" }, { 'b', "#a8742c" }, { 'c', "#f0662e" }, { 'd', "#d8a848" }, { 'e', "#fbe49c" } });

    static PixelCanvas FirResin() => Sprites.Sprite(
    [
        "....ffffff......",
        "..ffgghgggff....",
        "..fghgggghggf...",
        ".fggggijggggge..",
        ".fghgijkjgghgb..",
        ".fgggijkjggggb..",
        "..fggijjjiggb...",
        "..cdgijkjjida...",
        "...cbijkkjji....",
        ".....ijjkjjji...",
        "......ijjkkjji..",
        ".......ijklkji..",
        ".......ijkkjji..",
        "........ijjji...",
        ".........iii....",
        "................",
    ], new Pal { { 'a', "#33201f" }, { 'b', "#3a2522" }, { 'c', "#3b2622" }, { 'd', "#4a3028" }, { 'e', "#4c3129" }, { 'f', "#5a3b2f" }, { 'g', "#6b4636" }, { 'h', "#8a6048" }, { 'i', "#b25c1c" }, { 'j', "#e48e2c" }, { 'k', "#fac654" }, { 'l', "#fff4c0" } });

    static PixelCanvas Peat() => Sprites.Sprite(
    [
        "................",
        "....kjkkjjkk....",
        "..kkjjjkjjjjkk..",
        ".kjjkjjjjjkjjjk.",
        "kjjjjjkjjjjjjkkh",
        "hkhjkkkhjkkhkhkh",
        "ghghgghghgghgghc",
        "iigggggggiigggaf",
        "gggggiigggggggaf",
        "ggggggggggggiiaf",
        "giigggggiigggaaf",
        "gggggigggggggaaf",
        "dggigggggggaaaf.",
        ".dbebbbbbbbfff..",
        "................",
        "................",
    ], new Pal { { 'a', "#2e1e1a" }, { 'b', "#37241d" }, { 'c', "#372d20" }, { 'd', "#422b21" }, { 'e', "#422d23" }, { 'f', "#3d2e33" }, { 'g', "#553828" }, { 'h', "#566034" }, { 'i', "#8a6444" }, { 'j', "#8e9a4e" }, { 'k', "#c2c878" } });

    static PixelCanvas Amber() => Sprites.Sprite(
    [
        "................",
        "......ffff......",
        "...fffhheef.....",
        "..fhhheeeedd....",
        ".fhhheeeeeedd...",
        ".fhheeeeeeeddb..",
        "fhheeeeeeeddddb.",
        "fheeeeeeedddddb.",
        "feeeeeeedddcddb.",
        "feeeeedddcccgdb.",
        "fdeeedddccgggb..",
        "bddddddccggggb..",
        ".bdddcccggggba..",
        "..bbcccgggbba...",
        "....bbbbbbaa....",
        "................",
    ], new Pal { { 'a', "#7a3614" }, { 'b', "#a8541a" }, { 'c', "#dc7c24" }, { 'd', "#f09a34" }, { 'e', "#ffc456" }, { 'f', "#ffd684" }, { 'g', "#ffe79a" }, { 'h', "#fffbe6" } });

    static PixelCanvas Cattail() => Sprites.Sprite(
    [
        ".....h..........",
        ".....h..........",
        "....fcc.........",
        "...fcccb........",
        "...fccca....h...",
        "...fccca....h...",
        "...fccca...fcc..",
        "...fccca..fcccb.",
        "...fccca..fccca.",
        "...fccca..fccca.",
        "g...cca...fccca.",
        "gd...e..g.fccca.",
        ".gd..e.gd..cca..",
        ".gdd.egdd..ee...",
        "..gddedd.ge.....",
        "...gdeddee......",
    ], new Pal { { 'a', "#693823" }, { 'b', "#794328" }, { 'c', "#96562f" }, { 'd', "#6a8c48" }, { 'e', "#7a9450" }, { 'f', "#d08c58" }, { 'g', "#b4cc78" }, { 'h', "#d8b88c" } });

    static PixelCanvas CottonGrass() => Sprites.Sprite(
    [
        "....fff.........",
        "...feeec........",
        "..feeeeec..ff...",
        "..feeeeec.feec..",
        "...eeeec.feeeec.",
        "....cbc..feeeeec",
        ".ff..b...eeeeec.",
        "feec.b....cecc..",
        "eeeecb.....b....",
        "eeeecb....b.....",
        ".cec..b...b.....",
        "..b...b..b......",
        "...b..b.b.d.....",
        "..d.b.bbba......",
        "...d.bbbad......",
        "....dabad.......",
    ], new Pal { { 'a', "#7c8c48" }, { 'b', "#8c8a50" }, { 'c', "#bdb6b0" }, { 'd', "#c2c878" }, { 'e', "#f3eee2" }, { 'f', "#ffffff" } });

    static PixelCanvas StriderQuill() => Sprites.Sprite(
    [
        ".............d..",
        "...........dffd.",
        "..........dffcd.",
        ".........dffccd.",
        "........dffccbd.",
        ".......dffccbd..",
        "......dffccbd...",
        ".....dfffcbd....",
        "....dffffbd.....",
        "....dffffd......",
        "...dfeffd.......",
        "...dfedd........",
        "...de...........",
        "..ee............",
        ".ee.............",
        "a...............",
    ], new Pal { { 'a', "#4a3a3c" }, { 'b', "#4f688c" }, { 'c', "#7c94b4" }, { 'd', "#a8b4c4" }, { 'e', "#d8b478" }, { 'f', "#f4f8fc" } });

    static PixelCanvas LanternBulb() => Sprites.Sprite(
    [
        "................",
        ".....aa.........",
        "....acca........",
        "....aa.ca.......",
        "........ca......",
        ".......aca......",
        "......accca.....",
        ".....bbdddbb....",
        "....bddeedddb...",
        "...bddeeeeddb...",
        "...bdeeeeeddb...",
        "...bddeeedddb...",
        "....bddeeddb....",
        ".....bddddb.....",
        "......bbbb......",
        "................",
    ], new Pal { { 'a', "#2c6a64" }, { 'b', "#2c94a4" }, { 'c', "#54a88c" }, { 'd', "#64e0d0" }, { 'e', "#f4fffc" } });

    static PixelCanvas SporeDust() => Sprites.Sprite(
    [
        "....d...........",
        ".........d......",
        "..d...e.........",
        "......d....e....",
        "...........d....",
        "....bbccbb......",
        "...bccbbccb..d..",
        "..bcb....bcb....",
        "..bcdeeeedcb....",
        ".bcdefeeeedcb...",
        ".bceeeefeeecb...",
        ".bccdeeeedcca...",
        ".bcccccccccca...",
        "..bcccccccca....",
        "...aaccccaa.....",
        ".....aaaa.......",
    ], new Pal { { 'a', "#4c3c34" }, { 'b', "#6c5848" }, { 'c', "#a08868" }, { 'd', "#9c8cc8" }, { 'e', "#d8c8f4" }, { 'f', "#ffffff" } });

    static PixelCanvas GlowWing() => Sprites.Sprite(
    [
        "................",
        ".......aa.......",
        "......abba......",
        ".....abebba.....",
        "....abeddbba....",
        "...abeddddbba...",
        "..abeddcdddbba..",
        "..abedddcdddba..",
        ".abedddddcddbba.",
        ".abeddcdddcddba.",
        ".abbeddcdddcdba.",
        "..abbdddcddbba..",
        "...aabbddbbaa...",
        "..ab.aabbaa.ba..",
        "..a....aa....a..",
        "................",
    ], new Pal { { 'a', "#3c4c8c" }, { 'b', "#6484c8" }, { 'c', "#5ca8d8" }, { 'd', "#9cdcf4" }, { 'e', "#f4fcff" } });

    static PixelCanvas Fiddleheads() => Sprites.Sprite(
    [
        "................",
        "..acca..........",
        ".aceeca..acca...",
        ".ceaaec.aceeca..",
        ".cecaec.ceaaec..",
        ".acacea.cecaec..",
        "...acea.acacea..",
        "...aca....aec...",
        "..acea...acea...",
        "..aca...acea....",
        "...aca.acca.....",
        "...accacea......",
        "..bdbdbdbdb.....",
        "...bbbbbbb......",
        "...ac.ac.aa.....",
        "................",
    ], new Pal { { 'a', "#3c7c8c" }, { 'b', "#8c7448" }, { 'c', "#74bcc0" }, { 'd', "#d0b47c" }, { 'e', "#c8f4ec" } });

    static PixelCanvas StalkWood() => Sprites.Sprite(
    [
        "........hhhh....",
        "......hhcccca...",
        ".....hckcckcca..",
        ".....accccccca..",
        "......elelele...",
        "........nng.....",
        "...ddmmmnnmmm...",
        "..djjdmmmmmmmmm.",
        ".djjjjdiiiiiiii.",
        ".djkkjdiiiiffii.",
        ".djkkjdiiiiiiii.",
        ".djjjjdffffffff.",
        ".djjjjdffffffff.",
        "..djjdbbbbbbbbb.",
        "...ddbbbbbbbbb..",
        "................",
    ], new Pal { { 'a', "#2c508f" }, { 'b', "#6a618a" }, { 'c', "#4f86c8" }, { 'd', "#80789e" }, { 'e', "#49a8dc" }, { 'f', "#9c93ba" }, { 'g', "#b0a8cc" }, { 'h', "#8fc0ec" }, { 'i', "#c4bcda" }, { 'j', "#dcd6ec" }, { 'k', "#cfe8f8" }, { 'l', "#c4f4ff" }, { 'm', "#f0ecfa" }, { 'n', "#f4f0fc" } });

    static PixelCanvas CapLeather() => Sprites.Sprite(
    [
        "................",
        "....aaaaa.......",
        "..aabbbbbaaa....",
        ".abbdbbbbbbbaa..",
        ".abbbbbdbbbbbba.",
        "abbbbbbbbbbdbba.",
        "abdbbbbbbbbbbbba",
        "abbbbdbbbbbbbbba",
        ".abbbbbbbdbbbba.",
        ".abbbbbbbbbbba..",
        "..aabbdbbbbaa...",
        "..ceaaaaaaaec...",
        "..ceeeeeeeeec...",
        "...cceeeeecc....",
        ".....ccccc......",
        "................",
    ], new Pal { { 'a', "#3f4a94" }, { 'b', "#5f78cc" }, { 'c', "#8c84a8" }, { 'd', "#a4c4f4" }, { 'e', "#d8d0e4" } });

    static PixelCanvas SnailSilver() => Sprites.Sprite(
    [
        "................",
        ".....cccccc.....",
        "....cehheeec....",
        "....aaaaaaaa....",
        "...bhfffffffb...",
        "..bhfddddddffb..",
        "..bhddgghgddfb..",
        "..bfdgghhggdfb..",
        "..bfdghhgggdfb..",
        "..bfdgggghgdfb..",
        "..bfddghggddfb..",
        "..bffddddddffb..",
        "...bffffffffb...",
        "....bbbbbbbb....",
        "................",
        "................",
    ], new Pal { { 'a', "#54506c" }, { 'b', "#5f7f98" }, { 'c', "#7c7494" }, { 'd', "#8ca8c4" }, { 'e', "#b0a8c8" }, { 'f', "#b8dce4" }, { 'g', "#d4ecf4" }, { 'h', "#ffffff" } });

    static PixelCanvas Charwood() => Sprites.Sprite(
    [
        "................",
        "................",
        "....ffffffff....",
        "..eehkhhhkhhff..",
        ".egghhhkhhhhhhf.",
        "egjjghhhhhkhhhhf",
        "ijlljghkhhhhhkhd",
        "ijlmljhhhhkhhhhd",
        "ejlljghhkhhhhhhd",
        "egjjghhhhhhkhhbc",
        ".egghhkhhhhhhbc.",
        "..ebbhhhhkbbbc..",
        "...ccbbbbbacc...",
        ".....cccccc.....",
        "................",
        "................",
    ], new Pal { { 'a', "#2a252a" }, { 'b', "#382f33" }, { 'c', "#3a333e" }, { 'd', "#3f353a" }, { 'e', "#622e28" }, { 'f', "#483d44" }, { 'g', "#8c2c1c" }, { 'h', "#594b54" }, { 'i', "#8a462e" }, { 'j', "#dc5c28" }, { 'k', "#8d7a84" }, { 'l', "#f8a84c" }, { 'm', "#ffe8b0" } });

    static PixelCanvas Obsidian() => Sprites.Sprite(
    [
        ".....ig.........",
        "....iiccc.......",
        "..iiiicccc......",
        "..iiiiccccc.....",
        "..hiiiccccc.....",
        "..hiiicccccb....",
        "..hiiiecccca....",
        ".ehiieeeccce....",
        "..hieeeeeeihf...",
        "..hheeeeeeihcc..",
        "..eeeeeeehihcc..",
        "..eeeeeeehieed..",
        "..eeeeeeehheee..",
        "..eeeeeeeeeeee..",
        "..........e.....",
        "................",
    ], new Pal { { 'a', "#161223" }, { 'b', "#211c31" }, { 'c', "#342c4a" }, { 'd', "#3c3353" }, { 'e', "#574c74" }, { 'f', "#60577a" }, { 'g', "#837c9b" }, { 'h', "#8c82aa" }, { 'i', "#d2ccec" } });

    static PixelCanvas Pumice() => Sprites.Sprite(
    [
        "................",
        "......fffff.....",
        "...fffeeeeeff...",
        "..feeedeeeeeec..",
        ".feeaeeeedaeeec.",
        ".feeeeeeeeeedec.",
        "feedaeeeeeeeaecc",
        "feedaaeedaeeeebc",
        "feeeeeeedaaeecbc",
        ".eeeedeeeeeeccb.",
        ".cedaeeeeedaccb.",
        "..ceeeedeeeccbb.",
        "...ccceeeccbbb..",
        ".....ccbbbbb....",
        "................",
        "................",
    ], new Pal { { 'a', "#6e5f68" }, { 'b', "#7a6c7a" }, { 'c', "#a89aa0" }, { 'd', "#b0a2a0" }, { 'e', "#d8ccc4" }, { 'f', "#fbf4ea" } });

    static PixelCanvas Sulphur() => Sprites.Sprite(
    [
        "................",
        "...edd..........",
        "...ffdddd.......",
        "..efffdddd......",
        "..efffedccc.....",
        ".effffebbff.....",
        ".effffdbbfffcc..",
        ".efffddccfffccc.",
        ".efeddddcfffbbb.",
        ".eeeddddeffdbbb.",
        ".ffecccdedddbbb.",
        ".ffeccccddddcb..",
        ".eccccb..dddca..",
        "...ccc..........",
        "....c...........",
        "................",
    ], new Pal { { 'a', "#7a5a14" }, { 'b', "#a8821c" }, { 'c', "#d4b02a" }, { 'd', "#f0d648" }, { 'e', "#fcf090" }, { 'f', "#fffcd2" } });

    static PixelCanvas IvoryStone() => Sprites.Sprite(
    [
        ".gggggggggggggg.",
        "gfffffgfffffffdd",
        "gffffdgffffffddb",
        "gfffddgfffffdddb",
        "bbbbbbbbbbbbbbbb",
        "eeeeeeaeeeeeeeab",
        "eccccbaecccccbab",
        "ecccbbaeccccbbab",
        "aaaaaaaaaaaaaaab",
        "eeaeeeeeeaeeeeea",
        "cbaeccccbaecccba",
        "bbaecccbbaeccbba",
        "aaaaaaaaaaaaaaab",
        "eeeeaeeeeeeeaeeb",
        "eccbaecccccbacbb",
        ".bbbabbbbbbbabb.",
    ], new Pal { { 'a', "#6c5448" }, { 'b', "#94785f" }, { 'c', "#bfa586" }, { 'd', "#cdb594" }, { 'e', "#dcc6a6" }, { 'f', "#e9d6b8" }, { 'g', "#fff4dc" } });

    static PixelCanvas CypressWood() => Sprites.Sprite(
    [
        "................",
        "................",
        ".....aaaaaaaa...",
        "...aabbdbbbdbaa.",
        "..accbbbdbbbbba.",
        ".aceecbbbbbdbbba",
        ".ceffecbdbbbbdba",
        "aefeefebbbbbbbba",
        "aefeefebbbdbbbba",
        ".ceffecbbbbbbdba",
        ".aceecbbdbbbbbba",
        "..accbbbbbbdbba.",
        "...aabbbdbbbaa..",
        ".....aaaaaaa....",
        "................",
        "................",
    ], new Pal { { 'a', "#5c3828" }, { 'b', "#94603c" }, { 'c', "#b07c4c" }, { 'd', "#c08c5c" }, { 'e', "#e0b47c" }, { 'f', "#fce0ac" } });

    static PixelCanvas MarbleDust() => Sprites.Sprite(
    [
        "................",
        "......d.........",
        "..........c.....",
        "....c...........",
        "......cdc...d...",
        ".....cdddc......",
        "....cdddddc.....",
        "...cdddcddda....",
        "..cddbdddddda...",
        "..cdddddbddca...",
        ".cddcdddddddca..",
        ".adddddbddccaa..",
        "..aaccccccaaa...",
        "....aaaaaa......",
        "................",
        "................",
    ], new Pal { { 'a', "#a89ca0" }, { 'b', "#e8b848" }, { 'c', "#dcd4cc" }, { 'd', "#ffffff" } });

    static PixelCanvas OldGold() => Sprites.Sprite(
    [
        "ffffffffffff....",
        "daaaaaaaaadd....",
        "fgeeeeeeeedd....",
        "fgeeeeeeeedd....",
        "fgbeeceebedd....",
        "dgeeeeeeeeda....",
        ".fgeeeeeedd.....",
        ".dgeeeeeeda.....",
        "..deeeeeda......",
        "...ddedda.......",
        "....fed..ffff...",
        "....fed.fgeeed..",
        "...feeddeeddeed.",
        "..fgeeeddedeedd.",
        ".fgeeeeeddeedda.",
        ".daaaaaaa.aaaa..",
    ], new Pal { { 'a', "#704416" }, { 'b', "#d4343c" }, { 'c', "#3c84c8" }, { 'd', "#b67a24" }, { 'e', "#edbb44" }, { 'f', "#fff0a0" }, { 'g', "#fffce0" } });

    static PixelCanvas Bananas() => Sprites.Sprite(
    [
        "..........ff....",
        ".........fdb....",
        "........iddb....",
        ".......ihhhag...",
        ".....iihhhghg...",
        "....ihhhhgihgg..",
        "...ihhhhgihhgg..",
        "..ihhhhgihhggg..",
        "..ihhhggihhghg..",
        ".ihhhggihhgghgg.",
        ".ihhgg.ihhgghgg.",
        ".fhgg..ihgg.hhg.",
        "..ec...fhgg.ihg.",
        "........ec..ihg.",
        "............fhg.",
        ".............ec.",
    ], new Pal { { 'a', "#4c3a20" }, { 'b', "#504524" }, { 'c', "#674c21" }, { 'd', "#5c6c30" }, { 'e', "#a1862f" }, { 'f', "#8a9a44" }, { 'g', "#c88c24" }, { 'h', "#f6d23e" }, { 'i', "#fff6a0" } });

    static PixelCanvas Pineapple() => Sprites.Sprite(
    [
        "...f...c...f....",
        "....f.fc.f.c....",
        "..ff.fccfc.cf...",
        "...fcfccfccc....",
        "....fcccccb.....",
        ".....bcccb......",
        "....gedegdd.....",
        "...gedegdedd....",
        "..gedegdegdda...",
        "..edegdegdeda...",
        "..degdegdegda...",
        "..egdegdegdda...",
        "..gdegdegdeaa...",
        "...degdegdda....",
        "....dgdedda.....",
        "......aaaa......",
    ], new Pal { { 'a', "#7c4420" }, { 'b', "#35683c" }, { 'c', "#5a9c44" }, { 'd', "#c47a28" }, { 'e', "#f2b43c" }, { 'f', "#a8d86c" }, { 'g', "#ffe682" } });

    static PixelCanvas Coconut() => Sprites.Sprite(
    [
        "...nnlnll.......",
        "..oonnnnlh......",
        ".nooonnnnfd.....",
        ".nooonnnnff.....",
        "onooonnnnfae....",
        "onooonnnlfak....",
        "nnooonnnllarr...",
        "nnnoollnlfarsrp.",
        "nnnnnnlllfrssqp.",
        ".nlnnnfllrrssqrp",
        ".lflllffnrrrrrrp",
        "..fflffoorrrrrrj",
        "...dcbboooorrrfb",
        ".......lnnnnllfb",
        "........lnnlllb.",
        ".........miggb..",
    ], new Pal { { 'a', "#3a2018" }, { 'b', "#41241b" }, { 'c', "#48291e" }, { 'd', "#49291e" }, { 'e', "#453032" }, { 'f', "#583224" }, { 'g', "#5f3727" }, { 'h', "#693e2b" }, { 'i', "#683f2c" }, { 'j', "#61493d" }, { 'k', "#654f45" }, { 'l', "#7a4a32" }, { 'm', "#7c4f36" }, { 'n', "#a06c48" }, { 'o', "#c69468" }, { 'p', "#ead9c0" }, { 'q', "#d8e6e4" }, { 'r', "#fff6e6" }, { 's', "#f2faf6" } });

    static PixelCanvas Coral() => Sprites.Sprite(
    [
        "....c.....c.....",
        "...cbb...cbb..c.",
        "...bba...bba.cbb",
        "c..bba.c.bba.bba",
        "bb.bbbcbbba..bba",
        "bba.bbbabba.cbba",
        "bbbcbba.bbbcbba.",
        ".bbbbba.bbbbba..",
        "..bbbbbcbbbaa...",
        "...aabbbbba.....",
        ".....bbbba......",
        ".....bbbba......",
        ".....bbbba......",
        "....cbbbbba.....",
        "...cbbbbbbba....",
        "...aaaaaaaa.....",
    ], new Pal { { 'a', "#9c2432" }, { 'b', "#e8523e" }, { 'c', "#ffb49c" } });

    static PixelCanvas ParrotFeather() => Sprites.Sprite(
    [
        "............ddd.",
        "..........ddbbd.",
        ".........dbbbib.",
        "........dbbbibbd",
        ".......dbbbibbd.",
        "......hbbbibbd..",
        ".....hfffifbd...",
        "....hfffiffh....",
        "...gccfiffh.....",
        "..eacciccg......",
        "..eaaiccg.......",
        ".eaaiaae........",
        ".eaiaae.........",
        "..iae...........",
        ".i..............",
        "i...............",
    ], new Pal { { 'a', "#2e74c4" }, { 'b', "#dc3c3c" }, { 'c', "#48a058" }, { 'd', "#ff8a6c" }, { 'e', "#7cc0f0" }, { 'f', "#f0b838" }, { 'g', "#9cdc7c" }, { 'h', "#ffe68a" }, { 'i', "#fff6e4" } });

    static PixelCanvas Apple() => Sprites.Sprite(
    [
        "................",
        "........j.llli..",
        ".......jfllll...",
        ".....kkhflli....",
        "....kkkkkhd.....",
        "...kmmkkkhhd....",
        "..kmmmkkkhhge...",
        "..kmmmkkkhggc...",
        "..kmmmkkkhgdb...",
        "..kkkkkkhhgdb...",
        "..kkkkkhhggdb...",
        "..ghhhhhgggaa...",
        "...ghhhgggaa....",
        "....dggddaa.....",
        ".....ecbba......",
        "................",
    ], new Pal { { 'a', "#5c1420" }, { 'b', "#671622" }, { 'c', "#721b23" }, { 'd', "#8e1f28" }, { 'e', "#8e2427" }, { 'f', "#7a4e34" }, { 'g', "#c0342e" }, { 'h', "#e2563c" }, { 'i', "#5f9c40" }, { 'j', "#a87850" }, { 'k', "#f58a5c" }, { 'l', "#8cc458" }, { 'm', "#ffc49a" } });

    static PixelCanvas Pear() => Sprites.Sprite(
    [
        "...........gg...",
        "........bgggg...",
        ".......ebggc....",
        ".....ijihd......",
        ".....ijihfa.....",
        ".....iiihfa.....",
        "....iiiihfa.....",
        "...ijiiifffd....",
        "...ijjiiihfd....",
        "..iijjiiihfda...",
        "..hiiiiihhfda...",
        "...iiiihhfda....",
        "...fhhhhffda....",
        "....ffffdda.....",
        ".....dddaa......",
        "................",
    ], new Pal { { 'a', "#5f5a1c" }, { 'b', "#7a4e34" }, { 'c', "#5f9c40" }, { 'd', "#8c8a28" }, { 'e', "#a87850" }, { 'f', "#b8b236" }, { 'g', "#8cc458" }, { 'h', "#dcd24e" }, { 'i', "#f2ea80" }, { 'j', "#fffac0" } });

    static PixelCanvas Plum() => Sprites.Sprite(
    [
        "........m.......",
        "........jooool..",
        ".......mjoool...",
        ".....nnnooo.....",
        "....nnnnkkg.....",
        "...nppnnnkkh....",
        "..npppnnnkkif...",
        "..npppnnnkiic...",
        "..nnppnnnkieb...",
        "..nnnnnnkkieb...",
        "..nnnnnkkiieb...",
        "..ikkkkkiiiad...",
        "...ikkkiiead....",
        "....hiieeeb.....",
        ".....fcbbb......",
        "................",
    ], new Pal { { 'a', "#46265e" }, { 'b', "#4e2c6a" }, { 'c', "#543272" }, { 'd', "#503a66" }, { 'e', "#562e70" }, { 'f', "#492863" }, { 'g', "#562e72" }, { 'h', "#562e73" }, { 'i', "#663a86" }, { 'j', "#7a4e34" }, { 'k', "#8a5ab0" }, { 'l', "#5f9c40" }, { 'm', "#a87850" }, { 'n', "#b488d2" }, { 'o', "#8cc458" }, { 'p', "#dcbef0" } });

    static PixelCanvas GrilledPineapple() => Sprites.Sprite(
    [
        "..b.............",
        "...b..cccc......",
        "....bcddddcc....",
        "...cdbdeedddc...",
        "..cdaabaaaaddc..",
        "..cdddcbcddddc..",
        ".cdaaa...aaaadc.",
        ".cddd.....cdddc.",
        ".cdaaa...aaaada.",
        ".cddddccbddddda.",
        "..cdaaaaabaada..",
        "..cddeddddbdda..",
        "...acddddddba...",
        "....aaaaaaa.b...",
        ".............b..",
        "................",
    ], new Pal { { 'a', "#8c4c1c" }, { 'b', "#a87848" }, { 'c', "#c87c1c" }, { 'd', "#fcc83c" }, { 'e', "#fff0a0" } });

    static PixelCanvas CoconutMilk() => Sprites.Sprite(
    [
        ".........fk.....",
        "........fk......",
        "........kf......",
        ".......fk..gjg..",
        "....cccfccgjijg.",
        "..cclllkllgiijg.",
        ".cllkkkkkklgjg..",
        ".clkkkkkkkklc...",
        ".cellkkkkllec...",
        ".cheelllleeec...",
        ".cheeeeeeeeea...",
        ".ceheeeeeeeeb...",
        "..ceeeeeeeeb....",
        "...cceeeebb.....",
        ".....dbbb.......",
        "................",
    ], new Pal { { 'a', "#492d22" }, { 'b', "#543527" }, { 'c', "#5c3c2c" }, { 'd', "#684432" }, { 'e', "#8c6044" }, { 'f', "#dc4c54" }, { 'g', "#d08c1c" }, { 'h', "#bc8c68" }, { 'i', "#f8a440" }, { 'j', "#fce07c" }, { 'k', "#f4f4fc" }, { 'l', "#ffffff" } });

    static PixelCanvas IceArrow() => Sprites.Sprite(
    [
        "........m.ab",
        ".........aab",
        "......m.aacc",
        ".......aaccd",
        ".......eacd.",
        "......efg.m.",
        ".....efg....",
        "..hiefg.....",
        ".hiefgj.....",
        "hiefgjk.....",
        "iefgjk......",
        ".fgjk.......",
    ], new Pal { { 'a', "#f4fdff" }, { 'b', "#bfe4fa" }, { 'c', "#8ac4ec" }, { 'd', "#4f86c4" }, { 'm', "#bfe4fa" }, { 'e', "#e2b375" }, { 'f', "#b57b46" }, { 'g', "#6f432c" }, { 'h', "#9cb0d6" }, { 'i', "#e2ecfb" }, { 'j', "#6f92cc" }, { 'k', "#43619c" } });
}
