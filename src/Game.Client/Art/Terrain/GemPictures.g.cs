// Written by tools/mockups/export_gems.py from gemrock.py, as the owner approved them (29 December 2026). Never edited by hand: change the
// script and run it again. TerrainPainter.Carved.cs says what each is.

namespace Game.Art.Terrain;

static class GemPictures
{
    // Ruby: four of a few small ones, two of a cluster.
    public static readonly Drawing Ruby0 = new(6, 12,
    [
        ".aa.........",
        "aabc........",
        "aabc........",
        "aabc........",
        "aabc........",
        "..........d.",
        "........aaef",
        "........abg.",
        ".........c..",
    ], "afb7070 bffab9c c6c0c30 d622034 e470a1f f8a3550 gbe5066", "");

    public static readonly Drawing Ruby1 = new(4, 23,
    [
        "aa......",
        "bab.....",
        "cbc.....",
        "dc......",
        "........",
        "........",
        "........",
        "........",
        "........",
        "......e.",
        ".....fgh",
        ".....aaa",
        ".....baa",
        ".....iba",
        "......i.",
    ], "afb7070 bffab9c c9a1138 dc81f42 e622034 f8d2f47 g500f29 h9a3650 i6c0c30", "");

    public static readonly Drawing Ruby2 = new(7, 22,
    [
        "...........ab.",
        "...........acb",
        "...........bd.",
        "..............",
        "..............",
        "..............",
        "..............",
        "..............",
        "..............",
        "..............",
        "..........c...",
        "........eccc..",
        ".......fgcccc.",
        ".......fghcc..",
        "........idhh..",
        ".j.......akk..",
        "flcc..........",
        ".dch..........",
        "..hk..........",
    ], "ac81f42 be83c50 cfb7070 d9a1138 e792538 f7a2c45 g470a1f hffab9c ibe5066 j622034 k6c0c30 l4b0c24", "");

    public static readonly Drawing Ruby3 = new(1, 8,
    [
        "abc",
        "aaa",
        "aab",
        "abc",
    ], "afb7070 bffab9c c6c0c30", "");

    public static readonly Drawing Ruby4 = new(6, 12,
    [
        "...ab.......",
        ".cdefghb....",
        "dijiefklmcc.",
        "jnojiefepppm",
        "nnnoqiepjnq.",
        "nnnojrijjoqq",
        "onnojrsnnqqq",
        "jooojrtqqqqj",
        ".njjrrsqjnju",
        "..urrtsjrru.",
        "..rrr.......",
    ], "a4f1c30 b3c182c c622034 d8d2f47 e410e26 f350e24 g6f3350 h291528 i4b0c24 je83c50 k280e21 l270716 m8a3550 nfb7070 offab9c p500f29 qc81f42 r6c0c30 s6c1d3d t792445 u9a1138", "");

    public static readonly Drawing Ruby5 = new(5, 15,
    [
        ".....abc......",
        "...bdefgh.....",
        "..ijjjkhlll.c.",
        ".mgnnjkollpqgr",
        "popqqklollllgr",
        "pophhsqplllpgr",
        "popqqsqpllpqgr",
        "oopqqtqqpppku.",
        "hlqqvswhvlhgr.",
        ".....xsvvv.u..",
        ".......mky....",
        "........u.....",
    ], "a3c182c b4f1c30 c622034 d6b2a44 e350e24 f35081a g470a1f hc81f42 i7a2c45 j410e26 k4b0c24 le83c50 m8d2f47 n500f29 offab9c pfb7070 q9a1138 r8a3550 s6c1d3d t792445 ub5556b v6c0c30 w621735 x561835 y9a3650", "");

    public static Drawing[] Ruby => [Ruby0, Ruby1, Ruby2, Ruby3, Ruby4, Ruby5];

    // Topaz: four of a few small ones, two of a cluster.
    public static readonly Drawing Topaz0 = new(4, 23,
    [
        "aa......",
        "bbc.....",
        "bdc.....",
        ".b......",
        "........",
        "........",
        "........",
        "........",
        "........",
        "........",
        "......a.",
        ".....bdd",
        ".....aee",
        ".....bcc",
    ], "ae59c22 bfac846 cbd7216 dffe382 efff5c2", "");

