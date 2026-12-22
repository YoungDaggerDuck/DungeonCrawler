// Written by tools/mockups/export_items.py from the items drawn in tools/mockups/look_items.py. Never edited by hand.
// ItemArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class ItemArt
{
    internal static PixelCanvas Wood() => Sprites.Sprite(
    [
        "................",
        "................",
        ".......aa..aa...",
        "......abbb.abb..",
        "......cbbbdbbc..",
        "........ccdbc...",
        "...eefffffffff..",
        "..eggefffffffff.",
        ".eggggedddddddd.",
        ".eghhgeddddiidd.",
        ".eghhgedddddddd.",
        ".eggggeiiiiiiii.",
        ".eggggeiiiiiiii.",
        "..eggejjjjjjjjj.",
        "...eejjjjjjjjj..",
        "................",
    ], new Pal { { 'a', "#a5d14a" }, { 'b', "#62ab3c" }, { 'c', "#33803f" }, { 'd', "#b0723a" }, { 'e', "#8a5630" }, { 'f', "#d39a50" }, { 'g', "#e0b36a" }, { 'h', "#f8e0a4" }, { 'i', "#84502e" }, { 'j', "#5c3329" } });

    internal static PixelCanvas PalmWood() => Sprites.Sprite(
    [
        "................",
        "....aaa.aaa.....",
        "..aabbbaabbaa...",
        ".abcc.cbc.cbba..",
        ".b....adb...cb..",
        "......bdc....c..",
        "...eefffffffff..",
        "..eggefffffffff.",
        ".eggggedddddddd.",
        ".eghhgeddddeedd.",
        ".eghhgedddddddd.",
        ".eggggeeeeeeeee.",
        ".eggggeeeeeeeee.",
        "..eggeiiiiiiiii.",
        "...eeiiiiiiiii..",
        "................",
    ], new Pal { { 'a', "#8fd46a" }, { 'b', "#4aa65a" }, { 'c', "#2c7a4a" }, { 'd', "#c9a566" }, { 'e', "#a07e4e" }, { 'f', "#e6cb8e" }, { 'g', "#f0dca6" }, { 'h', "#fff6d8" }, { 'i', "#75593a" } });

    internal static PixelCanvas CherryWood() => Sprites.Sprite(
    [
        ".......aa.ab....",
        "......abbaba....",
        ".......bcdba....",
        "......abdcee.aa.",
        "......eabaefabbe",
        ".......fegf.eba.",
        "...hhiiiiiiiii..",
        "..hjjhiiiiiiiii.",
        ".hjjjjhgggggggg.",
        ".hjkkjhgggghhgg.",
        ".hjkkjhgggggggg.",
        ".hjjjjhhhhhhhhh.",
        ".hjjjjhhhhhhhhh.",
        "..hjjhlllllllll.",
        "...hhlllllllll..",
        "................",
    ], new Pal { { 'a', "#f8b6c8" }, { 'b', "#ffe6ec" }, { 'c', "#ffd95a" }, { 'd', "#c8503c" }, { 'e', "#e88aa6" }, { 'f', "#c25a80" }, { 'g', "#97484e" }, { 'h', "#6e3040" }, { 'i', "#bd6c62" }, { 'j', "#edb588" }, { 'k', "#fbdcae" }, { 'l', "#46202e" } });

    internal static PixelCanvas PineWood() => Sprites.Sprite(
    [
        "........a.......",
        ".......aba......",
        "......a.b.a.a...",
        "......babababa..",
        ".......cbdbcb...",
        "........cdc.c...",
        "...eefffffffff..",
        "..eggefffffffff.",
        ".eggggedddddddd.",
        ".eghhgeddddeedd.",
        ".eghhgedddddddd.",
        ".eggggeeeeeeeee.",
        ".eggggeeeeeeeee.",
        "..eggeiiiiiiiii.",
        "...eeiiiiiiiii..",
        "................",
    ], new Pal { { 'a', "#58ac74" }, { 'b', "#2f7a5e" }, { 'c', "#1d4f4a" }, { 'd', "#6d4e40" }, { 'e', "#4e3635" }, { 'f', "#906c50" }, { 'g', "#c69c70" }, { 'h', "#e6c698" }, { 'i', "#33232a" } });

    internal static PixelCanvas Stone() => Sprites.Sprite(
    [
        "................",
        "......aaaa......",
        ".....aaaaabb....",
        "....accaaabbb...",
        "...accaaabbbbd..",
        "..aacaaaabbbdd..",
        "..aaaaaabbbbdd..",
        ".aaaaaaabbbddd..",
        ".bbbaaabbbddddd.",
        ".bbbbbabbddaade.",
        ".bbbbbbdddaaabd.",
        ".ddbbbdddaabbbd.",
        "..dddddeebbbbdd.",
        "..eeeeeeeddddde.",
        "...eeeeeeeddde..",
        "................",
    ], new Pal { { 'a', "#b6bccc" }, { 'b', "#8f92ad" }, { 'c', "#dde3ea" }, { 'd', "#6b6a8a" }, { 'e', "#4c4767" } });

    internal static PixelCanvas Earth() => Sprites.Sprite(
    [
        "................",
        "................",
        "......aaa.......",
        ".....aabbbc.....",
        "....aabbbccc....",
        "...abbbbcccdd...",
        "..abbbbbccdddd..",
        "..bbbbcccdeedd..",
        ".bbbbccccefdddg.",
        ".bbccccccddddgg.",
        ".cccccdddddddgg.",
        ".cccddddggddggg.",
        "..ddddgggggggg..",
        "...ggggggggg....",
        "................",
        "................",
    ], new Pal { { 'a', "#cda068" }, { 'b', "#ad7c48" }, { 'c', "#8d5f38" }, { 'd', "#6b432c" }, { 'e', "#8f92ad" }, { 'f', "#6b6a8a" }, { 'g', "#4a2c26" } });

    internal static PixelCanvas Moss() => Sprites.Sprite(
    [
        "................",
        "................",
        ".....aaaa.......",
        "....abbaaccc....",
        "...aabaaccccc...",
        "...aaaccccccd...",
        "..aaccccccddaa..",
        ".abbaaccddabaacc",
        "abbaacccdaaaaccc",
        "aaacccccdaaccccd",
        "aaccccccdccccccd",
        "cccccccddcccccdd",
        "dcccccddedcccdde",
        ".ddddddeeedddde.",
        "..eeeeee..eeee..",
        "................",
    ], new Pal { { 'a', "#a5d14a" }, { 'b', "#dcec7c" }, { 'c', "#62ab3c" }, { 'd', "#33803f" }, { 'e', "#1f5548" } });

    internal static PixelCanvas Mushroom() => Sprites.Sprite(
    [
        "................",
        ".....aaaab......",
        "...aaaaaaabb....",
        "..accaaaaabbd...",
        ".aaccaaaccbbbd..",
        ".aaaaaaaccbbbdd.",
        "aaaaaaabbbbbbbdd",
        "aaccabbbbbbbbbdd",
        "bbccbbbbbbccdddd",
        ".ddddddddddcddd.",
        "...eefggggfee...",
        ".....hhhffg.....",
        ".....hhhffg.....",
        ".....hhhffg.....",
        ".....hhhffg.....",
        "......hffg......",
    ], new Pal { { 'a', "#cdab54" }, { 'b', "#a6853e" }, { 'c', "#f6ecd0" }, { 'd', "#81682f" }, { 'e', "#554621" }, { 'f', "#d3c6b4" }, { 'g', "#9a8c90" }, { 'h', "#f6eedc" } });

    internal static PixelCanvas Bloom() => Sprites.Sprite(
    [
        "......aab.......",
        ".....aaabc......",
        "..aab.aabc.aab..",
        ".aaaababbcaaabc.",
        ".aaabbcdecbbbbc.",
        "..bbccdddeccbc..",
        "...cabedeeabc...",
        "..aaabceecbbac..",
        ".aaaabcabccbbbc.",
        ".aaabc.aabccbbc.",
        "..cbc..abbc.cc..",
        ".......cbc......",
        "...ff...g.......",
        "...gffg.g.......",
        "....hgggh.......",
        "........h.......",
    ], new Pal { { 'a', "#b68fe6" }, { 'b', "#8f62cc" }, { 'c', "#6a40a4" }, { 'd', "#ffe36a" }, { 'e', "#e8962c" }, { 'f', "#a5d14a" }, { 'g', "#62ab3c" }, { 'h', "#33803f" } });

    internal static PixelCanvas Blossom() => Sprites.Sprite(
    [
        "..........aa.ab.",
        ".........abbaba.",
        "..aa.ab..abcdba.",
        ".abbabae..edceae",
        ".abcdbae.abebaef",
        "..edcea..aafaaf.",
        ".ababaef.gfe.f..",
        ".aafaaf.hg......",
        "..f.ef.hg.aa.a..",
        "......hg.abbaba.",
        ".ij..khg.abcdbe.",
        ".iji.kg.g.edcef.",
        "..likhg..abeaef.",
        "...mkg....af.f..",
        "..mkg...........",
        "..kg............",
    ], new Pal { { 'a', "#f8b6c8" }, { 'b', "#ffe6ec" }, { 'c', "#ffd95a" }, { 'd', "#c8503c" }, { 'e', "#e88aa6" }, { 'f', "#c25a80" }, { 'g', "#54302a" }, { 'h', "#80492c" }, { 'i', "#62ab3c" }, { 'j', "#a5d14a" }, { 'k', "#aa6a34" }, { 'l', "#33803f" }, { 'm', "#cf9548" } });

    internal static PixelCanvas MossHood() => Sprites.Sprite(
    [
        "................",
        ".....aaaab......",
        "...aaaaaabbb....",
        "..aaaaabbbbbb...",
        ".aaaabbbbbbbbb..",
        ".aaabbbbbbbbbbc.",
        ".aabbccccccbbbc.",
        ".abbcddddddcbbc.",
        ".abbdeeeeeedbbc.",
        ".abbdeeeeeedbbc.",
        ".bbbdeeeeeedbcc.",
        ".bbbcddddddcbcc.",
        "..bbbffgggbbcc..",
        "..ccbb.fg.bccc..",
        "...ccc....ccc...",
        "................",
    ], new Pal { { 'a', "#a5d14a" }, { 'b', "#62ab3c" }, { 'c', "#33803f" }, { 'd', "#1f5548" }, { 'e', "#153040" }, { 'f', "#ecd9a6" }, { 'g', "#b4935a" } });

    internal static PixelCanvas MossTunic() => Sprites.Sprite(
    [
        "................",
        "...aa......bb...",
        "..aaabc..cbbbd..",
        ".aaaabccccbbbdd.",
        "aaaaabbefbbbbbdd",
        "aaaabbbefbbbbbdd",
        "aaaabbbefbbbbbdd",
        "aab.bbbbbbbbb.dd",
        "bbb.bbbbbbbbd.dd",
        "....bbbbbbbbd...",
        "....gggeegggh...",
        "....hhhffhhhh...",
        "...aabbbbbbdd...",
        "...abbbbbbbdd...",
        "...dddddddddd...",
        "................",
    ], new Pal { { 'a', "#a5d14a" }, { 'b', "#62ab3c" }, { 'c', "#1f5548" }, { 'd', "#33803f" }, { 'e', "#ecd9a6" }, { 'f', "#b4935a" }, { 'g', "#82482e" }, { 'h', "#532a2c" } });

    internal static PixelCanvas MossLeggings() => Sprites.Sprite(
    [
        "................",
        "...aaaabbaac....",
        "...ccccddccc....",
        "..eeeffffffgg...",
        "..eeeffffffgg...",
        "..eeffffffggg...",
        "..eeff..fffgg...",
        "..eeff..fffgg...",
        "..eeff..fffgg...",
        "..eeff..fffgg...",
        "..ffff..ffggg...",
        "..ffgg..fgggg...",
        ".hhha...hhha....",
        ".hhhaa..hhhaa...",
        ".ccccc..ccccc...",
        "................",
    ], new Pal { { 'a', "#82482e" }, { 'b', "#ecd9a6" }, { 'c', "#532a2c" }, { 'd', "#b4935a" }, { 'e', "#a5d14a" }, { 'f', "#62ab3c" }, { 'g', "#33803f" }, { 'h', "#ac6c3a" } });

    internal static PixelCanvas PebbleCharm() => Sprites.Sprite(
    [
        "....aa....bb....",
        "...a........b...",
        "..a..........b..",
        "..a..........b..",
        "..a..........b..",
        "...a........b...",
        "....aa....bb....",
        "......aabb......",
        ".....caabbd.....",
        "....ccceeedd....",
        "...cffceggedd...",
        "...cfcegghedd...",
        "...cceegheddi...",
        "....eeeeeddi....",
        ".....ddddii.....",
        "................",
    ], new Pal { { 'a', "#ecd9a6" }, { 'b', "#b4935a" }, { 'c', "#b6bccc" }, { 'd', "#6b6a8a" }, { 'e', "#8f92ad" }, { 'f', "#dde3ea" }, { 'g', "#a5d14a" }, { 'h', "#62ab3c" }, { 'i', "#4c4767" } });

    internal static PixelCanvas Gel() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        "................",
        "................",
        "......aaaa......",
        "....aabcccaa....",
        "...abbbcccdda...",
        "..acccccccddea..",
        "..accccccdcdea..",
        "..adccccddddea..",
        "..adddcdddddea..",
        "..addddddeeeea..",
        "...aaaaaaaaaa...",
        "................",
        "................",
    ], new Pal { { 'a', "#1f5a4c" }, { 'b', "#e8ffc6" }, { 'c', "#90e08e" }, { 'd', "#4fb873" }, { 'e', "#74e6cc" } });

    internal static PixelCanvas Ember() => Sprites.Sprite(
    [
        "................",
        "......aaaa......",
        "....aabbbcaa....",
        "...abbbbdccca...",
        "..abbbbefdccca..",
        "..abbcedfdeccca.",
        ".abbccgeddeccca.",
        ".abccedeggegccha",
        ".accefdecccgchha",
        ".accgedegccchhha",
        "..acccggcccchhha",
        "..ahccccccchhha.",
        "...ahhhhhhhhha..",
        "....aaahhhaaa...",
        ".......aaa......",
        "................",
    ], new Pal { { 'a', "#3e252b" }, { 'b', "#8a5e50" }, { 'c', "#66423d" }, { 'd', "#ffc43e" }, { 'e', "#f47a22" }, { 'f', "#fff3b0" }, { 'g', "#c23c18" }, { 'h', "#4d3032" } });

    internal static PixelCanvas Workbench() => Sprites.Sprite(
    [
        ".aaaaaaaaaaaaaa.",
        "aaaabbaaaaaaaaac",
        "aaabdbeeaaaaaaac",
        "aaabbbaaeeaaaaac",
        "aaaabaaaaaeeaaac",
        "acccccccccccccac",
        "aaaaaaaaaaaaaaac",
        "ffffffffffffffff",
        "cccccccccccccccg",
        "gggggggggggggggh",
        "hhhhhhhhhhhhhhhh",
        "ccg..........ccg",
        "ccghhhhhhhhhhccg",
        "ccgaaaaaaaaaaccg",
        "ccgggggggggggccg",
        "ccg..........ccg",
        "ggh..........ggh",
    ], new Pal { { 'a', "#cf9548" }, { 'b', "#b6bccc" }, { 'c', "#aa6a34" }, { 'd', "#dde3ea" }, { 'e', "#744434" }, { 'f', "#ecc474" }, { 'g', "#80492c" }, { 'h', "#54302a" } });
}
