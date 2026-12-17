# 0047: The biome map: zones from the centre out, sectors the seed turns, a warp, borders that wander and blend

- **Status:** accepted; the radii, rounds, shares, warp, wobble and blend are numbers for the owner to judge by feel
- **Date:** 2026-12-11

## Context

The guide's [model] (§8.8) gives the world's shape: the first biome a circle round the centre, a ring shared by
two more, a great wall, outer biomes beyond it in sectors that the seed turns, key places at random angles along
set distances. A tile's biome must come from the seed alone, the same in any order and on every machine (§2
rule 10), so no arctangent may decide it: `Math.Atan2` comes from each system's own C library.

## Decision

- **The shape is a table of zones** (`Content/WorldShape.cs`, `Zone`): each a name, how far from the centre it
  ends (or without end), how many rounds its sectors go, and how many tiles before its end it closes. The first
  zone begins at the centre and is the first area (96 tiles, `Plan.Radius`); each other begins where the one
  before ends; only the last is without end. A zone is filled by the biomes of the table that name it
  (decision 0046). "Zone", not "layer": `TileLayer` and the collision `Layers` have that word.
- **A tile's biome** (`Gen/BiomeMap.cs`, the plan's, pass 1 of decision 0045):
  1. A tile inside the first area's radius (x² + y² < 96², in `long`) is in it exactly: no warp, no noise.
  2. Past it, the tile's place is moved by a **warp**: two fields of noise (2 octaves, a wavelength of 64 tiles),
     across and down, the vector **clamped to a length of `WorldShape.Warp`** (8 tiles) with a square root, so
     an edge moves by at most 8 in any direction. The tile is in the first zone after the first whose outer edge
     is beyond the moved place, and never in the first.
  3. In a zone of several biomes, **sectors** go round `Rounds` times, each biome taking its share in table
     order, turned by the seed: each zone's turn is `Hash.Mix(seed, Hash.Text(zone name))`, a whole number of
     bearing units, so a zone added before it moves nothing. The sector comes from the **bearing** of the moved
     place, rounded to a tile, with a **wobble** of its own added: a third field of noise, at most
     `WorldShape.Wobble` (16) tiles across.
  4. **A border is where the biome changes**, not where a sector ends: with uneven shares, two sectors of one
     biome side by side have none between them. Within `WorldShape.Blend` (10) tiles of a border the tile also
     names the biome over it and a weight toward it, a half at the border and nothing at 10 tiles.
- **The bearing** (`Gen/Bearing.cs`) is whole numbers, 65536 to a turn: the quadrant by the signs, then
  min·8192/max within the octant, in `long`. It never goes back as the true angle goes round (100,000 points
  sorted by `Math.Atan2`, in a test only); axes and diagonals are exact; a quarter turn adds exactly 16384, so
  four sectors are exact quarters whatever the turn. It is within 4.1° of the true angle, and runs
  8192·(1 + t²) units a radian (t = min/max within the octant), twice as many at a diagonal as at an axis: so
  the wobble and the blend are turned into bearing units by that slope and the radius
  (`Bearing.UnitsPerTile`), and they are their stated tiles all round. `Bearing.Point` goes the other way.
- **Kinds switch at the moved line; caves blend across it.** A tile's wall, ground, seam and patch are its own
  biome's: the painter already lays two kinds of wall among each other's stones (decision 0022), and where
  grounds meet the higher rank reaches into the lower (0013). Openness is a margin (threshold − field); near a
  border the cave opens where (1 − w)·margin + w·margin of the other > 0. With w = 0 that is the tile's own
  margin exactly, so the first area is version 3 to the bit. A cavern narrows into the other biome's tunnels
  instead of meeting a wall along the border. A biome that never opens counts as rock by a margin of 1.
- **Bands are solid**: a biome with no open rule never opens (the rimstone band, the great wall).
- **A zone may have ways of its own** (`Zone.Ways`, a ridged field: open along the field's middle, in narrow
  winding ways), one field across the whole zone, opened by the Ways pass as planned ways are, so no pit is
  dug in one. Being one field, a way runs on over a border between the zone's biomes and joins their caves:
  without them, mossdeep's caverns were islands and a border between biomes was often rock from side to side
  (a walk from mossdeep into cinderways found no way on foot). The ring has them (26 tiles, under 0.08); the
  first area's ways are the plan's chambers and passages. Milestone 13's plots add planned passages on top.
- Only `+ − × ÷`, square roots and floors are used, which IEEE makes exact; `Floor(v + 0.5)`, never `Round`.
- **Mapped onto the model** (§8.8: first biome 140, ring to 450, wall 450–520, pieces of 64): the first area's
  96 is kept and the rest scales by about 0.7. The model's piece of 64 tiles survives as the plot, the unit of
  planning (milestone 13); the 16-tile chunk stays the unit of making (decision 0019). Zones and sectors are in
  tiles, tied neither to chunks nor to plots.

## Consequences

- With uneven shares a sector is within about 12% of its share (the bearing is not the angle); four sectors of
  two biomes are exact quarters. If uneven shares come to matter, a table of integer arctangents fixes it.
- Tests hold the map with tables of kinds the game already has (`tests/Support/TestTables.cs`): the bearing's
  order and exactness; two plans of a seed agree and another seed turns the sectors elsewhere; each biome holds
  its share; the zones are whole within the warp; round the ring at three radii, for a hundred seeds, the biome
  changes only near its four borders, within warp + wobble + 1 tiles of where they were before moving, once runs
  of a tile or two are taken into their neighbours (a circle's path zig-zags over a step of a border's
  staircase, and a tile here and there pokes over a border: the review of milestone 12, S2); across a border
  each tile names the other at about a half, the cave's openness steps little, and round every border, at the
  axes and the diagonals alike, about twice the blend's tiles a radius are weighted (which holds the bearing's
  slope, `ABearingTurnsByUnitsPerTileAcrossATile` too); and a
  biome added from its definition alone holds its share and its chunks hold its tiles.
- `BiomeMap.MiddleOf` finds a biome for the console and the art lab. What is there is always read from the
  tiles (decision 0048).
- **The map is where things begin.** It decides what generation makes at a place, from the seed and the place
  alone. It is not the biome a place *is* once the world is played: milestone 14 (m14-living, the owner's wish of
  11 December 2026) adds the biome *felt* at a place, counted from the tiles round it, which is what spawning,
  growth and spread will read. A place dug, built or grown over is felt as what it holds now; the map is never
  asked again for it but by generation and by tools that find a biome's ground (`/go`, `/find`, the art lab, the
  overview map).
