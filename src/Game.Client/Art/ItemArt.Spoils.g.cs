// What the enemies leave, as it lies in the bag (decision 0256). Written by tools/mockups/export_spoils.py from foes/spoils.py. Never edited by hand.

using Engine.Graphics;

namespace Game.Art;

public static partial class ItemArt
{
    internal static PixelCanvas Bone() => Sprites.Sprite(
    [
        ".......aa...",
        "......aabb..",
        "......abbbaa",
        "......bbbabb",
        ".....abbbbbc",
        "....abbc.cc.",
        "...abbc.....",
        ".aabbc......",
        "aabbbb......",
        "abbabb......",
        ".ccbbc......",
        "...cc.......",
    ], new Pal { { 'a', "#fffaea" }, { 'b', "#eedfbc" }, { 'c', "#c9ae8e" } });

    internal static PixelCanvas BatWing() => Sprites.Sprite(
    [
        "....a.......",
        "...bcbb.....",
        "..bcdddbbb..",
        "..bcedddddbb",
        ".bcdeedddddf",
        ".bcdededddf.",
        ".bcdeddedf..",
        "bcddedddef..",
        "bcdddedf.f..",
        "bcdf.eff....",
        "bff...e.....",
        "af..........",
    ], new Pal { { 'a', "#5a3c40" }, { 'b', "#8e6656" }, { 'c', "#c9a488" }, { 'd', "#a870a0" }, { 'e', "#5c3760" }, { 'f', "#84507e" } });

    internal static PixelCanvas Rag() => Sprites.Sprite(
    [
        "............",
        "..aa........",
        ".abbaaa.....",
        ".abbcccaaa..",
        "acbcccccccc.",
        "accccdddccb.",
        ".acccdeeccb.",
        ".acbcdeebccb",
        "..ccccccccb.",
        "..bccbcccbf.",
        "..f.bcfbcf..",
        "....f..f.f..",
    ], new Pal { { 'a', "#e8a482" }, { 'b', "#8c4240" }, { 'c', "#b8604c" }, { 'd', "#a4bccf" }, { 'e', "#6a86a8" }, { 'f', "#5c2e36" } });

    internal static PixelCanvas Bandage() => Sprites.Sprite(
    [
        "............",
        "....aaab....",
        "..aabbbcb...",
        ".abbdddbcb..",
        ".abdbbbdbc..",
        ".abdbddbbc..",
        ".abbdbbbcca.",
        "..cbbbbccaab",
        "...cccccabbc",
        ".ef...cabbc.",
        "effe...ccc..",
        ".ee.........",
    ], new Pal { { 'a', "#fff8e4" }, { 'b', "#ead9b8" }, { 'c', "#c0a684" }, { 'd', "#a08468" }, { 'e', "#4c8a42" }, { 'f', "#86c05c" } });

    internal static PixelCanvas BoneArrow() => Sprites.Sprite(
    [
        "..........ab",
        ".........abc",
        ".....a..abbc",
        ".....ba.bbc.",
        "......bbbc..",
        "......abba..",
        ".....abd.dc.",
        "..e.abd.....",
        ".efabd......",
        "effbdf......",
        ".ffffg......",
        "..fgg.......",
    ], new Pal { { 'a', "#fffaea" }, { 'b', "#eedfbc" }, { 'c', "#c9ae8e" }, { 'd', "#94786a" }, { 'e', "#8fb0d8" }, { 'f', "#5c78ae" }, { 'g', "#33476e" } });

    internal static PixelCanvas HexersStaff() => Sprites.Sprite(
    [
        "....a...........",
        "..a.b.a.........",
        ".abcdeca........",
        ".abddeba........",
        "..fcecbf........",
        "...fcbff........",
        "....fffgh.......",
        "......gijh......",
        ".......gijh.....",
        "........gijh....",
        ".........fafh...",
        "..........gijh..",
        "...........gijh.",
        "............gijh",
        ".............gjh",
        "..............h.",
    ], new Pal { { 'a', "#fcd878" }, { 'b', "#26a8a2" }, { 'c', "#58d4c4" }, { 'd', "#ffffff" }, { 'e', "#a0f0de" }, { 'f', "#c98a30" }, { 'g', "#5c3a2a" }, { 'h', "#3a2420" }, { 'i', "#a8764c" }, { 'j', "#7c5236" } });

