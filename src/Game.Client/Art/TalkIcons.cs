// Paints the small pictures of the windows at the tavern (TalkIcon.cs says what there is), as they were shown to the owner on 24 December 2026 (tools/mockups/little_talk.py). At most nine pixels broad and eight high.

using Engine.Graphics;

namespace Game.Art;

public static class TalkIcons
{
    public static PixelCanvas Paint(TalkIcon which) => which switch
    {
        TalkIcon.Say => Sprites.Sprite([".wwwwwww.", "wwwwwwwww", "wwdwdwdww", "wwwwwwwww", ".wwwwwww.", "..ww.....", ".ww......"], new Pal { { 'w', "#f6eedc" }, { 'd', "#6b6a8a" } }),
        TalkIcon.Mug => Sprites.Sprite([".wwwww...", "wwwwwww..", "wowwwowdd", "ooooooo.d", "ohoohoo.d", "ohoohoodd", "ohoohoo..", ".ooooo..."], new Pal { { 'w', "#fff8ec" }, { 'o', "#c07a3c" }, { 'h', "#e2a45c" }, { 'd', "#8a5230" } }),
        TalkIcon.Bed => Sprites.Sprite(["b........", "b........", "bwwb.....", "bwwbrrrr.", "bbbbrrRrb", "bbbbrRrrb", "b.......b"], new Pal { { 'b', "#8f5a34" }, { 'w', "#f6eedc" }, { 'r', "#cc4a4c" }, { 'R', "#f0a24e" } }),
        TalkIcon.Cheers => Sprites.Sprite(["..y...y..", "ww..y..ww", "www...www", "oow...woo", ".ooo.ooo.", ".oh...ho.", "..oo.oo..", "..o...o.."], new Pal { { 'w', "#fff8ec" }, { 'o', "#c07a3c" }, { 'h', "#e2a45c" }, { 'y', "#ffd95a" } }),
        TalkIcon.Coin => Sprites.Sprite(["..eeee..", ".eLyyye.", "eLyddyye", "eLydyyyo", "eyydyyyo", "eyyddyoo", ".eyyyoo.", "..eooo.."], new Pal { { 'e', "#b9762a" }, { 'L', "#fff2ae" }, { 'y', "#f6c648" }, { 'd', "#c88a2e" }, { 'o', "#d99a34" } }),
        TalkIcon.Sword => Sprites.Sprite([".......ww", "......wwv", ".....wwv.", "b...wwv..", ".b.wwv...", "..bbv....", ".hbb.....", "hh..b...."], new Pal { { 'w', "#f6f8ff" }, { 'v', "#8f92ad" }, { 'b', "#d9a23c" }, { 'h', "#82482e" } }),
        TalkIcon.Note => Sprites.Sprite(["...r.....", ".ppppppp.", ".pddddpp.", ".ppppppp.", ".pdddddp.", ".ppppppp.", ".pdddppq.", ".pppppqq."], new Pal { { 'r', "#d8483a" }, { 'p', "#f0e2bc" }, { 'd', "#9a7a54" }, { 'q', "#cdb27a" } }),
        TalkIcon.Door => Sprites.Sprite(["..oooooo.", "..oddddo.", "..oddddo.", "..oddddo.", "..odddyo.", "..oddddo.", "..oddddo.", "..oddddo."], new Pal { { 'o', "#d39a54" }, { 'd', "#82482e" }, { 'y', "#ffd95a" } }),
        TalkIcon.Back => Sprites.Sprite(["...w.....", "..ww.....", ".wwwwww..", "..ww..ww.", "...w...w.", ".......w.", "......ww.", "...www..."], new Pal { { 'w', "#cfc6da" } }),
        TalkIcon.Heart => Sprites.Sprite([".mm...mm.", "mLmm.mmmm", "mLmmmmmmd", "mmmmmmmmd", ".mmmmmmd.", "..mmmmd..", "...mmd...", "....d...."], new Pal { { 'L', "#ff9a8a" }, { 'm', "#e2574a" }, { 'd', "#98283c" } }),
        TalkIcon.Moon => Sprites.Sprite(["..yyy.", ".yyy..", "yyy...", "yyy...", ".yyy.y", "..yyy."], new Pal { { 'y', "#ffd95a" } }),
        TalkIcon.SmallCoin => Sprites.Sprite([".eLe.", "eLyyo", "eyydo", "eyddo", ".ooo."], new Pal { { 'e', "#e0a838" }, { 'L', "#fff2ae" }, { 'y', "#f6c648" }, { 'd', "#d99a34" }, { 'o', "#a8662a" } }),
        TalkIcon.Cup => Sprites.Sprite(["...w.....", "....w....", "...w.....", "ccccccc..", "cttttcccc", "cwccccc.c", ".cccccccc", "..cccc..."], new Pal { { 'w', "#e8e0ee" }, { 'c', "#f0e2cc" }, { 't', "#c0703a" } }),
        TalkIcon.Bowl => Sprites.Sprite(["..w...w..", "...w.w...", ".oGooRoo.", "oooRooGoo", "rrrrrrrrr", "rRrrrrrrd", ".rrrrrrd.", "..ddddd.."], new Pal { { 'w', "#e8e0ee" }, { 'o', "#e0964a" }, { 'G', "#6cae4a" }, { 'R', "#f0744a" }, { 'r', "#b84a40" }, { 'd', "#7c2c38" } }),
        TalkIcon.Slice => Sprites.Sprite([".......oo", ".....oooo", "...ooyooo", ".ooyoooyo", "ooooooooo", "ppppppppp", "cPpppPppp", "ccccccccc"], new Pal { { 'o', "#e6a850" }, { 'y', "#ffdc88" }, { 'p', "#8a3c74" }, { 'P', "#b85c98" }, { 'c', "#c07a3c" } }),
        TalkIcon.SmallHeart => Sprites.Sprite([".RR.RR.", "RWRRRRR", "RRRRRRd", ".RRRRd.", "..RRd..", "...d..."], new Pal { { 'R', "#e8504c" }, { 'W', "#ffb8a8" }, { 'd', "#a82c40" } }),
        TalkIcon.SmallHalf => Sprites.Sprite([".RR.oo.", "RWRoooo", "RRRoooo", ".RRooo.", "..Roo..", "...o..."], new Pal { { 'R', "#e8504c" }, { 'W', "#ffb8a8" }, { 'o', "#4a3a50" } }),
        TalkIcon.SmallEmpty => Sprites.Sprite([".oo.oo.", "ooooooo", "ooooooo", ".ooooo.", "..ooo..", "...o..."], new Pal { { 'o', "#4a3a50" } }),
        TalkIcon.Tick => Sprites.Sprite([".......G", "......GG", ".....GG.", "G...GG..", "GG.GG...", ".GGG....", "..G....."], new Pal { { 'G', "#4f8a34" } }),
        TalkIcon.Map => Sprites.Sprite(["pp.qq.pp.", "pppqqqppp", "pgpqqqprp", "ppgqqrppp", "pppgqqrpp", "pppqqqppp", ".pp.qq.pp"], new Pal { { 'p', "#ecd9a6" }, { 'q', "#cdb27a" }, { 'g', "#549a3f" }, { 'r', "#d8483a" } }),
        TalkIcon.Die => Sprites.Sprite([".wwwwww.", "wdwwwwdw", "wwwddwww", "wdwwwwdw", "cwwwwwwc", "csdssdsc", "cssddssc", ".cccccc."], new Pal { { 'w', "#fdf5e2" }, { 'd', "#43344d" }, { 'c', "#c4ad98" }, { 's', "#e0ccb0" } }),
        TalkIcon.Pegs => Sprites.Sprite([".l..l..l.", "lml.ml.ml", "mmd.md.md", ".md.md.md", ".d..d..d.", "ooooooooo", "ohohohoho", "ooooooooo"], new Pal { { 'l', "#8ff0dc" }, { 'm', "#2fae9e" }, { 'd', "#176a68" }, { 'o', "#b07d58" }, { 'h', "#56342e" } }),
        TalkIcon.Errand => Sprites.Sprite([".ggggggg.", "ggggRoggg", "ggggRoggg", "ggggRoggg", "ggggggggg", "ggggRoggg", ".ggggggg.", "..gg....."], new Pal { { 'g', "#f6eedc" }, { 'R', "#e8622a" }, { 'o', "#b23a22" } }),
        _ => throw new ArgumentOutOfRangeException(nameof(which)),
    };
}
