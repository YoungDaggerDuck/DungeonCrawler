// A line of errands (decision 0156; the owner, 25 December 2026: "some should be "lines" where you do one thing, then they ask for next, then next, etc. Some simple, some hard, some requiring combat, some requiring exploration"): one person of the tavern, and what they ask for, one
// thing after the other. ErrandLines.cs holds them.

namespace Game.Content;

/// <param name="Name">What a save calls it.</param>
/// <param name="Who">Whose line it is.</param>
/// <param name="Title">What the book calls it.</param>
/// <param name="Errands">What they ask for, in order.</param>
public sealed record ErrandLine(string Name, Folk Who, string Title, Errand[] Errands)
{
    /// <summary>It begins once so many errands have been done, of any line.</summary>
    public int After { get; init; }

    /// <summary>And once these lines are done to their end, by name.</summary>
    public string[] Needs { get; init; } = [];
}