    internal static PixelCanvas Linen() => Sprites.Sprite(
    [
        "............",
        "..aaab......",
        ".abbbbcb....",
        ".abcccbbcb..",
        "abbcddcbbbc.",
        "abcddcbabbc.",
        "abbccbbabbc.",
        ".cbbbbabbcc.",
        "..ccbbabbc..",
        "....cabbc...",
        "...abbbc.c..",
        "...b.cb.c...",
    ], new Pal { { 'a', "#fbf0d4" }, { 'b', "#dcc498" }, { 'c', "#b0946c" }, { 'd', "#7c6448" } });

    internal static PixelCanvas Trident() => Sprites.Sprite(
    [
        "a...b...........",
        ".ab.ab..........",
        ".bab.ab.........",
        "..babbab........",
        "b..babbb........",
        "ab..bbabc.......",
        ".abbbbadc.......",
        "..abbbcedc......",
        ".......dedc.....",
        "........dedc....",
        ".........dfdc...",
        "..........dedc..",
        "...........dedc.",
        "............dedc",
        ".............dec",
        "..............c.",
    ], new Pal { { 'a', "#eef4f2" }, { 'b', "#9aa8b2" }, { 'c', "#4c3226" }, { 'd', "#8a5c3a" }, { 'e', "#c08a58" }, { 'f', "#5c9a98" } });

    internal static PixelCanvas Lens() => Sprites.Sprite(
    [
        "............",
        "............",
        "....aaaa....",
        "...abccda...",
        "..abeecdda..",
        "..acebfdda..",
        "..accffdga..",
        "..abcffdga..",
        "..adbdfgga..",
        "...addgga...",
        "....aaaa....",
        "............",
    ], new Pal { { 'a', "#6a3c2c" }, { 'b', "#ffc048" }, { 'c', "#ffe48c" }, { 'd', "#f0962c" }, { 'e', "#fffbe0" }, { 'f', "#3a1a16" }, { 'g', "#b85a1c" } });

    internal static PixelCanvas GlassEye() => Sprites.Sprite(
    [
        "..a......a..",
        "...a....a...",
        "....aaaa....",
        "...bcccbd...",
        "..bceffgdd..",
        ".bcehhfggdi.",
        ".bcfhejggdi.",
        ".bdffjjgkdi.",
        ".bdegjjkkdi.",
        "..ddggkkdi..",
        "...ddddii...",
        ".....ii.....",
    ], new Pal { { 'a', "#8a7468" }, { 'b', "#ffc49a" }, { 'c', "#f0956a" }, { 'd', "#c0603c" }, { 'e', "#ffc048" }, { 'f', "#ffe48c" }, { 'g', "#f0962c" }, { 'h', "#fffbe0" }, { 'i', "#7c3426" }, { 'j', "#3a1a16" }, { 'k', "#b85a1c" } });

    internal static PixelCanvas Needles() => Sprites.Sprite(
    [
        "..........a.",
        ".......a.ab.",
        "......abab..",
        ".....ab.b.a.",
        "....abab.ab.",
        "...cdcb.ab..",
        "...dedcab...",
        "..acdcdb....",
        ".ab.bcc.....",
        "ab.ab.b.....",
        "f.ab.ab.....",
        "..f..f......",
    ], new Pal { { 'a', "#fffbe0" }, { 'b', "#e4d49c" }, { 'c', "#3c8a50" }, { 'd', "#6ab65e" }, { 'e', "#aedc84" }, { 'f', "#a8804c" } });

