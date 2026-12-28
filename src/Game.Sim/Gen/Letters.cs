// The one table of letters that maps and structures are written in (decision 0052).
//
//   Fixed letters mean the same everywhere: in a text map (TextMap), in the start room and in a structure.
//     #  stone wall (on stone ground)      e  earth wall (on earth ground)
//     .  earth ground                      ,  stone ground
//     t  a torch on earth ground           f  a fence on earth ground
//     r  roots on earth ground             o  loose stones on earth ground (O on stone ground)
//     %  rimstone wall (on its ground)     ;  rimstone ground
//     k  mossrock wall (on loam)           j  loam
//     b  basalt wall (on ash)              h  ash
//     d  deeprock wall (on rimstone ground) g  a glowcap on loam
//     ~  still water                       =  spring water            (decision 0071)
//     _  silt                              -  sky silt
//     "  grass                             ^  sky grass
//     '  sky petalfall                                                (decision 0072)
//     (a space)  nothing at all: a pit
//   Letters relative to a biome are upper case, and mean something only when a structure is laid in one:
//     W  its wall (on the wall's own ground)    S  its seam's wall, or its wall if it has no seam
//     G  its ground                             P  its patch's ground, or its ground if it has none
//     L  its light: what it lays loose that glows, else a torch, on its ground
//     C  its ground, and a place for a creature: where what a structure is built to hold stands, the biome's native
//        creature (BiomeRule.Native, resolved in BiomeRules alone), and a place a spawner or a guardian may use
//        later (milestone 14)
//     +  its ground, and a door: a way in that a passage joins, where it is on the structure's edge
//     @  its ground, and where the console's /go stands the player
//     (A structure with a floor of its own, StructureKind.Floor, lays G L C + and @ on that instead.)
//   ?  whatever the cave has there: nothing of the structure is laid on it.
//   A kind of structure may add letters of its own (StructureKind.Legend).
//
// A text map knows only the fixed letters; any other letter in one is earth ground, its place kept as a mark.

using Game.Content;

namespace Game.Gen;

public static class Letters
{
    public const char Wall = 'W', Seam = 'S', Ground = 'G', Patch = 'P', Light = 'L', Creature = 'C', Door = '+', Go = '@', Keep = '?';

    /// <summary>Every letter relative to the biome a structure is laid in.</summary>
    public const string Relative = "WSGPLC+@";

    /// <summary>What a fixed letter means, layer by layer; nothing for a letter that is not fixed.</summary>
    public static (ushort Ground, ushort Wall, ushort Object)? Fixed(char letter) => letter switch
    {
        '#' => (Tiles.StoneGround, Tiles.StoneWall, Tiles.None),
        'e' => (Tiles.EarthGround, Tiles.EarthWall, Tiles.None),
        '.' => (Tiles.EarthGround, Tiles.None, Tiles.None),
        ',' => (Tiles.StoneGround, Tiles.None, Tiles.None),
        't' => (Tiles.EarthGround, Tiles.None, Tiles.Torch),
        'f' => (Tiles.EarthGround, Tiles.None, Tiles.Fence),
        'r' => (Tiles.EarthGround, Tiles.None, Tiles.Roots),
        'o' => (Tiles.EarthGround, Tiles.None, Tiles.LooseStones),
        'O' => (Tiles.StoneGround, Tiles.None, Tiles.LooseStones),
        '%' => (Tiles.RimstoneGround, Tiles.RimstoneWall, Tiles.None),
        ';' => (Tiles.RimstoneGround, Tiles.None, Tiles.None),
        'k' => (Tiles.Loam, Tiles.MossrockWall, Tiles.None),
        'j' => (Tiles.Loam, Tiles.None, Tiles.None),
        'b' => (Tiles.Ash, Tiles.BasaltWall, Tiles.None),
        'h' => (Tiles.Ash, Tiles.None, Tiles.None),
        'd' => (Tiles.RimstoneGround, Tiles.DeeprockWall, Tiles.None),
        'g' => (Tiles.Loam, Tiles.None, Tiles.Glowcap),
        '~' => (Tiles.StillWater, Tiles.None, Tiles.None),
        '=' => (Tiles.SpringWater, Tiles.None, Tiles.None),
        '_' => (Tiles.Silt, Tiles.None, Tiles.None),
        '-' => (Tiles.SkySilt, Tiles.None, Tiles.None),
        '"' => (Tiles.Grass, Tiles.None, Tiles.None),
        '^' => (Tiles.SkyGrass, Tiles.None, Tiles.None),
        '\'' => (Tiles.SkyPetalfall, Tiles.None, Tiles.None),
        '&' => (Tiles.PoolWater, Tiles.None, Tiles.None),
        ' ' => (Tiles.None, Tiles.None, Tiles.None),
        _ => null,
    };

