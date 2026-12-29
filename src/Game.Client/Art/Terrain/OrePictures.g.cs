// Written by tools/mockups/export_gems.py from orewall.py. Never edited by hand: change the script and run it again. TerrainPainter.Carved.cs says what each is.

namespace Game.Art.Terrain;

static class OrePictures
{
    // Coal, in rimstone: six.
    public static readonly Drawing Coal0 = new(10, 14,
    [
        ".......a...........",
        "......bcda.........",
        ".....aeeecda....a..",
        "....bfeeeegcd.eecd.",
        "...eehgeegii..gegjd",
        "..ggeghegiiiehhgifd",
        ".hhhgihgiiieegheicd",
        ".hhhgiheiikggiheild",
        ".hhheiheiikeiikh.m.",
        "bfhheikeiifeiii....",
        "bffheinoibfeii.....",
        ".mcjldobbdmli......",
        "..mmm..b...m.......",
    ], "a1d3a3c b41706e c0a1416 d5c9389 e333950 f101e20 g4a5272 h252937 i1c1f2b j172a2c k14161f l20393b m8cc7b3 n74ab9a o2e5656", "");

    public static readonly Drawing Coal1 = new(10, 14,
    [
        ".........aa..........",
        ".......baaaaa.a......",
        "......cdeaaeefgaae.b.",
        ".......ggeefffaaeaghi",
        ".......gaffffjaeffaki",
        "...aaelgaffffgjffffki",
        "..geaefhaffffgjffffki",
        ".bggeffhafffdafffffki",
        "chggaffkhhhkhafffffmi",
        ".nggaficnnnnndfffkin.",
        "...gaoiic....ngkmn...",
        "..cdf.ii.......nn....",
        "...n.................",
    ], "a333950 b1d3a3c c41706e d0a1416 e4a5272 f1c1f2b g252937 h101e20 i5c9389 j7681a6 k172a2c l14161f m20393b n8cc7b3 o2e5656", "");

    public static readonly Drawing Coal2 = new(10, 14,
    [
        "......aaa...........",
        "....bcaaadeb........",
        "...fgcdadeehi.......",
        "....accdeeee...aa...",
        ".bdaaacdeeedaaaadeb.",
        "fjcadecaeeccddkleeji",
        "fhcleecacecccakeeehi",
        "fhcaeekkkecccakeeem.",
        ".mjaeeni.ccccchchi..",
        ".fgnnim..ccccchim...",
        "..mmm....ffbccm.....",
        ".........iioo.......",
        ".........i..........",
    ], "a333950 b1d3a3c c252937 d4a5272 e1c1f2b f41706e g0a1416 h172a2c i5c9389 j101e20 k14161f l7681a6 m8cc7b3 n20393b o2e5656", "");

    public static readonly Drawing Coal3 = new(10, 13,
    [
        ".......aaa..........",
        "......baaaacc.......",
        "......bcaccdd..aa...",
        ".e.aa.fbgdddd.aaacf.",
        "hiccacfbgddddgccacf.",
        ".bbbcdfadddddbbbcff.",
        ".bbbadfadddddbbbafjk",
        "..bbadjadddddbbbafjk",
        "..bbadlkdddkkbbbafjk",
        "..hjlkm.dhkkknbbbjlk",
        "...mm...eokk.miibjm.",
        "..........o...mm.m..",
    ], "a333950 b252937 c4a5272 d1c1f2b e1d3a3c f14161f g7681a6 h41706e i101e20 j172a2c k5c9389 l20393b m8cc7b3 n0a1416 o2e5656", "");

    public static readonly Drawing Coal4 = new(12, 13,
    [
        ".................aa...",
        "........aaa.....bbbbc.",
        ".......cabbcd...ddbbc.",
        "...baa.cbccccabddddbc.",
        ".ebabaadcccccbbaddacfg",
        "hiaaabaadcccccccidacj.",
        "hiaaaabcdcccccccig.d..",
        "hiaaaabcdccckcckj.....",
        ".jaaabcclc..jc.j......",
        ".hmaabccfg....ghggh...",
        "..jmabcfkg....nhhhh...",
        "...jfbcfj........h....",
        "....j..j..............",
    ], "a333950 b4a5272 c1c1f2b d252937 e1d3a3c f172a2c g5c9389 h41706e i101e20 j8cc7b3 k20393b l14161f m0a1416 n2e5656", "");

