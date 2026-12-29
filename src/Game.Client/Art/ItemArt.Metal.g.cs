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

    internal static PixelCanvas IronHelmet() => Sprites.Sprite(
    [
        "................",
        "................",
        ".......oj.......",
        ".m....oljj....m.",
        ".nnnnolljjgnppm.",
        ".mnnloolljgjnnk.",
        "..kmllllljgcmi..",
        "...jljjjggcgc...",
        "....jjjoljga....",
        "....hhbojbdb....",
        "....hffojddb....",
        "....dffjeddb....",
        ".....dffffb.....",
        "......bddb......",
        "................",
        "................",
    ], new Pal { { 'a', "#22222e" }, { 'b', "#26283a" }, { 'c', "#3a3b4a" }, { 'd', "#3c4058" }, { 'e', "#565969" }, { 'f', "#5a6080" }, { 'g', "#777b8c" }, { 'h', "#7e86a4" }, { 'i', "#aa957a" }, { 'j', "#9b9fae" }, { 'k', "#cbb898" }, { 'l', "#c2c6d0" }, { 'm', "#e4d6b8" }, { 'n', "#f4ead2" }, { 'o', "#eceef2" }, { 'p', "#fffaf0" } });

    internal static PixelCanvas IronBreastplate() => Sprites.Sprite(
    [
        ".....fbbbbf.....",
        "..iih.fbbf.hgg..",
        ".ikkhi.ff.ihhgd.",
        "ikkigkkiihhdhgdc",
        "iiihdkkiihgdhgdc",
        "hhhgdiiihhgdgddc",
        ".ggd.hhhggd.ddc.",
        ".....giihgd.....",
        ".....hhhggc.....",
        "....aeejjeaa....",
        "....iihihhgg....",
        "....iihihhgd....",
        "...iihg.hggdc...",
        "...ggdd.gddcc...",
        "................",
        "................",
    ], new Pal { { 'a', "#4a2a2c" }, { 'b', "#342e44" }, { 'c', "#3a3b4a" }, { 'd', "#565969" }, { 'e', "#8c5a40" }, { 'f', "#6e5c6c" }, { 'g', "#777b8c" }, { 'h', "#9b9fae" }, { 'i', "#c2c6d0" }, { 'j', "#fff098" }, { 'k', "#eceef2" } });

    internal static PixelCanvas IronLeggings() => Sprites.Sprite(
    [
        "...afffffffff...",
        "..gggddddddddb..",
        "..gggddbbdddbb..",
        ".ijjjih..iiihhe.",
        ".ijjjih..iiihhe.",
        ".hiiihe..hhheec.",
        "..ikkjh..hjjie..",
        "..jjjih..iiihc..",
        "..hhhec..eeecc..",
        ".ijkjih..hijihe.",
        ".ijkjih..hijihe.",
        "..ijkih..hijhe..",
        "..hijhe..ehiec..",
        ".ijkkji..hijjih.",
        ".ijjjih..iiiihe.",
        "..hhhe....eeec..",
    ], new Pal { { 'a', "#4a2a2c" }, { 'b', "#342e44" }, { 'c', "#3a3b4a" }, { 'd', "#54465a" }, { 'e', "#565969" }, { 'f', "#8c5a40" }, { 'g', "#6e5c6c" }, { 'h', "#777b8c" }, { 'i', "#9b9fae" }, { 'j', "#c2c6d0" }, { 'k', "#eceef2" } });

    internal static PixelCanvas SteelHelmet() => Sprites.Sprite(
    [
        "................",
        "..j....ji....i..",
        "..jj...jh...jh..",
        "..ji..ijhf..jh..",
        "..jiijhjhggfjg..",
        "..iiiiijhhgeif..",
        "...ihihighgbh...",
        "...hjhhfffegf...",
        "...hhiiiihgfe...",
        "...gdddddcaae...",
        "...hdddddcaae...",
        "...hddddccaae...",
        "...gjjjjjhgfb...",
        "....fhiihgfb....",
        ".....efhgeb.....",
        ".......fb.......",
    ], new Pal { { 'a', "#1c1a2a" }, { 'b', "#1a243c" }, { 'c', "#24233a" }, { 'd', "#2e2e48" }, { 'e', "#2c3f60" }, { 'f', "#48668c" }, { 'g', "#7192b6" }, { 'h', "#a0c0da" }, { 'i', "#d2e6f2" }, { 'j', "#ffffff" } });

    internal static PixelCanvas SteelBreastplate() => Sprites.Sprite(
    [
        ".....gccccg.....",
        "..jjh.gccg.hff..",
        ".jkkhj.gg.jhhfe.",
        "jkkjfkkjjhhehfeb",
        "jjjhekkjjhfehfeb",
        "hhhfejjjhhfefeeb",
        ".ffe.hhhffe.eeb.",
        ".....fjjhfe.....",
        ".....hhhffb.....",
        "....addiidaa....",
        "....kkjkjjhf....",
        "....kkjkjjhf....",
        "...kkjh.jjhfe...",
        "...hhff.hfeeb...",
        "................",
        "................",
    ], new Pal { { 'a', "#4a2a2c" }, { 'b', "#2c3f60" }, { 'c', "#2a4088" }, { 'd', "#8c5a40" }, { 'e', "#48668c" }, { 'f', "#7192b6" }, { 'g', "#82acf0" }, { 'h', "#a0c0da" }, { 'i', "#fff098" }, { 'j', "#d2e6f2" }, { 'k', "#ffffff" } });

    internal static PixelCanvas SteelLeggings() => Sprites.Sprite(
    [
        "...addddddddd...",
        "..hhhffffffffc..",
        "..hhhffccfffcc..",
        ".ijjjig..iiigge.",
        ".ijjjig..iiigge.",
        ".giiige..gggeeb.",
        "..ikkjg..gjjie..",
        "..jjjig..iiigb..",
        "..gggeb..eeebb..",
        ".ijkjig..gijige.",
        ".ijkjig..gijige.",
        "..ijkig..gijge..",
        "..gijge..egieb..",
        ".ijkkji..gijjig.",
        ".ijjjig..iiiige.",
        "..ggge....eeeb..",
    ], new Pal { { 'a', "#4a2a2c" }, { 'b', "#2c3f60" }, { 'c', "#2a4088" }, { 'd', "#8c5a40" }, { 'e', "#48668c" }, { 'f', "#5480d8" }, { 'g', "#7192b6" }, { 'h', "#82acf0" }, { 'i', "#a0c0da" }, { 'j', "#d2e6f2" }, { 'k', "#ffffff" } });
}
