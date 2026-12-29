// Written by tools/mockups/gearbag.py: what is worn of copper and of bronze as it lies in the bag, each piece as it is sculpted, by itself (decision 0196). Never edited by hand. ItemArt.cs is the hub.

using Engine.Graphics;

namespace Game.Art;

public static partial class ItemArt
{
    internal static PixelCanvas LampCap() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        ".......mj.......",
        ".....jjpmee.....",
        "...mmmjpmjjje...",
        "...mpmmmjjjje...",
        "..mpppjoohjjje..",
        "..mpppooonjjhe..",
        ".jmmmjorrkehhhd.",
        ".fmmmnrrqqgehea.",
        ".lllmfnqqgbeffa.",
        ".flllliggccfffb.",
        "...fffffccccb...",
        "................",
        "................",
    ], new Pal { { 'a', "#2e1a24" }, { 'b', "#4a2a2c" }, { 'c', "#6c4034" }, { 'd', "#7a2f38" }, { 'e', "#a8462f" }, { 'f', "#8c5a40" }, { 'g', "#bd7d2c" }, { 'h', "#d0693a" }, { 'i', "#ac7a54" }, { 'j', "#ec8d4c" }, { 'k', "#e6ad3c" }, { 'l', "#c89c74" }, { 'm', "#fbb478" }, { 'n', "#fcd35c" }, { 'o', "#fff098" }, { 'p', "#ffe0a8" }, { 'q', "#fffbe6" }, { 'r', "#ffffff" } });

    internal static PixelCanvas CandleHat() => Sprites.Sprite(
    [
        "................",
        "........h.......",
        ".......nh.......",
        ".......ns.......",
        ".......ms.......",
        ".......rq.......",
        ".......rq.......",
        "......rrro......",
        ".....rrrrrk.....",
        "....llllrrid....",
        "...llpllltidd...",
        "...glppllliib...",
        "..cgjjjjjjgeba..",
        ".fffffddddddddc.",
        ".dllliiiiiiiffc.",
        ".ddiiiiiifffffa.",
    ], new Pal { { 'a', "#4a1c28" }, { 'b', "#6c4034" }, { 'c', "#7a2f38" }, { 'd', "#a8462f" }, { 'e', "#8c5a40" }, { 'f', "#d0693a" }, { 'g', "#ac7a54" }, { 'h', "#ff8c34" }, { 'i', "#ec8d4c" }, { 'j', "#c89c74" }, { 'k', "#c8b49c" }, { 'l', "#fbb478" }, { 'm', "#ffd45c" }, { 'n', "#ffe88c" }, { 'o', "#e4d6bc" }, { 'p', "#ffe0a8" }, { 'q', "#f4ead6" }, { 'r', "#fcf6e8" }, { 's', "#fffaf4" }, { 't', "#fffcf4" } });

    internal static PixelCanvas MoleCap() => Sprites.Sprite(
    [
        "................",
        "................",
        "................",
        ".....mmmmmi.....",
        "....mmmmmmki....",
        ".kkmmmmmmmkkiig.",
        ".kkmmmmmmkkkiig.",
        ".gkmmoommmkiigc.",
        "..mmbboomkbbig..",
        ".hmmkmookkigggd.",
        ".hllkmmqpiifhha.",
        ".hjjjhkqpgddeea.",
        ".....einnfa.....",
        "................",
        "................",
        "................",
    ], new Pal { { 'a', "#2e1a24" }, { 'b', "#3a1820" }, { 'c', "#4a1c28" }, { 'd', "#4a2a2c" }, { 'e', "#6c4034" }, { 'f', "#7a2f38" }, { 'g', "#a8462f" }, { 'h', "#8c5a40" }, { 'i', "#d0693a" }, { 'j', "#ac7a54" }, { 'k', "#ec8d4c" }, { 'l', "#c89c74" }, { 'm', "#fbb478" }, { 'n', "#fcc6c0" }, { 'o', "#ffe0a8" }, { 'p', "#ffe0d8" }, { 'q', "#fff2ec" } });

    internal static PixelCanvas LampJacket() => Sprites.Sprite(
    [
        "................",
        "....jhbbbbhf....",
        "..ikkibaabiigg..",
        ".ikkkiaahiigggc.",
        "ikkkiihaffiigggd",
        "giiiighhalggggdd",
        "jhhhchhhlafcffcc",
        "bahc.hhhhaf.cfba",
        "....beeemeeb....",
        "....beemmmeb....",
        "....hhhhcfff....",
        "...jhhhhcffffc..",
        "...jhhhhcffffc..",
        "...jhhhfcfffcc..",
        "...fffffcccccc..",
        "................",
    ], new Pal { { 'a', "#4a2a2c" }, { 'b', "#6c4034" }, { 'c', "#7c4a33" }, { 'd', "#a8462f" }, { 'e', "#8c5a40" }, { 'f', "#a0683f" }, { 'g', "#d0693a" }, { 'h', "#bf8a54" }, { 'i', "#ec8d4c" }, { 'j', "#d8ae78" }, { 'k', "#fbb478" }, { 'l', "#ffd766" }, { 'm', "#ffeb98" } });

    internal static PixelCanvas QuiltedJacket() => Sprites.Sprite(
    [
        "................",
        "....hgeeeegd....",
        "..hhggebbeffdd..",
        ".fhggfgeedfffdd.",
        "hhgggggeeffffffd",
        "hggfgggebbfdffdd",
        "hgggdgggeefdffdd",
        "ebgd.fgggef.ddeb",
        "....acccicca....",
        "....acciiica....",
        "....ggggdfff....",
        "...hgfggddfffd..",
        "...hggggdffffd..",
        "...fgggddffddd..",
        "...fffffdddddd..",
        "................",
    ], new Pal { { 'a', "#6c4034" }, { 'b', "#a8462f" }, { 'c', "#8c5a40" }, { 'd', "#b07c44" }, { 'e', "#d0693a" }, { 'f', "#d2a052" }, { 'g', "#e9c06a" }, { 'h', "#f6d98e" }, { 'i', "#ffeb98" } });

    internal static PixelCanvas DiggersApron() => Sprites.Sprite(
    [
        "................",
        "....ljffffjh....",
        "..lljdfccfdhee..",
        ".lljjdjffhdhhhe.",
        "lljjjgiigddhhhhe",
        "ljjjjiiigddhhhee",
        "ljjjeiiggddehhee",
        "fcje.igggdd.ehfc",
        "....aiigmdda....",
        "....aggmmdda....",
        "....iiigdddb....",
        "...iiiggdddb....",
        "...iikgkdkdb....",
        "...iggggddbb....",
        "...dddddbbbb....",
        "................",
    ], new Pal { { 'a', "#4a2a2c" }, { 'b', "#57322f" }, { 'c', "#6c4034" }, { 'd', "#7c4a33" }, { 'e', "#505874" }, { 'f', "#8c5a40" }, { 'g', "#a0683f" }, { 'h', "#6c7690" }, { 'i', "#bf8a54" }, { 'j', "#8c98ac" }, { 'k', "#fbb478" }, { 'l', "#b0bac6" }, { 'm', "#ffeb98" } });

    internal static PixelCanvas CopperBoots() => Sprites.Sprite(
    [
        "................",
        "...pppj..pppj...",
        "..ppppnjnpppnh..",
        "..ppppnjnpppnh..",
        "..pppnjjnpppnh..",
        "..npnnjhhnnnhh..",
        "..nnojhhhnnohh..",
        "..jroohdhjroob..",
        ".ioookkddoookkc.",
        ".mmllkgggmllkge.",
        ".mqqmiggimmmiie.",
        ".mqrooggimrroie.",
        ".grroolcerroola.",
        "..oooof..oookk..",
        "..kkfff..kkkkf..",
        "....f......f....",
    ], new Pal { { 'a', "#2c1a26" }, { 'b', "#28283e" }, { 'c', "#43282c" }, { 'd', "#3a3e58" }, { 'e', "#5f3c36" }, { 'f', "#7a2f38" }, { 'g', "#7f5644" }, { 'h', "#505874" }, { 'i', "#a07458" }, { 'j', "#6c7690" }, { 'k', "#d0693a" }, { 'l', "#ec8d4c" }, { 'm', "#c09876" }, { 'n', "#8c98ac" }, { 'o', "#fbb478" }, { 'p', "#b0bac6" }, { 'q', "#dfc09c" }, { 'r', "#ffe0a8" } });

    internal static PixelCanvas CrestedHelmet() => Sprites.Sprite(
    [
        "................",
        ".......ec.......",
        ".......ge.......",
        ".......ge.......",
        ".......ge.......",
        "......fgea......",
        ".....hfgeba.....",
        "....hhhgebdb....",
        "....hhheebdb....",
        "...hhhhhddddb...",
        "...hhhhhffddb...",
        "...hffffddddb...",
        "...fd......dd...",
        "...fd......fd...",
        "...dd......fb...",
        "....b......b....",
    ], new Pal { { 'a', "#5a3b24" }, { 'b', "#84592a" }, { 'c', "#d8423e" }, { 'd', "#ad7d34" }, { 'e', "#f0664c" }, { 'f', "#cfa04a" }, { 'g', "#fa9468" }, { 'h', "#ecc872" } });

    internal static PixelCanvas OwlHelmet() => Sprites.Sprite(
    [
        "................",
        "................",
        ".k............k.",
        ".kk..........mk.",
        ".kkm...ii...mmg.",
        "..mmmmmmmkmmmm..",
        "..mmmkkmmkmmmm..",
        "..kkkiikkkkkbb..",
        "..kinnpppmnnee..",
        "..kndqnppndqne..",
        ".iknddnpmnddngb.",
        ".ikmnnmoomnnkgb.",
        ".jkkkkkolkkkkec.",
        ".hjjhiioliiccca.",
        "...hhhhfcccca...",
        "................",
    ], new Pal { { 'a', "#2e1a24" }, { 'b', "#33221e" }, { 'c', "#4a2a2c" }, { 'd', "#2a2a4e" }, { 'e', "#5a3b24" }, { 'f', "#6c4034" }, { 'g', "#84592a" }, { 'h', "#8c5a40" }, { 'i', "#ad7d34" }, { 'j', "#ac7a54" }, { 'k', "#cfa04a" }, { 'l', "#ffba5c" }, { 'm', "#ecc872" }, { 'n', "#ffd45c" }, { 'o', "#ffd68a" }, { 'p', "#fbeba8" }, { 'q', "#fffaf4" } });

    internal static PixelCanvas WatchHat() => Sprites.Sprite(
    [
        "................",
        "................",
        "...k............",
        "..nk............",
        "..nk............",
        "..nk............",
        "..nk.hjjjjf.....",
        "..mmhjljjjhd....",
        "..kmhjljjjhd....",
        "...mjjjjjhhfc...",
        "...giiigggeec...",
        ".ffdegggeeccbbb.",
        ".fjjjhhhhhhhhdd.",
        ".fhhjjjhhhhhdda.",
        "....ffffffbb....",
        "................",
    ], new Pal { { 'a', "#33221e" }, { 'b', "#5a3b24" }, { 'c', "#446040" }, { 'd', "#84592a" }, { 'e', "#5f7e50" }, { 'f', "#ad7d34" }, { 'g', "#80a064" }, { 'h', "#cfa04a" }, { 'i', "#a6c27e" }, { 'j', "#ecc872" }, { 'k', "#d6c8b6" }, { 'l', "#fbeba8" }, { 'm', "#ece2d2" }, { 'n', "#fdf8ec" } });

    internal static PixelCanvas Breastplate() => Sprites.Sprite(
    [
        "................",
        "....mkbbbbki....",
        "..mmkjlljjgiff..",
        ".mmkjolljjggiif.",
        "mmkkjlljjjgdiiif",
        "mkkkjljjgjgdiiff",
        "mkkkjjjjggddiiff",
        "jgkfdjjgggddfijg",
        "....adjjgdda....",
        "....ceennnec....",
        "....chhchhch....",
        "...chhchhchh....",
        "...chhchhchh....",
        "...hhchhchhc....",
        "...k.k.i.f.f....",
        "................",
    ], new Pal { { 'a', "#5a3b24" }, { 'b', "#27387a" }, { 'c', "#6c4034" }, { 'd', "#84592a" }, { 'e', "#8c5a40" }, { 'f', "#3452a4" }, { 'g', "#ad7d34" }, { 'h', "#ac7a54" }, { 'i', "#4a72c6" }, { 'j', "#cfa04a" }, { 'k', "#6a98de" }, { 'l', "#ecc872" }, { 'm', "#98c0f0" }, { 'n', "#ffeb98" }, { 'o', "#fbeba8" } });

    internal static PixelCanvas FeatherMail() => Sprites.Sprite(
    [
        "................",
        "....jhhhfffd....",
        "..eiejjhhfdebb..",
        ".eiigeghfdebebb.",
        "eiigegejhdbebebb",
        "iegigeghhdebebbb",
        "egegbgeghdbbbebb",
        "hfgb.egehde.bbhf",
        "....accchdca....",
        "....acckfdca....",
        "....egegbebe....",
        "...eiegebbebeb..",
        "...iegegbebebb..",
        "...egegbbbebbb..",
        "...g.g.g.b.b.b..",
        "................",
    ], new Pal { { 'a', "#6c4034" }, { 'b', "#84592a" }, { 'c', "#8c5a40" }, { 'd', "#3452a4" }, { 'e', "#ad7d34" }, { 'f', "#4a72c6" }, { 'g', "#cfa04a" }, { 'h', "#6a98de" }, { 'i', "#ecc872" }, { 'j', "#98c0f0" }, { 'k', "#ffeb98" } });

    internal static PixelCanvas WatchCoat() => Sprites.Sprite(
    [
        "................",
        "....iggggggb....",
        "..jjhiggggbfdd..",
        ".jjhhhiggbffffd.",
        "jjhhhhhgbffffffd",
        "jhhhhhlfdkffffdd",
        "jhhhdhhfdefdffdd",
        "echd.hlfdkf.dfec",
        "....ceeemeec....",
        "....ceemmmec....",
        "....hhhfdfff....",
        "...jhhlfdkfffd..",
        "...jhhhfdffffd..",
        "..jjhhlfdkffdd..",
        "..jhhhf..dddda..",
        "..ffffd..aaaaa..",
    ], new Pal { { 'a', "#2e4430" }, { 'b', "#7c1e38" }, { 'c', "#6c4034" }, { 'd', "#446040" }, { 'e', "#8c5a40" }, { 'f', "#5f7e50" }, { 'g', "#d8423e" }, { 'h', "#80a064" }, { 'i', "#f0664c" }, { 'j', "#a6c27e" }, { 'k', "#f6b440" }, { 'l', "#ffd766" }, { 'm', "#ffeb98" } });

    internal static PixelCanvas BronzeGreaves() => Sprites.Sprite(
    [
        "................",
        "...jjf....jjf...",
        "..jjjjf..jjjhd..",
        "..jjjjfffjjjhd..",
        "..jjjhfdfjjjhd..",
        ".fjjjhfdfhjhhbb.",
        ".dmmkidbbhmmiia.",
        ".kkkkie..kkkige.",
        ".ikkige..ikkige.",
        ".fiiigc..iiigga.",
        ".jiiggddfjiiggd.",
        ".jljjhfdfjljjhd.",
        ".jlljhfddllljhd.",
        ".jlljhb..llljhd.",
        ".fjjjbb..fjjjbb.",
        "..ffbb....ffbb..",
    ], new Pal { { 'a', "#2e1a24" }, { 'b', "#4a2a2c" }, { 'c', "#5a3b24" }, { 'd', "#6c4034" }, { 'e', "#84592a" }, { 'f', "#8c5a40" }, { 'g', "#ad7d34" }, { 'h', "#ac7a54" }, { 'i', "#cfa04a" }, { 'j', "#c89c74" }, { 'k', "#ecc872" }, { 'l', "#e2c4a0" }, { 'm', "#fbeba8" } });
}
