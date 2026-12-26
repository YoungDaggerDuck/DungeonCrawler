// A line of the growth table, resolved (GrowthRules.cs, decision 0065): its tiles by id, the grounds it may be planted
// on, and how long it takes, in whole ticks, worked out once from its GrowthRule. Growth and Building read only this.

using Game.Content;

namespace Game.Sim;

public sealed record GrowthLine
{
    public required GrowthRule Rule { get; init; }

    /// <summary>The timed tile, by id, and its layer.</summary>
    public required ushort Tile { get; init; }
    public required TileLayer Layer { get; init; }

    /// <summary>What it becomes when its time comes, by id.</summary>
    public required ushort Becomes { get; init; }

    /// <summary>The least it takes, in ticks, and how many more it may take.</summary>
    public required long AfterTicks { get; init; }
    public required long SpanTicks { get; init; }

    /// <summary>The grounds it may be planted on, by id; none for any.</summary>
    public required ushort[] On { get; init; }

    /// <summary>
    /// How many ticks a lot gives: the least, and a share of the span as the lot is of 2³², in whole numbers alone, so
    /// that it is the same on every machine. A span of a day of play times 2³² is far under 2⁶⁴.
    /// </summary>
    public long Ticks(uint lot) => AfterTicks + (long)(((ulong)lot * (ulong)(SpanTicks + 1)) >> 32);
}
