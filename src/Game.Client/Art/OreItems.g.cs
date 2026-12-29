// Written by tools/mockups/export_ores.py from the mock-ups the owner approved (28 December 2026). Never edited by hand: change the
// script and run it again. ItemArt.Ores.cs says what each is.

namespace Game.Art;

static class OreItems
{
    // Copper, tin, coal, iron and lodestone, as they were broken out of the rock.
    public static readonly Drawing Ores0 = new(7, 14,
    [
        "...aa.........",
        "...aaaa.......",
        "..aaaaaaa.....",
        "..aaaaaabb....",
        ".aaaaaaabb....",
        ".aaaaaaaac....",
        "dcaaaaaacc....",
        "ddccaaaaccbb..",
        "ddddccaccbbaa.",
        "ddddddccbbbbbc",
        "dddddddeabbbcc",
        ".ddddddedcbcff",
        "...ddddddccfff",
        ".....dd..cffff",
        "..........ee..",
    ], "aea8442 bf9a863 cfccf96 dcf6330 e81301b fab4521", "");

    public static readonly Drawing Ores1 = new(7, 14,
    [
        "...aa.........",
        "...aaaa.......",
        "..aaaaabb.....",
        "..aaaabbaa....",
        ".aaaabbaaa....",
        ".aaabbaaac....",
        "dcacaaaacc....",
        "ddccaaaaccbb..",
        "ddddccaccbbcc.",
        "ddddddccbbcccc",
        "dddddddeaccccf",
        ".ddddddedcccff",
        "...ddddedccfff",
        ".....dd..cffff",
        "..........ff..",
    ], "a9cbde1 bc0d8f0 ce1f0fc d7299c9 e394b7e f516fa5", "");

    public static readonly Drawing Ores2 = new(7, 13,
    [
        "...aaa........",
        "..aaaaa.......",
        "..aaaaab......",
        ".aaaaaabb.bb..",
        "ccaaaaaaabbb..",
        "acaaaaacdbbbb.",
        "aaccaaccdbbbb.",
        "aaaacacacabbce",
        "daaaaccccabcee",
        "dddaaabbccceee",
        "..eecabbceeeee",
        "....cbbbceeee.",
        "....dcbccee...",
        "....ddccc.....",
        ".....ddd......",
    ], "a424860 b5d6381 c8d96b7 d303648 e242a36", "");

    public static readonly Drawing Ores3 = new(7, 14,
    [
        "...aa.........",
        "...aaaa.......",
        "..aaaaaaa.....",
        "..aaaaaaaa....",
        ".aaabaaaaa....",
        ".aacbaaaad....",
        "edacbaaadf....",
        "eedabaaadfbb..",
        "eeeeddadfbbbb.",
        "eeeeeeddbbbbbd",
        "eeeeeeegabbbdh",
        ".eeeeeegedbdhh",
        "...eeeegeddhhh",
        ".....ee..fhhhh",
        "..........gg..",
    ], "a818da8 b9fabc3 c69728d dccd5e7 e784539 fb48469 g42272d h5a3330", "");

    public static readonly Drawing Ores4 = new(7, 18,
    [
        "....abc......",
        "..aabccc.....",
        ".aaabcccc....",
        "aaaabccccc...",
        "aaaabcccccc..",
        "aaaabcccccc..",
        ".aaabccccc...",
        "..aabcccc....",
        "...abcc......",
        "....bc.......",
        ".........bdd.",
        "........abddd",
        "........abddd",
        ".........bddd",
        "..........dd.",
    ], "a6978a5 b9cb1db c272d42 d3f4863", "");

    public static Drawing[] Ores => [Ores0, Ores1, Ores2, Ores3, Ores4];

    // A bar of iron, and one of steel.
    public static readonly Drawing Bars0 = new(8, 13,
    [
        "...aab..........",
        "...bccbb........",
        "..abdddcbb......",
        "..abccccccbb....",
        ".abbccccccccbb..",
        ".ccccccccccccbc.",
        "bcddccccccbbbbed",
        "ddddddccccbbbeee",
        "fdddddddccbbbeef",
        "..fdddddddccdee.",
        "....fddddddddef.",
        "......fdddddde..",
        "........fddddf..",
        "..........fff...",
    ], "ad2d5d8 babb1ba c848a96 d636372 e454551 f2d2d33", "");

