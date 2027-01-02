// What the far lands' chests alone hold, as it lies in the bag (decision 0283). Written by tools/mockups/export_farfinds.py from farfinds.py. Never edited by hand.

#nullable enable

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    // One of them by its number, as they stand in Items.FarFinds.cs; null for what is none.
    static PixelCanvas? FarFinds(ushort item) => !Items.IsFarFind(item) ? null : (item - Items.SnowSling) switch
    {
        0 => SnowSling(),
        1 => IceSkates(),
        2 => FrostMirror(),
        3 => WarmMittens(),
        4 => BogClub(),
        5 => LilySandals(),
        6 => BulbPendant(),
        7 => SporeSatchel(),
        8 => LightLash(),
        9 => HandCannon(),
        10 => PumiceSoles(),
        11 => SmithsApron(),
        12 => Discus(),
        13 => MessengersSandals(),
        14 => SunStone(),
        15 => TwinBoomerangs(),
        16 => FeatherAnklet(),
        17 => GrannysNeedles(),
        18 => Horseshoe(),
        19 => Hourglass(),
        _ => null,
    };

    static PixelCanvas SnowSling() => Sprites.Sprite(
    [
        "..bd.......bd...",
        "..bda.....bda...",
        "..fda.....bdf...",
        "..cbda...bdac...",
        "..c.bda.bda.c...",
        "..cc.bdbda.cc...",
        "...cfgggfacc....",
        "...fgggggfc.....",
        "...fgggggea.....",
        "...fggggeea.....",
        "....feeeea......",
        ".....bdda.......",
        ".....bda........",
        ".....fdf........",
        ".....bda........",
        ".....bba........",
    ], new Pal { { 'a', "#44291f" }, { 'b', "#6b4630" }, { 'c', "#b04848" }, { 'd', "#a8744a" }, { 'e', "#a8bcdc" }, { 'f', "#dfe9f8" }, { 'g', "#ffffff" } });

    static PixelCanvas IceSkates() => Sprites.Sprite(
    [
        "................",
        "..bcb...........",
        "..bccb..bcb.....",
        "..bgcb..bccb....",
        "..bccb..bgcb....",
        "..bgccb.bccb....",
        "..bccccbbgccb...",
        "..bcccccbccccb..",
        "..aaaaaabcccccb.",
        "...e..e.aaaaaaa.",
        "..fffffff.e..e..",
        ".fhhhhhhhffffff.",
        "..ddddddfhhhhhhf",
        ".........dddddd.",
        "................",
        "................",
    ], new Pal { { 'a', "#43291f" }, { 'b', "#6e2c3c" }, { 'c', "#b04c54" }, { 'd', "#5c86b4" }, { 'e', "#8ca4c4" }, { 'f', "#9cc4de" }, { 'g', "#f0dcc8" }, { 'h', "#ffffff" } });

    static PixelCanvas FrostMirror() => Sprites.Sprite(
    [
        "....cggggc......",
        "..cgiiiiiggc....",
        ".cgijjhhhiigc...",
        ".gijjhhhhhfig...",
        "cgijhhhhhffigc..",
        "gijhhhjhhfffig..",
        "gihhhjjhffffig..",
        "gihhhjhffffdig..",
        "gihhhhffffddig..",
        "cgihhffffddigc..",
        ".gihffffdddiag..",
        ".cgiifffdiigc...",
        "..cggiiiiggaa...",
        "....caggac.bea..",
        "............bea.",
        ".............bea",
    ], new Pal { { 'a', "#33456f" }, { 'b', "#7c5038" }, { 'c', "#4f6690" }, { 'd', "#5590c4" }, { 'e', "#b8845c" }, { 'f', "#84bfe4" }, { 'g', "#9fb8d8" }, { 'h', "#b8e2f6" }, { 'i', "#e4f2fb" }, { 'j', "#ffffff" } });

    static PixelCanvas WarmMittens() => Sprites.Sprite(
    [
        "................",
        "...aba..........",
        "..abbba..aba....",
        "..abdba.abbba...",
        "..abbba.abdba...",
        "aaabdba.abbba...",
        "ababbba.abdbaaa.",
        "abbbdba.abbbaba.",
        ".abbbba.abdbbba.",
        "..abbba.abbbba..",
        "..deeed.abbba...",
        ".deeeeecdeeed...",
        ".ceeeecdeeeeec..",
        "..cccc.ceeeec...",
        "........cccc....",
        "................",
    ], new Pal { { 'a', "#7c2c3c" }, { 'b', "#c4505c" }, { 'c', "#a4aec8" }, { 'd', "#ffe2d0" }, { 'e', "#ffffff" } });

    internal static PixelCanvas BogClub() => Sprites.Sprite(
    [
        "..bbba..........",
        ".bbdbbba........",
        "bbddbbbba.......",
        "bddfbgbbba......",
        "bbdbbbbgba......",
        "abbgbbbbbba.....",
        ".abbbbgbbba.....",
        "..abbbbbbbba....",
        "...aabgbbbba....",
        ".....abbbbba....",
        "......aabbdba...",
        "........aabbba..",
        "..........aceca.",
        "...........aceca",
        "............acea",
        ".............aa.",
    ], new Pal { { 'a', "#322824" }, { 'b', "#4c3a30" }, { 'c', "#5c3828" }, { 'd', "#6e5846" }, { 'e', "#a07050" }, { 'f', "#98806a" }, { 'g', "#d8c8a0" } });

    static PixelCanvas LilySandals() => Sprites.Sprite(
    [
        "................",
        "....bbbb........",
        "..bbcfccbb......",
        ".bcfccdcccb.....",
        ".bccdeeedccb....",
        "bccdeggeedccb...",
        "bcccdeeedccba...",
        "bccccdddcbb.....",
        ".bcccccb..bbbb..",
        "..bbbbbabbcfccb.",
        "...aaaabcccdcccb",
        "......bccdeeedcb",
        "......bcdeggeecb",
        "......bccdeedccb",
        ".......bcccccba.",
        "........bbbbba..",
    ], new Pal { { 'a', "#1f3c28" }, { 'b', "#2c6a3c" }, { 'c', "#54a050" }, { 'd', "#c8688c" }, { 'e', "#f0a4bc" }, { 'f', "#a8dc80" }, { 'g', "#fff0f4" } });

    static PixelCanvas BulbPendant() => Sprites.Sprite(
    [
        "..b..........b..",
        "..be........eb..",
        "...b........b...",
        "...be......eb...",
        "....be....eb....",
        ".....beaaeb.....",
        "......adda......",
        ".....acffca.....",
        "....cffggffc....",
        "...cffggggffc...",
        "...cfggggggfc...",
        "...cffggggffc...",
        "....cffggffc....",
        ".....cffffc.....",
        "......cccc......",
        "................",
    ], new Pal { { 'a', "#2c6a64" }, { 'b', "#7c6498" }, { 'c', "#2c94a4" }, { 'd', "#64b898" }, { 'e', "#b8a0d0" }, { 'f', "#64e0d0" }, { 'g', "#f4fffc" } });

    static PixelCanvas SporeSatchel() => Sprites.Sprite(
    [
        "....bg..........",
        "...b..b...b.....",
        "..b....b........",
        ".b......b..g....",
        ".b......bb......",
        ".aaaaaaaaaa.b...",
        "adddddddddda....",
        "adidddddidda....",
        "addddiddddda....",
        "adddddehddda....",
        ".aadddhhddaa....",
        ".ffaaaaaaaaf....",
        ".fjjjjjjjjjc....",
        ".fjjjjjjjjjc....",
        "..ccccccccc.....",
        "................",
    ], new Pal { { 'a', "#3f4a94" }, { 'b', "#8c6c94" }, { 'c', "#7c7498" }, { 'd', "#6484d4" }, { 'e', "#b08838" }, { 'f', "#a8a0c0" }, { 'g', "#c8b4f0" }, { 'h', "#f0cc74" }, { 'i', "#c4dcfc" }, { 'j', "#dcd4e8" } });

    static PixelCanvas LightLash() => Sprites.Sprite(
    [
        "f.......g.......",
        ".g.....fdf......",
        "..d...g.bg......",
        ".bdf.d...b......",
        "..fdd...........",
        "...dgb..........",
        "....bda.........",
        ".....ace........",
        "......eca.......",
        ".......acca.....",
        "........acca....",
        ".........acca...",
        "..........acce..",
        "...........ecce.",
        "............eee.",
        "................",
    ], new Pal { { 'a', "#4c4480" }, { 'b', "#2c94a4" }, { 'c', "#8478c0" }, { 'd', "#5cdcd4" }, { 'e', "#d8b464" }, { 'f', "#8cf0e4" }, { 'g', "#ffffff" } });

    internal static PixelCanvas HandCannon() => Sprites.Sprite(
    [
        "................",
        ".bbba...........",
        "bcggca..........",
        "aaccggca........",
        ".facccggca......",
        "fi.accccggca....",
        "hjf.aehcccgca...",
        ".f...aehccccca..",
        "......accehcca..",
        ".......accehcab.",
        "........aacccadb",
        "..........aabddb",
        "...........bdddb",
        "..........bdddb.",
        "..........bddb..",
        "...........bb...",
    ], new Pal { { 'a', "#2e2834" }, { 'b', "#4c2c24" }, { 'c', "#54464c" }, { 'd', "#94603c" }, { 'e', "#a86c20" }, { 'f', "#f0682c" }, { 'g', "#9c8888" }, { 'h', "#f0bc54" }, { 'i', "#ffc454" }, { 'j', "#fffbe0" } });

    static PixelCanvas PumiceSoles() => Sprites.Sprite(
    [
        "................",
        "....bbb.........",
        "...bdadbb.......",
        "...bdaaddbb.....",
        "..bddaaddddb....",
        "..bdddddddddb...",
        "..hjjjjjjjjjjh..",
        "..hjgjjgjjjgjjh.",
        "..ejjjgjjjgjjje.",
        "...eeeeeeeeeee..",
        "....c..f...c....",
        "...fic.if.cif...",
        "..cijifijifjic..",
        ".cfiiffiiifiifc.",
        "..ccffffffffcc..",
        "................",
    ], new Pal { { 'a', "#2c2028" }, { 'b', "#4c3430" }, { 'c', "#b8341c" }, { 'd', "#8c6458" }, { 'e', "#8c807c" }, { 'f', "#f0782c" }, { 'g', "#a89c98" }, { 'h', "#c8bcb8" }, { 'i', "#ffc454" }, { 'j', "#ece4dc" } });

    static PixelCanvas SmithsApron() => Sprites.Sprite(
    [
        "......bbbb......",
        ".....b....b.....",
        "....bb....bb....",
        "....bddddddb....",
        "....bfdddddb....",
        "....bfdddddb....",
        "aaaaaaaaaaaaaaaa",
        "...bfdddddddb...",
        "..bdfddddddddb..",
        "..bdfdeheddddb..",
        "..bdaaagaaaadb..",
        "..bdaccgcccadb..",
        "..bdaccccccadb..",
        "..bdaaaaaaaadb..",
        "..bddddddddddb..",
        "...bbbbbbbbbb...",
    ], new Pal { { 'a', "#3c2420" }, { 'b', "#4c2c24" }, { 'c', "#744a34" }, { 'd', "#8c5c40" }, { 'e', "#64748c" }, { 'f', "#bc8c64" }, { 'g', "#c49468" }, { 'h', "#d4dce8" } });

    internal static PixelCanvas Discus() => Sprites.Sprite(
    [
        "................",
        ".....bbbbbb.....",
        "...bbcddcccbb...",
        "..bcdccccccccb..",
        ".bcdcbbbbbbcccb.",
        ".bdcbccdcccbccb.",
        "bccbccbbbbccbccb",
        "bccbcbcddcbcbcca",
        "bccbcbcdccbcbcca",
        "bccbccbbbbccbcca",
        ".bccbccccccbcca.",
        ".bcccbbbbbbccca.",
        "..bcccccccccca..",
        "...abccccccaa...",
        ".....aaaaaa.....",
        "................",
    ], new Pal { { 'a', "#7c5820" }, { 'b', "#b8882c" }, { 'c', "#f0c450" }, { 'd', "#fffbd0" } });

    static PixelCanvas MessengersSandals() => Sprites.Sprite(
    [
        "................",
        "..f......f......",
        ".fhf....fhf.....",
        "fhhhfb.fhhhfb...",
        ".fhhheb.fhhheb..",
        "..fhheb..fhheb..",
        "...ffeeb..ffeeb.",
        "...bee.eb.bee.eb",
        "...beeeeebbeeeee",
        "...cgggggccggggg",
        "...aaaaaaaaaaaaa",
        "................",
        "....d..d...d..d.",
        "..d...d..d...d..",
        "................",
        "................",
    ], new Pal { { 'a', "#6c4c1c" }, { 'b', "#8c5c24" }, { 'c', "#a87820" }, { 'd', "#8cb4dc" }, { 'e', "#e0a848" }, { 'f', "#a8b8d0" }, { 'g', "#f8d468" }, { 'h', "#ffffff" } });

    static PixelCanvas SunStone() => Sprites.Sprite(
    [
        "...b...bb...b...",
        "....b..db..b....",
        ".....bbddbb.....",
        ".b.bbddddddbb.b.",
        "..bbdaaaaaddbb..",
        "..bdaccdccadb...",
        ".bddacdedcaddb..",
        "bddacdeeedcaddbb",
        "bbdacdeeedcaddb.",
        ".bddacdedcaddb..",
        "..bdaccdccadb...",
        "..bbdaaaaaddbb..",
        ".b.bbddddddbb.b.",
        ".....bbddbb.....",
        "....b..bd..b....",
        "...b...bb...b...",
    ], new Pal { { 'a', "#b85418" }, { 'b', "#b8882c" }, { 'c', "#f09030" }, { 'd', "#f4cc54" }, { 'e', "#fffbe0" } });

    static PixelCanvas TwinBoomerangs() => Sprites.Sprite(
    [
        "................",
        "....aaaa........",
        "..aaceccaa......",
        ".acecgcccca.....",
        ".aecccaaacca....",
        "accgca...aca.bb.",
        "aecca....bbbbddb",
        "accca...bdfdgddb",
        "acgca..bdfdddddb",
        "accca..bfdddbbb.",
        ".aca..bdfgdb....",
        "..a...bfdddb....",
        "......bddddb....",
        "......bdgddb....",
        ".......bddb.....",
        "........bb......",
    ], new Pal { { 'a', "#8c2c28" }, { 'b', "#24508c" }, { 'c', "#dc5440" }, { 'd', "#4088d0" }, { 'e', "#fca48c" }, { 'f', "#9cd0f8" }, { 'g', "#fce07c" } });

    static PixelCanvas FeatherAnklet() => Sprites.Sprite(
    [
        "................",
        "................",
        "....afafafa.....",
        "..afifffifffa...",
        ".afa.......afa..",
        ".fa.........af..",
        ".afa.......afa..",
        "..affifffiffa...",
        "...aafafafaa....",
        "...b..g..c.a....",
        "..beb.i..h.da...",
        "..bebgig.hc.da..",
        "..bjb.i.cjc.djd.",
        "...e..j..h...da.",
        "...b..g..c....a.",
        "................",
    ], new Pal { { 'a', "#6c4630" }, { 'b', "#a83038" }, { 'c', "#2c7c4c" }, { 'd', "#4088d0" }, { 'e', "#f0584c" }, { 'f', "#b07c4c" }, { 'g', "#b8802c" }, { 'h', "#54bc6c" }, { 'i', "#f8cc4c" }, { 'j', "#ffffff" } });

    static PixelCanvas GrannysNeedles() => Sprites.Sprite(
    [
        "h............h..",
        "eh..........he..",
        ".eh........he...",
        "..eh......he....",
        "...eh....he.....",
        "....eh..he......",
        "...bbehhebb.....",
        "..bcfchhcfcb....",
        ".bcfcheehcfcb...",
        ".bfcheccehcfb...",
        ".bchefccfehcb...",
        ".bheccfccceha...",
        ".dgbcfccfcagd...",
        ".gd.aaccaa.dg...",
        "......aa........",
        "................",
    ], new Pal { { 'a', "#64243f" }, { 'b', "#8c3c5c" }, { 'c', "#d0708c" }, { 'd', "#c89430" }, { 'e', "#8c9cb4" }, { 'f', "#f8b4c4" }, { 'g', "#fce080" }, { 'h', "#f4f8fc" } });

    static PixelCanvas Horseshoe() => Sprites.Sprite(
    [
        "................",
        "..ceec....ceec..",
        "..efec....efec..",
        "..efac....eaec..",
        "..efec....efec..",
        "..eaec....efec..",
        "..efec....eaec..",
        "..efeec..cefec..",
        "..ceafeccefaec..",
        "..ceeffeeffeec..",
        "...ceeaffaeec...",
        "....ceeeeeec....",
        ".....cccccc.....",
        "......b..b......",
        ".....bd..db.....",
        ".....d....d.....",
    ], new Pal { { 'a', "#3c4860" }, { 'b', "#a83c44" }, { 'c', "#64748c" }, { 'd', "#e8746c" }, { 'e', "#a8b8cc" }, { 'f', "#eef4fa" } });

    static PixelCanvas Hourglass() => Sprites.Sprite(
    [
        "...bbbbbbbbb....",
        "...bdhdddddb....",
        "....bbbbbbb.....",
        "....chaaafc.....",
        "....cheeefc.....",
        "....chgggfc.....",
        ".....chgfc......",
        "......cgc.......",
        "......cgc.......",
        ".....chgfc......",
        "....chagafc.....",
        "....chaeafc.....",
        "....chegefc.....",
        "....bbbbbbb.....",
        "...bdhdddddb....",
        "...bbbbbbbbb....",
    ], new Pal { { 'a', "#4c5c74" }, { 'b', "#8c5c24" }, { 'c', "#7ca4c0" }, { 'd', "#d09840" }, { 'e', "#dca454" }, { 'f', "#c8e4f0" }, { 'g', "#fcdc94" }, { 'h', "#fff4c8" } });

    internal static PixelCanvas TwinRed() => Sprites.Sprite(
    [
        "....aaaa....",
        "..aabcbbaa..",
        ".abcbdbbbba.",
        ".acbbbaaabba",
        "abbdba...aba",
        "acbba.......",
        "abbba.......",
        "abdba.......",
        "abbba.......",
        ".aba........",
        "..a.........",
    ], new Pal { { 'a', "#8c2c28" }, { 'b', "#dc5440" }, { 'c', "#fca48c" }, { 'd', "#fce07c" } });

    internal static PixelCanvas TwinBlue() => Sprites.Sprite(
    [
        ".......aa.",
        "...aaaabba",
        "..abcbdbba",
        ".abcbbbbba",
        ".acbbbaaa.",
        "abcdba....",
        "acbbba....",
        "abbbba....",
        "abdbba....",
        ".abba.....",
        "..aa......",
    ], new Pal { { 'a', "#24508c" }, { 'b', "#4088d0" }, { 'c', "#9cd0f8" }, { 'd', "#fce07c" } });

    internal static PixelCanvas Needle() => Sprites.Sprite(
    [
        ".dd............",
        "dddeaaaaaaaaab.",
        ".eebbbbbbbbbbba",
        ".ee............",
    ], new Pal { { 'a', "#eef2fb" }, { 'b', "#a9b2cc" }, { 'c', "#7a84a4" }, { 'd', "#fcc45c" }, { 'e', "#c88a34" } });

    internal static PixelCanvas LashHandle() => Sprites.Sprite(
    [
        ".abbbbbbbbd.",
        "acccccccccd.",
        ".eeeeeeeeed.",
    ], new Pal { { 'a', "#d8b464" }, { 'b', "#a494ec" }, { 'c', "#8478c0" }, { 'd', "#9df0e4" }, { 'e', "#4c4480" } });

    internal static PixelCanvas CannonBall() => Sprites.Sprite(
    [
        ".bcb.",
        "bcddb",
        "bbcba",
        "abbba",
        ".aaa.",
    ], new Pal { { 'a', "#2e2a38" }, { 'b', "#4a4656" }, { 'c', "#74708a" }, { 'd', "#c4c0d8" } });
}
