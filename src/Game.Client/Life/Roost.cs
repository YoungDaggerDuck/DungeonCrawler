// A tree the meadow's birds may sit in (decision 0101): its tile, where its foot is, and the perches along the top of its
// crown and the places in its crown a leaf may fall from, found from its picture (Flock.Roosts.cs). Flock keeps one for each tree near the player.

namespace Game.Life;

public sealed class Roost
{
    public required int TileX { get; init; }
    public required int TileY { get; init; }

    /// <summary>Its foot's base line and its middle across, in art pixels.</summary>
    public required double Foot { get; init; }
    public required double MiddleX { get; init; }

    /// <summary>Its perches: each a place along the top of its crown, in art pixels, and the bird on it, if any.</summary>
    public required (double X, double Y)[] Perches { get; init; }
    public required Bird?[] Taken { get; init; }

    /// <summary>Places in its crown a leaf may fall from, found from its picture: across, height over the foot, and the leaf's tone there.</summary>
    public required (double X, double H, Engine.Graphics.Rgba Tone)[] Leaves { get; init; }

    /// <summary>Whether it was found in the last look round; one no longer found is gone (felled, or out of reach).</summary>
    public bool Seen;
}
