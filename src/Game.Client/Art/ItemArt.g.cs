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
        ".........abbb...",
        "........abbaac..",
        "...aba..abaac...",
        "....caa.aacc....",
        ".....cccc.......",
        "....ddecdffff...",
        "..deeeggggfffh..",
        ".deeegiiiigffhh.",
        ".deegiijjiigfhh.",
        ".deegijjjjigfhh.",
        ".dddgijjjjighhk.",
        ".fdddgiiiighhhk.",
        "..fflmmnnmmlhh..",
        ".fdf.floolh.hhk.",
        "................",
        "................",
    ], new Pal { { 'a', "#8cc94a" }, { 'b', "#e6f78c" }, { 'c', "#2f7a3c" }, { 'd', "#86c046" }, { 'e', "#c3e268" }, { 'f', "#549a3f" }, { 'g', "#f5e6bd" }, { 'h', "#2f6e3e" }, { 'i', "#24404a" }, { 'j', "#1b323e" }, { 'k', "#1d4a3a" }, { 'l', "#46242a" }, { 'm', "#7a4129" }, { 'n', "#ffd95a" }, { 'o', "#d08a2c" } });

    internal static PixelCanvas MossTunic() => Sprites.Sprite(
    [
        "................",
        "....abcddcae....",
        "..abbaaccaeeef..",
        ".abbbbaaaeeeeff.",
        "abbbaaeaaeeeefff",
        "abaeaageageheffi",
        "eaa.gdgggdhh.ffi",
        "dcd.ggdgdghh.cdc",
        "....gggdgghh....",
        "....jkkllkkj....",
        "....aaaeeeef....",
        "...abbeaeeeff...",
        "...abaeaeeeff...",
        "...ea.aee.eff...",
        "....e..e...f....",
        "................",
    ], new Pal { { 'a', "#86c046" }, { 'b', "#c3e268" }, { 'c', "#c9ab7c" }, { 'd', "#f5e6bd" }, { 'e', "#549a3f" }, { 'f', "#2f6e3e" }, { 'g', "#bd7d43" }, { 'h', "#8f5630" }, { 'i', "#1d4a3a" }, { 'j', "#46242a" }, { 'k', "#7a4129" }, { 'l', "#ffd95a" } });

    internal static PixelCanvas MossLeggings() => Sprites.Sprite(
    [
        "................",
        "...abbbccbba....",
        "...deedffffg....",
        "...deedffffg....",
        "...dedf.fffgg...",
        "...dedf.fffgg...",
        "...dhhi.fhhig...",
        "...dhhi.fhhig...",
        "...fddf.ffggg...",
        "..jkkkj.jkkkj...",
        "..hhhii.hhhii...",
        "..hhiii.hhiii...",
        ".hhhhii.hhhhiii.",
        ".hihhhi.hihhhii.",
        ".aaaaaa.aaaaaaa.",
        "................",
    ], new Pal { { 'a', "#46242a" }, { 'b', "#7a4129" }, { 'c', "#ffd95a" }, { 'd', "#86c046" }, { 'e', "#c3e268" }, { 'f', "#549a3f" }, { 'g', "#2f6e3e" }, { 'h', "#bd7d43" }, { 'i', "#8f5630" }, { 'j', "#c9ab7c" }, { 'k', "#f5e6bd" } });

    internal static PixelCanvas PebbleCharm() => Sprites.Sprite(
    [
        "....aa....bb....",
        "...a........b...",
        "..a..........b..",
        "..a..........b..",
        "...a........b...",
        "....aa....bb....",
        "......accb......",
        "......cccd......",
        "....effffeeg....",
        "...ehhfiiieeg...",
        "...efhiijiiggk..",
        "...effllllmggk..",
        "...eeffeiegggk..",
        "...geefeieggkk..",
        "....ggeegggkk...",
        ".....gggkkkk....",
    ], new Pal { { 'a', "#d9a25a" }, { 'b', "#8f5630" }, { 'c', "#ffd95a" }, { 'd', "#d08a2c" }, { 'e', "#9698b4" }, { 'f', "#c3c8d8" }, { 'g', "#6d6c8c" }, { 'h', "#f0f3f7" }, { 'i', "#8eecc8" }, { 'j', "#e2fff0" }, { 'k', "#4a4766" }, { 'l', "#4fc7b4" }, { 'm', "#2b8a8c" } });

    internal static PixelCanvas GlowcapCrown() => Sprites.Sprite(
    [
        "......abba......",
        ".....abcbba.....",
        ".....bbbbba.....",
        ".aba.ddaadd.aba.",
        "abcba..ef..abcba",
        "ddaad..ef..ddaad",
        "..ef...ef...ef..",
        "..efgggefgggef..",
        ".hefiiiiiiiiefj.",
        "khklmmiiiimmnjjo",
        "khhhllmmmmlnjjjo",
        ".kkhkklllnkjjoo.",
        "..jjkkkjkkjjoo..",
        "....jj..jj.o....",
        "................",
        "................",
    ], new Pal { { 'a', "#4fc7b4" }, { 'b', "#8eecc8" }, { 'c', "#e2fff0" }, { 'd', "#2b8a8c" }, { 'e', "#e9edf4" }, { 'f', "#9aa3bd" }, { 'g', "#46242a" }, { 'h', "#c3e268" }, { 'i', "#24404a" }, { 'j', "#549a3f" }, { 'k', "#86c046" }, { 'l', "#bd7d43" }, { 'm', "#7a4129" }, { 'n', "#8f5630" }, { 'o', "#2f6e3e" } });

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
