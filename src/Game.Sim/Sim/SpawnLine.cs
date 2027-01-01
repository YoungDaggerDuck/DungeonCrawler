// A line of the spawn table, resolved (SpawnRules.cs, decision 0062): its creature, felt biome, grounds, wall and
// structure kind by id or place in the tables, and its numbers, worked out once from its SpawnRule. The spawn director
// (Spawning) reads only this. Whether its creature is a critter, and whether its biome is a biome of places, are
// worked out once here too (decision 0074).

using Game.Content;

namespace Game.Sim;

public sealed record SpawnLine
{
    public required SpawnRule Rule { get; init; }

    /// <summary>The creature, by id.</summary>
    public required ushort Creature { get; init; }

    /// <summary>Who comes along with it, by id; 0 for nobody (decision 0256).</summary>
    public ushort With { get; init; }

    /// <summary>And who is the last of those, by id, if that is somebody else; 0 if not (decision 0266).</summary>
    public ushort Last { get; init; }

    /// <summary>The felt biome, by its place in the tables; -1 for any.</summary>
    public required int Biome { get; init; }

    /// <summary>The grounds it may stand on, by id; none for any.</summary>
    public required ushort[] On { get; init; }

    /// <summary>A wall that must stand in one of the eight tiles round the place, by id; 0 for none needed.</summary>
    public required ushort Beside { get; init; }

    /// <summary>The structure kind it comes inside, by its place in the tables; -1 for anywhere.</summary>
    public required int Structure { get; init; }

    /// <summary>True if its creature is a critter: it is counted in the critters' purse, and its crowd counts critters (decision 0074).</summary>
    public bool Critter { get; init; }

    /// <summary>True if its creature is an insect or another small animal: a purse and a round of their own (Spawning.Small.cs, decision 0270).</summary>
    public bool Small { get; init; }

    /// <summary>The same in gold, by id; 0 for one that is never golden.</summary>
    public ushort Golden { get; init; }

    /// <summary>True for a line of a place: its biome is a biome of places, and the director aims a try at its grounds (decision 0074).</summary>
    public bool OfPlace { get; init; }

    /// <summary>
    /// For a line with a PlaceMost: how far from a place, across or down, its kind standing on its grounds is counted
    /// against it. The most the structure its biome is named for may be laid across (StructureRules.Across), so that a
    /// place's whole breadth counts as one place, wherever in it the try falls (review 2, S1); 0 for a line with none.
    /// </summary>
    public int PlaceReach { get; init; }

    public SpawnLight Light => Rule.Light;
    public int Beyond => Rule.Beyond;
    public int Inside => Rule.Inside;
    public double After => Rule.After;
    public int GroupLeast => Rule.GroupLeast;
    public int GroupMost => Rule.GroupMost;
    public int OneIn => Rule.OneIn;
    public int Cap => Rule.Cap;
    public int Crowd => Rule.Crowd;
    public int PlaceMost => Rule.PlaceMost;
}
