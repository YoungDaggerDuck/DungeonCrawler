// Generation's sixth pass (ChunkGen.cs, decision 0045): what lies loose on open ground, from the tile's ground
// and the walls of the four tiles beside it, as the five passes before left them. It is the one pass that reads
// past its tile, by one (ChunkGen.Apron). Nothing lies loose where something is already, on a pit, or inside
// the start room's rectangle.
//
// Each rule draws from a salt of its own, by integer hash only. A rule applies when its condition and its roll
// both pass; the first that does wins:
//   roots, on earth floor beside an earth wall, one in 9
//   loose stones, beside a stone wall, one in 4
//   loose stones, on open floor away from every wall, one in 30

using Engine;
using Game.Content;

namespace Game.Gen;

public static class Loose
{
    // Salts of what lies loose, each its own part, so that a part added later moves nothing of these.
    const int RootsSalt = 0x2007, StonesSalt = 0x570B, FloorStonesSalt = 0x51A8;

    /// <summary>One in this many tiles of earth floor beside an earth wall has roots on it.</summary>
    public const int RootsOneIn = 9;

    /// <summary>One in this many tiles of floor beside a stone wall has loose stones; and of open floor away from any wall, one in this many.</summary>
    public const int StonesOneIn = 4, FloorStonesOneIn = 30;

    /// <summary>Lays what lies loose on a tile, from the walls of the four tiles beside it.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell, ushort west, ushort east, ushort north, ushort south)
    {
        if (cell.Laid || cell.Ground == Tiles.None || cell.Wall != Tiles.None || cell.Object != Tiles.None) return;
        int seed = plan.Seed;
        bool earthBeside = west == Tiles.EarthWall || east == Tiles.EarthWall || north == Tiles.EarthWall || south == Tiles.EarthWall;
        bool stoneBeside = west == Tiles.StoneWall || east == Tiles.StoneWall || north == Tiles.StoneWall || south == Tiles.StoneWall;
        bool anyBeside = west != Tiles.None || east != Tiles.None || north != Tiles.None || south != Tiles.None;
        if (cell.Ground == Tiles.EarthGround && earthBeside && Hash.Below(x, y, seed ^ RootsSalt, RootsOneIn) == 0) cell.Object = Tiles.Roots;
        else if (stoneBeside && Hash.Below(x, y, seed ^ StonesSalt, StonesOneIn) == 0) cell.Object = Tiles.LooseStones;
        else if (!anyBeside && Hash.Below(x, y, seed ^ FloorStonesSalt, FloorStonesOneIn) == 0) cell.Object = Tiles.LooseStones;
    }
}
