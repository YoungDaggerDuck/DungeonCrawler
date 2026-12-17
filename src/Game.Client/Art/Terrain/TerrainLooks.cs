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
    static readonly Dictionary<ushort, GroundLook> grounds = new()
    {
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
    };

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
    };

    static readonly GroundLook?[] groundById = new GroundLook?[Tiles.Count];
    static readonly WallLook?[] wallById = new WallLook?[Tiles.Count];

    static TerrainLooks()
    {
        foreach (var (kind, look) in grounds) groundById[kind] = look;
        foreach (var (kind, look) in walls) wallById[kind] = look;
    }

    /// <summary>The look of a kind of ground. It is an error to ask for one that has none.</summary>
    public static GroundLook Ground(ushort kind) => groundById[kind]
        ?? throw new ArgumentException($"The ground '{Tiles.Of(kind).Name}' has no look in TerrainLooks.");

    public static WallLook Wall(ushort kind) => wallById[kind]
        ?? throw new ArgumentException($"The wall '{Tiles.Of(kind).Name}' has no look in TerrainLooks.");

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
