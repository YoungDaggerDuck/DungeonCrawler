// Saves that go wrong (engine guide §8.9; decision 0024), each found by review and each kept from coming
// back by a test here: a region file from a save that did not finish is never trusted, whatever number a
// later save takes, even one held as the world opens, and saves that stop before their world file keep the
// copy that belongs with it; a worker that stops still says what it wrote; a world open in one window is not
// opened in another; a region file that cannot be read just now loses nothing, is not written over and is
// never waited for, and one that stays so is said to be out of reach; names not known are said, once; a
// damaged region whose copy is older puts nothing in the world twice, and no number is given twice; a world
// file that does not say its seed or save opens the copy before it; a recovery is said once, not at every
// start; a save begun while its chunks come and go writes their latest; a region file of a later game leaves
// the world alone; and a chunk put away as its file holds it is let go at once.

using System.Text;
using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Client;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SaveRecoveryTests
{
    const int TS = World.TS;

    static string WorldFile(Storage storage, string name) => Path.Combine(SavedGame.FolderOf(storage, name), SavedGame.WorldFile);

    static string RegionPath(Storage storage, string name, int rx, int ry) =>
        Path.Combine(SavedGame.FolderOf(storage, name), SavedGame.RegionsFolder, RegionFile.NameOf(rx, ry));

    // Stands the player in a line towards a place, a step a tick, as walking would bring the world near.
    static void Walk(GameSession s, double toX, double toY, Saving? polled = null)
    {
        double x0 = s.Player.Body.X, y0 = s.Player.Body.Y, far = Math.Sqrt((toX - x0) * (toX - x0) + (toY - y0) * (toY - y0));
        int steps = Math.Max(1, (int)Math.Ceiling(far / 6));
        for (int i = 1; i <= steps; i++)
        {
            s.Player.StandAt(x0 + (toX - x0) * i / steps, y0 + (toY - y0) * i / steps);
            s.Input = default;
            s.Step();
            polled?.Poll();
        }
        for (int i = 0; i < 30; i++)
        {
            s.Step();
            polled?.Poll();
        }
    }

    // The earth in the hall of the start room.
    static (int X, int Y) Earth(World world)
    {
        ushort earth = Tiles.Named("earth-wall")!.Id;
        for (int r = 1; r < 9; r++)
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                    if (Math.Max(Math.Abs(dx), Math.Abs(dy)) == r && world.GetTile(TileLayer.Wall, dx, dy) == earth &&
                        world.IsOpen(dx - 1, dy) && world.IsOpen(dx, dy - 1) && world.IsOpen(dx, dy + 1)) return (dx, dy);
        throw new InvalidOperationException("There is earth in the hall of the start room.");
    }

    static bool NoNumberTwice(GameSession s) =>
        s.Mobs.All.Select(m => m.Id).Distinct().Count() == s.Mobs.All.Count && s.Drops.All.Select(d => d.Id).Distinct().Count() == s.Drops.All.Count;

    [Test]
    public static void ARegionFromASaveThatDidNotFinishIsNeverTrustedWhateverNumberALaterSaveTakes()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);

        // The first session saves (save 1), goes forty chunks east, sets a torch there and leaves a creature;
        // its next save (2) writes the region files there, and the game stops before world.json is moved in.
        OpenedWorld one = SavedGame.Begin(storage, 1, "w");
        GameSession s1 = one.Session;
        Walk(s1, 40 * Chunk.Size * TS + 8, 8);
        (int tx, int ty) = (40 * Chunk.Size + 2, 1);
        s1.World.SetTile(TileLayer.Object, tx, ty, Tiles.Torch);
        Mob left = s1.Mobs.Spawn(Creatures.Mossback, (tx + 2.5) * TS, (ty + 0.5) * TS);
        Check.That(one.Saving.SaveNow().Done && File.Exists(RegionPath(storage, "w", 1, 0)), "The second save wrote the region far to the east.");
        string file = WorldFile(storage, "w");
        File.Copy(file + Storage.Backup, file, overwrite: true);
        File.Delete(file + Storage.Backup);
        one.Dispose();

        // The second session opens save 1, plays, finishes a save of its own (numbered 2 as well), and walks east.
        using OpenedWorld two = SavedGame.Open(storage, "w", 9);
        GameSession s2 = two.Session;
        Check.That(two.Notices.Any(n => n.Contains("did not finish", StringComparison.Ordinal)), $"The player is told the last save did not finish: {string.Join(" | ", two.Notices)}");
        Check.That(!File.Exists(RegionPath(storage, "w", 1, 0)), "The region file of the save that did not finish was set aside before anything was read.");
        Mob newcomer = s2.Mobs.Spawn(Creatures.Mossback, 3.5 * TS, 2.5 * TS);
        for (int i = 0; i < 60; i++) s2.Step();
        Check.That(two.Saving.SaveNow() is { Done: true, Save: 2 }, "This session's own first save is numbered 2, the number the lost save had.");
        Walk(s2, 40 * Chunk.Size * TS + 8, 8, two.Saving);

        Check.That(s2.World.GetTile(TileLayer.Object, tx, ty) != Tiles.Torch, "The torch of the save that did not finish is not in the world.");
        Check.That(!s2.Mobs.All.Any(m => Keeping.ChunkOf(m.Body.X, m.Body.Y) == (40, 0)), $"Nor is the creature it left there (number {left.Id}).");
        Check.That(NoNumberTwice(s2), "No creature or drop has another's number.");
        Walk(s2, 8, 8, two.Saving);
        Check.That(s2.Mobs.All.Contains(newcomer) && NoNumberTwice(s2), $"Home again, the creature this session put in the world (number {newcomer.Id}) is back, and no number is had twice.");
    }

    [Test]
    public static void SavesThatStopBeforeTheirWorldFileKeepTheCopyThatBelongsWithIt()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        string blocker = WorldFile(storage, "w") + Storage.Writing;
        ushort earth = Tiles.Named("earth-wall")!.Id;
        int x, y;
        ulong atLast;
        string region;
        using (OpenedWorld w = SavedGame.Begin(storage, 1, "w"))
        {
            GameSession s = w.Session;
            (x, y) = Earth(s.World);
            s.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
            Check.That(w.Saving.SaveNow() is { Done: true, Save: 2 }, "A tunnel is dug and saved: save 2.");
            atLast = s.Hash();
            (int rx, int ry, _) = RegionFile.Place(Num.FloorDiv(x, Chunk.Size), Num.FloorDiv(y, Chunk.Size));
            region = RegionPath(storage, "w", rx, ry);

            // Then something keeps world.json from being written (a folder where its new self goes): two saves
            // write their region files and stop before it, the second over the first's.
            Directory.CreateDirectory(blocker);
            s.World.SetTile(TileLayer.Wall, x, y, earth);
            Check.That(w.Saving.SaveNow() is { Done: false, Save: 3 } && w.Saving.SaveNow() is { Done: false, Save: 4 }, "With the tunnel filled again, saves 3 and 4 do not finish.");
            Check.Equal(4, RegionFile.Peek(region)?.Save, "The tunnel's region file is the last of them.");
            Check.Equal(2, RegionFile.Peek(region + Storage.Backup)?.Save, "And the copy kept before it is still save 2's, the save world.json belongs with: save 4 wrote over save 3's file in place.");
        }

        Directory.Delete(blocker);
        using OpenedWorld again = SavedGame.Open(storage, "w", 2);
        Check.That(again.Notices.Any(n => n.Contains("did not finish", StringComparison.Ordinal)), $"The player is told the last save did not finish: {string.Join(" | ", again.Notices)}");
        Check.That(!again.Session.World.IsWall(x, y), "The tunnel is dug: its region came back from the copy kept with save 2, and was not made again from the seed.");
        Check.Equal(atLast, again.Session.Hash(), "The world is save 2's, whole.");
    }

    [Test]
    public static void ARegionFileThatStaysUnreadableIsSaidToBeOutOfReachAndNeverWaitedFor()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        SavedGame.Begin(storage, 1, "w").Dispose();
        string region = RegionPath(storage, "w", 0, 0);

        // Another program holds the start room's region file as the world opens, and goes on holding it.
        var holding = new FileStream(region, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        GameSession s = opened.Session;
        Regions regions = opened.Saving.Regions;
        Check.Equal(1, regions.Refused, "As the world opens, the file is tried once: no try is made again on the spot, which would mean waiting.");

        // Its chunks are asked for every tick; the file is tried once each half second of play, and no more.
        int ticks = (Regions.TriesBeforeUnreachable + 1) * Regions.RetryAfter;
        for (int i = 0; i < ticks; i++) s.Step();
        Check.Equal(1 + ticks / Regions.RetryAfter, regions.Refused,
            $"In {ticks} ticks it was tried once every {Regions.RetryAfter}, however often its chunks were asked for.");
        Check.That(regions.Problems.Any(p => p.Contains("cannot be reached", StringComparison.Ordinal)),
            $"After {Regions.TriesBeforeUnreachable} tries the player is told plainly that part of the world cannot be reached: {string.Join(" | ", regions.Problems)}");
        Check.That(s.World.GetChunk(0, 0) == null && s.Generation.Made == 0, "Nothing of it was made over meanwhile.");

        holding.Dispose();
        for (int i = 0; i < Regions.RetryAfter + 20; i++) s.Step();
        Check.That(s.World.GetChunk(0, 0) != null && s.Generation.Made == 0, "Once the file can be read, the start room comes back as it was saved.");
    }

    [Test]
    public static void AWorkerThatStopsOnAFaultOfItsOwnStillSaysWhatItWrote()
    {
        using var temp = new TempFolder("recovery");
        string folder = temp.PathOf("w");
        static SaveJob.ChunkCopy Whole(int cx, int cy) => new(cx, cy, 1,
            [.. Enumerable.Range(0, Chunk.Layers).Select(_ => new ushort[Chunk.Area])], [.. Enumerable.Range(0, Chunk.Layers).Select(_ => new byte[Chunk.Area])], [], [], 1);

        // Two regions to write; the second's chunk the worker cannot pack: a fault of the game's own, not the disk's.
        var job = new SaveJob(7, "{}"u8.ToArray());
        var first = new SaveJob.Region(0, 0, null);
        first.Chunks.Add(Whole(0, 0));
        var second = new SaveJob.Region(1, 0, null);
        second.Chunks.Add(new SaveJob.ChunkCopy(Chunk.Size, 0, 1, new ushort[Chunk.Layers][], new byte[Chunk.Layers][], [], [], 2));
        job.Regions.AddRange([first, second]);

        SaveResult result = Saving.Write(job, folder);
        Check.That(!result.Done && result.Problem != null && result.Problem.Contains(nameof(NullReferenceException), StringComparison.Ordinal),
            $"The save stops, and says why: {result.Problem}");
        Check.That(result.Written.Count == 1 && result.Written[0] is { Rx: 0, Ry: 0, Save: 7 },
            "And it says which region file it wrote before it stopped, so that the next save writes over it in place.");
        Check.That(File.Exists(Path.Combine(folder, SavedGame.RegionsFolder, RegionFile.NameOf(0, 0))) && !File.Exists(Path.Combine(folder, SavedGame.WorldFile)),
            "That file is on the disk, and world.json was not written.");
    }

    [Test]
    public static void ARegionFileHeldAsTheWorldOpensIsStillNotTrustedWhenItIsRead()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);

        // The first session saves (1), goes forty chunks east and sets a torch there; its next save (2) writes the
        // region there, and the game stops before world.json is moved in.
        OpenedWorld one = SavedGame.Begin(storage, 1, "w");
        GameSession s1 = one.Session;
        Walk(s1, 40 * Chunk.Size * TS + 8, 8);
        (int tx, int ty) = (40 * Chunk.Size + 2, 1);
        s1.World.SetTile(TileLayer.Object, tx, ty, Tiles.Torch);
        Check.That(one.Saving.SaveNow().Done, "The second save wrote the region far to the east.");
        string file = WorldFile(storage, "w");
        File.Copy(file + Storage.Backup, file, overwrite: true);
        File.Delete(file + Storage.Backup);
        one.Dispose();

        // Another program holds that region file as the world opens, so the opening check cannot look at it.
        string far = RegionPath(storage, "w", 1, 0);
        var holding = new FileStream(far, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        using OpenedWorld two = SavedGame.Open(storage, "w", 9);
        holding.Dispose();
        Check.That(File.Exists(far), "It was left where it was: the opening check could not look at it.");

        // This session finishes a save of its own, numbered 2 as the far file is, and then walks there.
        GameSession s2 = two.Session;
        for (int i = 0; i < 60; i++) s2.Step();
        Check.That(two.Saving.SaveNow() is { Done: true, Save: 2 }, "This session's first save is numbered 2, as the far file says it is.");
        Walk(s2, 40 * Chunk.Size * TS + 8, 8, two.Saving);
        Check.That(s2.World.GetTile(TileLayer.Object, tx, ty) != Tiles.Torch,
            "Read from the disk as the player comes, the far file is not trusted: it is of a save later than the one the world was opened at.");
        Check.Equal(1, Directory.GetFiles(Path.GetDirectoryName(far)!, RegionFile.NameOf(1, 0) + Storage.SetAsideMark + "*").Length, "It was set aside.");
        Check.That(NoNumberTwice(s2), "And no creature or drop has another's number.");
    }

    [Test]
    public static void AWorldOpenInOneWindowIsNotOpenedInAnother()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        OpenedWorld held = SavedGame.Begin(storage, 1, "w");
        Check.That(File.Exists(Path.Combine(SavedGame.FolderOf(storage, "w"), SavedGame.LockFile)), "A world being played has its lock.");

        string? refused = null;
        try
        {
            SavedGame.Open(storage, "w", 2).Dispose();
        }
        catch (WorldInUseException e)
        {
            refused = e.Name;
        }
        Check.Equal("w", refused, "Opening it again while it is open is refused.");

        var told = new List<string>();
        new Settings { LastWorld = "w" }.Save(storage, told);
        string[] before = Directory.GetFiles(temp.Folder, "*", SearchOption.AllDirectories).Order().ToArray();
        string? said = null;
        try
        {
            App.Open(TestLuck.Exactly(temp.Folder), TestLuck.Never, told, () => 5);
        }
        catch (WorldInUseException e)
        {
            said = e.Message;
        }
        Check.That(said != null && said.Contains("open in another window", StringComparison.Ordinal), $"A second window does not open it, and says why: {said}");
        Check.That(before.SequenceEqual(Directory.GetFiles(temp.Folder, "*", SearchOption.AllDirectories).Order()), "It wrote nothing: no world, no settings.");

        held.Dispose();
        using OpenedWorld after = SavedGame.Open(storage, "w", 2);
        Check.Equal("w", after.Name, "Once the first window has let go of it, the world opens.");
    }

    [Test]
    public static void ARegionFileThatCannotBeReadJustNowLosesNothing()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        (int x, int y) = Earth(first.Session.World);
        first.Session.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
        Check.That(first.Saving.SaveNow().Done, "The world is saved with the earth dug.");
        first.Dispose();
        string region = RegionPath(storage, "w", 0, 0);
        byte[] bytes = File.ReadAllBytes(region);

        // Another program holds the start room's region file as the game opens.
        var holding = new FileStream(region, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        GameSession s = opened.Session;
        Check.That(opened.Notices.Any(n => n.Contains("cannot be read just now", StringComparison.Ordinal)), $"The player is told part of the world cannot be read just now: {string.Join(" | ", opened.Notices)}");
        for (int i = 0; i < 30; i++) s.Step();
        Check.That(s.World.GetChunk(0, 0) == null, "The start room is not made over from the seed while its file cannot be read: it waits.");
        Check.Equal(0, s.Generation.Made, "Nothing at all was made again.");
        Check.That(opened.Saving.SaveNow().Done, "A save meanwhile writes what it can.");
        holding.Dispose();

        Check.That(bytes.AsSpan().SequenceEqual(File.ReadAllBytes(region)), "And not the start room's region file, which it could not read.");
        for (int i = 0; i < Regions.RetryAfter + 20; i++) s.Step();
        Check.That(s.World.GetChunk(0, 0) != null, "Once it can be read, the start room comes back.");
        Check.That(!s.World.IsWall(x, y), "With the earth still dug.");
        Check.Equal(0, s.Generation.Made, "Still nothing was made again.");
        Check.Equal(0, Directory.GetFiles(Path.GetDirectoryName(region)!, "*.unreadable-*").Length, "And nothing was set aside: the file was never unreadable, only held.");
        opened.Dispose();
    }

    [Test]
    public static void NamesThisGameDoesNotKnowAreSaidOnce()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        using (OpenedWorld begun = SavedGame.Begin(storage, 1, "w")) { }

        // As a newer game might have written them: the earth walls of two regions, under a name not known here.
        foreach (var (rx, ry) in new[] { (0, 0), (-1, 0) })
        {
            string path = RegionPath(storage, "w", rx, ry);
            RegionData data = RegionFile.Read(File.ReadAllBytes(path), 99);
            string[] tiles = [.. data.Names.TileNames.Select(n => n == "earth-wall" ? "clay-wall" : n)];
            File.WriteAllBytes(path, RegionFile.Write(rx, ry, data.Save, data.Records, new RegionNames(data.Names.LayerNames, tiles)));
        }

        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        Check.Equal(1, opened.Notices.Count(n => n.Contains("not known to this version of the game", StringComparison.Ordinal)), $"The player is told, once, that some of the world is not known here: {string.Join(" | ", opened.Notices)}");
        Check.Equal(1, opened.Details.Count(d => d.Contains("'clay-wall'", StringComparison.Ordinal)), $"Each name not known is said once, for the console: {string.Join(" | ", opened.Details)}");
        Check.That(!opened.Session.World.IsWall(7, 1), "And what it named became nothing.");
    }

    [Test]
    public static void ADamagedRegionWhoseCopyIsOlderPutsNothingInTheWorldTwice()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        OpenedWorld w = SavedGame.Begin(storage, 1, "w");
        GameSession s = w.Session;
        int creatures = s.Mobs.All.Count;
        // Save 2 has the start room put away, with its creatures kept in its region file; save 3 has it back,
        // its creatures in world.json, and the region file's copy before is save 2's.
        Walk(s, 12 * Chunk.Size * TS + 8, 8);
        Check.That(s.World.GetChunk(0, 0) == null && w.Saving.SaveNow().Done, "Far away, the start room is saved put away, with its creatures.");
        Walk(s, 8, 8);
        Check.That(s.World.GetChunk(0, 0) != null && w.Saving.SaveNow().Done, "Home again, it is saved in the world, with its creatures in world.json.");
        int saved = s.Mobs.All.Count;
        Check.That(saved >= creatures, "Every creature came home.");
        w.Dispose();

        // The region file is damaged: its copy, of save 2, holds the start room's creatures too.
        string region = RegionPath(storage, "w", 0, 0);
        byte[] bytes = File.ReadAllBytes(region);
        bytes[bytes.Length / 2] ^= 0x40;
        File.WriteAllBytes(region, bytes);

        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        Check.That(opened.Notices.Any(n => n.Contains("the copy saved before it was used", StringComparison.Ordinal)), $"The player is told the copy before was used: {string.Join(" | ", opened.Notices)}");
        Check.Equal(saved, opened.Session.Mobs.All.Count, "Every creature world.json holds is in the world once: none came again with the older copy.");
        Check.That(NoNumberTwice(opened.Session), "No two creatures have one number.");
    }

    [Test]
    public static void ANumberGivenInTheWorldIsNotGivenAgainByAChunkComingBack()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        int taken;
        using (OpenedWorld begun = SavedGame.Begin(storage, 1, "w"))
            taken = begun.Session.Mobs.All.First(m => StartRoom.Covers(Num.FloorToInt(m.Body.X / TS), Num.FloorToInt(m.Body.Y / TS))).Id;

        // A chunk not yet in the world, kept with a creature whose number the start room's creature has, as a
        // damaged or foreign file might hold it.
        string path = RegionPath(storage, "w", -1, 0);
        RegionData data = RegionFile.Read(File.ReadAllBytes(path), 99);
        (int cx, int cy) = (-4, 0);
        string json = $$"""{"mobs":[{"id":{{taken}},"kind":"mossback","x":{{(cx * Chunk.Size + 8) * TS}},"y":{{8 * TS}}}],"drops":[]}""";
        var records = new Dictionary<int, byte[]>(data.Records) { [RegionFile.Place(cx, cy).Slot] = ChunkRecord.Pack(ChunkGen.Make(new Plan(1), cx, cy), Encoding.UTF8.GetBytes(json)) };
        File.WriteAllBytes(path, RegionFile.Write(-1, 0, data.Save, records));
        File.Delete(path + Storage.Backup);

        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        GameSession s = opened.Session;
        Walk(s, -1 * Chunk.Size * TS + 8, 8);
        Check.That(s.World.GetChunk(cx, cy) != null, "The chunk came back as the player came near.");
        Check.That(NoNumberTwice(s), "The creature kept with it under a number already in the world was left out.");
        Check.That(s.Mobs.NextId > taken, "And no number given out next is one already given.");
    }

    [Test]
    public static void AWorldFileThatDoesNotSayItsSeedOrSaveOpensTheCopyBeforeIt()
    {
        foreach (var (field, damaged) in new[] { ("seed", "\"seed\": null"), ("seed", "\"seed\": \"x\""), ("save", "\"save\": \"two\""), ("save", "\"zave\": 2") })
        {
            using var temp = new TempFolder("recovery");
            var storage = new Storage(temp.Folder);
            OpenedWorld w = SavedGame.Begin(storage, 7, "w");
            for (int i = 0; i < 30; i++) w.Session.Step();
            Check.That(w.Saving.SaveNow().Done, "The world of seed 7 is saved a second time.");
            ulong atFirst;
            using (OpenedWorld check = OpenAfter(w, storage)) atFirst = check.Session.Hash();
            File.Copy(WorldFile(storage, "w"), WorldFile(storage, "w") + Storage.Backup, overwrite: true);

            string text = File.ReadAllText(WorldFile(storage, "w"));
            string written = field == "seed" ? "\"seed\": 7" : "\"save\": 2";
            Check.That(text.Contains(written, StringComparison.Ordinal), $"world.json says {written}.");
            File.WriteAllText(WorldFile(storage, "w"), text.Replace(written, damaged, StringComparison.Ordinal));

            using OpenedWorld opened = SavedGame.Open(storage, "w", 9);
            Check.Equal(("w", 7), (opened.Name, opened.Session.World.Seed), $"With {damaged}, the world opens from the copy before: of its own seed, not seed 1 or another.");
            Check.Equal(atFirst, opened.Session.Hash(), "As that copy saved it, region files and all.");
            Check.That(opened.Notices.Any(n => n.Contains("so the save before it was opened", StringComparison.Ordinal)), $"And the player is told: {string.Join(" | ", opened.Notices)}");
        }
    }

    // Lets go of a world and opens it again.
    static OpenedWorld OpenAfter(OpenedWorld w, Storage storage)
    {
        w.Dispose();
        return SavedGame.Open(storage, w.Name, 9);
    }

    [Test]
    public static void ARecoveryIsSaidOnceAndNotAtEveryStart()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        OpenedWorld w = SavedGame.Begin(storage, 1, "w");
        (int x, int y) = Earth(w.Session.World);
        w.Session.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
        Check.That(w.Saving.SaveNow().Done, "The start room's region file is written a second time, so it has a copy before.");
        w.Dispose();
        string region = RegionPath(storage, "w", 0, 0);
        byte[] bytes = File.ReadAllBytes(region);
        File.WriteAllBytes(region, bytes[..(bytes.Length / 2)]);

        int said = 0;
        for (int start = 0; start < 3; start++)
        {
            using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
            said += opened.Notices.Count(n => n.Contains("could not be read", StringComparison.Ordinal));
        }
        Check.Equal(1, said, "Opened three times after the region file was torn, the player is told once: the copy was put back in its place.");

        string settings = storage.PathOf(Settings.FileName);
        new Settings { LastWorld = "w" }.Save(storage, new List<string>());
        new Settings { LastWorld = "w", Calm = true }.Save(storage, new List<string>());
        File.WriteAllText(settings, "torn");
        var told = new List<string>();
        for (int start = 0; start < 3; start++)
            Check.Equal("w", Settings.Load(storage, told).LastWorld, "The settings are read, from the copy before if need be.");
        Check.Equal(1, told.Count, $"The settings' recovery is said once too: {string.Join(" | ", told)}");
    }

    [Test]
    public static void ASaveBegunWhileItsChunksComeAndGoWritesTheirLatest()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        OpenedWorld w = SavedGame.Begin(storage, 1, "w");
        GameSession s = w.Session;
        var regions = (Regions)s.Keeping.Keeper;
        (int x, int y) = Earth(s.World);
        Mob penned = s.Mobs.All.First(m => StartRoom.Covers(Num.FloorToInt(m.Body.X / TS), Num.FloorToInt(m.Body.Y / TS)));
        (int hx, int hy) = Keeping.ChunkOf(penned.Body.X, penned.Body.Y);
        Walk(s, 8 * Chunk.Size * TS + 8, 8);
        Check.That(s.World.GetChunk(hx, hy) == null && regions.IsChanged(hx, hy), "The start room's pen is put away with its creature, not yet written.");

        // A save is begun; before its result is put into effect, the start room comes back, is dug, and goes again.
        Check.That(w.Saving.Begin(), "A save is begun on the worker.");
        Walk(s, 8, 8);
        s.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
        Walk(s, 8 * Chunk.Size * TS + 8, 8);
        while (w.Saving.Busy) Thread.Sleep(1);
        Check.That(w.Saving.Poll() is { Done: true }, "The save finishes.");
        (int dx, int dy) = Keeping.ChunkOf(x * TS, y * TS);
        Check.That(regions.IsChanged(hx, hy) && regions.IsChanged(dx, dy), "What changed after it was copied (the pen brought back and put away again, the earth dug) is still marked to be written.");
        Check.That(regions.InMemory > 0, "And it is still kept in memory, not let go for a copy older than it.");

        Check.That(w.Saving.SaveNow().Done, "The next save writes it.");
        ulong written = s.Hash();
        using OpenedWorld opened = OpenAfter(w, storage);
        Check.Equal(written, opened.Session.Hash(), "Opened again, the world is as it was last: the earth dug in the start room among it.");
        Walk(opened.Session, 8, 8);
        Check.That(!opened.Session.World.IsWall(x, y), "The earth dug while the first save was being written is dug.");
    }

    [Test]
    public static void ARegionFileOfALaterGameLeavesTheWorldAlone()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        using (SavedGame.Begin(storage, 1, "w")) { }
        string region = RegionPath(storage, "w", 0, 0);
        byte[] bytes = File.ReadAllBytes(region);
        bytes[4] = RegionFile.Format + 1; // the format, just after the four letters
        File.WriteAllBytes(region, bytes);
        string[] before = Directory.GetFiles(SavedGame.FolderOf(storage, "w"), "*", SearchOption.AllDirectories).Where(f => !f.EndsWith(SavedGame.LockFile, StringComparison.Ordinal)).Order().ToArray();
        var contents = before.Select(File.ReadAllBytes).ToArray();

        string? said = null;
        try
        {
            SavedGame.Open(storage, "w", 3).Dispose();
        }
        catch (WorldUnavailableException e)
        {
            said = e.Message;
        }
        Check.Equal(SavedGame.AnotherVersion("w", later: true), said, "A world with a region file of a later format is a later game's: it is not opened, and the player is told why.");
        Check.That(!Directory.Exists(SavedGame.FolderOf(storage, "world-1")), "No new world is begun beside it.");
        string[] after = Directory.GetFiles(SavedGame.FolderOf(storage, "w"), "*", SearchOption.AllDirectories).Where(f => !f.EndsWith(SavedGame.LockFile, StringComparison.Ordinal)).Order().ToArray();
        Check.That(before.SequenceEqual(after) && after.Select(File.ReadAllBytes).Zip(contents).All(p => p.First.AsSpan().SequenceEqual(p.Second)),
            "Every file of the later world is as it was: nothing set aside, nothing written.");

        bool refused = false;
        try
        {
            RegionFile.Read(bytes, 99);
        }
        catch (NotSupportedException)
        {
            refused = true;
        }
        Check.That(refused, "Read alone, a region file of a later format is a later game's, not a damaged file.");
    }

    [Test]
    public static void AChunkWhoseFileIsHeldWaitsAndAskingChangesNothing()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        // A world saved with chunks far from the start: its regions hold them.
        using (OpenedWorld w = SavedGame.Begin(storage, 1, "w"))
        {
            w.Session.Commands.Run("/go mossdeep");
            for (int i = 0; i < 30; i++) w.Session.Step();
            Check.That(w.Saving.SaveNow().Done, "The world is saved with mossdeep in it.");
        }
        Plan plan = new(1);
        (int x, int y) = plan.Map.MiddleOf(plan.Rules.IndexOf("mossdeep"));
        int cx = Num.FloorDiv(x, Chunk.Size), cy = Num.FloorDiv(y, Chunk.Size);

        // A keeper that has read nothing yet, of a session that has not opened the world.
        var regions = new Regions(Path.Combine(SavedGame.FolderOf(storage, "w"), SavedGame.RegionsFolder), latestSave: 1);
        _ = new GameSession(new World(1), new Mulberry32(1), 8, 8, null, regions);
        (int rx, int ry, _) = RegionFile.Place(cx, cy);
        string file = regions.PathOf(rx, ry);
        Check.That(File.Exists(file), "The chunk's region file is there.");
        Check.That(!regions.WaitsFor(cx, cy), "While nothing holds it, the chunk does not wait.");
        using (new FileStream(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            Check.That(regions.WaitsFor(cx, cy), "While another program holds its file, the chunk waits on it.");
        Check.That(!regions.WaitsFor(cx, cy), "Let go of, it waits no more.");
        Check.That(regions.Reads == 0 && regions.RegionsKept == 0 && regions.Problems.Count == 0, "Asking read nothing, kept nothing and told nobody anything.");
        Check.That(!regions.WaitsFor(cx + 1000, cy), "A chunk of no region file does not wait.");
    }

    [Test]
    public static void AChunkPutAwayAsItsFileHoldsItIsLetGoAtOnce()
    {
        using var temp = new TempFolder("recovery");
        var storage = new Storage(temp.Folder);
        using OpenedWorld w = SavedGame.Begin(storage, 1, "w");
        GameSession s = w.Session;
        var regions = (Regions)s.Keeping.Keeper;
        Check.Equal(0, regions.Unwritten, "A new world, saved, has nothing left to write.");
        Walk(s, 9 * Chunk.Size * TS + 8, 8);
        int putAway = s.Keeping.PutAway;
        Check.That(putAway > 0, $"Walking away put chunks away ({putAway}).");
        Check.That(regions.InMemory < putAway, $"Only those with creatures or drops in them, or changed, are kept in memory ({regions.InMemory} of {putAway}): the rest are as their files hold them.");
        Check.That(w.Saving.SaveNow().Done && regions.Unwritten == 0 && regions.InMemory == 0, "Once saved, nothing is left to write, and nothing is kept in memory.");
        Walk(s, 8, 8);
        Check.That(s.World.GetChunk(0, 0) != null && w.Saving.SaveNow().Done, "Coming back, everything comes back, and is saved.");
    }
}
