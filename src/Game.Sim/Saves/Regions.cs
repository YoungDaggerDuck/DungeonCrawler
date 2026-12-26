// The keeper of a world that is saved (IChunkKeeper; engine guide §8.6 and §8.9). The chunks the session puts
// away are kept in memory, as they were, until a save has written them; then they are let go, and read again
// from their region file when the player comes back. A chunk put away as its file already holds it (nothing
// changed, nothing standing in it) is let go at once. Region files that have been read are kept as read, and
// as written, so that a chunk comes back without touching the disk once its region is known.
//
// It also notes which chunks have changed since they were last written: a tile changed through the world's
// one door, a chunk made, put away with things in it, or brought back with things in it. A save writes only
// those (Snapshot), and marks them written when its worker is done (Saved). A change made while a save is
// being written is a later change, and waits for the next.
//
// A region file that cannot be read just now (another program holds it) is never taken for lost: its chunks
// are not made over and it is not written over; they come back once it can be read, and a save waits until
// then. It is tried again every half second of play, never by waiting on the main thread, and if it still
// cannot be read after a few tries the player is told plainly that part of the world cannot be reached. One
// that cannot be read at all has been set aside by Storage, and its chunks are made again from the seed.
//
// A region file is read from the disk only if this session has not written it (what it writes, it keeps as
// written), so one from a save later than the world's at opening did not finish, and is refused: SavedGame
// sets every such file aside before the session begins, and this refuses any it could not look at then
// (decision 0024).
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
    /// <summary>Ticks of play before a region file that could not be read just now is tried again: half a second.</summary>
    public const int RetryAfter = 30;

    /// <summary>Tries in a row after which the player is told plainly that a region file cannot be reached.</summary>
    public const int TriesBeforeUnreachable = 6;

    // When a chunk last changed, and which change was last written. Changed is a count of changes in this
    // session, so a later change always has a larger number. A chunk with no stamp is as its file holds it.
    struct Stamp
    {
        public long Changed, Saved;
    }

    readonly string folder;
    World? world;
    GameSession? session;
    readonly Dictionary<(int X, int Y), KeptChunk> away = [];
    readonly Dictionary<(int X, int Y), Stamp> stamps = [];
    readonly HashSet<(int X, int Y)> handedOut = [];
    readonly Dictionary<(int X, int Y), RegionData?> known = [];
    readonly Dictionary<(int X, int Y), long> retryAt = [];
    readonly Dictionary<(int X, int Y), int> failedTries = [];
    readonly HashSet<(int X, int Y)> heldBySave = [];
    readonly HashSet<string> told = [];
    readonly List<(int X, int Y)> stale = [];
    long changes;
    readonly int opened;

    /// <summary>The number of the last save of this world that finished.</summary>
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

    // Tells the player once in the session; the details every time.
    void TellOnce(string sentence, string detail)
    {
        if (told.Add(sentence)) Problems.Add(sentence);
        Details.Add($"{sentence} ({detail})");
    }

    /// <summary>How many chunks are kept in memory, put away and not yet written.</summary>
    public int InMemory => away.Count;

    /// <summary>How many region files are kept as read.</summary>
    public int RegionsKept => known.Count;

    /// <summary>How many times a region file that was there has been read from the disk.</summary>
    public int Reads { get; private set; }

    /// <summary>How many times the file system has refused to let a region file be read: each try of one held.</summary>
    public int Refused { get; private set; }

    /// <summary>How many chunks are marked as changed since they were last written.</summary>
    public int Unwritten => stamps.Count(s => s.Value.Changed > s.Value.Saved);

    /// <summary>
    /// The keeper of a world whose region files are in a folder, last saved as latestSave. Region files read
    /// from the disk are trusted if they are of that save or before: any later did not finish.
    /// </summary>
    public Regions(string folder, int latestSave)
    {
        this.folder = folder;
        LatestSave = opened = latestSave;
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
        world.TileChanged += change => Change(ChunkOfTile(change.X, change.Y));
        world.ChunkAdded += chunk =>
        {
            // A chunk handed out here has had its change noted already; any other has just been made.
            if (!handedOut.Remove((chunk.Cx, chunk.Cy))) Change((chunk.Cx, chunk.Cy));
        };
    }

    World World => world ?? throw new InvalidOperationException("The keeper has no session yet.");

    /// <summary>The path of a region's file.</summary>
    public string PathOf(int rx, int ry) => Path.Combine(folder, RegionFile.NameOf(rx, ry));

    void Change((int X, int Y) place)
    {
        stamps.TryGetValue(place, out Stamp stamp);
        stamp.Changed = ++changes;
        stamps[place] = stamp;
    }

    /// <summary>True if a chunk has changed since it was last written.</summary>
    public bool IsChanged(int cx, int cy) => stamps.TryGetValue((cx, cy), out Stamp stamp) && stamp.Changed > stamp.Saved;

    /// <summary>
    /// The chunks whose creatures and drops world.json holds, as a save is opened: what their records hold
    /// besides is left out as they come back, so that nothing is in the world twice. Emptied by Opened.
    /// </summary>
    internal void HeldBySave(IEnumerable<(int X, int Y)> chunks) => heldBySave.UnionWith(chunks);

    /// <summary>The save is open: what world.json held is in the world, and records are read for all they hold.</summary>
    internal void Opened() => heldBySave.Clear();

    public void PutAway(KeptChunk kept)
    {
        var place = (kept.Chunk.Cx, kept.Chunk.Cy);
        bool things = kept.Mobs.Count > 0 || kept.Drops.Count > 0;
        // With things in it, its file must now say what stands there. Without, and unchanged since it was
        // written, its file holds it as it is: it is let go now, and read again if the player comes back.
        if (things) Change(place);
        else if (!IsChanged(place.Item1, place.Item2)) return;
        away[place] = kept;
    }

    public KeptChunk? BringBack(int cx, int cy, out bool later)
    {
        later = false;
        var place = (cx, cy);
        if (away.Remove(place, out KeptChunk? kept))
        {
            handedOut.Add(place);
            // What stood in it is in the world again: its file, if a save wrote it meanwhile, must lose it.
            if (kept.Mobs.Count > 0 || kept.Drops.Count > 0) Change(place);
            return kept;
        }

        (int rx, int ry, int slot) = RegionFile.Place(cx, cy);
        RegionData? region = Region(rx, ry, out bool notNow);
        if (notNow)
        {
            later = true;
            return null;
        }
        if (region == null || !region.Records.TryGetValue(slot, out byte[]? record)) return null;
        try
        {
            Chunk chunk = ChunkRecord.Unpack(record, cx, cy, region.Names, out byte[] things);
            List<Mob> mobs = [];
            List<Drop> drops = [];
            if (things.Length > 0 && heldBySave.Contains(place))
                Details.Add($"The chunk at ({cx}, {cy}) was kept with creatures and drops while world.json holds what stands there: they were left out.");
            else if (things.Length > 0)
            {
                var notes = new JsonNotes();
                (mobs, drops) = ThingsJson.ReadThings(things, notes, $"chunk ({cx}, {cy})", NextMob, NextDrop);
                if (notes.Damaged) Tell("Some of what stood in part of the world could not be read, and was let go.", $"chunk ({cx}, {cy}): {string.Join("; ", notes.Wrong)}");
                Refuse(cx, cy, mobs, drops);
            }
            handedOut.Add(place);
            // A record that held what stood in the chunk, or was written with names of an older game, is
            // written again: what stands in it is in the world now.
            if (things.Length > 0 || !region.Names.AsToday) Change(place);
            return new KeptChunk(chunk, mobs, drops);
        }
        catch (InvalidDataException e)
        {
            Tell("Part of the world could not be read, and was made again from the seed.", $"chunk ({cx}, {cy}): {e.Message}");
            return null;
        }
    }

    /// <summary>
    /// True if a chunk is not in the world nor kept in memory, and its region file has not been read and cannot be
    /// read just now: refused before and not read since, or held by another program now. It only looks: the file
    /// is opened as reading opens it and let go at once, nothing is read, kept, set aside or told.
    /// </summary>
    public bool WaitsFor(int cx, int cy)
    {
        if (World.GetChunk(cx, cy) != null || away.ContainsKey((cx, cy))) return false;
        (int rx, int ry, _) = RegionFile.Place(cx, cy);
        if (known.ContainsKey((rx, ry))) return false;
        if (retryAt.ContainsKey((rx, ry))) return true;
        string path = PathOf(rx, ry);
        if (!File.Exists(path)) return false;
        try
        {
            using var look = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            return false;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return true;
        }
    }

    // A creature or drop read back is never given a number one in the world already has, and the numbers
    // given out next are past every number read.
    void Refuse(int cx, int cy, List<Mob> mobs, List<Drop> drops)
    {
        if (session == null) return;
        var mobIds = new HashSet<int>(session.Mobs.All.Select(m => m.Id));
        int left = mobs.RemoveAll(m => !mobIds.Add(m.Id));
        var dropIds = new HashSet<int>(session.Drops.All.Select(d => d.Id));
        left += drops.RemoveAll(d => !dropIds.Add(d.Id));
        if (left > 0) Details.Add($"The chunk at ({cx}, {cy}) was kept with {left} creatures or drops whose numbers are taken in the world: they were left out.");
        foreach (Mob mob in mobs) session.Mobs.NextId = Math.Max(session.Mobs.NextId, mob.Id + 1);
        foreach (Drop drop in drops) session.Drops.NextId = Math.Max(session.Drops.NextId, drop.Id + 1);
    }

    int NextMob() => session == null ? 0 : session.Mobs.NextId++;

    int NextDrop() => session == null ? 0 : session.Drops.NextId++;

    /// <summary>
    /// A region's file as read, or nothing if there is none or it could not be read at all: then what was in
    /// it is made again from the seed, and the player is told. Read once, and kept. If it cannot be read just
    /// now (another program holds it), or a newer game wrote it, nothing is kept and notNow says so, and
    /// nothing of it is made or written meanwhile. A file that cannot be read just now is tried once, never by
    /// waiting, and not again for RetryAfter ticks of play unless now (a save asks): the wait is counted in
    /// ticks, not by the clock, so that what a tick does never hangs on the time of day.
    /// </summary>
    RegionData? Region(int rx, int ry, out bool notNow, bool now = false)
    {
        notNow = false;
        var place = (rx, ry);
        if (known.TryGetValue(place, out RegionData? data)) return data;
        long tick = session?.TickNo ?? 0;
        if (retryAt.TryGetValue(place, out long at) && (at == long.MaxValue || !now && tick < at))
        {
            notNow = true;
            return null;
        }
        string path = PathOf(rx, ry);
        try
        {
            if (Storage.Exists(path)) Reads++;
            Loaded<RegionData> loaded = Storage.Read(path, bytes => RegionFile.Read(bytes, opened));
            if (loaded.Problem != null)
                Tell(loaded.Read
                    ? "Part of the world could not be read, so the copy saved before it was used."
                    : "Part of the world could not be read, and will be made again from the seed.", loaded.Problem);
            data = loaded.Read ? loaded.Value : null;
            if (data != null) TellUnknown(data.Names);
            known[place] = data;
            retryAt.Remove(place);
            failedTries.Remove(place);
            return data;
        }
        catch (NotSupportedException e)
        {
            // Another game's, earlier or later: never taken for lost, never written over, never tried again. Opening
            // refuses such a world before anything is read (SavedGame); this is a file it could not look at then.
            retryAt[place] = long.MaxValue;
            TellOnce($"Part of the world was saved by {(e is AnotherVersionException { Later: false } ? "an earlier" : "a later")} version of the game, and cannot be played here.",
                $"{RegionFile.NameOf(rx, ry)}: {e.Message}");
            notNow = true;
            return null;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Refused++;
            int tries = failedTries[place] = failedTries.GetValueOrDefault(place) + 1;
            retryAt[place] = tick + RetryAfter;
            string detail = $"{RegionFile.NameOf(rx, ry)}: {e.Message}";
            if (tries == 1) TellOnce("Part of the world cannot be read just now. It will be tried again.", detail);
            if (tries == TriesBeforeUnreachable)
                TellOnce("Part of the world cannot be reached, since its file cannot be read. It stays out of reach until the file can be read.", detail);
            notNow = true;
            return null;
        }
    }

    // Names of tiles or layers that a region file has and this game does not know became nothing: the player
    // is told once, and each name is said once in the details.
    void TellUnknown(RegionNames names)
    {
        foreach (string unknown in names.Unknown)
            if (told.Add(unknown)) TellOnce("Some of what is in this world is not known to this version of the game, and became nothing.", unknown);
    }

    /// <summary>
    /// What a save is to write, copied now on the main thread: every chunk that changed since it was last
    /// written, in the world (without what stands in it, which world.json holds) or put away (with it), by
    /// region with what each region's file held before. Nothing, and why in notNow, if a region that must be
    /// written cannot be read just now: a file is never written over unread.
    /// </summary>
    internal SaveJob? Snapshot(int save, Func<byte[]> worldJson, out string? notNow)
    {
        notNow = null;
        stale.Clear();
        foreach (var (place, stamp) in stamps)
            if (stamp.Changed > stamp.Saved) stale.Add(place);
        stale.Sort((a, b) => a.Y != b.Y ? a.Y.CompareTo(b.Y) : a.X.CompareTo(b.X));

        var regions = new Dictionary<(int, int), SaveJob.Region>();
        var order = new List<SaveJob.Region>();
        foreach (var place in stale)
        {
            (int rx, int ry, _) = RegionFile.Place(place.X, place.Y);
            if (regions.ContainsKey((rx, ry))) continue;
            RegionData? before = Region(rx, ry, out bool unreadable, now: true);
            if (unreadable)
            {
                notNow = $"{RegionFile.NameOf(rx, ry)} could not be read just now, and is not written over unread";
                return null;
            }
            // A file a save of this session wrote and that save did not finish is not kept as the copy before.
            var region = new SaveJob.Region(rx, ry, before, before != null && before.Save > LatestSave);
            regions[(rx, ry)] = region;
            order.Add(region);
        }

        var job = new SaveJob(save, worldJson());
        job.Regions.AddRange(order);
        foreach (var place in stale)
        {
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
            var tiles = new ushort[Chunk.Layers][];
            var states = new byte[Chunk.Layers][];
            for (int layer = 0; layer < Chunk.Layers; layer++)
            {
                tiles[layer] = (ushort[])chunk.Tiles((TileLayer)layer).Clone();
                states[layer] = (byte[])chunk.States((TileLayer)layer).Clone();
            }
            regions[(rx, ry)].Chunks.Add(new SaveJob.ChunkCopy(place.X, place.Y, chunk.MadeBy, tiles, states, chunk.Timers.ToArray(), things, stamps[place].Changed));
        }
        return job;
    }

    /// <summary>
    /// Marks what a save wrote as written, once it is done: its chunks' changes, its region files as they now
    /// are, and its number as the latest. What was put away and is now written is let go of; it is read from
    /// its region file if the player comes back. A chunk as its file holds it needs no stamp any more.
    /// </summary>
    internal void Saved(SaveResult result)
    {
        foreach (RegionData region in result.Written) known[(region.Rx, region.Ry)] = region;
        if (!result.Done) return;
        LatestSave = result.Save;
        foreach (var (cx, cy, written) in result.Chunks)
        {
            if (!stamps.TryGetValue((cx, cy), out Stamp stamp)) continue;
            stamp.Saved = Math.Max(stamp.Saved, written);
            if (stamp.Changed > stamp.Saved)
            {
                stamps[(cx, cy)] = stamp;
                continue;
            }
            stamps.Remove((cx, cy));
            away.Remove((cx, cy));
        }
    }

    /// <summary>
    /// A number for everything kept: what is in memory, and every chunk written that is neither in the world
    /// nor in memory, read back from its region file. The same as KeptAside's for the same chunks and things.
    /// It is for tests: it reads region files it has not read, but keeps nothing, sets nothing aside and tells
    /// nobody anything.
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
            RegionData region = known.TryGetValue((rx, ry), out RegionData? read) && read != null
                ? read
                : RegionFile.Read(Storage.ReadAll(file), opened);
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
