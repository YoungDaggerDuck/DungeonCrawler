# 0070: Natural places are structures, grown in rings

- **Status:** accepted (milestone 16). Each place's look and sound, its name, how big and how often it is, and how a
  place under the sky ends, are the owner's to judge by feel (`docs/work/m16-natural-places/owner.md`)
- **Date:** 2026-12-17

## Context

The owner (17 December 2026): "In addition to structures let's have some natural phenomenon occurring in their
respective (or new) biomes! Eg an oasis, a cherry blossom forest, a meadow, a pond, etc." And, at the heart of it:
"While the game is 'underground' per se, some places like groves, meadows, etc. should almost feel like you got
outside! And the above then maybe back 'under ground' feel! It's like a cohesive world containing it all!"

Structures (decisions 0052 and 0053) are already lines of a table, laid into letters from their own generator,
placed by the plan in the first area and by plots in the ring, the same whichever chunk is made first, joined to the
cave and reached by walking and digging what a stone pick breaks. A natural place needs all of that and a shape no
stamp, grid of rooms or joined pieces gives: round, broad, in bands from its edge inwards.

## Decision

- **A natural place is a structure of a fourth form, `StructureForm.Ringed`**, with a `RingedRule` (`Content/
  RingedRule.cs`, `RingBand`, `RingStrewn`, `RingLies`), laid by `Gen/Forms/Ringed.cs` from the structure's own
  generator, in whole numbers only. So `Laid`, the `Lay` pass, plots, sites, clearings and joining place it with no
  placing code of its own, and a new place is a line of `Structures.cs`.
- **Its shape is a few round lobes in a row** at a set step, each a radius drawn between two numbers, strayed a
  little; every number drawn before anything is decided. So a place's size is its rule's (a meadow's sky is 39 to 45
  tiles across), and broad places lie across, as the screen does.
- **Bands by depth.** A tile's depth is one more than the fewest steps to any of its eight neighbours to a tile
  outside the place; each band takes a span of depths, the last the middle. So every band is one piece and joins
  along its sides. A band names its ground (or, on the outside alone, a wall), so whether a tile is under the sky is
  the band's choice of ground (decision 0072). `StructureRules` refuses a ground not under the sky inside one that
  is: the sky of a place is whole, with no moat.
- **Doors** (one or two, on sides of their own): the outermost tile of the place nearest the middle of a side, and
  the `?` beyond it becomes `+`; inwards, a band of wall is cut through (`G`), and the first tile feet stand on is `@`.
  So `/go meadow` stands the player in its doorway, looking in. A ringed place's floor (what `G`, `@` and `+` lie
  on) is its outermost band feet stand on; it names none of its own.
- **Strewn things** (flowers, trees, reeds, lilies) are letters of the place's legend that lay a band's ground with an
  object, strewn over its band one tile in so many (a roll for every tile, used or not) or by a count (each given
  `Ringed.Tries`, 8, tiles), kept apart, never on `@`, a way in or the tile inside a door. **What blocks never cuts the
  walk**: before a thing that blocks is written, the tiles feet stand on are flooded from `@` with that tile taken
  out, and it is given up if any is no longer reached. So every bank and glade is walked to from the door, by
  construction. A count is a wish: in a crowded band one thing may find no tile (a grove has 19 trees, not 20, in 5
  lays of 2,000).
- **A place's letters are its own legend's**, naming tiles (a place is laid the same in any biome); seven fixed letters
  for the grounds of natural places let tests write them as text maps (decision 0071).
- **Placed as any structure.** In the first area a glade (about 20 by 15 under the sky) and a pond, one each, first
  in the table, the larger first, because the first area places in table order and a shrine fits anywhere. In the ring:
  a pond in one plot of mossdeep in three, a meadow in four, a grove in five; a skywell in one plot of cinderways in
  four. A ringed kind gets no more tries than any structure (`Plot.PlaceTries`): where it does not fit, nothing is
  placed. Measured (`PlaceTests.EveryPlaceStandsWhereItsRulesSay`): a glade in 199 first areas of 200, a pond in all;
  of the plots that roll it, a meadow stands in 0.35, a grove 0.44, a pond 0.63, a skywell 0.73, so a world's ring
  holds about 3 meadows, 4 groves, 9 ponds and 7 skywells. No broad meadow stands in the first area: a rectangle of
  49 × 33 fits there in about one seed in twenty, and the glade is the first taste of outside.
- **The edge of a place under the sky is its outer band**, the owner's to choose. Built: a fringe of three tiles of
  grass that the day does not reach, falling off into the dark (decision 0072). Black tops (sky ground runs to the
  rock: the meadow's line without its first band, its radii 3 less) and turfed rock (a first band of `turfrock-wall`,
  cut through at the door) are one line of the definition each. Choosing either reopens bays along the outline: with no
  fringe, a round place meets the cave only where m13's rectangle bays reach it.
- **The bays' draws** (milestone 13's last review): `Clearing.BaysOf` hashed a bay's place, distance and radius from
  places that coincide for the first bay, so its distance and radius always went together. Now one number is hashed for
  the rectangle and each draw reads its index and a role of its own.
- **The version** is milestone 16's range, 60 to 79 (amending decision 0050's list): 60 for the pond and the bays, 61
  for the glade, the meadow, the grove and the skywell. `PlotTests`' most map lookups a plot makes is raised on purpose
  to 4,000 (2,046 measured: a plot that rolls a meadow, a grove and a pond asks the edges of their rectangles on every
  try).
- **Room for later, not built** (the owner: places a better pick reaches): `Reach.Breaks` is already a number against a
  wall's threshold; a shell is a band (a harder wall with its way in left uncut is one flag on the rule); a biome whose
  rock is harder holds everything in it behind that tier with no rule at all.

## Consequences

- A natural place costs what a structure costs: laid once per plot or site, a flood of the guard per thing that blocks
  (about one a tree, `PlaceTests.WhatBlocksNeverCutsTheWalk` prints it).
- The first area of every seed changes (a pond, and the shrines move), and the golden worlds are pinned again.
- `ReachTests` walks every tile of every natural place feet stand on from its door, in 200 whole worlds.
