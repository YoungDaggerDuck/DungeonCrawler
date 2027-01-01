// The caves' plain grounds: earth, stone, rimstone, loam and ash, as the owner chose them of three rounds of mock-ups on 27 December 2026 (decision 0174; tools/mockups/grounds.py: "Love the new ash B, Earth New, and Loam new and rimstone B. Stone B works
// too - maybe add a TINY bit more detail! Maybe soften the moss on Loam New a tiny bit"). The table's hub is TerrainLooks.cs; what the sheets look like is in PlainLook.cs, and how they are laid in TerrainPainter.Plain.cs.

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    static Rgba[] Tones(params string[] hex) => [.. hex.Select(Rgba.Hex)];

    // One of them: its three ramps, what it is at its rim and in a wall's shade, and the small things that lie in it, one to eighteen tiles or so.
    static GroundLook Plain(PlainHand hand, int salt, Rgba[] own, Rgba[] darker, Rgba[] paler, string edge, string shadow, string deep, Decal[] things, PlainPatch has = PlainPatch.None, PlainLook? clay = null, Rgba[]? bits = null, Rgba[]? tinted = null, bool whole = false, int casts = 1, bool even = false, Rgba[]? banks = null, bool rimes = false, bool crusts = false) => new()
    {
        Tones = [Palette.Between(own[0], own[1], 0.6), own[1], own[2], own[3]], Edge = Rgba.Hex(edge), Shadow = Rgba.Hex(shadow), DeepShadow = Rgba.Hex(deep), Grain = 0, Patches = 0, Decals = things, DecalTiles = 110,
        Plain = new PlainLook { Hand = hand, Salt = salt, Ramp = own, Darker = darker, Paler = paler, Has = has, Clay = clay, Bits = bits ?? [], Tinted = tinted, Whole = whole, Casts = casts, Even = even, Banks = banks ?? [], Rimes = rimes, Crusts = crusts },
    };

    static readonly PlainLook bakedClay = new()
    {
        Hand = PlainHand.Clay, Salt = 0x9150,
        Ramp = Tones("#a86450", "#b9745c", "#c88468", "#d59478", "#e2a88c"), Darker = Tones("#a86450", "#b9745c", "#c88468", "#d59478", "#e2a88c"), Paler = Tones("#a86450", "#b9745c", "#c88468", "#d59478", "#e2a88c"),
    };

    // Clods that have run together, with baked clay in it here and there.
    static GroundLook Earth() => Plain(PlainHand.Clods, 0x9110,
        Tones("#a2604f", "#b26c58", "#bf7a63", "#cb8a71", "#d89b81"), Tones("#925447", "#a05f4f", "#ad6b59", "#b97a65", "#c68a74"), Tones("#b4705b", "#c48069", "#d08f76", "#db9f86", "#e6b199"),
        "#96564e", "#74403f", "#552c34",
        Things(new Pal { { 'a', Rgba.Hex("#e8c9b4") }, { 'b', Rgba.Hex("#c9a08c") }, { 'c', Rgba.Hex("#9a6a5c") }, { 'd', Rgba.Hex("#8a4a40") } }, ["ab..", "bc.a", ".d.b"], [".ab.ab", "bbc.bc", ".dd..d"], ["ab...", "bc.ab", "d..bc"]),
        PlainPatch.Clay, bakedClay);

    // Broad slabs worn smooth, hardly parted.
    static GroundLook Stone() => Plain(PlainHand.Slabs, 0x9120,
        Tones("#58576f", "#636280", "#6c6b8b", "#777698", "#8584a6"), Tones("#4e4d65", "#585773", "#61607e", "#6b6a8a", "#787798"), Tones("#62617d", "#6e6d8c", "#787798", "#8483a6", "#9291b4"),
        "#504f69", "#3f3c58", "#2e2b44",
        Things(new Pal { { 'a', Rgba.Hex("#b6b4d0") }, { 'b', Rgba.Hex("#9492b2") }, { 'c', Rgba.Hex("#5e5c78") }, { 'd', Rgba.Hex("#4c4a62") } }, ["ab...", "bbc..", ".dd.a", "....b"], [".a..", "abc.", ".bcd"], ["ab.ab", "bc.bc"]));

    // Smooth, and full of small cups where drops have fallen; in some of its patches they hold water.
    static GroundLook Rimstone() => Plain(PlainHand.Cups, 0x9130,
        Tones("#3a5458", "#446064", "#4d6b6e", "#5b7c7c", "#6f938f"), Tones("#334b50", "#3c565b", "#456266", "#517073", "#638683"), Tones("#425d61", "#4d6a6d", "#577777", "#668887", "#7b9f9a"),
        "#344b4f", "#2c4144", "#213336",
        Things(new Pal { { 'a', Rgba.Hex("#a6c4bd") }, { 'b', Rgba.Hex("#7fa19c") }, { 'c', Rgba.Hex("#3c5659") }, { 'd', Rgba.Hex("#33494d") } }, ["ab..", "bc.a", ".d.b"], [".ab", "abc", ".cd"]),
        PlainPatch.Pools, bits: Tones("#467c88", "#9ccecc"));

    // Dark and soft, what fell on it still in it; moss here and there.
    static GroundLook Mould() => Plain(PlainHand.Mould, 0x9140,
        Tones("#454a33", "#50563b", "#5a6142", "#677049", "#7a8456"), Tones("#3a3e2c", "#444933", "#4e543a", "#5a6142", "#69714d"), Tones("#515839", "#5d6543", "#69724b", "#778156", "#8a9565"),
        "#3f442f", "#36392e", "#2d2a2c",
        Things(new Pal { { 'a', Rgba.Hex("#8fb552") }, { 'b', Rgba.Hex("#66924a") }, { 'c', Rgba.Hex("#435f38") }, { 'd', Rgba.Hex("#b0c878") } }, ["..a..", ".aba.", "dbcb.", "..c.."], [".a.a", "abba", ".bc."], ["d.a..", "abab.", ".cc.."]),
        PlainPatch.Moss, bits: Tones("#84673f", "#a07f4e"));

    // A plain grey, what the basalt's fires left, laid by the wind in long curves. (A blue ash with long ripples reads as water.)
    static GroundLook Dust() => Plain(PlainHand.Drifts, 0x9160,
        Tones("#63666f", "#6e717a", "#797c85", "#858891", "#94979f"), Tones("#575a63", "#61646d", "#6b6e77", "#767982", "#84878f"), Tones("#6f727a", "#7b7e86", "#878a92", "#94979e", "#a5a8ae"),
        "#5c5f69", "#464954", "#333540",
        Things(new Pal { { 'a', Rgba.Hex("#8a7c80") }, { 'b', Rgba.Hex("#66595f") }, { 'c', Rgba.Hex("#4a4048") }, { 'd', Rgba.Hex("#565d6b") } }, ["ab..", "bc.a", ".d.b"], ["a..ab", "b..bc"], [".ab", "abc", ".d."]));

    // The bank of a still pool: pale mud the water has laid in long curves, darker where it is wet, a pebble in it here and there.
    static GroundLook Mud() => Plain(PlainHand.Sands, 0x91A0,
        Tones("#87796c", "#948677", "#a09282", "#ac9e8d", "#bbad9b"), Tones("#786b61", "#85776b", "#918375", "#9d8f80", "#ab9d8d"), Tones("#928474", "#9f9180", "#ab9d8b", "#b7a996", "#c5b8a5"),
        "#7a6d64", "#6a5e5c", "#4f4549",
        Things(new Pal { { 'a', Rgba.Hex("#d2c7b6") }, { 'b', Rgba.Hex("#b0a290") }, { 'c', Rgba.Hex("#7a6d64") }, { 'd', Rgba.Hex("#6a5e5c") } }, ["ab..", "bc.a", ".d.b"], [".ab", "bbc", ".dd"], ["a..ab", "c..bc"]), bits: Tones("#c8bba7"));

    static Decal[] Things(Pal tones, params string[][] drawn) => [.. drawn.Select((rows, i) => new Decal($"thing-{i}", rows, tones))];

    /// <summary>Makes every sheet a ground is painted from (PlainLook, TileLook, RockSheet): asked on a thread of its own as the window opens, so that no frame of play waits for one.</summary>
    public static void MakeReady()
    {
        Parallel.ForEach(groundById.Where(look => look?.Plain != null), look => look!.Plain!.MakeReady());
        Parallel.ForEach(groundById.Where(look => look?.Tile != null).Select(look => look!.Tile!).Distinct(), look => look.MakeReady());
        Parallel.ForEach(wallById.Where(look => look?.Rock != null), look => look!.Rock!.MakeReady());
    }
}
