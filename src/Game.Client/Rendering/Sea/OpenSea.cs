// A sea with no far shore, as water that moves (decision 0162; the owner's choice of 27 December 2026: the home water a "mix between clear lagoon and rolling surf", and where the world ends "Dark deep (but of course more tile-focused
// than mock-up)"; the look is tools/mockups/coast.py's fourth, the numbers Art/Terrain/SeaLook.cs). A pool or a spring is one whole water (OpenWater); a sea goes on past any window, so it is kept by the chunk as it lies still, and painted
// a window at a time.
//
//   OpenSea.cs          the chunks of it near the player, made a step at a time and let go once they are far; and what has changed
//   OpenSea.Paint.cs    a frame of it: the window, and its waves over the still water
//   OpenSea.Surf.cs     the waves that run up the land and back, and the lines of foam that roll in
//   OpenSea.Strikes.cs  what a wave does where it strikes rock (decision 0167)
//   SeaChunk.cs         a chunk of it as it lies still: its shore, its bed, the water over it
//
// Its shore is the terrain painter's, by the tiles, so that what is water to the eye is water to the feet. Everything that moves in it is by the clock and the place alone: the same sea is seen through any window.
//
// It is the client's alone: nothing here is saved, hashed or decides anything. A frame of it makes nothing new.

