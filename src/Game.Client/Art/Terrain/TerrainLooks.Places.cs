// The grounds of the small places (milestone 31; TerrainLooks.cs is the hub): a field that has been turned; the grass of a place nobody comes to, grey and blue under a low sky, and the earth in it; grass late in the year, and the leaves under the trees there.

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    static IEnumerable<KeyValuePair<ushort, GroundLook>> PlaceGrounds() =>
    [
        new(Tiles.Furrows, Plain(PlainHand.Ploughed, 0xB110,
            Tones("#5b3f34", "#6f4e3e", "#82604b", "#967258", "#ab8768"), Tones("#523931", "#64473a", "#765746", "#886751", "#9c7a60"), Tones("#65473a", "#795746", "#8d6a53", "#a17d61", "#b69272"),
            "#5e4236", "#4a332c", "#352524",
            Things(new Pal { { 'a', Rgba.Hex("#c8b49c") }, { 'b', Rgba.Hex("#9c8674") }, { 'c', Rgba.Hex("#4e3830") }, { 'g', Rgba.Hex("#7c9a48") }, { 'h', Rgba.Hex("#577a3c") } }, ["ab.", "bbc", ".cc"], ["g.g.", "hgh.", ".h.."], [".ab", "abc"]))),
        new(Tiles.PaleGrass, Grass([], 0) is var grey ? grey with
        {
            Tones = Tones("#566f5c", "#627c66", "#6f8a71", "#80997e"), Edge = Rgba.Hex("#506957"), Shadow = Rgba.Hex("#3f5750"), DeepShadow = Rgba.Hex("#2e4244"),
            Tile = grey.Tile! with { Ramp = Tones("#5c7661", "#68836b", "#758f75", "#859d81", "#9ab192"), Details = PaleDetails, DetailsOneIn = 12 },
            Skirt = Tones("#4c6455", "#5f7964", "#78917a", "#9ab192"),
        } : grey),
        new(Tiles.PaleEarth, Plain(PlainHand.Clods, 0xB120,
            Tones("#5d5552", "#6a615c", "#776d67", "#857a72", "#968a80"), Tones("#534c4b", "#5f5754", "#6b625e", "#786e68", "#887c74"), Tones("#67605b", "#756c66", "#827871", "#90857c", "#a1958a"),
            "#575050", "#464143", "#33303a",
            Things(new Pal { { 'a', Rgba.Hex("#b4b0ae") }, { 'b', Rgba.Hex("#8c8888") }, { 'c', Rgba.Hex("#54505a") }, { 'd', Rgba.Hex("#46424c") } }, ["ab..", "bc.a", ".d.b"], [".ab", "abc", ".cd"]))),
        new(Tiles.AutumnGrass, Grass([], 0) is var late ? late with
        {
            Tones = Tones("#7c7c34", "#8b893b", "#9a9743", "#aca850"), Edge = Rgba.Hex("#747430"), Shadow = Rgba.Hex("#5d5c30"), DeepShadow = Rgba.Hex("#46422c"),
            Tile = late.Tile! with { Ramp = Tones("#858536", "#93913d", "#a19e45", "#b2ad50", "#c8c264"), Details = LeafDetails, DetailsOneIn = 3 },
            Skirt = Tones("#6c6c2e", "#85842f", "#a5a148", "#c8c264"),
        } : late),
        new(Tiles.LeafLitter, Plain(PlainHand.Litter, 0xB130,
            Tones("#5c3a33", "#6d463b", "#7e5244", "#90604d", "#a47259"), Tones("#52342f", "#623f37", "#724a3e", "#835747", "#966752"), Tones("#664138", "#784e41", "#8a5b4a", "#9d6a54", "#b17d62"),
            "#5f3d35", "#4a302d", "#352326",
            [], bits: Tones("#7c2f2e", "#9c4034", "#b9563f", "#a5552d", "#c26f34", "#dc8f48", "#b5833a", "#d3a248", "#ebc468"))),
    ];

    // Small pale things in the grass where nobody comes: three stars of white, a grey stone.
    static TileDetail[] PaleDetails =>
    [
        new() { Name = "white stars", Colours = PaleColours, Grows = true, Rows = [".w...w.", "wyw.wyw", ".w...w.", "...w...", "..wyw..", "...w..."] },
        new() { Name = "a star", Colours = PaleColours, Grows = true, Rows = [".w.", "wyw", ".w."] },
        new() { Name = "a grey stone", Colours = PaleColours, Rows = [".ab.", "abbc", ".cc."] },
    ];

    static Dictionary<char, Rgba> PaleColours => new() { ['w'] = Rgba.Hex("#d8dce4"), ['y'] = Rgba.Hex("#a8a47c"), ['a'] = Rgba.Hex("#a4a6ac"), ['b'] = Rgba.Hex("#868892"), ['c'] = Rgba.Hex("#5c6068") };

    // A leaf or two that lie in the grass.
    static TileDetail[] LeafDetails =>
    [
        new() { Name = "two leaves", Colours = LeafColours, Rows = [".ab....", "abbc...", ".cc..de", "....def", ".....f."] },
        new() { Name = "a red leaf", Colours = LeafColours, Rows = ["..a.", ".abb", "abbc", ".cc."] },
        new() { Name = "a gold leaf", Colours = LeafColours, Rows = [".de.", "deef", ".ef.", "..f."] },
        new() { Name = "three leaves", Colours = LeafColours, Rows = ["ab...de", "bbc.def", ".c...f.", "..ab...", "..bbc.."] },
        new() { Name = "a leaf", Colours = LeafColours, Rows = ["gh..", "hhi.", ".hi."] },
    ];

    static Dictionary<char, Rgba> LeafColours => new()
    {
        ['a'] = Rgba.Hex("#d8704c"), ['b'] = Rgba.Hex("#b04a3a"), ['c'] = Rgba.Hex("#743030"), ['d'] = Rgba.Hex("#f2cc6c"), ['e'] = Rgba.Hex("#d8a242"), ['f'] = Rgba.Hex("#9c6c30"), ['g'] = Rgba.Hex("#e89850"), ['h'] = Rgba.Hex("#c87034"), ['i'] = Rgba.Hex("#8c4828"),
    };
}
