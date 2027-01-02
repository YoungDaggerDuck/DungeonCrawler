// Ten useful things for iron and steel, as they lie in the bag, and what of them is seen in the hand and on a line (decision 0286). Written by tools/mockups/export_aids.py from aids.py. Never edited by hand.

#nullable enable

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    // One of them by its number, as they stand in Items.Aids.cs; null for what is none.
    static PixelCanvas? Aid(ushort item) => !Items.IsAid(item) ? null : (item - Items.Spyglass) switch
    {
        0 => Spyglass(),
        1 => Grapnel(),
        2 => OreHammer(),
        3 => RunnersBelt(),
        4 => KiteShield(),
        5 => NightBoots(),
        6 => DowsingRod(),
        7 => ChestBell(),
        8 => BigFlask(),
        9 => SilverBandage(),
        _ => null,
    };

    static PixelCanvas Spyglass() => Sprites.Sprite(
    [
        "..beb...........",
        ".bghgb..........",
        "bghffeb.........",
        "ehfffgeb........",
        "bgfffgea........",
        ".beggeaca.......",
        "..beeacdca......",
        "...bacdcca......",
        "....acccabeb....",
        ".....acaeggeb...",
        "......abghgeb...",
        ".......begeaca..",
        "........beacdca.",
        ".........bacccab",
        "...........acaee",
        "............abeb",
    ], new Pal { { 'a', "#4c2c34" }, { 'b', "#7a4c20" }, { 'c', "#8c5058" }, { 'd', "#b87c7c" }, { 'e', "#c88c34" }, { 'f', "#a4dcf4" }, { 'g', "#ffdc78" }, { 'h', "#ffffff" } });

    static PixelCanvas Grapnel() => Sprites.Sprite(
    [
        "e..e............",
        "be.eb...........",
        ".beeeeb.........",
        "..egeb.e........",
        "eeeegeeb........",
        ".beb.egea.......",
        "..b...aeea......",
        ".......adcf.....",
        "..........cf....",
        ".........cf.....",
        "........cf..cfc.",
        "........fc.cf.fc",
        ".........fcf...f",
        "..........c...cf",
        "...........c.cf.",
        "............cf..",
    ], new Pal { { 'a', "#3c3c50" }, { 'b', "#4c5468" }, { 'c', "#8c6c48" }, { 'd', "#6c7088" }, { 'e', "#94a0b8" }, { 'f', "#dcbc8c" }, { 'g', "#ffffff" } });

    static PixelCanvas OreHammer() => Sprites.Sprite(
    [
        "..beeeb.........",
        ".beggeeb........",
        "begeeeeeb..f....",
        "egeeeeeeeb...f..",
        "eeeeeeceeeb.....",
        "beeeeccceeeb....",
        ".beeeeceeeeb..f.",
        "..beeeeeeeb.....",
        "...beeeeebad....",
        "....bbbbb.add...",
        "...........add..",
        ".f..........add.",
        "....f........add",
        "..............ad",
        "...............a",
        "................",
    ], new Pal { { 'a', "#5c4038" }, { 'b', "#4c5468" }, { 'c', "#5c687c" }, { 'd', "#a07c5c" }, { 'e', "#909cb4" }, { 'f', "#e0a060" }, { 'g', "#e8eef8" } });

    static PixelCanvas RunnersBelt() => Sprites.Sprite(
    [
        "................",
        "................",
        "...addddddda....",
        ".adeddddddddda..",
        "adeda.....addda.",
        "dea.........add.",
        "dd...........dd.",
        "dda.........add.",
        "addda..f..addda.",
        ".adddcghgcddda..",
        "...adgbbbgda.f..",
        ".f...gbhbg..fhf.",
        "fhhf.cgggc.fhhhf",
        ".fhhhff.ffhhhf..",
        "...ffhf..fhf....",
        "................",
    ], new Pal { { 'a', "#5c2c24" }, { 'b', "#3c3450" }, { 'c', "#5c6888" }, { 'd', "#b0583c" }, { 'e', "#e89468" }, { 'f', "#a8b8d4" }, { 'g', "#c0cce0" }, { 'h', "#ffffff" } });

    static PixelCanvas KiteShield() => Sprites.Sprite(
    [
        "..cffffffffffc..",
        ".chhhhhhhhhhffc.",
        ".fhddddheeeebfc.",
        ".fhddddheeeebfc.",
        ".fhddddheeeebfc.",
        ".fhddddheeeebfc.",
        ".fhhhhhghhhhhfc.",
        ".fheeeehddddafc.",
        ".fheeeehddddafc.",
        "..fheeehdddafc..",
        "..fheeehdddafc..",
        "...fheehddafc...",
        "....fhehdafc....",
        ".....fhhafc.....",
        "......fhfc......",
        ".......cc.......",
    ], new Pal { { 'a', "#345090" }, { 'b', "#a03440" }, { 'c', "#4c5878" }, { 'd', "#4c74b8" }, { 'e', "#d85450" }, { 'f', "#8c9cc0" }, { 'g', "#ffdc78" }, { 'h', "#e4eefc" } });

    static PixelCanvas NightBoots() => Sprites.Sprite(
    [
        "................",
        "..cddc..........",
        "..dgdc...cddc...",
        "..dgdc...dgdc...",
        "..dddc...dgdc...",
        ".bdddab..dddc...",
        "bfbdddab.dddab..",
        ".bfddddabddddab.",
        "..cdddddadddddc.",
        ".cdggddddaggdddc",
        ".ddddddddddddddd",
        ".caaaccaaacaaacc",
        "..ehe..ehe.ehe..",
        "................",
        ".i....i....i....",
        "................",
    ], new Pal { { 'a', "#1f1f34" }, { 'b', "#2c2c4c" }, { 'c', "#2d2d4b" }, { 'd', "#40406c" }, { 'e', "#5c5868" }, { 'f', "#5c5c8c" }, { 'g', "#7474ac" }, { 'h', "#a8a4b4" }, { 'i', "#8cb4f4" } });

    static PixelCanvas DowsingRod() => Sprites.Sprite(
    [
        "e.............e.",
        "be...........eb.",
        ".be.........eb..",
        "..be.......eb...",
        "...be.....eb....",
        "....be...eb.....",
        ".....be.eb......",
        "......bgb.......",
        "......ege.......",
        "......beb.......",
        "......beb.......",
        ".....adhhc......",
        ".....dj.jh......",
        ".....ad.hc......",
        "......f.f.......",
        ".......i........",
    ], new Pal { { 'a', "#8c2c34" }, { 'b', "#5c4438" }, { 'c', "#6c748c" }, { 'd', "#dc5048" }, { 'e', "#a8845c" }, { 'f', "#7c8cdc" }, { 'g', "#d0b080" }, { 'h', "#b0b8cc" }, { 'i', "#c8d4ff" }, { 'j', "#ffe0d8" } });

    static PixelCanvas ChestBell() => Sprites.Sprite(
    [
        "......bcb.......",
        "......c.c.......",
        ".....bcccb......",
        "....bceeccb.....",
        "...bcefecccb....",
        "...cefeccccc....",
        "...cefeccccc....",
        "..bceeccccccb...",
        "..ccecaaaaccc...",
        "..ceccaffaccc...",
        ".bceccaaaacccb..",
        ".ccccccccccccc..",
        "bbbbbbbbbbbbbbbb",
        "......cec.......",
        "......bcb..d..d.",
        "...d.......d.d..",
    ], new Pal { { 'a', "#4c5474" }, { 'b', "#5c6484" }, { 'c', "#a4b0cc" }, { 'd', "#ffdc78" }, { 'e', "#dce4f4" }, { 'f', "#ffffff" } });

    static PixelCanvas BigFlask() => Sprites.Sprite(
    [
        "......cfc.......",
        "......fhc.......",
        ".....ccccc......",
        "......fhc..ad...",
        "....cffhffcda...",
        "...cfhfffffcd...",
        "..cfhfffffffcd..",
        "..fhffffffffcd..",
        ".cfhfbeeebfffc..",
        ".fhffegeeeffff..",
        ".fhffeeeeeffff..",
        ".cfhfbeeebfffc..",
        "..ffhfffffffc...",
        "..cfffffffffc...",
        "...cccffffcc....",
        "......cccc......",
    ], new Pal { { 'a', "#8c3434" }, { 'b', "#3c6c34" }, { 'c', "#4c5878" }, { 'd', "#cc645c" }, { 'e', "#84bc54" }, { 'f', "#94a4c4" }, { 'g', "#c8ec94" }, { 'h', "#eef4ff" } });

    static PixelCanvas SilverBandage() => Sprites.Sprite(
    [
        "................",
        "....cggggc......",
        "..cggfffgggc....",
        ".cgffbbbbffgc...",
        ".gffbggggbffg...",
        ".gfbgfbbfgbfg...",
        ".gfbgbaabgbfg...",
        ".gfbgfbbfgbfg...",
        ".gffbggggbffg...",
        ".cgffbbbbffggc..",
        "..cggfffgggffgc.",
        "....cggggcddffgc",
        ".............ffg",
        "..e..........dfg",
        ".ege..........dg",
        "..e.............",
    ], new Pal { { 'a', "#dc5060" }, { 'b', "#8c94b4" }, { 'c', "#a4acc4" }, { 'd', "#b4bcd4" }, { 'e', "#c8d4ff" }, { 'f', "#dce0f0" }, { 'g', "#ffffff" } });

    internal static PixelCanvas SpyglassOut() => Sprites.Sprite(
    [
        "...........aaab...",
        ".....aaab..abbbc..",
        "aaab.abbbccabbbcd.",
        "abbbcddddddabbbcde",
        "bbbccffffffbbbbcde",
        "bccc.bccccgbbbbcd.",
        ".....ccccg.bccccd.",
        "...........ccccg..",
    ], new Pal { { 'a', "#fff0b8" }, { 'b', "#f0c050" }, { 'c', "#c08a30" }, { 'd', "#8c5868" }, { 'e', "#a8e0f0" }, { 'f', "#6a3c4c" }, { 'g', "#7c5420" } });

    internal static PixelCanvas OreHammerOut() => Sprites.Sprite(
    [
        "............aabbb.",
        "...........aabbbbc",
        "...........abbbbcc",
        "deeeeeeeeeefbbbbcc",
        "dffffffffffgbbbbcc",
        "...........bbbbccc",
        "...........bbbcccd",
        "............bcccd.",
    ], new Pal { { 'a', "#e4ecf4" }, { 'b', "#9ca8bc" }, { 'c', "#5f6c84" }, { 'd', "#3c4658" }, { 'e', "#c89c68" }, { 'f', "#9c7040" }, { 'g', "#6c4a2c" } });

    internal static PixelCanvas DowsingRodOut() => Sprites.Sprite(
    [
        "aab..........",
        ".abbb........",
        "...aabb......",
        ".....aabbaabc",
        "......bbbbcde",
        ".....aabbaabf",
        "...aabb......",
        ".abbb........",
        "aab..........",
    ], new Pal { { 'a', "#c8a474" }, { 'b', "#94724a" }, { 'c', "#b8bccc" }, { 'd', "#f05a58" }, { 'e', "#f4f6fc" }, { 'f', "#6c86e0" } });

    internal static PixelCanvas GrapnelHead() => Sprites.Sprite(
    [
        "...aab...",
        ".aab.....",
        "ab.......",
        "bbaaacdde",
        "bbbbbcdde",
        "bc.......",
        ".bbc.....",
        "...bbc...",
    ], new Pal { { 'a', "#e8eef6" }, { 'b', "#a0acc0" }, { 'c', "#68748c" }, { 'd', "#d8c49c" }, { 'e', "#a8905c" } });
}
