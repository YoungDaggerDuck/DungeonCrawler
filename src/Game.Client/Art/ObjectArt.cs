// Objects: what is placed on the ground and stands there. Each is a small picture with hard edges, anchored
// at the middle of the south edge of its tile, which is its base line (engine guide §5.5).
//
// Some objects lie flat (TileKind.Flat): roots, loose stones, what they leave when taken, and moss just planted.
// They are painted with the ground, inside their own tile (FlatSpot), so that whatever stands on them is drawn over
// them and they never reach past the tile a change repaints.
//
// A torch's flame is drawn from the clock (engine guide §5.10): it has a few frames, and which one shows
// comes from the time and the torch's place, so a thousand torches flicker out of step and nothing is stored.
// A glowcap's caps are its glow picture: mossdeep's light (decision 0049).
//
// A kind may have several designs, and may be mirrored (decision 0076), so that a field of flowers is no row of copies:
// a tile takes its design by a hash of its place, for a kind strewn side by side from the half of the list that goes
// with its square of a chessboard (as the ground's details do, TerrainPainter.DetailOf), so two side by side never
// match, else from all its designs alike; and is mirrored by another bit. A picture of a kind is one of Pictures(kind): its design, its mirroring and its frame (PictureAt). The trees of
// natural places, which have designs and sway, are in ObjectArt.Trees.cs.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art;

public static partial class ObjectArt
{
    public const int TorchFrames = 4;

    /// <summary>A standing torch: a stake with an iron cup. Its flame is its glow picture.</summary>
    public static Picture Torch(int frame)
    {
        Rgba[] f = Palette.Flame, w = Palette.Wood, m = Palette.Metal;
        var pal = new Pal
        {
            { 'W', f[5] }, { 'Y', f[4] }, { 'y', f[3] }, { 'o', f[2] }, { 'r', f[1] },
            { 'b', w[1] }, { 'B', w[2] }, { 'l', w[3] }, { 'n', m[1] }, { 'm', m[2] }, { 'M', m[3] }, { 'G', m[4] },
        };
        string[][] flames =
        [
            ["...y...", "..yYy..", "..yWy..", ".oyWyo.", ".oYWYo.", ".royor.", "..rrr.."],
            ["..y....", "..yY...", "..yWy..", ".oyWYo.", ".oYWyo.", ".royor.", "..rrr.."],
            ["...y...", "...Yy..", "..yWy..", ".oYWyo.", ".oyWYo.", ".roYor.", "..rrr.."],
            ["....y..", "...Yy..", "..yWy..", ".oyWyo.", ".oYWYo.", ".royor.", "..rrr.."],
        ];
        string[] stand =
        [
            "mGMMMmn",
            ".mMMmn.",
            "..mMn..",
            "..bBl..",
            "..bBl..",
            "..bBl..",
            "..bBl..",
            "..bBl..",
            "..bBl..",
            ".bbBll.",
        ];
        string[] flame = flames[frame % TorchFrames];
        var colour = new PixelCanvas(7, flame.Length - 1 + stand.Length);
        Sprites.Stamp(colour, stand, pal, 0, flame.Length - 1);
        var glow = new PixelCanvas(colour.Width, colour.Height);
        Sprites.Stamp(colour, flame, pal, 0, 0);
        Sprites.Stamp(glow, flame, pal, 0, 0);
        return new Picture(colour, 3, colour.Height + 3, glow) { ShadowWidth = 9 };
    }

    /// <summary>
    /// Roots growing out of the earth onto the floor: two thick arches of root and a small loop, each lit along its
    /// top from the upper left and dark on its underside, so that they read as roots and not as scratches. They lie
    /// flat.
    /// </summary>
    public static Picture Roots()
    {
        Rgba[] w = Palette.Wood;
        var pal = new Pal { { 'd', w[1] }, { 'm', w[2] }, { 'l', w[3] }, { 'h', w[4] }, { 'H', w[5] } };
        string[] rows =
        [
            "......hHh.......",
            "....hHllmmd.....",
            "...hlmd..dmd....",
            "..hlmd....dmd.hh",
            "..lmd......mdhlm",
            ".hlmd......dmlmd",
            ".lmd..hHh..dmmd.",
            "hlmd.hlmmd..dd..",
            "lmd..lmd.md.....",
            "md...md...d.....",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 8, colour.Height + 3);
    }

