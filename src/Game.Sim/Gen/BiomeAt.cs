// What the biome map says of a tile (BiomeMap.cs): the zone it is in, by its place in the tables, and its biome.
// Near a border between two biomes of a ring it also names the other and a weight toward it, from 0 at the
// distance the blend reaches to a half at the border itself, over which the cave's openness blends; elsewhere the
// other is the tile's own, at weight 0. And whether the tile is in its zone's closing edge.
//
// On an island (decision 0163) the other may be no biome at all but solid rock (BiomeMap.Solid): toward a shore with no
// beach the caves close. And Coast says that the tile's rock is the coast's own: on land, in place of the land's, under
// the open sky for the first tiles from the water and under the land's roof after them (BiomeMap.CoastOpen, CoastRoofed);
// in the shallows, that rock stands in the sea there.

namespace Game.Gen;

public readonly record struct BiomeAt(int Zone, int Biome, int Other, double Weight, bool Closing, byte Coast = 0);
