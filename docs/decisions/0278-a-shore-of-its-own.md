# 0278: A land may have a shore of its own, and snow keeps off sand

- **Status:** accepted; how the shore looks is the owner's to judge (picture 336)
- **Date:** 1 January 2027
- **Adds to:** 0160 to 0168 and 0271

## Context

The owner, 1 January 2027: "Maybe also some rules so snow biome never meets sand biome straight againts each other? Seems a little counter intuitive hehe". Whitefell came down to the island's one beach, which is warm sand; the coast's own rock stood there on sand too, valleys of sand
ended against the snow, and an oasis could lie beside it.

## Decision

- A far land may name a shore of its own (`FarLand.Shore`, `Shallows`, `Shelf`): biomes with no rock, as the island's are. Whitefell's is the **Rimestrand**: black sand, some of the land's snow and bare earth on it, pebbles and bleached wood in it, and ice the sea has thrown up, clear as
  glass, by handfuls; plates and hills of ice in the water, which the waves break on as they do on rock.
- Such a land has a beach wherever it comes to the sea, no rock of the coast's own, and its shore goes on for `ShoreOut` (40) tiles past its edge, bare black sand with nothing of the cold on it. Then, by lobes and single tiles, the warm sand begins.
- **Nothing made of warm sand lies near such a land** (`BiomeMap.OffSand`): a valley of sand ends short of it, no oasis and no grotto stands there; and it runs into the land beside it over a belt of 16 tiles instead of up to 60, so that no snow lies strewn far out.
- How far a tile lies inside that land's edge is told with its biome (`BiomeAt.Inside`), so that a loose thing or a patch may ask for it (`Past`).
- The sea has a second bed and a second row of tones for such shallows (`SeaLook.Cold`, `SeaChunk.Chill`): colder and bluer over black sand, running into the warm water over some tiles. Everything that moves in it is the same.

## Consequences

- `FarShoreTests.SnowKeepsOffWarmSand` asks it of whole lands: the nearest warm sand lay 17 to 36 tiles from any snow in eight worlds. It also holds that no snow touches the sea.
- A new cold land, or any that should not meet something, takes the same three names. Only sand is kept off so far; what else may not touch is a question of `OffSand` and `Tiles.IsWarmSand`.
- Generation stays at version 320 of milestone 30, which has not been pushed.
