// A letter a kind of structure adds to the letters every structure is written in (decision 0052; Game.Gen's Letters):
// one line of its Legend. Each layer is a tile by name, or what a letter relative to the biome it is laid in means
// for that layer ("G" its ground and "P" its patch, "W" its wall and "S" its seam, "L" its light), or nothing. A wall of rock
// stands on its own ground (TileKind.Under), so a letter with one names no ground; a wall that is built stands on what the letter says. Data only.

namespace Game.Content;

public sealed record StructureLetter
{
    /// <summary>The letter, which no other letter of the table may be.</summary>
    public required char Letter { get; init; }

    /// <summary>The ground: a tile's name, "G" or "P"; "" for the biome's ground, or, under a wall of rock, the wall's own.</summary>
    public string Ground { get; init; } = "";

    /// <summary>The wall: a tile's name, "W" or "S"; "" for none.</summary>
    public string Wall { get; init; } = "";

    /// <summary>The object: a tile's name or "L"; "" for none.</summary>
    public string Object { get; init; } = "";

    /// <summary>What lies over the ground there and under what stands (TileLayer.Floor), by a tile's name: a rail (decision 0214). "" for nothing.</summary>
    public string Over { get; init; } = "";

    /// <summary>
    /// For a place on a border (StructureSite.OnBorder): the object the letter lays instead where the tile lies nearer the dry land than the damp one, by a tile's name: ferns toward the moss and gold ones toward the ash. "" for the same all over.
    /// </summary>
    public string DryObject { get; init; } = "";

    /// <summary>A creature that lives there from the first, by name (decision 0181), on ground that has nothing on it: one of a kind of its own, where 'C' is the biome's native. "" for none.</summary>
    public string Life { get; init; } = "";

    /// <summary>True for ground that feet could stand on and that nobody walks to from the door: an island out in the water (decision 0213).</summary>
    public bool CutOff { get; init; }

    /// <summary>The state the object is laid with, or the ground if the letter names no object: which of a kind's pictures it is (decision 0120).</summary>
    public byte State { get; init; }
}
