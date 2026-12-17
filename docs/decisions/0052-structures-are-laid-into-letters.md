# 0052: Structures are definitions, laid into letters when placed, and stamped by every chunk they touch

- **Status:** accepted; how each structure looks and what it is called are the owner's to judge. Changed in part by
  0062: a biome's native creature, what a `C` holds, is now a line of its table (`BiomeKind.Native`), and the life
  rules a `C` came before are retired
- **Date:** 2026-12-11

## Context

The owner asked for structural and scalable setups for structures and world generation (11 December 2026). The
guide (§8.8) has set-piece rooms stamped in as pieces are made, a structure that spans chunks coming from the plan
with each chunk stamping its own part, and what generation places recorded as lists in the world. Until now the
only set piece was the start room, written as text and stamped by the `Lay` pass (decision 0045). The plan for
milestones 12 and 13 (`docs/work/m12-world/plan.md`, §3) asks for structures in three forms, all laid into the
biome's own letters.

## Decision

- **A structure is a line in a table** (`Content/Structures.cs`, `StructureKind`, data only): its name and title,
  its form (`StructureForm`), what defines that form, letters of its own (`Legend`), and where it stands
  (`StructureSite`: a biome by name, and how many in the first area or one plot in how many elsewhere, decision
  0053). `WorldTables` gains `Structures`; a test can hand the plan tables of its own. A new structure is a line
  there, with no code round it changed.
- **One table of letters** (`Gen/Letters.cs`); `TextMap` reads its fixed letters from it:
  - fixed letters mean the same everywhere: `#` `e` `.` `,` `t` `f` `r` `o` `O` `%` `;` `k` `j` `b` `h` `d` `g` and a
    space for a pit;
  - letters relative to the biome a structure is laid in are upper case: `W` its wall, `S` its seam's wall (its
    wall if none), `G` its ground, `P` its patch's ground (its ground if none), `L` its light (the first thing it
    lays loose that glows, else a torch: `BiomeRule.Light`), and `C`, a place for a creature on its ground;
  - `+` its ground and a door: one on the structure's edge is a way in that a passage joins (`Door`), one inside
    only ground; `@` its ground and where `/go` stands the player; `?` whatever the cave has there;
  - a kind may add letters (`StructureLetter`): each layer a tile by name, or a relative letter's meaning for that
    layer, or nothing; a wall always stands on its own ground (decision 0046);
  - a kind may name a floor of its own (`StructureKind.Floor`, a ground tile): then its `G`, `L`, `C`, `+` and `@`
    stand on that, not on the biome's ground. The gate and the barrow, built of stone, name stone, so that where the
    player stands, a door, a light or a guardian is not a square of the biome's earth in a stone floor (the first
    review; the gate's own letter `i` for its lights went with it). A floor that is no ground is refused.
  A relative letter laid in no biome, and a letter of neither table, are refused with a sentence. In a text map,
  which is laid in no biome, any letter not fixed is still earth ground and a mark.
- **The forms produce letters; laying is one path.** A form, drawing from the structure's own generator, gives a
  rectangle of letters: a **stamp** (`Gen/Forms/Stamp.cs`) is its rows, in one of eight turnings (a quarter turn
  clockwise so many times, then mirrored) if it may turn, so its doors, its `@` and its `C` turn with it. Once a
  place is chosen, the letters are resolved in the biome there into `Laid` (`Gen/Laid.cs`): the three layers of
  every tile it writes, a mask for `?`, its doors with the way out of each, its `@` and its `C` places. Doors are
  found in rows of letters one way only (`Door.In`), for a stamp, a piece, a key place and a laid structure alike. A
  door lies on the floor of the tile inside it, where that is a floor the structure lays: a gate's way out on the
  rimstone of its way, not a square of another ground (the second look).
- **A grown structure** (`Gen/Forms/Grown.cs`, its rule `Content/GrownRule.cs`) grows rooms over a square grid of
  slots: a walk from a slot on the grid's edge goes on to a neighbour not yet entered, chosen by its generator, or
  back where none is left, a room in each slot entered (so large inside, its walls inside the slot), joined to the
  room it was entered from by a way one tile wide, across then down or down then across; until so many rooms stand
  or no slot is left. Each step enters a slot or leaves one, so it takes at most 2 · slots² steps. The first room has
  a way straight out across the grid's edge to a door, and the `@`. Every slot entered is the biome's rock but for
  its room and ways; a slot never entered is the cave (`?`). One room in so many holds a light in a corner, one in so
  many a `C`. The first is the **warren**: four slots of eight a side, four to seven rooms of 3 to 5 tiles inside, a
  light in a room in three, a `C` in a room in two, in one plot of cinderways in three. (With only a wall between
  its rooms and the cave the den blurred into the cave round it; cut into a mass of rock it reads as a den.)
