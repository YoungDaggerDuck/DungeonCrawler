// Saving a world as it is played (engine guide §8.9: every 45 s of play, on pausing, on leaving for the menu
// and on closing; §13: walking far saves without a hitch). The main thread copies only what changed since the
// last save (Regions.Snapshot) and world.json's bytes, which takes a moment; a worker then writes the region
// files and world.json last, each whole beside its old self (Storage.Write). One save is written at a time.
// When the worker is done, its result is put into effect on the main thread (Regions.Saved).
//
// A save that fails (a full disk, a folder taken away) leaves what it did not write marked as changed, so the
// next save writes it; the files on the disk are still a whole earlier save (decision 0024). A region file such
// a save wrote is written over in place by the next, so that its .bak stays the copy that belongs with
// world.json. A save that would have to write over a region file that cannot be read just now waits, and is
// tried again.
//
// It holds the world's lock (SavedGame: worlds/<name>/.lock) while the world is open, so that no other copy of
// the game opens it meanwhile. Dispose lets go of it; after that nothing more is saved.

using System.Diagnostics;
using Engine.Platform;
using Game.Sim;

namespace Game.Saves;

public sealed class Saving : IDisposable
{
    /// <summary>Seconds of play between saves.</summary>
    public const double Every = 45;

    readonly GameSession session;
    readonly int begunWith;

    // The stirs of fresh luck of the world's openings, this one's last, written into every world.json (decision 0064).
    readonly IReadOnlyList<Stir> stirs;

    /// <summary>The stirs of fresh luck this world's saves keep, the newest last.</summary>
    public IReadOnlyList<Stir> Stirs => stirs;
    readonly string begun;
    FileStream? hold;
    int save;
    Task<SaveResult>? running;
    double played;
    bool waiting, closed, charted;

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

    /// <summary>
    /// For tests alone: while this is given and not set, a save begun on the worker waits before it writes, so
    /// that a test finds a save being written whenever it needs one, whatever the machine's speed. Nothing in the
    /// game gives it; a test sets it before it lets the world go.
    /// </summary>
    public ManualResetEventSlim? HoldWrites { get; set; }

    /// <summary>Seconds of play since the last save began.</summary>
    public double SinceSave => played;

    /// <summary>True once the world has been let go of (Dispose): nothing more is saved.</summary>
    public bool Closed => closed;

    /// <summary>
    /// The saving of a session whose world's folder is given, last saved as latestSave, holding the world's
    /// lock (none for a test that keeps no lock).
    /// </summary>
    public Saving(GameSession session, Regions regions, string folder, int latestSave, int begunWith, string begun, FileStream? hold = null,
        IReadOnlyList<Stir>? stirs = null)
    {
        this.stirs = stirs ?? [];
        this.session = session;
        Regions = regions;
        Folder = folder;
        save = latestSave;
        this.begunWith = begunWith;
        this.begun = begun;
        this.hold = hold;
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
        if (played >= Every)
        {
            if (Begin()) played = 0;
            // One that must wait for a region file is asked for again half a second of play later, not every frame.
            else if (waiting) played = Every - Regions.RetryAfter * GameSession.Tick;
        }
        return finished;
    }

    /// <summary>
    /// Begins a save now: what changed is copied here, and a worker writes it. False, and nothing begun, if a
    /// save is still being written, if one must wait for a region file that cannot be read just now, or if the
    /// world has been let go of. For pausing.
    /// </summary>
    public bool Begin()
    {
        if (closed || Busy) return false;
        Poll();
        if (Copy(out _) is not { } job) return false;
        string folder = Folder;
        ManualResetEventSlim? hold = HoldWrites;
        running = Task.Run(() =>
        {
            hold?.Wait();
            return Write(job, folder);
        });
        return true;
    }

    /// <summary>The save that has finished since the last call, put into effect; nothing if none has.</summary>
    public SaveResult? Poll()
    {
        if (running is not { IsCompleted: true } done) return null;
        running = null;
        // Write gives back what it wrote whatever happens; a task that failed all the same is said, and the game
        // goes on with what it has, which the next save tries again.
        SaveResult result = done.IsCompletedSuccessfully
            ? done.Result
            : new SaveResult { Save = save, Done = false, Problem = done.Exception?.GetBaseException().Message ?? "it stopped" };
        return Finish(result);
    }

