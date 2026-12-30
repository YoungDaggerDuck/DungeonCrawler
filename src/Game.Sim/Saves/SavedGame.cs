// Worlds kept in the data folder (engine guide §8.9): beginning one, opening one, and going on with the last.
// Each world has a folder of its own under worlds/: world.json for its small state (WorldJson.cs), region
// files under regions/ for its chunks (RegionFile.cs), and .lock, held while the world is open so that no
// other copy of the game opens it meanwhile (WorldInUseException). A new world is saved at once.
//
// A world opens only in the version of the game that began it (decision 0050): one whose world.json is of
// another format, or was begun with another version of generation, or one with a region file of another
// format (decision 0065), is another version's. It is not opened at all, and nothing of it is read, written, set aside or
// begun over: WorldUnavailableException says, in a sentence, that an earlier or a later version made it.
//
// Before anything of a world is read, its region files are looked over (Sweep): one of another format makes
// the world another game's, as above; one from a save later than world.json's did not finish, and is set
// aside, the copy before it put back in its place. So the region files a session finds are of its
// world.json's save or before, and its own saves are numbered on from there (decision 0024).
//
// If a world cannot be read, the copy kept before it is opened instead; if that cannot be read either, what
// could not be read is set aside (Storage), a new world is begun in a folder of its own, and the player is
// told why. Nothing that could not be read is ever written over. A world that cannot be opened now, though
// nothing says it is lost (another copy of the game holds it, its folder cannot be written, the file system
// will not let a file of it be read even after a few tries), is not opened at all: WorldUnavailableException.
//
// An opening, or a new world, may be given a stir of fresh luck (decision 0064): it is mixed into the session's
// random state alone, kept in world.json's stirs from the next save, added to luck.txt before the first tick, and said
// on the console. With none, a world opens exactly as it was saved, as every test's does unless it asks.

using Engine;
using Engine.Platform;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Game.Saves;

public static class SavedGame
{
    /// <summary>The folder of worlds, a world's small state file, the folder of its region files, and its lock.</summary>
    public const string WorldsFolder = "worlds", WorldFile = "world.json", RegionsFolder = "regions", LockFile = ".lock";

    /// <summary>
    /// The log of a world's stirs of fresh luck, a line each, added to before the first tick of every stirred opening
    /// (decision 0064). No save reads it; it is for playing a session again.
    /// </summary>
    public const string LuckFile = "luck.txt";

    /// <summary>
    /// How many times, a tenth of a second apart, opening tries what the file system will not let it do: the
    /// lock another window may be letting go of as it closes, or a file a scanner holds for a moment.
    /// </summary>
    public const int Tries = 5;

    /// <summary>A world's folder.</summary>
    public static string FolderOf(Storage storage, string name) => storage.PathOf(WorldsFolder, name);

    /// <summary>True if a world of this name has been saved, or the copy kept before its last save is there.</summary>
    public static bool Exists(Storage storage, string name) => Storage.Exists(Path.Combine(FolderOf(storage, name), WorldFile));

    /// <summary>A name for a new world's folder that no folder has yet: world-1, world-2, …</summary>
    public static string FreeName(Storage storage)
    {
        for (int n = 1; ; n++)
        {
            string name = $"world-{n}";
            if (!Taken(storage, name)) return name;
        }
    }

    /// <summary>
    /// The world saved most lately: the one under worlds/ whose world.json, or the copy kept before it, was
    /// written last. Nothing if there is none. For going on when the settings do not say which world was last.
    /// WorldUnavailableException if the folder of worlds cannot be looked at, even after a few tries.
    /// </summary>
    public static string? MostRecent(Storage storage)
    {
        string worlds = storage.PathOf(WorldsFolder);
        if (!Directory.Exists(worlds)) return null;
        return Trying(() => Latest(worlds), e => new WorldUnavailableException("",
            "The worlds in the data folder could not be looked at just now.", e.Message));
    }