- **A joined structure** (`Gen/Forms/Joined.cs`, its pieces `Content/StructurePiece.cs`: rows with doors on their
  edges, a weight, and whether it is one to enter by, which holds the `@`) begins with an entry piece, chosen by
  weight and turned; one of its doors, chosen too, is the way in, and nothing is joined in a strip three tiles wide
  straight out of it. Each other door, first opened first served, is met by a piece chosen by weight among the
  others, turned, with a door facing it, set with that door beside the open one, if it overlaps no piece, keeps off
  the strip and leaves the whole within the kind's `Spread`; its other doors are opened in turn. A door is given at
  most 8 pieces (`Joined.MostTries`) and no more than 24 are joined (`MostPieces`); a door no piece meets becomes the
  wall beside it, two doors met the floor inside them, and the way in, if it is not on the edge of the whole, runs
  out to it walled. The first is the **barrow**: an entry hall, corridors, turns, crossings and tombs of stone (the
  fixed letters, so it is built of stone in any biome), lit by the biome's light, a tomb's two `C` its guardians'
  places, within 36 tiles, in one plot of mossdeep in four.
- **Every chunk stamps its own part.** The `Lay` pass (pass 5) lays, in this order: a planned torch; the placed
  structures, each tile but `?` (`Cell.Laid` is set there, so nothing lies loose inside a structure but on its
  `?`); and **the start room last**, which overrules everything in its rectangle and lets nothing lie loose in it,
  `?` included. A placement is decided from the seed alone before any chunk asks for it, so a structure across
  chunks is the same whichever chunk is made first (`StructureTests`).
- **The tables are resolved once** (`Gen/StructureRules.cs`), when a plan is made, after the biomes: a name given
  twice, a biome that is not there or is solid rock, a site counted the wrong way for its zone, a letter that means
  nothing, a stamp that is not a rectangle or has not one `@`, no door, or a door at a corner or inside, a legend
  letter that is a letter already or names a tile of the wrong layer, a grown structure with no rule, no room, or
  rooms that do not fit a slot with their walls, and a joined structure with no pieces, none to enter by, a piece
  with no door, a door at a corner, a wall inside a door, or a place to stand in a piece not to enter by, are refused
  with a sentence.
- **Joining moves into `Gen/Joining.cs` unchanged** (decision 0019's: the place nearest anything joined, by a bend,
  the other bend if the first crosses what it may not, then the next nearest), taking what it must keep off as a
  function. The plan's passages draw as they always did; the golden worlds showed nothing moved but the new
  shrines and their passages.
- **`C` marks a place, not a creature.** At the owner's direction (11 December 2026), milestone 14 brings a spawn
  director, and a biome felt from the tiles; generation's life rules are interim (decision 0049). So `C` is a place
  where what a structure is built to hold stands, and where a guardian or a spawner may stand later; the plan's
  lists keep every `C` of every structure placed. The creature a `C` holds is the biome's native creature,
  `BiomeRule.Native`, resolved in one place, `BiomeRules` (today its first life rule's), so that milestone 14 changes
  it in one line (the lead's word from m14's plan). It is put there when the structure's chunk is first made
  (`Life.In`: after the plan's creatures, before the biome's life rules, which pass those tiles), so a barrow's tombs
  hold mossbacks and a warren's rooms cinderbacks, once (generation version 26). A shrine and a gate hold none.
- **The first structure: the shrine**, a stamp of 9 × 9: a room cut into the biome's rock, a floor of its patch
  round a pillar of its seam with loose stones at its foot, two lights, one door. Two stand in the first area
  (decision 0053).
- Generation version 20, the first of milestone 13's range (decision 0050); 23 with the warren; 24 with the barrow;
  26 with what structures hold; 27 with milestone 12's review fixes merged, the golden hashes covering what lives in
  their chunks. A passage keeps a
  tile off what a structure lays, not off its whole rectangle, so it may run through the cave a structure leaves
  (`Laid.WritesNear`).

## Consequences

- A structure that will not do fails when the plan is made, with a sentence, never in a chunk.
- What a structure lays is checked against its letters, not against its biome's rules: the golden rules skip laid
  tiles and check instead that every structure placed is there as laid and can be walked into from the start.
- The art lab's sheet `structures.png` shows each kind in each biome it stands in, for seed 1.
