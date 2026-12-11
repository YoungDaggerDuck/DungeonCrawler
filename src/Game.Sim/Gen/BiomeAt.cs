// What the biome map says of a tile (BiomeMap.cs): the zone it is in, by its place in the tables, and its biome.
// Near a border between two biomes of a ring it also names the other and a weight toward it, from 0 at the
// distance the blend reaches to a half at the border itself, over which the cave's openness blends; elsewhere the
// other is the tile's own, at weight 0. And whether the tile is in its zone's closing edge.

namespace Game.Gen;

public readonly record struct BiomeAt(int Zone, int Biome, int Other, double Weight, bool Closing);
