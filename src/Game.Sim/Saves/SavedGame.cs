// Worlds kept in the data folder (engine guide §8.9): beginning one, opening one, and going on with the last.
// Each world has a folder of its own under worlds/: world.json for its small state (WorldJson.cs) and region
// files under regions/ for its chunks (RegionFile.cs). A new world is saved at once.
//
// If a world cannot be read, the copy kept before it is opened instead; if that cannot be read either, what
// could not be read is set aside (Storage), a new world is begun in a folder of its own, and the player is
// told why. Nothing that could not be read is ever written over. A world saved by a newer version of the
// game is left as it is.

using Engine;
using Engine.Platform;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Game.Saves;

public static class SavedGame
{
    /// <summary>The folder of worlds, a world's small state file, and the folder of its region files.</summary>
    public const string WorldsFolder = "worlds", WorldFile = "world.json", RegionsFolder = "regions";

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
            if (!Directory.Exists(FolderOf(storage, name)) && !File.Exists(FolderOf(storage, name))) return name;
        }
    }

    /// <summary>
    /// A new world of a seed, begun in a folder of its own and saved at once, with what a new player carries.
    /// The name is the folder's; a free one is found if none is given.
    /// </summary>
    public static OpenedWorld Begin(Storage storage, int seed, string? name = null, string? notice = null, string? detail = null)
    {
        name ??= FreeName(storage);
        string folder = FolderOf(storage, name);
        var regions = new Regions(Path.Combine(folder, RegionsFolder), latestSave: 0);
        GameSession session = NewGame.Start(seed, regions);
        var saving = new Saving(session, regions, folder, latestSave: 0, Plan.GenVersion, Now());
        var told = new List<string>();
        var details = new List<string>();
        if (notice != null) told.Add(notice);
        if (detail != null) details.Add($"{notice} ({detail})");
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

    /// <summary>
    /// The world kept under a name, as it was last saved; or, if it cannot be read, a new world of the seed
    /// given, begun in a folder of its own, with the player told why.
    /// </summary>
    public static OpenedWorld Open(Storage storage, string name, int newSeed)
    {
        string folder = FolderOf(storage, name);
        Loaded<SavedWorld> loaded;
        try
        {
            loaded = Storage.Read(Path.Combine(folder, WorldFile), WorldJson.Read);
        }
        catch (NotSupportedException e)
        {
            return Begin(storage, newSeed, notice: $"The world '{name}' was saved by a newer version of the game. It was left as it is, and a new world was begun.", detail: e.Message);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return Begin(storage, newSeed, notice: $"The world '{name}' could not be opened, so a new world was begun. Its files were left as they are.", detail: e.Message);
        }
        if (!loaded.Found) return Begin(storage, newSeed, notice: $"There was no world '{name}' to go on with, so a new world was begun.");
        if (!loaded.Read || loaded.Value is not { } saved)
            return Begin(storage, newSeed, notice: $"The world '{name}' could not be read, so a new world was begun. What could not be read was set aside in its folder.", detail: loaded.Problem);

        var notices = new List<string>();
        var details = new List<string>();
        void Tell(string sentence, string? detail)
        {
            notices.Add(sentence);
            if (detail != null) details.Add($"{sentence} ({detail})");
        }
        if (loaded.FromBackup) Tell($"The last save of '{name}' could not be read, so the save before it was opened.", loaded.Problem);
        if (saved.Notes.Damaged) Tell($"Some of the save of '{name}' could not be read, and was set as it would be new.", string.Join("; ", saved.Notes.Wrong));

        var world = new World(saved.Seed);
        var regions = new Regions(Path.Combine(folder, RegionsFolder), saved.Save);
        var session = new GameSession(world, new Mulberry32(saved.Random), saved.Wake.X, saved.Wake.Y, saved.Plan, regions);

        // The chunks that were in the world come back from their region files as they were. One that cannot
        // be is made again from the seed as the player comes near.
        int lost = 0;
        foreach (var (cx, cy) in saved.Loaded)
            if (!session.Keeping.BringBack(cx, cy)) lost++;
        session.Player.Resume(saved.Player);
        foreach (Mob mob in saved.Mobs) session.Mobs.Resume(mob);
        foreach (Drop drop in saved.Drops) session.Drops.Resume(drop);
        session.Mobs.NextId = saved.NextMob;
        session.Drops.NextId = saved.NextDrop;
        session.Flight.NextId = saved.NextShot;
        session.Resume(saved.Clock, saved.Tick);

        // A save always has the chunks next to the player's. One that does not (an older save, or one whose
        // chunks could not be read) has the world round the player made now, before the first tick.
        (int px, int py) = Keeping.ChunkOf(saved.Player.X, saved.Player.Y);
        bool whole = true;
        for (int j = py - Generation.AtOnce; j <= py + Generation.AtOnce; j++)
            for (int i = px - Generation.AtOnce; i <= px + Generation.AtOnce; i++)
                whole &= world.GetChunk(i, j) != null;
        if (!whole) session.Generation.EnsureAround(saved.Player.X, saved.Player.Y);

        foreach (string problem in regions.Problems.Distinct())
            if (!notices.Contains(problem)) notices.Add(problem);
        details.AddRange(regions.Details);
        regions.Problems.Clear();
        regions.Details.Clear();
        if (lost > 0 && notices.Count == 0) Tell("Part of the world could not be read, and will be made again from the seed.", $"{lost} chunks of '{name}' were not in its region files");
        var saving = new Saving(session, regions, folder, saved.Save, saved.BegunWith, saved.Begun);
        return new OpenedWorld(session, saving, name, notices, details);
    }

    /// <summary>
    /// Goes on with the world last played, if there is one by that name; otherwise begins a new world of the
    /// seed given.
    /// </summary>
    public static OpenedWorld Continue(Storage storage, string? lastWorld, int newSeed) =>
        !string.IsNullOrEmpty(lastWorld) && IsName(lastWorld) && Exists(storage, lastWorld)
            ? Open(storage, lastWorld, newSeed)
            : Begin(storage, newSeed);

    /// <summary>True if a name can be a world's folder: no path in it, nothing hidden.</summary>
    public static bool IsName(string name) =>
        name.Length > 0 && name.Length <= 64 && name[0] != '.' && name.IndexOfAny(Path.GetInvalidFileNameChars()) < 0 &&
        name.IndexOfAny(['/', '\\', ':']) < 0;

    static string Now() => DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", System.Globalization.CultureInfo.InvariantCulture);
}
