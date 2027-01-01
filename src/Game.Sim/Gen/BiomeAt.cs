// What the biome map says of a tile (BiomeMap.cs): the zone it is in, by its place in the tables, and its biome.
// Near a border between two biomes of a ring it also names the other and a weight toward it, from 0 at the
// distance the blend reaches to a half at the border itself, over which the cave's openness blends; elsewhere the
// other is the tile's own, at weight 0. And whether the tile is in its zone's closing edge.
//
// On an island (decision 0163) the other may be no biome at all but solid rock (BiomeMap.Solid): toward a shore with no
// beach the caves close. And Coast says that the tile's rock is the coast's own: on land, in place of the land's, under
// the open sky for the first tiles from the water and under the land's roof after them (BiomeMap.CoastOpen, CoastRoofed);
// in the shallows, that rock stands in the sea there.
//
// Where two lands run into each other (decision 0173, Meeting.cs) they lie strewn in each other: Of says which of them a tile's rock is of, and On whose floor
// it has, and Cave after whose caves it opens, all of which elsewhere are the tile's own biome's. Along stretches of such a border there is something of the border's own: Border says which (its place in
// the rules and one more; 0 for none), State how green, dusted and hot it is there (Game.Content's Basalt), Paved whether the floor is the border's own too, and Room
// how much more open the caves are.

namespace Game.Gen;

public readonly record struct BiomeAt(int Zone, int Biome, int Other, double Weight, bool Closing, byte Coast = 0)
{
    public int Of { get; init; } = Biome;
    public int On { get; init; } = Biome;
    public int Cave { get; init; } = Biome;

    /// <summary>True in the belt where two lands lie strewn in each other: there is ground of the two there and of nothing else (the owner, 27 December 2026, of many side by side: "Why a mix of so many ground tiles?").</summary>
    public bool Strewn { get; init; }
    public byte Border { get; init; }
    public byte State { get; init; }
    public bool Paved { get; init; }
    public float Room { get; init; }

    /// <summary>On a far land's own shore (decision 0278): how many tiles it lies from the water, or from where that land ends if that is nearer; in the sea off it, how far inside that land's side; 0 past it.</summary>
    public byte Inside { get; init; }
}
