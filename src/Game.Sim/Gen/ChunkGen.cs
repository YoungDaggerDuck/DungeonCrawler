// Makes a chunk (engine guide §8.8): a pure function of the seed, the plan and the chunk's position. It uses
// noise by position and the plan's lists, and nothing is carried from one chunk to the next, so chunks come
// out the same whichever is made first, and one could be made on another thread.
//
// A tile is decided in this order, each step overruling the last:
//   beyond the first area   solid stone
//   the cave                rock, earth or stone by noise, with pockets of open ground
//   chambers and passages   open ground, from the plan
//   pits                    a few, in open ground away from everything planned
//   the start room          as it is written (StartRoom.cs)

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
        for (int ly = 0; ly < Chunk.Size; ly++)
        {
            for (int lx = 0; lx < Chunk.Size; lx++)
            {
                int i = Chunk.Index(lx, ly);
                (ground[i], wall[i], obj[i]) = Tile(plan, chunk.TileX + lx, chunk.TileY + ly);
            }
        }
        return chunk;
    }

    /// <summary>What generation puts at a tile.</summary>
    public static (ushort Ground, ushort Wall, ushort Object) Tile(Plan plan, int x, int y)
    {
        int seed = plan.Seed;
        long far2 = (long)x * x + (long)y * y;
        if (far2 >= (long)Plan.Radius * Plan.Radius) return (Tiles.StoneGround, Tiles.StoneWall, Tiles.None);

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
