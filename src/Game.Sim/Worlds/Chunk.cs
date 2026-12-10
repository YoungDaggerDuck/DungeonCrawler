// A piece of the world, 16 x 16 tiles (engine guide §8.3). It is the same chunk for storing, generating,
// baking and saving. Each layer has an array of tiles and an array of state bytes; inner loops take a chunk
// and index its arrays, and never look the chunk up for each tile. World.cs holds the chunks.

using Game.Content;

namespace Game.Worlds;

public sealed class Chunk
{
    /// <summary>Tiles along one side.</summary>
    public const int Size = 16;

    public const int Area = Size * Size;
    public const int Layers = 4;

    /// <summary>The chunk's place, counted in chunks. Its first tile is (Cx · 16, Cy · 16).</summary>
    public int Cx { get; }
    public int Cy { get; }

    readonly ushort[][] tiles = new ushort[Layers][];
    readonly byte[][] states = new byte[Layers][];

    public Chunk(int cx, int cy)
    {
        Cx = cx;
        Cy = cy;
        for (int layer = 0; layer < Layers; layer++)
        {
            tiles[layer] = new ushort[Area];
            states[layer] = new byte[Area];
        }
    }

    /// <summary>The first tile's place in the world.</summary>
    public int TileX => Cx * Size;
    public int TileY => Cy * Size;

    /// <summary>A layer's tiles, row by row. The index of the tile at (x, y) within the chunk is y · 16 + x.</summary>
    public ushort[] Tiles(TileLayer layer) => tiles[(int)layer];

    public byte[] States(TileLayer layer) => states[(int)layer];

    public static int Index(int localX, int localY) => localY * Size + localX;
}
