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
            "#b4c6e6", "#a3b8de", "#7f97c6", [], casts: 3, even: true, strays: 2.4, banks: Tones("#b4c7e8", "#8ba5d4")) with { Foot = (0.74f, 0.90f, 1.20f, 0.58f), Sunless = (0.825f, 0.89f, 0.98f) }),
        // The ice of a pond: dark and deep, and as smooth as glass (the owner, 1 January 2027: "Try mix og today and 4? I like color and reflefction of 4, but not gradient edges"): what stands on it is seen in it (Rendering/WorldRenderer.Polish.cs).
        new(Tiles.PondIce, Plain(PlainHand.Ice, 0xA120,
            Tones("#1b4873", "#21527f", "#28608f", "#306f9f", "#6facd4"), Tones("#215381", "#275e8e", "#2f6c9d", "#387ba8", "#7bb6db"), Tones("#275f90", "#2d699c", "#3577ab", "#4087ba", "#86c0e2"),
            "#1a4570", "#173d64", "#133354", [], even: true, rimes: true, bits: Tones("#a9d3ea", "#ffffff", "#f3f7fd", "#dde7f6", "#b3c6e7")) with { Foot = (0.90f, 0.97f, 1.10f, 0.8f), Sunless = (0.70f, 0.79f, 0.94f) }),
        // Earth frozen hard where the wind has swept the snow away: brown and cold, rime in every joint of it.
        new(Tiles.FrozenEarth, Plain(PlainHand.Frozen, 0xA130,
            Tones("#584b53", "#67585f", "#736468", "#817173", "#978785"), Tones("#4f444c", "#5d5057", "#695b60", "#76676a", "#8b7b7a"), Tones("#63565d", "#73646a", "#807074", "#8f7f7f", "#a59593"),
            "#63565f", "#565069", "#414059", [], bits: Tones("#b4c6e6", "#e6edf9", "#fafcff"), casts: 3, even: true) with { Foot = (0.90f, 0.97f, 1.08f, 0.9f), Sunless = (0.70f, 0.77f, 0.90f) }),
        // ---- Reedmere. Grass that has stood in water half the year: olive, and straw where it is drier.
        new(Tiles.MarshGrass, new GroundLook
        {
            Tones = Tones("#717f48", "#7e8c50", "#8b9858", "#9aa664"), Edge = Rgba.Hex("#66734a"), Shadow = Rgba.Hex("#4f5b3c"), DeepShadow = Rgba.Hex("#3a4434"), Grain = 0, Patches = 0,
            Plain = new PlainLook
            {
                Hand = PlainHand.Blades, Salt = 0xA210, Casts = 2, Strays = 2.6, Grass = new TileLook { Style = TileStyle.Drawn, Salt = 0x6A58, Lies = 0, Designs = 4, Ramp = GrassRamp, Rows = GrassRows },
                Ramp = Tones("#818e50", "#899657", "#919e5d", "#9ba766", "#a9b272"), Darker = Tones("#6f7d49", "#77854f", "#7f8d55", "#88965c", "#949f66"), Paler = Tones("#969b5c", "#9ea264", "#a7aa6b", "#b0b274", "#bdbe80"),
            },
        }),
        // Peat: what grew here before, pressed together and wet; bits of it still to be told.
        new(Tiles.Peat, Plain(PlainHand.Mould, 0xA220,
            Tones("#4c3c36", "#57453d", "#614e44", "#6e594c", "#82695a"), Tones("#41332f", "#4b3b35", "#55443b", "#604d42", "#705a4d"), Tones("#584740", "#645147", "#705b4f", "#7e6758", "#927867"),
            "#45372f", "#372c2a", "#282123", [], bits: Tones("#8a7c4c", "#a8975c"), casts: 2, strays: 2.2)),
        // The water of the channels: clear and brown as tea at its edge, and deep green farther out, the sky lying in it.
        new(Tiles.BogLanding, new GroundLook
        {
            // (Its boards are TerrainPainter.Landing.cs's; these are its tones on a map.)
            Tones = [Rgba.Hex("#7c5236"), Rgba.Hex("#9a6a42"), Rgba.Hex("#b58250"), Rgba.Hex("#cd9c64")],
            Edge = Rgba.Hex("#7c5236"), Shadow = Rgba.Hex("#5a3a2c"), DeepShadow = Rgba.Hex("#3c2622"), Grain = 0, Patches = 0,
        }),
        new(Tiles.BogWater, new GroundLook
        {
            Tones = Tones("#3d5346", "#466050", "#506c59", "#5c7a62"), Edge = Rgba.Hex("#3a4c40"), Shadow = Rgba.Hex("#2f4238"), DeepShadow = Rgba.Hex("#253530"), Grain = 0, Patches = 0,
            Water = new WaterLook
            {
                Line = Rgba.Hex("#8f9a68"), Shallow = Rgba.Hex("#6f7a54"), Deep = Rgba.Hex("#35493f"), DeepFrom = 14, Rim = Rgba.Hex("#8f9a68"), Round = true, RoundReach = 0.9, Wets = true, Bank = Tones("#2c2422", "#42342d", "#58463a", "#a89a6c"),
                Living = new LivingLook
                {
                    Tints = Tones("#8c8456", "#76784f", "#62704e", "#52674d", "#465d4b", "#3d5247", "#364a43"), Bottom = Tiles.Peat, Deepest = 36, Deepens = 0.9f, Show = 0.10f, Seen = 0.55f, Calm = 0.55f,
                    Edge = Rgba.Hex("#a9ac76"), EdgeWithin = Rgba.Hex("#8a9162"), Glint = Rgba.Hex("#8fa583"), Bright = Rgba.Hex("#e6efcf"), Sky = Rgba.Hex("#87a08a"), Mirrors = 0.55f, Breaks = Rgba.Hex("#b6c29a"), FishOneTo = 30,
                },
            },
        }),
        // ---- The Underglow. Earth that no sun has been on, pale threads all through it: they are what all the mushrooms there are, and they have light in them.
        new(Tiles.Threadsoil, Plain(PlainHand.Threads, 0xA310,
            Tones("#514b68", "#5d5676", "#696284", "#777093", "#8c85a8"), Tones("#474160", "#524b6b", "#5d5677", "#6a6385", "#7d7698"), Tones("#5c5575", "#696283", "#766f92", "#857ea1", "#9b94b6"),
            "#4a4462", "#3a3552", "#2a2740", [], bits: Tones("#7980a6", "#97a7ca", "#bdd2ea"), strays: 2.4)),
        // ---- The isle of fire. What the fire spat out and let lie, black and rough; where it ends at the lava one sees its side, lit from under it.
        new(Tiles.Cinder, Plain(PlainHand.Clods, 0xA410,
            Tones("#48404e", "#544b59", "#605665", "#6f6473", "#877b89"), Tones("#3d3643", "#48404e", "#534a58", "#605665", "#766b7a"), Tones("#564c5a", "#635867", "#706473", "#807382", "#978a98"),
            "#40374a", "#322b3a", "#241f2c", Things(new Pal { { 'a', Rgba.Hex("#a294a2") }, { 'b', Rgba.Hex("#75697a") }, { 'c', Rgba.Hex("#3e3645") }, { 'd', Rgba.Hex("#322b3a") } }, ["ab..", "bc.a", ".d.b"], [".ab.ab", "bbc.bc", ".dd..d"]), casts: 2, even: true, banks: Tones("#8a4434", "#c65c30"), strays: 2.2) with { Foot = (1.10f, 0.94f, 0.92f, 0.8f), Sunless = (0.72f, 0.64f, 0.70f) }),
        new(Tiles.Lava, Magma()),
        // ---- The palm isle: the meadows' own grass where it rains every night.
        new(Tiles.JungleGrass, LushGrass()),
        // ---- The isle of ruins: the meadows' own grass, gone wild, a little deeper; what its streets were paved with, and the floors of its great houses.
        new(Tiles.CityGrass, WildGrass()),
        new(Tiles.CityPaving, Plain(PlainHand.Pavers, 0xA510,
            Tones("#7a7163", "#968c7a", "#aa9f8a", "#bbb099", "#cfc5af"), Tones("#6e665a", "#887f6f", "#9b917e", "#aca28d", "#bfb5a1"), Tones("#867c6d", "#a29885", "#b6ab95", "#c6bba5", "#dad0bb"),
            "#7a7163", "#645d58", "#48444b", [], bits: Tones("#6f8744", "#829b50", "#9db364")) with { Sunless = (0.64f, 0.62f, 0.72f) }),
        new(Tiles.Mosaic, Plain(PlainHand.Mosaic, 0xA520,
            Tones("#8c8270", "#a99e88", "#bfb49c", "#d2c8b0", "#e8e0ca"), Tones("#8c8270", "#a99e88", "#bfb49c", "#d2c8b0", "#e8e0ca"), Tones("#8c8270", "#a99e88", "#bfb49c", "#d2c8b0", "#e8e0ca"),
            "#8a806e", "#6f6862", "#504c52", [], bits: Tones("#e6dcc2", "#d6caac", "#4f93b8", "#4584aa", "#2f5378", "#29496b", "#56aea0", "#4a9d91", "#e0b254", "#cf9f45", "#b85a44", "#a64e3c", "#8f8064", "#7f7158")) with { Sunless = (0.64f, 0.62f, 0.72f) }),
        // ---- The cold shore. The beach's own sand (OasisSand), black: what the sea has made of rock that came up as fire, far back; pebbles in it, bleached wood, and splinters of ice.
        new(Tiles.RimeSand, RimeSand()),
        new(Tiles.RimeShallows, Sea("#4f97a8", "#5ba3b1", "#69afba", "#7cbcc5", "#3f8496", "#35748a", "#2b6480", line: "#8fb9c4", shallow: "#8cc0c8", deep: "#468ea2", rim: "#dfeef4")),
        new(Tiles.CinderSand, CinderSand()),
        new(Tiles.CinderShallows, Sea("#397b90", "#468698", "#5091a0", "#629eaa", "#2c6a84", "#245e7d", "#1f587c", line: "#9cc4c0", shallow: "#9cc4c0", deep: "#397b90", rim: "#e4e0da")),
    ];

    // (Darker by the tile here and there, where it is wet still; what the sea leaves lies in it: pebbles it has rounded, splinters of ice, wood it has bleached.)
    static GroundLook RimeSand() => Plain(PlainHand.Sands, 0xA140,
        Tones("#3e4252", "#484d5e", "#525768", "#5d6374", "#6d7385"), Tones("#383b4a", "#414555", "#4a4f60", "#545a6b", "#636979"), Tones("#434858", "#4e5364", "#595f70", "#656b7d", "#757c8f"),
        "#3a3e4e", "#30333f", "#262833", RimeThings, bits: Tones("#98a1b3"), strays: 2.2) is var sand ? sand with { DecalTiles = 420, Sunless = (0.64f, 0.66f, 0.80f) } : sand;

    // Sand of cinders and black glass, warm by what is under it: dark by the tile here and there, where the sea has been; grains of glass glint in it.
    static GroundLook CinderSand() => Plain(PlainHand.Sands, 0xA180,
        Tones("#3b3036", "#473a40", "#53454a", "#605156", "#75656a"), Tones("#332a30", "#3e333a", "#493d43", "#55484d", "#69595e"), Tones("#43373c", "#504246", "#5d4e52", "#6b5b5f", "#817074"),
        "#392f36", "#2e262d", "#262027", [], bits: Tones("#a8958f"), strays: 2.2) is var sand ? sand with { Sunless = (0.70f, 0.62f, 0.72f) } : sand;

    static Decal[] RimeThings
    {
        get
        {
            Pal Of(string a, string b, string c, string d) => new() { { 'a', Rgba.Hex(a) }, { 'b', Rgba.Hex(b) }, { 'c', Rgba.Hex(c) }, { 'd', Rgba.Hex(d) }, { 's', Rgba.Hex("#33374a") } };
            Pal pale = Of("#c9d0dc", "#9fa8b8", "#747d90", "#4c5366"), slate = Of("#8f99ae", "#6f788e", "#545c72", "#3a4052"), ice = Of("#ffffff", "#cdeefb", "#86c4e6", "#4b90c4"), wood = Of("#cdc6bd", "#a59c97", "#7a7278", "#4f4a56");
            return
            [
                new("pebble", ["ab.", "cds", ".ss"], pale), new("pebbles", [".ab...", "bccs..", ".dsaab", "..bccd", "...sss"], slate), new("large stone", [".aab..", "abbbc.", "bbccds", ".cddss", "..sss."], slate),
                new("splinter", [".a..", "abb.", ".bcs", "..ss"], ice), new("two pebbles", ["ab...", "cds..", ".s.ab", "...cd", "...ss"], pale), new("splinters", ["ab....", "bcs..a", ".s..bb", "....cs"], ice),
                new("pebbles", ["ab..ab", "cdsbcs", ".ss.ss"], slate), new("a bit of ice", ["ab", "cs"], ice), new("pebbles", ["..ab..", "a.cdsb", "ds.s.d"], slate), new("splinters", ["..a...", ".bb..a", ".cs.bc", "....s."], ice), new("large stone", ["..aab.", ".abbcc", "abbccd", ".ccdds", "..sss."], pale), new("driftwood", ["aaaabbab.", "bbcbbccds", ".ddddddss", "..ssssss."], wood), new("pebble", [".ab", "bcd", ".ss"], slate),
            ];
        }
    }

    // The same tile, deep and wet.
    static GroundLook LushGrass() => Grass([], 0) is var grass
        ? grass with
        {
            Tones = Tones("#3f7f45", "#4b8e4a", "#589c50", "#69ac58"), Edge = Rgba.Hex("#397541"), Shadow = Rgba.Hex("#2c5f3e"), DeepShadow = Rgba.Hex("#214a38"),
            Tile = grass.Tile! with { Ramp = Tones("#46884a", "#51954e", "#5da154", "#6cb05c", "#86c46a") },
        } : grass;

    // The same tile, in the greens of a garden nobody has watered for some hundred years.
    static GroundLook WildGrass() => Grass([], 0) is var grass
        ? grass with
        {
            Tones = Tones("#6c8540", "#7b944a", "#88a052", "#99ae5e"), Edge = Rgba.Hex("#657d3c"), Shadow = Rgba.Hex("#50683a"), DeepShadow = Rgba.Hex("#3a5036"),
            Tile = grass.Tile! with { Ramp = Tones("#738c44", "#7f984c", "#8ba455", "#9bb160", "#b0c272") },
        } : grass;

    static IEnumerable<KeyValuePair<ushort, WallLook>> FarWalls() =>
    [
        // Grey-blue rock, broad and broken, snow lying on its back and on every ledge, and ice hanging from that.
        new(Tiles.SnowRockWall, CarvedOf(new StuffLook { Own = Row("#465272 #505d7e #5b698b"), Top = Row("#505d7e #5a688a #657497"), Groove = (0.42f, 0.44f, 0.54f) }, "#8b9cc0") with { Mass = MassLook.TurfBlocks, Cover = CoverLook.Snow }),
        // Ice as rock is: great clear blocks, pale along their edges.
        new(Tiles.IceWall, CarvedOf(new StuffLook { Own = Row("#5f9fce #73b2dc #8ac4e8"), Ramp = Tones("#2f6aa6", "#4488c2", "#63a8d9", "#8cc6ea", "#b9e2f6", "#e4f6fd", "#ffffff"), Groove = (0.42f, 0.58f, 0.74f) }, "#c9eafa") with { Mass = MassLook.Ice, Cover = CoverLook.SnowOnIce }),
        // A bank of peat, in layers, roots in it, and the marsh's grass hanging over its brim.
        new(Tiles.PeatWall, CarvedOf(new StuffLook { Own = Row("#54423a #5f4b41 #6a5448"), Other = Row("#7c6a54 #8a775e #98856a"), Groove = (0.44f, 0.42f, 0.42f) }, "#8a7658") with { Mass = MassLook.TurfEarth, Cover = CoverLook.MarshTurf }),
        // Rock that mushrooms have got into: violet and grey, soft moss of a blue green over it, and shelves that grow out of its face (TerrainPainter.Shelves.cs).
        new(Tiles.GillrockWall, CarvedOf(new StuffLook { Own = Row("#544e6c #5f597a #6b6588"), Groove = (0.44f, 0.42f, 0.50f) }, "#8d86ac") with { Mass = MassLook.Stone, Cover = CoverLook.GlowMoss }),
        // Black glass, as the fire left it: broad faces with a hard light on them.
        new(Tiles.ObsidianWall, CarvedOf(new StuffLook { Own = Row("#3a3350 #443c5e #50476c"), Top = Row("#5f5480 #6c618f #7a6fa0"), Ramp = Tones("#1e1a2c", "#2d2742", "#40385a", "#5a5078", "#80749f", "#b3a8d0", "#efeafc"), Groove = (0.38f, 0.36f, 0.46f) }, "#8a7fae") with { Mass = MassLook.Ice }),
        // The stone the city was cut out of, grass over its brim; and its walls, where they stand.
        new(Tiles.IvoryRock, CarvedOf(new StuffLook { Own = Row("#827864 #92886f #a2977e"), Groove = (0.50f, 0.47f, 0.46f) }, "#cabfa6") with { Mass = MassLook.TurfBlocks, Cover = CoverLook.TurfOnLedges }),
        // Rock that everything grows on that can hold: green over its brim and far down its face.
        new(Tiles.JungleWall, CarvedOf(new StuffLook { Own = Row("#4a4643 #55504b #625b53"), Groove = (0.43f, 0.44f, 0.44f) }, "#948c7c") with { Mass = MassLook.TurfBlocks, Cover = CoverLook.Vines }),
    ];
}
