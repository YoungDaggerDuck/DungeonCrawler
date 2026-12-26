// The keeper of a world that is never saved (IChunkKeeper.cs): the chunks the session lets go of are kept in
// memory as they are, and given back the same. A world started with --seed, and every test's, keeps its
// chunks here.

namespace Game.Sim;

public sealed class KeptAside : IChunkKeeper
{
    readonly Dictionary<(int, int), KeptChunk> kept = [];

    /// <summary>How many chunks are kept.</summary>
    public int Count => kept.Count;

    /// <summary>Every chunk kept, with what stands in it.</summary>
    public IEnumerable<KeptChunk> All => kept.Values;

    public void Attach(GameSession session) { }

    public void PutAway(KeptChunk chunk) => kept[(chunk.Chunk.Cx, chunk.Chunk.Cy)] = chunk;

    public KeptChunk? BringBack(int cx, int cy, out bool later)
    {
        later = false;
        return kept.Remove((cx, cy), out KeptChunk? chunk) ? chunk : null;
    }

    /// <summary>Never: what is kept in memory can always be read.</summary>
    public bool WaitsFor(int cx, int cy) => false;

    public ulong Hash()
    {
        ulong total = 0;
        foreach (KeptChunk chunk in kept.Values) total += Hashing.Kept(chunk);
        return total;
    }
}
