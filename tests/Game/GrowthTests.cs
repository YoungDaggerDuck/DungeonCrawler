// Time written down (decision 0065): what changes with time keeps, in its chunk, the tick it is due, and changes on that
// tick near the player, or as its chunk comes back, exactly the same. These tests play hand-made worlds by test
// tables of their own, with growths of seconds, so that what is tested is the system and not the owner's numbers:
// a thing changes on the tick it is due and not before, within its line's range; a chain long overdue fires in order
// at once, each due counted from the last; a timer goes when its tile is changed by anything else; what a chunk does
// as it comes back is bounded by what is in it; a table that will not do is refused; and a chunk that comes back is up
// to date before anything acts in it.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GrowthTests
{
    const int TS = World.TS;

    // A room of earth: the player at '@', stones to be laid at 'o''s neighbours by the tests.
    static readonly TextMap Room = new(
        "################",
        "#..............#",
        "#.@............#",
        "#..............#",
        "#..............#",
        "################");

    static WorldTables With(params GrowthRule[] lines) => WorldTables.Game with { Growths = lines };

    static GrowthRule Line(string tile, string becomes, double after, double within) => new() { Tile = tile, Becomes = becomes, After = after, Within = within };

    static Chunk ChunkOf(Play play, int x, int y) => play.World.ChunkAt(x, y)!;

    static TileTimer? TimerOf(Play play, int x, int y, TileLayer layer = TileLayer.Object) =>
        ChunkOf(play, x, y).TimerAt(Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1)), layer);

    static ushort ObjectAt(Play play, int x, int y) => play.World.GetTile(TileLayer.Object, x, y);

    // Stands the player ten chunks east of the room, where there is no world, and steps until the room is put away.
    static void GoFar(Play play)
    {
        play.Stand(10 * Chunk.Size + 0.5, 2.5).Step(GameSession.Tick);
        Check.That(play.World.GetChunk(0, 0) == null, "Far away, the room's chunk is put away.");
    }

    [Test]
    public static void AThingChangesOnTheTickItIsDueAndNotBefore()
    {
        Play play = new Play(Room, tables: With(Line("loose-stones", "roots", 10, 20))).Step(1);
        GrowthLine line = play.Session.GrowthRules.For(Tiles.LooseStones)!;
        Check.Equal((600L, 600L), (line.AfterTicks, line.SpanTicks), "Ten to twenty seconds are 600 ticks and 600 more.");

        long laid = play.Session.TickNo;
        play.World.SetTile(TileLayer.Object, 5, 2, Tiles.LooseStones);
        TileTimer timer = TimerOf(play, 5, 2) ?? throw new InvalidOperationException("Laid, the stones have a timer.");
        Check.That(timer.Due - laid is >= 600 and <= 1200, $"They are due 10 to 20 s after they were laid: {timer.Due - laid} ticks.");
        Check.Equal(laid + line.Ticks(timer.Lot), timer.Due, "Their due tick is the tick they were laid and what their lot gives.");
        while (play.Session.TickNo < timer.Due - 1) play.Session.Step();
        Check.Equal(Tiles.LooseStones, ObjectAt(play, 5, 2), "The tick before they are due, they are stones still.");
        play.Session.Step();
        Check.Equal(Tiles.Roots, ObjectAt(play, 5, 2), "On the tick they are due, they are roots.");
        Check.That(TimerOf(play, 5, 2) == null && play.Session.Growth.Fired == 1, "Roots have no line here: nothing more is timed, and one timer fired.");

        // Drawn again and again, the times fall all over the line's range, and never outside it.
        var times = new List<long>();
        for (int i = 0; i < 400; i++)
        {
            play.World.SetTile(TileLayer.Object, 7, 3, Tiles.LooseStones);
            times.Add(TimerOf(play, 7, 3)!.Value.Due - play.Session.TickNo);
            play.World.SetTile(TileLayer.Object, 7, 3, Tiles.None);
        }
        Check.That(times.All(t => t is >= 600 and <= 1200), "Every time is within the line's range.");
        Check.That(times.Min() < 630 && times.Max() > 1170 && times.Distinct().Count() > 300,
            $"And they are spread over it, from {times.Min()} to {times.Max()} ticks, {times.Distinct().Count()} of 400 different.");
        Check.That(TimerOf(play, 7, 3) == null, "Taken away, the stones' timer goes with them.");
    }

    [Test]
    public static void ALongOverdueChainFiresInOrderInOneStep()
    {
        WorldTables chain = With(Line("loose-stones", "roots", 10, 10), Line("roots", "glowcap", 20, 20), Line("glowcap", "torch", 1000, 1000));
        ulong[] ends = new ulong[2];
        foreach (bool away in new[] { true, false })
        {
            Play play = new Play(Room, tables: chain).Step(1);
            // Three tiles laid half a second apart, the later ones further west: by when they are due, not by place.
            long first = play.Session.TickNo;
            (int X, int Y)[] laid = [(12, 2), (8, 2), (4, 4)];
            foreach (var (x, y) in laid)
            {
                play.World.SetTile(TileLayer.Object, x, y, Tiles.LooseStones);
                play.Step(0.5);
            }
            if (away) GoFar(play);
            play.Step(50);
            var changes = new List<(long Tick, int X, int Y, ushort After)>();
            play.World.TileChanged += c => changes.Add((play.Session.TickNo, c.X, c.Y, c.After));
            if (away)
            {
                play.Stand(2.5, 2.5).Step(GameSession.Tick);
                Check.That(play.World.GetChunk(0, 0) != null, "Home again, the room's chunk is back.");
                long back = play.Session.TickNo;
                Check.That(changes.Count == 6 && changes.All(c => c.Tick == back), $"As it comes back, its six firings are done in one tick: {changes.Count}.");
                (int X, int Y, ushort After)[] order =
                [
                    (12, 2, Tiles.Roots), (8, 2, Tiles.Roots), (4, 4, Tiles.Roots),
                    (12, 2, Tiles.Glowcap), (8, 2, Tiles.Glowcap), (4, 4, Tiles.Glowcap),
                ];
                Check.That(changes.Select(c => (c.X, c.Y, c.After)).SequenceEqual(order), "In the order they came due, each stones before any roots.");
                Check.Equal(6, play.Session.Growth.CaughtUp, "Two of each chain's three lines fired as it came back.");
            }
            for (int i = 0; i < laid.Length; i++)
            {
                TileTimer timer = TimerOf(play, laid[i].X, laid[i].Y) ?? throw new InvalidOperationException("A glowcap here is timed.");
                Check.Equal(first + 30 * i + 600 + 1200 + 60000, timer.Due,
                    $"The glowcap at {laid[i]} is due 1,000 s after it grew, which was 20 s after the roots grew, 10 s after the stones were laid: counted from each due tick, not from now.");
            }
            ends[away ? 0 : 1] = play.World.GetChunk(0, 0)!.Hash();
        }
        Check.Equal(ends[1], ends[0], "The room that was away is, tile for tile and timer for timer, the room that stayed near.");
    }

    [Test]
    public static void ATimerGoesWhenItsTileIsChangedByAnythingElse()
    {
        Play play = new Play(Room, tables: With(Line("loose-stones", "roots", 10, 20), Line("torch", "glowcap", 10, 20))).Step(1);
        World world = play.World;

        world.SetTile(TileLayer.Object, 5, 2, Tiles.LooseStones);
        TileTimer stones = TimerOf(play, 5, 2)!.Value;
        world.SetTile(TileLayer.Object, 5, 2, Tiles.LooseStones, state: 3);
        world.SetTile(TileLayer.Ground, 5, 2, Tiles.StoneGround);
        world.SetTile(TileLayer.Object, 6, 2, Tiles.Roots);
        Check.Equal<TileTimer?>(stones, TimerOf(play, 5, 2), "A change of the tile's state alone, of another layer or of another tile leaves its timer as it was.");
        world.SetTile(TileLayer.Object, 5, 2, Tiles.Roots);
        Check.That(TimerOf(play, 5, 2) == null, "Set to roots, which have no line, the stones' timer goes.");
        world.SetTile(TileLayer.Object, 5, 2, Tiles.LooseStones);
        TileTimer again = TimerOf(play, 5, 2)!.Value;
        Check.That(again.Lot != stones.Lot, "Laid again, they are given a new lot.");

        // Taken up by hand: the timer goes with them.
        Check.Equal(Strike.Broke, play.Session.Digging.Strike(5, 2, 2), "Bare hands take up loose stones at a stroke.");
        Check.That(ObjectAt(play, 5, 2) == Tiles.StoneChips && TimerOf(play, 5, 2) == null, "Taken, the stones leave chips, which have no line here, and their timer is gone.");

        // Placed by the player, taken, and placed again: each placing is given a lot of its own.
        play.Give(Items.Torch, 2).Hold(Items.Torch).PointAt(3, 2).Use().Step(0.1).Use(false).Step(0.1);
        TileTimer placed = TimerOf(play, 3, 2) ?? throw new InvalidOperationException("A torch placed is timed.");
        Check.Equal(Strike.Broke, play.Session.Digging.Strike(3, 2, 2), "A torch is taken up at a stroke.");
        Check.That(TimerOf(play, 3, 2) == null, "And its timer goes with it.");
        play.Use().Step(0.1).Use(false);
        TileTimer replaced = TimerOf(play, 3, 2) ?? throw new InvalidOperationException("Placed again, it is timed again.");
        Check.That(replaced.Lot != placed.Lot, "Placed again, it has a new lot.");

        // Nothing fires on a due that went with its tile: only the torch placed again may have come due by then.
        int fired = play.Session.Growth.Fired;
        while (play.Session.TickNo < Math.Max(Math.Max(stones.Due, again.Due), placed.Due)) play.Session.Step();
        Check.Equal(fired + (replaced.Due <= play.Session.TickNo ? 1 : 0), play.Session.Growth.Fired, "Nothing fires on the due of a timer that went with its tile.");
        Check.That(play.StepUntil(() => ObjectAt(play, 3, 2) == Tiles.Glowcap, 25), "The torch placed again grows on its own time.");
    }

    [Test]
    public static void CatchingUpIsBoundedByWhatIsPlanted()
    {
        Play play = new Play(Room, tables: With(Line("loose-stones", "roots", 5, 15), Line("roots", "glowcap", 5, 15), Line("glowcap", "torch", 5, 15))).Step(1);
        int timers = 0;
        for (int y = 1; y <= 4; y++)
            for (int x = 4; x <= 14; x++, timers++)
                play.World.SetTile(TileLayer.Object, x, y, Tiles.LooseStones);
        Check.Equal(timers, ChunkOf(play, 4, 1).Timers.Length, $"{timers} tiles are timed.");
        GoFar(play);
        int fired = play.Session.Growth.Fired;
        play.Step(120);
        Check.Equal(fired, play.Session.Growth.Fired, "While the room is away, nothing of it fires: it costs nothing.");
        play.Stand(2.5, 2.5).Step(GameSession.Tick);
        int caught = play.Session.Growth.CaughtUp;
        Check.That(caught <= timers * GrowthRules.LongestChain, $"As it comes back it fires {caught}, at most its timers times the longest chain ({timers} × {GrowthRules.LongestChain}).");
        Check.Equal(timers * 3, caught, "Here each of its timers fired its whole chain of three.");
        Check.That(ChunkOf(play, 4, 1).Timers.Length == 0, "And nothing is left to come due.");
        fired = play.Session.Growth.Fired;
        play.Step(30);
        Check.Equal(fired, play.Session.Growth.Fired, "A room with nothing due costs nothing more.");
    }

    // The boundary of catching up (decision 0065; review 1, S1 and N5). Stones become roots exactly a minute after they are
    // laid. A pick held towards them strikes on the tick before they are due, on it, and on the tick after: near, and on
    // the tick a /go brings their chunk back. Near, the strike comes before the tick's growth, so it strikes stones on
    // the due tick itself and roots only after; away must strike the same. And a chunk brought back between ticks, as a
    // world opens, is caught up through the tick just played, as a chunk that stayed would be.
    [Test]
    public static void ACatchUpStopsWhereNearPlayWouldHaveStopped()
    {
        WorldTables minute = With(Line("loose-stones", "roots", 60, 60));
        foreach (int after in new[] { -1, 0, 1 })
        {
            var struck = new Dictionary<string, ushort>();
            foreach (string how in new[] { "near", "/go start" })
            {
                Play play = new Play(Room, tables: minute).Give(Items.WoodPick).Hold(Items.WoodPick).Step(0.2);
                play.World.SetTile(TileLayer.Object, 3, 2, Tiles.LooseStones);
                long due = TimerOf(play, 3, 2)!.Value.Due;
                if (how != "near") GoFar(play);
                while (play.Session.TickNo < due + after - 1) play.Session.Step();
                var broken = new List<ushort>();
                play.World.TileChanged += c =>
                {
                    if (c.Layer == TileLayer.Object && c.Before != Tiles.None && c.After == (Tiles.Named(Tiles.Of(c.Before).Leaves)?.Id ?? Tiles.None)) broken.Add(c.Before);
                };
                play.PointAt(3, 2).Use();
                if (how == "near") play.Step(GameSession.Tick);
                else Check.That(play.Command("/go start").Kind == NoteKind.Reply, "The player goes home.");
                Check.Equal(due + after, play.Session.TickNo, $"{how}: the strike is on the tick {after} from the due tick.");
                Check.Equal(1, broken.Count, $"{how}, {after} from the due tick: the pick strikes once.");
                struck[how] = broken[0];
            }
            ushort expected = after < 1 ? Tiles.LooseStones : Tiles.Roots;
            Check.That(struck.Values.All(k => k == expected),
                $"{after} ticks from the due tick, near and on coming back alike, the pick strikes {Tiles.Of(expected).Name}: near {Tiles.Of(struck["near"]).Name}, back {Tiles.Of(struck["/go start"]).Name}.");
        }

        // Between ticks: brought back after the due tick has been played, the stones are roots, as near.
        foreach (string how in new[] { "near", "away" })
        {
            Play play = new Play(Room, tables: minute).Step(0.2);
            play.World.SetTile(TileLayer.Object, 3, 2, Tiles.LooseStones);
            long due = TimerOf(play, 3, 2)!.Value.Due;
            if (how == "away") GoFar(play);
            while (play.Session.TickNo < due) play.Session.Step();
            if (how == "away") Check.Equal(Brought.Back, play.Session.Keeping.BringBack(0, 0), "Between ticks, the room's chunk is brought back.");
            Check.Equal(Tiles.Roots, ObjectAt(play, 3, 2), $"{how}: once the due tick has been played, the stones are roots.");
        }
    }

    // The other half of catching up between ticks (review 2, B): a world opened whose save does not hold the chunks round
    // the player makes them as it opens (SavedGame, Generation.EnsureAround), after the tick is set. One of them, brought
    // back from its region file, holds stones due before the saved tick: they are roots before the first tick is played,
    // as a chunk that had stayed would be (GameSession.Resume tells Growth the tick just played).
    [Test]
    public static void AWorldOpenedCatchesUpTheChunksItBringsRoundThePlayer()
    {
        WorldTables tenSeconds = With(Line("loose-stones", "roots", 10, 10));
        using var temp = new TempFolder("growth");
        var storage = new Storage(temp.Folder);
        (int X, int Y) at;
        long due;
        (int Cx, int Cy) home;
        using (OpenedWorld begun = SavedGame.Begin(storage, 1, "w", tables: tenSeconds))
        {
            GameSession s = begun.Session;
            home = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
            Chunk next = s.World.GetChunk(home.Cx + 1, home.Cy)!;
            at = Enumerable.Range(0, Chunk.Area).Select(i => (X: next.TileX + i % Chunk.Size, Y: next.TileY + i / Chunk.Size))
                .First(p => s.World.IsOpen(p.X, p.Y) && s.World.GetTile(TileLayer.Object, p.X, p.Y) == Tiles.None);
            s.World.SetTile(TileLayer.Object, at.X, at.Y, Tiles.LooseStones);
            due = next.TimerAt(Chunk.Index(at.X & (Chunk.Size - 1), at.Y & (Chunk.Size - 1)), TileLayer.Object)!.Value.Due;
            Check.That(begun.Saving.SaveNow().Done, "The world is saved with the stones timed, not yet due.");
        }
        // As if saved later, with only the player's own chunk in the world: the stones are overdue in their file.
        string file = Path.Combine(SavedGame.FolderOf(storage, "w"), SavedGame.WorldFile);
        var json = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file))!.AsObject();
        json["tick"] = due + 30;
        json["loaded"] = new System.Text.Json.Nodes.JsonArray(new System.Text.Json.Nodes.JsonObject { ["x"] = home.Cx, ["y"] = home.Cy });
        File.WriteAllText(file, json.ToJsonString());

        using OpenedWorld opened = SavedGame.Open(storage, "w", 2, tenSeconds);
        GameSession again = opened.Session;
        Check.Equal(due + 30, again.TickNo, "It opens on the tick it says, before any tick is played.");
        Check.That(again.World.GetChunk(home.Cx + 1, home.Cy) != null, "The chunk beside the player's was brought back as the world opened.");
        Check.Equal(Tiles.Roots, again.World.GetTile(TileLayer.Object, at.X, at.Y), "Before the first tick, the stones due before the saved tick are roots.");
        Check.Equal(1, again.Growth.CaughtUp, "Caught up as their chunk came back.");
    }

    // The plan's test 42, by the game's own table on seed 1: six moss planted and two roots cut at the same tick in three
    // sessions. One stays near; one goes eight chunks east and comes back at each of three moments, and goes again; the
    // third does the same, saved and opened again while it is away. At each moment the chunks of the field are the same
    // in all three, tile for tile and timer for timer.
    [Test]
    public static void AFieldFarAwayHasGrownAsIfItHadBeenNear()
    {
        using var temp = new TempFolder("growth");
        var storage = new Storage(temp.Folder);
        GameSession near = NewGame.Start(1), away = NewGame.Start(1);
        OpenedWorld saved = SavedGame.Begin(storage, 1, "field");
        GameSession[] sessions = [near, away, saved.Session];
        foreach (GameSession s in sessions) s.Spawning.Quiet = true;

        // The field: the start room's four roots, two of them cut, and six moss on its earth.
        World world = near.World;
        (int sx, int sy) = (near.Generation.Plan!.Start.X, near.Generation.Plan.Start.Y);
        var roots = new List<(int X, int Y)>();
        var beds = new List<(int X, int Y)>();
        for (int y = sy - 8; y <= sy + 8; y++)
            for (int x = sx - 8; x <= sx + 8; x++)
            {
                if (world.GetTile(TileLayer.Object, x, y) == Tiles.Roots) roots.Add((x, y));
                else if (beds.Count < 6 && Math.Abs(x - sx) + Math.Abs(y - sy) > 2 && near.Building.CanPlace(Tiles.Of(Tiles.MossSprout), x, y)) beds.Add((x, y));
            }
        Check.That(roots.Count >= 2 && beds.Count == 6, $"The start room has roots to cut ({roots.Count}) and earth to plant on.");
        foreach (GameSession s in sessions)
        {
            s.Step();
            foreach (var (x, y) in beds) Check.That(s.Building.Place(Tiles.Of(Tiles.MossSprout), x, y), "Moss is planted.");
            foreach (var (x, y) in roots.Take(2)) Check.Equal(Strike.Broke, s.Digging.Strike(x, y, 50), "Roots are cut.");
        }
        (int, int)[] field = [.. beds.Concat(roots.Take(2)).Select(p => (Num.FloorDiv(p.X, Chunk.Size), Num.FloorDiv(p.Y, Chunk.Size))).Distinct()];

        static void StandAt(GameSession s, double tileX, double tileY) { s.Player.StandAt(tileX * TS, tileY * TS); s.Input = default; }
        long[] moments = [near.TickNo + 150 * 60, near.TickNo + 400 * 60, near.TickNo + 800 * 60];
        var states = new List<string>();
        for (int m = 0; m < moments.Length; m++)
        {
            GameSession[] travellers = [away, saved.Session];
            foreach (GameSession s in travellers) StandAt(s, sx + 8 * Chunk.Size + 0.5, sy + 0.5);
            while (near.TickNo < moments[m] - 1)
            {
                near.Step();
                foreach (GameSession s in travellers) s.Step();
                if (m == 1 && near.TickNo == moments[0] + 600)
                {
                    // Saved and opened again while away from the field.
                    Check.That(saved.Saving.SaveNow().Done, "The third world is saved while away.");
                    saved.Dispose();
                    saved = SavedGame.Open(storage, "field", 2);
                    saved.Session.Spawning.Quiet = true;
                    travellers[1] = saved.Session;
                    Check.That(field.All(c => saved.Session.World.GetChunk(c.Item1, c.Item2) == null), "Opened again away, the field is in its files.");
                }
            }
            foreach (GameSession s in travellers)
            {
                Check.That(field.All(c => s.World.GetChunk(c.Item1, c.Item2) == null), "Away, the field's chunks are put away.");
                StandAt(s, sx + 0.5, sy + 0.5);
            }
            near.Step();
            foreach (GameSession s in travellers) s.Step();
            foreach (GameSession s in travellers)
                foreach (var (cx, cy) in field)
                    Check.Equal(near.World.GetChunk(cx, cy)!.Hash(), s.World.GetChunk(cx, cy)!.Hash(),
                        $"At {(moments[m] - moments[0] + 150 * 60) / 60} s, the chunk ({cx}, {cy}) of the field is the same, tile for tile and timer for timer, {(s == away ? "after going away" : "after going away and being saved and opened")}.");
            states.Add(string.Join(" ", beds.Concat(roots.Take(2)).Select(p => Tiles.Of(near.World.GetTile(TileLayer.Object, p.X, p.Y)).Name)));
            away = travellers[0];
        }
        saved.Dispose();
        Check.That(states[0].Contains("moss-clump", StringComparison.Ordinal) && states[0].Contains("root-stump", StringComparison.Ordinal), $"At 150 s the moss is clumps and the roots stumps: {states[0]}.");
        Check.That(states[2] == "glowcap glowcap glowcap glowcap glowcap glowcap roots roots", $"At 800 s, six glowcaps and the roots grown back: {states[2]}.");
    }

    [Test]
    public static void AGrowthTableThatWillNotDoIsRefusedWithASentence()
    {
        GrowthRule good = Line("loose-stones", "roots", 60, 120) with { On = ["earth-ground"] };
        _ = new GrowthRules(With(good));

        void Refused(GrowthRule[] lines, string says)
        {
            string? sentence = null;
            try { _ = new GrowthRules(With(lines)); }
            catch (InvalidOperationException e) { sentence = e.Message; }
            Check.That(sentence != null && sentence.StartsWith("The growth table will not do: ", StringComparison.Ordinal) && sentence.Contains(says, StringComparison.Ordinal),
                $"A table whose line {says} is refused with a sentence: {sentence ?? "(none)"}");
        }
        Refused([good with { Tile = "mushroom" }], "times 'mushroom', which is no object");
        Refused([good with { Tile = "none" }], "times 'none', which is no object");
        Refused([good with { Tile = "stone-wall" }], "times 'stone-wall', which is no object");
        Refused([good with { Tile = "fence" }], "times 'fence', which blocks");
        Refused([good with { Becomes = "workbench" }], "becomes 'workbench', which blocks");
        Refused([good with { Becomes = "loam" }], "becomes 'loam', which is no object");
        Refused([good with { After = 0 }], "takes less than a tick");
        Refused([good with { After = -5 }], "takes less than a tick");
        Refused([good with { After = 0.005, Within = 0.005 }], "takes less than a tick");
        Refused([good with { Within = 30 }], "which is less than its least");
        Refused([good with { Within = 90000 }], "takes more than a day of play");
        Refused([good with { After = double.NaN }], "takes a time that is not a number");
        Refused([good with { On = ["earth-ground", "cheese"] }], "is planted on 'cheese', which is no ground");
        Refused([good with { On = ["stone-wall"] }], "is planted on 'stone-wall', which is no ground");
        Refused([good, Line("loose-stones", "torch", 10, 20)], "'loose-stones' has two lines");
        Refused([good, Line("roots", "loose-stones", 10, 20)], "it does not end");
        Refused([good, Line("roots", "glowcap", 10, 20), Line("glowcap", "loose-stones", 10, 20)], "it does not end");
        Refused([good, Line("roots", "glowcap", 10, 20), Line("glowcap", "roots", 10, 20)], "comes back to 'roots': it does not end");
        Refused([Line("stone-chips", "loose-stones", 10, 20), Line("loose-stones", "roots", 10, 20), Line("roots", "root-stump", 10, 20),
                 Line("root-stump", "glowcap", 10, 20), Line("glowcap", "torch", 10, 20)], "is longer than 4 lines");
        _ = new GrowthRules(With(Line("loose-stones", "roots", 10, 20), Line("roots", "root-stump", 10, 20), Line("root-stump", "glowcap", 10, 20), Line("glowcap", "torch", 10, 20)));
        Check.Equal(21L, GrowthRules.Ticks(0.35), "0.35 s is 21 ticks, as every wait in the simulation is counted.");
    }

    [Test]
    public static void AChunkComingBackIsUpToDateBeforeAnythingActsInIt()
    {
        // Stones laid beside the start become roots a minute later. A pick held towards them strikes on the tick the
        // player stands there again: by a /go after three minutes away, by waking there after dying away, or near.
        WorldTables minute = With(Line("loose-stones", "roots", 60, 60));
        foreach (string how in new[] { "near", "/go start", "waking" })
        {
            Play play = new Play(Room, tables: minute).Give(Items.WoodPick).Hold(Items.WoodPick).Step(0.2);
            play.World.SetTile(TileLayer.Object, 3, 2, Tiles.LooseStones);
            if (how != "near") GoFar(play);
            play.Step(4 * 60);
            Check.Equal(how == "near" ? Tiles.Roots : Tiles.None, ObjectAt(play, 3, 2), $"{how}: after four minutes the stones are roots, or away.");
            var broken = new List<(long Tick, ushort Before)>();
            // A strike that breaks a thing writes what it leaves in its place; a firing writes what it becomes.
            play.World.TileChanged += c =>
            {
                if (c.Layer == TileLayer.Object && c.Before != Tiles.None && c.After == (Tiles.Named(Tiles.Of(c.Before).Leaves)?.Id ?? Tiles.None))
                    broken.Add((play.Session.TickNo, c.Before));
            };
            play.PointAt(3, 2).Use();
            long tick;
            switch (how)
            {
                case "near":
                    play.Step(GameSession.Tick);
                    tick = play.Session.TickNo;
                    break;
                case "/go start":
                    Note said = play.Command("/go start");
                    Check.That(said.Kind == NoteKind.Reply, $"{how}: the player goes home: {said.Text}");
                    tick = play.Session.TickNo;
                    Check.Equal(1, play.Session.Growth.CaughtUp, $"{how}: the stones became roots as the chunk came back.");
                    break;
                default:
                    play.Player.Health = 0;
                    Check.That(play.StepUntil(() => play.World.GetChunk(0, 0) != null, Player.WakesAfter + 1), $"{how}: the player wakes at the start, and the chunk comes back.");
                    tick = play.Session.TickNo;
                    break;
            }
            Check.That(broken.Count == 1 && broken[0].Tick == tick && broken[0].Before == Tiles.Roots,
                $"{how}: on the tick the player stands there, the pick strikes roots, as near: {string.Join(", ", broken.Select(b => $"{Tiles.Of(b.Before).Name} at {b.Tick}"))} (the tick is {tick}).");
            Check.That(play.Session.Drops.All.Any(d => d.Item == Items.Wood) && play.Session.Drops.All.All(d => d.Item != Items.Stone), $"{how}: and wood is what drops.");
        }
    }
}
