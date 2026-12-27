// The warm lagoon (milestone 24, decision 0176; Tiles.cs is the hub): warm water on black sand, at the border of Mossdeep and the Cinderways (Structures.Lagoon.cs; the mock-up is tools/mockups/borderland2.py). Its sand is what was ground off basalt; its boulders are the same stone,
// with moss over some of them, on the shore and in the water.
//
// Its water comes out of the rock by the block. A spring is a kind of rock, as hard as mossrock: from a cleft under the edge of its top the water falls down its own front and breaks at its foot, and springs side by side run together into one broad fall. The owner, 27 December 2026, of a waterfall that ran
// over the rock: "waterfall wont work imagine player wants to mine that block etc... Although I love the look of it?" So a spring is taken with a pick like any rock, and set into a wall wherever one likes, and water comes out of it there.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort SpringWall = 310, BlackSand = 311, BlackIsle = 312, LagoonWater = 313, BlackBoulder = 314, IsleStone = 315, LagoonPads = 316;

    /// <summary>True for ground of the warm lagoon: its sand, its island and its water.</summary>
    public static bool IsLagoon(ushort ground) => ground is >= BlackSand and <= LagoonWater;

    static TileKind[] LagoonKinds() =>
    [
        new() { Id = SpringWall, Name = "spring-wall", Title = "Spring stone", Layer = TileLayer.Wall, Family = "spring", Under = "loam", Blocks = true, Health = 300, Threshold = 60, Drops = "spring-stone" },
        // Under a sky of its own, dim and cool (the client's Daylight.AtLagoon). It lies lowest of the caves' grounds: loam and ash are blown over it.
        new() { Id = BlackSand, Name = "black-sand", Title = "Black sand", Layer = TileLayer.Ground, Family = "earth", Rank = 3, Sky = true },
        // The same sand where there is water all round it: nobody comes there.
        new() { Id = BlackIsle, Name = "black-isle", Title = "Black sand", Layer = TileLayer.Ground, Family = "earth", Rank = 3, Edge = true, Sky = true },
        // Warm, and milky with what it brings out of the rock; it shines a little by itself.
        new() { Id = LagoonWater, Name = "lagoon-water", Title = "Warm water", Layer = TileLayer.Ground, Family = "water", Edge = true, Sky = true },
        new() { Id = BlackBoulder, Name = "black-boulder", Title = "Black boulder", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        // The great stone on an island, over two tiles. No feet come near it, and no pick.
        new() { Id = IsleStone, Name = "isle-stone", Title = "Great stone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 2 },
        // Pads and a lotus here and there, where it is still. Out of reach, as on any water.
        new() { Id = LagoonPads, Name = "lagoon-pads", Title = "Lily pads", Layer = TileLayer.Object, Family = "leaf" },
    ];
}