    internal static PixelCanvas CactusFlower() => Sprites.Sprite(
    [
        ".....ab.....",
        "..ab.bbc.ba.",
        ".abbabbcbbbc",
        ".bbcbbbcbcbc",
        "..cbbdedbbc.",
        ".abbdefedba.",
        "abbbdeeedbbc",
        "bbcbcdddcbcc",
        ".ccbbcbbcbc.",
        "..cbbcgbbcc.",
        "...ccghgcc..",
        ".....ghg....",
    ], new Pal { { 'a', "#ffe4dc" }, { 'b', "#ffa8b4" }, { 'c', "#e0608a" }, { 'd', "#e89428" }, { 'e', "#ffd860" }, { 'f', "#fffbd8" }, { 'g', "#2f7a4c" }, { 'h', "#6ab65e" } });

    internal static PixelCanvas SnapTrap() => Sprites.Sprite(
    [
        "............",
        "..a.a..a.a..",
        ".bcac..cacd.",
        "acefcbbcfeca",
        ".cfgghhggfb.",
        "aefgfhhfgfca",
        ".cfgghhggfb.",
        "acefcbbcfcda",
        ".bcac..cacd.",
        "..a.a..a.a..",
        "............",
        "............",
    ], new Pal { { 'a', "#fffbe4" }, { 'b', "#5c9e48" }, { 'c', "#8cc454" }, { 'd', "#3a7038" }, { 'e', "#d4f080" }, { 'f', "#a4243c" }, { 'g', "#e4606a" }, { 'h', "#4c1424" } });

    internal static PixelCanvas Rootling() => Sprites.Sprite(
    [
        "...a..b.a...",
        ".bab.babab..",
        "..baabaab...",
        "....baab....",
        "...cdddde...",
        "..cddddeef..",
        "..dgghhcef..",
        ".ggfggfhhf..",
        ".gggghhhif..",
        "..gghhhif...",
        "...fhiif....",
        "....ff.f....",
    ], new Pal { { 'a', "#6ac05a" }, { 'b', "#2f7a40" }, { 'c', "#d88ccc" }, { 'd', "#b45cb0" }, { 'e', "#843c8c" }, { 'f', "#5c3060" }, { 'g', "#fffaf0" }, { 'h', "#ecd8dc" }, { 'i', "#c4a4b8" } });

    internal static PixelCanvas RoastRootling() => Sprites.Sprite(
    [
        ".........ab.",
        "..c.d...ab..",
        ".cdcdc.ab...",
        "...cdeeab...",
        "...efggfe...",
        "..efggfffh..",
        "..fgfhffhh..",
        "..fffffheh..",
        "..efhfffeh..",
        "...effeeh...",
        "..abhhhh....",
        ".ab.........",
    ], new Pal { { 'a', "#d8a468" }, { 'b', "#8a5a34" }, { 'c', "#5a4a2c" }, { 'd', "#8c7c44" }, { 'e', "#c4742c" }, { 'f', "#e8a048" }, { 'g', "#ffdc8c" }, { 'h', "#7c3c1c" } });

    internal static PixelCanvas LeafCap() => Sprites.Sprite(
    [
        "......a.....",
        "....abcb....",
        "..babcbbab..",
        ".bcbabbabca.",
        ".abcbabbcbbd",
        "abbbcbbcbbad",
        "bcbbacbabcbd",
        "abeeeeeeeead",
        ".dfeeeeeefd.",
        "..daffffad..",
        "....dddd....",
        "............",
    ], new Pal { { 'a', "#3c8a44" }, { 'b', "#62b454" }, { 'c', "#b0e47c" }, { 'd', "#1f5a38" }, { 'e', "#1a2a20" }, { 'f', "#2c4630" } });

