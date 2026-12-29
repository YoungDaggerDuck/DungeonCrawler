// The active area (engine guide §8.6). Creatures and drops are stepped only in the chunks near the player's;
// a ring more is kept in the world; the rest is put away, with the creatures and drops that stand in it, into
// the session's keeper (IChunkKeeper.cs). When the player comes near again, Generation asks this to bring a
// chunk back as it was left before it would make one, so nothing is made twice and nothing done is undone.
//
// A roaming creature, one the spawn director brought, is let go with its chunk rather than kept (decision 0063).
// A chunk's timers go with it, and what came due while it was away is done as it comes back (Growth, decision 0065).
//
// Distances are counted in chunks, the most of across and down, as Generation counts them. A chunk is made
// within Generation.Around (4) of the player's, stepped within Active (5) and put away beyond Loaded (6): the
// gap between coming and going is two chunks, so walking to and fro over one edge puts nothing away. What that is in
// tiles, and how far past every window it lies, is in Rings.cs.

using Engine;
using Game.Worlds;

namespace Game.Sim;

public sealed class Keeping
{
    /// <summary>Creatures and drops in chunks this near the player's are stepped (a chunk more than the guide's starting value: decision 0151).</summary>
    public const int Active = Generation.Around + 1;

    /// <summary>Chunks this near the player's stay in the world; those farther are put away.</summary>
    public const int Loaded = Active + 1;

    readonly GameSession s;
    (int X, int Y)? lastChunk;
    (int X, int Y) playerChunk;
    readonly List<Chunk> far = [];

    /// <summary>Where chunks go when they are put away.</summary>
    public IChunkKeeper Keeper { get; }

    /// <summary>How many chunks have been put away, and how many brought back.</summary>
    public int PutAway { get; private set; }
    public int BroughtBack { get; private set; }

    public Keeping(GameSession session, IChunkKeeper keeper)
    {
        s = session;
        Keeper = keeper;
        playerChunk = ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        keeper.Attach(session);
    }

    /// <summary>The chunk a place in art pixels lies in, counted in chunks.</summary>
    public static (int X, int Y) ChunkOf(double x, double y) =>
        (Num.FloorDiv(Num.FloorToInt(x / World.TS), Chunk.Size), Num.FloorDiv(Num.FloorToInt(y / World.TS), Chunk.Size));

    /// <summary>How far one chunk is from another, in chunks: the most of across and down.</summary>
    public static int Apart((int X, int Y) a, (int X, int Y) b) => Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));

    /// <summary>True if what stands at a place in art pixels is stepped this tick: it is near enough the player.</summary>
    public bool IsActive(double x, double y) => Apart(ChunkOf(x, y), playerChunk) <= Active;

    /// <summary>
    /// One tick, after Generation: when the player has come into another chunk, every chunk beyond Loaded is
    /// put away, in order of place so that it goes the same way every time.
    /// </summary>
    public void Step()
    {
        playerChunk = ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        if (lastChunk == playerChunk) return;
        lastChunk = playerChunk;

        far.Clear();
        foreach (Chunk chunk in s.World.Chunks)
            if (Apart((chunk.Cx, chunk.Cy), playerChunk) > Loaded) far.Add(chunk);
        far.Sort((a, b) => a.Cy != b.Cy ? a.Cy.CompareTo(b.Cy) : a.Cx.CompareTo(b.Cx));
        foreach (Chunk chunk in far) Away(chunk);
        far.Clear();
    }

    // A chunk leaves the world, and what stands in it goes with it; a roaming creature is let go instead (decision 0063), and so is a raven thief, whose camp knows of them (decision 0216),
    // so that what is kept is what was made there and what the player left.
    void Away(Chunk chunk)
    {
        List<Mob> mobs = s.Mobs.TakeIn(chunk.Cx, chunk.Cy);
        mobs.RemoveAll(static mob => mob.Camp > 0);
        int roaming = mobs.RemoveAll(static mob => mob.Roaming);
        if (roaming > 0) s.Spawning.LetGoWithChunk(roaming);
        List<Drop> drops = s.Drops.TakeIn(chunk.Cx, chunk.Cy);
        s.World.RemoveChunk(chunk.Cx, chunk.Cy);
        Keeper.PutAway(new KeptChunk(chunk, mobs, drops));
        PutAway++;
    }

    /// <summary>
    /// Brings the chunk kept for a place back into the world, with what stood in it, if one is kept, and says
    /// what became of it (Brought). Its tiles are as they were left and raise no event but the chunk's coming; then
    /// what time did to it while it was away is done (Growth.CatchUp), before anything else in the tick acts in it.
    /// This is the one way a chunk comes back: walking, a jump, waking after dying, and opening.
    /// </summary>
    public Brought BringBack(int cx, int cy)
    {
        KeptChunk? kept = Keeper.BringBack(cx, cy, out bool later);
        if (kept == null) return later ? Brought.Later : Brought.Never;
        s.World.AddChunk(kept.Chunk);
        foreach (Mob mob in kept.Mobs) s.Mobs.Resume(mob);
        foreach (Drop drop in kept.Drops) s.Drops.Resume(drop);
        s.Growth.CatchUp(kept.Chunk);
        BroughtBack++;
        return Brought.Back;
    }
}
