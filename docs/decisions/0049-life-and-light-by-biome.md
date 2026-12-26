# 0049: Life and light by biome: creatures from a chunk's tiles as it is made; light is what a biome lays that glows

- **Status:** accepted; how many glowcaps and creatures, and the cinderback's numbers, are the owner's to judge by
  feel. **The life rules are interim** (the owner, 11 December 2026): milestone 14 (m14-living) brings a spawn
  director that puts ordinary creatures at random by biome and by what is round them, as the game is played;
  generation then keeps only what a place is built to hold. Nothing more is added to these rules before then.
  **The life rules are retired by decision 0062** (milestone 14, generation version 40): ordinary creatures come of
  themselves by the spawn table, and a biome names only its native creature, what a structure's `C` holds. The
  glowcaps, the light and a creature wearing another's figure stand as decided here.
- **Date:** 2026-12-11

## Context

A biome is a line in a table (decision 0046). The brief asks that it name its light and its creatures as it
names its rock, and keeps new creatures out of scope beyond what a biome needs to show it works: one may wear the
mossback's shape with tints and numbers of its own. Until now every creature was put by the plan, in its
chambers, when their chunk was first made (decision 0019); one put far away is kept with its chunk and never
let go (decision 0026).

## Decision

- **What lives in a chunk** is worked out when it is first made, from its finished tiles (`Gen/Life.cs`,
  `Life.In(plan, chunk)`): first the plan's creatures in that chunk, in the plan's order, then, tile by tile in
  reading order, on open ground with nothing on it, the life rules of the tile's biome (`LifeRule`: a creature
  by name, one open tile in N, a salt of its own). The first rule whose roll passes wins. A roll is an integer
  hash of the place, so the same chunk made twice gets the same creatures. `Generation` puts them in as it
  makes the chunk, through `Mobs.Spawn`, which draws no chance. A chunk brought back is never made, so nothing
  is put in it twice; its creatures come back with it (decision 0026).
- **A biome's light is what it lays loose that glows**, and its structures' torches (milestone 13). A loose
  rule may lay an object that has a light (`TileKind.Light`); the renderer already lights every such tile, and
  keeps a still light's stamp until a tile changes inside its square.
- **The glowcap** (`glowcap`, a tile of the object layer): a cluster of pale-stemmed mushrooms whose caps shine
  sea-green, its glow picture; a still light of 4.5 tiles. It stands and blocks nothing; one stroke takes it up
  for moss; its family is wood (the sound families m11 answers). Mossdeep lays it at the foot of mossrock one
  tile in 8, and out on its loam one in 90.
- **A biome with nothing that glows is dark**: cinderways lays only stones. The dark is the owner's to judge.
- **A creature may wear another's figure** (`CreatureKind.Figure`, a name; "" for its own): the client paints its
  figure's shape in a palette kept under its own name (`CreatureArt`). "Figure", not "Body": every mob already
  has a `Body`. The **cinderback** wears the mossback's, with a shell of cinders and embers where the moss was:
  60 health, 4 armour, a little slower, leaving stone. Cinderways has one on an open tile in 350, mossdeep a
  mossback in 500. In the art lab a creature that wears another's figure is held to every rule and shown, not
  scored: its shape is scored through the figure it wears.
- Generation version 5.

## Consequences

- **Interim.** The owner wants creatures to come at random by biome and by criteria, not from set points, and the
  world to live: things grow and spread, even far away, and a biome is felt from the tiles round a place, not only
  from where it is. That is milestone 14 (m14-living): a spawn director at run time, a biome felt from counted
  tiles, growth and spread with catch-up. When it comes, ordinary creatures (the mossback and the cinderback of
  `BiomeKind.Life`) move to the director, and generation's `Life.In` keeps only what a place is built to hold: the
  plan's creatures in its chambers, and those of the structures of milestone 13. The glowcaps, the light, and a
  creature wearing another's figure are not touched by it. Until then the life rules stay as they are here and
  are not extended.

- A new biome's creatures are a line in its table, and a new creature that wears an existing figure is a line in
  `Creatures` and a palette.
- Creatures of the ring stand where they were put until the player comes within four chunks (decision 0026).
- A screen thick with glowcaps makes several light stamps as its chunks arrive; the film at a border bounds the
  stamps a frame (decision 0051).