    /// <summary>
    /// Saves now and waits until it is written: for closing, and for leaving for the menu. A save already being
    /// written is finished first. Nothing is written, and the result says why, if a region file that must be
    /// written cannot be read, or the world has been let go of.
    /// </summary>
    public SaveResult SaveNow()
    {
        if (running != null)
        {
            ((IAsyncResult)running).AsyncWaitHandle.WaitOne();
            Poll();
        }
        if (closed) return new SaveResult { Save = save, Done = false, Problem = "the world has been closed" };
        SaveResult result = Copy(out string? why) is { } job ? Write(job, Folder) : new SaveResult { Save = save, Done = false, Problem = why };
        played = 0;
        return Finish(result);
    }

    /// <summary>
    /// Lets go of the world: a save being written is finished and put into effect, and the world's lock is let
    /// go of. Nothing more is saved. Closing the window saves first (SaveNow), then lets go.
    /// </summary>
    public void Dispose()
    {
        if (running != null)
        {
            ((IAsyncResult)running).AsyncWaitHandle.WaitOne();
            Poll();
        }
        closed = true;
        hold?.Dispose();
        hold = null;
    }

    // On the main thread: what the next save writes, copied. Nothing if it must wait for a region file that
    // cannot be read just now; the player is told once until a save is written again.
    SaveJob? Copy(out string? notNow)
    {
        var watch = Stopwatch.StartNew();
        SaveJob? job = Regions.Snapshot(save + 1, () => WorldJson.Write(session, save + 1, begunWith, begun, stirs), out notNow);
        CopySeconds = watch.Elapsed.TotalSeconds;
        if (job == null)
        {
            if (!waiting) Regions.Tell("The world could not be saved just now, since part of it cannot be read. It will be tried again.", notNow);
            waiting = true;
            return null;
        }
        waiting = false;
        save++;
        charted = session.Chart.Unsaved;
        if (charted) job.Chart = session.Chart.Share();
        return job;
    }

    SaveResult Finish(SaveResult result)
    {
        Regions.Saved(result);
        if (!result.Done && charted) session.Chart.NotSaved();
        Last = result;
        Finished++;
        if (result.Done) Done++;
        else if (!waiting) Regions.Tell("The world could not be saved. It will be tried again.", result.Problem);
        foreach (string lost in result.Lost) Regions.Tell("Part of the world could not be read, and will be made again from the seed.", lost);
        return result;
    }

    /// <summary>
    /// Writes a save into a world's folder: each region file whole, with the records it held before and the
    /// chunks copied, and then world.json. On a worker, or on the main thread when closing. Nothing it reads is
    /// changed meanwhile. Whatever stops it, it gives back the region files it wrote, so that the next save
    /// knows them for what they are (files of a save that did not finish), and why it stopped. Nothing outside
    /// this class calls it: it is public only so that a test can hand it a job of its own, since the tests
    /// cannot see what is internal (no project shows them its internals).
    /// </summary>
    public static SaveResult Write(SaveJob job, string folder)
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
                    records[slot] = ChunkRecord.Pack(copy.MadeBy, copy.Tiles, copy.States, copy.Timers, copy.Things);
                    chunks.Add((copy.Cx, copy.Cy, copy.Stamp));
                }
                // Over a file of a save that did not finish, in place: the copy kept before is the one that
                // belongs with world.json, and must stay so until a save finishes.
                string path = Path.Combine(regionsFolder, RegionFile.NameOf(region.Rx, region.Ry));
                byte[] bytes = RegionFile.Write(region.Rx, region.Ry, job.Save, records);
                if (region.Unfinished) Storage.WriteOver(path, bytes);
                else Storage.Write(path, bytes);
                written.Add(new RegionData(region.Rx, region.Ry, job.Save, RegionNames.Today, records));
            }
            // The player's map decides nothing, so it need not belong to one save (decision 0155).
            if (job.Chart is { } chart) Storage.Write(Path.Combine(folder, ChartFile.Name), ChartFile.Pack(chart));
            // world.json last: until it is written, the save before this one is the whole save on the disk.
            Storage.Write(Path.Combine(folder, SavedGame.WorldFile), job.World);
            return new SaveResult { Save = job.Save, Done = true, Written = written, Chunks = chunks, Lost = lost, Seconds = watch.Elapsed.TotalSeconds };
        }
        catch (Exception e)
        {
            // The file system refusing is said in its own words; anything else is a fault of the game's own.
            string problem = e is IOException or UnauthorizedAccessException ? e.Message : $"{e.GetType().Name}: {e.Message}";
            return new SaveResult { Save = job.Save, Done = false, Problem = problem, Written = written, Lost = lost, Seconds = watch.Elapsed.TotalSeconds };
        }
    }
}