    public static readonly Drawing Topaz1 = new(7, 22,
    [
        "...........abc.",
        "...........abde",
        "...........fbg.",
        "...............",
        "...............",
        "...............",
        "...............",
        "...............",
        "...............",
        ".........hh....",
        "........ijdkh..",
        ".......ijbllme.",
        ".......idalag..",
        ".......idban...",
        "..h....idlfb...",
        ".idk...opmknn..",
        "idbl....qr.....",
        ".aln...........",
        ".abn...........",
    ], "affe382 be59c22 c806034 d553211 e8f5f4d fbd7216 gc58b62 h674a31 i805642 j5a3516 ka1714b lfac846 m5f381b n8c4a10 o6e4642 p542f22 qb2746d rbb7f68", "");

    public static readonly Drawing Topaz2 = new(2, 9,
    [
        ".a..",
        "bcde",
        ".dfd",
        ".ede",
        "..ee",
    ], "a674a31 b805642 c553211 dfff5c2 ebd7216 fffe382", "");

    public static readonly Drawing Topaz3 = new(7, 12,
    [
        "..aa........",
        ".bcbd.......",
        ".bcbd.......",
        ".caad.......",
        "efddd.......",
        ".g.......h..",
        "........eicj",
        ".........cj.",
        "..........j.",
    ], "ae59c22 bfac846 cffe382 d8c4a10 e805642 f5f381b gbb7f68 h674a31 i553211 jbd7216", "");

    public static readonly Drawing Topaz4 = new(5, 13,
    [
        "....aa.......",
        "...baaa......",
        "...baaacde...",
        ".dccbccfghi..",
        "jkcbaacffabbl",
        "jkbbccffflllf",
        "jkmmmcffaaccf",
        "jhmmmaffnaca.",
        "ophmmmafnaagq",
        ".rhfsmaftagr.",
        "..ruvtafggr..",
        "....w..fxr...",
    ], "ae59c22 bffe382 cfac846 d806034 e674a31 f8c4a10 g5a3516 h5f381b ia1714b j805642 k553211 lfff5c2 mbd7216 n985742 o6e4642 p4c2b1c q8f5f4d rbb7f68 s673c20 t714027 u956a43 v462816 wb2746d xc58b62", "");

    public static readonly Drawing Topaz5 = new(8, 15,
    [
        "....a.bcd....",
        "...efgbcdd...",
        "..hfibbcdd...",
        "..jikcbcjlmn.",
        "jjbmddcljliop",
        "bbdmdddjjmiop",
        "jjddddddjmiqp",
        "mljdrdddjkqs.",
        "hkmttddlmkop.",
        ".u.vkdddtfs..",
        "....u.dd.u...",
    ], "a674a31 bffe382 cfff5c2 dbd7216 e6e4642 f402510 ga1714b h956a43 i553211 jfac846 k5a3516 le59c22 m8c4a10 n806034 o462816 p80504e q4c2b1c r714027 sb2746d t7b452e ubb7f68 v61352b", "");

    public static Drawing[] Topaz => [Topaz0, Topaz1, Topaz2, Topaz3, Topaz4, Topaz5];

    // Emerald: four of a few small ones, two of a cluster.
    public static readonly Drawing Emerald0 = new(7, 22,
    [
        "...........abb.",
        "..........cdbe.",
        "...........befg",
        ".............h.",
        "...............",
        "...............",
        "...............",
        "...............",
        "...............",
        "..........i....",
        ".........jkg...",
        "........blmkg..",
        "........blnmdg.",
        "........bleedg.",
        "..i.....jdeeo..",
        ".ckg.....h.....",
        "ckbkg..........",
        ".bldg..........",
        "cdmfg..........",
        ".h.h...........",
    ], "a36614b b86eaa0 c4a5752 d173a32 e12784d f12372d g5a5f5d h858078 i324b41 j4a6b59 k0d3528 lc6fac8 m0c5239 n23a463 o7b8c79", "");

