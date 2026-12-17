// A time written down for a tile (engine guide §7, "Long waits are a time written down"; decision 0065): the tick a
// tile of a chunk is due to change, and the lot it was given when it appeared, from which how long it takes was
// worked out. A chunk keeps its timers (Chunk.cs), at most one for each place and layer; only the session's Growth
// changes them, and loading puts them back. It is not called Timer, which the implicit usings would take for
// System.Threading's.

using Game.Content;

namespace Game.Worlds;

/// <param name="Index">The tile's place in its chunk: y · 16 + x.</param>
/// <param name="Layer">The layer of the tile that is timed.</param>
/// <param name="Due">The tick it is due on (GameSession.TickNo).</param>
/// <param name="Lot">The number drawn for it when it appeared: how long it took came from this, and the next of a chain comes from it.</param>
public readonly record struct TileTimer(byte Index, TileLayer Layer, long Due, uint Lot)
{
    /// <summary>True if this timer comes before another: by its due tick, then its layer, then its place.</summary>
    public bool Before(in TileTimer other) =>
        Due != other.Due ? Due < other.Due : Layer != other.Layer ? Layer < other.Layer : Index < other.Index;
}
