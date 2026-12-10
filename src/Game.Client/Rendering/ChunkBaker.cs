// Bakes a chunk: paints its ground once and lists what stands in it and what gives light (engine guide §5.7). Everything it makes
// comes from the tiles alone, so it can be thrown away and made again exactly: the world is the only truth.
//
// A tile's picture depends on its neighbours (a wall's shadow, a pit's lip, a ground reaching in), so baking
// reads up to two tiles past the chunk's edge, and a change that near makes the chunk dirty.
//
// The baking is done on the CPU and knows nothing of the GPU, so the overview (Overview.cs) can use it with
// no window.

using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public static class ChunkBaker
{
    const int TS = World.TS;

    /// <summary>How far a change reaches: a chunk is baked again when a tile within this many tiles of it changes.</summary>
    public const int Reach = 2;

    public static void Bake(World world, ArtLibrary art, BakedChunk baked)
    {
        PixelCanvas ground = baked.Ground;
        ground.ResetState();
        ground.ClearRect(0, 0, ground.Width, ground.Height);
        ground.Blend = BlendMode.Copy;
        baked.Walls.Clear();
        baked.Objects.Clear();
        baked.Lights.Clear();

        int x0 = baked.Cx * Chunk.Size, y0 = baked.Cy * Chunk.Size;
        for (int ly = 0; ly < Chunk.Size; ly++)
        {
            for (int lx = 0; lx < Chunk.Size; lx++)
            {
                int x = x0 + lx, y = y0 + ly;
                ushort g = world.GetTile(TileLayer.Ground, x, y);
                ushort wall = world.GetTile(TileLayer.Wall, x, y);
                ushort obj = world.GetTile(TileLayer.Object, x, y);

                if (g != Tiles.None)
                {
                    ground.DrawImage(art.GroundAt(g, x, y), lx * TS, ly * TS);
                    // Under a wall the ground is never seen, so its edges are not worth painting.
                    if (wall == Tiles.None)
                    {
                        GroundArt.Around around = AroundGround(world, x, y, g);
                        GroundArt.PaintEdges(ground, lx * TS, ly * TS, x, y, around, art.GroundAt);
                    }
                }

                if (wall != Tiles.None)
                {
                    WallArt.Open open = OpenRound(world, x, y);
                    PixelCanvas picture = art.Wall(wall, WallArt.DesignAt(x, y), open);
                    baked.Walls.Add(new StandingTile(x, y, wall, picture, open.HasFlag(WallArt.Open.South)));
                }
                if (obj != Tiles.None)
                {
                    baked.Objects.Add(new StandingTile(x, y, obj, null, false));
                    if (Tiles.Of(obj).Light != null) baked.Lights.Add(new StandingTile(x, y, obj, null, false));
                }
            }
        }
        baked.Dirty = false;
    }

    static GroundArt.Around AroundGround(World world, int x, int y, ushort kind)
    {
        int rank = Tiles.Of(kind).Rank;
        return new GroundArt.Around
        {
            WallNorth = world.IsWall(x, y - 1),
            WallWest = world.IsWall(x - 1, y),
            WallNorthWest = world.IsWall(x - 1, y - 1),
            PitNorth = world.GetTile(TileLayer.Ground, x, y - 1) == Tiles.None,
            PitEast = world.GetTile(TileLayer.Ground, x + 1, y) == Tiles.None,
            PitSouth = world.GetTile(TileLayer.Ground, x, y + 1) == Tiles.None,
            PitWest = world.GetTile(TileLayer.Ground, x - 1, y) == Tiles.None,
            HigherNorth = Higher(x, y - 1),
            HigherEast = Higher(x + 1, y),
            HigherSouth = Higher(x, y + 1),
            HigherWest = Higher(x - 1, y),
        };

        ushort Higher(int nx, int ny)
        {
            ushort other = world.GetTile(TileLayer.Ground, nx, ny);
            return other != Tiles.None && Tiles.Of(other).Rank > rank ? other : Tiles.None;
        }
    }

    /// <summary>Which of a wall's eight neighbours are not walls.</summary>
    public static WallArt.Open OpenRound(World world, int x, int y)
    {
        WallArt.Open open = WallArt.Open.None;
        if (!world.IsWall(x, y - 1)) open |= WallArt.Open.North;
        if (!world.IsWall(x + 1, y)) open |= WallArt.Open.East;
        if (!world.IsWall(x, y + 1)) open |= WallArt.Open.South;
        if (!world.IsWall(x - 1, y)) open |= WallArt.Open.West;
        if (!world.IsWall(x + 1, y - 1)) open |= WallArt.Open.NorthEast;
        if (!world.IsWall(x + 1, y + 1)) open |= WallArt.Open.SouthEast;
        if (!world.IsWall(x - 1, y + 1)) open |= WallArt.Open.SouthWest;
        if (!world.IsWall(x - 1, y - 1)) open |= WallArt.Open.NorthWest;
        return WallArt.Normalise(open);
    }
}