    /// <summary>
    /// Three stones lying loose, a large, a middling and a small, in the stone's lighter tones: lit on their tops
    /// from the upper left, dark only along their feet, so that on lit clay they read as stones and not as holes.
    /// They lie flat.
    /// </summary>
    public static Picture LooseStones()
    {
        Rgba[] s = Palette.Stone;
        var pal = new Pal { { 'd', s[1] }, { 'm', s[2] }, { 'l', s[3] }, { 'h', s[4] }, { 'H', s[5] } };
        string[] rows =
        [
            ".hHh.........",
            "hHhll....hHl.",
            "hhllll..hhllm",
            "llllllm.lllmm",
            "mlllmmm.mllmd",
            ".mmmmmd..mmd.",
            "..dddd.hHl...",
            "......hllmm..",
            "......dmmmd..",
            ".......ddd...",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 6, colour.Height + 3);
    }

    /// <summary>
    /// What roots cut leave (decision 0066): the stub they grew from, cut off flat and low. Its cut face, seen from above,
    /// is the wood's middle tone with a ring a step lighter round a dark heart, in a rim of bark; below it a band of bark,
    /// lit on its left; and at its foot the roots it fed spread out sideways along the floor, lit on their tops, as the
    /// roots were. It lies flat.
    /// </summary>
    public static Picture RootStump()
    {
        Rgba[] w = Palette.Wood;
        var pal = new Pal { { 'd', w[1] }, { 'm', w[2] }, { 'l', w[3] }, { 'h', w[4] } };
        string[] rows =
        [
            "................",
            "................",
            ".....dddddd.....",
            "...ddmmmmmmdd...",
            "..dmmllllllmmd..",
            "..dmlmmddmmlmd..",
            "..dmmllllllmmd..",
            "..ldmmmmmmmmdd..",
            "hhlmdmdmmdmdmlhh",
            "ddmd........dmdd",
            "................",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 8, colour.Height + 3);
    }

    /// <summary>
    /// What loose stones taken leave (decision 0066): a scatter of small chips and grit in the stone's tones, lit on
    /// their tops, too small to take up. It lies flat.
    /// </summary>
    public static Picture StoneChips()
    {
        Rgba[] s = Palette.Stone;
        var pal = new Pal { { 'd', s[1] }, { 'm', s[2] }, { 'l', s[3] }, { 'h', s[4] }, { 'H', s[5] } };
        string[] rows =
        [
            ".............",
            "..hl.....h...",
            "..md....hlm..",
            ".........d...",
            "hl...h.......",
            "md..hHl...hl.",
            "....mmd...md.",
            ".......l.....",
            "..h.......h..",
            "..d..........",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 6, colour.Height + 3);
    }

    /// <summary>
    /// Moss just planted (decision 0067): a low tuft in the moss's own greens, lit on its tips from the upper left, as
    /// the moss carried is. It lies flat.
    /// </summary>
    public static Picture MossSprout()
    {
        Rgba[] l = Palette.Leaf;
        var pal = new Pal { { 'g', l[1] }, { 'M', l[2] }, { 'L', l[3] }, { 'a', l[4] }, { 'A', l[5] } };
        string[] rows =
        [
            "..........",
            "....a.....",
            "..a.aA.a..",
            "..LaLaLa..",
            ".gMLMLMLg.",
            "..gMMMMg..",
            "...gggg...",
            "..........",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 5, colour.Height + 4);
    }

    /// <summary>
    /// Moss grown into a clump (decision 0067): a mound of moss with two buds of glowcap rising from it, still closed
    /// and dark, that will open into caps that shine. It stands, and blocks nothing.
    /// </summary>
    public static Picture MossClump()
    {
        Rgba[] l = Palette.Leaf, b = Palette.Bone, c = Palette.Glowcap;
        var pal = new Pal
        {
            { 'g', l[1] }, { 'M', l[2] }, { 'L', l[3] }, { 'a', l[4] },
            { 't', c[0] }, { 'T', c[1] }, { 'p', c[2] }, { 'b', b[1] },
        };
        string[] rows =
        [
            "....Tp...pT.",
            "...tTT...TTt",
            "....b.....b.",
            "..aLb.aa..bL",
            ".aLLLaLLaLLa",
            "aLMLLLMLLMLM",
            "MLMMLMMMLMMg",
            "gMMMMMMMMMg.",
            ".ggggggggg..",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, colour.Width / 2, colour.Height + 3) { ShadowWidth = 10 };
    }

