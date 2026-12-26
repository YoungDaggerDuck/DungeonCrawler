// Written by tools/mockups/export_gear.py from what is worn in tools/mockups/gear.py. Never edited by hand.
// ItemArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class ItemArt
{
    internal static PixelCanvas TeaLeaves() => Sprites.Sprite(
    [
        "................",
        "..........aa....",
        ".........aab....",
        "...bb....abc....",
        "..baab...bc.bb..",
        "..baabc..bdbaab.",
        "..cbbbcd.cdbabc.",
        "...cbbcdddbbbcc.",
        "....dccdddbccdd.",
        ".....ddddeddde..",
        "......eddeeee...",
        ".......ede......",
        "......eed.......",
        ".....eed........",
        ".....ee.........",
        "................",
    ], new Pal { { 'a', "#e2f299" }, { 'b', "#b6d662" }, { 'c', "#86b44a" }, { 'd', "#5b8a3c" }, { 'e', "#3f6d34" } });

    internal static PixelCanvas TeaFlask() => Sprites.Sprite(
    [
        "................",
        "......abba......",
        "......acca......",
        ".....deeeed.....",
        "....fffgggg.....",
        "....fffgggg.....",
        "....ggghhhh.....",
        "....fffgggg.....",
        "....fffiggg.....",
        "....ffijigg.....",
        "....fffkggg.....",
        "....ggghhhh.....",
        "....fffgggg.....",
        "....fffgggg.....",
        ".....ggghh......",
        "................",
    ], new Pal { { 'a', "#c2a08e" }, { 'b', "#fff6e6" }, { 'c', "#ecd6bb" }, { 'd', "#d8688c" }, { 'e', "#9c3a62" }, { 'f', "#8cc05a" }, { 'g', "#4f8a4a" }, { 'h', "#2f6440" }, { 'i', "#ffe9ee" }, { 'j', "#ffd04a" }, { 'k', "#f29ab4" } });

    internal static PixelCanvas BlossomHat() => Sprites.Sprite(
    [
        "................",
        ".....abbbac.....",
        "....abdddbac....",
        "...abdddbbacc...",
        "...eedbbbbacc...",
        ".efeefeggghhh...",
        ".eeiieeggghhhcc.",
        "abfiifbbbbaaaacc",
        "adeffebjkbbbaacc",
        "cabbbbbkbbbaaccl",
        ".lcaaaaaaaaaccl.",
        "...llccccccll...",
        "................",
        "................",
        "................",
        "................",
    ], new Pal { { 'a', "#dba54a" }, { 'b', "#f3cb70" }, { 'c', "#b97c38" }, { 'd', "#fdeaa8" }, { 'e', "#ffe9ee" }, { 'f', "#f29ab4" }, { 'g', "#d8688c" }, { 'h', "#9c3a62" }, { 'i', "#ffd04a" }, { 'j', "#86bb5c" }, { 'k', "#3f7c48" }, { 'l', "#8a5630" } });

    internal static PixelCanvas BlossomRobe() => Sprites.Sprite(
    [
        "................",
        "....abccccbd....",
        "..aabbceecddff..",
        ".aabbbbccdddddf.",
        "aabbbbbccddddddf",
        "abbbbbbcceddddff",
        "abbbfbbbccdfddff",
        "cebf.bbbbcd.fdce",
        "....ghhhihhg....",
        "....ghhiiihg....",
        "....bbbbfddd....",
        "...abjbbfddddf..",
        "...ajkjbfddddf..",
        "...ablbdfdddff..",
        "...dddddffffff..",
        "................",
    ], new Pal { { 'a', "#ffd8df" }, { 'b', "#f5afc0" }, { 'c', "#fff6e6" }, { 'd', "#e085a0" }, { 'e', "#ecd6bb" }, { 'f', "#b3577c" }, { 'g', "#74294e" }, { 'h', "#a53f6b" }, { 'i', "#ffd95a" }, { 'j', "#ffe9ee" }, { 'k', "#ffd04a" }, { 'l', "#f29ab4" } });

    internal static PixelCanvas BlossomSandals() => Sprites.Sprite(
    [
        "................",
        "................",
        "..abba....abba..",
        ".abcbad..abbcad.",
        ".acecad..abcecd.",
        ".afgfhd..affghd.",
        ".ffbbhh..ffbbhh.",
        ".fbbbah..fbbbah.",
        ".fbbbah..fbbbah.",
        ".abbbad..abbbad.",
        ".abbbad..abbbad.",
        ".dabbad..dabbad.",
        ".ddaadd..ddaadd.",
        "..dddd....dddd..",
        "..iiii....iiii..",
        "................",
    ], new Pal { { 'a', "#dba54a" }, { 'b', "#f3cb70" }, { 'c', "#ffe9ee" }, { 'd', "#b97c38" }, { 'e', "#ffd04a" }, { 'f', "#d8688c" }, { 'g', "#f29ab4" }, { 'h', "#9c3a62" }, { 'i', "#8a5630" } });

    internal static PixelCanvas KoiPearl() => Sprites.Sprite(
    [
        "....aa....bb....",
        "...a........b...",
        "..a..........b..",
        "..a..........b..",
        "...a........b...",
        "....aa....bb....",
        "......accb......",
        "......cccd......",
        ".....eeeffg.....",
        "....ehhefffg....",
        "...ehheeffffi...",
        "...eheeeeffgi...",
        "...eeeeeeejji...",
        "...jffeeejjii...",
        "....gffjjjii....",
        ".....giiiii.....",
    ], new Pal { { 'a', "#d8688c" }, { 'b', "#9c3a62" }, { 'c', "#ffd95a" }, { 'd', "#c98a34" }, { 'e', "#fbf0f0" }, { 'f', "#ff9248" }, { 'g', "#d4552c" }, { 'h', "#ffffff" }, { 'i', "#a193b8" }, { 'j', "#dccfdf" } });

    internal static PixelCanvas CherryHeart() => Sprites.Sprite(
    [
        "................",
        "...aaa...aaa....",
        "..abbba.abbaa...",
        ".abccbbabbbbaa..",
        ".abccbbbbbbbaa..",
        ".abcbbbbbbbbaa..",
        ".abbbbbbbddbaa..",
        "..abbbbdedded...",
        "...abbbddffdd...",
        "....abbbeffe....",
        ".....abbdeed....",
        "......aaa.......",
        ".......a........",
        "................",
        "................",
        "................",
    ], new Pal { { 'a', "#a82a48" }, { 'b', "#e8485c" }, { 'c', "#ffa0a0" }, { 'd', "#ffe9ee" }, { 'e', "#f29ab4" }, { 'f', "#ffd04a" } });
}
