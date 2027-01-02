// Time written down (engine guide §7, "Long waits are a time written down"; decision 0065). What changes with time is a
// line of the growth table (GrowthRules); a tile of such a kind keeps, in its chunk, the tick it is due and the lot it
// was drawn (TileTimer), and this fires it on that tick, near the player or far away, exactly the same either way.
//
//   A tile changed through the world's one door, by anything but this, loses its timer in that layer; if what it
//   became has a line, it is given one: a lot drawn from the session's chance, and the tick it is due, now and the
//   ticks the lot gives. Placing, digging, a test's SetTile and the console all come through that door.
//   Each tick, after the drops, every chunk in the world whose next timer is due fires what is due, in order of place,
//   and in each chunk by when each is due, then layer, then place. Firing writes what the line becomes (marked as its
//   own); if that has a line too, its timer is counted from the due tick, not from now, its lot made from the last.
//   So a timer long overdue fires its whole chain at once, as it would have one by one. A firing draws no chance.
//   A chunk put away is not stepped and costs nothing; as it comes back (Keeping.BringBack, the one way it comes),
//   every timer due by the last tick whose step has run is fired at once, before anything else acts in it: within a
//   tick, those due before it, a timer due on this very tick being left to this tick's step, as it would be near;
//   between ticks, as a world opens, those due by the tick just played.
//
// Nothing spreads: a timer changes its own tile and reads nothing else, no neighbour, no light, no body. So nothing
// here depends on the order chunks come back in, and a chunk is, at any tick, tile for tile and timer for timer what
// it would have been had it stayed near. What a creature that waits or grows keeps, later, is the same idea: the tick
// it is due, kept on itself (decision 0065).

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Growth
{
    readonly GameSession s;
    readonly List<Chunk> due = [];
    bool firing;

    // The last tick whose due timers have all fired in the chunks in the world: the tick before this one within a tick
    // until this tick's step has run, and this one after it, between ticks. Worked out again on opening (Resume), never
    // saved. A chunk that comes back is caught up to it, so that it is what a chunk that stayed would be at that moment.
    long through;

    public Growth(GameSession session)
    {
        s = session;
        s.World.TileChanged += Changed;
    }

    /// <summary>How many timers have fired in this session, and how many of those as their chunk came back. Counters for tests; not saved.</summary>
    public int Fired { get; private set; }
    public int CaughtUp { get; private set; }

    /// <summary>How many timers have been set by a change through the one door. A counter for tests; not saved.</summary>
    public int Set { get; private set; }

    // A tile changed by anything but a firing: its timer in that layer goes, and what it became is timed if it has a line.
    void Changed(TileChange change)
    {
        if (firing || change.Before == change.After) return;
        Chunk chunk = s.World.ChunkAt(change.X, change.Y)!; // a tile changes only where there is a chunk
        int index = Chunk.Index(change.X & (Chunk.Size - 1), change.Y & (Chunk.Size - 1));
        chunk.DropTimer(index, change.Layer);
        if (s.GrowthRules.For(change.After) is not { } line || line.Layer != change.Layer) return;
        uint lot = s.Random.NextUInt();
        chunk.SetTimer(new TileTimer((byte)index, change.Layer, s.TickNo + line.Ticks(lot), lot));
        Set++;
    }

    /// <summary>The time of a timed tile begins again from this tick, as if it had only now become what it is: a furnace that something more is melted in. Nothing for a tile with no line.</summary>
    public void Again(TileLayer layer, int x, int y)
    {
        if (s.World.ChunkAt(x, y) is not { } chunk || s.GrowthRules.For(s.World.GetTile(layer, x, y)) is not { } line || line.Layer != layer) return;
        int index = Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1));
        chunk.DropTimer(index, layer);
        uint lot = s.Random.NextUInt();
        chunk.SetTimer(new TileTimer((byte)index, layer, s.TickNo + line.Ticks(lot), lot));
        Set++;
    }

    /// <summary>It rains on a tile (Rain.cs, decision 0269): if something grows there its time comes so many ticks sooner, but never at once.</summary>
    internal void Hastens(int x, int y, int ticks)
    {
        if (s.World.ChunkAt(x, y) is not { } chunk) return;
        int index = Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1));
        if (chunk.TimerAt(index, TileLayer.Object) is not { } timer || s.GrowthRules.For(chunk.Tiles(TileLayer.Object)[index]) is not { Rule.Dry: false } || timer.Due <= s.TickNo + 1) return;
        chunk.DropTimer(index, TileLayer.Object);
        chunk.SetTimer(timer with { Due = Math.Max(s.TickNo + 1, timer.Due - ticks) });
    }

    /// <summary>
    /// The tick a tile's time began, if it is timed: when it came through the one door, or when the tile before it in a
    /// chain came due. Worked out from its timer (its due tick less what its lot gives), so nothing more is kept.
    /// Nothing for a tile with no timer, or in no chunk.
    /// </summary>
    public long? Began(TileLayer layer, int x, int y)
    {
        Chunk? chunk = s.World.ChunkAt(x, y);
        if (chunk == null) return null;
        int index = Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1));
        if (chunk.TimerAt(index, layer) is not { } timer || s.GrowthRules.For(chunk.Tiles(layer)[index]) is not { } line) return null;
        return timer.Due - line.Ticks(timer.Lot);
    }

    /// <summary>One tick, after the drops: what is due in every chunk in the world, in order of place. Usually nothing.</summary>
    public void Step()
    {
        long now = s.TickNo;
        through = now;
        foreach (Chunk chunk in s.World.Chunks)
            if (chunk.NextDue <= now) due.Add(chunk);
        if (due.Count == 0) return;
        due.Sort(static (a, b) => a.Cy != b.Cy ? a.Cy.CompareTo(b.Cy) : a.Cx.CompareTo(b.Cx));
        foreach (Chunk chunk in due) FireDue(chunk, now);
        due.Clear();
    }

    /// <summary>
    /// A chunk come back into the world (Keeping.BringBack): every timer due by the last tick whose step has run fired now,
    /// as near play would have fired it then, before anything else acts in the chunk. Within a tick that is every timer due
    /// before it, a timer due on this very tick being left to this tick's step, as near; between ticks (as a world opens),
    /// every timer due by the tick just played. It gives back how many fired.
    /// </summary>
    public int CatchUp(Chunk chunk)
    {
        int fired = FireDue(chunk, through);
        CaughtUp += fired;
        return fired;
    }

    /// <summary>A session opened at a tick (GameSession.Resume): every timer due by it had fired before it was saved.</summary>
    public void Resume(long tickNo) => through = tickNo;

    // Fires a chunk's timers due by a tick, first due first; one a firing sets that is due by then fires too.
    int FireDue(Chunk chunk, long until)
    {
        int fired = 0;
        while (chunk.NextDue <= until)
        {
            TileTimer timer = chunk.Timers[0];
            chunk.DropTimer(timer.Index, timer.Layer);
            if (Fire(chunk, timer)) fired++;
        }
        Fired += fired;
        return fired;
    }

    // A timer's time has come: its tile becomes what its line says, and that is timed in turn from the due tick.
    bool Fire(Chunk chunk, in TileTimer timer)
    {
        // Every change but a firing takes its timer, so the tile is its line's; a world played by other tables may have none.
        if (s.GrowthRules.For(chunk.Tiles(timer.Layer)[timer.Index]) is not { } line) return false;
        int x = chunk.TileX + (timer.Index & (Chunk.Size - 1)), y = chunk.TileY + timer.Index / Chunk.Size;
        firing = true;
        try
        {
            s.World.SetTile(timer.Layer, x, y, line.Becomes, line.Rule.Afresh ? (byte)0 : s.World.GetState(timer.Layer, x, y)); // which of its pictures it is stays (a row of tea, decision 0137)
        }
        finally
        {
            firing = false;
        }
        if (s.GrowthRules.For(line.Becomes) is { } next && next.Layer == timer.Layer)
        {
            uint lot = Hash.Bits(unchecked((int)timer.Lot), 1, Luck.ChainSalt);
            chunk.SetTimer(new TileTimer(timer.Index, timer.Layer, timer.Due + next.Ticks(lot), lot));
        }
        return true;
    }
}