    public static readonly Drawing Emerald1 = new(2, 9,
    [
        ".aa..",
        "bcde.",
        ".eeff",
        ".efgf",
        "bhii.",
        ".j...",
    ], "a324b41 b4a5752 c0d3528 d173a32 e23a463 f48cb7c g86eaa0 h1e3d37 i0c5239 j858078", "");

    public static readonly Drawing Emerald2 = new(7, 13,
    [
        "...ab.......",
        "..cdef......",
        ".gccdh......",
        "ijckdh......",
        "ijkldh......",
        ".mnom.......",
        "..m......a..",
        "........ijpp",
        "........inqp",
        "........rsno",
        ".........tm.",
    ], "a324b41 b2f3938 c86eaa0 d12372d e182d2c f5c5058 g36614b h5a5f5d i4a5752 j0d3528 kc6fac8 l0c5239 m858078 n173a32 o577262 p48cb7c q12784d r4b474c s213133 t8e7578", "");

    public static readonly Drawing Emerald3 = new(5, 24,
    [
        "..a.......",
        ".bcdd.....",
        ".effd.....",
        "bghfe.....",
        ".ifjkl....",
        "....m.....",
        "..........",
        "..........",
        "..........",
        "..........",
        ".......a..",
        "......ngl.",
        "......odcl",
        "......odp.",
        "......oj..",
    ], "a324b41 b4a5752 c12372d d23a463 e36614b f86eaa0 g0d3528 h48cb7c i7b8c79 j0c5239 k173a32 l5a5f5d m858078 n4a6b59 oc6fac8 p12784d", "");

    public static readonly Drawing Emerald4 = new(7, 13,
    [
        "........aaa..",
        "....bc..aaa..",
        "...defgaaaa..",
        "...hheaihaa..",
        "..hhjkiiihal.",
        ".mhjikiiaklaa",
        "noekkiiaklhh.",
        "pqorkkakkakk.",
        "stuvwikkakkex",
        "syuzwakrrkeA.",
        ".BCDoEEzFeA..",
        "....GAHqqA...",
        "......GCC....",
    ], "a48cb7c b324b41 c2f3938 d4a6b59 e0d3528 f0d2720 g577262 h86eaa0 i23a463 jc6fac8 k0c5239 l12784d m36614b n4b474c o122a27 p4b3646 q121f21 r404f4e s4c2641 t12141c u1a2328 v4a474f w334846 x5a5f5d y1b1823 z2d373b A858078 Ba06077 C976a77 D322e39 E12372d F3a3e44 G8e7578 H182d2c", "");

    public static readonly Drawing Emerald5 = new(5, 17,
    [
        "...a.........",
        "..aaa........",
        "..aabc.d.....",
        "..aabccef....",
        "..abgfcgahhi.",
        "aahcfgghfahjk",
        "aabccggfhcjlm",
        ".bfccfghceln.",
        "ojcfccgcpqrs.",
        ".t.cupvgpqws.",
        "...xyqjcxzrs.",
        "....A.tBlrC..",
        "........nC...",
    ], "a86eaa0 bc6fac8 c0c5239 d324b41 e0d3528 f23a463 g12784d h48cb7c i36614b j12372d k5a5f5d l182d2c m5c5058 n8e7578 o4a5752 p334846 q3a3e44 r1a2328 s5f4154 t858078 u404f4e v173a30 w121f21 x29423e y2d373b z122a27 A322e39 B4a6b59 C976a77", "");

    public static Drawing[] Emerald => [Emerald0, Emerald1, Emerald2, Emerald3, Emerald4, Emerald5];

    // Aquamarine: four of a few small ones, two of a cluster.
    public static readonly Drawing Aquamarine0 = new(2, 9,
    [
        "..aa.",
        ".bccd",
        ".efgg",
        ".hieh",
        "jckk.",
        ".l...",
    ], "a3b4f5c b57707f c1c3f53 d647788 edcfff6 f35b2be ga6f1e6 h68d7d6 i145a76 j545b6d k1c849b l8f8393", "");

