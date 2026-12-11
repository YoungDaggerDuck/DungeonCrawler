// The table of what each kind of ground and wall looks like. A new kind of terrain is a line in Game.Sim's
// Tiles and a look here; a test checks that every kind has one. The painting is TerrainPainter's.
//
// The first two materials are clay (the warm earth the cave is made of) and slate (its violet-grey stone).
// The third, rimstone, is the rock beyond the first area (decision 0037): darker and bluer than slate, its
// tones only, as every kind of rock is (decision 0022).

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
