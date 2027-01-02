// Coins of three kinds and the arrow, as they lie in their slots and on the ground (decision 0250). Written by tools/mockups/export_small.py from smallthings.py. Never edited by hand.

using Engine.Graphics;

namespace Game.Art;

public static partial class ItemArt
{
    internal static PixelCanvas CopperCoin() => Sprites.Sprite(
    [
        "..aaaab..",
        ".acbbbbd.",
        "acbbdabbd",
        "abbbdabbd",
        "abbbdabdd",
        "ebbbbbddf",
        "fedddddff",
        ".fefefff.",
        "..fefff..",
    ], new Pal { { 'a', "#f0aa6c" }, { 'b', "#d17c43" }, { 'c', "#ffe0b4" }, { 'd', "#a4552f" }, { 'e', "#7a3c2c" }, { 'f', "#4a2324" } });

    internal static PixelCanvas SilverCoin() => Sprites.Sprite(
    [
        "..aaaab..",
        ".acbbbbd.",
        "acdabdabd",
        "abdabdabd",
        "abdabdadd",
        "ebbbbbddf",
        "fedddddff",
        ".fefefff.",
        "..fefff..",
    ], new Pal { { 'a', "#e2ebf6" }, { 'b', "#bcc9dc" }, { 'c', "#ffffff" }, { 'd', "#8c99b6" }, { 'e', "#626d8c" }, { 'f', "#3c4460" } });

    internal static PixelCanvas GoldCoin() => Sprites.Sprite(
    [
        "..aaaab..",
        ".acbbbbd.",
        "acdbdbdbd",
        "abdddddbd",
        "abaaaaadd",
        "ebbbbbddf",
        "fedddddff",
        ".fefefff.",
        "..fefff..",
    ], new Pal { { 'a', "#ffe07a" }, { 'b', "#f2bf3c" }, { 'c', "#fff8d0" }, { 'd', "#c98a26" }, { 'e', "#96591f" }, { 'f', "#5f3020" } });

    internal static PixelCanvas Arrow() => Sprites.Sprite(
    [
        "..........ab",
        ".........aac",
        "........accc",
        ".......acccd",
        ".......efcd.",
        "......efg...",
        ".....efg....",
        "..hiefg.....",
        ".hiefgj.....",
        "hiefgjk.....",
        "iefgjk......",
        ".fgjk.......",
    ], new Pal { { 'a', "#e4e9ee" }, { 'b', "#ffffff" }, { 'c', "#a9b4c2" }, { 'd', "#5f6b80" }, { 'e', "#e2b375" }, { 'f', "#b57b46" }, { 'g', "#6f432c" }, { 'h', "#cfc4b6" }, { 'i', "#f6efe2" }, { 'j', "#d8514a" }, { 'k', "#8e2f3a" } });

    internal static PixelCanvas TinyCopper() => Sprites.Sprite(
    [
        ".aba.",
        "abccd",
        "accde",
        "acdde",
        ".def.",
    ], new Pal { { 'a', "#f0aa6c" }, { 'b', "#ffe0b4" }, { 'c', "#d17c43" }, { 'd', "#a4552f" }, { 'e', "#7a3c2c" }, { 'f', "#4a2324" } });

    internal static PixelCanvas TinySilver() => Sprites.Sprite(
    [
        ".aba.",
        "abccd",
        "accde",
        "acdde",
        ".def.",
    ], new Pal { { 'a', "#e2ebf6" }, { 'b', "#ffffff" }, { 'c', "#bcc9dc" }, { 'd', "#8c99b6" }, { 'e', "#626d8c" }, { 'f', "#3c4460" } });

    internal static PixelCanvas TinyGold() => Sprites.Sprite(
    [
        ".aba.",
        "abccd",
        "accde",
        "acdde",
        ".def.",
    ], new Pal { { 'a', "#ffe07a" }, { 'b', "#fff8d0" }, { 'c', "#f2bf3c" }, { 'd', "#c98a26" }, { 'e', "#96591f" }, { 'f', "#5f3020" } });
}
