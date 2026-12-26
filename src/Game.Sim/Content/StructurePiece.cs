// A piece of a joined structure (decision 0052; Game.Gen's Forms/Joined.cs): rows of letters like a stamp's, with doors
// ('+') on its edges where other pieces are joined to it, how often it is chosen against the others, and whether the
// structure may begin with it (an entry piece holds the place /go stands the player, '@'). Data only.

namespace Game.Content;

public sealed record StructurePiece
{
    /// <summary>Its rows, the northmost first, all of one length.</summary>
    public required string[] Rows { get; init; }

    /// <summary>How often it is chosen, against the weights of the others.</summary>
    public int Weight { get; init; } = 1;

    /// <summary>True if the structure may begin with it: then one of its doors is the way in.</summary>
    public bool Entry { get; init; }
}