    internal static PixelCanvas StumpersBranch() => Sprites.Sprite(
    [
        "...a............",
        "..ab..ab..cd....",
        "a..baabe.cdc....",
        "babebbeefc......",
        ".fbegbeeef......",
        ".abeebgefef.....",
        "abefebbeeef.....",
        ".feeeebgeef.....",
        "..ffegbbeehf....",
        "....feebbehf....",
        ".....ffebbhf....",
        ".......febbhf...",
        "........febbhf..",
        ".........febbhf.",
        "..........febef.",
        "...........fff..",
    ], new Pal { { 'a', "#e8c080" }, { 'b', "#c48c50" }, { 'c', "#3c8a44" }, { 'd', "#86cc5c" }, { 'e', "#94602f" }, { 'f', "#40241a" }, { 'g', "#f4dca8" }, { 'h', "#704422" } });

    internal static PixelCanvas SourSap() => Sprites.Sprite(
    [
        "....a..b....",
        "...babba....",
        "....bab.....",
        "....cddc....",
        "...ceeffc...",
        "..ceggfffc..",
        "..fggfffhc..",
        ".cegffffhhc.",
        ".cfffffhhhc.",
        "..cfffhhhc..",
        "...chhhhc...",
        "....cccc....",
    ], new Pal { { 'a', "#86cc5c" }, { 'b', "#3c8a44" }, { 'c', "#3c5a1c" }, { 'd', "#8a6a34" }, { 'e', "#f4ffa8" }, { 'f', "#c0e848" }, { 'g', "#ffffec" }, { 'h', "#84b428" } });

    internal static PixelCanvas Silk() => Sprites.Sprite(
    [
        "..aaa.......",
        ".abbba......",
        ".ab.bba.....",
        ".ab.cbba....",
        ".cbbbacbd...",
        "..cbbbdedb..",
        "...ccdedbba.",
        "....ddbabbba",
        "....ccbbb.bb",
        "......cbb.bc",
        ".......cbbbc",
        "........ccc.",
    ], new Pal { { 'a', "#ffffff" }, { 'b', "#ecebf4" }, { 'c', "#c6c8e0" }, { 'd', "#7c96d8" }, { 'e', "#4c62a4" } });

    internal static PixelCanvas SilkBall() => Sprites.Sprite(
    [
        "............",
        "....aabb....",
        "..aaacbbbb..",
        "..aacbbbcbc.",
        ".aacbbbcbbc.",
        ".acbbbcbbcd.",
        ".cbbbcbbcbd.",
        ".bbbcbbcbbd.",
        "..bcbbcbbd..",
        "..ccbcbbdd.b",
        "....cddd..b.",
        ".........bc.",
    ], new Pal { { 'a', "#ffffff" }, { 'b', "#ecebf4" }, { 'c', "#c6c8e0" }, { 'd', "#9698bc" } });

    internal static PixelCanvas SilkString() => Sprites.Sprite(
    [
        "............",
        "..aaaaaaa...",
        ".abbbbbbbc..",
        "..ccccccc...",
        "...deeef....",
        "...efffg....",
        "...deeef..e.",
        "...efffg.e..",
        "...deeefe...",
        "..aaaaaaa...",
        ".abbbbbbbc..",
        "..ccccccc...",
    ], new Pal { { 'a', "#dca468" }, { 'b', "#b07840" }, { 'c', "#7c4e30" }, { 'd', "#ffffff" }, { 'e', "#ecebf4" }, { 'f', "#c6c8e0" }, { 'g', "#9698bc" } });

    internal static PixelCanvas FineSilk() => Sprites.Sprite(
    [
        "............",
        "...aaaaaaa..",
        "..aabbbbbbc.",
        "..abdbbbdbc.",
        ".abdbdbdbdc.",
        ".abbbdbdbbc.",
        ".abbbbdbbbc.",
        "aabbbbbbbcc.",
        "ccccccccce..",
        "dddddddddf..",
        "bbbbbbbbbe..",
        "ccccccccee..",
    ], new Pal { { 'a', "#ffffff" }, { 'b', "#ecebf4" }, { 'c', "#c6c8e0" }, { 'd', "#5a7cc4" }, { 'e', "#9698bc" }, { 'f', "#3f5796" } });

