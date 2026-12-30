// Written by tools/mockups/export_relics.py from relicbits.py. Never edited by hand: change that and run it again. RelicPictures.cs says what each is.

namespace Game.Art;

static class RelicDrawings
{
    // Teeth of rock.
    public static readonly Drawing Fangs0 = new(9, 26,
    [
        "............a.....",
        "...........ba.....",
        ".........bbcdd....",
        ".........bcced....",
        "........bccced....",
        ".........bccdd....",
        "........bccedd....",
        "........bccedd....",
        "......bbcceeedd...",
        "......bcfceeedd...",
        "......bcfeeeeed...",
        ".....bccfeeeeed...",
        ".....bcceefeeed...",
        "....bbcceegeeed...",
        "....bcccegeeeedd..",
        "....bcceeeeeeeddc.",
        ".b.bbccegeeeeeddah",
        ".bdbccceegeeeedddh",
        "bcebccceeeieeedddh",
        "bcebcceeeeieeeddh.",
        "bcbcccceeieeeeedh.",
        ".bbcccceeejeekedh.",
        ".bllccceeejjejedhh",
        ".kllllkklejkekeddh",
        "kkllllklllkjekjkjj",
        "lllkllllklkkkkkkjj",
    ], "a9a95ab befebf4 cc4bfcf d57506b e75708a f4fc8a8 g9cf9d2 h3f3a51 if6fff9 j528a36 k82be46 lc4ec66", "fgi");

    public static readonly Drawing Fangs1 = new(8, 22,
    [
        "...a............",
        "...ab...........",
        "..aaab..........",
        "...acd..........",
        "...acdd.........",
        "...accd.........",
        "..acccefd.......",
        "..accccfd.......",
        "..accccefd......",
        "..acccceeg......",
        "..acccceegd.....",
        "..acccceeed....c",
        "..acccegeedh..ch",
        "..acccegeedh.cch",
        "acaccceeiddhhcc.",
        "acaccceedidhhch.",
        ".aacceeddiddhbh.",
        ".jakkjdjjdkdhhlk",
        ".jajjkdkjdldddlk",
        "kjjjjkkjklkdklkl",
        "kjjjjkjjjkllklkl",
        "jjkjjjjkjkkkkkkl",
    ], "aefebf4 b9a95ab cc4bfcf d57506b e75708a f4fc8a8 g9cf9d2 h3f3a51 if6fff9 jc4ec66 k82be46 l528a36", "fgi");

    public static readonly Drawing Fangs2 = new(10, 30,
    [
        ".......ab...........",
        ".......ab...........",
        ".......acc..........",
        "......adee..........",
        "......adfee.........",
        "......adffe.........",
        "......addfcc........",
        ".....aaddecc........",
        ".....adddeec........",
        ".....addddeee.......",
        ".....adddgffe.......",
        "....addddgfffe......",
        "....adddddfffee.....",
        "...aaddddddgfee.....",
        "...aaddddddgffe.....",
        "...adddddgdfffee....",
        "...adddddgdfffee..d.",
        "...addddddhfffec..c.",
        ".a.addddddfhffec.dc.",
        ".aeaddddddfffeeccdc.",
        ".aaaddddddhfeeecebc.",
        ".aaadddddhfeeeefebc.",
        ".aaddddddieeeeffebc.",
        ".aaddddddeieefffeec.",
        ".aadddddeeeiffffeec.",
        ".aadddddeeefffffeec.",
        ".ajkdddeejkflffjfel.",
        ".ajkdddeekjfjlflfejc",
        ".ajkdddefkkflljlfelc",
        "kkkkjkkkkjkjjjjjjllj",
    ], "aefebf4 b9a95ab c3f3a51 dc4bfcf e57506b f75708a g4fc8a8 h9cf9d2 if6fff9 j82be46 kc4ec66 l528a36", "ghi");

    public static readonly Drawing Fangs3 = new(7, 18,
    [
        ".........a.....",
        "........aa.....",
        ".......bcdd....",
        "......becdd....",
        "......feccc....",
        ".....bgechc....",
        ".....bbghcc....",
        ".....beehcc....",
        "....bbeeghc....",
        "...beeeghhhc..h",
        "...beeieehhc.dd",
        "a.bbeeieehhdedd",
        "ccbeeeeiehcdddd",
        "bhbeeeejhccdddd",
        "bjbeeekjcccdcl.",
        "jjjekejkccccck.",
        "jjjjkejjkclhlk.",
        "jkjjjjkjkkkkkk.",
    ], "a9a95ab befebf4 c57506b d3f3a51 ec4bfcf f4fc8a8 g9cf9d2 h75708a if6fff9 jc4ec66 k82be46 l528a36", "fgi");

