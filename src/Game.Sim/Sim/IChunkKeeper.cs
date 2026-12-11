// Where the session puts the chunks it lets go of (engine guide §8.6): the seam between the simulation and
// whatever keeps them. The simulation knows only this. KeptAside.cs keeps them in memory, for a world that is
// never saved; Game.Saves keeps them in region files, for one that is. Keeping.cs is what calls it.

namespace Game.Sim;

public interface IChunkKeeper
{
    /// <summary>The session whose chunks these are. Its making calls this, before any chunk comes or goes.</summary>
    void Attach(GameSession session);

    /// <summary>Takes a chunk the session has let go of, with what stood in it.</summary>
    void PutAway(KeptChunk kept);

    /// <summary>
    /// Gives back the chunk kept for a place, as it was put away, and keeps it no longer. Nothing if none is
    /// kept there: it was never made, or it could not be read. Nothing too, with later set, if one is kept
    /// but cannot be read just now: then it must not be made in its place, and is asked for again later.
    /// </summary>
    KeptChunk? BringBack(int cx, int cy, out bool later);

    /// <summary>
    /// True if a chunk is kept but cannot be read just now (its region file is held by another program): what
    /// BringBack would answer with later. A question that changes nothing, for what must not begin unless the
    /// chunk can come back, such as the console's /go. False for a chunk in the world or never kept.
    /// </summary>
    bool WaitsFor(int cx, int cy);

    /// <summary>
    /// A number for everything kept, the same for two keepers exactly when they keep the same chunks with the
    /// same things in them (Hashing.Kept). The session's hash takes it in. It is for comparing runs in tests:
    /// it may read, but changes nothing and tells nobody anything.
    /// </summary>
    ulong Hash();
}
