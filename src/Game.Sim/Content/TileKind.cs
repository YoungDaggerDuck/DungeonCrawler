// A kind of tile: one line of the table in Tiles.cs. It is data only; what a tile does is in the system all of
// its kind go through, and what it looks like is in the client's art.

namespace Game.Content;

public sealed record TileKind
{
    /// <summary>The number tiles of this kind are stored as. It may change between versions; the name never does.</summary>
    public required ushort Id { get; init; }

    /// <summary>The name that saves and tables use: lower case, with dashes. It never changes.</summary>
    public required string Name { get; init; }

    /// <summary>What the player is shown.</summary>
    public required string Title { get; init; }

    public required TileLayer Layer { get; init; }

    /// <summary>The material it is made of ("earth", "stone", "wood"): its sounds and its dust go by family.</summary>
    public string Family { get; init; } = "";

    /// <summary>For ground: where two grounds meet, the one that ranks higher reaches into the lower.</summary>
    public int Rank { get; init; }

    /// <summary>The light it gives, if it gives any.</summary>
    public LightKind? Light { get; init; }
}
