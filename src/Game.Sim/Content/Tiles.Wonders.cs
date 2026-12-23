// The tiles of the wonders (milestone 20): the water of the Starwell (decision 0125), which is a hand deep, so that whoever comes there walks on it and rings run out from every step; the five that sleep on its
// bottom, and its middle. Tiles.cs is the hub.

namespace Game.Content;

public static partial class Tiles
{
    public const ushort StarWater = 151;

    /// <summary>Star water with a star asleep on its bottom: its state is which of the five. Woken, it is the next kind: the star is up, over its place.</summary>
    public const ushort SleepingStar = 152;
    public const ushort WokenStar = 153;

    /// <summary>The middle of a Starwell, and the same once its gift has been given.</summary>
    public const ushort StarHeart = 154;
    public const ushort StarHeartGiven = 155;

    static TileKind[] WonderKinds() =>
    [
        new() { Id = StarWater, Name = "star-water", Title = "Star water", Layer = TileLayer.Ground, Family = "shallows" },
        new() { Id = SleepingStar, Name = "sleeping-star", Title = "Star water", Layer = TileLayer.Ground, Family = "shallows" },
        new() { Id = WokenStar, Name = "woken-star", Title = "Star water", Layer = TileLayer.Ground, Family = "shallows" },
        new() { Id = StarHeart, Name = "star-heart", Title = "Star water", Layer = TileLayer.Ground, Family = "shallows" },
        new() { Id = StarHeartGiven, Name = "star-heart-given", Title = "Star water", Layer = TileLayer.Ground, Family = "shallows" },
    ];

    /// <summary>True for the water of a Starwell, whatever lies on its bottom: walked on, and nothing is built on it.</summary>
    public static bool IsStarWater(ushort ground) => ground is >= StarWater and <= StarHeartGiven;
}
