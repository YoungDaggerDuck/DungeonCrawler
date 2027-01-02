// How an old mine is laid (decision 0214; StructureForm.Mined; Gen/Forms/Mined.cs does it): a line of rails that wanders over a grid of crossings no two of which lie alike far apart, a gallery dug along it, a station where it begins and
// a chamber where it ends. Data only.

namespace Game.Content;

public sealed record MineRule
{
    /// <summary>How many crossings the grid may have each way.</summary>
    public int AcrossLeast { get; init; } = 4;
    public int AcrossMost { get; init; } = 4;
    public int DownLeast { get; init; } = 3;
    public int DownMost { get; init; } = 4;

    /// <summary>How many tiles from one crossing to the next. No less than seven: two galleries beside each other keep rock between them.</summary>
    public int StepLeast { get; init; } = 7;
    public int StepMost { get; init; } = 8;

    /// <summary>How many times it is drawn, of which the longest is taken; and past how many legs, from crossing to crossing, no line goes.</summary>
    public int Draws { get; init; } = 14;
    public int LegsMost { get; init; } = 11;

    /// <summary>How many tiles from one pair of props to the next.</summary>
    public int PropsLeast { get; init; } = 6;
    public int PropsMost { get; init; } = 8;

    /// <summary>How far its rock goes beyond what is dug.</summary>
    public int Thick { get; init; } = 2;
}
