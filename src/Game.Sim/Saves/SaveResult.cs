// What a save did (Saving.cs): whether it was all written, why not if it was not, the region files as they now
// are on the disk, and which changes it wrote, so that the main thread can mark them written (Regions.Saved)
// and let go of what it kept in memory only until it was written.

namespace Game.Saves;

public sealed record SaveResult
{
    /// <summary>The number of the save.</summary>
    public int Save { get; init; }

    /// <summary>True if every file was written, world.json last.</summary>
    public bool Done { get; init; }

    /// <summary>Why not, if it was not: the file system's own words.</summary>
    public string? Problem { get; init; }

    /// <summary>The region files written, as they now are.</summary>
    public IReadOnlyList<RegionData> Written { get; init; } = [];

    /// <summary>The chunks written, by place, with the change each was copied at.</summary>
    public IReadOnlyList<(int Cx, int Cy, long Stamp)> Chunks { get; init; } = [];

    /// <summary>What it could not carry over from the files it wrote again: which chunk, and why.</summary>
    public IReadOnlyList<string> Lost { get; init; } = [];

    /// <summary>How long the worker took to write it, in seconds.</summary>
    public double Seconds { get; init; }
}
