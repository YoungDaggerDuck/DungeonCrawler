# 0073: A place is felt from its tiles

- **Status:** accepted (milestone 16); amends decisions 0046 (a biome may have no zone) and 0060 (a felt rule may be
  gated by the ground underfoot and counted near)
- **Date:** 2026-12-17

## Context

Decision 0060 made the biome felt at a place a function of the tiles round it: each biome's felt line sums its tiles'
counts over the 3 × 3 chunks round the place (or its own chunk), from the census, and the highest rank, then the
strongest, wins. A natural place (decision 0070) is far smaller than nine chunks: a glade is about 23 × 19 tiles, a
meadow 45 × 29. Counted over nine chunks it would be felt a chunk or more before its first grass and a chunk after its
last, and its border would be a chunk's edge, not its own outline. The owner wants the change of feeling to come with
the change of light ("some places like groves, meadows, etc. should almost feel like you got outside! And the above
then maybe back 'under ground' feel!"), so the name and the song must change near the rim of the sky.

The first plan had the plan say where it laid each place (`Plan.FeltPlaceAt`). The plan's second review asked for the
way 0060 itself asks: what is felt is what is there, so a place dug up, built over or made by hand on a text map is felt
as what its tiles now are.

## Decision

- **A biome may have no zone** (`BiomeKind.Zone = ""`): a biome of places. No zone lists it, so the map never gives
  it, generation never reads it, and `BiomeRules` gives it `Zone = -1` (`BiomeRule.OfPlaces`). It is refused, with a
  sentence, if it has no felt line, a felt line with no `Underfoot`, or any rule of generation (rock, ground, seam,
  patch, open, pits, loose, hollows, a share other than 1, a native). `Wall` and `Ground` are no longer required of every
  biome; a biome of a zone still must have them. `StructureRules` refuses a site in a biome of places.
- **A felt line may be gated by the ground underfoot** (`FeltRule.Underfoot`, ground tiles by name): it is felt at a
  tile only if the tile's own ground is one of them. One read of the world, through a flat array by tile id
  (`Feeling.Underfoot`).
- **A felt line may be counted near** (`FeltOver.Near` with a `Reach` of 1 to 15): its tiles are counted in every
  layer in the square of `Reach` round the tile, read from the world chunk by chunk, so a chunk not in the world counts
  nothing. It is counted only once a gate has passed, so off a place it costs one read; and it is one pass for every
  gated line that passed, into a kept array by tile id (`Felt`'s `nearCounts`), cleared after. Every near line of the
  tables is counted over the largest reach of them (`Felt`'s `nearReach`); the game's lines all say 8.
- **Reach 8, not the plan's 6.** The probe (`FeltTests.FeltRoundThePlacesOfThirtySeeds`, 30 seeds, 314,381 tiles of
  places) found, at reach 6, the grove's two doors felt as a meadow in nearly every grove: a door lies a tile outside
  the outermost grass, and petalfall begins six tiles in from that grass (three of grass, two of sky grass), further at
  a lobe's round tip. Nothing but grass and sky grass is within 6 of it, which is a meadow's look. At reach 8 no tile
  of 30 seeds is felt wrong. It is 17 × 17 tiles, about 290 reads a layer, on a place's own ground only.
- **Ranks above the map's.** The map's biomes rank 1 to 3; the meadow and the pond rank 4, the grove and the skywell 5,
  because their rims are grass and sky grass too and must win there. A meadow lies no nearer than 8 tiles to the
  petalfall, sky silt or spring water of another place in 30 seeds.
- **The four lines** (`Biomes.cs`), their `AtLeast` set from the probe's least score on each place's own tiles:

  | Biome of places | Underfoot | Counted within 8 | At least | Least seen | Rank | Song |
  | --- | --- | --- | --- | --- | --- | --- |
  | meadow (the meadow and the glade) | grass, sky-grass | sky-grass 1 | 12 | 33 | 4 | daylight |
  | grove | grass, sky-grass, sky-petalfall | sky-petalfall 1 | 3 | 6 | 5 | daylight |
  | skywell | grass, sky-grass, sky-silt | sky-silt 1, spring-water 1 | 4 | 9 | 5 | daylight |
  | pond | silt | still-water 1 | 6 | 41 | 4 | the cave's |

- **The spawn director leaves gated lines out** (`Felt.Strongest(x, y, gated: false)` in `Spawning.FeltNear`): it reads
  chunks' corners, which say nothing of a place. What comes to a place is judged by its ground in the census (decision
  0074).
- **Guards** where biomes are gone through by index: `BiomeMap.MiddlesOf` gives none and `NearestOf` nothing for a biome
  of places; `/go` and `/find` take its name as the structure of that name (the four share their names with
  structures); the console's lists of names, the world map and the art lab's biome sheet leave it out.

## Consequences

- A place is felt on its own ground and nowhere else, whoever made the ground: a field of sky grass made by hand on a
  text map is a meadow, grass with no sky over any of it is not, and a wall built on a meadow leaves its ground under it,
  which still counts. A test of what is felt at a place may use a text map.
- The name and the song change near the threshold of the light: walking at 4.5 tiles a second through seed 1's glade,
  the name comes 0.4 tiles past the first tile under the sky and goes 8.5 past the last; through a grove, 1.4 and 7.5.
  Going out it waits for the gate to shut at the last grass and then the second's hold of the place's name
  (`PlaceName.Hold`), so a place's name lingers a few steps into the cave.
- A tile felt as a place is not felt as the biome round it, so that biome's lines bring nothing onto it; with sky
  ground lit (decision 0072), a place under the sky is calm.
- On a place each frame reads about 870 tiles to feel it. `InterfaceCostTests` holds that 240 frames stood on grass
  allocate nothing; the cost is counted, not timed.
- A new biome of places is a line in `Biomes.cs` with no zone and a gated line; a new place that should be felt as
  one is ground that its `Underfoot` names.
