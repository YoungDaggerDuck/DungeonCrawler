// What growth costs (decision 0065; the plan's §8): nothing for a chunk away, a look at each chunk in the world a tick,
// and as chunks come back, at most their timers times the longest chain. The worst a tick can be asked is a jump into
// land grown over while the player was away: a /go into 81 chunks, each a field of timers. Its firings are counted
// against that bound, which is what the test holds; its time is printed, for the record and not asserted, since a
// time depends on the machine and what else runs on it.

using System.Diagnostics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GrowthCostTests
{
    [Test]
    public static void AJumpIntoGrownLandIsBounded()
    {
        // A chain of three lines, as long as there are things to chain; each takes 5 to 15 s.
        WorldTables chained = WorldTables.Game with
        {
            Growths =
            [
                new() { Tile = "loose-stones", Becomes = "roots", After = 5, Within = 15 },
                new() { Tile = "roots", Becomes = "glowcap", After = 5, Within = 15 },
                new() { Tile = "glowcap", Becomes = "torch", After = 5, Within = 15 },
            ],
        };
        GameSession s = NewGame.Start(1, tables: chained);
        s.Spawning.Quiet = true;
        // Every open tile of the chunks round the start, with nothing on it, is laid with stones: a field of timers.
        int timers = 0, chunks = 0;
        foreach (Chunk chunk in s.World.Chunks.ToList())
        {
            chunks++;
            for (int y = chunk.TileY; y < chunk.TileY + Chunk.Size; y++)
                for (int x = chunk.TileX; x < chunk.TileX + Chunk.Size; x++)
                    if (s.World.IsOpen(x, y) && s.World.GetTile(TileLayer.Object, x, y) == Tiles.None && s.World.SetTile(TileLayer.Object, x, y, Tiles.LooseStones)) timers++;
        }
        const int round = (2 * Generation.Around + 1) * (2 * Generation.Around + 1);
        Check.Equal(round, chunks, "The world round the start is made out to Generation.Around chunks each way.");
        Check.That(timers > round * 40, $"They hold a field of {timers} timers.");

        s.Player.StandAt(12 * Chunk.Size * World.TS, 0);
        for (int i = 0; i < 60 * 60; i++) s.Step();
        Check.That(s.World.GetChunk(0, 0) == null, "A minute far away, with the start's chunks put away.");
        int fired = s.Growth.Fired, caught = s.Growth.CaughtUp;

        s.Orders.Add(Order.Command("/go start"));
        var watch = Stopwatch.StartNew();
        s.Step();
        double ms = watch.Elapsed.TotalMilliseconds;
        int firings = s.Growth.CaughtUp - caught;
        Console.WriteLine($"  a jump into grown land: {s.Keeping.BroughtBack} chunks back, {timers} timers, {firings} firings as they came back, the tick {ms:0.0} ms");
        Check.That(s.World.GetChunk(0, 0) != null && s.Growth.Fired - fired == firings, "The jump brought the start back, and what fired fired as it came back.");
        Check.That(firings <= timers * GrowthRules.LongestChain, $"Its firings ({firings}) are at most its timers times the longest chain ({timers} × {GrowthRules.LongestChain}).");
        Check.Equal(timers * 3, firings, "Here every timer fired its whole chain of three: the whole minute of growth, done at once.");
    }
}