    public static readonly Drawing Coal5 = new(11, 14,
    [
        ".........aaa..........",
        "........baaacdb.......",
        "........beeacbdcaa....",
        ".......bbbcedddbcacdd.",
        "..faaa.cbbceddgbbacdd.",
        ".hicaccdbbedddbbbcddd.",
        ".hibcdddbbadddbbbcddd.",
        ".fbaddddbbabddbbbaddjk",
        "hlladddjiaggd..badddmk",
        ".nlbaddjnjjk..hiaddjn.",
        "..nlgdjn.nn.kkkn.d.n..",
        "...nkoh.....okf.......",
        ".....o......oo........",
    ], "a333950 b252937 c4a5272 d1c1f2b e7681a6 f1d3a3c g14161f h41706e i0a1416 j172a2c k5c9389 l101e20 m20393b n8cc7b3 o2e5656", "");

    public static Drawing[] Coal => [Coal0, Coal1, Coal2, Coal3, Coal4, Coal5];

    // Iron, in slate: six.
    public static readonly Drawing Iron0 = new(7, 13,
    [
        ".aa...........",
        "baaac.........",
        "bbaade........",
        "ffffghi.......",
        "ccccchi.....e.",
        ".ccccj..efffki",
        ".......lmfddmi",
        "........dfcchi",
        "........ncccj.",
        "........lecc..",
        ".........j....",
    ], "aa0aac3 bccd4e6 c78453a d96604c e1a2a49 f828ca8 gb58468 h131f36 i395a8d j5480b4 k0c1424 l2f4a78 m070b16 n41272c", "");

    public static readonly Drawing Iron1 = new(9, 15,
    [
        "..a..............",
        ".bcd..........a..",
        ".aeff.....aghgcd.",
        "bciff....bjgkggld",
        ".mf......bcehihh.",
        ".....aa..bckhhhh.",
        "....bccd..mkhhh..",
        "...bciii...hld...",
        "....kihih...m....",
        "....khhh.........",
        ".....hhld........",
        ".......m.........",
    ], "a1a2a49 b2f4a78 c0c1424 d395a8d eccd4e6 f5b3431 ga0aac3 h78453a i828ca8 j070b16 k96604c l131f36 m5480b4", "");

    public static readonly Drawing Iron2 = new(5, 15,
    [
        ".........a..",
        "........bcd.",
        "........aeef",
        ".......bghij",
        ".......bkjjj",
        ".aeee.a.l...",
        "bkeeefkd....",
        "bkhjijgd....",
        "bcijjjgd....",
        "bkjjjjl.....",
        ".laad.......",
        "..ll........",
    ], "a1a2a49 b2f4a78 c0c1424 d395a8d ea0aac3 f96604c g131f36 hccd4e6 i828ca8 j78453a k070b16 l5480b4", "");

    public static readonly Drawing Iron3 = new(6, 15,
    [
        "............a.",
        "...........bcd",
        "....a.....efg.",
        "..abhd....iii.",
        ".jcbbbbb.aiii.",
        ".abbbbbklmd...",
        "jhkbkkfllmd...",
        "jhikiiilihd...",
        "jhfiiiiiihd...",
        "jciiiiiimad...",
        ".nhiiiimnn....",
        "..ncad.n......",
        "...nn.........",
    ], "a1a2a49 ba0aac3 c0c1424 d395a8d ec99a78 f96604c gb58468 h070b16 i78453a j2f4a78 kccd4e6 l828ca8 m131f36 n5480b4", "");

    public static readonly Drawing Iron4 = new(8, 13,
    [
        ".........aa.b..",
        ".......aaaaacd.",
        ".....baaaeaecd.",
        "....fcagagaghd.",
        "..b.fcgeieiehhd",
        ".fjdfceeeeeeecd",
        ".aagkleeeeeehbd",
        ".igmk.eeeeehll.",
        ".ggmk..fbbdl...",
        "fcmn....ll.....",
        ".l.............",
    ], "aa0aac3 b1a2a49 c070b16 d395a8d e78453a f2f4a78 g96604c h131f36 i828ca8 j0c1424 k5b3431 l5480b4 mb58468 n41272c", "");

