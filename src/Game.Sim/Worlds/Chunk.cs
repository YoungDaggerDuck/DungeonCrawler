// A piece of the world, 16 x 16 tiles (engine guide §8.3). It is the same chunk for storing, generating,
// baking and saving. Each layer has an array of tiles and an array of state bytes; inner loops take a chunk
// and index its arrays, and never look the chunk up for each tile. World.cs holds the chunks.
//
// It keeps the timers of its tiles too (TileTimer.cs, decision 0065): what belongs to a tile is kept with its chunk,
// as a chest's contents would be kept by its tile (engine guide §8.3). None by default, at most one for each place
// and layer, listed by when they are due, then layer, then place, so that the first is the next due. Only the
// session's Growth changes them, each with a change to its tile through the world's one door, and loading puts
// them back before the chunk comes into the world.

using System.Runtime.InteropServices;
using Game.Content;

namespace Game.Worlds;

public sealed class Chunk
{
    /// <summary>Tiles along one side.</summary>
    public const int Size = 16;

    public const int Area = Size * Size;
    public const int Layers = 5;

    /// <summary>The chunk's place, counted in chunks. Its first tile is (Cx · 16, Cy · 16).</summary>
    public int Cx { get; }
    public int Cy { get; }

    /// <summary>
    /// The version of generation that made it (Plan.GenVersion), or 0 for a chunk made by hand. A save keeps
    /// it with the chunk, so a change to generation shapes only chunks nobody has seen (engine guide §8.9).
    /// </summary>
    public int MadeBy { get; set; }

    readonly ushort[][] tiles = new ushort[Layers][];
    readonly byte[][] states = new byte[Layers][];

    // The timers, by (Due, Layer, Index): made with the first.
    List<TileTimer>? timers;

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

    /// <summary>The timers of its tiles, by when they are due, then layer, then place: to be read, never kept.</summary>
    public ReadOnlySpan<TileTimer> Timers => timers == null ? [] : CollectionsMarshal.AsSpan(timers);

    /// <summary>The tick the first of its timers is due, or long.MaxValue if it has none.</summary>
    public long NextDue => timers is { Count: > 0 } list ? list[0].Due : long.MaxValue;

    /// <summary>The timer of a tile at a place in the chunk and a layer, if it has one.</summary>
    public TileTimer? TimerAt(int index, TileLayer layer)
    {
        int at = Find(index, layer);
        return at < 0 ? null : timers![at];
    }

    /// <summary>Sets the timer of a tile, in place of any it had. Only Growth and loading call this.</summary>
    public void SetTimer(TileTimer timer)
    {
        int had = Find(timer.Index, timer.Layer);
        if (had >= 0) timers!.RemoveAt(had);
        timers ??= [];
        int at = 0, end = timers.Count;
        // The first that the new one comes before: a binary search over the order kept.
        while (at < end)
        {
            int mid = (at + end) >> 1;
            if (timers[mid].Before(timer)) at = mid + 1;
            else end = mid;
        }
        timers.Insert(at, timer);
    }

    /// <summary>Lets go of the timer of a tile, if it has one. It gives back whether it had.</summary>
    public bool DropTimer(int index, TileLayer layer)
    {
        int at = Find(index, layer);
        if (at < 0) return false;
        timers!.RemoveAt(at);
        return true;
    }

    // Where in the list the timer of a place and layer is, or −1.
    int Find(int index, TileLayer layer)
    {
        if (timers == null) return -1;
        for (int i = 0; i < timers.Count; i++)
            if (timers[i].Index == index && timers[i].Layer == layer) return i;
        return -1;
    }

    /// <summary>
    /// A number for the chunk's place and every tile and state in it, and its timers: the same for two chunks exactly
    /// when they hold the same. World.Hash adds them up, and so does whatever keeps chunks put away. A chunk with no
    /// timers hashes as it did before chunks had them, so the golden worlds keep their hashes.
    /// </summary>
    public ulong Hash()
    {
        ulong h = 14695981039346656037UL;
        h = Mix(h, (uint)Cx);
        h = Mix(h, (uint)Cy);
        for (int layer = 0; layer < Layers; layer++)
        {
            ushort[] layerTiles = tiles[layer];
            byte[] layerStates = states[layer];
            // A chunk with no floor laid hashes as it did before there were floors (decision 0109).
            if (layer == (int)TileLayer.Floor && !layerTiles.AsSpan().ContainsAnyExcept((ushort)0) && !layerStates.AsSpan().ContainsAnyExcept((byte)0)) continue;
            for (int i = 0; i < Area; i++) h = Mix(h, ((uint)layerTiles[i] << 8) | layerStates[i]);
        }
        if (timers is not { Count: > 0 }) return h;
        h = Mix(h, (uint)timers.Count);
        foreach (TileTimer timer in timers)
        {
            h = Mix(h, ((uint)timer.Layer << 8) | timer.Index);
            h = Mix(h, (uint)timer.Due);
            h = Mix(h, (uint)(timer.Due >> 32));
            h = Mix(h, timer.Lot);
        }
        return h;

        static ulong Mix(ulong h, uint v) => (h ^ v) * 1099511628211UL;
    }
}
