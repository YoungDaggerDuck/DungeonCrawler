// Makes a chunk (engine guide §8.8): a pure function of the seed, the plan and the chunk's position. It uses
// noise by position and the plan's lists, and nothing is carried from one chunk to the next, so chunks come
// out the same whichever is made first, and one could be made on another thread.
//
// A tile's rock (Rock) is decided in this order, each step overruling the last:
//   beyond the first area   solid rimstone, which no pick yet made can dig (decision 0037)
//   the cave                rock, earth or stone by noise, with pockets of open ground
//   chambers and passages   open ground, from the plan
//   pits                    a few, in open ground away from everything planned
//   the start room          as it is written (StartRoom.cs)
// Then, on open ground outside the start room, what lies loose (Litter), from the rock of the four tiles
// beside it: roots beside earth walls, loose stones beside stone walls and here and there on open floor. Make works
// out the rock of a chunk and a tile round it once, and decides what lies loose from that; Tile does the same
// for one tile, and the two agree (GenTests).

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Gen;

public static class ChunkGen
{
    /// <summary>A finished chunk for a place, not yet in any world.</summary>
    public static Chunk Make(Plan plan, int cx, int cy)
    {
        var chunk = new Chunk(cx, cy) { MadeBy = Plan.GenVersion };
        ushort[] ground = chunk.Tiles(TileLayer.Ground), wall = chunk.Tiles(TileLayer.Wall), obj = chunk.Tiles(TileLayer.Object);
        // The rock of the chunk and of a tile all round it, worked out once: what lies loose reads its neighbours.
        const int Side = Chunk.Size + 2;
        var rock = new (ushort Ground, ushort Wall, ushort Object)[Side * Side];
        for (int by = 0; by < Side; by++)
            for (int bx = 0; bx < Side; bx++)
                rock[by * Side + bx] = Rock(plan, chunk.TileX + bx - 1, chunk.TileY + by - 1);
        for (int ly = 0; ly < Chunk.Size; ly++)
        {
            for (int lx = 0; lx < Chunk.Size; lx++)
            {
                int i = Chunk.Index(lx, ly), at = (ly + 1) * Side + lx + 1;
                (ushort g, ushort w, ushort o) = rock[at];
                if (MayLieLoose(chunk.TileX + lx, chunk.TileY + ly, g, w, o))
                    o = Litter(plan.Seed, chunk.TileX + lx, chunk.TileY + ly, g, rock[at - 1].Wall, rock[at + 1].Wall, rock[at - Side].Wall, rock[at + Side].Wall);
                (ground[i], wall[i], obj[i]) = (g, w, o);
            }
        }
        return chunk;
    }

    /// <summary>What generation puts at a tile: its rock, and what lies loose on it.</summary>
    public static (ushort Ground, ushort Wall, ushort Object) Tile(Plan plan, int x, int y)
    {
        (ushort g, ushort w, ushort o) = Rock(plan, x, y);
        if (MayLieLoose(x, y, g, w, o))
            o = Litter(plan.Seed, x, y, g, Rock(plan, x - 1, y).Wall, Rock(plan, x + 1, y).Wall, Rock(plan, x, y - 1).Wall, Rock(plan, x, y + 1).Wall);
        return (g, w, o);
    }

    // Salts of what lies loose, each its own part, so that a part added later moves nothing of these.
    const int RootsSalt = 0x2007, StonesSalt = 0x570B, FloorStonesSalt = 0x51A8;

    /// <summary>One in this many tiles of earth floor beside an earth wall has roots on it.</summary>
    public const int RootsOneIn = 9;

    /// <summary>One in this many tiles of floor beside a stone wall has loose stones; and of open floor away from any wall, one in this many.</summary>
    public const int StonesOneIn = 4, FloorStonesOneIn = 30;

    // Open ground outside the start room with nothing on it: where something may lie loose.
    static bool MayLieLoose(int x, int y, ushort ground, ushort wall, ushort obj) =>
        ground != Tiles.None && wall == Tiles.None && obj == Tiles.None && !StartRoom.Covers(x, y);