    public static readonly Drawing Iron5 = new(8, 15,
    [
        "............a..",
        "...........bcd.",
        "...........eeef",
        "..........aggeg",
        ".........bhffif",
        "..a.eeee.bcffff",
        ".bhgeeejjklfld.",
        ".afgeejkikldm..",
        "bcfffgikkkld...",
        ".mhfgkkkkkld...",
        "..mgkkkkklad...",
        "..bhkkkklam....",
        "...m....mm.....",
    ], "a1a2a49 b2f4a78 c0c1424 d395a8d ea0aac3 f78453a g96604c h070b16 i828ca8 jccd4e6 k5b3431 l131f36 m5480b4", "");

    public static Drawing[] Iron => [Iron0, Iron1, Iron2, Iron3, Iron4, Iron5];

    // Lodestone, in slate: six.
    public static readonly Drawing Lode0 = new(8, 12,
    [
        ".abcddd.........",
        "efbcddd.........",
        ".bbcddd.........",
        ".bbbcdd....bcg..",
        "..bbcdhi..bbcg..",
        ".ejhcdk..bbbcgg.",
        "..kk.....bbbcghi",
        ".........ehhbbk.",
        "..........kai...",
        "...........k....",
    ], "a1a2a49 b3a4260 c9db0dc d232838 e2f4a78 f0c1424 g171a25 h131f36 i395a8d j070b16 k5480b4", "");

    public static readonly Drawing Lode1 = new(8, 12,
    [
        ".........abcc..",
        ".........aabcc.",
        "...a....aaabcc.",
        "..abcc..aaabcc.",
        ".dabccd.efabcgh",
        "efabccgh.igbci.",
        ".ifbcgi...i....",
        "..iagi.........",
        "....i..........",
    ], "a3a4260 b9db0dc c232838 d1a2a49 e2f4a78 f070b16 g131f36 h395a8d i5480b4", "");

    public static readonly Drawing Lode2 = new(5, 14,
    [
        ".........ab...",
        "........abcde.",
        "........bbcdfg",
        "..bha....bcdig",
        ".bbhaaa.jkcdl.",
        ".bbhaaa..l....",
        ".bbhaaa.......",
        "jkbhaaa.......",
        ".lbhaaig......",
        "...hail.......",
        ".....l........",
    ], "a232838 b3a4260 c9db0dc d171a25 e1a2a49 f0c1424 g395a8d hdbe6fb i131f36 j2f4a78 k070b16 l5480b4", "");

    public static readonly Drawing Lode3 = new(7, 14,
    [
        "....ab......ca..",
        "...abcaa...bcaa.",
        ".dabbbcaaaebcaa.",
        "fgbbbbcaaaa.cahi",
        ".abbbbcaaaa...j.",
        ".bbbbbcaaaa.....",
        "bbbbbbbcaaa.....",
        ".bbbbbbcaahi....",
        "...bbbbcaahdi...",
        "..fkhbbcahdj....",
        "...jdhdbbjj.....",
        "....jjj.........",
    ], "a232838 b3a4260 c9db0dc d1a2a49 e171a25 f2f4a78 g0c1424 h131f36 i395a8d j5480b4 k070b16", "");

    public static readonly Drawing Lode4 = new(8, 14,
    [
        "........a.....",
        ".......abccc..",
        "......aabcccc.",
        "....aaaabcccc.",
        "...daaaabcccc.",
        "..efaaaabcccc.",
        ".bccgaaabccccc",
        "abccfhaabcccc.",
        "abcchfhabccc..",
        ".bcidjfibcc...",
        "..cjjeffbc....",
        "......jj......",
    ], "a3a4260 bdbe6fb c232838 d1a2a49 e2f4a78 f0c1424 g171a25 h070b16 i131f36 j5480b4", "");

    public static readonly Drawing Lode5 = new(8, 14,
    [
        ".....a...........",
        "....abcdd..bcaa..",
        "..eabbcdddbbbcaa.",
        ".fgbbbbcddbbbcahi",
        ".eabbbbcddjgbcahi",
        "fkbbbbbcdddlebhl.",
        ".bbbbbbcddd.l.l..",
        "abbbbbbbcdd......",
        "..bbbbbbcdhi.....",
        "..fghbbbcdl......",
        "...lkhhbcd.......",
        "...fheei.........",
        "....lll..........",
    ], "a232838 b3a4260 c9db0dc d171a25 e1a2a49 f2f4a78 g070b16 h131f36 i395a8d j11131c k0c1424 l5480b4", "");

    public static Drawing[] Lode => [Lode0, Lode1, Lode2, Lode3, Lode4, Lode5];
}
