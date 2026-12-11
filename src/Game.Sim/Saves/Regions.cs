// The keeper of a world that is saved (IChunkKeeper; engine guide §8.6 and §8.9). The chunks the session puts
// away are kept in memory, as they were, until a save has written them; then they are let go, and read again
// from their region file when the player comes back. Region files that have been read are kept as read, and
// as written, so that a chunk comes back without touching the disk once its region is known.
//
// It also notes which chunks have changed since they were last written: a tile changed through the world's
// one door, a chunk made, put away or brought back with things in it. A save writes only those (Snapshot),
// and marks them written when its worker is done (Saved). A change made while a save is being written is a
// later change, and waits for the next.
//
// Everything here runs on the main thread. What a save's worker is given (SaveJob) are copies, and region
// files as read, which never change.

using Engine;
using Engine.Platform;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Saves;

public sealed class Regions : IChunkKeeper
{
    // When a chunk last changed, and which change was last written. Changed is a count of changes in this
    // session, so a later change always has a larger number.
    struct Stamp
    {
        public long Changed, Saved;
    }

    readonly string folder;
    World? world;
    readonly Dictionary<(int X, int Y), KeptChunk> away = [];
    readonly Dictionary<(int X, int Y), Stamp> stamps = [];
    readonly HashSet<(int X, int Y)> handedOut = [];
    readonly Dictionary<(int X, int Y), RegionData?> read = [];
    long changes;
    GameSession? session;

    /// <summary>The number of the last save of this world that finished. Region files from a later one did not finish, and are not trusted.</summary>
    public int LatestSave { get; internal set; }

    /// <summary>What went wrong, as short sentences for the player. The client shows them, and empties it.</summary>
    public List<string> Problems { get; } = [];

    /// <summary>The same in full, with the file system's and the reader's own words: for the console, not the screen.</summary>
    public List<string> Details { get; } = [];

    /// <summary>Notes something for the player, and its details apart.</summary>
    public void Tell(string sentence, string? detail = null)
    {
        Problems.Add(sentence);
        if (detail != null) Details.Add($"{sentence} ({detail})");
    }

    /// <summary>How many chunks are kept in memory, put away and not yet written.</summary>
    public int InMemory => away.Count;

    /// <summary>How many region files are kept as read.</summary>
    public int RegionsKept => read.Count;

    /// <summary>How many times a region file that was there has been read from the disk.</summary>
    public int Reads { get; private set; }

    /// <summary>The keeper of a world whose region files are in a folder, last saved as latestSave.</summary>
    public Regions(string folder, int latestSave)
    {
        this.folder = folder;
        LatestSave = latestSave;
    }

    /// <summary>
    /// The session these chunks belong to, which makes this as it is made: from now on its world's changes are
    /// followed, and it gives numbers to things a save left without one.
    /// </summary>
    public void Attach(GameSession session)
    {
        if (this.session != null) throw new InvalidOperationException("A keeper keeps the chunks of one session.");
        this.session = session;
        world = session.World;
        world.TileChanged += change => Changed(ChunkOfTile(change.X, change.Y));
        world.ChunkAdded += chunk =>
        {
            // A chunk handed out here has had its change noted already; any other has just been made.
            if (!handedOut.Remove((chunk.Cx, chunk.Cy))) Changed((chunk.Cx, chunk.Cy));
        };
    }

    World World => world ?? throw new InvalidOperationException("The keeper has no session yet.");

    /// <summary>The path of a region's file.</summary>
    public string PathOf(int rx, int ry) => Path.Combine(folder, RegionFile.NameOf(rx, ry));

    void Changed((int X, int Y) place)
    {
        stamps.TryGetValue(place, out Stamp stamp);
        stamp.Changed = ++changes;
        stamps[place] = stamp;
    }

    /// <summary>True if a chunk has changed since it was last written.</summary>
    public bool IsChanged(int cx, int cy) => stamps.TryGetValue((cx, cy), out Stamp stamp) && stamp.Changed > stamp.Saved;

    public void PutAway(KeptChunk kept)
    {
        var place = (kept.Chunk.Cx, kept.Chunk.Cy);
        away[place] = kept;
        // Its file must now say what stands in it.
        Changed(place);
    }

    public KeptChunk? BringBack(int cx, int cy)
    {
        var place = (cx, cy);
        if (away.Remove(place, out KeptChunk? kept))
        {
            handedOut.Add(place);
            Changed(place);
            return kept;
        }

        (int rx, int ry, int slot) = RegionFile.Place(cx, cy);
        if (Region(rx, ry) is not { } region || !region.Records.TryGetValue(slot, out byte[]? record)) return null;
        try
        {
            Chunk chunk = ChunkRecord.Unpack(record, cx, cy, region.Names, out byte[] things);
            var notes = new JsonNotes();
            (List<Mob> mobs, List<Drop> drops) = ThingsJson.ReadThings(things, notes, $"chunk ({cx}, {cy})", NextMob, NextDrop);
            if (notes.Damaged) Tell("Some of what stood in part of the world could not be read, and was let go.", $"chunk ({cx}, {cy}): {string.Join("; ", notes.Wrong)}");
            handedOut.Add(place);
            // A record that held what stood in the chunk, or was written with names of an older game, is
            // written again: what stands in it is in the world now.
            if (things.Length > 0 || !region.Names.AsToday) Changed(place);
            return new KeptChunk(chunk, mobs, drops);
        }
        catch (InvalidDataException e)
        {
            Tell("Part of the world could not be read, and was made again from the seed.", $"chunk ({cx}, {cy}): {e.Message}");
            return null;
        }
    }

