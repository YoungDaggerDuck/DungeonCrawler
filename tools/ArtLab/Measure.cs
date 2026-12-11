// One thing that can be measured of a picture: a name, what it says, which kinds of subject it is taken from,
// and the measuring itself. Measures.cs is the table of them.

namespace ArtLab;

/// <param name="Name">Short and fixed: scores are kept under it.</param>
/// <param name="Unit">What the number is in, for the report.</param>
/// <param name="What">A sentence saying what it measures and which way is which.</param>
/// <param name="Kinds">The kinds of subject it is taken from.</param>
/// <param name="NeedsExact">True if it looks at single art pixels, so that an averaged reference part cannot give it.</param>
/// <param name="Of">The measuring. Nothing when the subject is too small or lacks what the measure needs.</param>
public sealed record Measure(string Name, string Unit, string What, string[] Kinds, bool NeedsExact, Func<Subject, double?> Of)
{
    /// <summary>How a reading is judged against what the references show.</summary>
    public Sense Sense { get; init; } = Sense.Within;

    public bool AppliesTo(Subject subject) => Kinds.Contains(subject.Kind) && (subject.Exact || !NeedsExact);
}

public enum Sense
{
    /// <summary>Good when it is within what the references show.</summary>
    Within,

    /// <summary>Good when it is no more than the references show: less is as good. For faults, such as noise.</summary>
    AtMost,

    /// <summary>Taken and shown, never scored.</summary>
    Shown,
}