    public static readonly Drawing Bars1 = new(8, 13,
    [
        "...aab..........",
        "...bccbb........",
        "..abdddcbb......",
        "..abccccccbb....",
        ".abbccccccccbb..",
        ".ccccccccccccbc.",
        "bcddccccccbbbbed",
        "ddddddccccbbbeee",
        "fdddddddccbbbeef",
        "..fdddddddccdee.",
        "....fddddddddef.",
        "......fdddddde..",
        "........fddddf..",
        "..........fff...",
    ], "ae1f3f9 bb4cfe7 c84a5c6 d5a789c e394e6f f27334b", "");

    public static Drawing[] Bars => [Bars0, Bars1];

    // Ruby, topaz, emerald, aquamarine, sapphire, amethyst and moonstone.
    public static readonly Drawing Gems0 = new(-3, -3,
    [
        "..aaaaab..",
        ".accaabbb.",
        "aacaaaabbb",
        "aaaaaaddbe",
        "aaaaadddee",
        "aaaaddddee",
        "abadddddfe",
        "bbbddddfff",
        ".bbbeefff.",
        "..beeeef..",
    ], "affa0a6 bc8324e cfff0ee dec6276 e8a1c3a f55122b", "");

    public static readonly Drawing Gems1 = new(-2, -3,
    [
        "..aaaaaaab..",
        "..accaaabb..",
        ".aacaaaabbb.",
        ".aaaaaaddbb.",
        "aaaaaadddbbb",
        "dddaaddddeee",
        ".ddadddddee.",
        ".dddddddeee.",
        "..ddffffee..",
        "..dffffffe..",
    ], "affe08a bd8962a cfffbe6 df6be4a e5a3210 f9a601a", "");

    public static readonly Drawing Gems2 = new(-3, -2,
    [
        "...aaaa...",
        "..aaaabb..",
        ".accaabbb.",
        "aacaaadbbb",
        "aaaaaaddee",
        "aaaaadddee",
        "aaaaddddee",
        "aaadddddee",
        "bbbddddfff",
        ".bbbeefff.",
        "..bbeeff..",
        "...eeee...",
    ], "aacf4b8 b30a866 cf0fff2 d64d68e e1a7448 f0e4030", "");

    public static readonly Drawing Gems3 = new(-3, -2,
    [
        "...aaab...",
        "...aaab...",
        "..ccaabb..",
        ".acaaabbb.",
        ".aaaaadbe.",
        "aaaaadddee",
        "aaaaddddee",
        "aaadddddee",
        "bbbddddfff",
        ".bbbeefff.",
        "..beeeef..",
        "..beeeef..",
    ], "abcf8ec b36b0bc cf4fffe d76dcd8 e1c7c90 f104454", "");

    public static readonly Drawing Gems4 = new(-2, -2,
    [
        "....aaab....",
        "..aaaaabbb..",
        ".aaccaabbdd.",
        ".aacaaaaddd.",
        "aaaaaaabbddd",
        "aaaaaabbbeee",
        "aaaaabbbbeee",
        "bbbabbbbbfff",
        ".bbbbbbbfff.",
        ".bbeeeeffff.",
        "..eeeeefff..",
        "....eeef....",
    ], "abedaff b7eaaf6 cf6faff d4278dc e2648a8 f17256d", "");

    public static readonly Drawing Gems5 = new(-2, -2,
    [
        ".....ab.....",
        "...aaabbb...",
        "..accabbbb..",
        "aaacaaaabbbb",
        "baaaaaabbbbd",
        "bbbaaabbbddd",
        ".bbaabbbbdd.",
        ".bbabbbbbdd.",
        ".bbbbbbbddd.",
        "..bddddddd..",
        "..bddddddd..",
    ], "ae0c0ff bb888ec cfcf6ff d5e2e98", "");

    public static readonly Drawing Gems6 = new(-2, -3,
    [
        "...aaaaab...",
        ".aacccaaabb.",
        "acdddaaaaaab",
        "acdddaaaaabe",
        "aaaaaaaabbbe",
        "baaaaaabbbbe",
        "baaaabbbbaae",
        "baabbbbaaaef",
        ".bebbbbabff.",
        "...eeeeff...",
    ], "ad8e0f0 bb2b8d2 cf2f8ff dffffff e8688aa f56567a", "");

    public static Drawing[] Gems => [Gems0, Gems1, Gems2, Gems3, Gems4, Gems5, Gems6];
}
