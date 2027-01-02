// What only one kind of creature leaves, as it lies in the bag, and what of it is seen in the air and in the hand (decision 0284). Written by tools/mockups/export_rarefinds.py from rarefinds.py. Never edited by hand.

#nullable enable

using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static partial class ItemArt
{
    // One of them by its number, as they stand in Items.Rares.cs; null for what is none.
    static PixelCanvas? Rare(ushort item) => !Items.IsRare(item) ? null : (item - Items.SlimeSoles) switch
    {
        0 => SlimeSoles(),
        1 => MossBack(),
        2 => OrebacksTooth(),
        3 => RattleClub(),
        4 => OldWraps(),
        5 => GreyVeil(),
        6 => Nightcap(),
        7 => CrookedBow(),
        8 => BrutesMaul(),
        9 => WitchsBrew(),
        10 => RuntsSack(),
        11 => PowderPick(),
        12 => GoblinOar(),
        13 => RavenDarts(),
        14 => CaptainsFoil(),
        15 => FangDagger(),
        16 => GluedVase(),
        17 => BigJar(),
        18 => Icicles(),
        19 => IceHatchet(),
        20 => ShroudOfRime(),
        21 => EelSpear(),
        22 => MistCloak(),
        23 => WeaversNeedle(),
        24 => MantleOfEmbers(),
        25 => BoneCrossbow(),
        26 => BurialMask(),
        27 => StoneSkin(),
        28 => BoardingAxe(),
        29 => PetalKnives(),
        30 => AnchorAndChain(),
        31 => HaresScarf(),
        32 => GravediggersSpade(),
        _ => null,
    };

    static PixelCanvas SlimeSoles() => Sprites.Sprite(
    [
        "................",
        "..abba..........",
        "..abbba....abba.",
        "..abdba...abbba.",
        "..abbba...abdba.",
        "..abbbba..abbba.",
        ".abbdbbba.abbbba",
        "abbbbbbbbabbdbbb",
        "aaaaaaaaaabbbbbb",
        "ceeeeeeeecaaaaaa",
        "eefeeeeeeeceeeec",
        "ceeeeeeeecefeeee",
        ".ce.cee.ceeeeeec",
        "..c..c...ce.ce..",
        "..........c..c..",
        "................",
    ], new Pal { { 'a', "#5c3828" }, { 'b', "#9c6844" }, { 'c', "#4c9c3c" }, { 'd', "#c8946c" }, { 'e', "#90dc6c" }, { 'f', "#e8ffd0" } });

    static PixelCanvas MossBack() => Sprites.Sprite(
    [
        "................",
        "....aaaeeaa.....",
        "..aaeeggeeeaa...",
        ".aeeggeeeegeea..",
        ".eegeeeeeggeeea.",
        "aeeeeegeeeeeeea.",
        "eegeeeeeeegeeeea",
        "eeeeeeegeeeegeea",
        "abeeafeeabeeafea",
        ".bfbaffaffbaffb.",
        ".bffffffffffffb.",
        "..bfffdfffdffb..",
        "...bbffffffbb...",
        "..c...bbbb...c..",
        "..cc........cc..",
        "...cc......cc...",
    ], new Pal { { 'a', "#3c6c2c" }, { 'b', "#5c5464" }, { 'c', "#8c5c3c" }, { 'd', "#7c7684" }, { 'e', "#78b048" }, { 'f', "#a09aa4" }, { 'g', "#b4e07c" } });

    static PixelCanvas OrebacksTooth() => Sprites.Sprite(
    [
        "..cffc..........",
        ".cffffc.........",
        ".ffffffc........",
        ".fffefffc.......",
        ".cfffefffc......",
        "..cfffefffc.....",
        "..cafffffffc....",
        "...cdfffafffb...",
        "....bffadfffb...",
        ".....bffffffb...",
        "......bffdffb...",
        ".......bfffb....",
        "........bffb....",
        ".........bfb....",
        "..........bb....",
        "................",
    ], new Pal { { 'a', "#c0602c" }, { 'b', "#94745c" }, { 'c', "#c0a88c" }, { 'd', "#ffb054" }, { 'e', "#dcc8a8" }, { 'f', "#fff4dc" } });

    static PixelCanvas RattleClub() => Sprites.Sprite(
    [
        ".deed...........",
        "deeeedded.......",
        "eeceeeeeed......",
        "deeeeceeec......",
        ".deeeeeec..e....",
        ".deceeec..de....",
        "..eeeeeec.......",
        "...cceeeec..de..",
        ".....ceeeec.ed..",
        "..e...ceeeec....",
        ".de....ceeaba...",
        "........cababa..",
        "..........ababa.",
        "...........aaeed",
        "............eeee",
        "............deec",
    ], new Pal { { 'a', "#5c2c2c" }, { 'b', "#a85c4c" }, { 'c', "#a89478" }, { 'd', "#b8a88c" }, { 'e', "#fff8e4" } });

    static PixelCanvas OldWraps() => Sprites.Sprite(
    [
        "................",
        "....deeeeed.....",
        "..deeceeceeed...",
        ".deceeeeeeceed..",
        ".eceebbbbbeece..",
        ".eeebaaaaabeee..",
        ".decebbbbbeced..",
        ".ceeeceeceeeec..",
        ".dcceeeeeeeccd..",
        ".eeeccccccceee..",
        ".ceeeeceeceeec..",
        "..cceeeeeeecced.",
        "....ccccccc.deed",
        "..............ce",
        ".............dec",
        "............dd..",
    ], new Pal { { 'a', "#3c2c30" }, { 'b', "#9c8460" }, { 'c', "#b8a078" }, { 'd', "#c8b488" }, { 'e', "#f4e8c4" } });

    static PixelCanvas GreyVeil() => Sprites.Sprite(
    [
        "................",
        "...cceeeecc.....",
        "..ceedeedeec....",
        ".cedeeeeeedec...",
        ".eeebbbbbbeee...",
        ".edebaaaabede...",
        "ceeebaaaabeeec..",
        "eedeebbbbeedee..",
        "eeeedeeeedeeeec.",
        "edeeeeddeeeedee.",
        "eeedeeeeeedeeee.",
        "cedeeeddeeeedeec",
        ".eeedeeeeedeeee.",
        ".e.eededeedee.e.",
        "..c.e.ee.e.c.c..",
        "....c..c...c....",
    ], new Pal { { 'a', "#2c323e" }, { 'b', "#4c5464" }, { 'c', "#7c8494" }, { 'd', "#98a0b0" }, { 'e', "#b8c0cc" } });

    static PixelCanvas Nightcap() => Sprites.Sprite(
    [
        "................",
        "....abbba.......",
        "...abfbbbba.....",
        "..abbbbbebba....",
        ".abbebbbbbbba...",
        ".bbbbbbbfbbbba..",
        ".bfbbbbbbbabbba.",
        "abbbbebbba.abba.",
        "bbbbbbbbbb..beba",
        "bbebbbfbbb..abba",
        "abbbbbbbba...bba",
        "dfffffffffd..dfd",
        "ffcffcffcff.dfff",
        "fffffffffff.fffc",
        ".ccccccccc...cc.",
        "................",
    ], new Pal { { 'a', "#2c3c74" }, { 'b', "#5c7cc4" }, { 'c', "#b0acc4" }, { 'd', "#c8c4d4" }, { 'e', "#ffe48c" }, { 'f', "#ffffff" } });

    static PixelCanvas CrookedBow() => Sprites.Sprite(
    [
        "......g.........",
        ".......e........",
        ".......eccbeg...",
        "..ce.eccaad.f...",
        "....ggca...f....",
        "...egga...f.....",
        "...cca...f......",
        "e.eca...f.......",
        ".cca...f........",
        "..ba..f.........",
        ".bda.f..........",
        "..e.f...........",
        "..gf............",
        "................",
        "................",
        "................",
    ], new Pal { { 'a', "#4c3c2c" }, { 'b', "#a83c34" }, { 'c', "#847048" }, { 'd', "#dc6050" }, { 'e', "#b49c68" }, { 'f', "#c8c0a8" }, { 'g', "#dcc894" } });

    internal static PixelCanvas BrutesMaul() => Sprites.Sprite(
    [
        "...cgggc........",
        "..cgiigggc......",
        ".cgiigggggc.....",
        "cgigggdggggc....",
        "giggddggggggc...",
        "gggggggbffggc...",
        "cgdggbffbgggd...",
        "cgggffbggggd....",
        ".cggbggggdgda...",
        "..cgggggddaeea..",
        "...cgggdd.aehea.",
        "....dddd...aehea",
        "............aehe",
        ".............aee",
        "..............aa",
        "................",
    ], new Pal { { 'a', "#4c3024" }, { 'b', "#4c3428" }, { 'c', "#544c5c" }, { 'd', "#6c6470" }, { 'e', "#8c6040" }, { 'f', "#98704c" }, { 'g', "#8c8490" }, { 'h', "#b88c64" }, { 'i', "#c4bcc0" } });

    static PixelCanvas WitchsBrew() => Sprites.Sprite(
    [
        "..e.............",
        ".eie..d.........",
        "..e..dhd...f....",
        "...f..d...fjf...",
        "..fjf...e..f....",
        "...f..eeiee.....",
        "..babbiikiibbbb.",
        ".bcgaeeeeeeeaccb",
        "..baaaaaaaaaaab.",
        ".bcggcccccccccb.",
        "bcgccccccccccccb",
        "bcgccccccccccccb",
        "bccccccccccccccb",
        ".bccccccccccccb.",
        "..baccccccccab..",
        "...bb.bbbb.bb...",
    ], new Pal { { 'a', "#2c2832" }, { 'b', "#322e39" }, { 'c', "#54505f" }, { 'd', "#8c3c94" }, { 'e', "#3c8c34" }, { 'f', "#2c849c" }, { 'g', "#9894a8" }, { 'h', "#e08cec" }, { 'i', "#84e05c" }, { 'j', "#84e0f0" }, { 'k', "#e4ffc0" } });

    static PixelCanvas RuntsSack() => Sprites.Sprite(
    [
        "................",
        ".....bf.fb......",
        "....bfhfhfb.....",
        ".....cdddc......",
        "....bfffffb.....",
        "...bfhhffffb....",
        "..bfhhffffffb...",
        ".bfhhffffbfffb..",
        ".bfhffffffbffb..",
        ".fffffgfffffff..",
        ".ffffgagffffffe.",
        ".bffffgffffbfbie",
        ".bffffffffbffeii",
        "..bbfffffffbb.ee",
        "....bbbbbbb.eie.",
        "............ee..",
    ], new Pal { { 'a', "#2c2428" }, { 'b', "#5c4430" }, { 'c', "#8c3434" }, { 'd', "#d06450" }, { 'e', "#b87c24" }, { 'f', "#a08058" }, { 'g', "#7ca84c" }, { 'h', "#d0b488" }, { 'i', "#ffdc68" } });

    internal static PixelCanvas PowderPick() => Sprites.Sprite(
    [
        "....bggggbb.....",
        "..bgikkigggb....",
        ".bikbbbbigggb...",
        "bikb...bdagggb..",
        "gkb....adhabggb.",
        "gg....adhda.bggb",
        "gb...ceeha...bgb",
        "b...ceeeec....gb",
        "...ceekeec....b.",
        "....ceeeef......",
        ".....ceec.j.....",
        "......cca..jk...",
        ".......adha.j...",
        "........adha....",
        ".........adda...",
        "..........aa....",
    ], new Pal { { 'a', "#5c3828" }, { 'b', "#3c4458" }, { 'c', "#8c2828" }, { 'd', "#9c6c48" }, { 'e', "#d8503c" }, { 'f', "#8c7c6c" }, { 'g', "#7c88a0" }, { 'h', "#c89c70" }, { 'i', "#b4c0d4" }, { 'j', "#ffd05c" }, { 'k', "#ffffff" } });

    internal static PixelCanvas GoblinOar() => Sprites.Sprite(
    [
        "..adda..........",
        ".adeeda.........",
        "adeeedda........",
        "deeeeddda.......",
        "deeeccddda......",
        "adeccccdda......",
        ".addccddda......",
        "..adddddda......",
        "...aaddddaa.....",
        ".....aaaadda....",
        "........adeda...",
        ".........adeda..",
        "..........adeda.",
        "...........adbca",
        "............abcb",
        ".............aaa",
    ], new Pal { { 'a', "#5c4430" }, { 'b', "#8c3434" }, { 'c', "#d8604c" }, { 'd', "#a07c50" }, { 'e', "#d0b080" } });

    static PixelCanvas RavenDarts() => Sprites.Sprite(
    [
        "d...............",
        "dcd....d........",
        ".cab...dcd......",
        "..abba..cab.....",
        "..babba..abba...",
        "...bbaba.babba..",
        "....ababa.bbaba.",
        ".d...ababa.ababa",
        ".dcd...aba...aba",
        "..cab....a.....a",
        "...abba.........",
        "...babba........",
        "....bbaba.......",
        ".....ababa......",
        "......ababa.....",
        "........aaa.....",
    ], new Pal { { 'a', "#2c2c44" }, { 'b', "#5c5c88" }, { 'c', "#a8b0c4" }, { 'd', "#ffffff" } });

    internal static PixelCanvas CaptainsFoil() => Sprites.Sprite(
    [
        "i...............",
        "ii..............",
        ".ig.............",
        "..ig............",
        "...ig...........",
        "....ig..........",
        ".....ig.........",
        "......ig........",
        ".......ig.dfd...",
        "........ifhihd..",
        ".......dfhaafhd.",
        "......dhiacfahf.",
        "......dhafecahf.",
        "......dfhaacehd.",
        ".......dfhhfhcec",
        ".........ddd.ccb",
    ], new Pal { { 'a', "#2c2438" }, { 'b', "#342b43" }, { 'c', "#4c3874" }, { 'd', "#7a4c20" }, { 'e', "#8c70c0" }, { 'f', "#c88c34" }, { 'g', "#8c9cbc" }, { 'h', "#ffdc78" }, { 'i', "#ffffff" } });

    internal static PixelCanvas FangDagger() => Sprites.Sprite(
    [
        "j...............",
        "jjf.............",
        ".jjf............",
        ".hjjf...........",
        "..hjjf...g......",
        "..hjjjf.gi......",
        "...hjjjf.g......",
        "...hjjjjf.......",
        "....hjjjjf......",
        ".....hjjjjbb....",
        "......hhjaddb...",
        "......bbadddb...",
        ".....bd.bddce...",
        "......b..bceec..",
        "..........ceeec.",
        "...........cccc.",
    ], new Pal { { 'a', "#2c2434" }, { 'b', "#352b3f" }, { 'c', "#4c2c3c" }, { 'd', "#5c4c68" }, { 'e', "#8c5068" }, { 'f', "#98785c" }, { 'g', "#5ca42c" }, { 'h', "#c8b094" }, { 'i', "#b4f064" }, { 'j', "#fffaec" } });

    internal static PixelCanvas GluedVase() => Sprites.Sprite(
    [
        "................",
        "....abbbbba.....",
        ".....adbba......",
        "......bdb.......",
        ".....abbba......",
        "..ababdbbbaba...",
        ".ab.bdbbcbb.ba..",
        ".ba.ddbcbbb.ab..",
        ".ab.bbcbeeb.ba..",
        "..abdcbedeeba...",
        "...bbccbeebc....",
        "...abbbcbbca....",
        "....bdbbccb.....",
        ".....bbbbb......",
        "....abbbbba.....",
        "....aaaaaaa.....",
    ], new Pal { { 'a', "#2c4c8c" }, { 'b', "#7ca8e8" }, { 'c', "#ffd868" }, { 'd', "#e8f4ff" }, { 'e', "#f4f8ff" } });

    static PixelCanvas BigJar() => Sprites.Sprite(
    [
        "....cfffffc.....",
        "...cfhhffffc....",
        "...ccccccccc....",
        "....biaaiab.....",
        "...ceeeeeeec....",
        "..ceffeeeeeec...",
        ".ceffeeeeeeeec..",
        ".effeeeeeeeeec..",
        ".efedgdgdgdeeec.",
        "cefegdgdgdgeeec.",
        "ceeeeeeeeeeeeec.",
        ".eeeeeeeeeeeec..",
        ".ceeeeeeeeeeec..",
        "..ceeeeeeeeec...",
        "...cceeeeecc....",
        ".....ccccc......",
    ], new Pal { { 'a', "#221820" }, { 'b', "#3b2a38" }, { 'c', "#6c3c2c" }, { 'd', "#3c5c6c" }, { 'e', "#b47054" }, { 'f', "#b8785c" }, { 'g', "#84b4b8" }, { 'h', "#e8b494" }, { 'i', "#fff0a8" } });

    static PixelCanvas Icicles() => Sprites.Sprite(
    [
        "f.....f.....f...",
        "df....df...df...",
        "df....df...df...",
        ".df...df..dfc...",
        ".dcf..dfc.dfc.f.",
        "..dcf.dfcdfc.df.",
        "f..dfcdfcffcdfc.",
        "dfc.dcffffcdfc..",
        ".dfcdcfffcdfc...",
        "..dfccffcffc....",
        "...dfcccccc.....",
        "....abbbbba.....",
        ".....abeba......",
        ".....abbba......",
        "......aaa.......",
        "................",
    ], new Pal { { 'a', "#2c4470" }, { 'b', "#5c84bc" }, { 'c', "#78b4e4" }, { 'd', "#bce0f6" }, { 'e', "#d8f4ff" }, { 'f', "#ffffff" } });

    internal static PixelCanvas IceHatchet() => Sprites.Sprite(
    [
        "..dhhd..........",
        ".dhjjhd.........",
        "dhjjiihd........",
        "hjjiiibhd.......",
        "hjiiiggghbe.....",
        "dhiigbfggeeb....",
        ".dhigffbebeeb...",
        "..dhbfbeb.beb...",
        "...dhbeb........",
        "....dbeeb.......",
        "......beeb......",
        ".......beeb.....",
        "........beea....",
        ".........baca...",
        "..........aeeb..",
        "...........bb...",
    ], new Pal { { 'a', "#6c2c3c" }, { 'b', "#6b4630" }, { 'c', "#c45460" }, { 'd', "#5a8cc4" }, { 'e', "#b07c4c" }, { 'f', "#5a90cc" }, { 'g', "#86bce8" }, { 'h', "#a8d8f4" }, { 'i', "#d0ecfa" }, { 'j', "#ffffff" } });

    static PixelCanvas ShroudOfRime() => Sprites.Sprite(
    [
        "....eeeeeeee....",
        "..eeffffffffee..",
        ".efffbbbbbffffe.",
        ".fffbcccccbfffd.",
        "effbccaaaccbffd.",
        "effbcaaaaacbffd.",
        "effdbcaaacbdffd.",
        "efffdbcccbdfffd.",
        "efdffdbbbdffdfd.",
        "efdfffdddfffdfd.",
        "ffdffffdffffdffd",
        "fddffdfdfdffddfd",
        "fdfffdfffdfffdfd",
        ".dfdfdfdfdfdfdd.",
        ".c.d.fd.df.d.c..",
        "...c.d.c.d.c....",
    ], new Pal { { 'a', "#1c2440" }, { 'b', "#4a72ac" }, { 'c', "#6c98cc" }, { 'd', "#8cb8e0" }, { 'e', "#b8d8f0" }, { 'f', "#eef8ff" } });

    static PixelCanvas EelSpear() => Sprites.Sprite(
    [
        "g...............",
        "fg.....g........",
        ".ehf..fg........",
        ".ehhe.g....g....",
        "..ehhef...fg....",
        "...ehhhe..g.....",
        ".g..ehhacf......",
        ".fg..eacca......",
        "..g...accca.....",
        ".......accab....",
        "........aa.bd...",
        "............bd..",
        ".............bd.",
        "..............bd",
        "...............b",
        "................",
    ], new Pal { { 'a', "#2c3c34" }, { 'b', "#6b4630" }, { 'c', "#6c8c70" }, { 'd', "#b07c4c" }, { 'e', "#8c9cb4" }, { 'f', "#e8b83c" }, { 'g', "#fff07c" }, { 'h', "#eef4fa" } });

    static PixelCanvas MistCloak() => Sprites.Sprite(
    [
        "....ccccccc.....",
        "..cceeeeeeecc...",
        ".ceeebbbbbeeec..",
        ".ceebaaaaabeec..",
        "ceeebaaaaabeeec.",
        "cedeebaaabeedec.",
        "cedeeebbbeeedec.",
        "eeedeeeeeeedeeec",
        "ceedeeedeeedeec.",
        ".eeedeedeedeee..",
        "c.cedeedeedec.c.",
        ".ce.ede.ede.ec..",
        "e..c.e.c.e.c..e.",
        "..c.c.c.c.c.c...",
        ".c...c...c...c..",
        "................",
    ], new Pal { { 'a', "#2c3834" }, { 'b', "#3c4c48" }, { 'c', "#8ca49c" }, { 'd', "#a0b8ac" }, { 'e', "#c8dcd0" } });

    static PixelCanvas WeaversNeedle() => Sprites.Sprite(
    [
        "ff..............",
        "fdf.............",
        ".fddf...........",
        "..ddfd..........",
        "...dfdb.........",
        "....dfdb........",
        ".....dfdb...e...",
        "......dfdb.e.c..",
        ".......dfdbe..c.",
        "........dfdb..e.",
        ".........dafb.c.",
        "......ce.eaadb..",
        ".....e..c.eafdb.",
        "....c......bdfb.",
        "....e.......bb..",
        ".....cece.......",
    ], new Pal { { 'a', "#3c2c48" }, { 'b', "#98887c" }, { 'c', "#48b0b8" }, { 'd', "#d8ccc0" }, { 'e', "#a8f4f0" }, { 'f', "#fffaf0" } });

    static PixelCanvas MantleOfEmbers() => Sprites.Sprite(
    [
        "...cccccccccc...",
        "..cddddddddddc..",
        ".cddcbbbbbbcddc.",
        ".cdcbaaaaaabcdc.",
        "cddcbaaaaaabcddc",
        "cdedcbaaaabcdedc",
        "cddddcbbbbcddddc",
        "cddeddccccddeddc",
        "cdefeddddddefedc",
        "cddeddeddeddeddc",
        ".deddefedefedde.",
        ".efeddedddeddef.",
        ".fgfededededefgf",
        "..gegfefgfefgfg.",
        "...g.gf.g.fg.g..",
        "................",
    ], new Pal { { 'a', "#140f14" }, { 'b', "#241a20" }, { 'c', "#3a2c30" }, { 'd', "#5c4848" }, { 'e', "#b83c1c" }, { 'f', "#f4882c" }, { 'g', "#ffd468" } });

    static PixelCanvas BoneCrossbow() => Sprites.Sprite(
    [
        "jg..............",
        "gj.....iiiiiif..",
        "..g..iiihhhhhf..",
        "...giihhe...f...",
        "...ighe.....f...",
        "..iidgd....f....",
        "..ihedgd...f....",
        ".iie..dgd.f.....",
        ".ihe...dgdc.....",
        ".ie.....dbd.....",
        ".ie....fcdad....",
        ".ie..ff...dad...",
        ".ieff......dad..",
        ".ff.........dad.",
        ".............dad",
        "..............da",
    ], new Pal { { 'a', "#7c4c34" }, { 'b', "#8c5c34" }, { 'c', "#dc4058" }, { 'd', "#ac7c50" }, { 'e', "#b0a090" }, { 'f', "#c8b8b0" }, { 'g', "#f0c868" }, { 'h', "#dccdb0" }, { 'i', "#fff8e8" }, { 'j', "#fffbe0" } });

    static PixelCanvas BurialMask() => Sprites.Sprite(
    [
        "....bcccccb.....",
        "..bcdddddddcb...",
        ".bcdedddddddcb..",
        ".cdedddddddddc..",
        "bcdddddddddddcb.",
        "cddbbcdddcbbddc.",
        "cddaaacdcaaaddc.",
        "cddcccdddcccddc.",
        "cddddddbddddddc.",
        "bcddddcbcddddcb.",
        ".cdddddddddddc..",
        ".bcddbaaabddcb..",
        "..cdddcccdddc...",
        "..bcdddddddcb...",
        "....bcdddcb.....",
        "......bbb.......",
    ], new Pal { { 'a', "#2c1c24" }, { 'b', "#7a4420" }, { 'c', "#c88834" }, { 'd', "#f8cc5c" }, { 'e', "#fff6c4" } });

    static PixelCanvas StoneSkin() => Sprites.Sprite(
    [
        "...ceeeeeeeec...",
        "..cefeeeeeeeec..",
        ".cefebbbbbbeeec.",
        ".cfebaaaaaabeec.",
        "cefebaaaaaabeeec",
        "cfeeebaaaabeedec",
        "cfedeebbbbeeedec",
        "ceedeeeeeeedeeec",
        "cedeeefeeeddeeec",
        "ceeedeefeeeeedec",
        ".eeddeeeeeeedde.",
        ".ceeeedeedeeeec.",
        ".cedeeddeeedeec.",
        "..ceedeeeeeeec..",
        "..c.ceecceec.c..",
        "....c..c..c.....",
    ], new Pal { { 'a', "#28222c" }, { 'b', "#4c4450" }, { 'c', "#6c6470" }, { 'd', "#847c88" }, { 'e', "#a8a0a4" }, { 'f', "#dcd4cc" } });

    internal static PixelCanvas BoardingAxe() => Sprites.Sprite(
    [
        "...cffc.........",
        ".cfgghhfc.......",
        "cfgghhffcc......",
        "fgghhfffffc.....",
        "fghhfffffcae....",
        "chhffffcceeea...",
        ".fhffcc.aeea.c..",
        ".cffc...fea.cfc.",
        "..cc...cfcaefgc.",
        "........ccaeefc.",
        "..........aeea..",
        "...........bdea.",
        "............bdea",
        "...........dbaee",
        "..........d..aee",
        "..............aa",
    ], new Pal { { 'a', "#5c3828" }, { 'b', "#8c2434" }, { 'c', "#3c4468" }, { 'd', "#dc5058" }, { 'e', "#b07c50" }, { 'f', "#8090b4" }, { 'g', "#bcc8e0" }, { 'h', "#ffffff" } });

    static PixelCanvas PetalKnives() => Sprites.Sprite(
    [
        "......hh........",
        ".....hffc.......",
        "....hfffc.......",
        "h...ffffc.......",
        "fhh..ffc....hh..",
        "fffh..c....hffh.",
        "cfffh.a...hfffc.",
        ".cffffa...ffffc.",
        "..ccfffa.afffc..",
        "....cccggafcc...",
        "......ageaa.....",
        ".....a.aa..a....",
        "....b.......b...",
        "...bd.......db..",
        "...b..........b.",
        "................",
    ], new Pal { { 'a', "#8c2c54" }, { 'b', "#2c6c3c" }, { 'c', "#c84c7c" }, { 'd', "#5cac50" }, { 'e', "#d89438" }, { 'f', "#f8a0bc" }, { 'g', "#ffe48c" }, { 'h', "#fff4f8" } });

    internal static PixelCanvas AnchorAndChain() => Sprites.Sprite(
    [
        "......abba......",
        ".....ab..ba.....",
        ".....ab..ba.cc..",
        "......abba.c..c.",
        "...aaaadbaaaac..",
        "..addbbdbbbbba..",
        "...aaaadbaaaa...",
        "......adba......",
        "b.....adba.....b",
        "bb....adba....bb",
        "dbb...adba...bba",
        "adba..adba..abba",
        ".adbbaadbaabbba.",
        "..addbbdbbbbba..",
        "....aaddbbaa....",
        "......aaaa......",
    ], new Pal { { 'a', "#3c4658" }, { 'b', "#8490a8" }, { 'c', "#c8b48c" }, { 'd', "#dce4f0" } });

    static PixelCanvas HaresScarf() => Sprites.Sprite(
    [
        "................",
        "....bbbbbbbb....",
        "..bbccddccccbb..",
        ".bccccddcccddcb.",
        ".ccaaaaaaaaddcc.",
        "bddaaaaaaaaaaccb",
        "bddcaaaaaaaacccb",
        ".cccccddccccddc.",
        ".bbcccddccccddb.",
        "...bcccccccbbb..",
        "...cccccbbb.....",
        "...ddddd........",
        "...ccccc........",
        "...ccccb........",
        "...ddddd........",
        "...e.e.e........",
    ], new Pal { { 'a', "#3c2028" }, { 'b', "#8c3c2c" }, { 'c', "#d8704c" }, { 'd', "#ffe0b0" }, { 'e', "#fff4dc" } });

    internal static PixelCanvas GravediggersSpade() => Sprites.Sprite(
    [
        "ee..............",
        "eihee...........",
        ".hihhhe.........",
        ".ehihhhhe.......",
        ".ehhihhhhe......",
        "..ehhihhhe......",
        "..ehhhihhhb.....",
        "...ehhhhhagc....",
        "....eehhagggc...",
        "d.....ebcgggc...",
        "fd.d.....cgggc..",
        ".dfd......cgggc.",
        "..d........cggcc",
        "............cgag",
        "............gaag",
        "............cggc",
    ], new Pal { { 'a', "#2c2c38" }, { 'b', "#2f2f3c" }, { 'c', "#4c3428" }, { 'd', "#4c3830" }, { 'e', "#4c5468" }, { 'f', "#806450" }, { 'g', "#a07850" }, { 'h', "#94a0b4" }, { 'i', "#e4ecf4" } });

    internal static PixelCanvas RavenDart() => Sprites.Sprite(
    [
        "aab.........",
        ".bbccb......",
        "..cccccddeff",
        ".bbccb......",
        "aab.........",
    ], new Pal { { 'a', "#36365a" }, { 'b', "#4a4a78" }, { 'c', "#6a6aa0" }, { 'd', "#8a90b0" }, { 'e', "#c9d2e2" }, { 'f', "#ffffff" } });

    internal static PixelCanvas Icicle() => Sprites.Sprite(
    [
        ".aabbcc....",
        "aabccdddeee",
        ".aaabbcc...",
    ], new Pal { { 'a', "#5a98d0" }, { 'b', "#86c0ec" }, { 'c', "#b4e2fa" }, { 'd', "#daf4ff" }, { 'e', "#ffffff" } });

    internal static PixelCanvas EelSpearOut() => Sprites.Sprite(
    [
        "...............ee.......",
        "aaaaaaaaaaacccdeffe.....",
        "bbbbbbbbbbbcccdeeffffffg",
        "...........ccc.deeff....",
        "................dd......",
    ], new Pal { { 'a', "#b07c42" }, { 'b', "#8a5a30" }, { 'c', "#6a8c68" }, { 'd', "#7c92b4" }, { 'e', "#a9bcd8" }, { 'f', "#e8f2fc" }, { 'g', "#ffe866" } });

    internal static PixelCanvas NeedleOut() => Sprites.Sprite(
    [
        ".aab..............",
        "ab.bccccccddddddee",
        ".aab..............",
    ], new Pal { { 'a', "#9a8e80" }, { 'b', "#bcb0a0" }, { 'c', "#d2c8b8" }, { 'd', "#f0e9d8" }, { 'e', "#ffffff" } });

    internal static PixelCanvas BoneBolt() => Sprites.Sprite(
    [
        "aa........bb..",
        ".accccccccddde",
        "aa........bb..",
    ], new Pal { { 'a', "#c0a878" }, { 'b', "#cdbd94" }, { 'c', "#decca2" }, { 'd', "#f2e6c6" }, { 'e', "#fffcee" } });

    internal static PixelCanvas PetalOne() => Sprites.Sprite(
    [
        "..bbb..",
        ".bccddb",
        "abccddd",
        ".abcccb",
        "...abb.",
    ], new Pal { { 'a', "#c0588a" }, { 'b', "#e67aa8" }, { 'c', "#f8a6c4" }, { 'd', "#ffdcea" } });

    internal static PixelCanvas PetalTwo() => Sprites.Sprite(
    [
        "..bdd.",
        ".bcddb",
        "bccddb",
        "bcccb.",
        "abcb..",
        ".ab...",
    ], new Pal { { 'a', "#c0588a" }, { 'b', "#e67aa8" }, { 'c', "#f8a6c4" }, { 'd', "#ffdcea" } });

    internal static PixelCanvas Flask(string dark, string mid, string light) => Sprites.Sprite(
    [
        "....cdc....",
        "....ccc....",
        "....aba....",
        "....aba....",
        "...bebbb...",
        "..bezzzxb..",
        ".bezyyyyxb.",
        "bezyyyyyyxb",
        "bzyyyyyyyxb",
        "bzyyyyyyyxb",
        ".bzyyyyyxb.",
        "..bxyyyxb..",
        "...bbbbb...",
    ], new Pal { { 'a', "#7e98a8" }, { 'b', "#a4c4d0" }, { 'c', "#9a6a44" }, { 'd', "#c08c5c" }, { 'e', "#f4fcff" }, { 'x', dark }, { 'y', mid }, { 'z', light } });

    internal static PixelCanvas ClubOfBones() => Sprites.Sprite(
    [
        "..aab...........",
        ".accccb.........",
        "accdccccb.......",
        "accccccccb......",
        "bcccccdccb......",
        ".bcccccccc......",
        "..bccccccccb....",
        "....bcccdcccb...",
        "......bccccccb..",
        ".......bccccfff.",
        ".........bcfggf.",
        "..........fgggf.",
        "..........ffgffb",
        "............fbcc",
        ".............bcc",
        "..............c.",
    ], new Pal { { 'a', "#d8cfae" }, { 'b', "#cabf9c" }, { 'c', "#fff8e6" }, { 'd', "#ddd2b4" }, { 'f', "#6a332e" }, { 'g', "#964e3c" } });

    internal static PixelCanvas PowderPickOut() => Sprites.Sprite(
    [
        "....bggggbb.....",
        "..bgikkigggb....",
        ".bikbbbbigggb...",
        "bikb...bdagggb..",
        "gkb....adhabggb.",
        "gg.....adha.bggb",
        "gb....ceeec..bgb",
        "b.....cekeecj.gb",
        "......ceeekc..b.",
        ".......ceeec....",
        ".......adha.....",
        ".......adha.....",
        "........adha....",
        "........adha....",
        ".........adda...",
        "..........aa....",
    ], new Pal { { 'a', "#5c3828" }, { 'b', "#3c4458" }, { 'c', "#8c2828" }, { 'd', "#9c6c48" }, { 'e', "#d8503c" }, { 'g', "#7c88a0" }, { 'h', "#c89c70" }, { 'i', "#b4c0d4" }, { 'j', "#ffd05c" }, { 'k', "#ffb09a" } });

    internal static PixelCanvas GravediggersSpadeOut() => Sprites.Sprite(
    [
        "ee..............",
        "eihee...........",
        ".hihhhe.........",
        ".ehihhhhe.......",
        ".ehhihhhhe......",
        "..ehhihhhe......",
        "..ehhhihhhb.....",
        "...ehhhhhagc....",
        "....eehhagggc...",
        "......ebcgggc...",
        ".........cgggc..",
        "..........cgggc.",
        "...........cggcc",
        "............cgag",
        "............gaag",
        "............cggc",
    ], new Pal { { 'a', "#2c2c38" }, { 'b', "#2f2f3c" }, { 'c', "#4c3428" }, { 'e', "#4c5468" }, { 'g', "#a07850" }, { 'h', "#94a0b4" }, { 'i', "#e4ecf4" } });

    internal static PixelCanvas BoneCrossbowOut() => Sprites.Sprite(
    [
        "..............ab.......",
        ".............abb.......",
        "............s.bb.......",
        "..........ss..bbb......",
        "........ss.....bb......",
        "......ss.......bb......",
        "eeeeefggggggggghhhhhh..",
        "ddddefffffffffghhhhhhii",
        "dd....ss.......cc......",
        "........ss.....cc......",
        "..........ss..ccc......",
        "............s.cc.......",
        ".............acc.......",
        "..............ac.......",
    ], new Pal { { 'a', "#e6dcc0" }, { 'b', "#fff8e4" }, { 'c', "#d6cab0" }, { 'd', "#6a3e24" }, { 'e', "#8a5430" }, { 'f', "#a8703c" }, { 'g', "#c89150" }, { 'h', "#b0a68e" }, { 'i', "#e8dfc8" }, { 's', "#d8d0c0" } });
}
