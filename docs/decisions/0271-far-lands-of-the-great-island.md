# 0271: Three far lands on the great island

- **Status:** accepted; how each looks was drawn first and is the owner's yes (338 to 340, 365, 366)
- **Date:** 2 January 2027
- **Adds to:** 0047, 0160, 0173
- **Amends:** 0160 (the island is no longer two lands and nothing else)

## Context

The owner, 31 December 2026: "New far lands then - incl islands"; of a marsh, "We also need larger swamp/mosh biome. Crocodiles, frogs that pull you in, etc."; of mushrooms, "Mushroom biome becomes its own large biome"; of snow, "Snow Hollow: Very relevant but should be refined and
placed in larger snow biome". And before that, of the map: "I want it substantially larger, and not as cut off biome by biome! … more like terraria, but our top down", and "don't have clockwise! Random worlds random placement".

## Decision

- **A far land is a line** (`Content/FarLand.cs`, `IslandShape.Far`): its biome, its share of the island's land, and how it lies: at a shore, out at an end over against that, or inland. Three stand in the table: **Reedmere** (the marsh, 11 %, at a shore), **Whitefell** (snow, 12 %, at an
  end), **the Underglow** (mushrooms, 10 %, inland).
- **Where they lie is the seed's** (`Gen/Island.Far.cs`): sixteen throws are drawn and the one with the most room for all three is taken, then each is grown from its middle over the island's coarse field, a cell at a time, the nearest first, the way made longer or shorter by a field of
  noise, until it is as large as its line says. So none is ever smaller than was promised, and none is a disc.
- None comes nearer than 470 tiles to the middle of the world, and 120 tiles of the home lands lie between any two. What lies round home still asks nothing of the island's field.
- **Each has its own ground, rock, plants and light, and runs into the land beside it** as any two lands do (0173). Two lie under the open sky, the third under a roof so broad that one forgets it: what grows in them grows in drifts and stands apart (`LooseRule.In`, `InWith`, `Apart`), and
  what lies in their floor (ice, peat, bog water) are grounds of their own with a bank round them (`GroundPatch`, `BiomeKind.Grounds`).
- **They are meant to be harder, not shut.** Nothing keeps anybody out. A player in copper who walks there is likely to lose, and may be lucky.
- Who lives in them: first our own creatures in the land's coat (snow wraith, marsh goblin, glow bat), two or three of their own (penguin, frosthorn, cap snail, spore mite), then everybody from home who belongs there (`Spawns.Far.cs`).
- Places in them are structures as at home, mostly grown in rings (`Structures.Far.cs`): a snow house with a camp, an old jetty, a ring of caps.

## Consequences

- Generation goes to version 320 (320 to 339 are milestone 30's).
- To know the island's field takes some 50 ms, and with the far lands 92 to 124: it is worked out on a quiet thread as a world opens, so nobody waits for it.
- A new far land is a line in `IslandShape.Far`, a biome in `Biomes.Far.cs`, its tiles, its looks and its light (`Daylight.On…`), a page of spawn lines, a song and sounds of its own. `FarLandTests` and `FarLivesTests` ask of every one of them that it is there, as large as it should be,
  and that somebody comes.
- What they give to take home is nearly all still plain stone and wood. That is the next step: the items of each land.