    public static readonly Drawing Aquamarine1 = new(6, 13,
    [
        ".aa........",
        "bccd.......",
        "efffd......",
        "ghgi.......",
        "ijgj.......",
        "eklj.......",
        ".m.......n.",
        "........gkh",
        "........hgj",
        ".........l.",
    ], "a353b4a b545b6d c1c3144 d636378 e57707f f224258 ga6f1e6 h35b2be i68d7d6 j1c849b k1c3f53 l145a76 m8f8393 n3b4f5c", "");

    public static readonly Drawing Aquamarine2 = new(4, 24,
    [
        ".a.......",
        "bcd......",
        "efgh.....",
        "ijkj.....",
        ".i.......",
        ".........",
        ".........",
        ".........",
        ".........",
        ".........",
        "......a..",
        ".....bcd.",
        ".....ele.",
        ".....ikkj",
        "......hh.",
    ], "a353b4a b57707f c1c3144 d647788 ea6f1e6 f123a49 gdcfff6 h145a76 i35b2be j1c849b k68d7d6 l163c4e", "");

    public static readonly Drawing Aquamarine3 = new(6, 23,
    [
        "..........aa.",
        ".........bcde",
        "..........fgh",
        "..........eie",
        ".............",
        ".............",
        ".............",
        ".............",
        ".............",
        ".............",
        "........jj...",
        ".......bkkla.",
        "......bdmmnnl",
        ".......iiiio.",
        ".......ghhio.",
        ".j....bcohoo.",
        "bpq...rsnq...",
        "tni....uv....",
        "iofo.........",
        ".go..........",
    ], "a3b4f5c b545b6d c123a49 d163c4e e1c849b fdcfff6 g35b2be h68d7d6 ia6f1e6 j353b4a k102b38 l636378 m224258 n1c3f53 o145a76 p152d3e q647788 r51495e s24344a t57707f u94778a v8f8393", "");

    public static readonly Drawing Aquamarine4 = new(6, 12,
    [
        "......abcd...",
        "..eacbfggd...",
        ".hifjbibgb...",
        "..bijjkckkcc.",
        ".ajkdbkckkdj.",
        "hikkddbckkck.",
        "hikdbdbcklkim",
        ".noipppklqrn.",
        "..nnqqlsrqtu.",
        "....vwhotxyz.",
        ".......nABB..",
    ], "a436671 b35b2be c68d7d6 d1c849b e3b4f5c f123a49 gdcfff6 h545b6d i163c4e ja6f1e6 k145a76 l374d66 m636378 n8f8393 o1c3f53 p44546f q3d425c r2d475f s0e3650 t152d3e u63536a v343048 w423853 x142131 y1c2537 z62425d A94778a B9a6b80", "");

    public static readonly Drawing Aquamarine5 = new(8, 15,
    [
        "...abbcd......",
        "...ebbffg.d...",
        "...eeaheibfjk.",
        "..blebhiehfmno",
        ".eepbllalhilq.",
        ".hhhbllahbab..",
        ".chlbllhhbah..",
        "rstuulluulhfj.",
        ".vnwxpyzzutso.",
        "..v.AtsBCsnDE.",
        ".....FvGHIIJ..",
        "........KJJ...",
    ], "a68d7d6 b35b2be c436671 d3b4f5c ea6f1e6 f123a49 g647788 h145a76 idcfff6 j636378 k353b4a l1c849b m1c3f53 n1c3144 o63536a p0e3650 q88919e r51495e s152d3e t163c4e u44546f v94778a w303b52 x374d66 y2d475f z4d4a66 A545b6d B343048 C54425f D142131 E62425d F8f8393 G4e374f H131524 I1c2537 J9a6b80 Ka06077", "");

    public static Drawing[] Aquamarine => [Aquamarine0, Aquamarine1, Aquamarine2, Aquamarine3, Aquamarine4, Aquamarine5];

    // Sapphire: four of a few small ones, two of a cluster.
    public static readonly Drawing Sapphire0 = new(7, 13,
    [
        "...a.......",
        "..bcd......",
        ".beefd.....",
        ".bgecd.....",
        ".egecd.....",
        "hiiij......",
        ".jjj.......",
        ".........bg",
        ".........eg",
    ], "a3d3c67 b6c9afa c182156 d655183 e2a49ba f1c235b g4270e4 h554878 i212660 j90719e", "");

