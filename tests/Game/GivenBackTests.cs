// What a place gives back (decision 0066), by the game's own table: roots cut leave a stump, and loose stones taken
// leave chips, and each is what it was again after a random time within its line's range (roots in 6 to 12 minutes,
// stones in 4 to 8). What is left, struck, is cleared for good. A hold of use that cuts roots does not go on to clear
// their stump: that takes a new press. And roots give two or three wood (decision 0067).

using System.Buffers;
using System.Text.Json;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GivenBackTests
{
    // Rows of roots and of loose stones in a room of earth, the player at '@'.
    static readonly TextMap Patch = new(
        "eeeeeeeeeeeeeeeeeeee",
        "e@.................e",
        "e.rrrrrrrrrrrrrrrr.e",
        "e.rrrrrrrrrrrrrrrr.e",
        "e..................e",
        "e.oooooooooooooooo.e",
        "e.oooooooooooooooo.e",
        "eeeeeeeeeeeeeeeeeeee");

    // Every tile of a row, struck once with a harm that breaks what is there; when each was struck, by place.
    static Dictionary<(int, int), long> StrikeAll(Play play, ushort kind, int harm, Action<Drop>? dropped = null)
    {
        var struck = new Dictionary<(int, int), long>();
        foreach ((int x, int y) in Patch.Marks(kind == Tiles.Roots ? 'r' : 'o'))
        {
            int drops = play.Session.Drops.All.Count;
            Check.Equal(Strike.Broke, play.Session.Digging.Strike(x, y, harm), $"A strike breaks the {Tiles.Of(kind).Name} at ({x}, {y}).");
            if (play.Session.Drops.All.Count > drops) dropped?.Invoke(play.Session.Drops.All[^1]);
            struck[(x, y)] = play.Session.TickNo;
            play.Step(0.25);
        }
        return struck;
    }

    // Steps until every place has come back to its kind, or for at most so many minutes; gives back when each did.
    static Dictionary<(int, int), long> Back(Play play, ushort kind, double minutes)
    {
        var back = new Dictionary<(int, int), long>();
        play.World.TileChanged += c => { if (c.Layer == TileLayer.Object && c.After == kind) back[(c.X, c.Y)] = play.Session.TickNo; };
        play.StepUntil(() => back.Count == Patch.Marks(kind == Tiles.Roots ? 'r' : 'o').Count(), minutes * 60);
        return back;
    }

    [Test]
    public static void CutRootsLeaveAStumpThatGrowsBackInItsTime()
    {
        var play = new Play(Patch);
        var wood = new List<int>();
        Dictionary<(int, int), long> cut = StrikeAll(play, Tiles.Roots, 50, drop => { if (drop.Item == Items.Wood) wood.Add(drop.Count); });
        Check.That(cut.Keys.All(p => play.World.GetTile(TileLayer.Object, p.Item1, p.Item2) == Tiles.RootStump), "Every root cut leaves its stump.");
        Check.That(wood.Count == cut.Count && wood.All(n => n is 2 or 3) && wood.Contains(2) && wood.Contains(3),
            $"Roots give two or three wood: {wood.Count(n => n == 2)} gave two and {wood.Count(n => n == 3)} three.");

        Dictionary<(int, int), long> back = Back(play, Tiles.Roots, 13);
        Check.Equal(cut.Count, back.Count, "Every stump is roots again within 13 minutes.");
        long[] took = [.. cut.Select(c => back[c.Key] - c.Value)];
        Check.That(took.All(t => t >= 6 * 60 * 60 && t <= 12 * 60 * 60), $"Each in 6 to 12 minutes: from {took.Min() / 3600.0:0.0} to {took.Max() / 3600.0:0.0}.");
        Check.That(took.Max() - took.Min() > 2 * 60 * 60, "And not all at once: each at a time of its own.");

        // A stump cleared is gone for good.
        (int sx, int sy) = Patch.Marks('r').First();
        Check.Equal(Strike.Broke, play.Session.Digging.Strike(sx, sy, 50), "The roots are cut again.");
        Check.Equal(Tiles.RootStump, play.World.GetTile(TileLayer.Object, sx, sy), "And leave a stump.");
        int drops = play.Session.Drops.All.Count;
        Check.Equal(Strike.Broke, play.Session.Digging.Strike(sx, sy, 2), "A stump is cleared at a stroke, even of bare hands.");
        Check.That(play.World.GetTile(TileLayer.Object, sx, sy) == Tiles.None && play.Session.Drops.All.Count == drops, "It leaves nothing, and gives nothing.");
        play.Step(13 * 60);
        Check.Equal(Tiles.None, play.World.GetTile(TileLayer.Object, sx, sy), "Thirteen minutes later, nothing has come back there.");
    }

    [Test]
    public static void LooseStonesComeBackWhereTheyWereTaken()
    {
        var play = new Play(Patch);
        Dictionary<(int, int), long> taken = StrikeAll(play, Tiles.LooseStones, 2);
        Check.That(taken.Keys.All(p => play.World.GetTile(TileLayer.Object, p.Item1, p.Item2) == Tiles.StoneChips), "Every stone taken leaves chips.");
        Check.That(play.Session.Drops.All.All(d => d.Item == Items.Stone && d.Count == 1), "Each gives one stone.");

        Dictionary<(int, int), long> back = Back(play, Tiles.LooseStones, 9);
        Check.Equal(taken.Count, back.Count, "Stones lie again where every one was taken within 9 minutes.");
        long[] took = [.. taken.Select(c => back[c.Key] - c.Value)];
        Check.That(took.All(t => t >= 4 * 60 * 60 && t <= 8 * 60 * 60), $"Each in 4 to 8 minutes: from {took.Min() / 3600.0:0.0} to {took.Max() / 3600.0:0.0}.");
        Check.That(took.Max() - took.Min() > 60 * 60, "Each at a time of its own.");

        (int x, int y) = Patch.Marks('o').Last();
        play.Session.Digging.Strike(x, y, 2);
        Check.Equal(Strike.Broke, play.Session.Digging.Strike(x, y, 2), "Chips are cleared at a stroke.");
        play.Step(9 * 60);
        Check.Equal(Tiles.None, play.World.GetTile(TileLayer.Object, x, y), "And no stones come back where they were cleared.");
    }

    [Test]
    public static void AHoldThatCutsRootsLeavesTheirStumpUntilANewPress()
    {
        // Use held on roots with a wooden pick: the first swing cuts them; the swings after it leave the stump alone.
        var play = new Play(Patch).Give(Items.WoodPick).Hold(Items.WoodPick).Stand(2.5, 1.5).PointAt(3, 2).Use();
        play.Step(2);
        Check.Equal(Tiles.RootStump, play.World.GetTile(TileLayer.Object, 3, 2), "Two seconds of use held on roots leave their stump.");
        Check.Equal(1, play.Sounds.Count(s => s == "break.wood"), "The roots were cut once, and nothing else broken.");

        // Moved on to the next roots, still held, it cuts those too.
        play.PointAt(4, 2).Step(0.5);
        Check.Equal(Tiles.RootStump, play.World.GetTile(TileLayer.Object, 4, 2), "Held on, it cuts the next roots it is aimed at.");

        // A new press clears a stump.
        play.Use(false).Step(0.1).Use();
        Check.That(play.StepUntil(() => play.World.GetTile(TileLayer.Object, 4, 2) == Tiles.None, 0.4), "A new press clears the stump aimed at, at its next swing.");
    }

    [Test]
    public static void AHoldSweptBackLeavesEveryStumpItCut()
    {
        // The review's probe P1: cut roots at A, then at B, then sweep back over A, the button held all the while.
        var play = new Play(Patch).Give(Items.WoodPick).Hold(Items.WoodPick).Stand(3.5, 1.5).PointAt(3, 2).Use();
        play.Step(1);
        play.PointAt(4, 2).Step(1);
        play.PointAt(3, 2).Step(1);
        play.PointAt(4, 2).Step(1);
        Check.That(play.World.GetTile(TileLayer.Object, 3, 2) == Tiles.RootStump && play.World.GetTile(TileLayer.Object, 4, 2) == Tiles.RootStump,
            "Swept back and forth over both while held, the two stumps it cut stand: none is cleared until use is let go.");
        Check.Equal(2, play.Sounds.Count(s => s == "break.wood"), "It cut the two roots and broke nothing else.");

        // A stump left by an earlier hold is cleared by a held sweep, and roots cut in that same sweep keep their stump.
        play.Use(false).Step(0.5).PointAt(3, 2).Use().Step(1);
        Check.Equal(Tiles.None, play.World.GetTile(TileLayer.Object, 3, 2), "A new hold clears a stump an earlier hold left.");
        play.PointAt(2, 2).Step(1).PointAt(3, 3).Step(1).PointAt(2, 2).Step(1);
        Check.That(play.World.GetTile(TileLayer.Object, 2, 2) == Tiles.RootStump && play.World.GetTile(TileLayer.Object, 3, 3) == Tiles.RootStump,
            "In that hold, the roots it cuts leave stumps it does not clear, swept back over or not.");

        // When the hold began is what it keeps, saved with the player and hashed.
        PlayerState kept = play.Player.Keep();
        Check.That(kept.HeldSince is { } since && since <= play.Session.TickNo, "The hold's beginning is kept with the player.");
        Check.That(Hashing.Player(0, kept, play.Player.Wake) != Hashing.Player(0, kept with { HeldSince = null }, play.Player.Wake), "And it is in the player's hash.");
        foreach (long tick in new long[] { 0, 1, 0x6E9, 1769, long.MaxValue - 1 })
            Check.That(Hashing.Player(0, kept with { HeldSince = tick }, play.Player.Wake) != Hashing.Player(0, kept with { HeldSince = null }, play.Player.Wake),
                $"A hold begun on tick {tick} hashes apart from no hold (review 2, A).");
        var buffer = new ArrayBufferWriter<byte>();
        using (var w = new Utf8JsonWriter(buffer))
        {
            w.WriteStartObject();
            ThingsJson.WritePlayer(w, kept, play.Player.Wake);
            w.WriteEndObject();
        }
        var notes = new JsonNotes();
        (PlayerState read, _) = ThingsJson.ReadPlayer(JsonFields.Parse(buffer.WrittenSpan.ToArray(), notes, "the test").Object("player"), (0, 0));
        Check.That(read.HeldSince == kept.HeldSince && notes.Wrong.Count == 0 && notes.Unknown.Count == 0, "Saved and read back, the hold began when it did.");

        // Let go, it is gone; and a player who dies holding wakes with no hold.
        play.Use(false).Step(GameSession.Tick);
        Check.Equal<long?>(null, play.Player.Keep().HeldSince, "Let go, there is no hold.");
        play.Use().Step(0.1);
        play.Player.Health = 0;
        play.Step(GameSession.Tick);
        Check.Equal<long?>(null, play.Player.Keep().HeldSince, "Dying lets go of the hold, though the button is still held.");
    }
}