    public static Drawing[] Fangs => [Fangs0, Fangs1, Fangs2, Fangs3];

    // A feather, its point to the right.
    public static readonly Drawing Feathers0 = new(7, 3,
    [
        "....abbbba....",
        "..abbaaaabba..",
        "cdbaaaaaaaabbe",
        "cfffffffffffde",
        ".ghiihiihiihj.",
        "..kiikiikiik..",
        "...kkkkkkk....",
    ], "a7469bd ba59ae2 cf4ecfa dcdc2e6 e9aaaff ffbf6ff g827a9e h544c94 i403973 j5c70f0 k312a58", "ej");

    public static Drawing[] Feathers => [Feathers0];

    // A lump of jelly: round, on its way up, and as it comes down.
    public static readonly Drawing Jellies0 = new(5, 5,
    [
        "....abb....",
        "..abccbba..",
        ".abccbbada.",
        ".abbbaadde.",
        "abbaaddddee",
        "aaaaddddeef",
        "addddddeeef",
        ".dddddeeef.",
        ".edddeeeff.",
        "..feeefff..",
    ], "aa6e462 bdaf996 cfdfff2 d79c84e e4fa44c f387c46", "");

    public static readonly Drawing Jellies1 = new(4, 6,
    [
        "...abb...",
        "..abcba..",
        "..bccba..",
        ".abcbbad.",
        ".abbaade.",
        ".abaadde.",
        "aaaadddee",
        "adadddeef",
        "adddddeef",
        ".ddddeef.",
        ".eddeeef.",
        "..feeff..",
    ], "aa6e462 bdaf996 cfdfff2 d79c84e e4fa44c f387c46", "");

    public static readonly Drawing Jellies2 = new(7, 4,
    [
        "....aabbbb....",
        "..aabcccbbaa..",
        ".abbccbbbaadd.",
        "abbbbbaaaaddee",
        "aaaaaddddddeef",
        "dddddddddeeeef",
        ".eedddeeeeeff.",
        "...ffffffff...",
    ], "aa6e462 bdaf996 cfdfff2 d79c84e e4fa44c f387c46", "");

    public static Drawing[] Jellies => [Jellies0, Jellies1, Jellies2];

    // Splinters, their points to the right.
    public static readonly Drawing Splinters0 = new(4, 2,
    [
        ".abbba..",
        "accccbba",
        "dedddccb",
        ".feeed..",
    ], "af8e0ff bffffff cdea8fa db276e8 e8450c4 f5c3694", "abc");

    public static readonly Drawing Splinters1 = new(3, 2,
    [
        ".abba..",
        "accccba",
        "dedddc.",
        "..eed..",
    ], "ae2fdff bffffff c9ae8f8 d56b2e2 e3c74b8", "abc");

    public static Drawing[] Splinters => [Splinters0, Splinters1];

    // A star, and as it twinkles.
    public static readonly Drawing Stars0 = new(6, 6,
    [
        "......a......",
        "......a......",
        ".....aab.....",
        ".....acb.....",
        "aaaaacccbbbbd",
        ".abcccccccbd.",
        "..bccccccbd..",
        "...ccccccd...",
        "..accccccbd..",
        "..accbbccbd..",
        ".abbd..dbbbd.",
        ".bd......dde.",
    ], "afff8cc bffe08a cffffff df2b45a ec87a3a", "abcde");

    public static readonly Drawing Stars1 = new(6, 6,
    [
        "......a......",
        "......b......",
        ".....abc.....",
        ".....bbb.....",
        ".aaabbbbbccd.",
        "abbbbbbbbbbbd",
        "..cbbbbbbcd..",
        "...bbbbbbd...",
        "..abbbbbbcd..",
        ".abbbccbbbcd.",
        ".bcd....dcbd.",
        "ad........dd.",
    ], "afff8cc bffffff cffe08a df2b45a", "abcd");

    public static Drawing[] Stars => [Stars0, Stars1];
}
