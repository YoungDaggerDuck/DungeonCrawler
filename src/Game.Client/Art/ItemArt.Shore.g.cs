// What the shore gives, as it lies in a slot of the bag (decision 0168). Written by tools/mockups/export_finds.py from treasure.py. Never edited by hand.
// ItemArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class ItemArt
{
    internal static PixelCanvas SeaLetter() => Sprites.Sprite(
    [
        "................",
        "................",
        "....abaaaaab....",
        "....abbbbbbab...",
        "....aaaaaaaab...",
        "....aabbbaaab...",
        "....aaaabbbab...",
        "....aaaaaaaab...",
        "...aaabbbbbac...",
        "...aaadbbebf....",
        "...aaaddddff....",
        "...aaabdgfbf....",
        "...aaadgggbf....",
        "...baaaaaaaaf...",
        "...baabbbbbcc...",
        "...ffffccch.....",
    ], new Pal { { 'a', "#f9edd0" }, { 'b', "#efdcb4" }, { 'c', "#c9a673" }, { 'd', "#f08a70" }, { 'e', "#ffc0a8" }, { 'f', "#dfc493" }, { 'g', "#dc5f50" }, { 'h', "#ab8557" } });

    internal static PixelCanvas FloatGreen() => Sprites.Sprite(
    [
        "................",
        ".........ab.....",
        ".......ccd......",
        "......cccd......",
        ".....ecaaaf.....",
        "...gggchhahhi...",
        "..hgggaeeechhi..",
        "..ejjceeeeahhi..",
        "..eeeceeeehaki..",
        "..eehaheeeecki..",
        "..hhckheeeeaki..",
        "..ahckkhhhhkdl..",
        "...ddffkkkiib...",
        "....dffiiffam...",
        ".....affffam....",
        ".....bdaadm.....",
    ], new Pal { { 'a', "#cbb188" }, { 'b', "#937653" }, { 'c', "#e0cca6" }, { 'd', "#b1946b" }, { 'e', "#7fdac6" }, { 'f', "#0f4a4a" }, { 'g', "#f4fff8" }, { 'h', "#48b8a8" }, { 'i', "#1a6c68" }, { 'j', "#bdf3e2" }, { 'k', "#2a938a" }, { 'l', "#54402f" }, { 'm', "#735a40" } });

    internal static PixelCanvas FloatAmber() => Sprites.Sprite(
    [
        "................",
        ".........ab.....",
        ".......ccd......",
        "......cccd......",
        ".....ecaaaf.....",
        "...gggchhahhi...",
        "..hgggaeeechhi..",
        "..ejjceeeeahhi..",
        "..eeeceeeehaki..",
        "..eehaheeeecki..",
        "..hhckheeeeaki..",
        "..ahckkhhhhkdl..",
        "...ddffkkkiib...",
        "....dffiiffam...",
        ".....affffam....",
        ".....bdaadm.....",
    ], new Pal { { 'a', "#cbb188" }, { 'b', "#937653" }, { 'c', "#e0cca6" }, { 'd', "#b1946b" }, { 'e', "#f4c25c" }, { 'f', "#6a3412" }, { 'g', "#fffbe0" }, { 'h', "#e09a36" }, { 'i', "#944e18" }, { 'j', "#ffe298" }, { 'k', "#bf7222" }, { 'l', "#54402f" }, { 'm', "#735a40" } });

    internal static PixelCanvas FloatBlue() => Sprites.Sprite(
    [
        "................",
        ".........ab.....",
        ".......ccd......",
        "......cccd......",
        ".....ecaaaf.....",
        "...gggchhahhi...",
        "..hgggaeeechhi..",
        "..ejjceeeeahhi..",
        "..eeeceeeehaki..",
        "..eehaheeeecki..",
        "..hhckheeeeaki..",
        "..ahckkhhhhkdl..",
        "...ddffkkkiib...",
        "....dffiiffam...",
        ".....affffam....",
        ".....bdaadm.....",
    ], new Pal { { 'a', "#cbb188" }, { 'b', "#937653" }, { 'c', "#e0cca6" }, { 'd', "#b1946b" }, { 'e', "#7cc2e0" }, { 'f', "#17365e" }, { 'g', "#f6ffff" }, { 'h', "#4a98c6" }, { 'i', "#224f84" }, { 'j', "#b6e4f4" }, { 'k', "#2f70a6" }, { 'l', "#54402f" }, { 'm', "#735a40" } });

    internal static PixelCanvas OldIron() => Sprites.Sprite(
    [
        "................",
        "..aaaa..........",
        ".abccca.........",
        ".acaacca........",
        ".ac..aca........",
        ".aca.adba.......",
        "..accdbcda......",
        "...aadccad......",
        ".....adcaaaa....",
        "......adbccca...",
        ".......adaadca..",
        ".......ac..aca..",
        ".......ada.aca..",
        "........adccda..",
        ".........aaaa...",
        "................",
    ], new Pal { { 'a', "#4a2426" }, { 'b', "#eec08a" }, { 'c', "#c47844" }, { 'd', "#8c4a30" } });

    internal static PixelCanvas Driftwood() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        "........aaa.....",
        ".........ba..b..",
        ".........ba..b..",
        ".........bbbba..",
        "......cdebbbba..",
        "...dddddfbbbbgg.",
        ".dccddcccbbehhg.",
        ".ddddddddcccceg.",
        ".ddddddcceeeeeg.",
        ".cccceeeeeeeeei.",
        ".ccccceeeeeei...",
        ".eeeeiggii......",
        "...iii..........",
    ], new Pal { { 'a', "#6b9450" }, { 'b', "#8fb263" }, { 'c', "#d3c6ae" }, { 'd', "#e9dfc9" }, { 'e', "#b9aa96" }, { 'f', "#b8cf80" }, { 'g', "#7d6f64" }, { 'h', "#9c8d7d" }, { 'i', "#5e524c" } });

    internal static PixelCanvas Pearl() => Sprites.Sprite(
    [
        "................",
        "............a...",
        "............a...",
        ".....bbbb.aacaa.",
        "...bbcccbbd.a...",
        "..bcccccbddea...",
        "..bccccbbddee...",
        ".bbcccbbbdddee..",
        ".bbbcbbbdddefe..",
        ".bbbbbbdddeffg..",
        ".dbbbbddddeffg..",
        ".eddddddeeffhg..",
        "..eedddeeffhg...",
        "..geeeeeffhgg...",
        "....gggghgg.....",
        "................",
    ], new Pal { { 'a', "#ffe27a" }, { 'b', "#fff2ee" }, { 'c', "#ffffff" }, { 'd', "#fbdaea" }, { 'e', "#dcc6f4" }, { 'f', "#bfe8ee" }, { 'g', "#9a90d4" }, { 'h', "#9ad8d6" } });

    internal static PixelCanvas MoonPearl() => Sprites.Sprite(
    [
        "................",
        "................",
        ".......aa.......",
        ".....bbbccd.....",
        "....bbbbeccd....",
        "...cbbbbeccaf...",
        "...cbbbeeccaa...",
        "..aebbbeeccaag..",
        "..aebbbecccaag..",
        "..acbbbecccadg..",
        "..fccbbbeeeadg..",
        "...ccbbbbeaag...",
        "...fgaaaaaffg...",
        "....gddddffg....",
        ".....gggggg.....",
        "................",
    ], new Pal { { 'a', "#7c9ee6" }, { 'b', "#ffffff" }, { 'c', "#aecbf8" }, { 'd', "#5470c8" }, { 'e', "#dcecff" }, { 'f', "#3a4a9a" }, { 'g', "#27306e" } });

    internal static PixelCanvas CaptainsHat() => Sprites.Sprite(
    [
        "............aa..",
        "...........abba.",
        "....ccccc..abba.",
        "..ccdeeddccabba.",
        ".cdeeddddddcba..",
        ".cdeddddddddac..",
        ".cdddddddddddc..",
        "fcdddddddddddcf.",
        "gfcdddddddddcfg.",
        "cgffcdddddcffgc.",
        "cdggffcccffgghc.",
        ".cddggfffggddh..",
        "..cdddgfgddhh...",
        "...ccddgdhhc....",
        ".....ccccc......",
        "................",
    ], new Pal { { 'a', "#d8d2dc" }, { 'b', "#ffffff" }, { 'c', "#20263f" }, { 'd', "#3d4878" }, { 'e', "#6b7cb4" }, { 'f', "#ffd35c" }, { 'g', "#c17f27" }, { 'h', "#2c345a" } });

    internal static PixelCanvas Cutlass() => Sprites.Sprite(
    [
        "................",
        ".aa.............",
        ".baa............",
        ".cbaa...........",
        ".cbba...........",
        "..cbaa..........",
        "..cbbaa.........",
        "...cbbaa..dd....",
        "...ecbbaadffd...",
        "....ecbbbfdgf...",
        ".....eccdfhgfd..",
        "......eefd.ghf..",
        "........df..ghd.",
        ".........dfffdf.",
        "...........dddd.",
        "................",
    ], new Pal { { 'a', "#eef3f8" }, { 'b', "#b4bfd0" }, { 'c', "#77839c" }, { 'd', "#a8671f" }, { 'e', "#4b526c" }, { 'f', "#e9b23e" }, { 'g', "#6b3a2c" }, { 'h', "#9c5a34" } });

    internal static PixelCanvas Harpoon() => Sprites.Sprite(
    [
        "aaa.............",
        "abba............",
        "abcbac..........",
        ".abbcdc.........",
        "..accddb........",
        "..cddefg........",
        "...cbfefg.......",
        "......gehg......",
        ".......gehg.....",
        "........gehg....",
        ".........gehg...",
        "..........gehf..",
        "...........gfff.",
        "............f..f",
        "............f..f",
        ".............ff.",
    ], new Pal { { 'a', "#eef3f8" }, { 'b', "#b4bfd0" }, { 'c', "#77839c" }, { 'd', "#4b526c" }, { 'e', "#d0a060" }, { 'f', "#e4cfa4" }, { 'g', "#7e4a2e" }, { 'h', "#6b3a2c" } });

    internal static PixelCanvas CaptainsCompass() => Sprites.Sprite(
    [
        "................",
        "......abbc......",
        "....aaabdded....",
        "...aaaadddead...",
        "...aaafggfaad...",
        "..aaafffffgaed..",
        "..aafffffghied..",
        "..aaffffghiied..",
        "..affffghjiiid..",
        "..aggfgbjkiiid..",
        "..affflbakgggc..",
        "..dafflmigggdn..",
        "...eglggggggc...",
        "...degggffgdn...",
        "....cdeeddcn....",
        "......cccn......",
    ], new Pal { { 'a', "#f7d25c" }, { 'b', "#ffec9c" }, { 'c', "#96561f" }, { 'd', "#c17f27" }, { 'e', "#e3ab38" }, { 'f', "#fffaf4" }, { 'g', "#f4eeec" }, { 'h', "#ffc0a8" }, { 'i', "#e4dde2" }, { 'j', "#f08a70" }, { 'k', "#c9c2d0" }, { 'l', "#7cc2e0" }, { 'm', "#4a98c6" }, { 'n', "#6b3a1c" } });

    internal static PixelCanvas JellyJar() => Sprites.Sprite(
    [
        ".....aaaaab.....",
        "....acaaaaad....",
        "....accaaadd....",
        "....baaaadde....",
        "....fbbbbddg....",
        "...hfijbbkkjk...",
        "...hfijjjkkjk...",
        "...liiijjjjkk...",
        "...liimmmmkkk...",
        "...himmmmnnkg...",
        "...himmnnnogg...",
        "...hijnnooogg...",
        "...hijnoooogg...",
        "...hijnokngkk...",
        "...fijngkogkg...",
        "....kkoggpgg....",
    ], new Pal { { 'a', "#e6b872" }, { 'b', "#ca9252" }, { 'c', "#f8dca4" }, { 'd', "#a87040" }, { 'e', "#825034" }, { 'f', "#9fe0d6" }, { 'g', "#1f5b7e" }, { 'h', "#cdf3e4" }, { 'i', "#6cc4c8" }, { 'j', "#47a2b8" }, { 'k', "#2f7d9e" }, { 'l', "#f4fff8" }, { 'm', "#ffffff" }, { 'n', "#f0d8fc" }, { 'o', "#d8b0f4" }, { 'p', "#b684e6" } });

    internal static PixelCanvas GullWhistle() => Sprites.Sprite(
    [
        "........ab......",
        ".......b..b.....",
        "......bb..bc....",
        "...dde.c..b.....",
        "..ffdg.bahc.....",
        "..dfdgeeei......",
        ".jdkggegggggdddg",
        "lleggggdddddddde",
        "...eegdmmmmmnioo",
        "...egdmmmmmnni..",
        "....gdmmmmnnpq..",
        "....eggnnnppq...",
        ".....iggkeoq....",
        ".......orq......",
        "................",
        "................",
    ], new Pal { { 'a', "#f08a70" }, { 'b', "#dc5f50" }, { 'c', "#b83c3e" }, { 'd', "#fffaf4" }, { 'e', "#e4dde2" }, { 'f', "#ffffff" }, { 'g', "#f4eeec" }, { 'h', "#ffc0a8" }, { 'i', "#c9c2d0" }, { 'j', "#ffe298" }, { 'k', "#4a5688" }, { 'l', "#e09a36" }, { 'm', "#c4cee6" }, { 'n', "#8f9cc6" }, { 'o', "#a59db4" }, { 'p', "#6674a6" }, { 'q', "#7d7492" }, { 'r', "#272d4e" } });

    internal static PixelCanvas CrabClaw() => Sprites.Sprite(
    [
        "................",
        ".....aaab.......",
        ".....aaaccc.....",
        ".....caacaab....",
        "......aaaaab....",
        "......aaaaacb...",
        "..ad..aaaaacb...",
        "..aae.aaaffccg..",
        "..caaaaaaaaccg..",
        "...caaaaaaaccg..",
        "...caaaacaaccd..",
        "...bcccccccbg...",
        "....gcbbcccbg...",
        ".....dbbbbbhi...",
        ".......gghjjk...",
        "..........hi....",
    ], new Pal { { 'a', "#f28a62" }, { 'b', "#b83c3e" }, { 'c', "#dc6048" }, { 'd', "#5a1826" }, { 'e', "#e4dde2" }, { 'f', "#ffb88c" }, { 'g', "#8a2a36" }, { 'h', "#c17f27" }, { 'i', "#96561f" }, { 'j', "#e3ab38" }, { 'k', "#6b3a1c" } });

    internal static PixelCanvas SeaChart() => Sprites.Sprite(
    [
        ".abbbbbbbbbbbba.",
        ".cbbbbbbbbbbbbc.",
        "..cccccccccccc..",
        "..deefggggfeed..",
        "..defggggggfed..",
        "..dfgggffhggfd..",
        "..dgggfhhhfggd..",
        "..dgggfhihfggd..",
        "..dfgggffhggfd..",
        "..defgggjgjgfd..",
        "..deefggfjffed..",
        "..deeeeejejeed..",
        "..deeeeeeeeeed..",
        ".abbbbbbbbbbbba.",
        ".cbbbbbbbbbbbbc.",
        "..cccccccccccc..",
    ], new Pal { { 'a', "#dfc493" }, { 'b', "#fff1cc" }, { 'c', "#b8925c" }, { 'd', "#d2b27c" }, { 'e', "#f0dcae" }, { 'f', "#b6e8dc" }, { 'g', "#4fb0c0" }, { 'h', "#8cc05c" }, { 'i', "#5c9440" }, { 'j', "#c8302c" } });

    internal static PixelCanvas ShellHorn() => Sprites.Sprite(
    [
        "................",
        "................",
        ".............ab.",
        "...........aaab.",
        "....ccdcccceaff.",
        "..cceedcccccbf..",
        "..eceecccccgg...",
        ".ceceecccddgh...",
        ".deecccdddiih...",
        ".dccdccdgdi.hj..",
        ".dkcdcdggll.h...",
        ".mkmdddgll..h...",
        ".mmnogggl...h...",
        ".nnnnnpl...qr...",
        "..sttt....uh....",
        ".......hhqh.....",
    ], new Pal { { 'a', "#ffec9c" }, { 'b', "#f7d25c" }, { 'c', "#fbe2c4" }, { 'd', "#f2c6a0" }, { 'e', "#fff6e6" }, { 'f', "#c17f27" }, { 'g', "#e3a47d" }, { 'h', "#dc5f50" }, { 'i', "#c97f5e" }, { 'j', "#8a2632" }, { 'k', "#fff6f2" }, { 'l', "#7a4038" }, { 'm', "#ffe6e0" }, { 'n', "#f2adae" }, { 'o', "#fbcdc8" }, { 'p', "#a35c48" }, { 'q', "#f08a70" }, { 'r', "#b83c3e" }, { 's', "#e38b92" }, { 't', "#c66876" }, { 'u', "#ffc0a8" } });

    internal static PixelCanvas PearlString() => Sprites.Sprite(
    [
        "................",
        "................",
        "....ab.cd.ae....",
        "....fb.gh.fe....",
        "....fg....fg....",
        "..ie........ie..",
        "..ff........ef..",
        "..e..........f..",
        ".bee........iff.",
        "..ee........ff..",
        "...ie......af...",
        "..eibbb..ibbbg..",
        "...eeiibiibbf...",
        ".....bbbbbb.....",
        ".....fffffg.....",
        "................",
    ], new Pal { { 'a', "#ffffff" }, { 'b', "#ffeaf0" }, { 'c', "#ffec9c" }, { 'd', "#f7d25c" }, { 'e', "#eed4f2" }, { 'f', "#ccbcf2" }, { 'g', "#a89fe0" }, { 'h', "#8580c4" }, { 'i', "#fffaf4" } });

    internal static PixelCanvas MoonPendant() => Sprites.Sprite(
    [
        "................",
        "..a..........b..",
        "..a..........b..",
        "..a..........b..",
        "..aa........cd..",
        "...b........b...",
        "....ceeffcca....",
        "....cccaaccb....",
        "....ccgghhab....",
        "...ccaggijaab...",
        "...cciggijhab...",
        "...aciiiijhad...",
        "....chjjjjkb....",
        "....achhhkad....",
        ".....bbbbdd.....",
        "......bbbd......",
    ], new Pal { { 'a', "#aeb5c6" }, { 'b', "#868ca2" }, { 'c', "#d2d8e2" }, { 'd', "#60657c" }, { 'e', "#f2f5f9" }, { 'f', "#ffec9c" }, { 'g', "#ffffff" }, { 'h', "#7c9ee6" }, { 'i', "#dcecff" }, { 'j', "#aecbf8" }, { 'k', "#5470c8" } });

    internal static PixelCanvas LampGreen() => Sprites.Sprite(
    [
        "................",
        "....aaab........",
        "...aabbaab......",
        "...bc..dddd.....",
        "..bbc.....d.....",
        "..bbe.....f.....",
        "..bb....ghhi....",
        "..bc...jjhhhgk..",
        ".bbc..jllhlhjk..",
        ".bbc..jlmllhjkk.",
        ".bbc.njlmlllhnk.",
        ".dbc..jjhlllhno.",
        "..dc..kihnnnpo..",
        "..dc...ipnnnpo..",
        "..dde...qiopr...",
        "..ce.....r.r....",
    ], new Pal { { 'a', "#e9dfc9" }, { 'b', "#d3c6ae" }, { 'c', "#9c8d7d" }, { 'd', "#b9aa96" }, { 'e', "#7d6f64" }, { 'f', "#937653" }, { 'g', "#7fdac6" }, { 'h', "#cbb188" }, { 'i', "#1a6c68" }, { 'j', "#bdf3e2" }, { 'k', "#2a938a" }, { 'l', "#f4fff8" }, { 'm', "#e0cca6" }, { 'n', "#48b8a8" }, { 'o', "#0f4a4a" }, { 'p', "#b1946b" }, { 'q', "#735a40" }, { 'r', "#54402f" } });

    internal static PixelCanvas LampAmber() => Sprites.Sprite(
    [
        "................",
        "....aaab........",
        "...aabbaab......",
        "...bc..dddd.....",
        "..bbc.....d.....",
        "..bbe.....f.....",
        "..bb....ghhi....",
        "..bc...jjhhhgk..",
        ".bbc..jllhlhjk..",
        ".bbc..jlmllhjkk.",
        ".bbc.njlmlllhnk.",
        ".dbc..jjhlllhno.",
        "..dc..kihnnnpo..",
        "..dc...ipnnnpo..",
        "..dde...qiopr...",
        "..ce.....r.r....",
    ], new Pal { { 'a', "#e9dfc9" }, { 'b', "#d3c6ae" }, { 'c', "#9c8d7d" }, { 'd', "#b9aa96" }, { 'e', "#7d6f64" }, { 'f', "#937653" }, { 'g', "#f4c25c" }, { 'h', "#cbb188" }, { 'i', "#944e18" }, { 'j', "#ffe298" }, { 'k', "#bf7222" }, { 'l', "#fffbe0" }, { 'm', "#e0cca6" }, { 'n', "#e09a36" }, { 'o', "#6a3412" }, { 'p', "#b1946b" }, { 'q', "#735a40" }, { 'r', "#54402f" } });

    internal static PixelCanvas LampBlue() => Sprites.Sprite(
    [
        "................",
        "....aaab........",
        "...aabbaab......",
        "...bc..dddd.....",
        "..bbc.....d.....",
        "..bbe.....f.....",
        "..bb....ghhi....",
        "..bc...jjhhhgk..",
        ".bbc..jllhlhjk..",
        ".bbc..jlmllhjkk.",
        ".bbc.njlmlllhnk.",
        ".dbc..jjhlllhno.",
        "..dc..kihnnnpo..",
        "..dc...ipnnnpo..",
        "..dde...qiopr...",
        "..ce.....r.r....",
    ], new Pal { { 'a', "#e9dfc9" }, { 'b', "#d3c6ae" }, { 'c', "#9c8d7d" }, { 'd', "#b9aa96" }, { 'e', "#7d6f64" }, { 'f', "#937653" }, { 'g', "#7cc2e0" }, { 'h', "#cbb188" }, { 'i', "#224f84" }, { 'j', "#b6e4f4" }, { 'k', "#2f70a6" }, { 'l', "#f6ffff" }, { 'm', "#e0cca6" }, { 'n', "#4a98c6" }, { 'o', "#17365e" }, { 'p', "#b1946b" }, { 'q', "#735a40" }, { 'r', "#54402f" } });

    internal static PixelCanvas CopperOre() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        ".....aaab.......",
        "...aacaade......",
        "...afcaade......",
        "...aaaaddfc.....",
        "..daaaadffcg....",
        "..daaaafccchi...",
        ".daaaaaachhhii..",
        ".ddffaadddheeei.",
        ".bdffcddddbbeei.",
        "..ffhhhddbbfbei.",
        "..ighgbbbbffcei.",
        "...ggieeeeffjj..",
        ".....icciihgj...",
    ], new Pal { { 'a', "#9490a8" }, { 'b', "#565069" }, { 'c', "#ffb468" }, { 'd', "#74708a" }, { 'e', "#3c384e" }, { 'f', "#ffd8a0" }, { 'g', "#c05c28" }, { 'h', "#e88a40" }, { 'i', "#2a2638" }, { 'j', "#8a3a1c" } });

    internal static PixelCanvas TinOre() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        ".....aaab.......",
        "...aacaade......",
        "...afcaade......",
        "...aaaaddfc.....",
        "..daaaadffcg....",
        "..daaaafccchi...",
        ".daaaaaacchhii..",
        ".ddffaadddbeeei.",
        ".bdffcddddbbeei.",
        "..ffhhhddbbfbei.",
        "..ighgbbbbffcei.",
        "...giieeeeffjj..",
        ".....icciihgj...",
    ], new Pal { { 'a', "#9490a8" }, { 'b', "#565069" }, { 'c', "#c8dce0" }, { 'd', "#74708a" }, { 'e', "#3c384e" }, { 'f', "#e6f2f2" }, { 'g', "#7a94a2" }, { 'h', "#a2bcc6" }, { 'i', "#2a2638" }, { 'j', "#566c7c" } });

    internal static PixelCanvas SilverOre() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        ".....aaab.......",
        "...aacaade......",
        "...afcaade......",
        "...aaaaddfc.....",
        "..daaaadffcg....",
        "..daaaafccchi...",
        ".daaaaaacchhii..",
        ".ddffaadddbeeei.",
        ".bdffcddddbbeei.",
        "..ffhhhddbbfbei.",
        "..ighgbbbbffcei.",
        "...giieeeeffjj..",
        ".....icciihgj...",
    ], new Pal { { 'a', "#9490a8" }, { 'b', "#565069" }, { 'c', "#ecf0fa" }, { 'd', "#74708a" }, { 'e', "#3c384e" }, { 'f', "#ffffff" }, { 'g', "#a8b0d2" }, { 'h', "#cfd6ea" }, { 'i', "#2a2638" }, { 'j', "#7e84ae" } });

    internal static PixelCanvas ShipBiscuit() => Sprites.Sprite(
    [
        "................",
        "................",
        ".....abbbac.....",
        "....abbbbaad....",
        "...aabaaaaaad...",
        "..aaaaaaaaaace..",
        "..aaaccaaccccd..",
        "..aaaddcaccccd..",
        "..aaaccccccaad..",
        "..aaaaacccaaad..",
        "..caaccccccaad..",
        "..caaccaacccaf..",
        "..daaccaaacccf..",
        "...aaaaaaaaaf...",
        "...daaaaaaaff...",
        "....dcccccdf....",
    ], new Pal { { 'a', "#eec488" }, { 'b', "#fae0b0" }, { 'c', "#d8a464" }, { 'd', "#b57c44" }, { 'e', "#86542e" }, { 'f', "#5a3420" } });

    internal static PixelCanvas PiratesGun() => Sprites.Sprite(
    [
        "................",
        ".aab............",
        "aaab............",
        "aaacb...........",
        "baccbcd.........",
        ".eeebfffd.......",
        "....gdfffd......",
        "......dffffhhf..",
        "......ijfffhhk..",
        ".......ljjhhlll.",
        "........ijjiijji",
        "........cbiiijji",
        "........e..iiiji",
        "........eb.g.iji",
        ".........ee.bjjl",
        "............bcim",
    ], new Pal { { 'a', "#ffec9c" }, { 'b', "#e3ab38" }, { 'c', "#f7d25c" }, { 'd', "#868ca2" }, { 'e', "#c17f27" }, { 'f', "#aeb5c6" }, { 'g', "#96561f" }, { 'h', "#d2d8e2" }, { 'i', "#a87040" }, { 'j', "#ca9252" }, { 'k', "#3a2028" }, { 'l', "#825034" }, { 'm', "#5c332c" } });

    internal static PixelCanvas Bullets() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        "................",
        "................",
        "......abbc......",
        ".....aabbcd.....",
        ".....bbbccd.....",
        ".....deeccf.....",
        ".....ddddf......",
        "...ggd.f........",
        "..aaged..agcc...",
        "..ggeeccaageed..",
        "..ceeeccebbeed..",
        "..ceeff.eeeeff..",
        "...ddf..dccdf...",
    ], new Pal { { 'a', "#f4f6fa" }, { 'b', "#9298ae" }, { 'c', "#474a62" }, { 'd', "#3a3d56" }, { 'e', "#686c86" }, { 'f', "#30324a" }, { 'g', "#c4c8d6" } });

    internal static PixelCanvas SeaChest() => Sprites.Sprite(
    [
        "................",
        "...aa......aa...",
        ".bcddbeeeccddec.",
        ".ecddecccccddcc.",
        ".bcddebbbeeddbf.",
        ".bcddebbecgddbg.",
        ".bcaaeeeecgaacg.",
        ".bchheeeecghhcg.",
        ".ffaaccccffaacg.",
        ".ffhhccccffhhcg.",
        ".iiaaiiiijjaajj.",
        ".iihhggkkgihhgj.",
        "..ghhiilliihhi..",
        "..fhhgfllffhhg..",
        "..ghhiiiiiihhj..",
        "...mn......mn...",
    ], new Pal { { 'a', "#d6d5de" }, { 'b', "#cca987" }, { 'c', "#926852" }, { 'd', "#aaa8b9" }, { 'e', "#ad8567" }, { 'f', "#775043" }, { 'g', "#5e3e38" }, { 'h', "#67647b" }, { 'i', "#48302f" }, { 'j', "#372830" }, { 'k', "#fff7c8" }, { 'l', "#d79c38" }, { 'm', "#4f4c62" }, { 'n', "#3b384c" } });

    internal static PixelCanvas CaptainsChest() => Sprites.Sprite(
    [
        "................",
        "...aa......aa...",
        ".bcddbeeeccddec.",
        ".ecddecccccddcc.",
        ".bcddebbbeeddbf.",
        ".bcddebbecgddbg.",
        ".bcaaeeeecgaacg.",
        ".bchheeeecghhcg.",
        ".ffaaccccffaacg.",
        ".ffhhccccffhhcg.",
        ".iiaaiiiijjaajj.",
        ".iihhggddgihhgj.",
        "..ghhiikljihhi..",
        "..fhhgfhhffhhg..",
        "..ghhiijjiihhj..",
        "...mn......mn...",
    ], new Pal { { 'a', "#fff7c8" }, { 'b', "#e8b48c" }, { 'c', "#b06050" }, { 'd', "#fbe187" }, { 'e', "#cf8768" }, { 'f', "#8d4440" }, { 'g', "#6a2f36" }, { 'h', "#d79c38" }, { 'i', "#47212d" }, { 'j', "#3c2632" }, { 'k', "#ff9ca0" }, { 'l', "#98204a" }, { 'm', "#ae722a" }, { 'n', "#7f4d22" } });
}