    public static readonly Drawing Sapphire1 = new(4, 24,
    [
        ".a.......",
        "bcd......",
        "eefd.....",
        "gefhi....",
        "..jk.....",
        ".........",
        ".........",
        ".........",
        ".........",
        ".........",
        "......al.",
        ".....bcmi",
        ".....eefd",
        ".....nnfd",
        ".....ofj.",
        "......j..",
    ], "a3d3c67 b59568e c212660 d655183 e6c9afa f1c235b ga2c4ff h201f4d i644672 j90719e k956b91 l362f52 m191c47 n4270e4 o2a49ba", "");

    public static readonly Drawing Sapphire2 = new(7, 22,
    [
        "...........ab.",
        "..........cdef",
        "...........gh.",
        "..............",
        "..............",
        "..............",
        "..............",
        "..............",
        "..............",
        "..........i...",
        ".........cdj..",
        "........cdeef.",
        "........cklle.",
        "........cklef.",
        "..i.....mnkf..",
        ".cdj....opq...",
        "cdef.....r....",
        "ckes..........",
        ".gsh..........",
    ], "a454c80 bd6e8ff c554878 d182156 ea2c4ff f2a49ba g8a78ae h1b2c8c i3d3c67 j665d97 k212660 l6c9afa m523d66 n282353 o4f3153 p281d45 q90719e r9a6584 s4270e4", "");

    public static readonly Drawing Sapphire3 = new(2, 9,
    [
        ".a..",
        "bcdd",
        "bcef",
        "bcfg",
        "bcfg",
        ".h..",
    ], "a3d3c67 b554878 c212660 d4270e4 ea2c4ff f6c9afa g2a49ba h90719e", "");

    public static readonly Drawing Sapphire4 = new(7, 11,
    [
        "....a..bc....",
        "...deffbc.a..",
        "..gheffbijkl.",
        "..fcebfbijemn",
        "cffcjibcceopq",
        ".fifjfbiieopq",
        ".cfcrjfjjeosq",
        "dejtuvvvvmsw.",
        ".x.uymzAApBC.",
        "....DspEFBGC.",
        ".....wwDBHH..",
    ], "a3d3c67 ba2c4ff c2a49ba d554878 e1c235b f6c9afa g59568e h212660 i4270e4 j1b2c8c k182156 l655183 m191c47 n644672 o201f4d p171537 q633c61 r4a3b7c s1e193e t332e6c u413065 v3d3473 w9a6584 x90719e y291f45 z35295c A51386f B1d132e C623250 D4f3153 E36254e F111230 G1c0e1f Ha06077", "");

    public static readonly Drawing Sapphire5 = new(5, 15,
    [
        "....ab.......",
        "....abb.c....",
        "..c.aabbde.c.",
        ".fghahabdaadi",
        "jkgaahhabaal.",
        "jkgbaaahbllb.",
        "mnodbbhpallb.",
        "qrsktupdvpp..",
        "qwxnyzukAudi.",
        ".BBCnDksskE..",
        "....CmsxCF...",
        "......CB.....",
    ], "a6c9afa b2a49ba c3d3c67 d1c235b e665d97 f554878 g182156 h4270e4 i655183 j523d66 k191c47 la2c4ff m4f3153 n171537 o141941 p1b2c8c q4c2641 r150f27 s1e193e t4a3b7c u3d3473 v5a4686 w1c0e1f x1d132e y64467c z51386f A201f4d Ba06077 C9a6584 D563665 E90719e F956b91", "");

    public static Drawing[] Sapphire => [Sapphire0, Sapphire1, Sapphire2, Sapphire3, Sapphire4, Sapphire5];

    // Amethyst: four of a few small ones, two of a cluster.
    public static readonly Drawing Amethyst0 = new(5, 23,
    [
        "..a.......",
        ".abc......",
        "cdacd.....",
        "..........",
        "..........",
        "..........",
        "..........",
        "..........",
        "..........",
        ".......ee.",
        "......fghi",
        "......dbd.",
        ".....cccca",
        "......fjjk",
        ".......ll.",
    ], "a6229b4 bcfa2ff c8546dc daa70f6 e4f3065 f73458d g401c62 h2f1453 i774481 j39195d k804c95 la3649d", "");

