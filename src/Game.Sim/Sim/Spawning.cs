// The spawn director (decision 0062, engine guide §8.6 "where they come from"): creatures come of themselves, at
// random, by the rules of the spawn table (Spawns.cs, resolved in SpawnRules.cs), in a band of distance in tiles from
// the player, the same for every window. Its numbers are public constants here, where the system, the tests, the
// console and the client read them.

namespace Game.Sim;

public sealed class Spawning
{
    /// <summary>The most creatures one line may bring together: the buffer of a group is this long.</summary>
    public const int GroupMostOf = 8;
}
