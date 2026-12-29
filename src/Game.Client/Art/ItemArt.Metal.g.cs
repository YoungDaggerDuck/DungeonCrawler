// Written by tools/mockups/platebag.py: armour of plain metal as it lies in the bag (decision 0196). Never edited by hand. ItemArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class ItemArt
{
    internal static PixelCanvas CopperHelmet() => Sprites.Sprite(
    [
        "................",
        ".......gf.......",
        ".......ge.......",
        "......egec......",
        ".....gegecc.....",
        "....gfegecdd....",
        "...gggfgededc...",
        "...gggfgeeedc...",
        "..fffgfedeedcb..",
        "..feeeedcddcac..",
        "..fgggggfffeeb..",
        ".gfdddddddccadc.",
        ".ffc........cdc.",
        ".efd........edb.",
        "..fed......fed..",
        "..edc......edb..",
    ], new Pal { { 'a', "#4a1c28" }, { 'b', "#7a2f38" }, { 'c', "#a8462f" }, { 'd', "#d0693a" }, { 'e', "#ec8d4c" }, { 'f', "#fbb478" }, { 'g', "#ffe0a8" } });

    internal static PixelCanvas CopperBreastplate() => Sprites.Sprite(
    [
        ".....hbbbbh.....",
        "..jji.hbbh.igg..",
        ".jkkij.hh.jiigd.",
        "jkkjgkkjjiidigdc",
        "jjjidkkjjigdigdc",
        "iiigdjjjiigdgddc",
        ".ggd.iiiggd.ddc.",
        ".....gjjigd.....",
        ".....iiiggc.....",
        "....aeekkeaa....",
        "....hhffffbb....",
        "....hhffffbb....",
        "...hhhfffffbb...",
        "...fffbbbbbbb...",
        "................",
        "................",
    ], new Pal { { 'a', "#4a2a2c" }, { 'b', "#1c4a54" }, { 'c', "#7a2f38" }, { 'd', "#a8462f" }, { 'e', "#8c5a40" }, { 'f', "#3a8f88" }, { 'g', "#d0693a" }, { 'h', "#5cb4a2" }, { 'i', "#ec8d4c" }, { 'j', "#fbb478" }, { 'k', "#ffe0a8" } });

    internal static PixelCanvas CopperLeggings() => Sprites.Sprite(
    [
        "...aeeeeeeeee...",
        "..hhhffffffffb..",
        "..hhhffbbfffbb..",
        ".ijjjig..iiiggd.",
        ".ijjjig..iiiggd.",
        ".giiigd..gggddc.",
        "..ikkjg..gjjid..",
        "..jjjig..iiigc..",
        "..gggdc..dddcc..",
        ".ijkjig..gijigd.",
        ".ijkjig..gijigd.",
        "..ijkig..gijgd..",
        "..gijgd..dgidc..",
        ".ijkkji..gijjig.",
        ".ijjjig..iiiigd.",
        "..gggd....dddc..",
    ], new Pal { { 'a', "#4a2a2c" }, { 'b', "#1c4a54" }, { 'c', "#7a2f38" }, { 'd', "#a8462f" }, { 'e', "#8c5a40" }, { 'f', "#3a8f88" }, { 'g', "#d0693a" }, { 'h', "#5cb4a2" }, { 'i', "#ec8d4c" }, { 'j', "#fbb478" }, { 'k', "#ffe0a8" } });

    internal static PixelCanvas BronzeHelmet() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        ".i............i.",
        ".i....hjhd....i.",
        ".kg..jejeee..ki.",
        ".kkkjhhjeeedlli.",
        ".ikjjjhhdeechff.",
        "..idjjjjheeccg..",
        "..bheehededcbb..",
        "..djjjejhchhea..",
        "...eeeheeedcb...",
        ".......cb.......",
        "................",
        "................",
        "................",
    ], new Pal { { 'a', "#33221e" }, { 'b', "#5a3b24" }, { 'c', "#84592a" }, { 'd', "#ad7d34" }, { 'e', "#cfa04a" }, { 'f', "#aa957a" }, { 'g', "#cbb898" }, { 'h', "#ecc872" }, { 'i', "#e4d6b8" }, { 'j', "#fbeba8" }, { 'k', "#f4ead2" }, { 'l', "#fffaf0" } });

    internal static PixelCanvas BronzeBreastplate() => Sprites.Sprite(
    [
        ".....hcccch.....",
        "..jji.hcch.igg..",
        ".jkkij.hh.jiigd.",
        "jkkjgkkjjiidigdb",
        "jjjidkkjjigdigdb",
        "iiigdjjjiigdgddb",
        ".ggd.iiiggd.ddb.",
        ".....gjjigd.....",
        ".....iiiggb.....",
        "....aeekkeaa....",
        "....jihjihig....",
        "....jihjihig....",
        "...jighigfgdb...",
        "...ggdcgdcdbb...",
        "................",
        "................",
    ], new Pal { { 'a', "#4a2a2c" }, { 'b', "#5a3b24" }, { 'c', "#7c1e38" }, { 'd', "#84592a" }, { 'e', "#8c5a40" }, { 'f', "#d8423e" }, { 'g', "#ad7d34" }, { 'h', "#f0664c" }, { 'i', "#cfa04a" }, { 'j', "#ecc872" }, { 'k', "#fbeba8" } });

    internal static PixelCanvas BronzeLeggings() => Sprites.Sprite(
    [
        "...aeeeeeeeee...",
        "..hhhffffffffc..",
        "..hhhffccfffcc..",
        ".ijjjig..iiiggd.",
        ".ijjjig..iiiggd.",
        ".giiigd..gggddb.",
        "..ikkjg..gjjid..",
        "..jjjig..iiigb..",
        "..gggdb..dddbb..",
        ".ijkjig..gijigd.",
        ".ijkjig..gijigd.",
        "..ijkig..gijgd..",
        "..gijgd..dgidb..",
        ".ijkkji..gijjig.",
        ".ijjjig..iiiigd.",
        "..gggd....dddb..",
    ], new Pal { { 'a', "#4a2a2c" }, { 'b', "#5a3b24" }, { 'c', "#7c1e38" }, { 'd', "#84592a" }, { 'e', "#8c5a40" }, { 'f', "#d8423e" }, { 'g', "#ad7d34" }, { 'h', "#f0664c" }, { 'i', "#cfa04a" }, { 'j', "#ecc872" }, { 'k', "#fbeba8" } });
}