    public static readonly Drawing Amethyst1 = new(6, 22,
    [
        "..........ab.",
        ".........acda",
        "..........bb.",
        ".............",
        ".............",
        ".............",
        ".............",
        ".............",
        ".............",
        ".........e...",
        "........fgh..",
        ".......ijdkd.",
        ".......acada.",
        "......dlalbdb",
        ".......dcbkl.",
        "..........m..",
        ".ad..........",
        "dadb.........",
        ".c...........",
    ], "acfa2ff b6229b4 c431a84 daa70f6 e4f3065 f683c77 g2f1453 h774481 i73458d j39195d k341658 l8546dc ma3649d", "");

    public static readonly Drawing Amethyst2 = new(2, 9,
    [
        "...a.",
        ".bcde",
        "fcfgh",
        "cgigg",
        ".jke.",
        "..l..",
    ], "a4f3065 b431a84 caa70f6 d2f1453 e804c95 fcfa2ff g6229b4 hecd4ff i8546dc j73458d k39195d la3649d", "");

    public static readonly Drawing Amethyst3 = new(7, 13,
    [
        "..aa........",
        ".bcde.......",
        "..fgg.......",
        "hffifg......",
        "hhfhji......",
        ".kcce.....a.",
        "..ll.....kde",
        ".........fgm",
        "........hhig",
        ".........kne",
        "..........l.",
    ], "a4f3065 b683c77 c39195d d2f1453 e804c95 fcfa2ff gaa70f6 h8546dc i6229b4 j431a84 k73458d la3649d mecd4ff n341658", "");

    public static readonly Drawing Amethyst4 = new(5, 11,
    [
        "...aaba......",
        "..cdefgh..a..",
        ".cdihggjjkgl.",
        "cdijhiiijkh..",
        ".kjiimijikh..",
        "jjmiijkjihijk",
        "ihmmmjhimnjj.",
        "imkonhipnqmm.",
        "..rstnppq....",
        "...uvsgw.....",
        ".....ux......",
    ], "a4f3065 b422751 c683c77 d2f1453 e39195d f31164b g341658 h8546dc iaa70f6 jcfa2ff k6229b4 l774481 m431a84 n552771 o401d62 p2a0f58 q622e7a r73458d s2a1246 t622f6e ua26390 v623064 w804c95 xa3649d", "");

    public static readonly Drawing Amethyst5 = new(8, 16,
    [
        "......a......",
        ".....bcdee...",
        "....fghhiijk.",
        "...lllggmfgnd",
        "...mffglmoggj",
        "...mlfpmqfof.",
        "ml.mlflqmpfqm",
        "fmfoofmpoplqp",
        ".oorsslfssoop",
        "....tuorvngw.",
        ".....xinyyz..",
        "......zABB...",
    ], "a351e3c b683c77 c1c0c2f d703e71 e4f3065 f8546dc g341658 h31164b i39195d j774481 k422751 laa70f6 mcfa2ff n2a1246 o431a84 p6229b4 qecd4ff r401d62 s4a2169 t552771 u2a0f58 v522663 w804c95 x73458d y2a133c za3649d Aa26390 Ba16183", "");

    public static Drawing[] Amethyst => [Amethyst0, Amethyst1, Amethyst2, Amethyst3, Amethyst4, Amethyst5];

    // Moonstone: four of a few small ones, two of a cluster.
    public static readonly Drawing Moonstone0 = new(7, 22,
    [
        "...........ab.",
        "...........cbb",
        "...........cb.",
        "..............",
        "..............",
        "..............",
        "..............",
        "..............",
        "..............",
        "..............",
        "..........a.d.",
        ".........acefg",
        "........aaceh.",
        "........aace..",
        ".......ijfaa..",
        "........kkfl..",
        "..cb......k...",
        ".acb..........",
        "ifa...........",
        ".k............",
    ], "abce2ff b8fc0fc ce2f6ff d555268 e6190e6 f384472 g7d6684 hab96b0 i6d5e7a j2f3f68 ka8879f l877b99", "");

