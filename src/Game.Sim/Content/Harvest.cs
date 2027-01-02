// A plant of the far lands that is picked and comes back (decision 0282; the owner, 20 December 2026, of the meadow: whatever grows can be taken away, and grows again): what is left of it until then, and how long that takes. Harvests.cs has them, a line each.

namespace Game.Content;

/// <param name="Plant">The plant, by the name of its tile.</param>
/// <param name="Left">What is left of it is called "cut-" or "picked-" and then the plant's own name.</param>
/// <param name="Title">What is left of it, for the player.</param>
/// <param name="After">The least it takes until it is whole again, in seconds of play; and the most.</param>
public sealed record Harvest(string Plant, string Left, string Title, double After, double Within)
{
    /// <summary>The name of the tile that is left.</summary>
    public string Tile => $"{Left}-{Plant}";

    /// <summary>True for what stands on without its fruit, and so stops feet as it did; of all else there is a stubble.</summary>
    public bool Stands { get; init; }

    /// <summary>True for one that is the same plant without what was on it, and no stubble of it.</summary>
    public bool Bare => Left == "picked";
}
