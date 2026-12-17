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
// a tile takes its design by a hash of its place, from the half of the list that goes with its square of a chessboard
// (as the ground's details do, TerrainPainter.DetailOf), so two side by side never match, and is mirrored by another
// bit. A picture of a kind is one of Pictures(kind): its design, its mirroring and its frame (PictureAt).

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art;

public static class ObjectArt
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

    /// <summary>A length of fence: a post and two rails that run on into the tiles either side. It is low.</summary>
    public static Picture Fence()
    {
        Rgba[] w = Palette.Wood;
        var pal = new Pal { { 'b', w[1] }, { 'B', w[2] }, { 'l', w[3] }, { 'L', w[4] }, { 'G', w[5] } };
        string[] rows =
        [
            "......bGLb......",
            "......bLlb......",
            "LLLLLLbLlbLLLLLL",
            "llllllbLlbllllll",
            "BBBBBBbBlbBBBBBB",
            "......bBlb......",
            "LLLLLLbLlbLLLLLL",
            "llllllbLlbllllll",
            "BBBBBBbBlbBBBBBB",
            "......bBlb......",
            "......bBBb......",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 8, colour.Height + 3);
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

    /// <summary>A workbench: a top of planks with a stone on it, an apron and four legs. It stops feet, like a fence.</summary>
    public static Picture Workbench()
    {
        Rgba[] w = Palette.Wood, s = Palette.Stone;
        var pal = new Pal { { 'd', w[1] }, { 'm', w[2] }, { 'l', w[3] }, { 'h', w[4] }, { 's', s[1] }, { 't', s[2] }, { 'T', s[3] } };
        string[] rows =
        [
            "...tTt..........",
            "..tTTTs.........",
            "hhsTTsshhhhhhhhd",
            "lllssslllllmlllm",
            "hhhhhmhhhhhhmhhm",
            "lllllmllllllmllm",
            "mmmmmmmmmmmmmmmd",
            "dmmmmmmmmmmmmmdd",
            "dmd.........dmd.",
            "dmd.........dmd.",
            "dmd.........dmd.",
            "dd..........dd..",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 8, colour.Height + 2) { ShadowWidth = 14 };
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

    // Three arrangements of flowers, a bloom ".Pp. / PcPq / .pq." on a stem that leans, with a leaf or two.
    static readonly string[][] FlowerArrangements =
    [
        [".Pp.........", "PcPq....Pp..", ".pq....PcPq.", ".G......pq..", ".G...Pp.G...", ".GL.PcPqG...", "LG...pq.GL..", ".g...G..g...", ".g...gL.g...", ".....g......"],
        ["......Pp....", ".....PcPq...", "..Pp..pq....", ".PcPq.G..Pp.", "..pq..G.PcPq", "..G...G..pq.", "..G..G.L.G..", ".LG..g...G..", "..gL.g...gL.", "..g......g.."],
        ["...Pp.......", "..PcPq......", "...pq.......", "...G....Pp..", "...G...PcPq.", "...G....pq..", "..LG....G...", "....GL..GL..", "....g..Lg...", "....g...g..."],
    ];

    /// <summary>How many designs of flowers there are: each arrangement in two of violet, gold and white.</summary>
    public const int FlowerDesigns = 6;

    /// <summary>
    /// A cluster of flowers on the grass (decision 0076), one of FlowerDesigns: three arrangements of blooms on short
    /// leafy stems, each in two colourings of violet (Bloom), gold (Flame) and white (Bone), with gold hearts but the
    /// gold's own, lit on their upper left, their edge a darker step of their own colour. It lies flat.
    /// </summary>
    public static Picture Flowers(int design)
    {
        Rgba[] v = Palette.Bloom, l = Palette.Leaf, b = Palette.Bone, f = Palette.Flame, w = Palette.Wood;
        // The designs in order: an arrangement each two, so the two halves of the list (even, odd) hold all three.
        int arrangement = design / 2 % 3, colouring = design switch { 0 => 0, 1 => 1, 2 => 2, 3 => 0, 4 => 1, _ => 2 };
        (Rgba P, Rgba p, Rgba q, Rgba c) = colouring switch
        {
            0 => (v[4], v[3], v[2], f[4]),
            1 => (f[5], f[4], f[3], w[2]),
            _ => (b[3], b[2], b[1], f[4]),
        };
        var pal = new Pal { { 'P', P }, { 'p', p }, { 'q', q }, { 'c', c }, { 'g', l[1] }, { 'G', l[2] }, { 'L', l[3] } };
        PixelCanvas colour = Sprites.Sprite(FlowerArrangements[arrangement], pal);
        return new Picture(colour, 6, colour.Height + 3);
    }

    /// <summary>
    /// What flowers picked leave (decision 0076), one of two designs: the stems and leaves of an arrangement, cut short
    /// where their blooms were. It lies flat.
    /// </summary>
    public static Picture FlowerStems(int design)
    {
        Rgba[] l = Palette.Leaf;
        var pal = new Pal { { 'g', l[1] }, { 'G', l[2] }, { 'L', l[3] } };
        string[] rows = [.. FlowerArrangements[design % 2].Select(r => new string([.. r.Select(c => c is 'G' or 'g' or 'L' ? c : '.')]))];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 6, colour.Height + 3);
    }

    /// <summary>
    /// A tree in bloom (decision 0076): a leaning trunk and a crown of uneven masses of blossom, lit from the upper left,
    /// its edge a darker rose. It stands and stops feet. A first look: the art lab's round draws it at its measured size.
    /// </summary>
    public static Picture BlossomTree()
    {
        Rgba[] b = Palette.Blossom, w = Palette.Wood;
        var pal = new Pal { { 'd', b[1] }, { 'm', b[2] }, { 'r', b[3] }, { 'p', b[4] }, { 'P', b[5] }, { 't', w[1] }, { 'T', w[2] }, { 'B', w[3] } };
        string[] rows =
        [
            "........rpPPp.....",
            "......rrpPPPpr....",
            "....rrppPpppprr...",
            "..mrpPPpprrppprm..",
            ".mrpPPPprrmrppprm.",
            ".mrppPprmmmrprrrm.",
            "mrrppprmd.mrrrprrm",
            "mrrrprrm..drpPpprm",
            ".mmrrrmd.mrpPPpprm",
            "..dmmmd.mrrppppprm",
            "....dd..dmrrrrrrm.",
            ".....tB..dmmmmmd..",
            ".....tBT...ddd....",
            "......tBT.........",
            "......tTBT........",
            ".......tBT........",
            ".......tBT........",
            ".......tBTT.......",
            "......ttBBTT......",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 8, colour.Height + 2) { ShadowWidth = 16 };
    }

    /// <summary>A tree whose blossoms were gathered (decision 0076): the same trunk and bare boughs, with a few buds. It stops feet.</summary>
    public static Picture BareTree()
    {
        Rgba[] b = Palette.Blossom, w = Palette.Wood;
        var pal = new Pal { { 'r', b[3] }, { 't', w[1] }, { 'T', w[2] }, { 'B', w[3] } };
        string[] rows =
        [
            "..................",
            "..........r.......",
            "....r....tT..r....",
            ".....T...tT.tT....",
            "......T.tT.tT..r..",
            "..r....TtTtT..tT..",
            "...tT...tBT..tT...",
            "....tT..tBT.tT....",
            ".....tTtTBTtT.....",
            "......ttBBTT......",
            "......tBBT........",
            ".....tB...........",
            ".....tBT..........",
            "......tBT.........",
            "......tTBT........",
            ".......tBT........",
            ".......tBT........",
            ".......tBTT.......",
            "......ttBBTT......",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 8, colour.Height + 2) { ShadowWidth = 12 };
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

    /// <summary>The skywell's tree (decision 0076): a short scaled trunk and arching fronds of leaf. It stands and stops feet.</summary>
    public static Picture Greatfern()
    {
        Rgba[] l = Palette.Leaf, w = Palette.Wood;
        var pal = new Pal { { 'g', l[1] }, { 'G', l[2] }, { 'L', l[3] }, { 'a', l[4] }, { 'A', l[5] }, { 't', w[1] }, { 'T', w[2] }, { 'B', w[3] } };
        string[] rows =
        [
            ".......aA.Aa.......",
            ".....aALa.aLAa.....",
            "...aALLG...GLLAa...",
            "..aLLGg..L..gGLLa..",
            ".aLGg...aLa...gGLa.",
            ".LGg...aLGLa...gGL.",
            "aLg...aLGgGLa...gLa",
            "LG...aLG.T.GLa...GL",
            "Gg..aLG.tBT.GLa..gG",
            "g...LG..tBT..GL...g",
            "...LG...tTB...GL...",
            "...G....tBT....G...",
            "........tTB........",
            "........tBT........",
            ".......ttTBT.......",
        ];
        PixelCanvas colour = Sprites.Sprite(rows, pal);
        return new Picture(colour, 9, colour.Height + 2) { ShadowWidth = 14 };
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
            painted.Glow == null ? null : Sprites.Mirrored(painted.Glow)) { ShadowWidth = painted.ShadowWidth };
    }

    static Picture Design(ushort kind, int design, int frame) => kind switch
    {
        Tiles.Torch => Torch(frame),
        Tiles.Fence => Fence(),
        Tiles.Roots => Roots(),
        Tiles.LooseStones => LooseStones(),
        Tiles.Workbench => Workbench(),
        Tiles.Glowcap => Glowcap(),
        Tiles.RootStump => RootStump(),
        Tiles.StoneChips => StoneChips(),
        Tiles.MossSprout => MossSprout(),
        Tiles.MossClump => MossClump(),
        Tiles.Flowers => Flowers(design),
        Tiles.FlowerStems => FlowerStems(design),
        Tiles.BlossomTree => BlossomTree(),
        Tiles.BareTree => BareTree(),
        Tiles.Reeds => Reeds(),
        Tiles.PaleLily => PaleLily(),
        Tiles.Greatfern => Greatfern(),
        _ => throw new ArgumentException($"There is no picture for the object '{Tiles.Of(kind).Name}'."),
    };

    /// <summary>
    /// Where a flat object's picture lies in its own tile: the top-left pixel, from the tile's corner. It is
    /// placed as a standing picture would be on the same tile, and never reaches past the tile's edges.
    /// </summary>
    public static (int X, int Y) FlatSpot(Picture picture) =>
        (Math.Clamp(Look.TS / 2 - picture.OriginX, 0, Look.TS - picture.Width), Math.Clamp(Look.TS - picture.OriginY, 0, Look.TS - picture.Height));

    /// <summary>How many frames an object's picture has: one unless it moves by the clock.</summary>
    public static int Frames(ushort kind) => kind == Tiles.Torch ? TorchFrames : 1;

    /// <summary>How many designs a kind has: one but for those strewn in fields (decision 0076).</summary>
    public static int Designs(ushort kind) => kind switch
    {
        Tiles.Flowers => FlowerDesigns,
        Tiles.FlowerStems => 2,
        _ => 1,
    };

    /// <summary>Two if a kind is drawn mirrored on some tiles, one if never.</summary>
    public static int Mirrors(ushort kind) => kind is Tiles.Flowers or Tiles.FlowerStems ? 2 : 1;

    /// <summary>How many pictures a kind has: its designs, mirrored or not, each in each of its frames.</summary>
    public static int Pictures(ushort kind) => Designs(kind) * Mirrors(kind) * Frames(kind);

    /// <summary>
    /// The number of the picture an object at a tile shows in a frame: its design by a hash of its place, from the half
    /// of the list that goes with its square of the chessboard (so two side by side never match), mirrored by another
    /// bit. A function of the place alone: nothing is stored.
    /// </summary>
    public static int PictureAt(ushort kind, int x, int y, int frame)
    {
        int designs = Designs(kind), design = 0, mirror = 0;
        if (designs > 1)
        {
            int half = (x + y) & 1, choices = (designs + 1 - half) / 2;
            design = choices <= 1 ? half : Hash.Below(x, y, 0xD351, choices) * 2 + half;
        }
        if (Mirrors(kind) == 2) mirror = (int)(Hash.Bits(x, y, 0xD352) & 1);
        return (design * Mirrors(kind) + mirror) * Frames(kind) + frame;
    }
}