    int NextMob() => session == null ? 0 : session.Mobs.NextId++;

    int NextDrop() => session == null ? 0 : session.Drops.NextId++;

    /// <summary>
    /// A region's file as read, or nothing if there is none or it could not be read: then what was in it is
    /// made again from the seed, and the player is told. Read once, and kept.
    /// </summary>
    RegionData? Region(int rx, int ry)
    {
        if (read.TryGetValue((rx, ry), out RegionData? known)) return known;
        string path = PathOf(rx, ry);
        RegionData? data = null;
        try
        {
            if (Storage.Exists(path)) Reads++;
            Loaded<RegionData> loaded = Storage.Read(path, bytes => RegionFile.Read(bytes, LatestSave));
            if (loaded.Problem != null)
                Tell(loaded.Read
                    ? "Part of the world could not be read, so the copy saved before it was used."
                    : "Part of the world could not be read, and will be made again from the seed.", loaded.Problem);
            if (loaded.Read) data = loaded.Value;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Tell("Part of the world could not be read, and will be made again from the seed.", $"{RegionFile.NameOf(rx, ry)}: {e.Message}");
        }
        read[(rx, ry)] = data;
        return data;
    }

    /// <summary>
    /// What a save is to write, copied now on the main thread: every chunk that changed since it was last
    /// written, in the world (without what stands in it, which world.json holds) or put away (with it), by
    /// region with what each region's file held before.
    /// </summary>
    internal SaveJob Snapshot(int save, byte[] worldJson)
    {
        var job = new SaveJob(save, worldJson);
        var regions = new Dictionary<(int, int), SaveJob.Region>();
        foreach (var (place, stamp) in stamps.OrderBy(p => p.Key.Y).ThenBy(p => p.Key.X))
        {
            if (stamp.Changed <= stamp.Saved) continue;
            byte[] things;
            Chunk? chunk = World.GetChunk(place.X, place.Y);
            if (chunk != null) things = [];
            else if (away.TryGetValue(place, out KeptChunk? kept))
            {
                chunk = kept.Chunk;
                things = ThingsJson.Things(kept.Mobs, kept.Drops);
            }
            else continue; // brought back and gone again before it was written: whatever has it now is noted itself

            (int rx, int ry, _) = RegionFile.Place(place.X, place.Y);
            if (!regions.TryGetValue((rx, ry), out SaveJob.Region? region))
            {
                regions[(rx, ry)] = region = new SaveJob.Region(rx, ry, Region(rx, ry));
                job.Regions.Add(region);
            }
            var tiles = new ushort[Chunk.Layers][];
            var states = new byte[Chunk.Layers][];
            for (int layer = 0; layer < Chunk.Layers; layer++)
            {
                tiles[layer] = (ushort[])chunk.Tiles((TileLayer)layer).Clone();
                states[layer] = (byte[])chunk.States((TileLayer)layer).Clone();
            }
            region.Chunks.Add(new SaveJob.ChunkCopy(place.X, place.Y, chunk.MadeBy, tiles, states, things, stamp.Changed));
        }
        return job;
    }

    /// <summary>
    /// Marks what a save wrote as written, once it is done: its chunks' changes, its region files as they now
    /// are, and its number as the latest. What was put away and is now written is let go of; it is read from
    /// its region file if the player comes back.
    /// </summary>
    internal void Saved(SaveResult result)
    {
        foreach (RegionData region in result.Written) read[(region.Rx, region.Ry)] = region;
        if (!result.Done) return;
        LatestSave = result.Save;
        foreach (var (cx, cy, written) in result.Chunks)
        {
            if (!stamps.TryGetValue((cx, cy), out Stamp stamp)) continue;
            stamp.Saved = Math.Max(stamp.Saved, written);
            stamps[(cx, cy)] = stamp;
            if (stamp.Changed <= stamp.Saved) away.Remove((cx, cy));
        }
    }

    /// <summary>
    /// A number for everything kept: what is in memory, and every chunk written that is neither in the world
    /// nor in memory, read back from its region file. The same as KeptAside's for the same chunks and things.
    /// It reads every region file of the world: it is for tests.
    /// </summary>
    public ulong Hash()
    {
        ulong total = 0;
        foreach (KeptChunk kept in away.Values) total += Hashing.Kept(kept);
        if (!Directory.Exists(folder)) return total;
        foreach (string file in Directory.EnumerateFiles(folder, "r.*.bin").Order(StringComparer.Ordinal))
        {
            string[] parts = Path.GetFileName(file).Split('.');
            if (parts.Length != 4 || !int.TryParse(parts[1], out int rx) || !int.TryParse(parts[2], out int ry)) continue;
            if (Region(rx, ry) is not { } region) continue;
            foreach (var (slot, record) in region.Records)
            {
                (int cx, int cy) = RegionFile.ChunkAt(rx, ry, slot);
                if (World.GetChunk(cx, cy) != null || away.ContainsKey((cx, cy))) continue;
                Chunk chunk = ChunkRecord.Unpack(record, cx, cy, region.Names, out byte[] things);
                (List<Mob> mobs, List<Drop> drops) = ThingsJson.ReadThings(things, new JsonNotes(), "", () => 0, () => 0);
                total += Hashing.Kept(new KeptChunk(chunk, mobs, drops));
            }
        }
        return total;
    }

    // The chunk a tile lies in, counted in chunks.
    static (int X, int Y) ChunkOfTile(int tx, int ty) => (Num.FloorDiv(tx, Chunk.Size), Num.FloorDiv(ty, Chunk.Size));
}
