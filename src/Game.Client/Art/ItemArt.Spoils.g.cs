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
}