    /// <summary>
    /// A workbench, seen as a wall is (decision 0115): a top of planks with a stone on it over its front, an apron and two legs.
    /// It stops feet, like a fence. The item is the same picture (ItemArt).
    /// </summary>
    public static Picture Workbench()
    {
        PixelCanvas colour = ItemArt.Workbench();
        return new Picture(colour, 8, colour.Height) { ShadowWidth = 16 };
    }

    /// <summary>
    /// A cluster of glowcaps: three pale-stemmed mushrooms whose caps shine a cold sea-green, with dark gills under
    /// them. The caps are the glow picture, so they show in the dark of mossdeep, whose light they are.
    /// </summary>
    public static Picture Glowcap()
    {
        Rgba[] b = Palette.Bone, c = Palette.Glowcap;
        var pal = new Pal
        {
            { 'W', c[4] }, { 'A', c[3] }, { 'a', c[2] }, { 'c', c[0] }, { 'd', c[1] },
            { 'b', b[1] }, { 'B', b[2] },
        };
        string[] rows =
        [
            "...aAAa......",
            "..aAWWAa.....",
            "..cddddc.aAa.",
            "....Bb..aAWAa",
            "....Bb..cdddc",
            ".aAa.Bb..Bb..",
            "aAWAaBb..Bb..",
            "cdddc.Bb.Bb..",
            "..Bb..Bb.Bb..",
            "..BbbbBbBb...",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        var glow = new PixelCanvas(colour.Width, colour.Height);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] is 'W' or 'A' or 'a') glow.SetPixel(x, y, pal[rows[y][x]]);
        return new Picture(colour, colour.Width / 2, colour.Height + 3, glow) { ShadowWidth = 10 };
    }

    /// <summary>Tall reeds on a bank (decision 0071): blades and two seed heads. A figure walks through them.</summary>
    public static Picture Reeds()
    {
        Rgba[] l = Palette.Leaf, w = Palette.Wood;
        var pal = new Pal { { 'g', l[1] }, { 'G', l[2] }, { 'L', l[3] }, { 'a', l[4] }, { 'h', w[1] }, { 'H', w[2] } };
        string[] rows =
        [
            "...H........",
            "...h.....H..",
            "...h.....h..",
            "...L.....h..",
            "..aL..a..L..",
            "..LG..L..G.a",
            "..LG.aL..G.L",
            ".aG..LG.aG.L",
            ".LG..LG.LG.G",
            ".LG.aG..LGLG",
            "aG..LG.aG.LG",
            "LG..LG.LG.G.",
            "LGaLG..LGLG.",
            "GgLGg.aGgG..",
            "GgGg..LGgg..",
            ".gGg.gGgg...",
            "..gggggg....",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 6, colour.Height + 1) { ShadowWidth = 10 };
    }

    /// <summary>
    /// A pale lily on still water (decision 0071): a round pad split to its middle, and a flower that gives the pond its
    /// light. The flower is its glow picture. It lies flat.
    /// </summary>
    public static Picture PaleLily()
    {
        Rgba[] l = Palette.Leaf;
        var pal = new Pal { { 'g', l[1] }, { 'G', l[2] }, { 'L', l[3] }, { 'c', "#62a8a0" }, { 'a', "#a6e0d2" }, { 'A', "#dcf6ee" }, { 'W', "#f4fffa" } };
        string[] rows =
        [
            "....aAa.....",
            "..aAWWAa....",
            "..cAWAac.L..",
            ".gLcaacLLLG.",
            "gLLLGGLLLGGg",
            "gLGG.GLLGGGg",
            ".gGG..GGGGg.",
            "..gg..gggg..",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        var glow = new PixelCanvas(colour.Width, colour.Height);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (rows[y][x] is 'W' or 'A' or 'a') glow.SetPixel(x, y, pal[rows[y][x]]);
        return new Picture(colour, 6, colour.Height + 4, glow);
    }

    /// <summary>
    /// The picture of an object by its kind and the number of its picture (PictureAt): its design, whether it is
    /// mirrored, and its frame (a torch's flame).
    /// </summary>
    public static Picture Paint(ushort kind, int picture)
    {
        int frame = picture % Frames(kind), rest = picture / Frames(kind);
        bool mirrored = Mirrors(kind) == 2 && rest % 2 == 1;
        Picture painted = Design(kind, rest / Mirrors(kind), frame);
        if (!mirrored) return painted;
        return new Picture(Sprites.Mirrored(painted.Colour), painted.Width - 1 - painted.OriginX, painted.OriginY,
            painted.Glow == null ? null : Sprites.Mirrored(painted.Glow)) { ShadowWidth = painted.ShadowWidth, ShadowHeight = painted.ShadowHeight, ShadowTone = painted.ShadowTone, Thins = painted.Thins };
    }

    static Picture Design(ushort kind, int design, int frame) => kind switch
    {
        Tiles.Torch => Torch(frame),
        Tiles.SpentTorch => SpentTorch(),
        Tiles.Fence or Tiles.PicketFence or Tiles.WattleFence => FencePicture(kind, design),
        _ when IsDoor(kind) => DoorPicture(kind, design),
        _ when OfTemple(kind) => TemplePicture(kind, design, frame),
        _ when OfHouse(kind) => HousePicture(kind, design),
        Tiles.Roots => Roots(),
        Tiles.LooseStones => LooseStones(),
        Tiles.Workbench => Workbench(),
        Tiles.Glowcap => Glowcap(),
        Tiles.RootStump => RootStump(),
        Tiles.StoneChips => StoneChips(),
        Tiles.MossSprout => MossSprout(),
        Tiles.MossClump => MossClump(),
        Tiles.Flowers or Tiles.WhiteFlowers or Tiles.PinkFlowers or Tiles.VioletFlowers or Tiles.MagentaFlowers or Tiles.PeachFlowers => Flowers(kind, design),
        Tiles.FlowerStems or Tiles.WhiteStems or Tiles.PinkStems or Tiles.VioletStems or Tiles.MagentaStems or Tiles.PeachStems => FlowerStems(design),
        Tiles.BlueSpikes => BlueSpikes(design),
        Tiles.SpikeStems => SpikeStems(),
        Tiles.BlossomTree => BlossomTree(design, frame),
        Tiles.BareTree => BareTree(design),
        Tiles.Reeds => Reeds(),
        Tiles.PaleLily => PaleLily(),
        Tiles.Greatfern => DrawnPalm(design),
        Tiles.LeafTree => DrawnLeafTree(design),
        Tiles.Bush => Bush(design),
        Tiles.Boulder => Boulder(design),
        Tiles.TallGrass => TallGrass(design),
        Tiles.SeedGrass => SeedGrass(design),
        Tiles.Pampas => Pampas(design),
        Tiles.Foxtails => Foxtails(design),
        Tiles.Sedge => Sedge(design),
        Tiles.Fanleaf => Fanleaf(design),
        Tiles.Birch => DrawnBirch(design, false),
        Tiles.GoldenBirch => DrawnBirch(design, true),
        Tiles.Spruce => Spruce(design, frame),
        Tiles.YoungTree => YoungTree(design, frame),
        Tiles.YoungSpruce => YoungSpruce(design, frame),
        Tiles.TreeStump => TreeStump(design),
        Tiles.LogWest or Tiles.LogMiddle or Tiles.LogEast => LogPiece(kind, design),
        Tiles.LogShortWest or Tiles.LogShortEast => ShortLogPiece(kind, design),
        Tiles.Fern => Fern(design),
        Tiles.Pebbles => Pebbles(design),
        Tiles.Mushrooms => Mushrooms(design),
        Tiles.LeafClump => LeafClump(design),
        Tiles.CutGrass or Tiles.CutSeedGrass or Tiles.CutPampas or Tiles.CutFoxtails or Tiles.CutSedge => CutGrass(),
        Tiles.CutFern => CutFern(),
        Tiles.CutBush => CutBush(),
        Tiles.MushroomSpawn => MushroomSpawn(),
        Tiles.LilyPads => LilyPads(design),
        Tiles.AmberCaps => Look.AmberCaps ? AmberCaps(design) : Mushrooms(design),
        Tiles.AmberSpawn => AmberSpawn(),
        Tiles.CutReeds => CutReeds(),
        Tiles.CutFanleaf => CutFanleaf(),
        _ => throw new ArgumentException($"There is no picture for the object '{Tiles.Of(kind).Name}'."),
    };

    /// <summary>
    /// Where a flat object's picture lies in its own tile: the top-left pixel, from the tile's corner. It is
    /// placed as a standing picture would be on the same tile, and never reaches past the tile's edges.
    /// </summary>
    public static (int X, int Y) FlatSpot(Picture picture) =>
        (Math.Clamp(Look.TS / 2 - picture.OriginX, 0, Look.TS - picture.Width), Math.Clamp(Look.TS - picture.OriginY, 0, Look.TS - picture.Height));

    /// <summary>The glow in the air round a flame, in art pixels, and its colour.</summary>
    public const int FlameHaloRadius = 15;
    public static readonly Rgba FlameHaloColour = new(255, 150, 60);

    /// <summary>
    /// The glow in the air round an object that gives light (decision 0076): its radius in art pixels and its colour. A
    /// flame's is warm and wide; a pale lily's small and of its own pale blue-green.
    /// </summary>
    public static (int Radius, Rgba Colour) Halo(ushort kind) => kind == Tiles.PaleLily ? (9, new Rgba(150, 215, 200))
        : kind is Tiles.TempleLamp or Tiles.TempleKeeper or Tiles.TempleAltar ? (13, new Rgba(70, 205, 180))
        : kind == Tiles.AmberCaps ? (10, new Rgba(255, 170, 80)) : (FlameHaloRadius, FlameHaloColour);

    /// <summary>
    /// How high over its tile's south edge the top of a low thing is, in art pixels, where a bird may sit on it (decision
    /// 0083): a boulder, a stump, a log, a bush. 0 for anything a bird does not sit on.
    /// </summary>
    public static int PerchHeight(ushort kind) => kind switch
    {
        Tiles.Boulder => 13,
        Tiles.TreeStump => 11,
        Tiles.LogWest or Tiles.LogMiddle or Tiles.LogEast or Tiles.LogShortWest or Tiles.LogShortEast => 9,
        Tiles.Bush => 14,
        _ => 0,
    };

    /// <summary>How many frames an object's picture has: one unless it moves by the clock (a flame, a crown that sways).</summary>
    public static int Frames(ushort kind) => kind switch
    {
        Tiles.Torch => TorchFrames,
        Tiles.TempleAltar => TempleDrawings.Altar.Length,
        _ => Sways(kind) ? SwayFrames : 1,
    };

    /// <summary>True for a kind whose frames are a crown's sway, which a renderer may hold still (Look.CrownsSway).</summary>
    public static bool Sways(ushort kind) => kind is Tiles.BlossomTree
        or Tiles.Spruce or Tiles.YoungTree or Tiles.YoungSpruce;

    /// <summary>How many designs a kind has: one but for those strewn in fields (decision 0076).</summary>
    public static int Designs(ushort kind) => kind switch
    {
        Tiles.Flowers or Tiles.WhiteFlowers or Tiles.PinkFlowers or Tiles.VioletFlowers or Tiles.MagentaFlowers or Tiles.PeachFlowers => FlowerDesignsOf(kind),
        Tiles.FlowerStems or Tiles.WhiteStems or Tiles.PinkStems or Tiles.VioletStems or Tiles.MagentaStems or Tiles.PeachStems => FlowerDesigns,
        Tiles.BlueSpikes => BlueSpikesDesigns,
        Tiles.LilyPads => LilyPadsDesigns,
        Tiles.AmberCaps => AmberCapsDesigns,
        Tiles.TreeStump => TreeStumpDesigns,
        Tiles.LogWest or Tiles.LogMiddle or Tiles.LogEast => LogDesigns,
        Tiles.LogShortWest or Tiles.LogShortEast => ShortLogDesigns,
        Tiles.BlossomTree or Tiles.BareTree => TreeDesigns,
        Tiles.LeafTree => BroadleafDesigns,
        Tiles.Birch => DrawnBirchDesigns,
        Tiles.GoldenBirch => GoldenBirchDesigns,
        Tiles.Greatfern => PalmDesigns,
        Tiles.Spruce => SpruceDesigns,
        Tiles.YoungTree => YoungTreeDesigns,
        Tiles.YoungSpruce => YoungSpruceDesigns,
        Tiles.Bush => BushDesigns,
        Tiles.Boulder => BoulderDesigns,
        Tiles.TallGrass or Tiles.SeedGrass or Tiles.Pampas or Tiles.Foxtails or Tiles.Sedge => GrassDesigns(kind),
        Tiles.Fanleaf => FanleafDesigns,
        Tiles.Fern => FernDesigns,
        Tiles.Pebbles => PebblesDesigns,
        Tiles.Mushrooms => MushroomsDesigns,
        Tiles.LeafClump => LeafClumpDesigns,
        Tiles.Fence or Tiles.PicketFence or Tiles.WattleFence => FenceShape.Count, // by its neighbours, never by its place
        _ when IsDoor(kind) => DoorShape.Count,
        _ when OfTemple(kind) => TempleDesigns(kind),
        _ when OfHouse(kind) => HouseDesigns(kind),
        _ => 1,
    };

    /// <summary>
    /// Two if a kind is drawn mirrored on some tiles, one if never. None is now: everything is lit from the upper left,
    /// and a kind strewn side by side has designs enough instead (decision 0087).
    /// </summary>
    public static int Mirrors(ushort kind) => 1;

    /// <summary>How many pictures a kind has: its designs, mirrored or not, each in each of its frames.</summary>
    public static int Pictures(ushort kind) => Designs(kind) * Mirrors(kind) * Frames(kind);

    /// <summary>True for a kind strewn side by side in fields (flowers, stems), whose designs follow the chessboard.</summary>
    public static bool SideBySide(ushort kind) => kind == Tiles.LeafClump || kind == Tiles.LilyPads || (kind != Tiles.BlueSpikes && kind != Tiles.SpikeStems
        && (Array.IndexOf(Tiles.FlowerKinds, kind) >= 0 || Array.IndexOf(Tiles.StemKinds, kind) >= 0));

    /// <summary>
    /// For a kind whose picture is chosen by what is round it, a fence or a door, or by its tile's state (ByState): the number of that
    /// picture, read from the world as its chunk is baked. 0 for any other.
    /// </summary>
    public static int ShapeAt(World world, ushort kind, int x, int y) =>
        Joins(kind) ? FenceShape.At(world, kind, x, y).Number : IsDoor(kind) ? DoorShape.At(world, x, y).Number
        : kind == Tiles.MossThicket ? ThicketAt(x, y, world.GetState(TileLayer.Object, x, y))
        : ByState(kind) ? world.GetState(TileLayer.Object, x, y) % Designs(kind) : 0;

    /// <summary>
    /// The number of the picture an object at a tile shows in a frame: its design by a hash of its place, mirrored by
    /// another bit. A kind strewn side by side takes it from the half of the list that goes with its square of the
    /// chessboard, so two side by side never match; one never side by side (a tree) takes it from all its designs, each
    /// as often as the next (review 1, S5). A function of the place alone: nothing is stored.
    /// </summary>
    public static int PictureAt(ushort kind, int x, int y, int frame)
    {
        if (Joins(kind) || IsDoor(kind) || ByState(kind)) return 0; // chosen by its neighbours or its state (ShapeAt): alone, a fence is a post
        int designs = Designs(kind), design = 0, mirror = 0;
        // A piece of a log shows its log's design, by the place of the log's west end, so all its pieces agree.
        if (Tiles.Of(kind).Piece >= 0) return Hash.Below(x - Tiles.Of(kind).Piece, y, 0xD35B, designs);
        if (kind is Tiles.LeafTree or Tiles.Birch) design = DrawnTreeDesignAt(kind, x, y);
        else if (kind == Tiles.Boulder) design = BoulderDesignAt(x, y);
        else if (designs > 1 && !SideBySide(kind)) design = Hash.Below(x, y, 0xD351, designs);
        else if (designs > 1)
        {
            int half = (x + y) & 1, choices = (designs + 1 - half) / 2;
            design = choices <= 1 ? half : Hash.Below(x, y, 0xD351, choices) * 2 + half;
        }
        if (Mirrors(kind) == 2) mirror = (int)(Hash.Bits(x, y, 0xD352) & 1);
        return (design * Mirrors(kind) + mirror) * Frames(kind) + frame;
    }
}
