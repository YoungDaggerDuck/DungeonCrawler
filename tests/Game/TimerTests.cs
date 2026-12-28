// Timers in chunks (decision 0065): a tile's time written down, the tick it is due and its lot, kept with its chunk.
// A timer comes back as it was wherever its chunk was kept: packed in a record, in memory while put away
// (KeptAside), and in a region file (Regions), saved and opened again. And a region written again for one chunk
// keeps every other chunk of it, tile for tile and timer for timer, whether their records are copied as they were
// (written with today's names) or written again (with an older game's): the two ways Saving.Write carries a record
// (the plan's review, M2).
//
// Until there are things that grow, a test gives a tile a timer itself, as Growth would: a change through the
// world's one door, then the timer.

using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class TimerTests
{
    const int TS = World.TS;

    // Gives a tile of a chunk in the world a timer, as Growth would: loose stones put on it through the one door, then
    // the timer, due far in the future so that nothing fires it. And one on its ground, so that two layers are kept.
    static void Timed(World world, int cx, int cy, int index, uint lot)
    {
        Chunk chunk = world.GetChunk(cx, cy) ?? throw new InvalidOperationException($"The chunk ({cx}, {cy}) is in the world.");
        int x = chunk.TileX + index % Chunk.Size, y = chunk.TileY + index / Chunk.Size;
        world.SetTile(TileLayer.Object, x, y, Tiles.LooseStones);
        chunk.SetTimer(new TileTimer((byte)index, TileLayer.Object, 1_000_000_000L + lot, lot));
        world.SetTile(TileLayer.Ground, x, y, Tiles.EarthGround);
        chunk.SetTimer(new TileTimer((byte)index, TileLayer.Ground, 2_000_000_000L + index, lot ^ 0xFFFF));
    }

    // A chunk as it is now: its tiles, states and timers, copied.
    sealed record Copy(int Cx, int Cy, ushort[][] Tiles, byte[][] States, TileTimer[] Timers);

    static Copy CopyOf(Chunk chunk) => new(chunk.Cx, chunk.Cy,
        [.. Enumerable.Range(0, Chunk.Layers).Select(l => (ushort[])chunk.Tiles((TileLayer)l).Clone())],
        [.. Enumerable.Range(0, Chunk.Layers).Select(l => (byte[])chunk.States((TileLayer)l).Clone())],
        chunk.Timers.ToArray());

    static bool Same(Copy copy, Chunk chunk) =>
        copy.Cx == chunk.Cx && copy.Cy == chunk.Cy && copy.Timers.AsSpan().SequenceEqual(chunk.Timers) &&
        Enumerable.Range(0, Chunk.Layers).All(l => copy.Tiles[l].AsSpan().SequenceEqual(chunk.Tiles((TileLayer)l)) &&
                                                   copy.States[l].AsSpan().SequenceEqual(chunk.States((TileLayer)l)));

    // Stands the player in a chunk, and steps until the world round it is there and what is far is put away.
    static void StandIn(GameSession s, int cx, int cy)
    {
        s.Player.StandAt((cx * Chunk.Size + 8.5) * TS, (cy * Chunk.Size + 8.5) * TS);
        s.Input = default;
        for (int i = 0; i < 30; i++) s.Step();
        Check.That(s.World.GetChunk(cx, cy) != null, $"The chunk ({cx}, {cy}) the player stands in is in the world.");
    }

    [Test]
    public static void ATimerComesBackFromItsRegionFile()
    {
        // In a record: every timer, in its layer, with its due tick and its lot.
        var chunk = new Chunk(-3, 7) { MadeBy = 40 };
        chunk.SetTimer(new TileTimer(255, TileLayer.Object, 3600, 1));
        chunk.SetTimer(new TileTimer(0, TileLayer.Ground, long.MaxValue - 1, uint.MaxValue));
        chunk.SetTimer(new TileTimer(17, TileLayer.Liquid, 3600, 2));
        chunk.SetTimer(new TileTimer(17, TileLayer.Object, 12, 3));
        Check.Equal(12L, chunk.NextDue, "A chunk knows when its next timer is due.");
        Check.That(chunk.Timers.SequenceEqual([new TileTimer(17, TileLayer.Object, 12, 3), new TileTimer(255, TileLayer.Object, 3600, 1),
                new TileTimer(17, TileLayer.Liquid, 3600, 2), new TileTimer(0, TileLayer.Ground, long.MaxValue - 1, uint.MaxValue)]),
            "It lists its timers by when they are due, then by layer, then by place.");
        chunk.SetTimer(new TileTimer(17, TileLayer.Object, 7000, 4));
        Check.That(chunk.Timers.Length == 4 && chunk.TimerAt(17, TileLayer.Object) == new TileTimer(17, TileLayer.Object, 7000, 4) && chunk.NextDue == 3600,
            "A tile has one timer in a layer: a new one takes the place of the old.");
        Chunk back = ChunkRecord.Unpack(ChunkRecord.Pack(chunk, []), -3, 7, RegionNames.Today, out _);
        Check.That(back.Timers.SequenceEqual(chunk.Timers), "Packed and unpacked, a chunk has its timers as they were.");
        Check.That(back.Hash() == chunk.Hash() && new Chunk(-3, 7) { MadeBy = 40 }.Hash() != chunk.Hash(), "And hashes as it did; its timers are in its hash.");
        var oneLot = new Chunk(1, 1);
        oneLot.SetTimer(new TileTimer(3, TileLayer.Object, 100, 1));
        var otherLot = new Chunk(1, 1);
        otherLot.SetTimer(new TileTimer(3, TileLayer.Object, 100, 2));
        Check.That(oneLot.Hash() != otherLot.Hash(), "Two chunks whose timers differ only in their lot hash differently: a lot decides what comes next.");

        // In memory, put away while the player is far, in a world never saved.
        GameSession play = NewGame.Start(1);
        Timed(play.World, 0, 0, 40, 7);
        Copy home = CopyOf(play.World.GetChunk(0, 0)!);
        StandIn(play, 9, 0);
        var aside = (KeptAside)play.Keeping.Keeper;
        Check.That(play.World.GetChunk(0, 0) == null && aside.All.Any(k => k.Chunk.Cx == 0 && k.Chunk.Cy == 0), "Far away, the start's chunk is put away in memory.");
        Check.That(Same(home, aside.All.Single(k => k.Chunk.Cx == 0 && k.Chunk.Cy == 0).Chunk), "Kept with its timers.");
        StandIn(play, 0, 0);
        Check.That(Same(home, play.World.GetChunk(0, 0)!), "Back home, it is in the world with its timers as they were.");

        // In a region file: written, let go of, read again as the player comes back, and read as the world opens.
        using var temp = new TempFolder("timers");
        var storage = new Storage(temp.Folder);
        Copy saved;
        using (OpenedWorld opened = SavedGame.Begin(storage, 1, "w"))
        {
            GameSession s = opened.Session;
            Timed(s.World, 0, 0, 40, 7);
            Timed(s.World, 0, 0, 200, 9);
            saved = CopyOf(s.World.GetChunk(0, 0)!);
            Check.That(opened.Saving.SaveNow().Done, "The world is saved with the timers.");
            StandIn(s, 9, 0);
            Check.That(s.World.GetChunk(0, 0) == null && !opened.Saving.Regions.IsChanged(0, 0),
                "Put away as its file holds it, the start's chunk is let go of at once, to be read from its file again.");
            StandIn(s, 0, 0);
            Check.That(Same(saved, s.World.GetChunk(0, 0)!), "Back home, it is read from its region file with its timers.");
            Check.That(opened.Saving.SaveNow().Done, "And saved again.");
        }
        using OpenedWorld again = SavedGame.Open(storage, "w", 2);
        Check.That(again.Notices.Count == 0, $"The world opens with nothing to tell: {string.Join(" | ", again.Notices)}");
        Check.That(Same(saved, again.Session.World.GetChunk(0, 0)!), "Opened again, the chunk has its timers as they were.");
    }

    // Five chunks of the region (0, 0), each more than six chunks from the others, so that the player standing in one
    // leaves the others put away: the first three timed, the last the one that is changed. Plain cave, all of them: no
    // structure of seed 1 stands in one or within half a chunk of it, since some change by themselves while somebody
    // stands there (a temple's moss grows, a door opens), and a chunk is to come back as it was.
    static readonly (int Cx, int Cy)[] Five = PlainFive(new Plan(1));

    static (int Cx, int Cy)[] PlainFive(Plan plan)
    {
        var five = new List<(int Cx, int Cy)>();
        for (int cy = 2; cy < 30 && five.Count < 5; cy++)
            for (int cx = 2; cx < 30 && five.Count < 5; cx++)
            {
                if (five.Exists(c => Math.Max(Math.Abs(c.Cx - cx), Math.Abs(c.Cy - cy)) < 7)) continue;
                if (plan.PlacedIn(cx * Chunk.Size - 8, cy * Chunk.Size - 8, cx * Chunk.Size + Chunk.Size + 7, cy * Chunk.Size + Chunk.Size + 7).Count > 0) continue;
                five.Add((cx, cy));
            }
        if (five.Count < 5) throw new InvalidOperationException("Seed 1 has five chunks of plain cave in its region (0, 0), each seven chunks from the others.");
        return [.. five];
    }

    [Test]
    public static void ARegionRewrittenKeepsEveryOtherChunkWithItsTimers()
    {
        foreach (bool older in new[] { false, true })
        {
            string how = older ? "written again with today's names" : "copied as they were";
            using var temp = new TempFolder("timers");
            var storage = new Storage(temp.Folder);
            var copies = new Dictionary<(int, int), Copy>();
            using (OpenedWorld begun = SavedGame.Begin(storage, 1, "w"))
            {
                GameSession s = begun.Session;
                for (int i = 0; i < Five.Length; i++)
                {
                    StandIn(s, Five[i].Cx, Five[i].Cy);
                    if (i < 3) Timed(s.World, Five[i].Cx, Five[i].Cy, 17 + 50 * i, (uint)(1000 + i));
                    copies[Five[i]] = CopyOf(s.World.GetChunk(Five[i].Cx, Five[i].Cy)!);
                }
                Check.That(Five[..4].All(c => s.World.GetChunk(c.Cx, c.Cy) == null), "Standing in the last, the other four are put away.");
                Check.That(begun.Saving.SaveNow().Done, "The five are saved.");
            }
            string region = Path.Combine(SavedGame.FolderOf(storage, "w"), SavedGame.RegionsFolder, RegionFile.NameOf(0, 0));
            if (older)
            {
                // As an older game would have written it: its layers in another order and its tiles' ids reversed.
                RegionData today = RegionFile.Read(File.ReadAllBytes(region), int.MaxValue);
                var names = new RegionNames(["object", "liquid", "ground", "wall"], [.. RegionNames.Today.TileNames.Reverse()]);
                var records = new Dictionary<int, byte[]>();
                foreach (var (slot, record) in today.Records)
                {
                    (int cx, int cy) = RegionFile.ChunkAt(0, 0, slot);
                    Chunk chunk = ChunkRecord.Unpack(record, cx, cy, today.Names, out byte[] things);
                    records[slot] = ChunkRecord.Pack(chunk, things, names);
                }
                File.WriteAllBytes(region, RegionFile.Write(0, 0, today.Save, records, names));
                Check.That(!RegionFile.Read(File.ReadAllBytes(region), int.MaxValue).Names.AsToday, "The region file now has an older game's names.");
            }

            (int lx, int ly) = Five[^1];
            using (OpenedWorld opened = SavedGame.Open(storage, "w", 2))
            {
                GameSession s = opened.Session;
                Check.That(Five[..4].All(c => s.World.GetChunk(c.Cx, c.Cy) == null), "Opened, the player stands in the last, and the other four are in their file alone.");
                Chunk last = s.World.GetChunk(lx, ly)!;
                Check.That(Same(copies[Five[^1]], last), "The last comes back from its file as it was.");
                s.World.SetTile(TileLayer.Object, last.TileX + 3, last.TileY + 3, Tiles.LooseStones);
                copies[Five[^1]] = CopyOf(last);
                Check.That(opened.Saving.SaveNow().Done, "It is changed, and saved: its region file is written again.");
            }
            Check.That(RegionFile.Read(File.ReadAllBytes(region), int.MaxValue).Names.AsToday, "The region file is written with today's names.");

            using OpenedWorld again = SavedGame.Open(storage, "w", 2);
            Check.That(again.Notices.Count == 0, $"{how}: the world opens with nothing to tell: {string.Join(" | ", again.Notices)}");
            Check.That(Same(copies[Five[^1]], again.Session.World.GetChunk(lx, ly)!), $"{how}: the changed chunk is as it was changed.");
            foreach ((int cx, int cy) in Five[..4])
            {
                StandIn(again.Session, cx, cy);
                Check.That(Same(copies[(cx, cy)], again.Session.World.GetChunk(cx, cy)!),
                    $"{how}: the chunk ({cx}, {cy}) comes back tile for tile and timer for timer ({copies[(cx, cy)].Timers.Length} timers).");
            }
        }
    }
}
