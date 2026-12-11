# 0037: The first loop: roots, loose stones, a workbench and a stone pick; rimstone; generation versions 2 and 3

- **Status:** accepted
- **Date:** 2026-12-11

## Context

Before this, a new player could get earth, torches, fences and moss, and nothing of stone: the wooden pick's
harm (50) is under stone's threshold (81), which is how decision 0019 closed the first area. Crafting needs
something to craft from that a player can really get, and a reason to: the stone pillar the first playable
rings a wooden pick off.

## Decision

- **Roots** lie on earth floor beside earth walls: one strike of a wooden pick (health 40, threshold 0; bare
  hands take twenty) leaves two wood (`TileKind.DropCount`). **Loose stones** lie beside stone walls and now
  and then on open floor: one strike of anything, bare hands too, leaves one stone. Both lie flat
  (`TileKind.Flat`): they block nothing and are painted with the ground, inside their own tile, so whatever
  stands on them is drawn over them (`TerrainPainter.FlatObjects`); they are in no list of what stands. In a
  wall's shadow their pixels step down their own ramp as far as the shadow is deep, as the floor darkens.
  Roots are thick arches lit along their tops; loose stones are in the stone's lighter tones, dark only at
  their feet, so that on lit clay they read as stones and not as holes.
- **A workbench** is made by hand (6 wood, 2 stone) and set down like a fence: it stops feet and not shots.
- **A stone pick** is made at a workbench (2 wood, 3 stone): harm 140, so stone breaks in eight strikes and
  earth in two. With it a stone sword (2 wood, 4 stone; its blow harm 20), fences (3 wood for two), a wooden
  pick (4 wood) at the bench, and torches by hand (wood and moss, two at a time).
- **Rimstone** stands past the first area where solid stone stood (threshold 400, health 2000, dropping
  nothing): no item there is can break it, so the area stays closed by the game's own rules now that stone can
  be dug. The ring of rock at the area's edge stays earth and stone, which the stone pick digs. Its looks are
  tones only (decision 0022), darker and bluer than slate, and held to the rule that a wall stands off its own
  ground.
- **Generation** decides a tile's rock first (`ChunkGen.Rock`) and then, on open ground outside the start
  room, what lies loose, from the rock of the four tiles beside it (`ChunkGen.Litter`): roots one in nine
  beside earth, loose stones one in four beside stone and one in thirty on open floor away from walls, each
  from a salt of its own, by integer hash only. `Make` works out the rock of a chunk and a tile round it once;
  `Tile` does the same for one tile; a test checks they agree.
- **The start room** has four roots round its earth and five loose stones round the pillar's foot, away from
  the tiles the first playable's script uses: just what a workbench and a stone pick need (8 wood, 5 stone),
  so that no new player is ever stuck, whatever the cave round the room holds. A test checks it against the
  recipes and over 600 seeds. The cave holds more, for torches, fences and a sword. (A first draft gave the
  room half of a workbench, to send the player into the cave; one seed in 600 then had nothing more within 60
  steps, and a new player must never be stuck.)
- **`Plan.GenVersion` was 2, and is 3.** The golden worlds are pinned with it, and a rule holds every golden
  world to the start room's own roots and stones and more within 60 steps (6 roots and 8 loose stones at
  least), and to nothing loose but at the foot of its own rock or on open floor. CI published builds of
  version 2 with a start room of two roots (at 83a378f) and, after the start room was changed to four roots and
  five loose stones, with the new room too (at cf4b004 and c0d06e8). So a chunk whose `MadeBy` is 2 may hold
  either start room: version 2 names two generators. The guide (§8.8) remakes golden worlds only with a rise in
  the version, so it was raised to 3 and the golden worlds pinned at 3; from 3 on, `MadeBy` names one generator.
  (Their hashes are those of the start room as it is now: the version is not in them.)

## Consequences

- "No new player is ever stuck" holds for every world begun from version 3 on. A world begun with the 83a378f
  build keeps its start room of two roots, since a chunk is never made again once saved (checked); one begun
  with the later builds of version 2 has the new room.
- Worlds saved before keep their chunks as they were made (each chunk records the version that made it):
  roots and loose stones appear only in ground not yet seen, and the solid stone past their area stays stone
  until a chunk there is made anew. Before any release, that is acceptable.
- The numbers marked by feel (the pick's harm, the recipes' costs, how often things lie loose, the station's
  reach) are the owner's to turn.
- The roadmap's "second rock to reach" is rimstone: the next pick is its key.
