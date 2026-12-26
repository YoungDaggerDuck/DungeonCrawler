// The census (decision 0060): how many of every kind of tile each chunk in the world holds, in all its layers, and
// where in it the things that give light lie. It is worked out from the tiles and kept up to date through the world's
// one door: a chunk is counted as it comes (1,024 reads), dropped as it goes, and a tile changed moves one from the
// count of the tile before to the count of the tile after. So what it holds is always what a count made afresh would
// find, and it is never saved and never hashed. The biome felt at a place (Felt.cs) and the simulation's light, a yes
// or no (Census.Lights.cs), read it.
//
// It is made first in the session, before anything brings a chunk, so it hears every chunk come; the chunks a world
// made by hand already holds are counted as it is made. A chunk's arrays are kept when it goes, for the next that
// comes, so walking makes none once the world round the player is full.

using System.Runtime.InteropServices;
using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Census : IDisposable
{
    // What is counted in one chunk: each kind of tile, and the places of what gives light in its object layer, by
    // index in the chunk, lowest first.
    sealed class Tally
    {
        public readonly int[] Counts = new int[Tiles.Count];
        public readonly List<int> Lights = [];
    }

    readonly World world;
    readonly Dictionary<long, Tally> byChunk = [];
    readonly Stack<Tally> spare = new();

    /// <summary>A census of a world: it counts the chunks already in it, and follows every chunk and tile after.</summary>
    public Census(World world)
    {
        this.world = world;
        foreach (Chunk chunk in world.Chunks) Count(chunk);
        world.ChunkAdded += Count;
        world.ChunkRemoved += Drop;
        world.TileChanged += Changed;
    }

    /// <summary>Lets go of the world's events.</summary>
    public void Dispose()
    {
        world.ChunkAdded -= Count;
        world.ChunkRemoved -= Drop;
        world.TileChanged -= Changed;
    }

    /// <summary>The world it counts: what a felt rule counted near a place reads (Felt.cs).</summary>
    internal World World => world;

    /// <summary>How many chunks are counted: every chunk in the world.</summary>
    public int Chunks => byChunk.Count;

    /// <summary>How many of each kind of tile a chunk holds, in all its layers, by tile id; nothing for a chunk not in the world.</summary>
    public ReadOnlySpan<int> CountsIn(int cx, int cy) => byChunk.TryGetValue(Key(cx, cy), out Tally? tally) ? tally.Counts : [];

    /// <summary>How many of a kind of tile a chunk holds, in all its layers; 0 for a chunk not in the world.</summary>
    public int Count(int cx, int cy, ushort tile) => byChunk.TryGetValue(Key(cx, cy), out Tally? tally) ? tally.Counts[tile] : 0;

    /// <summary>Where in a chunk the objects that give light lie, by index in the chunk, lowest first; nothing for a chunk not in the world.</summary>
    public ReadOnlySpan<int> LightsIn(int cx, int cy) =>
        byChunk.TryGetValue(Key(cx, cy), out Tally? tally) ? CollectionsMarshal.AsSpan(tally.Lights) : [];

    /// <summary>A chunk's counts as kept, to be read and never written; nothing for a chunk not in the world.</summary>
    internal int[]? Counted(int cx, int cy) => byChunk.TryGetValue(Key(cx, cy), out Tally? tally) ? tally.Counts : null;

    static long Key(int cx, int cy) => ((long)cx << 32) | (uint)cy;

    void Count(Chunk chunk)
    {
        long key = Key(chunk.Cx, chunk.Cy);
        if (!byChunk.TryGetValue(key, out Tally? tally))
        {
            tally = spare.Count > 0 ? spare.Pop() : new Tally();
            byChunk[key] = tally;
        }
        Array.Clear(tally.Counts);
        tally.Lights.Clear();
        for (int layer = 0; layer < Chunk.Layers; layer++)
        {
            ushort[] tiles = chunk.Tiles((TileLayer)layer);
            for (int i = 0; i < Chunk.Area; i++)
            {
                ushort tile = tiles[i];
                tally.Counts[tile]++;
                if (layer == (int)TileLayer.Object && Tiles.Of(tile).Light != null) tally.Lights.Add(i);
            }
        }
    }

    void Drop(Chunk chunk)
    {
        if (byChunk.Remove(Key(chunk.Cx, chunk.Cy), out Tally? tally)) spare.Push(tally);
    }

    void Changed(TileChange change)
    {
        if (!byChunk.TryGetValue(Key(Num.FloorDiv(change.X, Chunk.Size), Num.FloorDiv(change.Y, Chunk.Size)), out Tally? tally)) return;
        if (change.Before == change.After) return;
        tally.Counts[change.Before]--;
        tally.Counts[change.After]++;
        if (change.Layer != TileLayer.Object) return;
        int i = Chunk.Index(change.X & (Chunk.Size - 1), change.Y & (Chunk.Size - 1));
        if (Tiles.Of(change.Before).Light != null)
        {
            int at = tally.Lights.BinarySearch(i);
            if (at >= 0) tally.Lights.RemoveAt(at);
        }
        if (Tiles.Of(change.After).Light != null)
        {
            int at = tally.Lights.BinarySearch(i);
            if (at < 0) tally.Lights.Insert(~at, i);
        }
    }
}