using Engine;
using Game.Art.Terrain;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class OpenSea
{
    const int TS = World.TS;

    /// <summary>How far from the player's chunk a chunk of it is made, and past which it is let go, in chunks: all of it is there before any of it can be seen (Rings.Ready).</summary>
    const int Near = (Rings.Ready + SeaChunk.Size - 1) / SeaChunk.Size, Away = Near + 1;

    /// <summary>How much of the making of its chunks a frame takes on, for what is not in sight (SeaChunk.Cost: about a millisecond each, on a slow machine). It stops after the step that brings it there.</summary>
    public const float WorkAFrame = 2.4f;

    readonly World world;
    readonly SeaLook look;
    readonly Dictionary<long, SeaChunk> chunks = [];
    readonly Stack<SeaChunk> spare = new();
    readonly SeaChunk.Work work = new();

    // The one that is being made; where the player was when all near them was last found made; and whether it all is.
    SeaChunk? making;
    (int X, int Y) settledAt;
    bool settled;

    /// <summary>How many of its chunks have been made, whole, since it began; and how many of those all at once, because they were in sight and not made: for tests.</summary>
    public int Made { get; private set; }
    public int MadeInSight { get; private set; }

    public OpenSea(World world, SeaLook look)
    {
        (this.world, this.look, diesOver) = (world, look, 1 / (look.Dies.Whole - look.Dies.Gone));
        MakeTones();
        world.TileChanged += OnTileChanged;
        world.ChunkAdded += OnChunkCame;
    }

    /// <summary>Lets go of its world: it is not to be used after.</summary>
    public void Leave()
    {
        world.TileChanged -= OnTileChanged;
        world.ChunkAdded -= OnChunkCame;
    }

    static long Key(int cx, int cy) => ((long)cx << 32) | (uint)cy;

    /// <summary>The chunk of it at a chunk of the world, if it is made and holds any sea.</summary>
    public SeaChunk? At(int cx, int cy)
    {
        // (The one asked for last is most often the one asked for next.)
        if (last is not { } chunk || chunk.Cx != cx || chunk.Cy != cy)
        {
            if (!chunks.TryGetValue(Key(cx, cy), out chunk)) return null;
            last = chunk;
        }
        return chunk.Ready && !chunk.Dry ? chunk : null;
    }

    SeaChunk? last;

    /// <summary>How far a place lies from its shore, in pixels: above 0 in the sea, below 0 on the land, and far below where nothing of it is known.</summary>
    public float Shore(double x, double y)
    {
        int px = Num.FloorToInt(x), py = Num.FloorToInt(y);
        return At(Num.FloorDiv(px, SeaChunk.Px), Num.FloorDiv(py, SeaChunk.Px)) is { } chunk ? chunk.Shore[(py & (SeaChunk.Px - 1)) * SeaChunk.Px + (px & (SeaChunk.Px - 1))] : -1000;
    }

    /// <summary>How far out in its water a place lies, in pixels: 0 on the land, and on what stands in it or is laid over it.</summary>
    public float Out(double x, double y)
    {
        int px = Num.FloorToInt(x), py = Num.FloorToInt(y);
        if (At(Num.FloorDiv(px, SeaChunk.Px), Num.FloorDiv(py, SeaChunk.Px)) is not { } chunk) return 0;
        int i = (py & (SeaChunk.Px - 1)) * SeaChunk.Px + (px & (SeaChunk.Px - 1));
        return (chunk.Aux[i] & SeaChunk.Covered) != 0 ? 0 : Math.Max(0, chunk.Shore[i]);
    }

    // A tile has changed: what stands in the sea changes the chunks it stands in or right beside, and the waves of those in its lee; its ground changes its shore, for every chunk that reads so far.
    void OnTileChanged(TileChange change)
    {
        if (change.Before == change.After) return;
        // (A thing on a tile matters only as it stops feet or no longer does: a rock that stands in the sea, broken or put there.)
        if (change.Layer == TileLayer.Object && Tiles.Of(change.Before).Blocks == Tiles.Of(change.After).Blocks) return;
        if (change.Layer is not (TileLayer.Ground or TileLayer.Wall or TileLayer.Floor or TileLayer.Object)) return;
        // (Rock keeps the waves from what lies in its lee as far as a chunk reads; a floor laid on the water does not.)
        int reach = change.Layer == TileLayer.Floor ? 2 : SeaChunk.Reads;
        for (int cy = Num.FloorDiv(change.Y - reach, SeaChunk.Size); cy <= Num.FloorDiv(change.Y + reach, SeaChunk.Size); cy++)
            for (int cx = Num.FloorDiv(change.X - reach, SeaChunk.Size); cx <= Num.FloorDiv(change.X + reach, SeaChunk.Size); cx++)
                if (chunks.TryGetValue(Key(cx, cy), out SeaChunk? chunk))
                {
                    int off = Math.Max(Math.Max(cx * SeaChunk.Size - change.X, change.X - cx * SeaChunk.Size - SeaChunk.Size + 1), Math.Max(cy * SeaChunk.Size - change.Y, change.Y - cy * SeaChunk.Size - SeaChunk.Size + 1));
                    chunk.Stale = Math.Max(chunk.Stale, change.Layer == TileLayer.Ground ? SeaChunk.StaleGround : off <= 2 ? SeaChunk.StaleThings : SeaChunk.StaleWaves);
                    settled = false;
                }
    }

    // A chunk of the world has come: what was made beside it without it is made again, and what waited for it may be made.
    void OnChunkCame(Chunk came)
    {
        settled = false;
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if ((dx != 0 || dy != 0) && chunks.TryGetValue(Key(came.Cx + dx, came.Cy + dy), out SeaChunk? chunk) && chunk.Unsure) chunk.Stale = SeaChunk.StaleGround;
    }

    /// <summary>
    /// Keeps it round a tile, the player's: lets go of what is far, and takes a few steps of the making of what is near and not made, the nearest first. Called each frame.
    /// </summary>
    public void Prepare(int tileX, int tileY)
    {
        int px = Num.FloorDiv(tileX, SeaChunk.Size), py = Num.FloorDiv(tileY, SeaChunk.Size);
        if ((px, py) != settledAt)
        {
            (settledAt, settled) = ((px, py), false);
            LetGo(px, py);
        }
        for (float work = 0; work < WorkAFrame && !settled;)
        {
            making ??= Next(px, py);
            if (making == null)
            {
                settled = true;
                break;
            }
            SeaChunk chunk = making;
            Step();
            work += chunk.Cost;
        }
    }

    // A step of the one in the making; once it is whole, or if the world is not there for it, it is no longer the one.
    void Step()
    {
        SeaChunk chunk = making!;
        if (!chunk.Make(world, look, work))
        {
            // Its own chunk of the world is gone, or was never there: it waits for one to come.
            if (!chunk.Ready)
            {
                if (chunk == last) last = null;
                chunks.Remove(Key(chunk.Cx, chunk.Cy));
                spare.Push(chunk);
            }
            else chunk.Stale = SeaChunk.StaleGround;
            making = null;
            return;
        }
        if (chunk.Making) return;
        if (!chunk.Dry) Made++;
        making = null;
    }

    // The nearest chunk that is not made, or is out of date, and that the world is there for: begun, and in the list.
    SeaChunk? Next(int px, int py)
    {
        for (int ring = 0; ring <= Near; ring++)
            for (int cy = py - ring; cy <= py + ring; cy++)
                for (int cx = px - ring; cx <= px + ring; cx += Math.Abs(cy - py) == ring ? 1 : Math.Max(1, 2 * ring))
                    if (Begun(cx, cy) is { } chunk) return chunk;
        return null;
    }

    SeaChunk? Begun(int cx, int cy)
    {
        if (chunks.TryGetValue(Key(cx, cy), out SeaChunk? chunk))
        {
            if (chunk.Stale == SeaChunk.Fresh || world.GetChunk(cx, cy) == null) return null;
            chunk.BeginAgain();
            return chunk;
        }
        if (world.GetChunk(cx, cy) == null) return null;
        chunk = spare.Count > 0 ? spare.Pop() : new SeaChunk();
        chunk.Begin(cx, cy);
        chunks[Key(cx, cy)] = chunk;
        return chunk;
    }

    // Makes a chunk whole at once, if the world is there for it: one that is in sight and not made, or out of date.
    void MakeNow(int cx, int cy)
    {
        if (making != null && (making.Cx != cx || making.Cy != cy))
        {
            // The one in the making is finished first, since they share what they are made in.
            while (making != null) Step();
        }
        making ??= Begun(cx, cy);
        if (making != null) MadeInSight++;
        while (making != null) Step();
    }

    readonly List<long> gone = [];

    void LetGo(int px, int py)
    {
        gone.Clear();
        foreach ((long key, SeaChunk chunk) in chunks)
            if (Math.Abs(chunk.Cx - px) > Away || Math.Abs(chunk.Cy - py) > Away) gone.Add(key);
        foreach (long key in gone)
        {
            SeaChunk chunk = chunks[key];
            if (chunk == making) making = null;
            if (chunk == last) last = null;
            chunks.Remove(key);
            spare.Push(chunk);
        }
    }
}