    /// <summary>What lies loose on a tile of open ground, from its ground and the walls of the four tiles beside it.</summary>
    static ushort Litter(int seed, int x, int y, ushort ground, ushort west, ushort east, ushort north, ushort south)
    {
        bool earthBeside = west == Tiles.EarthWall || east == Tiles.EarthWall || north == Tiles.EarthWall || south == Tiles.EarthWall;
        bool stoneBeside = west == Tiles.StoneWall || east == Tiles.StoneWall || north == Tiles.StoneWall || south == Tiles.StoneWall;
        bool anyBeside = west != Tiles.None || east != Tiles.None || north != Tiles.None || south != Tiles.None;
        if (ground == Tiles.EarthGround && earthBeside && Hash.Below(x, y, seed ^ RootsSalt, RootsOneIn) == 0) return Tiles.Roots;
        if (stoneBeside && Hash.Below(x, y, seed ^ StonesSalt, StonesOneIn) == 0) return Tiles.LooseStones;
        if (!anyBeside && Hash.Below(x, y, seed ^ FloorStonesSalt, FloorStonesOneIn) == 0) return Tiles.LooseStones;
        return Tiles.None;
    }

    /// <summary>The rock generation puts at a tile, and the start room's own objects: everything but what lies loose.</summary>
    public static (ushort Ground, ushort Wall, ushort Object) Rock(Plan plan, int x, int y)
    {
        int seed = plan.Seed;
        long far2 = (long)x * x + (long)y * y;
        if (far2 >= (long)Plan.Radius * Plan.Radius) return (Tiles.RimstoneGround, Tiles.RimstoneWall, Tiles.None);

        if (StartRoom.At(x, y) is { } written) return written;

        // The cave's own rock and ground. Stone runs through the earth in seams; slate ground in patches.
        bool stone = Noise.Fbm(x / 17.0, y / 17.0, seed ^ 0x570E, 2) > 0.61;
        ushort rock = stone ? Tiles.StoneWall : Tiles.EarthWall;
        ushort floor = Noise.Fbm(x / 13.0, y / 13.0, seed ^ 0x51A7, 2) > 0.64 ? Tiles.StoneGround : Tiles.EarthGround;

        // Near the edge of the area the rock closes in, so that nothing open touches what is beyond.
        bool rim = far2 >= (long)(Plan.Radius - 3) * (Plan.Radius - 3);
        bool open = !rim && Noise.Fbm(x / 11.0, y / 11.0, seed ^ 0xCA7E, 3) < 0.36;

        // How far an edge wanders here: chambers and passages are not circles and straight lines.
        double wander = (Noise.VNoise(x / 3.0, y / 3.0, seed ^ 0x3A9D) - 0.5) * 2.2;
        bool planned = false;
        if (!rim)
        {
            foreach (Chamber chamber in plan.Chambers)
            {
                double dx = x - chamber.X, dy = y - chamber.Y, reach = chamber.Radius + wander;
                if (dx * dx + dy * dy > reach * reach) continue;
                (open, planned) = (true, true);
                if (chamber.Slate) floor = Tiles.StoneGround;
            }
            foreach (Passage passage in plan.Passages)
            {
                double reach = passage.Width / 2.0 + 0.35 + wander * 0.3;
                if (FromSegment(x, y, passage.X0, passage.Y0, passage.BendX, passage.BendY) > reach &&
                    FromSegment(x, y, passage.BendX, passage.BendY, passage.X1, passage.Y1) > reach) continue;
                (open, planned) = (true, true);
            }
        }
        if (!open) return (stone ? Tiles.StoneGround : Tiles.EarthGround, rock, Tiles.None);

        if (plan.Torches.Contains((x, y))) return (floor, Tiles.None, Tiles.Torch);
        // A few pits, in the cave's own pockets only: never across a way that was planned.
        if (!planned && !Plan.NearStart(x, y, 3) && Noise.Fbm(x / 6.0, y / 6.0, seed ^ 0x9175, 2) > 0.74) return (Tiles.None, Tiles.None, Tiles.None);
        return (floor, Tiles.None, Tiles.None);
    }

    // How far a point is from the nearest point of a line from (x0, y0) to (x1, y1).
    static double FromSegment(double px, double py, double x0, double y0, double x1, double y1)
    {
        double dx = x1 - x0, dy = y1 - y0, length2 = dx * dx + dy * dy;
        double t = length2 == 0 ? 0 : Num.Clamp(((px - x0) * dx + (py - y0) * dy) / length2, 0, 1);
        double nx = x0 + dx * t - px, ny = y0 + dy * t - py;
        return Math.Sqrt(nx * nx + ny * ny);
    }
}
