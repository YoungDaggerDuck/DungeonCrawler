// One kind of thing that lies along the shore to be found: one line of the table in Finds.cs (decision 0168). Data only: where it lies is Game.Gen's to work out (Washed), what comes of taking it is Game.Sim's (Shore).

namespace Game.Content;

public sealed record FindKind
{
    public required string Name { get; init; }

    /// <summary>The object it is, by its tile's name, and how many tiles of a row it lies over: all but one of those are FindSide, and none of them is drawn but that one.</summary>
    public required string Tile { get; init; }
    public int Wide { get; init; } = 1;

    public FindLies Lies { get; init; }

    /// <summary>How many of a hundred finds of its place, sand or shallows, are of this kind.</summary>
    public required int Share { get; init; }

    /// <summary>How far from the water's edge it lies, in tiles, up the sand or out in the sea: at the least and at the most.</summary>
    public required double From { get; init; }
    public required double To { get; init; }

    /// <summary>True for what the sea may bring again some time after it was taken (Shore.Washes.cs): the small things, never what somebody has hidden.</summary>
    public bool ComesAgain { get; init; }

    /// <summary>True for what the captain's compass points to (ItemKind.Points).</summary>
    public bool Sought { get; init; }

    /// <summary>What it gives, by the name of a hoard (Hoards.cs). "" for what gives something of its own.</summary>
    public string Hoard { get; init; } = "";

    /// <summary>How broad and how high it is seen, in art pixels, for whoever points at it.</summary>
    public required int Broad { get; init; }
    public required int High { get; init; }
}
