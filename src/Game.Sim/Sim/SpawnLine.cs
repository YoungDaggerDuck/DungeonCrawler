// A line of the spawn table, resolved (SpawnRules.cs, decision 0062): its creature, felt biome, grounds, wall and
// structure kind by id or place in the tables, and its numbers, worked out once from its SpawnRule. The spawn director
// (Spawning) reads only this.

using Game.Content;

namespace Game.Sim;

public sealed record SpawnLine
{
    public required SpawnRule Rule { get; init; }

    /// <summary>The creature, by id.</summary>
    public required ushort Creature { get; init; }

    /// <summary>The felt biome, by its place in the tables; -1 for any.</summary>
    public required int Biome { get; init; }

    /// <summary>The grounds it may stand on, by id; none for any.</summary>
    public required ushort[] On { get; init; }

    /// <summary>A wall that must stand in one of the eight tiles round the place, by id; 0 for none needed.</summary>
    public required ushort Beside { get; init; }

    /// <summary>The structure kind it comes inside, by its place in the tables; -1 for anywhere.</summary>
    public required int Structure { get; init; }

    public SpawnLight Light => Rule.Light;
    public int Beyond => Rule.Beyond;
    public int Inside => Rule.Inside;
    public double After => Rule.After;
    public int GroupLeast => Rule.GroupLeast;
    public int GroupMost => Rule.GroupMost;
    public int OneIn => Rule.OneIn;
    public int Cap => Rule.Cap;
    public int Crowd => Rule.Crowd;
}
