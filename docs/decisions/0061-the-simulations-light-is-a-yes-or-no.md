# 0061: The simulation's light is a yes or no, worked out from the tiles

- **Status:** accepted
- **Date:** 2026-12-17

## Context

Milestone 14 (`docs/work/m14-living/plan.md`, §3.4) brings creatures that come of themselves, at random, by rules
(decision 0062). The owner's brief says they never come on a lit tile or in a lit home the player made: light is the
player's shelter. Until now the simulation never asked how bright a place is: `LightKind` said so, and light was the
client's alone (`LightField`, decision 0014), worked out each frame over the view, with the light the player carries
in it and flicker from the clock. The guide (§8.2's lesson) says the simulation never reads what the client works out
for the window, and the client's light is that.

## Decision

- **A tile is lit** (`Census.Lit(x, y)`, `Sim/Census.Lights.cs`) when an object that gives light (`TileKind.Light`)
  lies within `LightKind.LitShare` (0.6) of its reach of it, measured from middle to middle in tiles, with no wall on
  the line between the two middles (`Collision.Clear` with `Layers.Terrain`). That is 4.5 tiles for a torch and 2.7
  for a glowcap. At 0.6 of its reach a light's curve (`LightKind.Curve`) is down to about a third.
- **It is a yes or no from the tiles alone.** The light the player carries does not count; neither does flicker, the
  clock or a creature's own light. The client's `LightField` is never read.
- **It reads the census's lists of lights** (decision 0060): the objects that give light in each chunk, kept up to
  date through the world's one door. Only the 3 × 3 chunks round the tile are read, which holds while no light's lit
  reach is a chunk (16 tiles) or more; the spawn table (`SpawnRules`) refuses a light whose lit reach is.
- `LightKind`'s sentence "the simulation never asks how bright a place is" is changed to say this.

## Consequences

- A lit place is what the tiles say, the same on every machine and in every window, and saved with them: nothing of
  it is saved or hashed itself.
- A torch's lit tiles are a little smaller than the pool of light the player sees round it. The difference is the
  dim edge of the pool, where a creature may come.
- A brighter light later (a lantern of 16 tiles) needs the census to read more than the 3 × 3, or a cap on its lit
  reach; the table check says so before it can be wrong.
- Tests: `CensusTests.APlaceIsLitOnlyByALightItCanSee`.
