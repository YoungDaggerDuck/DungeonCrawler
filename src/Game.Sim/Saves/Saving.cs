// Saving a world as it is played (engine guide §8.9: every 45 s of play, on pausing, on leaving for the menu
// and on closing; §13: walking far saves without a hitch). The main thread copies only what changed since the
// last save (Regions.Snapshot) and world.json's bytes, which takes a moment; a worker then writes the region
// files and world.json last, each whole beside its old self (Storage.Write). One save is written at a time.
// When the worker is done, its result is put into effect on the main thread (Regions.Saved).
//
// A save that fails (a full disk, a folder taken away) leaves what it did not write marked as changed, so the
// next save writes it; the files on the disk are still a whole earlier save (decision 0024).

using System.Diagnostics;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

public sealed class Saving
{
    /// <summary>Seconds of play between saves.</summary>
    public const double Every = 45;

    readonly GameSession session;
    readonly int begunWith;
    readonly string begun;
    int save;
    Task<SaveResult>? running;
    double played;

    /// <summary>The world's folder: world.json, and the region files under regions/.</summary>
    public string Folder { get; }

    /// <summary>The keeper whose chunks are written.</summary>
    public Regions Regions { get; }

    /// <summary>The last save that finished, put into effect.</summary>
    public SaveResult? Last { get; private set; }

    /// <summary>How many saves have finished, and how many of those wrote everything.</summary>
    public int Finished { get; private set; }
    public int Done { get; private set; }

    /// <summary>Seconds the main thread spent copying what changed for the last save begun: what a save costs a frame.</summary>
    public double CopySeconds { get; private set; }

    /// <summary>True while a save is being written.</summary>
    public bool Busy => running is { IsCompleted: false };

    /// <summary>Seconds of play since the last save began.</summary>
    public double SinceSave => played;

    /// <summary>The saving of a session whose world's folder is given, last saved as latestSave.</summary>
    public Saving(GameSession session, Regions regions, string folder, int latestSave, int begunWith, string begun)
    {
        this.session = session;
        Regions = regions;
        Folder = folder;
        save = latestSave;
        this.begunWith = begunWith;
        this.begun = begun;
    }

    /// <summary>
    /// Counts seconds of play, and begins a save when Every of them have gone by since the last one began. Call
    /// it each frame with the seconds the simulation stepped (none while paused). It gives back a save that
    /// finished since the last call, if one did.
    /// </summary>
    public SaveResult? Played(double seconds)
    {
        SaveResult? finished = Poll();
        played += seconds;
        if (played >= Every && Begin()) played = 0;
        return finished;
    }

    /// <summary>
    /// Begins a save now: what changed is copied here, and a worker writes it. False, and nothing begun, if a
    /// save is still being written. For pausing.
    /// </summary>
    public bool Begin()
    {
        if (Busy) return false;
        Poll();
        SaveJob job = Copy();
        string folder = Folder;
        running = Task.Run(() => Write(job, folder));
        return true;
    }

    /// <summary>The save that has finished since the last call, put into effect; nothing if none has.</summary>
    public SaveResult? Poll()
    {
        if (running is not { IsCompleted: true } done) return null;
        running = null;
        // What the worker did not expect is a fault of the game's own, not of the disk: it is said, and the
        // game goes on with what it has, which the next save tries again.
        SaveResult result = done.IsCompletedSuccessfully
            ? done.Result
            : new SaveResult { Save = save, Done = false, Problem = done.Exception?.GetBaseException().Message ?? "it stopped" };
        return Finish(result);
    }

    /// <summary>
    /// Saves now and waits until it is written: for closing, and for leaving for the menu. A save already being
    /// written is finished first.
    /// </summary>
    public SaveResult SaveNow()
    {
        if (running != null)
        {
            ((IAsyncResult)running).AsyncWaitHandle.WaitOne();
            Poll();
        }
        SaveResult result = Write(Copy(), Folder);
        played = 0;
        return Finish(result);
    }

    // On the main thread: what the next save writes, copied.
    SaveJob Copy()
    {
        var watch = Stopwatch.StartNew();
        save++;
        SaveJob job = Regions.Snapshot(save, WorldJson.Write(session, save, begunWith, begun));
        CopySeconds = watch.Elapsed.TotalSeconds;
        return job;
    }

    SaveResult Finish(SaveResult result)
    {
        Regions.Saved(result);
        Last = result;
        Finished++;
        if (result.Done) Done++;
        else Regions.Tell("The world could not be saved. It will be tried again.", result.Problem);
        foreach (string lost in result.Lost) Regions.Tell("Part of the world could not be read, and will be made again from the seed.", lost);
        return result;
    }

    /// <summary>
    /// Writes a save: each region file whole, with the records it held before and the chunks copied, and then
    /// world.json. On a worker, or on the main thread when closing. Nothing it reads is changed meanwhile.
    /// </summary>
    static SaveResult Write(SaveJob job, string folder)
    {
        var watch = Stopwatch.StartNew();
        var written = new List<RegionData>();
        var chunks = new List<(int, int, long)>();
        var lost = new List<string>();
        try
        {
            string regionsFolder = Path.Combine(folder, SavedGame.RegionsFolder);
            foreach (SaveJob.Region region in job.Regions)
            {
                var records = new Dictionary<int, byte[]>();
                if (region.Before is { } before)
                {
                    foreach (var (slot, record) in before.Records)
                    {
                        if (before.Names.AsToday)
                        {
                            records[slot] = record;
                            continue;
                        }
                        // Written by an older game with other names: written again with today's.
                        (int cx, int cy) = RegionFile.ChunkAt(region.Rx, region.Ry, slot);
                        try
                        {
                            records[slot] = ChunkRecord.Recode(record, before.Names, cx, cy);
                        }
                        catch (InvalidDataException e)
                        {
                            lost.Add($"chunk ({cx}, {cy}): {e.Message}");
                        }
                    }
                }
                foreach (SaveJob.ChunkCopy copy in region.Chunks)
                {
                    (_, _, int slot) = RegionFile.Place(copy.Cx, copy.Cy);
                    records[slot] = ChunkRecord.Pack(copy.MadeBy, copy.Tiles, copy.States, copy.Things);
                    chunks.Add((copy.Cx, copy.Cy, copy.Stamp));
                }
                Storage.Write(Path.Combine(regionsFolder, RegionFile.NameOf(region.Rx, region.Ry)), RegionFile.Write(region.Rx, region.Ry, job.Save, records));
                written.Add(new RegionData(region.Rx, region.Ry, job.Save, RegionNames.Today, records));
            }
            // world.json last: until it is written, the save before this one is the whole save on the disk.
            Storage.Write(Path.Combine(folder, SavedGame.WorldFile), job.World);
            return new SaveResult { Save = job.Save, Done = true, Written = written, Chunks = chunks, Lost = lost, Seconds = watch.Elapsed.TotalSeconds };
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return new SaveResult { Save = job.Save, Done = false, Problem = e.Message, Written = written, Lost = lost, Seconds = watch.Elapsed.TotalSeconds };
        }
    }
}
