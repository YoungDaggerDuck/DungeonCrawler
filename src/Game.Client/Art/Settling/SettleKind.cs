// Something that can settle on whoever is where it falls or is blown up (decision 0178): ash, and whatever a land still to come has of its own. Its line in SettleKinds.cs says how it looks, how fast it comes, and how it goes again. How it lies on a hat, on hair or on the back of a beast is worked out from their shape (SettleMap.cs).

using Engine.Graphics;

namespace Game.Art;

public sealed class SettleKind
{
    public required string Name { get; init; }

    /// <summary>Its own number, which its grain is drawn by.</summary>
    public required int Number { get; init; }

    /// <summary>Its tones, from its shade to its light.</summary>
    public required Rgba[] Tones { get; init; }

    /// <summary>How much of it comes with a step on what throws it up, and how much goes with a step elsewhere, as a share of all there is room for; and the most there ever is of it.</summary>
    public double Comes { get; init; } = 1 / 12.0;
    public double Goes { get; init; } = 1 / 20.0;
    public double Most { get; init; } = 1;

    /// <summary>How flat a place has to be for it to lie there, from 0 for a wall to 1 for a floor.</summary>
    public double Flat { get; init; } = 0.45;

    /// <summary>How broad the patches are that it gathers in, in pixels: 1 for single grains.</summary>
    public double Across { get; init; } = 3;

    /// <summary>How much of where it comes first is chance, and not how flat the place is.</summary>
    public double Chance { get; init; } = 0.45;

    /// <summary>True for what lies a pixel high once there is much of it: snow.</summary>
    public bool Piles { get; init; }
}