    internal static PixelCanvas WeaversGloves() => Sprites.Sprite(
    [
        "......aa.aa.....",
        "...aa.ab.ab.....",
        "...ab.ab.ab.....",
        "...ab.ab.ab.aa..",
        "...bb.bb.bb.ab..",
        "...bbcbbcbb.bb..",
        ".a.bbbbbbbbcbb..",
        ".ab.bbbbbbbbbc..",
        ".bbbbbdbbdbbbc..",
        "..bbbdbddbdbcc..",
        "...cbbbddbbbc...",
        "....cbbbbbbbc...",
        ".....bbbbbbc....",
        ".....dddddde....",
        ".....abbbbbc....",
        ".....dddddde....",
    ], new Pal { { 'a', "#ffffff" }, { 'b', "#ecebf4" }, { 'c', "#b0b2d0" }, { 'd', "#5a7cc4" }, { 'e', "#3f5796" } });

    internal static PixelCanvas AirBubble() => Sprites.Sprite(
    [
        "....aaaa....",
        "..aabbcaaa..",
        ".abd.....ca.",
        ".abb......a.",
        "acb.......ea",
        "ab........ea",
        "a.........fa",
        "a........ffa",
        ".ae......fa.",
        ".agg..h.ffa.",
        "..aggghhaa..",
        "....aaaa....",
    ], new Pal { { 'a', "#78c4dc" }, { 'b', "#ffffff" }, { 'c', "#a8e6f0" }, { 'd', "#e4fbff" }, { 'e', "#fce898" }, { 'f', "#f0a0dc" }, { 'g', "#b8a8f4" }, { 'h', "#96e8d0" } });

    internal static PixelCanvas Antler() => Sprites.Sprite(
    [
        "..a.....a...",
        ".ab....ab...",
        ".bb.a..bc...",
        ".bc.ab.bc...",
        ".bbaabbbc..a",
        "..bbbbbc..ab",
        "....bbbbaabb",
        ".....bbbbbc.",
        "......cbbc..",
        ".......bbc..",
        ".......cbbd.",
        "........dde.",
    ], new Pal { { 'a', "#fffaea" }, { 'b', "#f0deb8" }, { 'c', "#c8aa88" }, { 'd', "#a07c64" }, { 'e', "#74584c" } });

    internal static PixelCanvas LuckyFoot() => Sprites.Sprite(
    [
        "...........aaa..",
        "..........a...a.",
        "..........a...a.",
        ".........abbaac.",
        "........abbbbc..",
        "........bbbbc...",
        ".......deeeec...",
        "......ddeeeef...",
        ".....ddeeeeef...",
        "....ddeeeeef....",
        "..dddeeeeef.....",
        ".dddeeeeeef.....",
        "ggdggdggeef.....",
        "gghgghggef......",
        "gghgghggf.......",
        ".ii.ii.ii.......",
    ], new Pal { { 'a', "#fff0a8" }, { 'b', "#f0c040" }, { 'c', "#b07c20" }, { 'd', "#f6c890" }, { 'e', "#d88c50" }, { 'f', "#9a5434" }, { 'g', "#fff6e8" }, { 'h', "#a86a4c" }, { 'i', "#dcb8a0" } });

    internal static PixelCanvas RainBottle() => Sprites.Sprite(
    [
        ".....aab....",
        ".....abc....",
        "....ddde....",
        "....d..e....",
        "..dd....ee..",
        ".df.gggh..e.",
        ".dfgghhhii.e",
        ".d.hhiiii..e",
        ".d.j..j..j.e",
        ".djj.j..j.je",
        "..ekkkkkkl..",
        "...elllll...",
    ], new Pal { { 'a', "#d8a468" }, { 'b', "#a87444" }, { 'c', "#74482c" }, { 'd', "#c8f0f8" }, { 'e', "#74acc8" }, { 'f', "#ffffff" }, { 'g', "#a8b4d0" }, { 'h', "#7484ac" }, { 'i', "#4c5a86" }, { 'j', "#a0dcfc" }, { 'k', "#5cb0e4" }, { 'l', "#3878b4" } });
}
