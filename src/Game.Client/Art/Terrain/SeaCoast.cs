// A coast of the island's sea that is not as the others are (SeaLook.Coasts; decisions 0278 and 0280): which shallows are its own, what their bed is of, and the sea's tones there, which run into all the sea's as the water deepens.

using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed record SeaCoast
{
    /// <summary>Its shallows, and the plain ground that is their bed.</summary>
    public required ushort Shallows { get; init; }
    public required ushort Bed { get; init; }

    /// <summary>The water's tones off it, as many as the sea has.</summary>
    public required Rgba[] Tones { get; init; }

    /// <summary>Its foam, thin and pale, and the back of a wave.</summary>
    public required Rgba Film { get; init; }
    public required Rgba Pale { get; init; }
    public required Rgba Back { get; init; }
}
