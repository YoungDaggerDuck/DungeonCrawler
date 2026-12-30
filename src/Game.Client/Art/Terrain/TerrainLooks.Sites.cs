// The waters of the sites (decision 0213; TerrainLooks.cs is the hub): a hot spring's is to the shins and clear to its bottom, the black sand it lies in; the blind lake's is black, and what light there is lies on it in thin cold lines.

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    // To the shins, clear to its bottom, a line of light round it, small stones in it, and bubbles that come up one by one (decision 0237; the owner: "Maybe shallower, more see-through water and some bubbles").
    static GroundLook HotSpring() => new()
    {
        Tones = Tones("#6cc8c0", "#84d8cc", "#a2e6d6", "#c4f2e0"), Edge = Rgba.Hex("#84d8cc"), Shadow = Rgba.Hex("#4a9ea0"), DeepShadow = Rgba.Hex("#3c8a90"), Grain = 0, Patches = 0,
        Water = new WaterLook
        {
            Line = Rgba.Hex("#e6f6e4"), Shallow = Rgba.Hex("#b4eede"), Deep = Rgba.Hex("#5cbcbc"), DeepFrom = 14, Rim = Rgba.Hex("#e6f6e4"), Round = true, RoundReach = 0.9, Wets = true,
            Living = new LivingLook
            {
                Tints = Tones("#a4fcec", "#8cf4e6", "#76ecdf", "#60e0d8", "#4ed4d2", "#42c8cc", "#3abcc6"), Bottom = Tiles.HotSand, Deepest = 60, Deepens = 1, Show = 0.52f, Seen = 0.70f, Calm = 0.80f,
                Edge = Rgba.Hex("#f6ecd2"), EdgeWithin = Rgba.Hex("#dcf4e2"), EdgeBroad = 2.2f, EdgeFar = 4.4f, Glint = Rgba.Hex("#ccf2e6"), Bright = Rgba.Hex("#f6fff8"), Sky = Rgba.Hex("#ccf2e6"), Overhead = false, Mirrors = 0.18f,
                Shines = 0.44f, ShinesDeep = 0.36f, Breaks = Rgba.Hex("#e2f8ee"), Bubbles = 0.7, Things = SpringStones, ThingsOneIn = 3,
            },
        },
    };

    // Stones on its bottom, dark ones and pale, one or a few.
    static TileDetail[] SpringStones =>
    [
        new() { Name = "a dark stone", Colours = SpringStoneColours, Rows = [".aab.", "aabbc", "abbcd", ".ccd."] },
        new() { Name = "small stones", Colours = SpringStoneColours, Rows = ["ef...", "fg.ef", "...fg", ".ab..", ".bc.."] },
        new() { Name = "a pale stone", Colours = SpringStoneColours, Rows = [".ee.", "eefg", "ffgg", ".gg."] },
        new() { Name = "two dark ones", Colours = SpringStoneColours, Rows = ["ab....", "bcd...", "...aab", "...bcd"] },
        new() { Name = "a small one", Colours = SpringStoneColours, Rows = ["ab.", "bcd", ".d."] },
    ];

    static Dictionary<char, Rgba> SpringStoneColours => new()
    {
        ['a'] = Rgba.Hex("#8a86a0"), ['b'] = Rgba.Hex("#6c6886"), ['c'] = Rgba.Hex("#524e6e"), ['d'] = Rgba.Hex("#403c5a"), ['e'] = Rgba.Hex("#f4ead0"), ['f'] = Rgba.Hex("#dccba8"), ['g'] = Rgba.Hex("#b8a286"),
    };

    static GroundLook BlindWater() => new()
    {
        Tones = Tones("#101a30", "#13203a", "#172744", "#1c2f50"), Edge = Rgba.Hex("#1c2f50"), Shadow = Rgba.Hex("#0d1528"), DeepShadow = Rgba.Hex("#0a1020"), Grain = 0, Patches = 0,
        Water = new WaterLook
        {
            Line = Rgba.Hex("#3f638c"), Shallow = Rgba.Hex("#23406a"), Deep = Rgba.Hex("#0b1226"), DeepFrom = 12, Rim = Rgba.Hex("#4a719c"), Round = true, RoundReach = 0.9, Wets = true,
            Living = new LivingLook
            {
                Tints = Tones("#2c4f7c", "#23406a", "#1b3258", "#152747", "#101d38", "#0c162c", "#090f20"), Bottom = Tiles.SlateGround, Deepest = 40, Deepens = 1, Show = 0.10f, Seen = 0.16f, Calm = 0.94f,
                Edge = Rgba.Hex("#4a719c"), EdgeWithin = Rgba.Hex("#2f5480"), Glint = Rgba.Hex("#5f8fc0"), Bright = Rgba.Hex("#b8dcf8"), Sky = Rgba.Hex("#1a3052"), Overhead = false, Mirrors = 0.34f,
                Shines = 0.10f, ShinesDeep = 0.05f, Breaks = Rgba.Hex("#7fb0dc"), Lights = true,
            },
        },
    };
}
