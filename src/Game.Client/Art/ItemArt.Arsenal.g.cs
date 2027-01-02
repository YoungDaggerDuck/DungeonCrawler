// Arms for every way of fighting, as they lie in the bag, and what of them is seen in the air and in the hand (decision 0285). Written by tools/mockups/export_arsenal.py from arsenal.py. Never edited by hand.

#nullable enable

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    // One of them by its number, as they stand in Items.Arsenal.cs; null for what is none.
    static PixelCanvas? Arsenal(ushort item) => !Items.IsArsenal(item) ? null : (item - Items.FireflyTwig) switch
    {
        0 => FireflyTwig(),
        1 => SharpStone(),
        2 => WalkingStick(),
        3 => SparkStones(),
        4 => BubbleWand(),
        5 => ShortBow(),
        6 => SlingStaff(),
        7 => BoneBow(),
        8 => Gong(),
        9 => IronStar(),
        10 => Bola(),
        11 => GlassKnife(),
        12 => LodestoneDisc(),
        13 => IronCrossbow(),
        14 => Blunderbuss(),
        15 => DustDevil(),
        16 => ThunderGlass(),
        17 => ThunderStone(),
        18 => SteelArrow(),
        19 => SteelGlaives(),
        20 => SteelJavelin(),
        21 => SteelRepeater(),
        22 => LongGun(),
        23 => OpalStaff(),
        24 => FireArrow(),
        25 => FeatherArrow(),
        26 => FrostBullet(),
        27 => FireBullet(),
        28 => CoralShot(),
        29 => SporeShot(),
        _ => null,
    };

    static PixelCanvas FireflyTwig() => Sprites.Sprite(
    [
        "..f.............",
        ".fgf..b.........",
        "..f..beb...f....",
        "......ab..fgf...",
        "...a..ac...f....",
        "...ca.ac..b.....",
        "....acca.beb....",
        "f....accaab.....",
        "gf....acca......",
        "f......acca.....",
        "........acca....",
        ".........acda...",
        "..........acda..",
        "...........acda.",
        "............acca",
        ".............aaa",
    ], new Pal { { 'a', "#5c3c2c" }, { 'b', "#3c7c34" }, { 'c', "#98704c" }, { 'd', "#c49c70" }, { 'e', "#84c458" }, { 'f', "#dcf470" }, { 'g', "#ffffd8" } });

    static PixelCanvas SharpStone() => Sprites.Sprite(
    [
        "................",
        "...cec..........",
        "..ceddc.........",
        "..edddba........",
        ".cdddbba........",
        ".eddbba..cec....",
        "..bbba..ceddc...",
        "...aa..cedddba..",
        ".......edddbba..",
        "..ce...cddbba...",
        ".cedc...bbbaa...",
        ".eddba...aa.....",
        "cddbba..........",
        "eddba...........",
        ".bbaa...........",
        "................",
    ], new Pal { { 'a', "#4c4c60" }, { 'b', "#7c7c94" }, { 'c', "#8c8ca0" }, { 'd', "#b4b4c8" }, { 'e', "#e8e8f4" } });

    internal static PixelCanvas WalkingStick() => Sprites.Sprite(
    [
        "..abba..........",
        ".abdbba.........",
        ".bda.aba........",
        ".bba..bba.......",
        ".aa..abba.......",
        "....abdba.......",
        "....abbba.......",
        ".....abdba......",
        "......abdba.....",
        ".......abdba....",
        "........abdba...",
        ".........abbba..",
        "..........abdba.",
        "...........abbba",
        "............acca",
        ".............cca",
    ], new Pal { { 'a', "#5c3c2c" }, { 'b', "#a07850" }, { 'c', "#a8a4b4" }, { 'd', "#d0a878" } });

    static PixelCanvas SparkStones() => Sprites.Sprite(
    [
        "................",
        "......e...g.....",
        "...g...ef.......",
        ".....e.fee..e...",
        "...bcb.efe.e....",
        "..bfccbefebcb...",
        "..cfcccbebfccb..",
        "..cccccbbcfcccb.",
        "..bcccaaccccccb.",
        "...bcaa.bccccaa.",
        "....aa...bccaa..",
        "..d.......aa....",
        "......d......d..",
        "....d.....d.....",
        "................",
        "................",
    ], new Pal { { 'a', "#3c3848" }, { 'b', "#5c5668" }, { 'c', "#948ca0" }, { 'd', "#e88c3c" }, { 'e', "#ffdc68" }, { 'f', "#e0dce8" }, { 'g', "#fff6c0" } });

    static PixelCanvas BubbleWand() => Sprites.Sprite(
    [
        "....dffd........",
        "...dh..fd..dd...",
        "...f....f.dhfd..",
        "...f....f.fddf..",
        "...df..fd..dd...",
        ".dd.dffd........",
        "dhfd..dd........",
        "fddf.beeb.......",
        ".dd.befgeb......",
        "....efgffea.....",
        "....beffebca....",
        ".....beebacca...",
        "..........acca..",
        "...........acca.",
        "............acca",
        ".............aaa",
    ], new Pal { { 'a', "#5c3c2c" }, { 'b', "#8c4428" }, { 'c', "#a87850" }, { 'd', "#4ca4cc" }, { 'e', "#e0845c" }, { 'f', "#a4e4f8" }, { 'g', "#e8fbff" }, { 'h', "#ffffff" } });

    static PixelCanvas ShortBow() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        ".....cbaaace....",
        "....ddba..e.....",
        "...cdda..e......",
        "...bba..e.......",
        "...aa..e........",
        "...a..e.........",
        "...a.e..........",
        "...ce...........",
        "...e............",
        "................",
        "................",
        "................",
        "................",
    ], new Pal { { 'a', "#6c3428" }, { 'b', "#b06440" }, { 'c', "#e0a06c" }, { 'd', "#f8cc98" }, { 'e', "#e8dcc4" } });

    internal static PixelCanvas SlingStaff() => Sprites.Sprite(
    [
        "..aca...........",
        ".adfa...........",
        ".cfifa..........",
        ".adfahh.........",
        "..aa..hh........",
        "....be..h.......",
        "....bee..h......",
        ".....bee..h.....",
        "......beeb.h....",
        ".......bgeb.....",
        "........beeb....",
        ".........bgeb...",
        "..........beeb..",
        "...........bgeb.",
        "............beeb",
        ".............bbb",
    ], new Pal { { 'a', "#5c3c34" }, { 'b', "#5c4030" }, { 'c', "#9c6c54" }, { 'd', "#7c7890" }, { 'e', "#a07c54" }, { 'f', "#b0acc0" }, { 'g', "#ccac80" }, { 'h', "#d8c49c" }, { 'i', "#f0eef4" } });

    static PixelCanvas BoneBow() => Sprites.Sprite(
    [
        "................",
        "..........cde...",
        ".e....caaaccdb..",
        "..b.caaaaaaa.e..",
        "...cccaaa...e...",
        "..cccbaa...e....",
        "..acbaa...e.....",
        ".caaaa...e......",
        ".aaaa...e.......",
        ".aaa...e........",
        ".aa...e.........",
        "cca..e..........",
        "dca.e...........",
        "ed.e............",
        ".be.............",
        "................",
    ], new Pal { { 'a', "#8c7c6c" }, { 'b', "#a89478" }, { 'c', "#c4b498" }, { 'd', "#ecdcbc" }, { 'e', "#fff8e4" } });

    static PixelCanvas Gong() => Sprites.Sprite(
    [
        "..acccccccccca..",
        "..caaaaaaaaaac..",
        "..c...f..f...c..",
        "..c..beeeeb..c..",
        "..c.beggeeeb.c..",
        "..cbeghgeeeebc..",
        "..ceeggeeeeeec..",
        "..ceeeeddeeeec..",
        "..ceeeeddeeeec..",
        "..cbeeeeeeeebc..",
        "..c.beeeeeeb.c..",
        "..c..beeeeb..c..",
        "..c..........c..",
        ".aca........aca.",
        ".aaa........aaa.",
        "................",
    ], new Pal { { 'a', "#5c2c2c" }, { 'b', "#7a4c20" }, { 'c', "#a85448" }, { 'd', "#a86c28" }, { 'e', "#dc9c40" }, { 'f', "#c8b48c" }, { 'g', "#ffe08c" }, { 'h', "#fffbe0" } });

    static PixelCanvas IronStar() => Sprites.Sprite(
    [
        "....d...........",
        "...dc...........",
        ".d.dcb.dd.......",
        ".ddcacdcb.......",
        "..caaacb........",
        "ddcaaaccbb......",
        ".bccacb.........",
        "...cbcb...d.....",
        "...cb.b..dc.....",
        "...b..d..dcb.dd.",
        "......dddcacdcb.",
        ".......ccaaacb..",
        ".....ddcaaaaccbb",
        "......bbccacb...",
        "........cc.cb...",
        "........cb..b...",
    ], new Pal { { 'a', "#3c4254" }, { 'b', "#64708c" }, { 'c', "#a8b0c4" }, { 'd', "#e8eef8" } });

    static PixelCanvas Bola() => Sprites.Sprite(
    [
        ".aba............",
        "abdba...........",
        "bdbbbcc.........",
        "abbba..cc.......",
        ".aba.....c......",
        "..........c..aba",
        "..........ccabdb",
        ".........ccc.bbb",
        "........cc...aba",
        ".......cc.......",
        "......cc........",
        ".....cc.........",
        ".abacc..........",
        "abdba...........",
        "bdbbb...........",
        ".aba............",
    ], new Pal { { 'a', "#3c4254" }, { 'b', "#747e98" }, { 'c', "#dcc49c" }, { 'd', "#c0c8dc" } });

    static PixelCanvas GlassKnife() => Sprites.Sprite(
    [
        "e.....e.....e...",
        "de....de....de..",
        ".dec...dec...dec",
        ".cdec..cdec..cde",
        "..cdda..cdda..cd",
        "...caba..caba..c",
        "....abba..abba..",
        ".....aa....aa...",
        "...e.....e......",
        "...de....de.....",
        "....dec...dec...",
        "....cdec..cdec..",
        ".....cdda..cdda.",
        "......caba..caba",
        ".......abba..abb",
        "........aa....aa",
    ], new Pal { { 'a', "#4c3c54" }, { 'b', "#8c7494" }, { 'c', "#5ca0b8" }, { 'd', "#b4e8f0" }, { 'e', "#ffffff" } });

    static PixelCanvas LodestoneDisc() => Sprites.Sprite(
    [
        "....aaaaaa......",
        "..aaccccccaa....",
        ".acfbddddbcca...",
        ".afbddbbddbca...",
        "acfddbccbddcca..",
        "afcddccccddcca..",
        "accddccccddcca..",
        "accddccccddcca..",
        "acchhcccchhcca.e",
        ".achhcccchhca...",
        ".acccccccccca.ge",
        "..aaccccccaa....",
        "....aaaaaa..e...",
        ".........ge..ge.",
        "............e...",
        "................",
    ], new Pal { { 'a', "#2c3048" }, { 'b', "#a02c3c" }, { 'c', "#565e84" }, { 'd', "#ec5c60" }, { 'e', "#c08c34" }, { 'f', "#98a4cc" }, { 'g', "#ffdc78" }, { 'h', "#f4f8ff" } });

    static PixelCanvas IronCrossbow() => Sprites.Sprite(
    [
        "je..............",
        "ej.....iiiiiih..",
        "..e..iiigggggh..",
        "...eiiggc...h...",
        "...iegc.....h...",
        "..iifef....h....",
        "..igcfef...h....",
        ".iic..fef.h.....",
        ".igc...fefd.....",
        ".ic.....faf.....",
        ".ic....hdfbf....",
        ".ic..hh...fbf...",
        ".ichh......fbf..",
        ".hh.........fbf.",
        ".............fbf",
        "..............fb",
    ], new Pal { { 'a', "#5c3c2c" }, { 'b', "#7c4c34" }, { 'c', "#5c6880" }, { 'd', "#dc4058" }, { 'e', "#a87850" }, { 'f', "#ac7c50" }, { 'g', "#909cb4" }, { 'h', "#d8ccb8" }, { 'i', "#dce4f0" }, { 'j', "#e8eef8" } });

    internal static PixelCanvas Blunderbuss() => Sprites.Sprite(
    [
        "..bffb..........",
        ".bfjjfb...h.....",
        "bfjaaffb........",
        "fjaaaaffb..h....",
        "fjaaaafffb......",
        "bfaaaaffffb.....",
        ".bfaaffjfffb....",
        "..bfffffjfffb...",
        "...bbffffjffbc..",
        "h....bbfffifcec.",
        ".......bbffceeec",
        "..h.....bibegeec",
        ".........bdceeec",
        "..........dceeec",
        "............ceec",
        ".............cc.",
    ], new Pal { { 'a', "#221e2c" }, { 'b', "#3c3c50" }, { 'c', "#5c3428" }, { 'd', "#7a4c20" }, { 'e', "#a06844" }, { 'f', "#707890" }, { 'g', "#cc9868" }, { 'h', "#a8a4b4" }, { 'i', "#dca440" }, { 'j', "#b8c0d4" } });

    static PixelCanvas DustDevil() => Sprites.Sprite(
    [
        ".bccccccccb.....",
        "..bceecccb..b...",
        "...bccccb.......",
        ".b..bcecb.......",
        ".....bcb...b....",
        "....acbda.......",
        "....addda.......",
        "...aedcbda......",
        "..aedbccdda.....",
        "..addcecbda.....",
        "..adbccccda.....",
        "..adcceccda.....",
        "..adbcccbda.....",
        "...addddda......",
        "....aaaaa.......",
        "................",
    ], new Pal { { 'a', "#5c8ca4" }, { 'b', "#b88850" }, { 'c', "#e8c488" }, { 'd', "#b4dcec" }, { 'e', "#ffffff" } });

    static PixelCanvas ThunderGlass() => Sprites.Sprite(
    [
        "......b.........",
        ".....bfb........",
        ".....fdb...b....",
        "..b..fdb..bfb...",
        ".bfb.fddb.fdb...",
        ".fdb.bfdbbfdb...",
        ".bddbbfddfdb....",
        "..bddffddddb....",
        "...bddfdfdb.....",
        "....bfddfb......",
        ".....bdddb......",
        ".....bfddb......",
        "....acfddca.....",
        "..accccccccca...",
        ".accecccecccca..",
        "..aaaaaaaaaa....",
    ], new Pal { { 'a', "#a87c4c" }, { 'b', "#8c84c4" }, { 'c', "#e0bc80" }, { 'd', "#d4ccff" }, { 'e', "#fce4ac" }, { 'f', "#ffffff" } });

    static PixelCanvas ThunderStone() => Sprites.Sprite(
    [
        "...d............",
        "..de....aba.....",
        ".abda..abcbba...",
        "abceba.bcbbdba..",
        "bcbdbb.bbbdeba..",
        "bbdeba.abdebad..",
        "abbda...aada.ed.",
        ".aaaed....d...d.",
        "....de..........",
        "...aabdaa.......",
        "..abccedba..d...",
        ".abccbdebba.ed..",
        ".bcbbdebbbbde...",
        ".abbbbdbbba.d...",
        "..aabbedaa......",
        "....aada........",
    ], new Pal { { 'a', "#34304c" }, { 'b', "#5c587c" }, { 'c', "#9894bc" }, { 'd', "#ffdc5c" }, { 'e', "#ffffff" } });

    static PixelCanvas SteelArrow() => Sprites.Sprite(
    [
        "..........ff",
        ".........ffe",
        "........feee",
        ".......feeeb",
        ".......dceb.",
        "......dca...",
        ".....dca....",
        "..efdca.....",
        ".efdcac.....",
        "efdcaca.....",
        "fdcaca......",
        ".caca.......",
    ], new Pal { { 'a', "#5c3c34" }, { 'b', "#5c6c94" }, { 'c', "#a07458" }, { 'd', "#d4a884" }, { 'e', "#a4b4d4" }, { 'f', "#f0f8ff" } });

    static PixelCanvas SteelGlaives() => Sprites.Sprite(
    [
        "....eggge.......",
        "...eggbbfb......",
        "..eggb...f......",
        "..ggb...........",
        "..ggbaca........",
        "..eggcdceggge...",
        "...eggaggbbfge..",
        "....beggb...bge.",
        ".......b.....gg.",
        "..eg.....aca.gg.",
        "..gg.....cdcggb.",
        "..ege...bacggb..",
        "...eggggggggb...",
        ".....bbbbbbb....",
        "................",
        "................",
    ], new Pal { { 'a', "#3c3450" }, { 'b', "#5c6c94" }, { 'c', "#8c7cac" }, { 'd', "#f06058" }, { 'e', "#7c8cb0" }, { 'f', "#a4b4d0" }, { 'g', "#dce8f8" } });

    static PixelCanvas SteelJavelin() => Sprites.Sprite(
    [
        "g...............",
        "gg......g.......",
        ".gfc....gg......",
        ".fffc....gfc....",
        "..ccbe...fffc...",
        "....bee...ccbe..",
        "g....bee....bee.",
        "gg....bee....bee",
        ".gfc...bee....be",
        ".fffc...bea....b",
        "..ccbe...ada....",
        "....bee...aee...",
        ".....bee...bee..",
        "......bee...bee.",
        ".......bea...be.",
        "........ada.....",
    ], new Pal { { 'a', "#8c2c34" }, { 'b', "#5c4438" }, { 'c', "#5c6c94" }, { 'd', "#dc5c50" }, { 'e', "#a8845c" }, { 'f', "#a4b4d4" }, { 'g', "#f4f8ff" } });

    static PixelCanvas SteelRepeater() => Sprites.Sprite(
    [
        "kg..............",
        "gk..k..jjjjjji..",
        "..g..gjjfffffi..",
        "...gjjgfd...i...",
        ".k.jgfd.....i...",
        "..gjege....i....",
        "..jgdege...i....",
        ".jjd..ege.i.....",
        ".jfd...egec.....",
        ".jd.....ebe.....",
        ".jd....iceae....",
        ".jd..ii...ehe...",
        ".jdii......eae..",
        ".ii.........eae.",
        ".............eae",
        "..............ea",
    ], new Pal { { 'a', "#4c5080" }, { 'b', "#5c6c94" }, { 'c', "#dc4058" }, { 'd', "#5c74a4" }, { 'e', "#7c84bc" }, { 'f', "#94b0d8" }, { 'g', "#b4c8e8" }, { 'h', "#ffdc78" }, { 'i', "#e8e4f4" }, { 'j', "#e4f0ff" }, { 'k', "#ffffff" } });

    internal static PixelCanvas LongGun() => Sprites.Sprite(
    [
        "ea..............",
        "ahea............",
        ".aehea.cgc......",
        "..aeheagjgc.....",
        "...aeheagjgc....",
        "....aeheagggc...",
        ".....aeheacggc..",
        "......aeheacgc..",
        ".......aeheab...",
        "........aehedb..",
        ".........aeedfb.",
        "..........aidddb",
        "..........cadfdb",
        "............bddb",
        ".............bdb",
        "..............bb",
    ], new Pal { { 'a', "#2c3450" }, { 'b', "#4c2c28" }, { 'c', "#7a4c20" }, { 'd', "#945c40" }, { 'e', "#5c70a0" }, { 'f', "#c48c64" }, { 'g', "#dc9c40" }, { 'h', "#b4c8ec" }, { 'i', "#ffdc78" }, { 'j', "#ffffff" } });

    internal static PixelCanvas OpalStaff() => Sprites.Sprite(
    [
        "...dggd.........",
        "..dgnkgd........",
        ".dgnkkjgd.......",
        ".gnkjjmig.......",
        ".gkjmmifg.......",
        ".dgjmifgd.......",
        "..dgifgdbh......",
        "...dggdbhlb.....",
        "......bhhaca....",
        ".......baceca...",
        "........aceeca..",
        ".........acecca.",
        "..........aceeca",
        "...........acecc",
        "............accc",
        ".............aaa",
    ], new Pal { { 'a', "#2c2c44" }, { 'b', "#7a4c20" }, { 'c', "#585c88" }, { 'd', "#6c5488" }, { 'e', "#7c84b4" }, { 'f', "#ff8ca8" }, { 'g', "#c0a8e0" }, { 'h', "#ecb44c" }, { 'i', "#ffb87c" }, { 'j', "#a0f0a8" }, { 'k', "#8cf0e8" }, { 'l', "#ffe08c" }, { 'm', "#fff09c" }, { 'n', "#ffffff" } });

    static PixelCanvas FireArrow() => Sprites.Sprite(
    [
        ".......a.b..",
        "......a..bb.",
        ".......a.bcb",
        "........bcdb",
        ".......ebccb",
        "......efgbb.",
        ".....efg....",
        "..hiefg.....",
        ".hiefgj.....",
        "hiefgjk.....",
        "iefgjk......",
        ".fgjk.......",
    ], new Pal { { 'a', "#f07a28" }, { 'b', "#d8481c" }, { 'c', "#ffb03c" }, { 'd', "#fff2b0" }, { 'e', "#a07c68" }, { 'f', "#74544a" }, { 'g', "#50383a" }, { 'h', "#c4b4b0" }, { 'i', "#94848a" }, { 'j', "#786a74" }, { 'k', "#584c58" } });

    static PixelCanvas FeatherArrow() => Sprites.Sprite(
    [
        "..........ab",
        ".........aac",
        "........accc",
        ".......accd.",
        "......efcd..",
        "..hh.efg....",
        ".hiiefg.....",
        "hiiefgk.....",
        "iijfgkkl....",
        ".jfgkkll....",
        "..gjkll.....",
        "....jj......",
    ], new Pal { { 'a', "#f4ecdc" }, { 'b', "#ffffff" }, { 'c', "#ccc0a8" }, { 'd', "#8c8070" }, { 'e', "#ccd474" }, { 'f', "#98a848" }, { 'g', "#64743c" }, { 'h', "#ff8a70" }, { 'i', "#f05a48" }, { 'j', "#b83c3c" }, { 'k', "#3c84e0" }, { 'l', "#2a58a8" } });

    static PixelCanvas FrostBullet() => Sprites.Sprite(
    [
        "................",
        ".....abb........",
        ".d..acdcb.......",
        "....bdccb..d....",
        "....bccba.......",
        "....abbaa.......",
        ".....aaa..abb...",
        ".........acdcb..",
        "..abb....bdccb..",
        ".acdcb...bccba..",
        ".bdccb...abbaa..",
        ".bccba....aaa...",
        ".abbaa..d.......",
        "..aaa...........",
        "................",
        "................",
    ], new Pal { { 'a', "#4c84c4" }, { 'b', "#8cc4f0" }, { 'c', "#c8ecff" }, { 'd', "#ffffff" } });

    static PixelCanvas FireBullet() => Sprites.Sprite(
    [
        "................",
        ".....abb........",
        ".c..adedb.......",
        "....beddb..c....",
        "....bddba.......",
        "....abbaa.......",
        ".....aaa..abb...",
        ".........adedb..",
        "..abb....beddb..",
        ".adedb...bddba..",
        ".beddb...abbaa..",
        ".bddba....aaa...",
        ".abbaa..c.......",
        "..aaa...........",
        "................",
        "................",
    ], new Pal { { 'a', "#d8481c" }, { 'b', "#fb9438" }, { 'c', "#ffc454" }, { 'd', "#ffd468" }, { 'e', "#fff8d0" } });

    static PixelCanvas CoralShot() => Sprites.Sprite(
    [
        "................",
        "...abba.........",
        "..abcbba....aa..",
        "..bcbbbb...abca.",
        "..bbbbba...bbba.",
        "..abbba.....aa..",
        "...aaa..aa......",
        ".......abca.....",
        ".aa....bbba..a..",
        "abca....aa..aba.",
        "bbba........aba.",
        ".aa..abbba...a..",
        "....abcbbba.....",
        "....bcbbbbb.....",
        "....bbbbbba.....",
        ".....abbba......",
    ], new Pal { { 'a', "#8c3c5c" }, { 'b', "#e88ca0" }, { 'c', "#ffe8e8" } });

    static PixelCanvas SporeShot() => Sprites.Sprite(
    [
        "................",
        ".....abb........",
        ".c..adedb.......",
        "....beddb..c....",
        "....bddba.......",
        "....abbaa.......",
        ".....aaa..abb...",
        ".........adedb..",
        "..abb....beddb..",
        ".adedb...bddba..",
        ".beddb...abbaa..",
        ".bddba....aaa...",
        ".abbaa..c.......",
        "..aaa...........",
        "................",
        "................",
    ], new Pal { { 'a', "#9454b4" }, { 'b', "#cc94e8" }, { 'c', "#8cf4dc" }, { 'd', "#f0d0ff" }, { 'e', "#ffffff" } });

    internal static PixelCanvas FireflyTwigOut() => Sprites.Sprite(
    [
        "................",
        "......b.........",
        "....a.bb........",
        "....ca..........",
        "...ac.bcb.......",
        "....cacac.......",
        ".....cac........",
        "......cdc.......",
        ".......cdc......",
        "........cec.....",
        ".........cdc....",
        "..........cec...",
        "...........cdc..",
        "............cdcf",
        ".............cff",
        "..............f.",
    ], new Pal { { 'a', "#5c3c28" }, { 'b', "#4f9c3c" }, { 'c', "#8c6444" }, { 'd', "#b08460" }, { 'e', "#d0a878" }, { 'f', "#4c3020" } });

    internal static PixelCanvas SparkStonesOut() => Sprites.Sprite(
    [
        ".abbb..ee...",
        "abbbcceeffg.",
        "bbbcddefffgg",
        ".bcddh.fggh.",
        "..ddh...hh..",
    ], new Pal { { 'a', "#ece8f2" }, { 'b', "#b4aec2" }, { 'c', "#8e889e" }, { 'd', "#68627a" }, { 'e', "#ded8e6" }, { 'f', "#9c96ae" }, { 'g', "#706a84" }, { 'h', "#524c62" } });

    internal static PixelCanvas BubbleWandOut() => Sprites.Sprite(
    [
        "......aaa.......",
        "....aabbba......",
        "....ab..ba......",
        "....ab...a......",
        "....aab.ba......",
        ".....aaaaa......",
        "......ccdd......",
        ".....cdbbdc.....",
        ".....ddbbbd.....",
        ".....cdbbdc.....",
        "......cddcef....",
        "..........efe...",
        "...........efe..",
        "............efe.",
        ".............efg",
        "..............gg",
    ], new Pal { { 'a', "#4aa4cc" }, { 'b', "#a4ecff" }, { 'c', "#b45434" }, { 'd', "#f08c64" }, { 'e', "#7c5432" }, { 'f', "#b48458" }, { 'g', "#4c3020" } });

    internal static PixelCanvas GongOut() => Sprites.Sprite(
    [
        "......aabb....",
        "....aabbbbcc..",
        "ee..abffbbbc..",
        ".eeabffbbbbcd.",
        "..eebfbbccbbd.",
        "...abbbccccbcd",
        "..eebbbccccbcd",
        ".eeabbbbccbbcd",
        "ee..abbbbbbcd.",
        "....acbbbbccd.",
        ".....ccccccd..",
        ".......ddd....",
    ], new Pal { { 'a', "#f8d068" }, { 'b', "#e0a040" }, { 'c', "#b07828" }, { 'd', "#7c5020" }, { 'e', "#9c3c34" }, { 'f', "#fff4c0" } });

    internal static PixelCanvas IronCrossbowOut() => Sprites.Sprite(
    [
        "..............ab.......",
        ".............abb.......",
        "............s.bb.......",
        "..........ss..bbc......",
        "........ss.....bb......",
        "......ss.......bbc.....",
        "eeeeefggggggggghhhhhh..",
        "ddddefffffffffghhhhhhii",
        "dd....ss.......bbc.....",
        "........ss.....bb......",
        "..........ss..bbc......",
        "............s.bb.......",
        ".............bbc.......",
        "..............bc.......",
    ], new Pal { { 'a', "#f4f8fc" }, { 'b', "#a8b8cc" }, { 'c', "#64748c" }, { 'd', "#5c3820" }, { 'e', "#84542c" }, { 'f', "#a8703c" }, { 'g', "#c89150" }, { 'h', "#8c98ac" }, { 'i', "#dce4ee" }, { 's', "#e4dccc" } });

    internal static PixelCanvas SteelRepeaterOut() => Sprites.Sprite(
    [
        "..............ab.......",
        ".............abb.......",
        "............s.bb.......",
        "..........ss..bbc......",
        "........ss.....bb......",
        "......ss..kk...bbc.....",
        "eeeeefgggkjjgggghhhhh..",
        "ddddeffffkjjfffghhhhhii",
        "dd....ss..kk...bbc.....",
        "........ss.....bb......",
        "..........ss..bbc......",
        "............s.bb.......",
        ".............bbc.......",
        "..............bc.......",
    ], new Pal { { 'a', "#ffffff" }, { 'b', "#b4ccf0" }, { 'c', "#5c74ac" }, { 'd', "#2c3060" }, { 'e', "#444c8c" }, { 'f', "#5c68ac" }, { 'g', "#848ccc" }, { 'h', "#9cb0d4" }, { 'i', "#f0f6ff" }, { 'j', "#c8f4e4" }, { 'k', "#6c5c9c" }, { 's', "#e8ecf8" } });

    internal static PixelCanvas DustDevilOut() => Sprites.Sprite(
    [
        "...aaaa...",
        "..abbbba..",
        ".abccdbee.",
        ".abcdcbffg",
        ".abccdbee.",
        "..abbbba..",
        "...aaaa...",
    ], new Pal { { 'a', "#4c94b0" }, { 'b', "#b4e4f4" }, { 'c', "#e0b46c" }, { 'd', "#fff0c8" }, { 'e', "#7cb8cc" }, { 'f', "#e8c47c" }, { 'g', "#fff8dc" } });

    internal static PixelCanvas SharpStoneOne() => Sprites.Sprite(
    [
        ".ab..",
        "abbc.",
        "abbcd",
        ".bccd",
        "..dd.",
    ], new Pal { { 'a', "#e8e8f4" }, { 'b', "#b0b0c8" }, { 'c', "#7c7c98" }, { 'd', "#50506c" } });

    internal static PixelCanvas SlungStoneOne() => Sprites.Sprite(
    [
        "..aab..",
        ".aabbc.",
        "aabbbcc",
        "abbbccd",
        "bbbccdd",
        ".bccdd.",
        "..ddd..",
    ], new Pal { { 'a', "#e0dce0" }, { 'b', "#b0acb8" }, { 'c', "#84808c" }, { 'd', "#5c5866" } });

    internal static PixelCanvas IronStarOne() => Sprites.Sprite(
    [
        "...a...",
        ".a.b.c.",
        "..abc..",
        "abbdbcc",
        "..bcc..",
        ".c.c.d.",
        "...d...",
    ], new Pal { { 'a', "#f4f8fc" }, { 'b', "#b0bcd0" }, { 'c', "#6c7c98" }, { 'd', "#3c4860" } });

    internal static PixelCanvas BolaBall() => Sprites.Sprite(
    [
        ".ab.",
        "abbc",
        "bbcd",
        ".cd.",
    ], new Pal { { 'a', "#dce4f0" }, { 'b', "#8c9cb8" }, { 'c', "#64748c" }, { 'd', "#444c64" } });

    internal static PixelCanvas GlassKnifeOne() => Sprites.Sprite(
    [
        "..aab.....",
        "cdaaaabbbe",
        "ccbbbbbbe.",
        "..fff.....",
    ], new Pal { { 'a', "#ffffff" }, { 'b', "#b8ecf4" }, { 'c', "#5c4464" }, { 'd', "#7c6088" }, { 'e', "#68b4cc" }, { 'f', "#68b4cc" } });

    internal static PixelCanvas LodestoneDiscOne() => Sprites.Sprite(
    [
        "...aaaaa...",
        "..abbbbba..",
        ".abccccdba.",
        "abcddddcdba",
        "abcdbbbcdba",
        "abcdbbbcdba",
        "abcdbbbcdba",
        "abeebbbeeba",
        ".abbbbbbba.",
        "..abbbbba..",
        "...aaaaa...",
    ], new Pal { { 'a', "#2c3050" }, { 'b', "#58608c" }, { 'c', "#e85058" }, { 'd', "#c03048" }, { 'e', "#ffffff" } });

    internal static PixelCanvas IronBoltOne() => Sprites.Sprite(
    [
        "aa...........",
        ".abcccccddeeg",
        "aa...........",
    ], new Pal { { 'a', "#c8ccd8" }, { 'b', "#6c4c34" }, { 'c', "#94683c" }, { 'd', "#84909c" }, { 'e', "#b8c4d4" }, { 'g', "#f4f8fc" } });

    internal static PixelCanvas RepeaterBoltOne() => Sprites.Sprite(
    [
        "aa.........",
        ".abcccddeeg",
        "aa.........",
    ], new Pal { { 'a', "#9cb0e0" }, { 'b', "#3c4474" }, { 'c', "#5c68ac" }, { 'd', "#8ca4d0" }, { 'e', "#c0d4f0" }, { 'g', "#ffffff" } });

    internal static PixelCanvas SteelJavelinOne() => Sprites.Sprite(
    [
        "..............ee....",
        "aabbbbbcbbbbbbdefff.",
        ".aaaaaaccaaaaaadeefg",
        "..............dd....",
    ], new Pal { { 'a', "#7c6244" }, { 'b', "#b09468" }, { 'c', "#e04848" }, { 'd', "#5c749c" }, { 'e', "#b4ccf0" }, { 'f', "#e0ecfc" }, { 'g', "#ffffff" } });

    internal static PixelCanvas SteelGlaiveOne() => Sprites.Sprite(
    [
        "....aab......",
        "..aabbbcc....",
        ".aab....cc...",
        ".ab......d...",
        ".abb.........",
        "..abbee......",
        "....bbefbb...",
        "......eebbd..",
        ".........bbd.",
        "...c......bd.",
        "...cc....bbd.",
        "....ccbbbbd..",
        "......ddd....",
    ], new Pal { { 'a', "#f8fcff" }, { 'b', "#c0d0ec" }, { 'c', "#90a4cc" }, { 'd', "#607098" }, { 'e', "#8c3c5c" }, { 'f', "#e8506c" } });

    internal static PixelCanvas ThunderStoneOne() => Sprites.Sprite(
    [
        ".abbc.",
        "abdbbc",
        "bbedcc",
        "bcceec",
        "ccdccf",
        ".ccff.",
    ], new Pal { { 'a', "#9c94bc" }, { 'b', "#6c648c" }, { 'c', "#4c4468" }, { 'd', "#ffe45c" }, { 'e', "#ffffff" }, { 'f', "#343048" } });

    internal static PixelCanvas FireArrowOut() => Sprites.Sprite(
    [
        "ff........hh.",
        ".wwwwwwwwhijj",
        "ff........hhi",
    ], new Pal { { 'f', "#b4a4a4" }, { 'w', "#7c5c4c" }, { 'h', "#d8481c" }, { 'i', "#f89030" }, { 'j', "#ffe088" } });

    internal static PixelCanvas FeatherArrowOut() => Sprites.Sprite(
    [
        "fgf......h..",
        ".fwwwwwwwwhh",
        "fgf......h..",
    ], new Pal { { 'f', "#f05a48" }, { 'g', "#2a6cc8" }, { 'w', "#b4bc5c" }, { 'h', "#f4ecdc" } });

    internal static PixelCanvas SteelArrowOut() => Sprites.Sprite(
    [
        "ff.......h..",
        ".wwwwwwwwwhh",
        "ff.......h..",
    ], new Pal { { 'f', "#e8eef8" }, { 'w', "#b07c54" }, { 'h', "#e8f2ff" } });
}
