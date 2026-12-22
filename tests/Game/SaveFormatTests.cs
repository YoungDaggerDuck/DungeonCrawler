// The files a save is made of (engine guide §8.9, decision 0024): a chunk packed in runs comes back as it was,
// in every layer and state, wherever it lies; a region file reads back what was written, and refuses bytes
// that are torn, damaged or from a save that did not finish; ids that moved between versions are read by
// their names; what stands in a chunk, and a world's small state, come back to the bit, with a default for
// whatever an older or damaged file lacks.

using System.Text;
using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class SaveFormatTests
{
    // A chunk at a place with tiles and states in every layer: long runs and short, and every kind of tile.
    static Chunk Busy(int cx, int cy, int seed)
    {
        var random = new Mulberry32(seed);
        var chunk = new Chunk(cx, cy) { MadeBy = 7 };
        for (int layer = 0; layer < Chunk.Layers; layer++)
        {
            ushort[] tiles = chunk.Tiles((TileLayer)layer);
            byte[] states = chunk.States((TileLayer)layer);
            for (int i = 0; i < Chunk.Area;)
            {
                int run = random.Chance(0.5) ? 1 : random.Between(2, 40);
                ushort tile = (ushort)random.Below(Tiles.All.Length);
                byte state = (byte)random.Below(256);
                for (int k = 0; k < run && i < Chunk.Area; k++, i++) (tiles[i], states[i]) = (tile, state);
            }
        }
        // And timers on some of its tiles, in every layer, due early and late (decision 0065).
        for (int n = random.Below(40); n > 0; n--)
            chunk.SetTimer(new TileTimer((byte)random.Below(Chunk.Area), (TileLayer)random.Below(Chunk.Layers), random.Below(1 << 30) * (long)random.Between(1, 9000), random.NextUInt()));
        return chunk;
    }

    static bool Same(Chunk a, Chunk b)
    {
        if (a.Cx != b.Cx || a.Cy != b.Cy || a.MadeBy != b.MadeBy || !a.Timers.SequenceEqual(b.Timers)) return false;
        for (int layer = 0; layer < Chunk.Layers; layer++)
            if (!a.Tiles((TileLayer)layer).AsSpan().SequenceEqual(b.Tiles((TileLayer)layer)) ||
                !a.States((TileLayer)layer).AsSpan().SequenceEqual(b.States((TileLayer)layer))) return false;
        return true;
    }

    [Test]
    public static void AChunkPackedInRunsComesBackAsItWas()
    {
        foreach (var (cx, cy) in new[] { (0, 0), (-1, -1), (-33, 5), (40, -70), (int.MaxValue / 64, int.MinValue / 64) })
        {
            Chunk chunk = Busy(cx, cy, cx * 31 + cy);
            byte[] things = Encoding.UTF8.GetBytes("""{"mobs":[],"drops":[]}""");
            byte[] record = ChunkRecord.Pack(chunk, things);
            Chunk back = ChunkRecord.Unpack(record, cx, cy, RegionNames.Today, out byte[] thingsBack);
            Check.That(Same(chunk, back), $"The chunk at ({cx}, {cy}) comes back with every tile and state of every layer, and the version that made it.");
            Check.That(things.AsSpan().SequenceEqual(thingsBack), "What stands in it comes back as it was kept.");
        }

        var rock = new Chunk(3, 4) { MadeBy = 1 };
        Array.Fill(rock.Tiles(TileLayer.Ground), Tiles.Named("stone-floor")?.Id ?? (ushort)1);
        Array.Fill(rock.Tiles(TileLayer.Wall), Tiles.Named("stone-wall")!.Id);
        byte[] packed = ChunkRecord.Pack(rock, []);
        Check.That(packed.Length <= 30, $"A chunk of rock packs into a few runs: {packed.Length} bytes for {Chunk.Layers * Chunk.Area} tiles, its timers (none) and what stands in it (nothing) a byte each.");
        Check.That(Same(rock, ChunkRecord.Unpack(packed, 3, 4, RegionNames.Today, out byte[] none)) && none.Length == 0, "And comes back as it was, with nothing kept with it.");

        foreach (int cut in new[] { 0, 1, 5, packed.Length - 1 })
        {
            bool refused = false;
            try
            {
                ChunkRecord.Unpack(packed[..cut], 3, 4, RegionNames.Today, out _);
            }
            catch (InvalidDataException)
            {
                refused = true;
            }
            Check.That(refused, $"A record cut short at {cut} bytes is refused, not misread.");
        }
    }

    [Test]
    public static void ARegionFileReadsBackWhatWasWritten()
    {
        foreach (var (cx, rx, slot) in new[] { (0, 0, 0), (31, 0, 31), (32, 1, 0), (-1, -1, 31), (-32, -1, 0), (-33, -2, 31) })
            Check.Equal((rx, rx, slot + 32 * slot), (RegionFile.Place(cx, cx).Rx, RegionFile.Place(cx, cx).Ry, RegionFile.Place(cx, cx).Slot),
                $"The chunk ({cx}, {cx}) is in the region ({rx}, {rx}), at its place {slot + 32 * slot}.");
        for (int cx = -70; cx < 70; cx += 7)
            for (int cy = -70; cy < 70; cy += 11)
            {
                (int rx, int ry, int slot) = RegionFile.Place(cx, cy);
                Check.Equal((cx, cy), RegionFile.ChunkAt(rx, ry, slot), $"The chunk ({cx}, {cy}) is found again from its region and place.");
            }

        var records = new Dictionary<int, byte[]>();
        foreach (int slot in new[] { 0, 31, 32 * 31 + 5, 1023, 500 })
        {
            (int cx, int cy) = RegionFile.ChunkAt(-1, 2, slot);
            records[slot] = ChunkRecord.Pack(Busy(cx, cy, slot), Encoding.UTF8.GetBytes($"{{\"n\":{slot}}}"));
        }
        byte[] bytes = RegionFile.Write(-1, 2, 9, records);
        RegionData read = RegionFile.Read(bytes, latestSave: 9);
        Check.Equal((-1, 2, 9), (read.Rx, read.Ry, read.Save), "The region file says its place and the save that wrote it.");
        Check.That(read.Names.AsToday, "It was written with today's names.");
        Check.Equal(records.Count, read.Records.Count, "Every record is there.");
        foreach (var (slot, record) in records)
            Check.That(read.Records[slot].AsSpan().SequenceEqual(record), $"The record at {slot} reads back to the byte.");
        Check.That(RegionFile.Read(bytes, latestSave: 12).Records.Count == records.Count, "A later save trusts the region files of the saves before it.");
    }

    [Test]
    public static void ARegionFileThatIsTornDamagedOrFromASaveThatDidNotFinishIsRefused()
    {
        var records = new Dictionary<int, byte[]> { [5] = ChunkRecord.Pack(Busy(5, 0, 1), []) };
        byte[] good = RegionFile.Write(0, 0, 4, records);

        void Refused(byte[] bytes, int latest, string what, string why)
        {
            string? said = null;
            try
            {
                RegionFile.Read(bytes, latest);
            }
            catch (InvalidDataException e)
            {
                said = e.Message;
            }
            Check.That(said != null && said.Contains(why, StringComparison.Ordinal), $"{what} is refused because {why}: {said}");
        }

        Refused([], 4, "An empty file", "too short");
        Refused(good[..(good.Length / 2)], 4, "A file torn in half", "checksum");
        byte[] flipped = (byte[])good.Clone();
        flipped[good.Length / 2] ^= 0x10;
        Refused(flipped, 4, "A file with one bit changed", "checksum");
        byte[] notOurs = (byte[])good.Clone();
        notOurs[0] = (byte)'X';
        ulong sum = RegionFile.Checksum(notOurs.AsSpan(0, notOurs.Length - 8));
        BitConverter.GetBytes(sum).CopyTo(notOurs, notOurs.Length - 8);
        Refused(notOurs, 4, "A whole file that is not a region file", "not a region file");
        Refused(good, 3, "A region file from save 4 when the world was last saved as 3", "did not finish");
    }

    [Test]
    public static void TilesWhoseIdsMovedAreReadByTheirNames()
    {
        // As an older game might have written it: the layers in another order, the tiles' ids reversed, and
        // one tile this game does not know.
        string[] today = RegionNames.Today.TileNames.ToArray();
        string[] olderTiles = [.. today.Reverse(), "glass-wall"];
        string[] olderLayers = ["wall", "ground", "liquid", "object"];
        var older = new RegionNames(olderLayers, olderTiles);
        Check.That(!older.AsToday, "Another game's names are not today's.");
        Check.That(older.Unknown.Count == 1 && older.Unknown[0].Contains("glass-wall", StringComparison.Ordinal), "The tile not known is noted.");

        ushort stoneWall = Tiles.Named("stone-wall")!.Id, earthWall = Tiles.Named("earth-wall")!.Id, torch = Tiles.Torch;
        int OlderId(ushort todayId) => Array.IndexOf(olderTiles, today[todayId]);
        // Each layer of the older record is one run: wall, ground, liquid, object, in the older order.
        using var stream = new MemoryStream();
        using (var w = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true))
        {
            w.Write((ushort)1);
            foreach (var (id, state) in new[] { (OlderId(stoneWall), 3), (OlderId(earthWall), 0), (olderTiles.Length - 1, 0), (OlderId(torch), 9) })
            {
                w.Write7BitEncodedInt(Chunk.Area);
                w.Write((ushort)id);
                w.Write((byte)state);
            }
            // Two timers, each by the file's layer: its objects (fourth in it) and its walls (first).
            w.Write7BitEncodedInt(2);
            foreach (var (index, layer, due, lot) in new[] { (5, 3, 1000L, 77u), (9, 0, 2000L, 88u) })
            {
                w.Write((byte)index);
                w.Write((byte)layer);
                w.Write(due);
                w.Write(lot);
            }
            w.Write7BitEncodedInt(0);
        }
        byte[] file = RegionFile.Write(0, 0, 1, new Dictionary<int, byte[]> { [33] = stream.ToArray() }, older);
        RegionData read = RegionFile.Read(file, 1);
        Chunk chunk = ChunkRecord.Unpack(read.Records[33], 1, 1, read.Names, out _);
        Check.That(chunk.Tiles(TileLayer.Wall).All(t => t == stoneWall) && chunk.States(TileLayer.Wall).All(s => s == 3), "The walls are today's stone walls, with their states.");
        Check.That(chunk.Tiles(TileLayer.Ground).All(t => t == earthWall), "The ground layer is read as the ground, whatever its place in the file.");
        Check.That(chunk.Tiles(TileLayer.Object).All(t => t == torch) && chunk.States(TileLayer.Object).All(s => s == 9), "The objects are today's torches.");
        Check.That(chunk.Tiles(TileLayer.Liquid).All(t => t == Tiles.None), "What was a tile not known any more is nothing.");
        Check.Equal<TileTimer?>(new TileTimer(5, TileLayer.Object, 1000, 77), chunk.TimerAt(5, TileLayer.Object), "A timer of the file's objects is a timer of today's objects.");
        Check.Equal<TileTimer?>(new TileTimer(9, TileLayer.Wall, 2000, 88), chunk.TimerAt(9, TileLayer.Wall), "And one of its walls, of today's walls.");

        byte[] recoded = ChunkRecord.Recode(read.Records[33], read.Names, 1, 1);
        Check.That(Same(chunk, ChunkRecord.Unpack(recoded, 1, 1, RegionNames.Today, out _)), "Written again, it is in today's ids and reads the same.");
    }

    [Test]
    public static void WhatStandsInAChunkComesBackToTheBit()
    {
        // Creatures and drops caught in the middle of things: a game played for a while.
        var play = new Play(new TextMap(
            "################",
            "#......ee......#",
            "#..@...ee..,,..#",
            "#......ee..,,..#",
            "#...eeeeee.....#",
            "#...e....e..  .#",
            "#...e....e.....#",
            "################"));
        play.Give(Items.WoodPick).Give(Items.WoodSword);
        play.Spawn(Creatures.Mossback, 12.5, 2.5);
        play.Spawn(Creatures.Mossback, 6.5, 5.5);
        play.Stand(5.5, 2.5).Hold(Items.WoodPick).PointAt(7, 2).Use().Step(1.5).Use(false).Step(0.3);
        Check.That(play.Session.Drops.All.Count > 0 && play.Session.Mobs.All.Count == 2, "There are drops and creatures to keep.");

        List<Mob> mobs = [.. play.Session.Mobs.All];
        List<Drop> drops = [.. play.Session.Drops.All];
        byte[] json = ThingsJson.Things(mobs, drops);
        var notes = new JsonNotes();
        (List<Mob> mobsBack, List<Drop> dropsBack) = ThingsJson.ReadThings(json, notes, "chunk", () => 99, () => 99);
        Check.That(!notes.Damaged && notes.Missing.Count == 0 && notes.Unknown.Count == 0, "What was written is read with nothing missing, wrong or unknown.");
        Check.Equal(mobs.Count, mobsBack.Count, "Every creature comes back.");
        for (int i = 0; i < mobs.Count; i++)
            Check.Equal(Hashing.Mob(0, mobs[i]), Hashing.Mob(0, mobsBack[i]), $"The creature {mobs[i].Id} comes back to the bit: body, health, timers, state and its state's own record.");
        Check.Equal(drops.Count, dropsBack.Count, "Every drop comes back.");
        for (int i = 0; i < drops.Count; i++)
            Check.Equal(Hashing.Drop(0, drops[i]), Hashing.Drop(0, dropsBack[i]), $"The drop {drops[i].Id} comes back to the bit.");
        Check.Equal(0, ThingsJson.Things([], []).Length, "Nothing to keep is kept as nothing.");
    }

    static SavedWorld Saved(string json) => WorldJson.Read(Encoding.UTF8.GetBytes(json));

    // What every world.json of this version says first: its format, and the generation it was begun with.
    static readonly string Head = $"\"format\": {WorldJson.Format}, \"begunWith\": {Plan.GenVersion}";

    [Test]
    public static void AnOlderSaveLoadsWithADefaultForWhatItLacks()
    {
        SavedWorld world = Saved($$"""{ {{Head}}, "seed": 5, "save": 0 }""");
        Check.Equal(5, world.Seed, "The seed is read.");
        Check.That(world.Clock == 0 && world.Tick == 0 && world.Loaded.Count == 0, "The clocks and the chunks in the world are as new.");
        Check.Equal(((world.Plan.Start.X + 0.5) * World.TS, (world.Plan.Start.Y + 0.5) * World.TS), world.Wake, "The player wakes where a new player of that world would.");
        Check.Equal((world.Wake.X, world.Wake.Y), (world.Player.X, world.Player.Y), "And stands there.");
        Check.Equal(Player.MostHealth, world.Player.Health, "Whole.");
        Check.That(world.Player.Slots.All(s => s.IsEmpty) && world.Mobs.Count == 0 && world.Drops.Count == 0, "Carrying nothing, in a world with nothing in it yet.");
        Check.That(!world.Notes.Damaged && world.Notes.Missing.Count > 10, "Nothing was lost; what was missing was noted quietly.");
    }

    [Test]
    public static void ADamagedSaveLoadsWhatItCanAndSaysWhatItCouldNot()
    {
        SavedWorld world = Saved($$"""
            {
              {{Head}}, "seed": 5, "save": 2, "tick": "many", "fromANewerGame": true,
              "player": { "health": "full", "x": 40, "slots": [
                { "slot": 0, "item": "unobtainium", "count": 3 },
                { "slot": 1, "item": "torch", "count": 500 },
                { "slot": 2, "item": "earth", "count": 0 },
                { "slot": 77, "item": "earth", "count": 4 },
                { "slot": 3, "item": "stone", "count": 12 } ] },
              "mobs": [ { "kind": "dragon", "id": 4 }, { "kind": "mossback", "x": 10, "y": 20, "state": "dancing" } ],
              "drops": [ { "item": "earth", "count": 0 }, { "item": "moss", "count": 2, "id": 3 } ],
              "loaded": [ { "x": 1 }, { "x": 2, "y": 3 } ]
            }
            """);
        Check.Equal(0L, world.Tick, "A tick that is not a number is the first.");
        Check.Equal(40.0, world.Player.X, "What could be read was read.");
        Check.Equal(Player.MostHealth, world.Player.Health, "Health that is not a number is whole.");
        Check.Equal(new ItemStack(Items.Stone, 12), world.Player.Slots[3], "A stack of something known is kept.");
        Check.Equal(new ItemStack(Items.Torch, Items.Of(Items.Torch).Stack), world.Player.Slots[1], "More than a stack holds is cut to a stack.");
        Check.That(world.Player.Slots[0].IsEmpty && world.Player.Slots[2].IsEmpty, "An unknown item, and none of an item, are let go.");
        Check.Equal(1, world.Mobs.Count, "A creature of a kind not known is left out; one of a known kind is kept.");
        Check.That(world.Mobs[0].State == MobState.Idle && world.Mobs[0].Id > 0, "With a state it has, and a number of its own.");
        Check.That(world.Drops.Count == 1 && world.Drops[0].Item == Items.Moss, "An empty drop is left out.");
        Check.That(world.NextDrop > 3 && world.NextMob > world.Mobs[0].Id, "No number given out again is one already used.");
        Check.Equal(1, world.Loaded.Count, "A chunk that does not say where it is, is not looked for.");
        Check.That(world.Notes.Damaged, "What was lost is noted.");
        string said = string.Join(" | ", world.Notes.Wrong);
        foreach (string word in new[] { "world.tick", "health", "unobtainium", "500", "slot 77", "dragon", "dancing", "loaded[0]" })
            Check.That(said.Contains(word, StringComparison.Ordinal), $"The notes say what happened to '{word}': {said}");
        Check.That(world.Notes.Unknown.Contains("world.fromANewerGame"), "A field from a newer game is noted and left alone.");
    }

    [Test]
    public static void ASaveThatDoesNotSayWhichWorldOrWhichSaveCannotBeRead()
    {
        // Rather than open seed 1 for a seed it cannot read, or trust no region file for a save number it cannot
        // read: the file is unreadable, and the copy kept before it is read instead (SavingTests shows that).
        string[] bad =
        [
            "{ " + Head + ", \"save\": 3 }",
            "{ " + Head + ", \"seed\": null, \"save\": 3 }",
            "{ " + Head + ", \"seed\": \"x\", \"save\": 3 }",
            "{ " + Head + ", \"seed\": 2.5, \"save\": 3 }",
            "{ " + Head + ", \"seed\": 5 }",
            "{ " + Head + ", \"seed\": 5, \"save\": null }",
            "{ " + Head + ", \"seed\": 5, \"save\": \"three\" }",
            "{ " + Head + ", \"seed\": 5, \"save\": -1 }",
        ];
        foreach (string json in bad)
        {
            bool unreadable = false;
            try
            {
                Saved(json);
            }
            catch (InvalidDataException)
            {
                unreadable = true;
            }
            Check.That(unreadable, $"{json} cannot be read: it does not say, as whole numbers, which world and which save it is.");
        }
        SavedWorld both = Saved("{ " + Head + ", \"seed\": 5, \"save\": 3 }");
        Check.Equal((5, 3), (both.Seed, both.Save), "Saying both, it is read.");
    }

    [Test]
    public static void ASaveOfAnotherVersionOrOfNoWorldIsNotRead()
    {
        // A world opens only in the version of the game that began it (decision 0050): earlier and later are
        // both another version's, never taken for damaged.
        (string Json, bool Later)[] others =
        [
            ("""{ "format": 99, "seed": 1 }""", true),
            ("""{ "format": 1, "seed": 1, "save": 3, "begunWith": 3 }""", false),
            ($$"""{ "format": {{WorldJson.Format}}, "begunWith": {{Plan.GenVersion - 1}}, "seed": 1, "save": 3 }""", false),
            ($$"""{ "format": {{WorldJson.Format}}, "begunWith": {{Plan.GenVersion + 1}}, "seed": 1, "save": 3 }""", true),
            ($$"""{ "format": {{WorldJson.Format + 1}}, "begunWith": {{Plan.GenVersion}}, "seed": 1, "save": 3 }""", true),
            // Milestone 14's: its chunks had no timers (decision 0065).
            ($$"""{ "format": 2, "begunWith": {{Plan.GenVersion}}, "seed": 1, "save": 3 }""", false),
        ];
        foreach ((string json, bool later) in others)
        {
            bool? saidLater = null;
            try
            {
                Saved(json);
            }
            catch (AnotherVersionException e)
            {
                saidLater = e.Later;
            }
            Check.Equal<bool?>(later, saidLater, $"{json} is {(later ? "a later" : "an earlier")} version's: it is not read, and not taken for damaged.");
        }

        foreach (string json in new[] { $$"""{ "format": {{WorldJson.Format}}, "seed": 1, "save": 3 }""", """{ "seed": 1, "save": 3, "begunWith": 3 }""", $$"""{ {{Head}}, "clock": 4 }""" })
        {
            bool unreadable = false;
            try
            {
                Saved(json);
            }
            catch (InvalidDataException)
            {
                unreadable = true;
            }
            Check.That(unreadable, $"{json} does not say its format, the generation it was begun with, or which world it is: it cannot be read.");
        }
    }
}
