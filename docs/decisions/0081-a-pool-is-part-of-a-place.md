# 0081: A pool is a part of a place

Status: accepted
Date: 2026-12-18

## Context

The owner's second picture has a small pond in the meadow, and they like it more than the first's: wide, shallow,
teal, with pads on it, reeds and stones at its bank and a cut of earth under its north bank. The game's dark pond
(Hushpool) is a place of its own, in the dark, lit by its lilies; the skywell's spring is its middle band. A ringed
place's bands run in from its outline, so water as a band would sit at the meadow's very middle and take its shape.

## Decision

- **A pool is a part of a ringed place, not a place and not a band** (`RingedRule.Pool`, `Content/RingPool.cs`). It
  lies inside one band, laid after the doors and before anything is strewn (`Ringed.Pool`), from a generator of its
  own made from the place's nature, every number drawn before anything is decided. So the place's own generator gives
  what it gave, and the shapes and doors of every place are as they were.
- **Its water is `pool-water`**: a ground that is an edge, under the sky, of the family of water. Feet stop at it, a
  shot crosses it, nothing is built on it, `/go` never lands in it, lapping is heard beside it, and the sky of the
  place stays whole. Its fixed letter in text maps is `&`.
- **Its shape** is one or two lobes side by side. A lobe is a disc squashed (`Squash`, in halves: (2dx)² + (Squash ·
  dy)² under (2r + 1)²) and laid again a tile further down (`Deepened`), so it has four rows, the outer two a tile
  shorter at each end. The meadow's is 7 to 12 tiles across and 4 or 5 down, in two meadows of three; the glade's is 7
  by 4, in about three glades in ten. It keeps `Inset` tiles of its band between it and the band's edge, takes no
  tile reserved for a way in, and is kept only if the walk from the door still reaches every tile feet stand on.
- **What was tried and dropped.** The plan's squash of 2 gave a lobe of radius 4 rows of 5, 9, 9, 9 and 5: corners cut
  two tiles square. Three rows (7, 9, 7) ended in a spike of water a tile wide at each end; with the spike given back,
  as a band's spur is, the pool was a rectangle. Four rows have neither.
- **Lines may be strewn on it and by it**: `On` may name the pool's letter (lily pads, `Where = OffShore`: water on all
  eight sides), and a line on its band may ask for `Where = AtWater` (reeds, a few pebbles). Trees, logs, stumps and
  boulders keep clear of it (`Off = "…w"`), so no crown hides it.
- **It is painted as every water is**, by how far a pixel lies from its bank (`WaterLook`), in a teal of its own
  (`Palette.Pool`) with a pale line at the bank. `WaterLook.Cut` is new: under a north bank, four pixels of earth
  (`Palette.Bank`) with a stone in one cell of five, in place of the bank's rim and shade.
- **`lily-pads`** lie flat on it, six designs, two with a pink lily and one with a peach bud. They give no light (the
  day lights this water) and are never taken: no feet reach them (decision 0086's table).
- **Reeds and the fanleaf are pulled by hand now** and leave `cut-reeds` and `cut-fanleaf`, from which each grows back
  in 3 to 6 minutes: the last two of decision 0086's plants.

**Changed after review 4 (S1):** the meadow's lobes lie in one row (`Strays` 0), so two lobes make a capsule 7 to 12
tiles across and 4 down with no notch in its shore; `PoolTests` holds that each row is one stretch of water. The
line at the bank is the water's own darker tone, and its light is a short stroke a pixel in from the bank, on one
stretch in seven.

**Changed in art round 24:** the shore is weighed over five tiles each way, not three (`TerrainPainter.RoundShore`,
`RoundReach` 2.3 tiles), so the steps between the pool's rows no longer show as notches: the capsule of tiles is drawn as
the owner's oval. A pixel still reads no tile more than two from its own; the cut under a north bank asks the shore up to
four pixels above its tile from the tile's own weights. From the bank in, the water is a step darker (the line and the
shallows are of the body's darker tones), the bank's shade on it, so nothing pale rings it.

## Consequences

- Generation version 83. Four new kinds (73 to 76).
- A meadow's middle is its pool's in two of three, so a lone tree stands there less often (in 39 of 200 lays;
  `NatureTests` asks for one in ten and more, where it asked for one in five).
- **Its shore is drawn round** (`WaterLook.Round`, round 21, the lead after review point 3: the pool was a blocky
  plus with a pale rim like an outline). A pixel is water where the water's tiles, weighed round it by a smooth bump
  over the three tiles across and down (`TerrainPainter.RoundShore`), come to half and more: so a corner is an arc
  and a step of a tile a slope, and the shore runs through the bank's tiles as well as the water's. It reads one tile
  out. The bank's blades end at the shore, the cut of earth lies under it wherever a bank is within four pixels north,
  and the line at the bank is the water's own tone with a short stroke of light here and there. Tiles stay what they
  are to feet: the shore moves five pixels at the most from a tile's edge, at corners.
- Tests: `PoolTests`; `ArtLabTests.WaterIsNeverBlackAndShowsNoGrid` for pool water; `AmbienceTests` (lapping);
  `FeltTests` round every place; `ReachTests`.