    public static readonly Drawing Moonstone1 = new(2, 8,
    [
        ".aaa",
        ".bca",
        ".bca",
        "def.",
        ".g..",
    ], "a8fc0fc bbce2ff ce2f6ff d6d5e7a e384472 f877b99 ga8879f", "");

    public static readonly Drawing Moonstone2 = new(7, 12,
    [
        "..ab........",
        ".bcbb.......",
        ".acbb.......",
        "decbb.......",
        "fgha........",
        ".ij.........",
        ".........abb",
        ".........aa.",
    ], "abce2ff b8fc0fc ce2f6ff d6d5e7a e2f3f68 f624b67 g393861 h384472 ia57a92 ja8879f", "");

    public static readonly Drawing Moonstone3 = new(4, 23,
    [
        ".a......",
        "bcb.....",
        "dcb.....",
        ".d......",
        "........",
        "........",
        "........",
        "........",
        "........",
        "........",
        "......d.",
        ".....dcb",
        ".....dcb",
        "....efb.",
        ".....g..",
    ], "a6190e6 b8fc0fc ce2f6ff dbce2ff e6d5e7a f384472 ga8879f", "");

    public static readonly Drawing Moonstone4 = new(5, 12,
    [
        "......a.....",
        "....bcdef...",
        ".ghhhbijkef.",
        "ljhhhbiijmkn",
        ".hhhhbiiiome",
        ".hhhhbiboome",
        ".hhhhbiobome",
        "ljphhbioboq.",
        "rksthbiohh..",
        ".urkjhvjmw..",
        "...uxyzkx...",
        "......uu....",
    ], "a555268 be2f6ff c3a5cb8 d2f3f68 e7d6684 f463e53 g666b82 hbce2ff i6190e6 j33416d k30345a l6d5e7a m384472 n745573 o8fc0fc p545286 qab96b0 r624b67 s453e69 t4a4c7e ua57a92 v404877 w877b99 xa8879f y7b7490 z2a3155", "");

    public static readonly Drawing Moonstone5 = new(9, 15,
    [
        ".....a........",
        "....bcde......",
        "...bfcghggg.a.",
        "..bccgdhggggci",
        ".bcddgdhgggcjk",
        "lmnddddhgggco.",
        "lmchddddhggci.",
        ".phdddddhgqmk.",
        "....ggddhgqfk.",
        ".....rqscd.o..",
        "........o.....",
    ], "a555268 b6d5e7a c33416d dbce2ff e6190e6 f242e4e g8fc0fc he2f6ff i7d6684 j30345a k745573 l624b67 m2a3155 n2f3f68 oa8879f pab96b0 q4a4c7e r404877 s7b7490", "");

    public static Drawing[] Moonstone => [Moonstone0, Moonstone1, Moonstone2, Moonstone3, Moonstone4, Moonstone5];

    // The seven in the order of Gems.
    public static readonly Drawing[][] All = [Ruby, Topaz, Emerald, Aquamarine, Sapphire, Amethyst, Moonstone];

    // Their colours from dark to light, a row to each.
    public static readonly string[] Tones =
    [
        "#420a26 #6c0c30 #9a1138 #c81f42 #e83c50 #fb7070 #ffab9c #ffe8de",
        "#5c2a0c #8c4a10 #bd7216 #e59c22 #fac846 #ffe382 #fff5c2 #ffffff",
        "#08332a #0c5239 #12784d #23a463 #48cb7c #86eaa0 #c6fac8 #f4fff0",
        "#0e3650 #145a76 #1c849b #35b2be #68d7d6 #a6f1e6 #dcfff6 #ffffff",
        "#111a5c #1b2c8c #2a49ba #4270e4 #6c9afa #a2c4ff #d6e8ff #ffffff",
        "#2a0f58 #431a84 #6229b4 #8546dc #aa70f6 #cfa2ff #ecd4ff #ffffff",
        "#24377e #3a5cb8 #6190e6 #8fc0fc #bce2ff #e2f6ff #ffffff #ffffff",
    ];
}
