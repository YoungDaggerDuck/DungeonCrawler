// The grounds of the two places at the border of the lands (decisions 0175 and 0176; tools/mockups/borderland2.py, which the owner approved on 27 December 2026: "Like where we landed for silver and lagoon"): the silver meadow's grass, and the warm lagoon's black sand and its water. Both grounds are plain
// grounds as the caves' are (PlainLook.cs), so that where they meet loam and ash the line is curved and close to the tiles. The table's hub is TerrainLooks.cs.

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    // The meadows' own grass with ash on every blade; darker here and there, and paler as if there had been frost; and green nearer the moss, where less has fallen.
    static GroundLook SilverGrass() => new()
    {
        Tones = Tones("#6f8f94", "#8db0ad", "#97b9b4", "#a4c5be"), Edge = Rgba.Hex("#64858c"), Shadow = Rgba.Hex("#4a6670"), DeepShadow = Rgba.Hex("#334a56"), Grain = 0, Patches = 0, Decals = Trios, DecalTiles = 130,
        Plain = new PlainLook
        {
            Hand = PlainHand.Blades, Salt = 0x9170, Casts = 4, Grass = new TileLook { Style = TileStyle.Drawn, Salt = 0x6A58, Lies = 0, Designs = 4, Ramp = GrassRamp, Rows = GrassRows },
            Ramp = Tones("#84a7a7", "#8db0ad", "#97b9b4", "#a4c5be", "#b7d4ca"), Darker = Tones("#6f8f94", "#759599", "#7b9b9d", "#84a3a3", "#90acab"), Paler = Tones("#92b2b2", "#9abab7", "#a2c1bd", "#adcbc4", "#bdd7cf"),
            Green =
            [
                Tones("#6a8d4f", "#779a55", "#85a65b", "#95b463", "#abc573"), Tones("#5e7f5c", "#678760", "#708f64", "#7a9869", "#88a374"), Tones("#7d9d6a", "#88a86e", "#94b274", "#a1bd7a", "#b3cb88"),
            ],
        },
    };

    // The smallest of its flowers, by threes, no higher than the grass: painted into it, as the green meadow has its daisies (decision 0096). One of each three has a warm heart, the others cold ones.
    static Decal[] Trios
    {
        get
        {
            var pal = new Pal { { 't', Rgba.Hex("#f0f8f6") }, { 'l', Rgba.Hex("#deecee") }, { 'r', Rgba.Hex("#c4d6de") }, { 'b', Rgba.Hex("#b4c8d4") }, { 'h', Rgba.Hex("#ffce78") }, { 'k', Rgba.Hex("#ced8ff") }, { 's', Rgba.Hex("#6d8c92") } };
            return
            [
                new Decal("trio", [".t.......", "lhr......", "sbs...t..", ".s...lkr.", ".....sbs.", ".t....s..", "lkr......", "sbs......", ".s......."], pal),
                new Decal("trio", ["......t..", ".t...lkr.", "lkr..sbs.", "sbs...s..", ".s.......", "....t....", "...lhr...", "...sbs...", "....s...."], pal),
                new Decal("trio", ["...t....", "..lkr...", "..sbs.t.", "...s.lhr", ".t...sbs", "lkr...s.", "sbs.....", ".s......"], pal),
            ];
        }
    }

    // What is ground off basalt by water, the curves of the wind in it; darker here and there, and moss on it where it is damp.
    static GroundLook BlackSand(PlainPatch patches = PlainPatch.Moss) => Plain(PlainHand.Sands, 0x9180,
        Tones("#41404b", "#4b4a56", "#555462", "#61606f", "#706f7e"), Tones("#3a3944", "#43424e", "#4c4b59", "#575665", "#646373"), Tones("#464551", "#504f5c", "#5b5968", "#676676", "#767586"),
        "#33323c", "#2a2933", "#201f28",
        Things(new Pal { { 'a', Rgba.Hex("#a4a3b1") }, { 'b', Rgba.Hex("#787786") }, { 'c', Rgba.Hex("#3d3c47") }, { 'd', Rgba.Hex("#33323c") } }, ["ab..", "bc.a", ".d.b"], [".ab", "bbc", ".dd"], ["a..ab", "c..bc"]),
        patches, bits: Tones("#848394"));

    // Warm, and milky with chalk: from a pale edge to a deep blue-green in even steps, hardly anything of its bed seen in it. Its tones are those the owner approved as they were seen there, in the water's own light: light in the game only ever takes away, so they are painted as much brighter as it takes.
    static GroundLook LagoonWater() => new()
    {
        Tones = Tones("#49a6c9", "#53bfdb", "#6cdaee", "#89f6fa"), Edge = Rgba.Hex("#53bfdb"), Shadow = Rgba.Hex("#2e88b1"), DeepShadow = Rgba.Hex("#2878a5"), Grain = 0, Patches = 0,
        Water = new WaterLook
        {
            Line = Rgba.Hex("#d6f3ea"), Shallow = Rgba.Hex("#89f6fa"), Deep = Rgba.Hex("#2e88b1"), DeepFrom = 14, Rim = Rgba.Hex("#d6f3ea"), Round = true, RoundReach = 0.9, Wets = true,
            Living = new LivingLook
            {
                Tints = Tones("#b8f4ee", "#89f6fa", "#6cdaee", "#53bfdb", "#49a6c9", "#2e88b1", "#2878a5"), Bottom = Tiles.BlackSand, Deepest = 46, Deepens = 1, Show = 0.05f, Seen = 0.10f, Calm = 0.86f,
                Edge = Rgba.Hex("#d6f3ea"), EdgeWithin = Rgba.Hex("#aae2d8"), Glint = Rgba.Hex("#bae8e2"), Bright = Rgba.Hex("#eefcf8"), Sky = Rgba.Hex("#bae8e2"), Overhead = false, Mirrors = 0.16f,
                Shines = 0.48f, ShinesDeep = 0.32f, Breaks = Rgba.Hex("#cef0e8"), Wells = true,
            },
        },
    };
}
