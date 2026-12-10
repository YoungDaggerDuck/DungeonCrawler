// The table of what each kind of ground and wall looks like. A new kind of terrain is a line in Game.Sim's
// Tiles and a look here; a test checks that every kind has one. The painting is TerrainPainter's.
//
// The first two materials are clay (the warm earth the cave is made of) and slate (its violet-grey stone).

using Game.Content;

namespace Game.Art.Terrain;

public static class TerrainLooks
{
    static readonly Dictionary<ushort, GroundLook> grounds = new()
    {
        [Tiles.EarthGround] = new GroundLook
        {
            Base = Palette.Clay[4],
            Speck = Palette.Between(Palette.Clay[4], Palette.Clay[5], 0.50),
            Patch = Palette.Between(Palette.Clay[3], Palette.Clay[4], 0.62),
            PatchSpeck = Palette.Clay[4],
            Edge = Palette.Between(Palette.Clay[3], Palette.Clay[4], 0.15),
            Specks = 80, Patches = 108, PatchShift = 4, DecalTiles = 150,
            Decals = ClayDecals(),
        },
        [Tiles.StoneGround] = new GroundLook
        {
            Base = Palette.Stone[3],
            Speck = Palette.Between(Palette.Stone[3], Palette.Stone[4], 0.55),
            Patch = Palette.Between(Palette.Stone[2], Palette.Stone[3], 0.55),
            PatchSpeck = Palette.Stone[3],
            Edge = Palette.Stone[2],
            Specks = 55, Patches = 112, PatchShift = 4, DecalTiles = 170,
            Decals = SlateDecals(),
        },
    };

    static readonly Dictionary<ushort, WallLook> walls = new()
    {
        [Tiles.EarthWall] = new WallLook
        {
            Crack = Palette.Clay[0], Shade = Palette.Clay[1], Mid = Palette.Clay[2], Light = Palette.Clay[3],
            Glint = Palette.Between(Palette.Clay[3], Palette.Clay[4], 0.65),
            RimDark = Palette.Clay[1], RimLight = Palette.Between(Palette.Clay[2], Palette.Clay[3], 0.6),
            Rubble = Palette.Between(Palette.Clay[2], Palette.Clay[3], 0.5),
            LumpWidth = 11, LumpHeight = 9,
        },
        [Tiles.StoneWall] = new WallLook
        {
            Crack = Palette.Stone[0], Shade = Palette.Stone[1], Mid = Palette.Stone[2], Light = Palette.Stone[3],
            Glint = Palette.Between(Palette.Stone[3], Palette.Stone[4], 0.7),
            RimDark = Palette.Stone[1], RimLight = Palette.Between(Palette.Stone[2], Palette.Stone[3], 0.7),
            Rubble = Palette.Between(Palette.Stone[1], Palette.Stone[2], 0.7),
            LumpWidth = 13, LumpHeight = 8, Blocky = true,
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

    // Hairline cracks and small stones, in the clay's own tones: d and D are darker, l is lighter.
    static Decal[] ClayDecals()
    {
        var pal = new Pal
        {
            { 'd', Palette.Between(Palette.Clay[3], Palette.Clay[4], 0.25) }, { 'D', Palette.Between(Palette.Clay[2], Palette.Clay[3], 0.55) },
            { 'l', Palette.Clay[5] }, { 'm', Palette.Between(Palette.Clay[3], Palette.Clay[4], 0.4) },
        };
        return
        [
            new Decal("crack-fork", ["d......", ".D.....", "..Dd...", "....D..", "...d.D.", "..d...d"], pal),
            new Decal("crack-down", ["..d..", "..D..", ".D...", ".D...", "d.D..", "...d."], pal),
            new Decal("crack-across", ["dD......", "..DD..d.", "....DD..", "......d."], pal),
            new Decal("crack-short", ["d...", ".Dd.", "...d"], pal),
            new Decal("stone-round", [".ll.", "lmmD", ".DD."], pal),
            new Decal("stone-small", ["ll.", "lmD", ".DD"], pal),
            new Decal("stones-two", ["l....", "mD.l.", "...mD"], pal),
            new Decal("pock", ["dd.", ".Dd"], pal),
        ];
    }

    static Decal[] SlateDecals()
    {
        var pal = new Pal
        {
            { 'd', Palette.Between(Palette.Stone[2], Palette.Stone[3], 0.45) }, { 'D', Palette.Stone[2] },
            { 'l', Palette.Stone[5] }, { 'm', Palette.Stone[4] },
        };
        return
        [
            new Decal("crack-fork", ["D......", ".D.....", "..Dd...", "....D..", "...d.D.", "..d...d"], pal),
            new Decal("crack-step", ["DD....", "..D...", "..DDd.", ".....d"], pal),
            new Decal("crack-down", [".D.", ".D.", "D..", "D..", ".d."], pal),
            new Decal("chip", ["lm", "mD"], pal),
            new Decal("chips", ["l...", "mD.l", "...m"], pal),
            new Decal("seam", ["dDDDd", "....."], pal),
        ];
    }
}