    /// <summary>True for a letter relative to the biome a structure is laid in.</summary>
    public static bool IsRelative(char letter) => Relative.Contains(letter);

    /// <summary>True for a letter of the table: fixed, relative, or '?'.</summary>
    public static bool Known(char letter) => letter == Keep || IsRelative(letter) || Fixed(letter) != null;

    /// <summary>
    /// What a letter of a structure means, laid in a biome: its three layers, or nothing for '?', which keeps the
    /// cave. A structure with a floor of its own (StructureKind.Floor) lays its ground letters, G L C + and @, on
    /// that instead of the biome's ground. A letter relative to the biome laid in none, and a letter neither of the
    /// table nor of the legend, are refused with a sentence.
    /// </summary>
    public static (ushort Ground, ushort Wall, ushort Object)? Lay(char letter, BiomeRule? biome, IReadOnlyList<StructureLetter>? legend = null, ushort floor = Tiles.None)
    {
        if (letter == Keep) return null;
        if (Fixed(letter) is { } fixedLetter) return fixedLetter;
        if (legend != null)
            foreach (StructureLetter own in legend)
                if (own.Letter == letter) return Own(own, biome, floor);
        if (!IsRelative(letter)) throw new InvalidOperationException($"The letter '{letter}' means nothing: it is not a letter of the table, nor one the structure adds.");
        if (biome == null) throw new InvalidOperationException($"The letter '{letter}' means {Meant(letter)} of the biome it is laid in, and it is laid in none.");
        ushort ground = floor != Tiles.None ? floor : biome.Ground;
        return letter switch
        {
            Wall => (biome.WallGround, biome.Wall, Tiles.None),
            Seam => biome.SeamWall != Tiles.None ? (biome.SeamGround, biome.SeamWall, Tiles.None) : (biome.WallGround, biome.Wall, Tiles.None),
            Patch => (biome.PatchGround != Tiles.None ? biome.PatchGround : biome.Ground, Tiles.None, Tiles.None),
            Light => (ground, Tiles.None, biome.Light),
            _ => (ground, Tiles.None, Tiles.None),
        };
    }

    // A letter of a structure's legend, laid in a biome: each layer a tile by name, a relative letter's, or none.
    static (ushort Ground, ushort Wall, ushort Object) Own(StructureLetter own, BiomeRule? biome, ushort floor)
    {
        ushort wall = own.Wall.Length == 0 ? Tiles.None : Part(own.Wall, biome, floor).Wall;
        // Rock stands on ground of its own, unless the letter says on what (an outcrop on a lagoon's sand, decision 0176); a wall that is built, on what the letter says (decision 0120).
        ushort ground = wall != Tiles.None && !Tiles.Of(wall).Built && own.Ground.Length == 0 ? Tiles.Named(Tiles.Of(wall).Under)!.Id : Part(own.Ground.Length == 0 ? "G" : own.Ground, biome, floor).Ground;
        ushort obj = own.Object.Length == 0 ? Tiles.None : Part(own.Object, biome, floor).Object;
        return (ground, wall, obj);
    }

    // A layer of a legend's letter: a relative letter's meaning, or a tile by name in whichever layer it is of.
    static (ushort Ground, ushort Wall, ushort Object) Part(string part, BiomeRule? biome, ushort floor)
    {
        if (part.Length == 1 && IsRelative(part[0])) return Lay(part[0], biome, null, floor)!.Value;
        TileKind kind = Tiles.Named(part) ?? throw new InvalidOperationException($"The structure names '{part}', which is no tile.");
        return kind.Layer switch
        {
            TileLayer.Ground => (kind.Id, Tiles.None, Tiles.None),
            TileLayer.Wall => (Tiles.None, kind.Id, Tiles.None),
            _ => (Tiles.None, Tiles.None, kind.Id),
        };
    }

    /// <summary>What a relative letter stands for, in words.</summary>
    public static string Meant(char letter) => letter switch
    {
        Wall => "the wall",
        Seam => "the seam",
        Ground => "the ground",
        Patch => "the patch",
        Light => "the light",
        Creature => "a place for a creature on the ground",
        Door => "a door on the ground",
        Go => "a place to stand on the ground",
        _ => "something",
    };
}
