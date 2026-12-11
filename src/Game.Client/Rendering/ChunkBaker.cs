// Bakes a chunk: paints its ground and its walls, and lists what stands in it and what gives light
// (engine guide §5.7). Everything it makes comes from the tiles alone, so it can be thrown away and made again
// exactly: the world is the only truth.
//
// The painting is TerrainPainter's (Game.Client/Art/Terrain). A pixel depends on the tiles up to two tiles
// from it, so baking reads that far past the chunk's edge, and a change makes the tiles within that reach of
// it out of date, in whichever chunks they lie. Only those tiles are painted again.
//
// The baking is done on the CPU and knows nothing of the GPU, so the overview (Overview.cs) can use it with
// no window.

using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public static class ChunkBaker
{
    /// <summary>How far a change reaches: the tiles within this many tiles of it are painted again.</summary>
    public const int Reach = TerrainPainter.Reads;

    /// <summary>
    /// Paints whatever of a baked chunk is out of date, and makes its lists afresh. With `rows`, it paints
    /// that many rows of tiles at most and leaves the rest out of date, so that a chunk not yet wanted can
    /// be painted a strip at a time. It gives back whether the chunk is now wholly up to date; until it is,
    /// its lists are not made and it is not to be drawn.
    /// </summary>
    public static bool Bake(World world, BakedChunk baked, int rows = int.MaxValue)
    {
        if (!baked.Dirty) return true;
        int x0 = baked.Cx * Chunk.Size, y0 = baked.Cy * Chunk.Size;
        (int dx0, int dy0, int dx1, int dy1) = baked.DirtyTiles;
        int last = (int)Math.Min((long)dy0 + rows - 1, dy1);
        TerrainPainter.PaintGround(world, baked.Ground, x0, y0, x0 + dx0, y0 + dy0, x0 + dx1, y0 + last);
        TerrainPainter.PaintWalls(world, baked.Walls, x0, y0, x0 + dx0, y0 + dy0, x0 + dx1, y0 + last);
        if (last < dy1)
        {
            baked.MarkPaintedDownTo(last);
            return false;
        }

        baked.WallRows = 0;
        baked.Objects.Clear();
        baked.Lights.Clear();
        Chunk? chunk = world.GetChunk(baked.Cx, baked.Cy);
        if (chunk != null)
        {
            ushort[] walls = chunk.Tiles(TileLayer.Wall), objects = chunk.Tiles(TileLayer.Object);
            for (int ly = 0; ly < Chunk.Size; ly++)
            {
                for (int lx = 0; lx < Chunk.Size; lx++)
                {
                    int x = x0 + lx, y = y0 + ly, at = Chunk.Index(lx, ly);
                    if (walls[at] != Tiles.None) baked.WallRows |= 1 << ly;
                    ushort obj = objects[at];
                    // One that lies flat was painted with the ground (TerrainPainter.Ground.cs), and stands in no list.
                    if (obj == Tiles.None || Tiles.Of(obj).Flat) continue;
                    baked.Objects.Add(new StandingTile(x, y, obj));
                    if (Tiles.Of(obj).Light != null) baked.Lights.Add(new StandingTile(x, y, obj));
                }
            }
        }
        baked.MarkClean();
        return true;
    }
}
