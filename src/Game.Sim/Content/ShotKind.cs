// A kind of shot: one line of the table in Shots.cs (engine guide §8.5). A shot is a thing of its own: it
// flies straight at a speed for a time, and what it does on meeting something is in its numbers.

namespace Game.Content;

public sealed record ShotKind
{
    public required string Name { get; init; }

    /// <summary>The sound of loosing it, and of its landing on a wall (names in the client's sound library).</summary>
    public string Sound { get; init; } = "";
    public string Lands { get; init; } = "";

    /// <summary>Tiles a second.</summary>
    public double Speed { get; init; } = 15;

    /// <summary>Seconds it flies. Its range is its speed times this.</summary>
    public double Life { get; init; } = 0.8;

    /// <summary>The radius of the circle that is swept along its path, in art pixels.</summary>
    public double Radius { get; init; } = 2;

    public double Harm { get; init; }

    /// <summary>The speed it throws what it hits back with, in art pixels a second.</summary>
    public double Push { get; init; } = 80;

    /// <summary>True if it goes on through a creature it has hit.</summary>
    public bool Pierces { get; init; }

    /// <summary>
    /// True if it comes back to the one who loosed it (decision 0114): half its life out, or at the first wall, it turns and
    /// makes for them, and may hit on its way home what it hit on its way out.
    /// </summary>
    public bool Returns { get; init; }

    /// <summary>How many times it may turn off a wall or a creature before the next meeting ends it.</summary>
    public int Bounces { get; init; }
}
