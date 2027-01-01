// The grounds and the rock of the far lands (milestone 30; the table's hub is TerrainLooks.cs). Grounds are plain grounds as the caves' are (PlainLook.cs), so that where two meet the line is curved and close to the tiles; rock is carved as all rock is (decision 0188), with what lies on it there.

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainLooks
{
    static IEnumerable<KeyValuePair<ushort, GroundLook>> FarGrounds() =>
    [
        // Snow the wind has been over, calm and nearly flat (PlainHand.Snow), two rows thick where one looks at its side.
        new(Tiles.Snow, Plain(PlainHand.Snow, 0xA110,
            Tones("#a9bfe2", "#cbdaf0", "#ebf1fa", "#fafdff", "#ffffff"), Tones("#a1b8de", "#c2d3ec", "#e3ebf8", "#f4f8fd", "#ffffff"), Tones("#afc3e5", "#d1def2", "#f0f5fc", "#fcfeff", "#ffffff"),
            "#dbe6f5", "#a3b8de", "#7f97c6", [], casts: 3, even: true, banks: Tones("#b4c7e8", "#8ba5d4")) with { Foot = (0.74f, 0.90f, 1.20f, 0.58f), Sunless = (0.75f, 0.835f, 0.965f) }),
        // The ice of a pond: deep and clear, cracks in it, and rime along its bank.
        new(Tiles.PondIce, Plain(PlainHand.Ice, 0xA120,
            Tones("#3f7bac", "#5b99c3", "#7db6d8", "#aed7ea", "#eefafd"), Tones("#3771a2", "#5190bc", "#71abd0", "#a0cde4", "#e6f6fb"), Tones("#4b87b6", "#6aa6cd", "#8dc1de", "#bae0ef", "#f4fcfe"),
            "#4b86b4", "#3d6fa0", "#2d5684", [], even: true, rimes: true) with { Foot = (0.90f, 0.97f, 1.10f, 0.8f), Sunless = (0.70f, 0.79f, 0.94f) }),
        // Earth frozen hard where the wind has swept the snow away: brown and cold, rime in every joint of it.
        new(Tiles.FrozenEarth, Plain(PlainHand.Frozen, 0xA130,
            Tones("#77646a", "#867178", "#947e82", "#a38d8e", "#bca8a5"), Tones("#6c5b62", "#7a676f", "#887378", "#978284", "#b09c9a"), Tones("#827076", "#927d83", "#a08a8d", "#af9a9a", "#c8b6b2"),
            "#85727c", "#6e6a88", "#525476", [], bits: Tones("#c3d2ea", "#eef3fb"), casts: 3, even: true) with { Foot = (0.90f, 0.97f, 1.08f, 0.9f), Sunless = (0.70f, 0.77f, 0.90f) }),
    ];

    static IEnumerable<KeyValuePair<ushort, WallLook>> FarWalls() =>
    [
        // Grey-blue rock, broad and broken, snow lying on its back and on every ledge, and ice hanging from that.
        new(Tiles.SnowRockWall, CarvedOf(new StuffLook { Own = Row("#465272 #505d7e #5b698b"), Top = Row("#505d7e #5a688a #657497"), Groove = (0.42f, 0.44f, 0.54f) }, "#8b9cc0") with { Mass = MassLook.TurfBlocks, Cover = CoverLook.Snow }),
        // Ice as rock is: great clear blocks, pale along their edges.
        new(Tiles.IceWall, CarvedOf(new StuffLook { Own = Row("#5f9fce #73b2dc #8ac4e8"), Ramp = Tones("#2f6aa6", "#4488c2", "#63a8d9", "#8cc6ea", "#b9e2f6", "#e4f6fd", "#ffffff"), Groove = (0.42f, 0.58f, 0.74f) }, "#c9eafa") with { Mass = MassLook.Ice, Cover = CoverLook.SnowOnIce }),
    ];
}
