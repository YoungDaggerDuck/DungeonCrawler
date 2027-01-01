// Making the world as it is needed (engine guide §8.8). The world is made in chunks, each when the player
// first comes near it, from the plan. When a chunk is made, what lives there is put in it (Gen's Life.cs).
// A chunk that was made before and put away (Keeping.cs) is brought back as it was left instead, and what
// lived in it is not put there again. A session in a world made by hand has no plan: it only brings back.
//
// A chunk the player could see or stand on now is made at once. The rest are made a few to a tick, nearest
// first, so that walking into new ground never makes one tick long; and the plots those will need (decision 0053)
// are planned a few to a tick ahead of them, never waited for. Being a pure function of the plan and
// its place, a chunk could as well be made on another thread and handed over here at the start of a tick:
// this queue is where it would arrive.

using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class Generation
{
    /// <summary>
    /// Chunks are made out to this many chunks from the one the player is in: well past what can be seen (Rings), so that a water as long as thirty-six tiles is there whole before any window shows an end of it, and what is painted
    /// ahead has its neighbours.
    /// </summary>
    public const int Around = 4;

    /// <summary>Chunks this near the player's are made at once, whatever it costs: they may be on the screen now. Walking, they were made long before; after a jump, no window shows a world that is not there (Rings.Seen).</summary>
    public const int AtOnce = 2;

    /// <summary>How many of the others are made in a tick.</summary>
    public const int PerTick = 2;

    /// <summary>How many plots are planned ahead in a tick, for the chunks waiting to be made (decision 0053).</summary>
    public const int PlotsPerTick = 2;

    readonly GameSession s;
    readonly Queue<(int X, int Y)> waiting = new();
    readonly Queue<(int Px, int Py)> plotsAhead = new();
    readonly Queue<(int X, int Y)> grottosAhead = new();

    /// <summary>How many chunks past those that are made the squares of the shore are looked at, whether they have a grotto (decision 0169): that takes more than a chunk's own making, and is done before any chunk asks.</summary>
    public const int GrottosAhead = 3;

    // What else is to be planned while there is nothing nearer to plan: the plots round a place, ring by ring; null when they all are.
    (int Px, int Py, int Rings)? foreseen;
    (int X, int Y)? lastChunk;

    public Plan? Plan { get; }

    /// <summary>How many chunks have been made from the plan. One brought back is not made again.</summary>
    public int Made { get; private set; }

    /// <summary>
    /// How many plots chunks have had to plan in their own turn, none having planned them ahead: a counter for tests
    /// that planning ahead keeps up as the player walks (decision 0053). It is not saved: a session counts its own.
    /// </summary>
    public int PlannedInTurn { get; private set; }

    /// <summary>How many plots have been planned here, ahead of whoever will need them: a counter for tests, as the one before is. What more there are somebody else has asked for.</summary>
    public int PlannedAhead { get; private set; }

    /// <summary>How many chunks wait to be made.</summary>
    public int Waiting => waiting.Count;

    /// <summary>
    /// How far from the centre, in tiles, the farthest tile of any chunk made from the plan lies: a counter for
    /// tests of how far generation reaches (decision 0048). It is not saved: a session counts its own.
    /// </summary>
    public double Farthest { get; private set; }

    public Generation(GameSession session, Plan? plan)
    {
        s = session;
        Plan = plan;
    }

    /// <summary>Makes every chunk near a place at once, however many: for the start of a game. The place is in art pixels.</summary>
    public void EnsureAround(double x, double y)
    {
        (int cx, int cy) = Keeping.ChunkOf(x, y);
        lastChunk = (cx, cy);
        waiting.Clear();
        plotsAhead.Clear();
        for (int j = cy - Around; j <= cy + Around; j++)
            for (int i = cx - Around; i <= cx + Around; i++)
                if (s.World.GetChunk(i, j) == null) Make(i, j);
        PlanAround(x, y);
        foreach ((int gx, int gy) in GrottosAbout(cx, cy, Around)) Plan!.Grottos!.In(gx, gy);
    }

    /// <summary>Makes the chunks next to a place, as a tick does where the player stands: before somebody is set down there who wants to know first what is there now.</summary>
    internal void EnsureAt(double x, double y)
    {
        (int cx, int cy) = Keeping.ChunkOf(x, y);
        for (int j = cy - AtOnce; j <= cy + AtOnce; j++)
            for (int i = cx - AtOnce; i <= cx + AtOnce; i++)
                if (s.World.GetChunk(i, j) == null) Make(i, j);
    }

    // The squares of the shore within so many chunks of one that have yet to be looked at.
    IEnumerable<(int X, int Y)> GrottosAbout(int cx, int cy, int chunks)
    {
        if (Plan?.Grottos is not { } grottos) yield break;
        (int gx0, int gy0) = Grottos.SquareOf((cx - chunks) * Chunk.Size, (cy - chunks) * Chunk.Size);
        (int gx1, int gy1) = Grottos.SquareOf((cx + chunks + 1) * Chunk.Size - 1, (cy + chunks + 1) * Chunk.Size - 1);
        for (int gy = gy0; gy <= gy1; gy++)
            for (int gx = gx0; gx <= gx1; gx++)
                if (grottos.Wants(gx, gy)) yield return (gx, gy);
    }

    /// <summary>
    /// Plans every plot that touches a chunk near a place, for the start of a game too: a saved world's chunks come back without their plots having been asked for, and whoever asks the plan what lies here (the map
    /// does, as one walks) is to find it planned, as in a world made just now, and not to plan it in the middle of a tick.
    /// </summary>
    public void PlanAround(double x, double y)
    {
        if (Plan == null) return;
        (int cx, int cy) = Keeping.ChunkOf(x, y);
        ((int px0, int py0, _, _), (_, _, int px1, int py1)) = (Plots.For(cx - Around, cy - Around), Plots.For(cx + Around, cy + Around));
        for (int py = py0; py <= py1; py++)
            for (int px = px0; px <= px1; px++) Plan.Plots.At(px, py);
    }

    /// <summary>One tick: the world is there round the player before anything else happens in it.</summary>
    public void Step()
    {
        (int cx, int cy) = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        if (lastChunk != (cx, cy))
        {
            // The player is in another chunk: what is missing round it is listed afresh, ring by ring
            // outwards and in reading order within a ring, so that the order is the same every time.
            lastChunk = (cx, cy);
            waiting.Clear();
            for (int ring = 0; ring <= Around; ring++)
                for (int j = cy - ring; j <= cy + ring; j++)
                    for (int i = cx - ring; i <= cx + ring; i++)
                    {
                        if (Math.Max(Math.Abs(i - cx), Math.Abs(j - cy)) != ring || s.World.GetChunk(i, j) != null) continue;
                        if (ring <= AtOnce) Make(i, j);
                        else waiting.Enqueue((i, j));
                    }
            ListPlotsAhead();
            grottosAhead.Clear();
            foreach ((int, int) square in GrottosAbout(cx, cy, Around + GrottosAhead)) grottosAhead.Enqueue(square);
        }
        PlanPlotsAhead();
        for (int made = 0; made < PerTick && waiting.Count > 0; made++)
        {
            (int i, int j) = waiting.Dequeue();
            Make(i, j);
        }
    }

    // The plots the chunks waiting will need, not yet planned, in the order the chunks wait: nearest first.
    void ListPlotsAhead()
    {
        plotsAhead.Clear();
        if (Plan == null) return;
        foreach ((int cx, int cy) in waiting)
        {
            (int px0, int py0, int px1, int py1) = Plots.For(cx, cy);
            for (int py = py0; py <= py1; py++)
                for (int px = px0; px <= px1; px++)
                    if (!Plan.Plots.Has(px, py) && !plotsAhead.Contains((px, py))) plotsAhead.Enqueue((px, py));
        }
    }

    // Plans a few of them a tick. A chunk is made in its turn whatever is planned: one whose plot is not planned yet
    // plans it then. So what is planned ahead changes how long a tick takes, never what a tick does.
    void PlanPlotsAhead()
    {
        int planned = 0;
        while (planned < PlotsPerTick && plotsAhead.Count > 0)
        {
            (int px, int py) = plotsAhead.Dequeue();
            if (Plan!.Plots.Has(px, py)) continue;
            Plan.Plots.At(px, py);
            PlannedAhead++;
            planned++;
        }
        // Never beside others in the same tick: those it asked for wait for a tick with nothing else to plan.
        if (planned == 0 && plotsAhead.Count == 0 && !LookForGrottos() && !LookAtIsles() && s.TickNo % 2 == 0) Foresee();
    }

    // A square of the shore a little way ahead: first the plots that reach over it, one a tick, then whether it has a grotto, a little a tick. It says whether it did anything.
    bool LookForGrottos()
    {
        while (grottosAhead.TryPeek(out (int X, int Y) square))
        {
            if (Plan!.Grottos!.Wants(square.X, square.Y))
            {
                (int px0, int py0, int px1, int py1) = Grottos.PlotsOf(square.X, square.Y);
                for (int py = py0; py <= py1; py++)
                    for (int px = px0; px <= px1; px++)
                        if (!Plan.Plots.Has(px, py))
                        {
                            Plan.Plots.At(px, py);
                            PlannedAhead++;
                            return true;
                        }
                if (Plan.Grottos.Further(square.X, square.Y)) grottosAhead.Dequeue();
                return true;
            }
            grottosAhead.Dequeue();
        }
        return false;
    }

    // An isle somebody is on their way to: what it has a number of (IsleMarks), two tries a tick.
    bool LookAtIsles() => Plan is { } plan && plan.IsleMarks.Further(Engine.Num.FloorToInt(s.Player.Body.X / World.TS), Engine.Num.FloorToInt(s.Player.Body.Y / World.TS), 2);

    /// <summary>Asks for the plots round one to be planned, one every other tick and only when no chunk waits for one: for whoever will look for something there soon. It changes how long a tick takes, never what a tick does.</summary>
    public void ForeseeAround(int px, int py, int rings) => foreseen = Plan == null ? null : (px, py, rings);

    void Foresee()
    {
        if (foreseen is not { } round) return;
        for (int ring = 0; ring <= round.Rings; ring++)
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i += Math.Abs(j) == ring ? 1 : 2 * ring)
                {
                    if (Plan!.Plots.Has(round.Px + i, round.Py + j)) continue;
                    Plan.Plots.At(round.Px + i, round.Py + j);
                    PlannedAhead++;
                    return;
                }
        foreseen = null;
    }

    void Make(int cx, int cy)
    {
        // A chunk put away comes back as it was left, with what lived in it then; its plan's creatures were
        // put in it when it was first made, and are not put there again. One kept but not to be read just now
        // is never made over: it is asked for again in its turn.
        switch (s.Keeping.BringBack(cx, cy))
        {
            case Brought.Back:
                return;
            case Brought.Later:
                waiting.Enqueue((cx, cy));
                return;
        }
        if (Plan == null) return;
        int planned = Plan.Plots.Planned;
        Chunk chunk = ChunkGen.Make(Plan, cx, cy);
        s.World.AddChunk(chunk);
        Made++;
        // The chunk's farthest tile from the centre is one of its corners.
        long far2 = 0;
        foreach (int x in (ReadOnlySpan<int>)[chunk.TileX, chunk.TileX + Chunk.Size - 1])
            foreach (int y in (ReadOnlySpan<int>)[chunk.TileY, chunk.TileY + Chunk.Size - 1])
                far2 = Math.Max(far2, (long)x * x + (long)y * y);
        Farthest = Math.Max(Farthest, Math.Sqrt(far2));
        foreach (Spawn spawn in Life.In(Plan, chunk))
            s.Mobs.Spawn(spawn.Creature, (spawn.X + 0.5) * World.TS, (spawn.Y + 0.5) * World.TS);
        PlannedInTurn += Plan.Plots.Planned - planned;
    }
}
