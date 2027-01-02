// A line of the ambience (decision 0075; the table is Ambience.cs): a sound that tiles of a family give of
// themselves, heard round the player now and then with no one doing anything. Content names it; the client's
// soundscape plays it (Soundscape.Ambient.cs) and the simulation never hears of it.

namespace Game.Content;

public sealed record AmbientRule
{
    /// <summary>The sound, by its name in the client's library.</summary>
    public required string Sound { get; init; }

    /// <summary>The family of the tiles that give it (TileKind.Family): the ground's, or what stands on it.</summary>
    public string Family { get; init; } = "";

    /// <summary>Instead of a family: how the names of the tiles that give it begin (TileKind.Name), for what no family has to itself (decision 0213).</summary>
    public string Tile { get; init; } = "";

    /// <summary>True if only ground open to the sky gives it (TileKind.Sky): a fringe of grass in the dark has no wind.</summary>
    public bool Sky { get; init; }

    /// <summary>Seconds from one chance of it to the next, drawn between these each time.</summary>
    public required double Shortest { get; init; }
    public required double Longest { get; init; }

    /// <summary>How loud it is beside the others, from 0 to 1.</summary>
    public double Level { get; init; } = 1;

    /// <summary>How many tiles within hearing give it every time and at its full strength; fewer, seldomer and fainter.</summary>
    public required int Full { get; init; }
}
