// A key place (decision 0054): a structure fixed when the world is made, at bearings round the centre the seed
// chooses (engine guide §8.8 [model]), at the outer edge of a zone, with a way out of it through the band of solid
// rock beyond, to so many tiles into the next zone that opens. Its structure is a stamp of the table, written facing
// north (its way out at the top, its way in at the bottom), and turned to face out. Data only; Game.Gen's Plan.Keys
// reads it.

namespace Game.Content;

public sealed record KeyPlace
{
    /// <summary>The structure it is, by name (Structures.cs): a stamp with two doors, its way out on its top edge.</summary>
    public required string Structure { get; init; }

    /// <summary>The zone at whose outer edge it stands, by name: its way out goes on through the band beyond.</summary>
    public required string Zone { get; init; }

    /// <summary>How many stand round the zone.</summary>
    public int Count { get; init; } = 1;

    /// <summary>How far apart round the centre they stand at least, in degrees.</summary>
    public int Apart { get; init; }

    /// <summary>How many tiles into the zone past the band its way out ends.</summary>
    public int Beyond { get; init; } = 12;
}