    // The world under a folder of worlds whose world.json, or the copy before it, was written last.
    static string? Latest(string worlds)
    {
        string? best = null;
        DateTime latest = DateTime.MinValue;
        foreach (string folder in Directory.GetDirectories(worlds).Order(StringComparer.Ordinal))
        {
            string name = Path.GetFileName(folder), file = Path.Combine(folder, WorldFile);
            if (!IsName(name)) continue;
            string? written = File.Exists(file) ? file : File.Exists(file + Storage.Backup) ? file + Storage.Backup : null;
            if (written == null) continue;
            DateTime when = File.GetLastWriteTimeUtc(written);
            if (best == null || when > latest) (best, latest) = (name, when);
        }
        return best;
    }

    /// <summary>
    /// A new world of a seed, begun in a folder of its own and saved at once, with what a new player carries.
    /// The name is the folder's; a free one is found if none is given. WorldInUseException if a world of that
    /// name is open in another copy of the game; WorldUnavailableException if its folder cannot be written. It is
    /// played by the game's tables, or a test's own.
    /// </summary>
    public static OpenedWorld Begin(Storage storage, int seed, string? name = null, string? notice = null, string? detail = null,
        WorldTables? tables = null, uint? stir = null)
    {
        name ??= FreeName(storage);
        string folder = FolderOf(storage, name);
        // A world is never begun into the folder of another, whole or not: its files are never written over.
        if (HoldsAWorld(folder)) throw new WorldUnavailableException(name, $"There is already a world named '{name}'.");
        FileStream hold = Hold(name, folder, beginning: true);
        try
        {
            var regions = new Regions(Path.Combine(folder, RegionsFolder), latestSave: 0);
            GameSession session = NewGame.Start(seed, regions, tables, stir);
            Stir[] stirs = stir is { } s ? [new Stir(0, 0, s)] : [];
            var saving = new Saving(session, regions, folder, latestSave: 0, Plan.GenVersion, Now(), hold, stirs);
            var told = new List<string>();
            var details = new List<string>();
            if (notice != null) told.Add(notice);
            if (detail != null) details.Add($"{notice} ({detail})");
            if (stirs.Length > 0) Record(folder, stirs[0], details);
            SaveResult first = saving.SaveNow();
            if (!first.Done)
            {
                told.Add("The new world could not be saved. It will be tried again as you play.");
                details.Add($"The new world '{name}' could not be saved ({first.Problem}).");
            }
            regions.Problems.Clear();
            regions.Details.Clear();
            return new OpenedWorld(session, saving, name, told, details);
        }
        catch
        {
            hold.Dispose();
            throw;
        }
    }

    /// <summary>
    /// The world kept under a name, as it was last saved; or, if it cannot be read, a new world of the seed
    /// given, begun in a folder of its own, with the player told why. WorldUnavailableException if it cannot
    /// be opened now though nothing says it is lost (WorldInUseException if another copy of the game has it
    /// open), or if another version of the game made it: then nothing of it is changed. It is played by the game's
    /// tables, or a test's own, which must be the tables it was saved with.
    /// </summary>
    public static OpenedWorld Open(Storage storage, string name, int newSeed, WorldTables? tables = null, uint? stir = null)
    {
        if (!Exists(storage, name)) return Begin(storage, newSeed, notice: $"There was no world '{name}' to go on with, so a new world was begun.", tables: tables, stir: stir);
        string folder = FolderOf(storage, name);
        FileStream hold = Hold(name, folder, beginning: false);
        OpenedWorld Instead(string notice, string? detail)
        {
            hold.Dispose();
            return Begin(storage, newSeed, notice: notice, detail: detail, tables: tables, stir: stir);
        }

        try
        {
            return Opening(name, folder, hold, Instead, tables, stir);
        }
        catch
        {
            hold.Dispose();
            throw;
        }
    }

