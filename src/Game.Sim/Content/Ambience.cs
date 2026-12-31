// The ambience (decision 0075): what kinds of tile give of themselves, a line each (AmbientRule.cs). Wind runs over
// grass under the sky and birds call far off; boughs rustle and a bird sings in them; still water laps; the sea washes up its shore. The
// numbers are a first try for the owner to judge by ear. Each sound's tape, at the slowest its pitch strays to, is
// no longer than its most voices times its shortest wait, so no swell cuts the last (SoundTests).

namespace Game.Content;

public static class Ambience
{
    public static readonly AmbientRule[] All =
    [
        // (Wind is three long tapes over one another, so that it neither comes nor goes.)
        new() { Sound = "wind.grass", Family = "grass", Sky = true, Shortest = 2.5, Longest = 2.8, Full = 120, Level = 0.28 },
        new() { Sound = "bird.far", Family = "grass", Sky = true, Shortest = 3, Longest = 8, Full = 120 },
        new() { Sound = "rustle.bough", Family = "bough", Shortest = 2, Longest = 5, Full = 6 },
        new() { Sound = "bird.song", Family = "bough", Shortest = 4, Longest = 9, Full = 6 },
        new() { Sound = "lap.water", Family = "water", Shortest = 0.8, Longest = 1.6, Full = 30 },
        // A spring that falls out of a rock (decision 0176), one tape running into the next: near it is heard all the time, and from as far as a wall of a room.
        new() { Sound = "pour.spring", Family = "spring", Shortest = 1.0, Longest = 1.3, Full = 5 },
        // The sea (decision 0162): a wave on the shore every few seconds, two at a time at the most, heard from well inland as a far wash.
        new() { Sound = "wash.surf", Family = "sea", Sky = true, Shortest = 2.4, Longest = 4.2, Full = 90 },
        // The sites (decision 0213), none of which lies beside another: bees about their hives, crystal that rings of itself, warm water, a drop from the roof into a lake nobody sees, and flowers that smoulder.
        new() { Sound = "hum.hive", Tile = "hive", Shortest = 1.0, Longest = 1.3, Full = 2, Level = 0.75 },
        new() { Sound = "ring.crystal", Tile = "crystal-", Shortest = 2.6, Longest = 7, Full = 12, Level = 0.6 },
        new() { Sound = "glug.spring", Tile = "hot-spring", Shortest = 0.8, Longest = 1.9, Full = 20 },
        new() { Sound = "drip.lake", Tile = "blind-water", Shortest = 1.8, Longest = 5, Full = 40 },
        new() { Sound = "gulp.snores", Tile = "gulp", Shortest = 3.2, Longest = 4.4, Full = 1, Level = 0.6 },
        new() { Sound = "kettle.simmers", Tile = "kettle", Shortest = 1.5, Longest = 2.9, Full = 1, Level = 0.55 },
        new() { Sound = "smoulder.poppy", Tile = "fire-poppy", Shortest = 1.2, Longest = 3.4, Full = 12, Level = 0.5 },
    ];

    /// <summary>Every name it gives.</summary>
    public static IEnumerable<string> Names => All.Select(rule => rule.Sound);
}
