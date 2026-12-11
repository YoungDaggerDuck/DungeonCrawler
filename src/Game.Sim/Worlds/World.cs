// The world: tiles in chunks, the one door for change, and the questions asked of tiles (engine guide §8.3).
//
// The world is the only truth. Pictures, light and paths are worked out from the tiles, and any of them can
// be thrown away and made again exactly. So a tile changes through one method, SetTile, which raises events,
// and whatever is worked out from the tiles listens. Loading and generating write tiles straight into chunks,
// without events, before anything is worked out from them.
//
// Places are in tiles here. A tile is TS art pixels, and everything that moves is placed in art pixels.

using Engine;
using Game.Content;

namespace Game.Worlds;

public sealed class World(int seed)
{
    /// <summary>Art pixels to a tile.</summary>
    public const int TS = 16;

    readonly Dictionary<long, Chunk> chunks = [];
    Chunk? last;

    public int Seed { get; } = seed;

    /// <summary>Raised before a tile is written, for whatever must act first.</summary>
    public event Action<TileChange>? TileChanging;

    /// <summary>Raised after a tile is written.</summary>
    public event Action<TileChange>? TileChanged;

    /// <summary>Raised when a chunk comes into the world, and when one leaves it. The caches listen.</summary>
    public event Action<Chunk>? ChunkAdded;
    public event Action<Chunk>? ChunkRemoved;

    public int ChunkCount => chunks.Count;

    public IEnumerable<Chunk> Chunks => chunks.Values;

    static long Key(int cx, int cy) => ((long)cx << 32) | (uint)cy;

    /// <summary>The chunk at a place counted in chunks, or nothing if it is not in the world.</summary>
    public Chunk? GetChunk(int cx, int cy)
    {
        Chunk? c = last;
        if (c != null && c.Cx == cx && c.Cy == cy) return c;
        if (chunks.TryGetValue(Key(cx, cy), out c)) last = c;
        return c;
    }

    /// <summary>The chunk that holds a tile, or nothing if it is not in the world.</summary>
    public Chunk? ChunkAt(int x, int y) => GetChunk(Num.FloorDiv(x, Chunk.Size), Num.FloorDiv(y, Chunk.Size));

    /// <summary>Puts a finished chunk into the world. Its tiles are written before this, without events.</summary>
    public void AddChunk(Chunk chunk)
    {
        chunks[Key(chunk.Cx, chunk.Cy)] = chunk;
        last = chunk;
        ChunkAdded?.Invoke(chunk);
    }

    public bool RemoveChunk(int cx, int cy)
    {
        if (!chunks.Remove(Key(cx, cy), out Chunk? chunk)) return false;
        if (last == chunk) last = null;
        ChunkRemoved?.Invoke(chunk);
        return true;
    }

    /// <summary>The tile at a place in a layer. Where there is no chunk there is nothing.</summary>
    public ushort GetTile(TileLayer layer, int x, int y)
    {
        Chunk? chunk = ChunkAt(x, y);
        return chunk == null ? Tiles.None : chunk.Tiles(layer)[Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1))];
    }

    public byte GetState(TileLayer layer, int x, int y)
    {
        Chunk? chunk = ChunkAt(x, y);
        return chunk == null ? (byte)0 : chunk.States(layer)[Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1))];
    }

    /// <summary>
    /// The one door for change. In this order it: returns if nothing would change; raises TileChanging;
    /// writes the tile; raises TileChanged with the place and the tile before and after.
    /// It gives back whether anything changed. A place with no chunk cannot be changed.
    /// </summary>
    public bool SetTile(TileLayer layer, int x, int y, ushort tile, byte state = 0)
    {
        Chunk? chunk = ChunkAt(x, y);
        if (chunk == null) return false;
        int i = Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1));
        ushort[] tiles = chunk.Tiles(layer);
        byte[] states = chunk.States(layer);
        if (tiles[i] == tile && states[i] == state) return false;

        var change = new TileChange(layer, x, y, tiles[i], states[i], tile, state);
        TileChanging?.Invoke(change);
        tiles[i] = tile;
        states[i] = state;
        TileChanged?.Invoke(change);
        return true;
    }

    // ---- The questions asked of tiles ----

    /// <summary>True where a wall stands.</summary>
    public bool IsWall(int x, int y) => GetTile(TileLayer.Wall, x, y) != Tiles.None;

    /// <summary>True where there is ground and no wall: somewhere to stand.</summary>
    public bool IsOpen(int x, int y) => !IsWall(x, y) && GetTile(TileLayer.Ground, x, y) != Tiles.None;

    /// <summary>
    /// A number that is the same for two worlds exactly when all their tiles and states are the same. Tests
    /// compare worlds by it. It does not depend on the order the chunks were added in.
    /// </summary>
    public ulong Hash()
    {
        ulong total = 0;
        foreach (Chunk chunk in chunks.Values)
        {
            ulong h = 14695981039346656037UL;
            h = Mix(h, (uint)chunk.Cx);
            h = Mix(h, (uint)chunk.Cy);
            for (int layer = 0; layer < Chunk.Layers; layer++)
            {
                ushort[] tiles = chunk.Tiles((TileLayer)layer);
                byte[] states = chunk.States((TileLayer)layer);
                for (int i = 0; i < Chunk.Area; i++) h = Mix(h, ((uint)tiles[i] << 8) | states[i]);
            }
            // Each chunk's hash holds its own place, so adding them up is safe and needs no order.
            total += h * 0x9E3779B97F4A7C15UL;
        }
        return total;

        static ulong Mix(ulong h, uint v) => (h ^ v) * 1099511628211UL;
    }
}
