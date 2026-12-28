// The ambience (decision 0075): what kinds of tile give of themselves, a line each (AmbientRule.cs). Wind runs over
// grass under the sky and birds call far off; boughs rustle and a bird sings in them; still water laps; the sea washes up its shore. The
// numbers are a first try for the owner to judge by ear. Each sound's tape, at the slowest its pitch strays to, is
// no longer than its most voices times its shortest wait, so no swell cuts the last (SoundTests).

namespace Game.Content;

public static class Ambience
{
    public static readonly AmbientRule[] All =
    [
        new() { Sound = "wind.grass", Family = "grass", Sky = true, Shortest = 1.6, Longest = 3.0, Full = 120 },
        new() { Sound = "bird.far", Family = "grass", Sky = true, Shortest = 3, Longest = 8, Full = 120 },
        new() { Sound = "rustle.bough", Family = "bough", Shortest = 2, Longest = 5, Full = 6 },
        new() { Sound = "bird.song", Family = "bough", Shortest = 4, Longest = 9, Full = 6 },
        new() { Sound = "lap.water", Family = "water", Shortest = 0.8, Longest = 1.6, Full = 30 },
        // A spring that falls out of a rock (decision 0176), one tape running into the next: near it is heard all the time, and from as far as a wall of a room.
        new() { Sound = "pour.spring", Family = "spring", Shortest = 1.0, Longest = 1.3, Full = 5 },
        // The sea (decision 0162): a wave on the shore every few seconds, two at a time at the most, heard from well inland as a far wash.
        new() { Sound = "wash.surf", Family = "sea", Sky = true, Shortest = 2.4, Longest = 4.2, Full = 90 },
    ];

    /// <summary>Every name it gives.</summary>
    public static IEnumerable<string> Names => All.Select(rule => rule.Sound);
}
