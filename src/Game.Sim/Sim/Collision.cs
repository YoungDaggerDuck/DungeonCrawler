// The questions asked of tiles by whatever moves (engine guide §8.5). A body and a shot ask the same one:
// which layers is this tile on? A wall, or the outside of the world, is Terrain. A low object is Low. A pit, or
// ground no feet stand on such as still water (decision 0071), is Edge. And along a straight line: where does it
// first meet a tile that stops it, and is the line clear?

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Collision
{
    /// <summary>The layers a tile is on.</summary>
    public static Layers At(World world, int tx, int ty)
    {
        Chunk? chunk = world.ChunkAt(tx, ty);
        if (chunk == null) return Layers.Terrain;
        int at = Chunk.Index(tx & (Chunk.Size - 1), ty & (Chunk.Size - 1));
        if (chunk.Tiles(TileLayer.Wall)[at] != Tiles.None) return Layers.Terrain;
        ushort ground = chunk.Tiles(TileLayer.Ground)[at];
        // (Over either, what has been rolled out bears one: TileKind.Bears.)
        Layers layers = !Tiles.NoFooting(ground) || Tiles.Bears[chunk.Tiles(TileLayer.Floor)[at]] ? Layers.None : ground == Tiles.None ? Layers.Edge : Layers.Water;
        ushort obj = chunk.Tiles(TileLayer.Object)[at];
        if (layers == Layers.Water && Tiles.IsPad(obj)) layers = Layers.Padded;
        if (obj != Tiles.None && Tiles.Of(obj).Blocks) layers |= Tiles.Of(obj).Low ? Layers.Low : Layers.Terrain;
        return layers;
    }

    /// <summary>
    /// Walks the grid along the line from (x0, y0) to (x1, y1), in art pixels, and finds the first tile on a
    /// layer of `stops`. It gives how far along the line that is, from 0 to 1, and which way the face met
    /// looks: (−1, 0) for a face met going east. Nothing if the line is clear.
    /// </summary>
    public static (double T, int NormalX, int NormalY)? FirstTile(World world, double x0, double y0, double x1, double y1, Layers stops)
    {
        const int ts = World.TS;
        int tx = Num.FloorToInt(x0 / ts), ty = Num.FloorToInt(y0 / ts);
        if ((At(world, tx, ty) & stops) != 0) return (0, 0, 0); // it starts inside one
        double dx = x1 - x0, dy = y1 - y0;
        int stepX = dx > 0 ? 1 : -1, stepY = dy > 0 ? 1 : -1;
        double tDeltaX = dx == 0 ? double.PositiveInfinity : Math.Abs(ts / dx), tDeltaY = dy == 0 ? double.PositiveInfinity : Math.Abs(ts / dy);
        double tMaxX = dx == 0 ? double.PositiveInfinity : (dx > 0 ? (tx + 1) * ts - x0 : x0 - tx * ts) / Math.Abs(dx);
        double tMaxY = dy == 0 ? double.PositiveInfinity : (dy > 0 ? (ty + 1) * ts - y0 : y0 - ty * ts) / Math.Abs(dy);
        while (true)
        {
            double t;
            int nx = 0, ny = 0;
            if (tMaxX < tMaxY)
            {
                t = tMaxX;
                tx += stepX;
                tMaxX += tDeltaX;
                nx = -stepX;
            }
            else
            {
                t = tMaxY;
                ty += stepY;
                tMaxY += tDeltaY;
                ny = -stepY;
            }
            if (t > 1) return null;
            if ((At(world, tx, ty) & stops) != 0) return (t, nx, ny);
        }
    }

    /// <summary>True if nothing on a layer of `stops` lies on the line between two points: what one can see of the other.</summary>
    public static bool Clear(World world, double x0, double y0, double x1, double y1, Layers stops = Layers.Terrain) =>
        FirstTile(world, x0, y0, x1, y1, stops) == null;
}
