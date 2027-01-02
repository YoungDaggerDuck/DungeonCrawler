// The grounds of the small places (milestone 31; TerrainLooks.cs is the hub): a field that has been turned; the grass of a place nobody comes to, grey and blue under a low sky, and the earth in it; grass late in the year, and the leaves under the trees there.

using Engine;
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
        // The reef: shell sand, rose where it is darker; weed that lies as turf does.
        new(Tiles.ReefSand, Plain(PlainHand.Sands, 0xB140,
            Tones("#bba9a0", "#c8b8ac", "#d5c7b8", "#e1d5c5", "#eee5d6"), Tones("#a9979a", "#b8a7a6", "#c6b7b2", "#d3c6be", "#e1d6cc"), Tones("#c6b7aa", "#d3c6b6", "#dfd4c3", "#eae0d0", "#f5eee0"),
            "#b0a09c", "#8d8290", "#6b6680",
            Things(new Pal { { 'a', Rgba.Hex("#fff6ea") }, { 'b', Rgba.Hex("#f0c8b8") }, { 'c', Rgba.Hex("#c89098") }, { 'd', Rgba.Hex("#98809c") } }, [".ab.", "abbc", ".cc."], ["a..", "bb.", ".cb"], [".a.", "bab", "c.c"], ["ab.ab", "cc.cb"]), bits: Tones("#f6eadc"))),
        new(Tiles.EelGrass, Grass([], 0) is var eel ? eel with
        {
            Tones = Tones("#3b7a6e", "#468879", "#539683", "#65a68e"), Edge = Rgba.Hex("#367266"), Shadow = Rgba.Hex("#2b5d5c"), DeepShadow = Rgba.Hex("#20484e"),
            Tile = eel.Tile! with { Ramp = Tones("#3f8074", "#4a8e7e", "#579c88", "#69ac92", "#88c4a2") }, Skirt = Tones("#2f6a60", "#438676", "#62a48c", "#9ad0ac"),
        } : eel),
        // Over the rift nothing is painted here: WorldRenderer.Rift.cs does it each frame. (This is what is seen of it before.)
        new(Tiles.Rift, new GroundLook { Tones = Tones("#7c98a0", "#86a2aa", "#90acb4", "#9ab6be"), Edge = Rgba.Hex("#7c98a0"), Shadow = Rgba.Hex("#66828c"), DeepShadow = Rgba.Hex("#56707c"), Grain = 0, Patches = 0 }),
        // Grass by night, silver where a blade stands up.
        new(Tiles.NightGrass, Grass([], 0) is var night ? night with
        {
            Tones = Tones("#5d8596", "#6b93a2", "#7aa2ae", "#8cb2ba"), Edge = Rgba.Hex("#557c8e"), Shadow = Rgba.Hex("#43667c"), DeepShadow = Rgba.Hex("#334e68"),
            Tile = night.Tile! with { Ramp = Tones("#648c9c", "#7099a8", "#7da6b2", "#8fb6be", "#b4d4d6"), Details = PaleDetails, DetailsOneIn = 9 }, Skirt = Tones("#4c7288", "#6790a0", "#88b0ba", "#bcdada"),
        } : night),
    ];

    // Reeds side by side, each of its own tone, two withies woven across them, a pole along the top; at the floor they are dark with wet.
    static string[] ReedFace
    {
        get
        {
            const int wide = 64, high = 16;
            var rows = new char[high][];
            for (int y = 0; y < high; y++) rows[y] = new char[wide];
            for (int x = 0, n = 0; x < wide; n++)
            {
                int broad = Math.Min(2 + Hash.Below(n, 1, 0xB151, 2), wide - x), tone = 3 + Hash.Below(n, 2, 0xB151, 2), foot = Hash.Below(n, 3, 0xB151, 2);
                for (int k = 0; k < broad; k++)
                    for (int y = 0; y < high; y++)
                    {
                        int t = k == broad - 1 ? 1 : k == 0 ? tone + 1 : tone;
                        if (y is 5 or 11) t = n % 2 == 0 ? 6 - k : Math.Max(1, tone - 1);
                        else if (y is 6 or 12) t = n % 2 == 0 ? 2 : Math.Max(1, t - 1);
                        else if (y == 2) t = 1;
                        else if (y >= 14 - foot) t = Math.Max(0, t - 2);
                        rows[y][x + k] = (char)('0' + t);
                    }
                x += broad;
            }
            for (int x = 0; x < wide; x++) (rows[0][x], rows[1][x]) = (x % 21 == 20 ? 'b' : 'f', x % 21 == 20 ? 'b' : 'd');
            return [.. rows.Select(r => new string(r))];
        }
    }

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
