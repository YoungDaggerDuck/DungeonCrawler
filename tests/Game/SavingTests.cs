// Saving (engine guide §8.9, §11, §13 step 7; decisions 0024 and 0026). Save, load and play on equals playing
// straight through, by the session's hash, at several moments of a run that digs, places, fights, drops,
// picks up and goes far away and back. A new world is saved at once; a half-dug wall simply heals; a save
// torn or one that did not finish opens the save before it; a world that cannot be read is set aside and a
// new one begun; a save that cannot be written is tried again; a later game's world is refused and left alone.
//
// Shots in flight and struck tiles are not saved (decision 0024): the moments chosen to save at have none,
// and the test says so.

using System.Text;
using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class SavingTests
{
    const int TS = World.TS;

    // ---- A run to play straight through, and to save, load and play on ----

    /// <summary>How long the scripted run is, in ticks, and when it goes far away and comes back.</summary>
    const int RunTicks = 3300, GoFar = 1500, ComeBack = 2250;

    // Where the first roots of seed 1's first cave lie.
    static (int X, int Y)? firstRoots;

    /// <summary>
    /// One tick of the script: a player in seed 1's start room who walks about, digs, places, strikes and
    /// shoots, choosing every half second by a generator seeded from the tick alone, and writing every
    /// intent every tick, so that a session loaded midway is driven exactly as one played straight through.
    /// At GoFar it is stood far to the east, where the start room is put away, and at ComeBack brought home.
    /// </summary>
    public static void Script(GameSession s, int tick)
    {
        (int X, int Y) roots = firstRoots ??= new Plan(1).Room.Roots[0];
        Player player = s.Player;
        // (Hurt, but never felled: whoever falls leaves their bag where they fell, and there is no more script then.)
        player.Health = Math.Max(player.Health, 40);
        // Two creatures come for the player, so that there is a fight; and moss to plant, in the hotbar's fifth slot.
        if (tick == 1)
        {
            s.Mobs.Spawn(Creatures.Mossback, 4.5 * TS, -2.5 * TS);
            s.Mobs.Spawn(Creatures.Mossback, -4.5 * TS, 3.5 * TS);
            // And critters (decision 0074), which wander by the session's chance and are struck by nothing.
            s.Mobs.Spawn(Creatures.Bluebird, 2.5 * TS, 2.5 * TS);
            s.Mobs.Spawn(Creatures.Mudhop, -2.5 * TS, -1.5 * TS);
            s.Player.Bag.Add(Items.Moss, 30);
        }
        // Ten chunks east: the start room and every creature that came round it (30 to 44 tiles off) are put away.
        if (tick == GoFar) player.StandAt(10 * Chunk.Size * TS + 8, 3 * TS + 8);
        if (tick == ComeBack) player.StandAt(0.5 * TS, 0.5 * TS);
        // Something is planted there just before, to grow while nobody is near.
        if (tick == GoFar - 5) s.World.SetTile(TileLayer.Object, -1, 1, Tiles.MossSprout);
        var choice = new Mulberry32((uint)(tick / 30 * 7919 + 29));
        double moveX = choice.Below(3) - 1, moveY = choice.Below(3) - 1;
        // Near home, it does not stray more than a few tiles from where it started.
        if (tick < GoFar || tick >= ComeBack)
        {
            if (player.Body.X > 6 * TS) moveX = -1;
            if (player.Body.X < -6 * TS) moveX = 1;
            if (player.Body.Y > 5 * TS) moveY = -1;
            if (player.Body.Y < -5 * TS) moveY = 1;
        }
        double aimX = choice.Between(-36.0, 36.0), aimY = choice.Between(-36.0, 36.0);
        bool use = choice.Chance(0.7);
        int slot = choice.Chance(0.85) ? choice.Below(5) : choice.Below(Bag.Hotbar);
        // For a second and a half they are at the roots of the first cave (decision 0248), with the pick in the first slot.
        if (tick is >= 600 and < 690)
        {
            (int rx, int ry) = roots;
            if (tick == 600) player.StandAt((rx + 0.5) * TS, (ry + 0.5) * TS);
            (moveX, moveY, use, slot) = (0, 0, true, 0);
            (aimX, aimY) = ((rx + 0.5) * TS - player.Body.X, (ry + 0.5) * TS - player.Body.Y);
        }
        // And then at a wall beside them, where nobody is: where a fight drives them is no place to count on for that.
        if (tick is >= 690 and < 810)
        {
            (int rx, int ry) = roots;
            if (tick == 690)
            {
                player.StandAt((rx + 0.5) * TS, (ry + 0.5) * TS);
                s.World.SetTile(TileLayer.Wall, rx + 1, ry, Tiles.EarthWall);
            }
            (moveX, moveY, use, slot) = (0, 0, true, 0);
            (aimX, aimY) = ((rx + 1.5) * TS - player.Body.X, (ry + 0.5) * TS - player.Body.Y);
        }
        s.Input = new PlayerInput
        {
            MoveX = moveX, MoveY = moveY, AimX = player.Body.X + aimX, AimY = player.Body.Y + aimY,
            UseHeld = use, Slot = tick % 30 == 0 ? slot : null,
        };
    }

    static void Play(GameSession s, int from, int to)
    {
        for (int tick = from; tick < to; tick++)
        {
            Script(s, tick);
            s.Step();
        }
    }

    /// <summary>True at a moment a save keeps whole: no shot in flight and no tile struck, which are not saved.</summary>
    static bool Quiet(GameSession s) => s.Flight.All.Count == 0 && s.Digging.Count == 0;

    /// <summary>
    /// The game's tables with a spawn line that brings a stoneback or two anywhere at once, to a cap of two (one that lies there and leaves the script alone; what beasts are at in a fight is saved in MannerTests), and growths of
    /// seconds: so that the run sees creatures come of themselves and be let go (decisions 0062 and 0063), and what it
    /// cuts and plants grow and come back (decision 0065), which the game's own lines, with two minutes of calm in the
    /// first area and growths of minutes, would not show in 55 s.
    /// </summary>
    static readonly WorldTables Coming = WorldTables.Game with
    {
        Spawns = [new() { Creature = "stoneback", Biome = "", GroupMost = 2, OneIn = 1, Cap = 2 }],
        Growths =
        [
            new() { Tile = "root-stump", Becomes = "roots", After = 4, Within = 9 },
            new() { Tile = "stone-chips", Becomes = "loose-stones", After = 3, Within = 7 },
            new() { Tile = "moss-sprout", Becomes = "moss-clump", After = 2, Within = 6, On = ["earth-ground", "loam"] },
            new() { Tile = "moss-clump", Becomes = "glowcap", After = 3, Within = 8 },
        ],
    };

    [Test]
    public static void SavedLoadedAndPlayedOnIsPlayedStraightThrough()
    {
        // Straight through, noting the hash at every quiet moment, and what happened on the way.
        GameSession straight = NewGame.Start(1, tables: Coming);
        var hashes = new Dictionary<int, ulong>();
        int shotsLoosed = 0, wallsDug = 0, placed = 0, hits = 0, taken = 0, planted = 0, left = 0;
        straight.World.TileChanged += c =>
        {
            if (c.Before != Tiles.None && c.After == Tiles.None) wallsDug++;
            else if (c.After != Tiles.None) placed++;
            if (c.After == Tiles.MossSprout) planted++;
            if (c.After is Tiles.RootStump or Tiles.StoneChips) left++;
        };
        straight.Fighting.Landed += _ => hits++;
        straight.Sounds.Heard += sound => { if (sound.Name == "pickup") taken++; };
        for (int tick = 0; tick < RunTicks; tick++)
        {
            Script(straight, tick);
            int before = straight.Flight.All.Count;
            straight.Step();
            if (straight.Flight.All.Count > before) shotsLoosed++;
            if (Quiet(straight)) hashes[tick + 1] = straight.Hash();
        }
        ulong end = straight.Hash();
        Check.That(wallsDug > 0 && placed > 0 && hits > 0 && shotsLoosed > 0 && taken > 0,
            $"The run digs ({wallsDug}), places ({placed}), lands blows ({hits}), shoots ({shotsLoosed}) and takes up what drops ({taken}).");
        Check.That(straight.Keeping.PutAway > 0 && straight.Keeping.BroughtBack > 0, $"And goes far enough for the start room to be put away ({straight.Keeping.PutAway}) and brought back ({straight.Keeping.BroughtBack}).");
        Check.That(straight.Spawning.Came > 0 && straight.Spawning.LetGo > 0, $"Creatures come of themselves ({straight.Spawning.Came}) and are let go ({straight.Spawning.LetGo}).");
        Check.That(straight.Mobs.All.Count(m => m.Kind.Critter) == 2, "The two critters are in the world at the end, back home, put away and brought back with their chunks.");
        Check.That(planted > 0 && left > 0 && straight.Growth.Fired > 0 && straight.Growth.CaughtUp > 0,
            $"Moss is planted ({planted}), roots or stones are taken ({left}), and things grow ({straight.Growth.Fired} timers fired), some as their chunk came back ({straight.Growth.CaughtUp}).");
        int firedAfterALoad = 0;

        // Save at a quiet moment near home, two more, one far away with the start room put away, and one back home.
        int[] moments = [.. new[] { 300, 900, 1400, 1800, 2600 }.Select(at => hashes.Keys.Where(k => k >= at).Min())];
        foreach (int at in moments)
        {
            using var temp = new TempFolder("saving");
            var storage = new Storage(temp.Folder);
            OpenedWorld first = SavedGame.Begin(storage, 1, "w", tables: Coming);
            Play(first.Session, 0, at);
            Check.Equal(hashes[at], first.Session.Hash(), $"Up to tick {at}, a world being saved plays as one never saved.");
            SaveResult saved = first.Saving.SaveNow();
            Check.That(saved.Done, $"The save at tick {at} was written: {saved.Problem}");
            Check.That(first.Session.Flight.All.Count == 0 && first.Session.Digging.Count == 0, "At that moment nothing was in flight and no tile was struck: everything that decides what comes next was saved.");

            first.Dispose(); // the window closes
            using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2, Coming);
            Check.Equal("w", again.Name, "The world opened is the one saved.");
            Check.That(again.Notices.Count == 0, $"It opened with nothing to tell: {string.Join(" ", again.Notices)}");
            Check.Equal(hashes[at], again.Session.Hash(), $"Opened again, the world saved at tick {at} is the world played straight through to it: tiles, what is put away, player, creatures, drops, numbers, chance and clock.");
            // Timers the save kept in the chunks it opened with, due before the run ends: they fire after the opening.
            HashSet<(int, int, TileTimer)> kept = [.. again.Session.World.Chunks.SelectMany(c => c.Timers.ToArray().Where(t => t.Due <= RunTicks).Select(t => (c.Cx, c.Cy, t)))];
            Play(again.Session, at, RunTicks);
            Check.Equal(end, again.Session.Hash(), $"Saved at tick {at}, loaded and played on, it ends as the world played straight through.");
            firedAfterALoad += kept.Count(k => again.Session.World.GetChunk(k.Item1, k.Item2) is not { } c || !c.Timers.Contains(k.Item3));
        }
        Check.That(firedAfterALoad > 0, $"Timers kept by a save came due after the world was opened again ({firedAfterALoad}).");
    }

    [Test]
    public static void AHalfDugWallSimplyHealsWhenTheWorldIsOpenedAgain()
    {
        using var temp = new TempFolder("saving");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        GameSession s = first.Session;
        (int x, int y) = EarthNear(s.World);
        int harm = Items.Of(Items.WoodPick).Harm;
        Check.Equal(Strike.Hurt, s.Digging.Strike(x, y, harm), "A strike of the pick hurts the earth wall and does not break it.");
        Check.Equal(1, s.Digging.Count, "The struck wall is kept track of.");
        Check.That(first.Saving.SaveNow().Done, "The world is saved with the wall half dug.");
        first.Dispose();

        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        GameSession again = opened.Session;
        Check.Equal(0, again.Digging.Count, "Opened again, no tile is struck: struck health is never saved (engine guide §8.3).");
        Check.That(again.World.IsWall(x, y), "The wall stands.");
        int strikes = 0;
        while (again.World.IsWall(x, y) && strikes < 20)
        {
            again.Digging.Strike(x, y, harm);
            strikes++;
        }
        int whole = (int)Math.Ceiling(Tiles.Named("earth-wall")!.Health / (double)(harm - Tiles.Named("earth-wall")!.Threshold));
        Check.Equal(whole, strikes, "It takes as many strikes as a whole wall: it simply healed, as it would have in five seconds.");
    }

    // An earth wall within the pick's reach of the start.
    static (int X, int Y) EarthNear(World world)
    {
        ushort earth = Tiles.Named("earth-wall")!.Id;
        for (int r = 1; r < 8; r++)
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x++)
                    if (world.GetTile(TileLayer.Wall, x, y) == earth) return (x, y);
        throw new InvalidOperationException("Seed 1's start room has earth near the start.");
    }

    [Test]
    public static void ANewWorldIsSavedAtOnceAndOpensAsItWasBegun()
    {
        using var temp = new TempFolder("saving");
        var storage = new Storage(temp.Folder);
        OpenedWorld begun = SavedGame.Begin(storage, 7);
        Check.Equal("world-1", begun.Name, "A new world's folder is the first free name.");
        Check.That(begun.Notices.Count == 0, "Beginning it went as it should.");
        string folder = SavedGame.FolderOf(storage, begun.Name);
        Check.That(File.Exists(Path.Combine(folder, SavedGame.WorldFile)), "Its small state is saved at once.");
        string[] regionFiles = Directory.GetFiles(Path.Combine(folder, SavedGame.RegionsFolder), "r.*.bin");
        Check.That(regionFiles.Length >= 1, $"And its chunks, in region files: {string.Join(", ", regionFiles.Select(Path.GetFileName))}.");
        Check.Equal(4, regionFiles.Length, "The chunks round the start lie in the four regions that meet there.");
        Check.Equal("world-2", SavedGame.FreeName(storage), "The next new world takes the next name.");
        Check.That(SavedGame.Exists(storage, "world-1") && !SavedGame.Exists(storage, "world-2"), "A world saved is there, and one not begun is not.");

        ulong asBegun = begun.Session.Hash();
        begun.Dispose();
        OpenedWorld opened = SavedGame.Open(storage, "world-1", 3);
        Check.Equal(asBegun, opened.Session.Hash(), "Opened again before a tick is played, it is the world as begun.");
        Check.Equal(7, opened.Session.World.Seed, "Of its own seed, not the one a new world would have had.");
        Check.That(opened.Session.Player.Bag.CountOf(Items.Torch) == 8, "The player carries what a new player carries.");

        opened.Dispose();
        using (OpenedWorld second = SavedGame.Begin(storage, 8))
            Check.Equal("world-2", second.Name, "A second world has a folder of its own.");
        using (OpenedWorld last = SavedGame.Continue(storage, "world-1", 9))
            Check.Equal(("world-1", 7), (last.Name, last.Session.World.Seed), "Going on with the world played last opens it.");
        File.SetLastWriteTimeUtc(WorldFile(storage, "world-1"), DateTime.UtcNow.AddMinutes(1));
        using (OpenedWorld unsaid = SavedGame.Continue(storage, "", 9))
            Check.Equal(("world-1", 7), (unsaid.Name, unsaid.Session.World.Seed), "With none said to be last, the world saved most lately is gone on with, not a new one begun.");
        using (OpenedWorld gone = SavedGame.Continue(storage, "world-9", 9))
            Check.Equal("world-1", gone.Name, "So it is when the world said to be last is not there any more.");
        Check.That(!SavedGame.IsName("../x") && !SavedGame.IsName("") && !SavedGame.IsName(".hidden") && SavedGame.IsName("world-1"), "A world's name is a folder's name and nothing else.");
        using (OpenedWorld outside = SavedGame.Continue(storage, "../world-2", 9))
            Check.Equal("world-1", outside.Name, "A last world named with a path is not followed out of the worlds folder.");

        using var empty = new TempFolder("saving");
        using (OpenedWorld fresh = SavedGame.Continue(new Storage(empty.Folder), "", 9))
            Check.Equal(("world-1", 9), (fresh.Name, fresh.Session.World.Seed), "With no world at all, a new one is begun with the seed given.");
    }

    // ---- Far away and back ----

    // Walks the player in a line, a step a tick, saving every so often on a worker as the window would.
    static void Walk(GameSession s, Saving saving, double toX, double toY, double step, Action? everyTick = null)
    {
        double x = s.Player.Body.X, y = s.Player.Body.Y;
        double dx = toX - x, dy = toY - y, far = Math.Sqrt(dx * dx + dy * dy);
        int steps = (int)Math.Ceiling(far / step);
        for (int i = 1; i <= steps; i++)
        {
            s.Player.StandAt(x + dx * i / steps, y + dy * i / steps);
            s.Input = default;
            s.Step();
            if (i % 240 == 0)
            {
                // Four seconds of play are far more than a save takes; the test plays faster than that.
                while (saving.Busy) Thread.Sleep(1);
                saving.Begin();
            }
            saving.Poll();
            everyTick?.Invoke();
        }
    }

    [Test]
    public static void WhatIsPutAwayComesBackAsItWasLeft()
    {
        using var temp = new TempFolder("saving");
        var storage = new Storage(temp.Folder);
        OpenedWorld opened = SavedGame.Begin(storage, 1, "w");
        GameSession s = opened.Session;
        Saving saving = opened.Saving;
        var regions = (Regions)s.Keeping.Keeper;

        // A tunnel dug, a creature killed, and something dropped, all in the start room.
        (int x, int y) = EarthNear(s.World);
        s.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
        ushort[] startTiles = (ushort[])s.World.GetChunk(0, 0)!.Tiles(TileLayer.Wall).Clone();
        Mob penned = Beginning.Creature(s);
        s.Fighting.Land(penned, new Hit(1000, 0, 0, s.Player));
        for (int i = 0; i < 120; i++) s.Step();
        Check.That(!s.Mobs.All.Contains(penned), "The creature of the first cave is dead and gone.");
        Drop dropped = s.Drops.Spawn(Items.Moss, 3, penned.Body.X, penned.Body.Y);
        var droppedAt = (dropped.Id, dropped.Item, dropped.Count, dropped.Body.X, dropped.Body.Y);
        int mobsNear = s.Mobs.All.Count;

        int mostLoaded = 0, mostInMemory = 0;
        void Note()
        {
            mostLoaded = Math.Max(mostLoaded, s.World.ChunkCount);
            mostInMemory = Math.Max(mostInMemory, regions.InMemory);
        }
        Walk(s, saving, 12 * Chunk.Size * TS, 0.5 * TS, 6, Note);
        Check.That(s.World.GetChunk(0, 0) == null, "Far to the east, the start room has been put away.");
        int madeOut = s.Generation.Made;
        Check.That(saving.SaveNow().Done, "And saved.");
        Check.Equal(0, regions.InMemory, "Once written, nothing put away is kept in memory.");

        Walk(s, saving, 0.5 * TS, 0.5 * TS, 6, Note);
        for (int i = 0; i < 60; i++) s.Step();
        Check.Equal(madeOut, s.Generation.Made, "Coming home made no chunk again: each came back as it was saved.");
        Check.That(s.World.GetChunk(0, 0)!.Tiles(TileLayer.Wall).AsSpan().SequenceEqual(startTiles), "The start room's walls are as they were left.");
        Check.That(!s.World.IsWall(x, y), "The tunnel is still dug.");
        Check.That(!s.Mobs.All.Any(m => Beginning.Holds(s, m.Body)), "The creature killed is still dead: it was not put there again.");
        Drop? back = s.Drops.All.SingleOrDefault(d => d.Id == droppedAt.Id);
        Check.That(back != null && (back.Id, back.Item, back.Count, back.Body.X, back.Body.Y) == droppedAt, "The drop lies where it was dropped, as it was.");
        Check.Equal(mobsNear, s.Mobs.All.Count, "The creatures near home are all back, and none twice.");
        Check.That(mostLoaded <= (2 * Keeping.Loaded + 1) * (2 * Keeping.Loaded + 1), $"The world never held more than the ring kept loaded round the player ({mostLoaded} chunks).");
        Check.That(mostInMemory <= 60, $"What was put away and not yet written stayed bounded by the saves ({mostInMemory} chunks).");
        Check.That(saving.SaveNow().Done && regions.Unwritten == 0, "At the end everything is written.");
        opened.Dispose();
    }

    [Test]
    public static void WalkingFarMakesAndSavesWithoutAHitch()
    {
        using var temp = new TempFolder("saving");
        var storage = new Storage(temp.Folder);
        OpenedWorld opened = SavedGame.Begin(storage, 1, "w");
        GameSession s = opened.Session;
        Saving saving = opened.Saving;
        var regions = (Regions)s.Keeping.Keeper;

        // Forty chunks east and back, at a little faster than walking, saving every four seconds of play on a
        // worker. The test steps far faster than real time, so before each save it lets the last one finish, as
        // the four seconds would; that wait is not the main thread's work, and is not counted in a tick.
        var ticks = new List<double>();
        int mostReads = 0, mostLoaded = 0, mostInMemory = 0, mostComing = 0, mostMade = 0;
        double mostCopy = 0, mostWriting = 0;
        var watch = new System.Diagnostics.Stopwatch();
        void Leg(double toX)
        {
            double x0 = s.Player.Body.X, step = 1.5 * Player.Speed * GameSession.Tick;
            int steps = (int)Math.Ceiling(Math.Abs(toX - x0) / step);
            for (int i = 1; i <= steps; i++)
            {
                if (i % 240 == 0)
                    while (saving.Busy) Thread.Sleep(1);
                int readsBefore = regions.Reads, comingBefore = s.Keeping.BroughtBack, madeBefore = s.Generation.Made;
                watch.Restart();
                s.Player.StandAt(x0 + (toX - x0) * i / steps, 0.5 * TS);
                s.Input = default;
                s.Step();
                if (i % 240 == 0 && saving.Begin()) mostCopy = Math.Max(mostCopy, saving.CopySeconds);
                if (saving.Poll() is { } done) mostWriting = Math.Max(mostWriting, done.Seconds);
                ticks.Add(watch.Elapsed.TotalMilliseconds);
                mostReads = Math.Max(mostReads, regions.Reads - readsBefore);
                mostComing = Math.Max(mostComing, s.Keeping.BroughtBack - comingBefore);
                mostMade = Math.Max(mostMade, s.Generation.Made - madeBefore);
                mostLoaded = Math.Max(mostLoaded, s.World.ChunkCount);
                mostInMemory = Math.Max(mostInMemory, regions.InMemory);
            }
        }
        Leg(40 * Chunk.Size * TS);
        SaveResult outward = saving.SaveNow();
        Check.That(outward.Done && saving.Done >= 20, $"The world was saved as it went ({saving.Done} saves) and at the far end: {outward.Problem}");

        // The game is closed there and opened again: no region file is known, and each is read from the disk
        // as the way home comes into it, a chunk at a time.
        opened.Dispose();
        opened = SavedGame.Open(storage, "w", 2);
        (s, saving) = (opened.Session, opened.Saving);
        regions = (Regions)s.Keeping.Keeper;
        int readAtOpening = regions.Reads, madeOut = s.Generation.Made;
        Leg(0.5 * TS);
        SaveResult last = saving.SaveNow();
        Check.That(last.Done, $"And on coming home: {last.Problem}");
        Check.That(regions.Reads > readAtOpening, $"Coming home, region files were read from the disk as they were wanted ({regions.Reads - readAtOpening} of them).");
        Check.Equal(madeOut, s.Generation.Made, "Coming home made nothing: every chunk came back from its region file.");
        Check.That(s.Keeping.BroughtBack >= 200, $"What came back was brought back ({s.Keeping.BroughtBack} chunks).");
        opened.Dispose();

        ticks.Sort();
        double mean = ticks.Average(), p99 = ticks[(int)(ticks.Count * 0.99)], most = ticks[^1];
        Console.WriteLine($"  walking far: {ticks.Count} ticks, mean {mean:0.000} ms, 99% {p99:0.00} ms, most {most:0.00} ms; copying for a save {mostCopy * 1000:0.00} ms at most, writing one {mostWriting * 1000:0.0} ms at most on the worker; {mostReads} region reads in a tick at most; {mostLoaded} chunks loaded, {mostInMemory} kept in memory at most");
        // The work is counted, which does not flake; the time has bounds far above what it takes, for a slow machine.
        Check.That(mostReads <= 1, $"No tick read more than one region file from the disk ({mostReads}).");
        int ring = (2 * Generation.AtOnce + 1) * (2 * Generation.AtOnce + 1);
        Check.That(mostComing + mostMade <= ring + Generation.PerTick, $"No tick made or brought back more than the chunks next to the player and {Generation.PerTick} more ({mostMade} made, {mostComing} brought back at most).");
        Check.That(mostLoaded <= (2 * Keeping.Loaded + 1) * (2 * Keeping.Loaded + 1), $"The world held the ring round the player and no more ({mostLoaded} chunks).");
        Check.That(mostInMemory <= 60, $"What was put away and not yet written stayed bounded by the saves ({mostInMemory} chunks).");
        Check.That(mostWriting < Saving.Every / 4, $"A save is written on the worker long before the next is due ({mostWriting * 1000:0.0} ms).");
        Check.That(mostCopy < 0.05, $"Copying what changed for a save takes the main thread a moment ({mostCopy * 1000:0.00} ms).");
        Check.That(mean < 3, $"A tick takes {mean:0.000} ms on the mean while walking far and saving.");
        Check.That(p99 < 25, $"And 99 ticks in 100 take under 25 ms ({p99:0.00} ms): walking far has no hitch.");
    }

    // ---- When a save cannot be read, or written ----

    static string WorldFile(Storage storage, string name) => Path.Combine(SavedGame.FolderOf(storage, name), SavedGame.WorldFile);

    // A world begun, played a little, saved; then changed and saved again. The hash at the first save comes back.
    static (Storage Storage, ulong AtFirst, ulong AtSecond, GameSession Session) TwoSaves(TempFolder temp)
    {
        var storage = new Storage(temp.Folder);
        OpenedWorld w = SavedGame.Begin(storage, 1, "w");
        GameSession s = w.Session;
        for (int i = 0; i < 120; i++) s.Step();
        (int x, int y) = EarthNear(s.World);
        s.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
        Check.That(w.Saving.SaveNow().Done, "The first save is written.");
        ulong atFirst = s.Hash();
        s.World.SetTile(TileLayer.Wall, x + 1, y, Tiles.None);
        s.World.SetTile(TileLayer.Object, -2, -2, Tiles.Torch);
        for (int i = 0; i < 120; i++) s.Step();
        Check.That(w.Saving.SaveNow().Done, "The second save is written.");
        ulong atSecond = s.Hash();
        w.Dispose();
        return (storage, atFirst, atSecond, s);
    }

    [Test]
    public static void ASaveTornOpensTheSaveBeforeIt()
    {
        using var temp = new TempFolder("saving");
        (Storage storage, ulong atFirst, ulong atSecond, _) = TwoSaves(temp);
        using (OpenedWorld whole = SavedGame.Open(storage, "w", 2))
            Check.Equal(atSecond, whole.Session.Hash(), "Whole, the last save opens as it was saved.");

        File.WriteAllText(WorldFile(storage, "w"), "{ \"format\": 2, \"se");
        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        Check.Equal("w", opened.Name, "A world whose last save is torn still opens.");
        Check.Equal(atFirst, opened.Session.Hash(), "As it was at the save before: its region files are the copies kept with that save.");
        Check.That(opened.Notices.Any(n => n.Contains("the save before it was opened", StringComparison.Ordinal)), $"And the player is told: {string.Join(" | ", opened.Notices)}");
        Check.That(opened.Details.Any(d => d.Contains("world.json could not be read", StringComparison.Ordinal)), $"And why, in full, for the console: {string.Join(" | ", opened.Details)}");
        Check.That(Directory.GetFiles(SavedGame.FolderOf(storage, "w"), "world.json.unreadable-*").Length == 1, "The torn file was set aside.");
    }

    [Test]
    public static void ASaveThatDidNotFinishIsNotTrusted()
    {
        using var temp = new TempFolder("saving");
        (Storage storage, ulong atFirst, _, _) = TwoSaves(temp);
        // As if the game stopped after the second save wrote its region files and before world.json was moved
        // into place: world.json is still the first save's.
        string file = WorldFile(storage, "w");
        File.Copy(file + Storage.Backup, file, overwrite: true);
        File.Delete(file + Storage.Backup);

        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        Check.Equal(atFirst, opened.Session.Hash(), "The world opens as the first save left it: the region files the second wrote are not trusted.");
        Check.That(opened.Notices.Any(n => n.Contains("did not finish, so the world is as it was saved before it", StringComparison.Ordinal)), $"The player is told the last save did not finish: {string.Join(" | ", opened.Notices)}");
        Check.That(opened.Details.Any(d => d.Contains("did not finish", StringComparison.Ordinal) && d.Contains("set aside", StringComparison.Ordinal)), $"And, for the console, which files were set aside: {string.Join(" | ", opened.Details)}");
        string regions = Path.Combine(SavedGame.FolderOf(storage, "w"), SavedGame.RegionsFolder);
        Check.That(Directory.GetFiles(regions, "r.*.bin").Where(f => f.EndsWith(".bin", StringComparison.Ordinal)).All(f => RegionFile.Peek(f)!.Value.Save <= 2),
            "Every region file left in place belongs with world.json's save or one before it.");
    }

    [Test]
    public static void AWorldThatCannotBeReadIsSetAsideAndANewOneBegun()
    {
        using var temp = new TempFolder("saving");
        (Storage storage, _, _, _) = TwoSaves(temp);
        string file = WorldFile(storage, "w");
        File.WriteAllText(file, "torn");
        File.WriteAllText(file + Storage.Backup, "");
        string[] regionsBefore = Directory.GetFiles(Path.Combine(SavedGame.FolderOf(storage, "w"), SavedGame.RegionsFolder));

        using OpenedWorld opened = SavedGame.Open(storage, "w", 5);
        Check.Equal("world-1", opened.Name, "A new world is begun in a folder of its own.");
        Check.Equal(5, opened.Session.World.Seed, "Of the seed a new world was to have.");
        Check.That(opened.Notices.Count == 1 && opened.Notices[0].Contains("could not be read", StringComparison.Ordinal) && opened.Notices[0].Contains("set aside", StringComparison.Ordinal),
            $"The player is told, and that what could not be read was set aside: {string.Join(" | ", opened.Notices)}");
        Check.That(opened.Notices[0].Length < 160, $"In a sentence or two that fit the screen ({opened.Notices[0].Length} letters).");
        Check.That(opened.Details.Count == 1 && opened.Details[0].Contains("could not be read either", StringComparison.Ordinal), $"The reasons are kept for the console: {string.Join(" | ", opened.Details)}");
        Check.Equal(2, Directory.GetFiles(SavedGame.FolderOf(storage, "w"), "world.json*.unreadable-*").Length, "Both the save and its copy were set aside.");
        Check.That(regionsBefore.All(File.Exists), "The old world's region files are left as they were.");
        Check.That(!File.Exists(file), "And nothing new was written in its place.");
    }

    [Test]
    public static void PartOfTheWorldThatCannotBeReadIsMadeAgainAndSaid()
    {
        using var temp = new TempFolder("saving");
        (Storage storage, _, _, _) = TwoSaves(temp);
        string region = Path.Combine(SavedGame.FolderOf(storage, "w"), SavedGame.RegionsFolder, RegionFile.NameOf(0, 0));
        File.WriteAllBytes(region, [1, 2, 3]);
        File.WriteAllBytes(region + Storage.Backup, []);

        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        Check.Equal("w", opened.Name, "The world opens.");
        Check.That(opened.Notices.Any(n => n.Contains("Part of the world could not be read", StringComparison.Ordinal)), $"The player is told part of it could not be read: {string.Join(" | ", opened.Notices)}");
        var plan = new Plan(1);
        Chunk start = opened.Session.World.GetChunk(0, 0)!;
        Check.That(start.Tiles(TileLayer.Wall).AsSpan().SequenceEqual(ChunkGen.Make(plan, 0, 0).Tiles(TileLayer.Wall)), "What it held is made again from the seed.");
    }

    [Test]
    public static void ASaveThatCannotBeWrittenIsTriedAgain()
    {
        using var temp = new TempFolder("saving");
        var storage = new Storage(temp.Folder);
        // A file where the world's region files should go: the file system refuses to make the folder.
        string blocker = Path.Combine(SavedGame.FolderOf(storage, "w"), SavedGame.RegionsFolder);
        Directory.CreateDirectory(Path.GetDirectoryName(blocker)!);
        File.WriteAllText(blocker, "in the way");

        OpenedWorld w = SavedGame.Begin(storage, 1, "w");
        Check.That(w.Notices.Any(n => n.Contains("could not be saved", StringComparison.Ordinal)), $"A new world that cannot be saved says so: {string.Join(" | ", w.Notices)}");
        Check.That(!File.Exists(WorldFile(storage, "w")), "And no small state was written without its chunks.");
        for (int i = 0; i < 60; i++) w.Session.Step();
        Check.That(w.Saving.Begin(), "A save can be begun again.");
        while (w.Saving.Busy) Thread.Sleep(1);
        Check.That(w.Saving.Poll() is { Done: false }, "It fails again while the way is blocked.");
        Check.That(w.Saving.Regions.Problems.Any(p => p.Contains("tried again", StringComparison.Ordinal)), "And the player is told it will be tried again.");
        Check.That(w.Saving.Regions.Details.Any(d => d.Contains(SavedGame.RegionsFolder, StringComparison.Ordinal) || d.Length > 60), $"With the file system's words for the console: {string.Join(" | ", w.Saving.Regions.Details)}");

        File.Delete(blocker);
        Check.That(w.Saving.SaveNow().Done, "With the way clear, the next save is written.");
        ulong written = w.Session.Hash();
        w.Dispose();
        using OpenedWorld again = SavedGame.Open(storage, "w", 2);
        Check.Equal(written, again.Session.Hash(), "And holds everything, the chunks the failed saves did not write among it.");
    }

    [Test]
    public static void AWorldOfALaterGameIsRefusedAndLeftAsItIs()
    {
        using var temp = new TempFolder("saving");
        var storage = new Storage(temp.Folder);
        string file = WorldFile(storage, "later");
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        const string later = """{ "format": 99, "seed": 4 }""";
        File.WriteAllText(file, later);

        string? said = null;
        try
        {
            SavedGame.Open(storage, "later", 6).Dispose();
        }
        catch (WorldUnavailableException e)
        {
            said = e.Message;
        }
        Check.Equal(SavedGame.AnotherVersion("later", later: true), said, "A world of a later game is not opened, and the player is told why (decision 0050).");
        Check.Equal(later, File.ReadAllText(file), "The later world is left exactly as it was.");
        Check.Equal(0, Directory.GetFiles(SavedGame.FolderOf(storage, "later"), "*.unreadable-*").Length, "Nothing of it was set aside.");
        Check.That(!Directory.Exists(SavedGame.FolderOf(storage, "world-1")), "No new world was begun beside it.");
    }

    [Test]
    public static void ASaveWithOnlySomeFieldsOpensWithWhatItHas()
    {
        using var temp = new TempFolder("saving");
        var storage = new Storage(temp.Folder);
        string file = WorldFile(storage, "sparse");
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        File.WriteAllText(file, $$"""{ "format": {{WorldJson.Format}}, "begunWith": {{Plan.GenVersion}}, "seed": 1, "save": 1, "player": { "slots": [ { "slot": 0, "item": "torch", "count": 5 } ] } }""");

        using OpenedWorld opened = SavedGame.Open(storage, "sparse", 2);
        GameSession s = opened.Session;
        Check.Equal("sparse", opened.Name, "A save with only some of the fields, of this version, opens.");
        Check.That(opened.Notices.Count == 0, $"With nothing to tell: what it lacked has its defaults. {string.Join(" | ", opened.Notices)}");
        Check.Equal(new ItemStack(Items.Torch, 5), s.Player.Bag[0], "What it had is there.");
        Check.That(s.World.GetChunk(0, 0) != null && s.World.ChunkCount == (2 * Generation.Around + 1) * (2 * Generation.Around + 1), $"The world round the player is made before the first tick ({s.World.ChunkCount} chunks).");
        s.Step();
        Check.That(opened.Saving.SaveNow().Done && File.ReadAllText(file).Contains("\"nextShot\"", StringComparison.Ordinal), "Saved again, it is written with every field of today.");
    }

    [Test]
    public static void OnlyCreaturesNearThePlayerAreStepped()
    {
        GameSession s = NewGame.Start(1);
        Check.That(s.Keeping.IsActive(s.Player.Body.X, s.Player.Body.Y), "Where the player stands is stepped.");
        Check.That(s.Keeping.IsActive(s.Player.Body.X + Keeping.Active * Chunk.Size * TS, s.Player.Body.Y), $"So is {Keeping.Active} chunks away.");
        Check.That(!s.Keeping.IsActive(s.Player.Body.X + (Keeping.Active + 1) * Chunk.Size * TS, s.Player.Body.Y), $"And not {Keeping.Active + 1}.");

        // A creature in a chunk still loaded, but beyond the active area, stands as it was.
        Mob near = s.Mobs.Spawn(Creatures.Mossback, 2.5 * TS, 2.5 * TS);
        s.Player.StandAt((Keeping.Active + 0.5) * Chunk.Size * TS + 8, 8);
        s.Step();
        Mob far = s.Mobs.Spawn(Creatures.Mossback, -0.5 * Chunk.Size * TS, 0.5 * TS);
        double farTime = far.StateTime, nearTime = near.StateTime;
        for (int i = 0; i < 30; i++) s.Step();
        Check.That(s.World.ChunkAt(-8, 8) != null, "The far creature's chunk is still in the world.");
        Check.Equal(farTime, far.StateTime, "And it, a chunk past those that are stepped, has not been stepped.");
        Check.That(near.StateTime > nearTime, "While one in the last of them has.");
    }
}