    // A world's lock, held. Tried a few times: a window that has just closed may still be letting go of it.
    static FileStream Hold(string name, string folder, bool beginning)
    {
        string path = Path.Combine(folder, LockFile);
        return Trying(() => Storage.Hold(path) ?? throw new WorldInUseException(name), e => new WorldUnavailableException(name, beginning
            ? "A new world could not be begun, since the data folder cannot be written."
            : $"The world '{name}' could not be opened, since its folder cannot be written.", e.Message));
    }

    // Does something the file system may refuse for a moment, a few times a tenth of a second apart; gives back
    // the last refusal, made into what the caller throws. A world held by another window is tried again too.
    static T Trying<T>(Func<T> act, Func<Exception, Exception> refused)
    {
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                return act();
            }
            catch (WorldInUseException) when (attempt < Tries)
            {
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                if (attempt >= Tries) throw refused(e);
            }
            Thread.Sleep(100);
        }
    }

    // The rest of Open, with the world's lock held: let go of by Instead if a new world is begun instead, or
    // handed to the world's Saving. A file that cannot be read just now is no reason to begin another world.
    static OpenedWorld Opening(string name, string folder, FileStream hold, Func<string, string?, OpenedWorld> Instead, WorldTables? tables, uint? stir)
    {
        string notNow = $"The world '{name}' could not be read just now. Its files were left as they are.";
        Loaded<SavedWorld> loaded;
        try
        {
            loaded = Trying(() => Storage.Read(Path.Combine(folder, WorldFile), bytes => WorldJson.Read(bytes, tables)), e => new WorldUnavailableException(name, notNow, e.Message));
        }
        catch (NotSupportedException e)
        {
            // Another version's world: left exactly as it is, and no copy of it read in its place (Storage passes
            // this through). The lock is let go of by Open.
            throw new WorldUnavailableException(name, AnotherVersion(name, later: e is not AnotherVersionException { Later: false }), e.Message);
        }
        if (!loaded.Read || loaded.Value is not { } saved)
            return Instead($"The world '{name}' could not be read, so a new world was begun. What could not be read was set aside in its folder.", loaded.Problem);

        var notices = new List<string>();
        var details = new List<string>();
        void Tell(string sentence, string? detail)
        {
            if (!notices.Contains(sentence)) notices.Add(sentence);
            if (detail != null) details.Add($"{sentence} ({detail})");
        }
        string regionsFolder = Path.Combine(folder, RegionsFolder);
        switch (Trying(() => Sweep(regionsFolder, saved.Save, details), e => new WorldUnavailableException(name, notNow, e.Message)))
        {
            case Swept.Later:
                throw new WorldUnavailableException(name, AnotherVersion(name, later: true), "a region file is of a later format");
            case Swept.Earlier:
                throw new WorldUnavailableException(name, AnotherVersion(name, later: false), $"a region file is of an earlier format (this version reads {RegionFile.Format})");
            case Swept.Unfinished:
                Tell($"The last save of '{name}' did not finish, so the world is as it was saved before it.", null);
                break;
        }
        if (loaded.FromBackup) Tell($"The last save of '{name}' could not be read, so the save before it was opened.", loaded.Problem);
        if (saved.Notes.Damaged) Tell($"Some of the save of '{name}' could not be read, and was set as it would be new.", string.Join("; ", saved.Notes.Wrong));
        if (saved.Notes.Moved.Count > 0)
            Tell(saved.Player.Loose is { Length: > 0 }
                ? "Something worn is not worn there any more, and with no room among what is carried it was laid on the ground."
                : "Something worn is not worn there any more, so it was put with what is carried.", string.Join("; ", saved.Notes.Moved));

        var world = new World(saved.Seed);
        var regions = new Regions(regionsFolder, saved.Save);
        // Fresh luck, if a stir is given, mixed into the session's chance alone (decision 0064); exact if not.
        var session = new GameSession(world, new Mulberry32(stir is { } fresh ? Luck.Stirred(saved.Random, fresh) : saved.Random),
            saved.Wake.X, saved.Wake.Y, saved.Plan, regions);

        // The chunks that were in the world come back from their region files as they were, without what their
        // records may hold besides: world.json holds what stands in them. One that cannot be read at all is made
        // again from the seed as the player comes near; one that cannot be read just now comes back later.
        regions.HeldBySave(saved.Loaded);
        int lost = 0;
        foreach (var (cx, cy) in saved.Loaded)
            if (session.Keeping.BringBack(cx, cy) == Brought.Never) lost++;
        regions.Opened();
        session.Player.Resume(saved.Player);
        foreach (Mob mob in saved.Mobs) session.Mobs.Resume(mob);
        foreach (Drop drop in saved.Drops) session.Drops.Resume(drop);
        session.Mobs.NextId = saved.NextMob;
        session.Drops.NextId = saved.NextDrop;
        session.Flight.NextId = saved.NextShot;
        session.Waking.Resume(saved.Waking);
        session.Starwell.Resume(saved.Starwell);
        session.Keepers.Resume(saved.Keepers);
        session.Blushgrove.Resume(saved.Grove);
        session.Tavern.Resume(saved.Tavern);
        session.Dare.Resume(saved.Dare);
        session.Company.Resume(saved.Friend);
        session.Giving.Resume(saved.Given);
        session.Angling.Resume(saved.Angling.Line);
        session.Angling.Gain(saved.Angling.Tackle);
        foreach ((FishKind kind, int count, int best) in saved.Angling.Caught) session.Angling.Resume(kind, count, best);
        foreach (SavedErrand e in saved.Errands) session.Errands.Resume(e.Line, e.Step, e.Taken, e.Done, e.Places, e.Shown);
        session.Herbal.Resume(saved.Flowers);
        session.Shore.Resume(saved.Shore);
        session.Rest.Resume(saved.Rest);
        session.Packs.Resume(saved.Packs);
        session.Trinkets.Resume(saved.Trinkets);
        if (saved.Kit is { } kit) session.Kit.Resume(kit);
        session.Sites.Resume(saved.Sites);
        session.Hermit.Resume(saved.Hermit);
        session.Camps.Resume(saved.Camps);
        session.Gulps.Resume(saved.Gulp);
        session.Chimes.Resume(saved.Chimes);
        session.Vigils.Resume(saved.Vigils);
        session.Yesterdays.Resume(saved.Yesterdays);
        session.Drowned.Resume(saved.Drowned);
        session.OldShells.Resume(saved.OldShells);
        session.Watchers.Resume(saved.Watchers.Halls, saved.Watchers.GazeX, saved.Watchers.GazeY);
        session.Riding.Resume(saved.Riding);
        session.Chart.Restore(saved.Chart.Places, saved.Chart.Marks, saved.Chart.Told);
        // Their map: one that cannot be read is begun again, and nothing else is the worse for it.
        Loaded<List<(int, int, ushort[])>> chart = Storage.Read(Path.Combine(folder, ChartFile.Name), ChartFile.Unpack);
        if (chart.Value is { } seen) session.Chart.Restore(seen);
        if (chart.Problem != null) Tell(chart.Value != null ? "The map could not be read, so the one before it was opened." : "The map could not be read, and is begun again.", chart.Problem);
        // What the player held and no slot could take as it was read (decision 0034) is laid at their feet, once
        // the drops kept are back and the number the next one gets is known, so that no two drops share one.
        foreach (ItemStack stack in saved.Player.Loose ?? []) session.Drops.Spawn(stack.Item, stack.Count, saved.Player.X, saved.Player.Y);
        session.Resume(saved.Clock, saved.Tick);
        session.Passing = saved.Passing;
        session.Chests.Resume(saved.Chests); // once the tick is known: which slots can be reached goes by it

        // A save always has the chunks next to the player's. One that does not (an older save, or one whose
        // chunks could not be read) has the world round the player made now, before the first tick; a chunk
        // that cannot be read just now is not made over, but waits.
        (int px, int py) = Keeping.ChunkOf(saved.Player.X, saved.Player.Y);
        bool whole = true;
        for (int j = py - Generation.AtOnce; j <= py + Generation.AtOnce; j++)
            for (int i = px - Generation.AtOnce; i <= px + Generation.AtOnce; i++)
                whole &= world.GetChunk(i, j) != null;
        if (!whole) session.Generation.EnsureAround(saved.Player.X, saved.Player.Y);
        else session.Generation.PlanAround(saved.Player.X, saved.Player.Y);

        foreach (string problem in regions.Problems) Tell(problem, null);
        details.AddRange(regions.Details);
        regions.Problems.Clear();
        regions.Details.Clear();
        if (lost > 0 && notices.Count == 0) Tell("Part of the world could not be read, and will be made again from the seed.", $"{lost} chunks of '{name}' were not in its region files");
        var stirs = new List<Stir>(saved.Stirs);
        if (stir is { } value)
        {
            stirs.Add(new Stir(saved.Save, saved.Tick, value));
            if (stirs.Count > WorldJson.StirsKept) stirs.RemoveRange(0, stirs.Count - WorldJson.StirsKept);
            Record(folder, stirs[^1], details);
        }
        var saving = new Saving(session, regions, folder, saved.Save, saved.BegunWith, saved.Begun, hold, stirs);
        return new OpenedWorld(session, saving, name, notices, details);
    }

    // A stir of fresh luck, kept before the first tick: a line added to the world's luck.txt, and said on the console. A
    // world opens all the same if the line cannot be written, and the console says the stir instead.
    static void Record(string folder, Stir stir, List<string> details)
    {
        try
        {
            Storage.Append(Path.Combine(folder, LuckFile), $"save {stir.Save}, tick {stir.Tick}, stir {stir.Value}, {Now()}");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            details.Add($"The stir could not be added to {LuckFile} ({e.Message}).");
        }
        details.Add(StirSaid(stir));
    }

    /// <summary>What the console is told of an opening's stir of fresh luck.</summary>
    public static string StirSaid(Stir stir) =>
        $"Luck was stirred with {stir.Value} at tick {stir.Tick} (opening save {stir.Save}); --stir {stir.Value} opens it so again.";

    /// <summary>What the player is told of a world that another version of the game made, and that is not opened.</summary>
    public static string AnotherVersion(string name, bool later) => later
        ? $"The world '{name}' was made by a later version of the game, and cannot be opened by this one."
        : $"The world '{name}' was made by an earlier version of the game, and cannot be opened. Begin a new world.";

    // What looking over a world's region files found.
    enum Swept
    {
        Whole,
        Unfinished,
        Earlier,
        Later,
    }

    /// <summary>
    /// Looks over a world's region files before anything of it is read. One of another format makes the world
    /// another game's, a later one's if any is later, else an earlier one's (decision 0065: a record of format 1 has no
    /// timers, and would be misread or lost when its region was written again), and nothing is touched. One from a save
    /// later than world.json's did not finish: it is
    /// set aside, and the copy kept before it is put back in its place if it belongs with world.json; a copy
    /// from such a save is set aside too. Afterwards no region file is of a save later than world.json's, and
    /// the moves are on the disk. A file it cannot look at just now (held) is left to the reading's own check.
    /// </summary>
    static Swept Sweep(string regionsFolder, int save, List<string> details)
    {
        if (!Directory.Exists(regionsFolder)) return Swept.Whole;
        // Windows matches a pattern's three-letter ending loosely, so the names are checked again.
        string[] files = [.. Directory.GetFiles(regionsFolder, "r.*.bin").Where(f => f.EndsWith(".bin", StringComparison.Ordinal)).Order(StringComparer.Ordinal)];
        string[] copies = [.. Directory.GetFiles(regionsFolder, "r.*.bin" + Storage.Backup).Where(f => f.EndsWith(".bin" + Storage.Backup, StringComparison.Ordinal)).Order(StringComparer.Ordinal)];
        bool earlier = false;
        foreach (string file in files.Concat(copies))
        {
            if (RegionFile.Peek(file) is not { } head) continue;
            if (head.Format > RegionFile.Format) return Swept.Later;
            // A format no game wrote (0) is a damaged file, which reading sets aside; it says nothing of the version.
            earlier |= head.Format >= 1 && head.Format < RegionFile.Format;
        }
        if (earlier) return Swept.Earlier;

        var swept = Swept.Whole;
        foreach (string file in files)
        {
            if (RegionFile.Peek(file) is not { } head || head.Save <= save) continue;
            string aside = Storage.SetAside(file);
            details.Add($"{Path.GetFileName(file)} was written by save {head.Save}, which did not finish (world.json is save {save}): it was set aside as {Path.GetFileName(aside)}.");
            string backup = file + Storage.Backup;
            if (RegionFile.Peek(backup) is { } before && before.Save <= save)
            {
                File.Move(backup, file);
                details.Add($"The copy kept before it, of save {before.Save}, was put back in its place.");
            }
            swept = Swept.Unfinished;
        }
        foreach (string backup in copies)
        {
            if (!File.Exists(backup) || RegionFile.Peek(backup) is not { } head || head.Save <= save) continue;
            string aside = Storage.SetAside(backup);
            details.Add($"{Path.GetFileName(backup)} was written by save {head.Save}, which did not finish (world.json is save {save}): it was set aside as {Path.GetFileName(aside)}.");
            swept = Swept.Unfinished;
        }
        if (swept == Swept.Unfinished) FolderSync.Flush(regionsFolder);
        return swept;
    }

    /// <summary>
    /// Goes on with the world last played; if the settings do not say which (or it is gone), with the world
    /// saved most lately; and if there is none, begins a new world of the seed given. WorldUnavailableException
    /// if that world cannot be opened, or begun, now.
    /// </summary>
    public static OpenedWorld Continue(Storage storage, string? lastWorld, int newSeed, WorldTables? tables = null, uint? stir = null)
    {
        string? name = !string.IsNullOrEmpty(lastWorld) && IsName(lastWorld) && Exists(storage, lastWorld) ? lastWorld : MostRecent(storage);
        return name != null ? Open(storage, name, newSeed, tables, stir) : Begin(storage, newSeed, tables: tables, stir: stir);
    }

    /// <summary>
    /// True if a name will do for a new world: letters of the English alphabet, digits and dashes, 64 at most, and
    /// not a name Windows keeps for a device (CON, NUL, COM1…), so that the folder is the same on every system.
    /// </summary>
    public static bool IsNewName(string name) =>
        name.Length is > 0 and <= 64 && name.All(c => c is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9') or '-')
        && !DeviceNames.Contains(name.ToUpperInvariant());

    /// <summary>True if Windows keeps a name for a device (CON, NUL, COM1…), so that no folder may have it.</summary>
    public static bool IsDeviceName(string name) => DeviceNames.Contains(name.ToUpperInvariant());

    // Names Windows keeps for devices, a folder of which cannot be made there.
    static readonly HashSet<string> DeviceNames =
        ["CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
         "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"];

    // True if a folder holds a world, whole or not: its world.json, a copy or a set-aside of it, or a folder of regions.
    static bool HoldsAWorld(string folder) =>
        Directory.Exists(folder) && (Directory.EnumerateFiles(folder, WorldFile + "*").Any() || Directory.Exists(Path.Combine(folder, RegionsFolder)));

    /// <summary>True if something already has a name under the folder of worlds: a world's folder, whole or not, or a file.</summary>
    public static bool Taken(Storage storage, string name) =>
        Directory.Exists(FolderOf(storage, name)) || File.Exists(FolderOf(storage, name));

    /// <summary>True if a name can be a world's folder that is there: no path in it, nothing hidden.</summary>
    public static bool IsName(string name) =>
        name.Length > 0 && name.Length <= 64 && name[0] != '.' && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
        name.IndexOfAny(['/', '\\', ':']) < 0;

    static string Now() => DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", System.Globalization.CultureInfo.InvariantCulture);
}
