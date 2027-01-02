// A kind of biome: one line of the table in Biomes.cs (decision 0046). It is data only, naming other content by
// string: the zone of the world it is in and its share of it, its rock and grounds, what of it is open, its
// pits, what lies loose on it, its native creature, the hollows its plots plan, and what makes a place feel like it
// (decision 0060). Generation reads it (Game.Gen's BiomeRules, the passes); the simulation reads how it is felt
// (Game.Sim's Felt); what it looks like is its tiles' looks. A biome with no open rule is solid rock: a band. A biome
// of no zone is a biome of places (decision 0073): never on the map, only felt, where a natural place's own ground is.

namespace Game.Content;

public sealed record BiomeKind
{
    /// <summary>The name tables and the console use: lower case, with dashes. It never changes.</summary>
    public required string Name { get; init; }

    /// <summary>What the player is shown: the owner names it.</summary>
    public required string Title { get; init; }

    /// <summary>The zone of the world's shape it is in, by name (WorldShape.cs); "" for a biome of places, which no map has.</summary>
    public required string Zone { get; init; }

    /// <summary>Its share of its zone, against the other biomes there: the sectors go round in table order.</summary>
    public int Share { get; init; } = 1;

    /// <summary>Its rock: a wall, by name, standing on that wall's own ground (TileKind.Under). "" only for a biome of places.</summary>
    public string Wall { get; init; } = "";

    /// <summary>The ground its rock stands on, by name, in place of the rock's own; "" for that. A land under the open sky names a ground that is, or the day stops short of its rock (decision 0202).</summary>
    public string Under { get; init; } = "";

    /// <summary>True for a biome with no rock at all, as a beach or a sea (decision 0160): every tile of it is its ground.</summary>
    public bool Flat { get; init; }

    /// <summary>A second rock that runs through the first in seams where its rule holds, by name; "" for none.</summary>
    public string SeamWall { get; init; } = "";
    public NoiseRule? Seam { get; init; }

    /// <summary>The ground of its open floor, by name. "" only for a biome of places.</summary>
    public string Ground { get; init; } = "";

    /// <summary>A second ground in patches where its rule holds, by name; "" for none.</summary>
    public string PatchGround { get; init; } = "";
    public NoiseRule? Patch { get; init; }

    /// <summary>More grounds that lie in its floor, the first that holds at a tile winning; where none does, its patch or its own (decision 0271).</summary>
    public GroundPatch[] Grounds { get; init; } = [];

    /// <summary>Where it is open: under the rule's threshold. None: never open, a band of solid rock.</summary>
    public NoiseRule? Open { get; init; }

    /// <summary>Where its rock is open all the same: over this rule's threshold. For a land whose rock stands in ridges: the gaps in them (decision 0271).</summary>
    public NoiseRule? Breaks { get; init; }

    /// <summary>Where its own open pockets have pits: over the rule's threshold. None: no pits.</summary>
    public NoiseRule? Pits { get; init; }

    /// <summary>True for a land that a city stood on: its streets and what is left of its houses lie over all of it (Game.Gen's City, decision 0272).</summary>
    public bool City { get; init; }

    /// <summary>What lies loose on its open ground, the first rule that applies winning.</summary>
    public LooseRule[] Loose { get; init; } = [];

    /// <summary>
    /// Its native creature, by name; "" for none: what a structure's places for a creature ('C') hold when it is laid
    /// in it (decisions 0052 and 0062). Ordinary creatures come of themselves, by the spawn table (Spawns.cs).
    /// </summary>
    public string Native { get; init; } = "";

    /// <summary>The hollows a plot whose middle is in it has (decision 0053): none in the first area, whose chambers are the plan's.</summary>
    public HollowRule? Hollows { get; init; }

    /// <summary>
    /// What makes a place feel like it, from the tiles counted round it (decision 0060). None: it is never felt, only
    /// fallen back to where the map puts it and nothing is felt.
    /// </summary>
    public FeltRule? Felt { get; init; }

    /// <summary>
    /// The song heard where it is felt, by name (the client's Music); "" for the cave's own (decision 0060). The biomes of
    /// the map say "", and the places under the sky "daylight" (decision 0075); MusicTests checks that each name is a song
    /// of the book.
    /// </summary>
    public string Song { get; init; } = "";

    /// <summary>The kind of valley that runs through it, by name (ValeKinds, decision 0165); "" for a biome valleys do not open.</summary>
    public string Vale { get; init; } = "";
}
