// What changes with time, and how long it takes (decision 0065): a line of the growth table (Growths.cs). It names a
// timed tile, what it becomes when its time comes, the least and the most it may take, and, for what is planted, the
// grounds it may be planted on. When a tile of its kind appears, it is given a time within that range from the
// session's chance, written down as the tick it is due; when it becomes a tile that has a line too, the next time is
// counted from that due tick. Nothing spreads: a line changes the one tile it is on. Data only, naming everything by
// string: Game.Sim's GrowthRules resolves it, and Growth fires what comes due.

namespace Game.Content;

public sealed record GrowthRule
{
    /// <summary>The timed tile, by name: an object that blocks nothing.</summary>
    public required string Tile { get; init; }

    /// <summary>What it becomes when its time comes, by name: an object that blocks nothing.</summary>
    public required string Becomes { get; init; }

    /// <summary>The least it takes, in seconds of play.</summary>
    public required double After { get; init; }

    /// <summary>The most it takes, in seconds of play: at least After.</summary>
    public required double Within { get; init; }

    /// <summary>For what is planted: the grounds it may be put on, by name. None: it may be put wherever its layer may.</summary>
    public string[] On { get; init; } = [];

    /// <summary>True for what rain does nothing for (Rain.cs, decision 0269): what dries, burns out, or is no plant.</summary>
    public bool Dry { get; init; }

    /// <summary>True for what comes back as new: its tile's state is not kept (the nest on top of a great glowcap, which has something in it again).</summary>
    public bool Afresh { get; init; }
}
