// What comes of itself, and where (decision 0062): a line of the spawn table (Spawns.cs). It names a creature, the felt
// biome it comes in, the ground it stands on, a wall it must be beside, how lit the place must be, how far from the
// world's centre, how long into play, how many come together, how often (one place in so many that pass), and how
// many of its kind may roam the world at once and of any kind stand round it. Data only, naming everything by string:
// Game.Sim's SpawnRules resolves it and the spawn director (Spawning) reads what is resolved.

namespace Game.Content;

public sealed record SpawnRule
{
    /// <summary>The creature that comes, by name.</summary>
    public required string Creature { get; init; }

    /// <summary>The biome felt at the place (Game.Sim's Felt), by name; "" for any.</summary>
    public required string Biome { get; init; }

    /// <summary>The grounds it may stand on, by name; none for any.</summary>
    public string[] On { get; init; } = [];

    /// <summary>A wall that must stand in one of the eight tiles round the place, by name; "" for none needed.</summary>
    public string Beside { get; init; } = "";

    /// <summary>How lit the place must be: dark (the default), lit, or either.</summary>
    public SpawnLight Light { get; init; } = SpawnLight.Dark;

    /// <summary>At least this many tiles from the world's centre.</summary>
    public int Beyond { get; init; }

    /// <summary>At most this many tiles from the world's centre; 0 for no bound.</summary>
    public int Inside { get; init; }

    /// <summary>Seconds of play before it may come (the world has no hour of the day yet).</summary>
    public double After { get; init; }

    /// <summary>How many come together: from GroupLeast to GroupMost, drawn.</summary>
    public int GroupLeast { get; init; } = 1;
    public int GroupMost { get; init; } = 1;

    /// <summary>Who comes along with it, by name, and how many of those: from WithLeast to WithMost, drawn (decision 0256). "" for nobody.</summary>
    public string With { get; init; } = "";
    public int WithLeast { get; init; } = 1;
    public int WithMost { get; init; } = 1;

    /// <summary>And one of these in the place of the last of them (decision 0266); "" for no such.</summary>
    public string Last { get; init; } = "";

    /// <summary>Its roll: it comes at one place in this many that pass its conditions.</summary>
    public required int OneIn { get; init; }

    /// <summary>The most roaming creatures of its kind in the world at once, the director's alone counted.</summary>
    public required int Cap { get; init; }

    /// <summary>It comes only where fewer than this many creatures of any kind, guardians too, stand within Spawning.CrowdReach of the place.</summary>
    public int Crowd { get; init; } = 3;

    /// <summary>
    /// For a line of a place: the most of its kind that may roam at the place, counted on its grounds (On) over the breadth
    /// of the structure its biome is named for (SpawnLine.PlaceReach), so that one place never takes a whole purse
    /// (decision 0074, reviews 1 and 2); 0 for no bound but the cap.
    /// </summary>
    public int PlaceMost { get; init; }

    /// <summary>
    /// For a line of a place: it passes only where the chunks within its place's breadth count at least so many tiles of
    /// its grounds (decision 0083): the big animals keep to broad meadows, and the first area's glade, a quarter the
    /// size, has the small ones alone. 0 for no such bound.
    /// </summary>
    public int AtLeast { get; init; }

    /// <summary>True for one that comes only where something that holds things stands near (a chest, a sack; Spawning.Small.cs, decision 0270).</summary>
    public bool ByAChest { get; init; }

    /// <summary>Inside the rectangle of a structure of this kind only, by name; "" for anywhere.</summary>
    public string Structure { get; init; } = "";
}
