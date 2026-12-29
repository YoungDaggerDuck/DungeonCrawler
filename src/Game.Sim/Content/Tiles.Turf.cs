// Rock that grass grows on (decision 0202; Tiles.cs is the hub). The owner, 28 December 2026, of three takes of it: "FUCKING LOVE all 3", and the day after: "there were also these grass covered walls that looked amazing of different sorts!
// We have to remember those as well". Each stands round places of its own, for some tiles, in place of the land's rock (Girdle.cs; Gen/Girdles.cs): earth with stones in it round a meadow, cobbles round a grove and a pond, great blocks along
// a green valley. Dug, each gives what it is of, and no grass.

namespace Game.Content;

public static partial class Tiles
{
    /// <summary>Cobbles under grass, and blocks; earth under grass is TurfEarthWall (Tiles.cs).</summary>
    public const ushort TurfCobbleWall = GemBench + 1, TurfBlockWall = GemBench + 2;

    /// <summary>True for rock that grass grows on: round a place under the sky its own ground is open to the sky (Girdle.Under).</summary>
    public static bool IsTurfed(ushort wall) => wall is TurfEarthWall or TurfCobbleWall or TurfBlockWall;

    static TileKind[] TurfKinds() =>
    [
        new() { Id = TurfCobbleWall, Name = "turf-cobble-wall", Title = "Cobbles under grass", Layer = TileLayer.Wall, Family = "stone", Under = "loam", Blocks = true, Health = 300, Threshold = 60, Drops = "stone" },
        new() { Id = TurfBlockWall, Name = "turf-block-wall", Title = "Rock under grass", Layer = TileLayer.Wall, Family = "stone", Under = "loam", Blocks = true, Health = 300, Threshold = 60, Drops = "stone" },
    ];
}
