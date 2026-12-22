# 0108. The oasis in the desert: sand to its rock, clear water that moves, grass near the water

Status: accepted (the owner's asking, 20 December 2026). Amends 0104, 0105 and 0106.

## Context

The owner, over the mock-ups `tools/mockups/look_water_alive.py` (A3) and `tools/mockups/look_oasis10.py`: "Make the
water more dynamic and alive! And a bit see through showing eg seashells below!", "remove those huge griddy waves",
"remove the animation around the very edges", edges "less square more natural! Like our actual in game blocks and
corners", and of the ten oases: "This is nice! Implement but have grass patches specifically closer to the water rather
than further away! And oasis spawns in desert biomes - so may more sand around!"

## Decision

- **Sand to the rock.** The skywell has one band, its sand (`sky-silt`); the bands of grass are gone, and its lobes are
  broader (16 to 18): about 1,000 to 1,250 tiles of sand. Its spring lies near the middle (`RingPool.Middle`: the
  middle of its shape on the deepest tiles of its band). Generation 112.
- **The spring is clear** (`WaterLook.Clear`, `ClearLook`, `TerrainPainter.Clear.cs`): the sand is seen through it, most at
  the shore and a third of it in the middle; shells, a starfish and pebbles lie on the floor, by the tile's place. Every
  colour is one of the look's few. Its tones are the mock-up's made a little bluer, by what the warm day takes from
  them, so that lit they are the mock-up's.
- **Its shore is its tiles with their corners rounded** (`WaterLook.RoundReach` 0.9). The weighing is over each pixel of
  the tiles round it, as the mock-up's is, and is read back into pixels by a table (`Tight`); weighing whole tiles, as the
  old oval did, left corners nearly square. It reads two tiles out, as every terrain pixel. Feet still go by tiles.
- **Light moves on it** (`Rendering/Ripples.cs`): ripples and glints by the clock and the tile's place alone, coming round
  every 5.28 s, drawn on the ground before the light. They keep six pixels from the shore, so the edge is still. They are
  the client's: nothing is saved, hashed or in the simulation. The baker lists a chunk's tiles of clear water.
- **Patches of grass lie near the water** (`TileLook.DetailsNearWaterOneIn`): one sand tile in three within two tiles of the
  spring may hold one, one in two hundred further off. They are painted flat, as the grass's rare details are (0096).

## Consequences

Worlds of generation 111 are refused (0050). There is no desert biome yet: the skywell stands in cinderways, whose ground
is ash, so the sand ends at the opening's rock. The art lab's `no-repeat` does not ask the spring, whose floor is a tile
repeated. Another clear water needs only a `ClearLook`.
