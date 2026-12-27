// The table of what each kind of ground and wall looks like. A new kind of terrain is a line in Game.Sim's
// Tiles and a look here; a test checks that every kind has one. The painting is TerrainPainter's.
//
// The first two materials are clay (the warm earth the cave is made of) and slate (its violet-grey stone).
// The third, rimstone, is the rock beyond the first area (decision 0037): darker and bluer than slate, its
// tones only, as every kind of rock is (decision 0022). Then the ring's (decisions 0046 and 0047): mossrock on
// loam, an olive moss-grown rock on a dark mould; basalt on ash, a cool charcoal on a pale grey, both cool so that
// they stay greys under a torch; and deeprock,
// the great wall's, a dark oxblood at rimstone's own brightness. Their first looks, held to the rules; the owner
// judges them.

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static class TerrainLooks
{
    /// <summary>Basalt that stands in six-sided columns, and lies broken off level (decision 0172; TerrainPainter.Columns.cs): the tones of the owner's choice, tools/mockups/basalt.py.</summary>
    public static readonly ColumnLook Columns = new()
    {
        Stone = [.. new[] { "#2c2a35", "#383644", "#474556", "#5a586b", "#706e83", "#8b89a0", "#aba9be", "#cbc9da" }.Select(Rgba.Hex)],
        Moss = [.. new[] { "#23382c", "#2d4c30", "#3b6436", "#517d3e", "#709b49", "#98bd5c", "#c4dc80" }.Select(Rgba.Hex)],
        Glow = [.. new[] { "#6e2019", "#a8321c", "#dc541c", "#fa8226", "#ffb440", "#ffe48c" }.Select(Rgba.Hex)],
        Paving = [.. new[] { "#403e4c", "#494756", "#535161", "#5e5c6d", "#6b697c", "#7c7a8e" }.Select(Rgba.Hex)],
        Joint = [.. new[] { "#34323e", "#3d3b49", "#444252" }.Select(Rgba.Hex)],
        Ash = [.. new[] { "#4c4e5e", "#565a6a", "#626678", "#6e7286", "#7c8094" }.Select(Rgba.Hex)],
    };

    static readonly Dictionary<ushort, GroundLook> grounds = new()
    {
        [Tiles.ColumnGround] = new GroundLook
        {
            // Drawn head by head over the ground that lies under it (Columns); these are its tones on a map.
            Tones = [Rgba.Hex("#494756"), Rgba.Hex("#535161"), Rgba.Hex("#5e5c6d"), Rgba.Hex("#6b697c")],
            Edge = Rgba.Hex("#403e4c"), Shadow = Rgba.Hex("#34323e"), DeepShadow = Rgba.Hex("#2c2a35"), Grain = 0, Patches = 0,
        },
        [Tiles.EarthGround] = new GroundLook
        {
            Tones = [Palette.Clay[3], Rgba.Hex("#b77260"), Palette.Clay[4], Rgba.Hex("#d08a70")],
            Edge = Rgba.Hex("#96564e"), Shadow = Rgba.Hex("#74403f"), DeepShadow = Rgba.Hex("#552c34"),
            Grain = 138, Patches = 104, PatchShift = 4, DecalTiles = 300,
            Decals = ClayDecals(),
        },
        [Tiles.StoneGround] = new GroundLook
        {
            Tones = [Rgba.Hex("#5b5a75"), Rgba.Hex("#636280"), Palette.Stone[3], Rgba.Hex("#737294")],
            Edge = Rgba.Hex("#504f69"), Shadow = Rgba.Hex("#3f3c58"), DeepShadow = Rgba.Hex("#2e2b44"),
            Grain = 138, Patches = 112, PatchShift = 4, DecalTiles = 260,
            Decals = SlateDecals(),
        },
        [Tiles.RimstoneGround] = new GroundLook
        {
            // A deep teal of its own, where slate is a violet grey: the two are told apart where they meet.
            Tones = [Rgba.Hex("#3d5759"), Rgba.Hex("#435e60"), Rgba.Hex("#496568"), Rgba.Hex("#506d70")],
            Edge = Rgba.Hex("#374f52"), Shadow = Rgba.Hex("#2c4144"), DeepShadow = Rgba.Hex("#213336"),
            Grain = 138, Patches = 112, PatchShift = 4, DecalTiles = 260,
            Decals = RimstoneDecals(),
        },
        [Tiles.Loam] = new GroundLook
        {
            // A dark mould of olive green: the moss of the walls above it, rotted down.
            Tones = [Rgba.Hex("#50553a"), Rgba.Hex("#575d3f"), Rgba.Hex("#5e6544"), Rgba.Hex("#666e4a")],
            Edge = Rgba.Hex("#474b33"), Shadow = Rgba.Hex("#3a3c32"), DeepShadow = Rgba.Hex("#2d2a2c"),
            Grain = 150, Patches = 110, PatchShift = 4, DecalTiles = 240,
            Decals = LoamDecals(),
        },
        [Tiles.Ash] = new GroundLook
        {
            // A pale grey, fine and dry: what the basalt's fires left. Cool in plain light, so that under a torch's
            // warm light it is still a grey, and not clay's brown in shadow (round G, docs/art/log.md).
            Tones = [Rgba.Hex("#6c7586"), Rgba.Hex("#737c8d"), Rgba.Hex("#7a8395"), Rgba.Hex("#818a9c")],
            Edge = Rgba.Hex("#646c7c"), Shadow = Rgba.Hex("#4b4f5e"), DeepShadow = Rgba.Hex("#36384a"),
            Grain = 120, Patches = 96, PatchShift = 5, DecalTiles = 200,
            Decals = AshDecals(),
        },
        // Natural places (decisions 0071 and 0072). Their first looks, held to the rules; the art lab's round makes them
        // good, and the owner judges them. A ground open to the sky has the look of the ground it is the open-air kind
        // of (SkyOf below): one material, so no line is drawn between them and their grain runs on across.
        [Tiles.StillWater] = new GroundLook
        {
            // Dark and green, and still: a wet line under the bank, pale green shallows, a mossy body and a plum-teal
            // deep, with few glints.
            Tones = [Rgba.Hex("#22484b"), Rgba.Hex("#264f50"), Rgba.Hex("#2b5754"), Rgba.Hex("#305e59")],
            Edge = Rgba.Hex("#1f4246"), Shadow = Rgba.Hex("#1c3540"), DeepShadow = Rgba.Hex("#1c2a3a"),
            Grain = 60, Patches = 90, PatchShift = 5, DecalTiles = 90,
            Decals = WaterDecals(Palette.Water[4], Palette.Water[5]),
            Water = new WaterLook
            {
                Line = Palette.Water[1], Shallow = Rgba.Hex("#3b6c60"), Deep = Palette.Water[2], DeepFrom = 12,
                // It keeps its own look, and moves, heavy and slow, and mirrors its lilies (decision 0157: a float lies on it).
                Living = new LivingLook { Glint = Rgba.Hex("#4f8a7c"), Bright = Rgba.Hex("#a9dcc4"), Sky = Rgba.Hex("#2b5754"), Mirrors = 0.5f, Calm = 0.8f, FishOneTo = 26 },
            },
        },
        [Tiles.SpringWater] = new GroundLook
        {
            // Bright and clear, the sky lying in it: a deeper body with broad pale reaches, and more glints.
            Tones = [Rgba.Hex("#1f8a93"), Rgba.Hex("#2a979d"), Rgba.Hex("#35a3a7"), Rgba.Hex("#41aeb0")],
            Edge = Rgba.Hex("#1b7a85"), Shadow = Rgba.Hex("#17606e"), DeepShadow = Rgba.Hex("#154c5c"),
            Grain = 70, Patches = 190, PatchShift = 5,
            // On top of the skywell's sand (decision 0106): a pale rim where they meet, no cut under a north bank. Clear, its
            // shore its tiles with their corners rounded as a block's are (decision 0108, the owner's A3).
            Water = new WaterLook
            {
                Line = Palette.Spring[1], Shallow = Rgba.Hex("#6cc9c4"), Deep = Rgba.Hex("#1a7884"), DeepFrom = 14, Rim = Rgba.Hex("#a6e8ee"),
                Round = true, RoundReach = 0.9, Clear = SpringClear(), Living = SpringLiving(),
            },
        },
        // A landing (decision 0129): its boards are TerrainPainter.Landing.cs's, over the water it stands in; these are its tones on a map.
        [Tiles.Landing] = new GroundLook
        {
            Tones = [Rgba.Hex("#7c5236"), Rgba.Hex("#9a6a42"), Rgba.Hex("#b58250"), Rgba.Hex("#cd9c64")],
            Edge = Rgba.Hex("#7c5236"), Shadow = Rgba.Hex("#5a3a2c"), DeepShadow = Rgba.Hex("#3c2622"), Grain = 0, Patches = 0,
        },
        [Tiles.PoolWater] = new GroundLook
        {
            // The meadow's pool (decision 0081), as the owner's second picture has it: a clear teal under the day, a pale
            // line at its bank, a cut of earth with stones in it under its north bank, level glints.
            Tones = [Palette.Pool[1], Rgba.Hex("#2e6f77"), Palette.Pool[2], Palette.Pool[3]],
            Edge = Palette.Pool[1], Shadow = Palette.Pool[0], DeepShadow = Rgba.Hex("#1c4a54"),
            Grain = 50, Patches = 150, PatchShift = 5, DecalTiles = 150,
            Decals = WaterDecals(Palette.Pool[4], Palette.Pool[5]),
            Water = new WaterLook
            {
                // No rim that reads as an outline (art round 25): from the bank in, the water takes the grass's green a little,
                // its reflection, then its body, with no strokes of light; under a north bank a soft bank of earth with no
                // stones in it. Its shore is drawn round (Round), and the grass's blades reach over it.
                Line = Rgba.Hex("#2d6862"), Shallow = Rgba.Hex("#2f6e6c"), Deep = Palette.Pool[0], DeepFrom = 11,
                Cut = Palette.Bank,
                // It keeps its own look, and moves, and mirrors what stands by it (decision 0128).
                Living = new LivingLook { Glint = Rgba.Hex("#8fc4e4"), Bright = Rgba.Hex("#ecf8ff"), Sky = Rgba.Hex("#8fb8d8"), Mirrors = 0.55f, FishOneTo = 14 },
                // Sunk into the ground as a hole, by its tiles (decision 0088): stones over earth along its far bank.
                Sunken = new SunkenLook
                {
                    // The cobbles' tones each halfway to their middle (decision 0098, the owner: "the dirt wall going down into
                    // pond make a little less contrast to the 'grooves'"; they were #2a1a14 #4a2e20 #6b442c #8a5a36 #a8744a #c69466).
                    Cobble = [Rgba.Hex("#5a3a25"), Rgba.Hex("#6a442b"), Rgba.Hex("#7a4f31"), Rgba.Hex("#8a5a36"), Rgba.Hex("#996740"), Rgba.Hex("#a8774e")],
                    Shallow = Rgba.Hex("#3a76b8"), Deep = Rgba.Hex("#16305e"),
                    Line = [Rgba.Hex("#d7eef2"), Rgba.Hex("#7fb7d0")], SideLight = Rgba.Hex("#a8d4e0"),
                    Ripple = Rgba.Hex("#9ccbe6"), Glint = Rgba.Hex("#e6f6ff"),
                    Floor = Tiles.EarthGround,
                    Pebble = [Rgba.Hex("#4a4038"), Rgba.Hex("#6e6253"), Rgba.Hex("#958671"), Rgba.Hex("#b9ab92")],
                    // The owner's lip of grass (decision 0098, tools/mockups/look_pond2.py, after their picture of 19 December).
                    Lip = [Rgba.Hex("#9fc23c"), Rgba.Hex("#b2d444"), Rgba.Hex("#c4e650"), Rgba.Hex("#d8f466")],
                    Under = [Rgba.Hex("#4f7a26"), Rgba.Hex("#36581e")], Speck = Rgba.Hex("#557f26"),
                },
            },
        },
        // The Starwell's (decision 0125): sunk as the meadow's pool is, its stones blue and going down into the dark. What moves on it, and what lies in it, is StarPool's.
        [Tiles.StarWater] = new GroundLook
        {
            Tones = [Rgba.Hex("#060b20"), Rgba.Hex("#080e28"), Rgba.Hex("#0a1431"), Rgba.Hex("#0c183a")],
            Edge = Rgba.Hex("#060b20"), Shadow = Rgba.Hex("#050817"), DeepShadow = Rgba.Hex("#03050f"),
            Grain = 0, Patches = 0,
            Water = new WaterLook
            {
                Line = Rgba.Hex("#10264f"), Shallow = Rgba.Hex("#1a427a"), Deep = Rgba.Hex("#060b20"), DeepFrom = 11,
                Sunken = new SunkenLook
                {
                    Cobble = [Rgba.Hex("#0b1836"), Rgba.Hex("#10264f"), Rgba.Hex("#163463"), Rgba.Hex("#1f4a80"), Rgba.Hex("#2b6499"), Rgba.Hex("#3f86b8")],
                    Shallow = Rgba.Hex("#143058"), Deep = Rgba.Hex("#050a1c"),
                    Line = [Rgba.Hex("#86d4ea"), Rgba.Hex("#3580b4")], SideLight = Rgba.Hex("#3580b4"),
                    Ripple = Rgba.Hex("#0a1431"), Glint = Rgba.Hex("#0a1431"),
                    Floor = Tiles.StoneGround,
                    Pebble = [Rgba.Hex("#0b1836"), Rgba.Hex("#10264f"), Rgba.Hex("#163463"), Rgba.Hex("#1f4a80")],
                    Lip = [Rgba.Hex("#9fc23c"), Rgba.Hex("#b2d444"), Rgba.Hex("#c4e650"), Rgba.Hex("#d8f466")],
                    Under = [Rgba.Hex("#4f7a26"), Rgba.Hex("#36581e")], Speck = Rgba.Hex("#557f26"),
                },
            },
        },
        [Tiles.Silt] = new GroundLook
        {
            // A pale wet bank, fine, with ripple marks and a few pebbles.
            Tones = [Rgba.Hex("#8a7c70"), Rgba.Hex("#958779"), Rgba.Hex("#a09282"), Rgba.Hex("#ab9d8c")],
            Edge = Rgba.Hex("#7a6d64"), Shadow = Rgba.Hex("#6a5e5c"), DeepShadow = Rgba.Hex("#4f4549"),
            Grain = 110, Patches = 100, PatchShift = 4, DecalTiles = 220,
            Decals = SiltDecals(),
        },
        // Grass, as the owner drew it (decision 0079, docs/art/style.md): the warm rich green of their second picture, clover
        // in drifts of clumps from their first, small dark blotches, a little bare earth showing through, and an
        // edge of blades where it meets lower ground. One grass in the world: the glade's, the grove's and the skywell's
        // are this too.
        [Tiles.Grass] = Grass([], 0),
        // Grass strewn with fallen petals: the grass itself, petals for its details.
        [Tiles.SkyPetalfall] = Grass(PetalDecals(), 700),
        // The meadow's darker grass and its bare earth, in patches generation lays (decision 0095).
        [Tiles.SkyDarkGrass] = DarkGrass(),
        [Tiles.SkyEarth] = MeadowEarth(),
        // The skywell's shore of sand, rippled (decision 0104); the grass laps over it as over the meadow's earth.
        [Tiles.SkySilt] = OasisSand(),
        // The hidden beach (decision 0130): the same sand, with more of the sea's in it, and the sea, whose waves run up it (Rendering/Water/OpenWater.Surf.cs).
        [Tiles.BeachSand] = OasisSand() with { Tile = OasisSand().Tile! with { Details = SandThings, DetailsByWater = 0, DetailsOneIn = 12, DetailsNearWaterOneIn = 5 } },
        [Tiles.ForestPath] = TroddenEarth(),
        [Tiles.BrookWater] = new GroundLook
        {
            Tones = [Rgba.Hex("#13354a"), Rgba.Hex("#1a4659"), Rgba.Hex("#245c66"), Rgba.Hex("#35706c")],
            Edge = Rgba.Hex("#3a2a26"), Shadow = Rgba.Hex("#13354a"), DeepShadow = Rgba.Hex("#0f283d"), Grain = 0, Patches = 0,
            Water = new WaterLook { Line = Rgba.Hex("#543c30"), Shallow = Rgba.Hex("#35706c"), Deep = Rgba.Hex("#13354a"), DeepFrom = 10, Round = true, RoundReach = 0.9, Living = BrookLiving() },
        },
        // The Blushgrove's (decision 0137): the meadow's own grass, a little fresher; its brook and its pond, clear and green over sand; its spring, milky; and what stands in or on them, whose pictures cover all of it (TerrainPainter.Patches.cs).
        [Tiles.GroveGrass] = GroveGrass(),
        [Tiles.GroveDarkGrass] = DarkGrass(),
        [Tiles.GroveWater] = new GroundLook
        {
            Tones = [Rgba.Hex("#418e94"), Rgba.Hex("#52a5a0"), Rgba.Hex("#6bbcac"), Rgba.Hex("#8ed0b8")],
            Edge = Rgba.Hex("#418e94"), Shadow = Rgba.Hex("#377a87"), DeepShadow = Rgba.Hex("#30697a"), Grain = 0, Patches = 0,
            Water = new WaterLook { Line = Rgba.Hex("#8ed0b8"), Shallow = Rgba.Hex("#8ed0b8"), Deep = Rgba.Hex("#418e94"), DeepFrom = 14, Living = KoiLiving() },
        },
        [Tiles.GroveSpring] = new GroundLook
        {
            Tones = [Rgba.Hex("#6cb4b8"), Rgba.Hex("#79c1c0"), Rgba.Hex("#8dcfca"), Rgba.Hex("#aadfd6")],
            Edge = Rgba.Hex("#79c1c0"), Shadow = Rgba.Hex("#6cb4b8"), DeepShadow = Rgba.Hex("#5ea6ae"), Grain = 0, Patches = 0,
            Water = new WaterLook { Line = Rgba.Hex("#c9ece2"), Shallow = Rgba.Hex("#aadfd6"), Deep = Rgba.Hex("#6cb4b8"), DeepFrom = 14, Living = MilkLiving() },
        },
        [Tiles.GroveBridge] = GroveFloor("#8a5a3a", "#a87848", "#c49a5e", "#d8b478"),
        [Tiles.GroveStep] = GroveFloor("#6c667a", "#8f889a", "#b2abb6", "#d3ccd0"),
        [Tiles.GroveRoom] = GroveFloor("#7a4c3a", "#96624a", "#b27c58", "#c8946a"),
        // Amberhollow's (decision 0140, tools/mockups/tavern.py): the meadow's own grass as it is in autumn, its earth, and what lies under the floors of the house.
        [Tiles.TavernGrass] = AmberGrass(),
        [Tiles.TavernEarth] = AmberEarth(),
        [Tiles.TavernRoom] = GroveFloor("#3f2a28", "#5a3a30", "#775038", "#926847"),
        [Tiles.SteppingStone] = new GroundLook
        {
            Tones = [Rgba.Hex("#6c667a"), Rgba.Hex("#8f889a"), Rgba.Hex("#b2abb6"), Rgba.Hex("#d3ccd0")],
            Edge = Rgba.Hex("#6c667a"), Shadow = Rgba.Hex("#4a4658"), DeepShadow = Rgba.Hex("#3a3648"), Grain = 0, Patches = 0,
        },
        [Tiles.SeaWater] = new GroundLook
        {
            Tones = [Rgba.Hex("#1f5f7f"), Rgba.Hex("#277691"), Rgba.Hex("#338fa0"), Rgba.Hex("#47a9ad")],
            Edge = Rgba.Hex("#277691"), Shadow = Rgba.Hex("#1a4c6d"), DeepShadow = Rgba.Hex("#173d5b"),
            Grain = 0, Patches = 0,
            Water = new WaterLook { Line = Rgba.Hex("#66bfb8"), Shallow = Rgba.Hex("#8fd0bf"), Deep = Rgba.Hex("#1f5f7f"), DeepFrom = 14, Rim = Rgba.Hex("#d6f0e8"), Round = true, RoundReach = 0.9, Clear = SpringClear(), Living = SeaLiving() },
        },
        // The island's shore and its sea (decisions 0160 and 0161; tools/mockups/coast.py, the owner's home water): the hidden
        // beach's sand; the shallows clear and pale, a pale line where they meet the sand; then each kind of sea a tone of
        // its own, darker the further out, to the dark where the world ends. Each lies over the next, its edge following
        // the tiles as every meeting of grounds does. These are what the painter lays under the sea: what is seen of it is
        // the sea's own picture over them, moving (HomeWater below, Rendering/Sea/OpenSea.cs, decision 0162).
        [Tiles.ShoreSand] = OasisSand() with { Tile = OasisSand().Tile! with { Details = SandThings, DetailsByWater = 0, DetailsOneIn = 12, DetailsNearWaterOneIn = 5 } },
        // The same sand under the coast's rock and on the floor of a cave that opens through it (decision 0163): not open to the sky. One material with the shore's (materialById below), so no line shows where a
        // cave's mouth meets the beach; but with an edge and shadows of its own, each darker than the last, for the rock that stands on it to shade.
        [Tiles.DriftSand] = OasisSand() with
        {
            Edge = Rgba.Hex("#9d7550"), Shadow = Rgba.Hex("#8f6e48"), DeepShadow = Rgba.Hex("#7a5c3c"),
            Tile = OasisSand().Tile! with { Details = SandThings, DetailsByWater = 0, DetailsOneIn = 12, DetailsNearWaterOneIn = 5 },
        },
        [Tiles.SeaShallows] = Sea("#58c8c6", "#66cfc9", "#78d7cd", "#8cdfd3", "#45b6bc", "#3aa6b2", "#2f96a8", line: "#a9e6da", shallow: "#c0eedf", deep: "#4dbfc2", rim: "#eaf8f0"),
        [Tiles.SeaShelf] = Sea("#237c99", "#27839e", "#2b8aa3", "#3091a8", "#1f7392", "#1b6889", "#185d7f", line: "#2b8aa3", shallow: "#3597ab", deep: "#1f7392"),
        [Tiles.SeaDeep] = Sea("#164a6c", "#184f72", "#1a5477", "#1d5a7d", "#144464", "#123d5b", "#103652", line: "#1a5477", shallow: "#1f5f82", deep: "#144464"),
        [Tiles.SeaDusk] = Sea("#10354f", "#113954", "#133d59", "#15425f", "#0f3049", "#0d2b42", "#0b263b", line: "#133d59", shallow: "#164463", deep: "#0f3049"),
        [Tiles.SeaDark] = Sea("#0a2134", "#0b2438", "#0c273c", "#0e2b41", "#091e2f", "#081a2a", "#071725", line: "#0c273c", shallow: "#0f2d44", deep: "#091e2f"),
        [Tiles.SeaNight] = Sea("#050f1a", "#06111d", "#071320", "#081523", "#050e18", "#040c15", "#040a12", line: "#071320", shallow: "#091828", deep: "#050e18"),
    };

    // A kind of the island's sea: four tones of its body, its edge and its two shades, and how it meets what lies beside it.
    static GroundLook Sea(string a, string b, string c, string d, string edge, string shadow, string deepShadow, string line, string shallow, string deep, string? rim = null) => new()
    {
        Tones = [Rgba.Hex(a), Rgba.Hex(b), Rgba.Hex(c), Rgba.Hex(d)],
        Edge = Rgba.Hex(edge), Shadow = Rgba.Hex(shadow), DeepShadow = Rgba.Hex(deepShadow), Grain = 0, Patches = 60, PatchShift = 5,
        Water = new WaterLook { Line = Rgba.Hex(line), Shallow = Rgba.Hex(shallow), Deep = Rgba.Hex(deep), DeepFrom = 14, Rim = rim == null ? null : Rgba.Hex(rim), Round = true, RoundReach = 0.9 },
    };

    /// <summary>
    /// How much bare earth shows through grass: more where the day does not reach (the fringe of a place, where the
    /// grass thins) than under the sky. It is the one thing in which grass and grass under the sky differ.
    /// </summary>
    public const int GrassBare = 230, SkyGrassBare = 40;

    /// <summary>The most Bare any look has: the painter asks after no patch whose cell's hash is over it. A test holds that none has more.</summary>
    public const int MostBare = GrassBare > SkyGrassBare ? GrassBare : SkyGrassBare;


    // The tile of grass in each style: its ramp, dark to light, and its salt.
    static TileLook GrassTile() => Look.GrassStyle switch
    {
        // The owner's bright grass, in the manner of the pale floor they showed: a flat body, soft lighter patches, a few
        // small crosses of light.
        // Plain and calm (the owner's word with a picture, 19 December 2026: "Very plane nice grass with some small flowers,
        // hardly flowers with limited contrast"; the light does the rest): a flat body, a few checkered patches a tone lighter,
        // small flowers of four pale petals round the body, a little texture of specks of shade; no lie of its own: the day's
        // pools of light lie over it (Daylight).
        TileStyle.Motifs => new TileLook { Style = TileStyle.Motifs, Ramp = [Palette.Meadow[2], Palette.Meadow[3], Palette.Meadow[4], Palette.Meadow[5], Palette.Meadow[6]], Salt = 0x6A56, Specks = 2, Lies = 0 },
        // Dense blades woven in four cool greens, as the owner's second picture of grass on earth.
        TileStyle.Weave => new TileLook { Style = TileStyle.Weave, Ramp = [Rgba.Hex("#2c5a40"), Rgba.Hex("#3a6e4f"), Rgba.Hex("#46805b"), Rgba.Hex("#55956a"), Rgba.Hex("#64a576")], Salt = 0x6A57 },
        // The owner's grass (decision 0094), rebuilt from their licensed picture (docs/art/licensed/02-grass.jpg) by
        // tools/mockups/look_grass4.py: its light tile in five tones. Its darker grass and the meadow's earth are grounds of
        // their own (decision 0095: DarkGrassTile, EarthTile).
        TileStyle.Drawn => new TileLook { Style = TileStyle.Drawn, Salt = 0x6A58, Lies = 0, Designs = 4, Ramp = GrassRamp, Rows = GrassRows, Details = GrassDetails, DetailsOneIn = GrassDetailsOneIn },
        _ => new TileLook { Ramp = [Palette.Meadow[1], Palette.Meadow[2], Palette.Meadow[3], Palette.Meadow[4], Palette.Meadow[5]], Salt = 0x6A55 },
    };

    // The owner's light grass and darker grass, as derived from their picture (look_grass4.py --derive prints them again).
    // Read as the tables above are made, so they are properties, not fields made after them.
    // The grass's rare details (decision 0096, the owner's pick of 19 December 2026 from tools/mockups/look_grass5.py: "No
    // twigs - rest stay! Closer to 10-15", then "maybe we double amount of those grass details!"): trios of daisies, of buttercups and of both, a sprout of bright leaves round a
    // pink bud, two or three flat pebbles. One plain tile in GrassDetailsOneIn, so a meadow holds about 25 on the mean
    // (TenWorldsTests prints it).
    internal const int GrassDetailsOneIn = 15;

    static Dictionary<char, Rgba> DetailColours => new()
    {
        ['w'] = Rgba.Hex("#f6f3e4"), ['W'] = Rgba.Hex("#dcd8c6"), ['g'] = Rgba.Hex("#c9d860"),
        ['y'] = Rgba.Hex("#f6e46a"), ['Y'] = Rgba.Hex("#dcbf3c"), ['o'] = Rgba.Hex("#e8a83a"),
        ['L'] = Rgba.Hex("#8ee64e"), ['l'] = Rgba.Hex("#62c23a"), ['d'] = Rgba.Hex("#3f8c2c"),
        ['p'] = Rgba.Hex("#f4b6c6"), ['P'] = Rgba.Hex("#e0849c"),
        ['s'] = Rgba.Hex("#d4cebd"), ['m'] = Rgba.Hex("#a8a290"), ['n'] = Rgba.Hex("#7f7a6b"),
    };

    static TileDetail[] GrassDetails =>
    [
        new() { Name = "daisies", Grows = true, Colours = DetailColours, Rows = [".w......", "wgw.....", ".W....w.", ".....wgw", "......W.", "..w.....", ".wgw....", "..W....."] },
        new() { Name = "daisies", Grows = true, Colours = DetailColours, Rows = [".....w.", ".w..wgw", "wgw..W.", ".W....."] },
        new() { Name = "buttercups", Grows = true, Colours = DetailColours, Rows = ["..y.....", ".yoy....", "..Y.....", "......y.", ".....yoy", ".y....Y.", "yoy.....", ".Y......"] },
        new() { Name = "mixed", Grows = true, Colours = DetailColours, Rows = [".w.......", "wgw....w.", ".W....wgw", ".......W.", ".........", "..y......", ".yoy.....", "..Y......"] },
        new() { Name = "sprout", Grows = true, Colours = DetailColours, Rows = ["..L..", ".LlL.", "Llpld", ".dPd.", "..d.."] },
        new() { Name = "sprout", Grows = true, Colours = DetailColours, Rows = [".LL.L", "Lllld", ".dpd.", "..d.."] },
        new() { Name = "pebbles", Colours = DetailColours, Rows = ["ssm..", "mmn..", ".....", "..ssm", "..mmn"] },
        new() { Name = "pebbles", Colours = DetailColours, Rows = ["ssm...", "mmn.sm", "....mn"] },
    ];

    static Rgba[] GrassRamp => [Rgba.Hex("#88a82c"), Rgba.Hex("#98b937"), Rgba.Hex("#a9c93f"), Rgba.Hex("#bdda49"), Rgba.Hex("#d4f05b")];
    static string[] GrassRows =>
    [
        "1122022042020242", "4324042024022203", "2222422224222024", "2201422102243024",
        "2430224020224122", "2240222042214122", "2142222242432102", "4222242402242023",
        "3224234230141024", "2013420142111114", "2201201221014322", "2102222422202342",
        "2432434222202422", "1242242222422420", "0142141102241034", "0120112020130241",
    ];
    static Rgba[] DarkGrassRamp => [Rgba.Hex("#5f842a"), Rgba.Hex("#6b9132"), Rgba.Hex("#739b30"), Rgba.Hex("#83ad3a"), Rgba.Hex("#92bd46")];
    static string[] DarkGrassRows =>
    [
        "4024202432243222", "4222102430124301", "2011222211114322", "2201424212012224",
        "3202242223204322", "2242241012332432", "0124201432332431", "1014014322321430",
        "3202014322231220", "2401110233131321", "1424201432220100", "1222201223311110",
        "1420242432321120", "3221024221330140", "3242114212430331", "0124012233221434",
    ];

    // The meadow's darker grass (decision 0095): the owner's dark tile, under the light grass, which laps over it.
    static GroundLook DarkGrass() => new()
    {
        Tones = [DarkGrassRamp[0], DarkGrassRamp[1], DarkGrassRamp[2], DarkGrassRamp[3]],
        Edge = DarkGrassRamp[0], Shadow = Rgba.Hex("#4c6e24"), DeepShadow = Rgba.Hex("#2f4c1e"),
        Tile = new TileLook { Style = TileStyle.Drawn, Salt = 0x6A59, Lies = 0, Designs = 4, Ramp = DarkGrassRamp, Rows = DarkGrassRows },
        Patches = 0,
        Fringe = true,
    };

    // The meadow's bare earth (decision 0095): the game's earth, its tile made from the grass's own marks; the grass and
    // the darker grass lap over it, its line of shade under them.
    static GroundLook MeadowEarth() => new()
    {
        Tones = [Palette.Earth[0], Palette.Earth[1], Palette.Earth[2], Palette.Earth[3]],
        Edge = Palette.Earth[0], Shadow = Rgba.Hex("#4e3a2e"), DeepShadow = Rgba.Hex("#3a2a22"),
        Tile = new TileLook { Style = TileStyle.Drawn, Salt = 0x6A5A, Lies = 0, Designs = 4, Ramp = Palette.Earth, Rows = TileLook.EarthRows(GrassRows, 0x6A5A) },
        Patches = 0,
    };

    // The spring's clear water (decision 0108), as the owner chose it in tools/mockups/look_water_alive.py (A3): its tones,
    // and the shells, starfish and pebbles on its floor.
    static ClearLook SpringClear() => new()
    {
        // The mock-up's tones a little bluer, by what the day's warm light (Daylight.Sun) takes: under it they are the mock-up's.
        Ramp = [Rgba.Hex("#1f93ac"), Rgba.Hex("#27a5bc"), Rgba.Hex("#32b2c7"), Rgba.Hex("#42bfd1"), Rgba.Hex("#58ccdb"), Rgba.Hex("#74d9e6")],
        Floor = Tiles.SkySilt,
        Things =
        [
            new() { Name = "scallop", Colours = ShellColours, Rows = ["..aaa..", ".abbba.", "abcbcba", "abcbcba", ".bcbcb.", "..ccc.."] },
            new() { Name = "curled shell", Colours = ShellColours, Rows = ["..dd...", ".daad..", "dabbad.", ".dbcbd.", "..dcc.d", "....dd."] },
            new() { Name = "starfish", Colours = ShellColours, Rows = ["...e...", "..eee..", "eeefeee", ".eefee.", ".ee.ee.", "e.....e"] },
            new() { Name = "pebble", Colours = ShellColours, Rows = [".hhh.", "hhggh", "hgggi", ".iii."] },
            new() { Name = "small pebble", Colours = ShellColours, Rows = ["hh.", "hgi", ".i."] },
            new() { Name = "small shell", Colours = ShellColours, Rows = [".aa.", "abba", "abca", ".cc."] },
        ],
        Ripple = Rgba.Hex("#a6e8ee"), RippleEnd = Rgba.Hex("#6ccfdd"), Glint = Rgba.Hex("#ffffff"), GlintArm = Rgba.Hex("#c8f0e8"),
    };

    // The oasis's water as it moves (decision 0128, tools/mockups/oasis.py): pale at its shore, teal and then deep, its bottom the oasis's own sand with weed and shells on it.
    static LivingLook SpringLiving() => new()
    {
        Tints = [Rgba.Hex("#bfe0bd"), Rgba.Hex("#93d2bb"), Rgba.Hex("#66bcae"), Rgba.Hex("#45a49f"), Rgba.Hex("#328c91"), Rgba.Hex("#287682"), Rgba.Hex("#205f70")],
        Bottom = Tiles.SkySilt, Rim = Rgba.Hex("#def0d6"), RimLight = Rgba.Hex("#f6fcea"),
        Glint = Rgba.Hex("#a8ded0"), Bright = Rgba.Hex("#f4fff6"), Sky = Rgba.Hex("#c4e2de"), Mirrors = 0.66f,
        Things = SpringClear().Things, Weed = [Rgba.Hex("#1f4a40"), Rgba.Hex("#2c6350"), Rgba.Hex("#3f7f5a"), Rgba.Hex("#5b9a62")], FishOneTo = 12,
    };

    // The forest's path and its brook (decision 0131, tools/mockups/forest.py): trodden earth with leaves on it, and dark water in banks of earth, clear at its sides, that runs.
    static GroundLook TroddenEarth() => new()
    {
        Tones = [Palette.Soil[1], Palette.Soil[2], Palette.Soil[3], Palette.Soil[4]],
        Edge = Palette.Soil[1], Shadow = Rgba.Hex("#45302a"), DeepShadow = Rgba.Hex("#342420"),
        Tile = new TileLook
        {
            Style = TileStyle.Soil, Salt = 0x6A5C, Lies = 0, Designs = 4, Ramp = Palette.Soil, Rows = TileLook.EarthRows(GrassRows, 0x6A5C),
            Details = PathThings, DetailsOneIn = 2,
        },
        Patches = 0,
    };

    // Leaves, green ones and gold, and small stones.
    static TileDetail[] PathThings =>
    [
        new() { Name = "leaves", Colours = PathColours, Rows = [".gg....", "ghi....", ".hi..j.", "....jkl", ".....l."] },
        new() { Name = "leaves", Colours = PathColours, Rows = ["...jj..", "gh.klm.", ".i..m..", "......g", ".....hi"] },
        new() { Name = "leaves", Colours = PathColours, Rows = [".j...", "jkl..", ".lm..", "...gg", "..ghi"] },
        new() { Name = "leaf", Colours = PathColours, Rows = [".gg.", "ghhi", ".hi."] },
        new() { Name = "leaf", Colours = PathColours, Rows = [".jj.", "jkkl", ".lm."] },
        new() { Name = "stones", Colours = PathColours, Rows = [".ab...", "abcd..", ".cd.ab", "....cd"] },
    ];

    static Dictionary<char, Rgba> PathColours => new()
    {
        ['a'] = Rgba.Hex("#dcd2c6"), ['b'] = Rgba.Hex("#aba098"), ['c'] = Rgba.Hex("#857a78"), ['d'] = Rgba.Hex("#4a3630"),
        ['g'] = Rgba.Hex("#7fae4a"), ['h'] = Rgba.Hex("#527c38"), ['i'] = Rgba.Hex("#33502c"),
        ['j'] = Rgba.Hex("#f0b648"), ['k'] = Rgba.Hex("#d8842e"), ['l'] = Rgba.Hex("#a8541f"), ['m'] = Rgba.Hex("#5a3222"),
    };

    static LivingLook BrookLiving() => new()
    {
        Tints = [Rgba.Hex("#4f7f6c"), Rgba.Hex("#35706c"), Rgba.Hex("#245c66"), Rgba.Hex("#1a4659"), Rgba.Hex("#13354a"), Rgba.Hex("#0f283d")],
        Bottom = Tiles.ForestPath, Deepest = 17, Show = 0.30f, Flows = 15,
        Banks = [Rgba.Hex("#241a1c"), Rgba.Hex("#3a2a26"), Rgba.Hex("#543c30"), Rgba.Hex("#74553e"), Rgba.Hex("#94704e")],
        Rim = Rgba.Hex("#96c2be"), Glint = Rgba.Hex("#78b0bc"), Bright = Rgba.Hex("#e2f6f6"), Sky = Rgba.Hex("#96c4be"), Mirrors = 0.62f,
        Things = [new() { Name = "stones", Colours = PathColours, Rows = [".ab...", "abcd..", ".cd.ab", "....cd"] }], ThingsOneIn = 2,
    };

    static GroundLook GroveFloor(string dark, string low, string body, string light) => new()
    {
        Tones = [Rgba.Hex(dark), Rgba.Hex(low), Rgba.Hex(body), Rgba.Hex(light)], Edge = Rgba.Hex(low), Shadow = Rgba.Hex(dark), DeepShadow = Rgba.Hex(dark), Grain = 0, Patches = 0,
    };

    static GroundLook GroveGrass()
    {
        GroundLook grass = Grass([], 0);
        static Rgba Fresher(Rgba c) => new((byte)Math.Min(255, c.R * 261 >> 8), (byte)Math.Min(255, c.G * 258 >> 8), (byte)Math.Min(255, c.B * 264 >> 8));
        return grass with { Tones = [.. grass.Tones.Select(Fresher)], Edge = Fresher(grass.Edge), Shadow = Fresher(grass.Shadow), Tile = grass.Tile! with { Ramp = [.. grass.Tile!.Ramp.Select(Fresher)], DetailsOneIn = 60 } };
    }

    // The grass of Amberhollow: the meadow's, warm and a little brown (the mock-up's: 1.12, 0.90, 0.82 of it).
    static GroundLook AmberGrass()
    {
        GroundLook grass = Grass([], 0);
        return grass with { Tones = [.. grass.Tones.Select(Amber)], Edge = Amber(grass.Edge), Shadow = Amber(grass.Shadow), DeepShadow = Amber(grass.DeepShadow), Tile = grass.Tile! with { Ramp = [.. grass.Tile!.Ramp.Select(Amber)], DetailsOneIn = 60 } };
    }

    static GroundLook AmberEarth()
    {
        GroundLook earth = MeadowEarth();
        static Rgba Warmer(Rgba c) => new((byte)Math.Min(255, c.R * 263 >> 8), (byte)(c.G * 246 >> 8), (byte)(c.B * 236 >> 8));
        return earth with { Tones = [.. earth.Tones.Select(Warmer)], Edge = Warmer(earth.Edge), Shadow = Warmer(earth.Shadow), Tile = earth.Tile == null ? null : earth.Tile with { Ramp = [.. earth.Tile.Ramp.Select(Warmer)] } };
    }

    static Rgba Amber(Rgba c) => new((byte)Math.Min(255, c.R * 287 >> 8), (byte)(c.G * 230 >> 8), (byte)(c.B * 210 >> 8));

    // The brook and the pond of the Blushgrove (decision 0137, tools/mockups/blushgrove.py): shallow and green over sand; its fish are koi (OpenWater.Koi.cs).
    static LivingLook KoiLiving() => new()
    {
        Tints = [Rgba.Hex("#b4e2c6"), Rgba.Hex("#8ed0b8"), Rgba.Hex("#6bbcac"), Rgba.Hex("#52a5a0"), Rgba.Hex("#418e94"), Rgba.Hex("#377a87"), Rgba.Hex("#30697a")],
        DuskTints = [Rgba.Hex("#f0b0c4"), Rgba.Hex("#d592bc"), Rgba.Hex("#a87cb8"), Rgba.Hex("#7a6cb0"), Rgba.Hex("#5c60a4"), Rgba.Hex("#4a5696"), Rgba.Hex("#404c86")],
        Bottom = Tiles.SkySilt, Deepest = 34, Show = 0.56f, Seen = 0.46f, Calm = 0.78f, RimLight = Rgba.Hex("#f6fcea"), KoiOneTo = 15,
        Glint = Rgba.Hex("#c4dad4"), Bright = Rgba.Hex("#fff6f4"), Sky = Rgba.Hex("#d6ced6"), Mirrors = 0.56f,
        Things = SpringClear().Things, ThingsOneIn = 5,
    };

    // Its hot spring: milky, so little of its bottom is seen, and light where it comes up.
    static LivingLook MilkLiving() => new()
    {
        Tints = [Rgba.Hex("#d6f2ea"), Rgba.Hex("#c0e8de"), Rgba.Hex("#aadfd6"), Rgba.Hex("#8dcfca"), Rgba.Hex("#7cc4c2"), Rgba.Hex("#79c1c0")],
        Bottom = Tiles.StoneGround, Deepest = 22, Show = 0.10f, Seen = 0.40f, Calm = 0.9f, Rim = Rgba.Hex("#ecf8f0"),
        Glint = Rgba.Hex("#e2f6f0"), Bright = Rgba.Hex("#fffffc"), Sky = Rgba.Hex("#eeeeec"), Mirrors = 0.22f,
    };

    // The sea of the hidden beach (tools/mockups/cove.py).
    static LivingLook SeaLiving() => new()
    {
        Tints = [Rgba.Hex("#b9dcc0"), Rgba.Hex("#8fd0bf"), Rgba.Hex("#66bfb8"), Rgba.Hex("#47a9ad"), Rgba.Hex("#338fa0"), Rgba.Hex("#277691"), Rgba.Hex("#1f5f7f"), Rgba.Hex("#1a4c6d"), Rgba.Hex("#173d5b")],
        Bottom = Tiles.BeachSand, Deepest = 118, Show = 0.16f, Surf = true,
        Glint = Rgba.Hex("#b0e2d6"), Bright = Rgba.Hex("#f6fff6"), Sky = Rgba.Hex("#c8e8e2"), Mirrors = 0.6f,
        Things = SpringClear().Things, ThingsOneIn = 3, Weed = [Rgba.Hex("#1f4a40"), Rgba.Hex("#2c6350"), Rgba.Hex("#3f7f5a"), Rgba.Hex("#5b9a62")], FishOneTo = 60,
    };

    /// <summary>
    /// The island's sea (decision 0162, the owner's choice of 27 December 2026; tools/mockups/coast.py, its fourth look): as clear as a lagoon over pale sand far out, a shade bluer in the deep, lines of surf coming in over it. Its tones
    /// are the mock-up's two waters' between them.
    /// </summary>
    public static SeaLook HomeWater { get; } = new()
    {
        Kinds = [Tiles.SeaShallows, Tiles.SeaShelf, Tiles.SeaDeep, Tiles.SeaDusk, Tiles.SeaDark, Tiles.SeaNight],
        Tones =
        [
            Rgba.Hex("#c1ebdf"), Rgba.Hex("#97ded7"), Rgba.Hex("#6dcecf"), Rgba.Hex("#4cbac6"), Rgba.Hex("#34a0b9"), Rgba.Hex("#2888ab"),
            Rgba.Hex("#20719a"), Rgba.Hex("#1b5d89"), Rgba.Hex("#184d77"), Rgba.Hex("#143e65"), Rgba.Hex("#103054"), Rgba.Hex("#0d2544"),
        ],
        Bed = Tiles.ShoreSand,
        Weed = [Rgba.Hex("#06262e"), Rgba.Hex("#0f3d3a"), Rgba.Hex("#1c5f4a"), Rgba.Hex("#3f9264"), Rgba.Hex("#7cc47a")],
        Things =
        [
            .. SpringClear().Things,
            new() { Name = "sea star", Rows = ["..a..", "..b..", "aabba", ".bcb.", ".b.b.", "a...a"], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#ffc27a"), ['b'] = Rgba.Hex("#f2904e"), ['c'] = Rgba.Hex("#c9633a") } },
            new() { Name = "red sea star", Rows = ["...a...", "...b...", "aabbbba", ".bcbcb.", "..bbb..", ".bb.bb.", ".a...a."], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#ff9a86"), ['b'] = Rgba.Hex("#e2625c"), ['c'] = Rgba.Hex("#a83c48") } },
        ],
    };

    static Dictionary<char, Rgba> ShellColours => new()
    {
        ['a'] = Rgba.Hex("#f2d9c4"), ['b'] = Rgba.Hex("#e0a98f"), ['c'] = Rgba.Hex("#b97a68"), ['d'] = Rgba.Hex("#fff1e0"),
        ['e'] = Rgba.Hex("#e8b84f"), ['f'] = Rgba.Hex("#c4833a"), ['g'] = Rgba.Hex("#9aa0a2"), ['h'] = Rgba.Hex("#c8ccc8"), ['i'] = Rgba.Hex("#6e7476"),
    };

    static GroundLook OasisSand() => new()
    {
        Tones = [Palette.Sand[0], Palette.Sand[1], Palette.Sand[2], Palette.Sand[3]],
        // Where it bulges over the spring its rim is its own body's tone, so the water lies on it, never sunk into it
        // (decision 0106); its shade, should a water below it ask, is wet sand.
        Edge = Palette.Sand[2], Shadow = Rgba.Hex("#ad8a5a"), DeepShadow = Rgba.Hex("#9c7b4f"),
        Tile = new TileLook
        {
            Style = TileStyle.Dunes, Salt = 0x6A5B, Lies = 0, Designs = 4, Ramp = Palette.Sand, Rows = TileLook.SandRows(GrassRows, 0x6A5B),
            Details = [.. SandTufts, .. SandTufts, .. SandThings], DetailsByWater = 8, DetailsOneIn = 14, DetailsNearWaterOneIn = 4, DetailsGather = true,
        },
        Patches = 0,
    };

    // What lies in the sand (decision 0128, tools/mockups/lively.py): shells, stones, pieces of driftwood, each with a line of the sand's shade under it, down and to the right. They lie in handfuls (TileLook.DetailsGather).
    static TileDetail[] SandThings =>
    [
        new() { Name = "scallop", Rows = [".abb..", "abcbd.", "bacads", ".cddss", "..sss."], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#fff6ea"), ['b'] = Rgba.Hex("#f3cdb8"), ['c'] = Rgba.Hex("#d99a86"), ['d'] = Rgba.Hex("#a8685e"), ['s'] = Palette.Sand[0] } },
        new() { Name = "whelk", Rows = ["..aab..", ".abbcd.", "abcbcds", ".cdddss", "..ssss."], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#fffdf4"), ['b'] = Rgba.Hex("#e9dccb"), ['c'] = Rgba.Hex("#bda795"), ['d'] = Rgba.Hex("#8a7468"), ['s'] = Palette.Sand[0] } },
        new() { Name = "small shell", Rows = ["aab..", "bcbd.", ".ddss", "..ss."], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#fdf0f6"), ['b'] = Rgba.Hex("#dfb7cf"), ['c'] = Rgba.Hex("#b487a8"), ['d'] = Rgba.Hex("#7f5a78"), ['s'] = Palette.Sand[0] } },
        new() { Name = "stone", Rows = [".ab..", "abbc.", "bccds", ".ssss"], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#e4d9d2"), ['b'] = Rgba.Hex("#b7a8a6"), ['c'] = Rgba.Hex("#8b7a80"), ['d'] = Rgba.Hex("#5f505c"), ['s'] = Palette.Sand[0] } },
        new() { Name = "large stone", Rows = [".aab..", "abbbc.", "bbccds", ".cddss", "..sss."], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#efe3d2"), ['b'] = Rgba.Hex("#c6b39c"), ['c'] = Rgba.Hex("#95806f"), ['d'] = Rgba.Hex("#66544d"), ['s'] = Palette.Sand[0] } },
        new() { Name = "pebble", Rows = ["ab.", "cds", ".ss"], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#e8dcd0"), ['b'] = Rgba.Hex("#bba99e"), ['c'] = Rgba.Hex("#97857e"), ['d'] = Rgba.Hex("#66565a"), ['s'] = Palette.Sand[0] } },
        new() { Name = "driftwood, branched", Rows = ["..........ab..", ".......aabbss.", "a...aabbbcss..", "baabbbcccds...", ".bbcccddsss...", "..dddssss.....", "...sss........"], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#d8c3a4"), ['b'] = Rgba.Hex("#ab8f74"), ['c'] = Rgba.Hex("#7d6553"), ['d'] = Rgba.Hex("#513e38"), ['s'] = Palette.Sand[0] } },
        new() { Name = "driftwood, bent", Rows = [".a......ab.", ".ba...abbss", "..babbbcds.", "aabbbccdss.", "bccdddsss..", ".dsssss....", "..s........"], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#d8c3a4"), ['b'] = Rgba.Hex("#ab8f74"), ['c'] = Rgba.Hex("#7d6553"), ['d'] = Rgba.Hex("#513e38"), ['s'] = Palette.Sand[0] } },
        new() { Name = "driftwood", Rows = ["aaaabbab.", "bbcbbccds", ".ddddddss", "..ssssss."], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#d8c3a4"), ['b'] = Rgba.Hex("#ab8f74"), ['c'] = Rgba.Hex("#7d6553"), ['d'] = Rgba.Hex("#513e38"), ['s'] = Palette.Sand[0] } },
        new() { Name = "a chip of wood", Rows = ["...aab.", "aabbcds", "bccddss", ".sssss."], Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#d8c3a4"), ['b'] = Rgba.Hex("#ab8f74"), ['c'] = Rgba.Hex("#7d6553"), ['d'] = Rgba.Hex("#513e38"), ['s'] = Palette.Sand[0] } },
    ];

    // Small patches of grass in the skywell's sand (decision 0108, the owner's pick from tools/mockups/look_oasis10.py: "like
    // pebbles in the old grass", "closer to the water rather than further away"): the grass's palest and middle greens over
    // its darker grass's shade, a pixel of the sand's shade under each, down and to the right. One plain tile in three near
    // the spring holds one, one in two hundred further off.
    static TileDetail[] SandTufts =>
    [
        Tuft([".a.a.", "aabaa", ".bcb."]),
        Tuft(["a..a.", "ab.ab", ".c..c"]),
        Tuft([".a..", "aaba", "abba", ".cc."]),
        Tuft(["..a.a..", ".aabaa.", "abbcbba", ".cc.cc."]),
    ];

    static TileDetail Tuft(string[] rows)
    {
        int w = rows[0].Length;
        string foot = rows[^1];
        var shade = new char[w + 1];
        for (int x = 0; x <= w; x++) shade[x] = x >= 1 && foot[x - 1] != '.' ? 's' : '.';
        string[] all = [.. rows.Select(r => r + "."), new string(shade)];
        return new TileDetail
        {
            Name = "tuft", Rows = all,
            Colours = new Dictionary<char, Rgba> { ['a'] = Rgba.Hex("#d4f05b"), ['b'] = Rgba.Hex("#a9c93f"), ['c'] = Rgba.Hex("#6b9132"), ['s'] = Palette.Sand[1] },
        };
    }

    static GroundLook Grass(Decal[] decals, int decalTiles) => new()
    {
        // Its darkest tone is lifted between two steps of the ramp: a hollow is a deeper green, never a patch of dirt
        // (the lead, after review point 3), and there are fewer of its small dark blotches.
        Tones = [Palette.Meadow[1], Palette.Meadow[2], Palette.Meadow[3], Palette.Meadow[4]],
        Edge = Rgba.Hex("#34702d"), Shadow = Palette.Meadow[0], DeepShadow = Rgba.Hex("#20482a"),
        // A tile of grass repeated (decision 0088): tufts of leaves with a speck of shade at their foot, on the body.
        Tile = GrassTile(),
        Patches = 0,
        Fringe = true,
        Decals = decals, DecalTiles = decalTiles,
    };

    // The grounds open to the sky that are another's open-air kind, and whose look is that one's (decision 0072).
    // Grass under the sky is grass with less bare earth showing through (GroundLook.Bare), and in nothing else unlike it.
    static readonly (ushort Sky, ushort Of, int? Bare)[] SkyOf = [(Tiles.SkyGrass, Tiles.Grass, null)];

    static readonly Dictionary<ushort, WallLook> walls = new()
    {
        [Tiles.EarthWall] = new WallLook
        {
            Crack = Rgba.Hex("#4a2c22"), Shade = Rgba.Hex("#653f28"), Mid = Palette.Ochre[3], Light = Rgba.Hex("#83552e"), Glint = Rgba.Hex("#966636"),
            RimDark = Palette.Ochre[2], RimLight = Rgba.Hex("#83552e"),
            Rubble = Palette.Ochre[4],
        },
        [Tiles.StoneWall] = new WallLook
        {
            // Darker throughout than the slate it stands on, whose darkest tone is #5b5a75: a wall of slate
            // on a floor of slate must not be the floor's colour anywhere.
            Crack = Rgba.Hex("#282439"), Shade = Rgba.Hex("#3d3854"), Mid = Rgba.Hex("#46415f"), Light = Rgba.Hex("#504b6c"), Glint = Rgba.Hex("#5d587e"),
            RimDark = Rgba.Hex("#423d5b"), RimLight = Rgba.Hex("#565177"),
            Rubble = Palette.Stone[3],
        },
        [Tiles.RimstoneWall] = new WallLook
        {
            // Darker throughout than the rimstone ground, whose darkest tone is #3d5759, and teal as it is.
            Crack = Rgba.Hex("#132225"), Shade = Rgba.Hex("#1b2e31"), Mid = Rgba.Hex("#21373a"), Light = Rgba.Hex("#283f42"), Glint = Rgba.Hex("#30494c"),
            RimDark = Rgba.Hex("#25393c"), RimLight = Rgba.Hex("#2d4447"),
            Rubble = Rgba.Hex("#5a7a7c"),
        },
        [Tiles.MossrockWall] = new WallLook
        {
            // Darker throughout than the loam it stands on, whose darkest tone is #50553a, and olive as it is.
            Crack = Rgba.Hex("#1c2219"), Shade = Rgba.Hex("#29311f"), Mid = Rgba.Hex("#313a25"), Light = Rgba.Hex("#3a442b"), Glint = Rgba.Hex("#465233"),
            RimDark = Rgba.Hex("#2f3824"), RimLight = Rgba.Hex("#3b452d"),
            Rubble = Rgba.Hex("#6a7350"),
        },
        [Tiles.BasaltWall] = new WallLook
        {
            // A cool charcoal, darker throughout than the ash it stands on (darkest #6c7586), and a grey under a
            // torch, as the ash is (round G).
            Crack = Rgba.Hex("#1e2028"), Shade = Rgba.Hex("#282b34"), Mid = Rgba.Hex("#30343e"), Light = Rgba.Hex("#3a3e49"), Glint = Rgba.Hex("#464b57"),
            RimDark = Rgba.Hex("#2e313b"), RimLight = Rgba.Hex("#383c47"),
            Rubble = Rgba.Hex("#6c7383"),
        },
        [Tiles.DeeprockWall] = new WallLook
        {
            // The great wall: a dark oxblood of its own, at rimstone's own brightness, and darker throughout than
            // the rimstone ground under it (darkest #3d5759). Round one's umber read as clay's earth walls in
            // shadow (docs/art/log.md, round F); red toward violet is no other rock's. Not pushed toward black.
            Crack = Rgba.Hex("#29141d"), Shade = Rgba.Hex("#361b27"), Mid = Rgba.Hex("#3f202e"), Light = Rgba.Hex("#492637"), Glint = Rgba.Hex("#562d41"),
            RimDark = Rgba.Hex("#3b1e2b"), RimLight = Rgba.Hex("#452433"),
            Rubble = Rgba.Hex("#7a5462"),
        },
        [Tiles.ColumnWall] = new WallLook
        {
            // Basalt in columns (decision 0172): drawn column by column (Columns); these are its tones on a map, and what is under it.
            Crack = Rgba.Hex("#2c2a35"), Shade = Rgba.Hex("#383644"), Mid = Rgba.Hex("#474556"), Light = Rgba.Hex("#5a586b"), Glint = Rgba.Hex("#706e83"),
            RimDark = Rgba.Hex("#474556"), RimLight = Rgba.Hex("#5a586b"),
            Rubble = Rgba.Hex("#706e83"), Columns = Columns,
        },
        [Tiles.SaltstoneWall] = new WallLook
        {
            // The coast's own rock (decisions 0163 and 0164): a warm sandstone, the lightest rock there is, so that it reads as rock in the whole sky's day beside sand and sea; the brown of the rock in
            // the coast the owner chose, a little paler and less red than clay's earth; darker throughout than the sand it stands on (whose darkest tone is #a47a55).
            Crack = Rgba.Hex("#4c3324"), Shade = Rgba.Hex("#684a31"), Mid = Rgba.Hex("#7c5a3a"), Light = Rgba.Hex("#8e6a44"), Glint = Rgba.Hex("#a27b50"),
            RimDark = Rgba.Hex("#775637"), RimLight = Rgba.Hex("#98744b"),
            Rubble = Rgba.Hex("#bfa27a"),
        },
        [Tiles.TurfrockWall] = new WallLook
        {
            // Rock with turf on its top: a face of moss-grown rock, and the stones of its top in the leaf's greens, darker
            // than the grass and the loam beside it. Laid only by the turfed edge of a place, the owner's to choose.
            Crack = Rgba.Hex("#1b2219"), Shade = Rgba.Hex("#28321f"), Mid = Rgba.Hex("#2b3522"), Light = Rgba.Hex("#2f3a25"), Glint = Rgba.Hex("#343f28"),
            RimDark = Rgba.Hex("#24452c"), RimLight = Rgba.Hex("#2d5834"),
            Rubble = Rgba.Hex("#5f7a48"),
        },
    };

// The walls that are built (decision 0111). Their tones by a rock's names are for the map and for the floor under them.
    static WallLook BuiltOf(BuiltLook built)
    {
        Rgba[] tones = built.Timber ?? built.Stone;
        return new WallLook
        {
            Crack = tones[1], Shade = tones[2], Mid = tones[3], Light = tones[4], Glint = tones[5], RimDark = tones[4], RimLight = tones[5], Rubble = tones[3], Built = built,
        };
    }

    // The floors, each its tree's wood (decision 0109, the owner: "Regular trees can be turned into farmhouse boards. Palms into
    // Parquet. And Cherry blossoms (added later) into Herringbone. Pines (added later) into Cabin Boards").
    static readonly Dictionary<ushort, FloorLook> floors = new()
    {
        [Tiles.OakFloor] = new FloorLook { Wood = Palette.Honey, Boards = BuiltTextures.Farmhouse },
        [Tiles.PalmFloor] = new FloorLook { Wood = Palette.Honey, Boards = BuiltTextures.Parquet },
        [Tiles.CherryFloor] = new FloorLook { Wood = Palette.Cherry, Boards = BuiltTextures.Herringbone },
        [Tiles.PineFloor] = new FloorLook { Wood = Palette.Walnut, Boards = BuiltTextures.Cabin },
        // Driftwood, bleached by the sea, laid across as a walk over sand is (decision 0168).
        [Tiles.DriftFloor] = new FloorLook { Wood = Palette.Bleached, Boards = FindDrawings.Boardwalk },
    };

    static readonly FloorLook?[] floorById = new FloorLook?[Tiles.Count];
    static readonly GroundLook?[] groundById = new GroundLook?[Tiles.Count];
    static readonly WallLook?[] wallById = new WallLook?[Tiles.Count];
    static readonly ushort[] materialById = new ushort[Tiles.Count];
    static readonly ushort[] textureById = new ushort[Tiles.Count];

    static TerrainLooks()
    {
        for (int i = 0; i < materialById.Length; i++) materialById[i] = (ushort)i;
        foreach (var (kind, look) in grounds) groundById[kind] = look;
        foreach (var (sky, of, bare) in SkyOf)
        {
            groundById[sky] = bare is { } own ? groundById[of]! with { Bare = own } : groundById[of];
            materialById[sky] = of;
        }
        // The sand under the coast's rock is the shore's sand under a roof (decision 0163): one material, a look of its own.
        materialById[Tiles.DriftSand] = Tiles.ShoreSand;
        // What lies on a Starwell's bottom is all under one water.
        for (ushort kind = Tiles.StarWater; kind <= Tiles.StarHeartGiven; kind++) (groundById[kind], materialById[kind]) = (groundById[Tiles.StarWater], Tiles.StarWater);
        foreach (var (kind, look) in walls) wallById[kind] = look;
        // The temple's floor: every kind of it is of its slabs' own tones, and is painted by TerrainPainter.Slabs.cs.
        for (ushort slab = Tiles.TempleFloor; slab <= Tiles.OldPavingBroken; slab++)
            groundById[slab] = new GroundLook { Tones = Palette.Slab[2..6], Edge = Palette.Slab[2], Shadow = Palette.Slab[1], DeepShadow = Palette.Slab[0], Grain = 0, Patches = 0 };
        for (ushort kind = Tiles.BloomHeart; kind < Tiles.Count; kind++)
            if (Tiles.IsHouseFloor(kind)) groundById[kind] = groundById[Tiles.TempleFloor];
        wallById[Tiles.TempleWall] = BuiltOf(new BuiltLook { Stone = Palette.TempleStone[..7], Face = BuiltTextures.CastleFace, Mossy = true });
        wallById[Tiles.CastleWall] = BuiltOf(new BuiltLook { Stone = Palette.Castle, Face = BuiltTextures.CastleFace });
        wallById[Tiles.TimberWall] = BuiltOf(new BuiltLook { Stone = Palette.Rubblestone, Timber = Palette.Beam, Face = BuiltTextures.TimberFace });
        // The Blushgrove's house (decision 0137) is a picture to a wall (TerrainPainter.Patches.cs); it is lit as every wall that is built.
        wallById[Tiles.TavernWall1] = wallById[Tiles.TavernWall2] = BuiltOf(new BuiltLook { Stone = Palette.Rubblestone, Timber = Palette.Beam, Face = BuiltTextures.TimberFace });
        wallById[Tiles.GroveWall] = BuiltOf(new BuiltLook { Stone = Palette.Rubblestone, Timber = Palette.Beam, Face = BuiltTextures.TimberFace });
        foreach (var (kind, look) in floors) floorById[kind] = look;
        for (int i = 0; i < textureById.Length; i++) textureById[i] = materialById[i];
        // Grass strewn with fallen petals is the grass itself under them (review 1, S6).
        textureById[Tiles.SkyPetalfall] = Tiles.Grass;
    }

    /// <summary>
    /// The material a ground's body is textured as: its own, but for a ground that is another with its own details over
    /// it (fallen petals on grass), whose swaths, clover, blotches and earth run on from the other's across the line
    /// between them. Its details stay its own material's (Material).
    /// </summary>
    public static ushort Texture(ushort kind) => textureById[kind];

    /// <summary>
    /// The tile a ground's look is first of: itself, or for a ground open to the sky that is another's open-air kind,
    /// that one (decision 0072). Grain, patches and details take it for their salt, so the two are one material.
    /// </summary>
    public static ushort Material(ushort kind) => materialById[kind];

    /// <summary>The look of a kind of ground. It is an error to ask for one that has none.</summary>
    public static GroundLook Ground(ushort kind) => groundById[kind]
        ?? throw new ArgumentException($"The ground '{Tiles.Of(kind).Name}' has no look in TerrainLooks.");

    public static WallLook Wall(ushort kind) => wallById[kind]
        ?? throw new ArgumentException($"The wall '{Tiles.Of(kind).Name}' has no look in TerrainLooks.");

    /// <summary>The look of a floor laid over the ground. It is an error to ask for one that has none.</summary>
    public static FloorLook Floor(ushort kind) => floorById[kind]
        ?? throw new ArgumentException($"The floor '{Tiles.Of(kind).Name}' has no look in TerrainLooks.");

    public static bool HasFloor(ushort kind) => kind < floorById.Length && floorById[kind] != null;

    public static bool HasGround(ushort kind) => kind < groundById.Length && groundById[kind] != null;

    public static bool HasWall(ushort kind) => kind < wallById.Length && wallById[kind] != null;

    // Hairline cracks and small stones, in the clay's own tones: d is a tone darker than the ground, D is its
    // edge tone, l is lighter.
    static Decal[] ClayDecals()
    {
        var pal = new Pal { { 'd', Palette.Clay[3] }, { 'D', Rgba.Hex("#96564e") }, { 'l', Palette.Clay[5] }, { 'm', Rgba.Hex("#b77260") } };
        return
        [
            new Decal("crack-fork", ["d.......", ".D......", "..DD....", "....D...", "...d.D..", "..d...Dd", ".d......"], pal),
            new Decal("crack-down", ["..d..", "..D..", ".D...", ".D...", "d.D..", "...D.", "...d."], pal),
            new Decal("crack-across", ["dD.......", "..DD..d..", "....DD...", "......Dd."], pal),
            new Decal("crack-short", ["d...", ".DD.", "...d"], pal),
            new Decal("crack-wye", ["D....d", ".D..D.", "..DD..", "..D...", ".d...."], pal),
            new Decal("crack-hook", ["..dD.", ".D...", ".D...", "..DDd"], pal),
            new Decal("stone-round", [".ll.", "lmmD", ".DD."], pal),
            new Decal("stones-two", ["l....", "mD.l.", "...mD"], pal),
        ];
    }

    // The slate's cracks and chips, in rimstone's tones.
    static Decal[] RimstoneDecals()
    {
        var pal = new Pal { { 'd', Rgba.Hex("#47506c") }, { 'D', Rgba.Hex("#404862") }, { 'l', Rgba.Hex("#6a7394") }, { 'm', Rgba.Hex("#5a6383") } };
        return
        [
            new Decal("crack-fork", ["D......", ".D.....", "..Dd...", "....D..", "...d.D.", "..d...d"], pal),
            new Decal("crack-down", [".D.", ".D.", "D..", "D..", ".d."], pal),
            new Decal("seam", ["dDDDDd", "......"], pal),
            new Decal("chips", ["l...", "mD.l", "...m"], pal),
        ];
    }

    // Tufts of moss and the odd pale stone on the loam.
    static Decal[] LoamDecals()
    {
        var pal = new Pal { { 'd', Rgba.Hex("#50553a") }, { 'D', Rgba.Hex("#474b33") }, { 'g', Rgba.Hex("#6f7b46") }, { 'G', Rgba.Hex("#7d8a4e") } };
        return
        [
            new Decal("tuft", [".g.", "gGg", ".D."], pal),
            new Decal("tufts", ["g...", "Gg.g", ".D.G"], pal),
            new Decal("crack", ["D....", ".DD..", "...Dd"], pal),
            new Decal("rot", ["dD.", ".Dd"], pal),
        ];
    }

    // Cinders and drifts on the ash.
    static Decal[] AshDecals()
    {
        var pal = new Pal { { 'd', Rgba.Hex("#6c7586") }, { 'D', Rgba.Hex("#646c7c") }, { 'c', Rgba.Hex("#474b58") }, { 'l', Rgba.Hex("#959eb0") } };
        return
        [
            new Decal("cinder", [".c.", "cDc"], pal),
            new Decal("cinders", ["c...", "D.c.", "...c"], pal),
            new Decal("drift", ["llll.", ".dddd"], pal),
            new Decal("crack", ["D.....", ".DD...", "...Dd."], pal),
        ];
    }

    // Short level strokes of light on still water, its glints: nothing moves.
    static Decal[] WaterDecals(Rgba glint, Rgba bright)
    {
        var pal = new Pal { { 'g', glint }, { 'G', bright } };
        return
        [
            new Decal("glint", ["gGGg"], pal),
            new Decal("glint-short", ["gG"], pal),
            new Decal("glints", ["gGg...", "....gg"], pal),
            new Decal("glint-long", ["ggGGg"], pal),
        ];
    }

    // Ripple marks and pebbles on a bank of silt.
    static Decal[] SiltDecals()
    {
        var pal = new Pal { { 'd', Rgba.Hex("#8a7c70") }, { 'D', Rgba.Hex("#7a6d64") }, { 'l', Rgba.Hex("#c2b59a") }, { 's', Palette.Stone[3] }, { 'S', Palette.Stone[4] } };
        return
        [
            new Decal("ripples", ["dDDd....", "...dDDd.", "........", ".dDDd..."], pal),
            new Decal("ripple", ["dDDDd"], pal),
            new Decal("pebble", [".S.", "sSd"], pal),
            new Decal("pebbles", ["S...", "sd.S", "...s"], pal),
            new Decal("pale", ["ll.", ".ll"], pal),
        ];
    }

    // Fallen petals on grass, single and in small drifts, in two of the blossom's tones.
    static Decal[] PetalDecals()
    {
        var pal = new Pal { { 'p', Palette.Blossom[4] }, { 'P', Palette.Blossom[5] }, { 'r', Palette.Blossom[3] }, { 'l', Palette.Meadow[5] } };
        return
        [
            new Decal("petal", ["Pp", "pr"], pal),
            new Decal("petals", ["P...", "pr.P", "...p"], pal),
            new Decal("drift", [".Pp..", "PprPp", ".rpr."], pal),
            new Decal("petal-one", ["Pp"], pal),
            new Decal("tuft", ["l.P", "lpr"], pal),
            new Decal("petals-three", ["P.p", ".r.", "p.P"], pal),
        ];
    }

    static Decal[] SlateDecals()
    {
        var pal = new Pal { { 'd', Rgba.Hex("#5b5a75") }, { 'D', Rgba.Hex("#504f69") }, { 'l', Palette.Stone[4] }, { 'm', Rgba.Hex("#737294") } };
        return
        [
            new Decal("crack-fork", ["D......", ".D.....", "..Dd...", "....D..", "...d.D.", "..d...d"], pal),
            new Decal("crack-step", ["DD....", "..D...", "..DDd.", ".....d"], pal),
            new Decal("crack-down", [".D.", ".D.", "D..", "D..", ".d."], pal),
            new Decal("seam", ["dDDDDd", "......"], pal),
            new Decal("chip", ["lm", "mD"], pal),
            new Decal("chips", ["l...", "mD.l", "...m"], pal),
        ];
    }
}
