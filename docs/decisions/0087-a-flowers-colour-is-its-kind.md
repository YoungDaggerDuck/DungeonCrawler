# 0087: A flower's colour is its kind

Status: accepted
Date: 2026-12-18

## Context

The owner's flowers are clumps of several blooms together, each patch one colour (yellow, white, pink, violet,
magenta, peach, and spikes of blue), with open grass between the patches. Ours were one kind, `flowers`, whose picture
came from its place by the chessboard: a design fixed its colour, two side by side never took the same design, so
colours mixed tile by tile and a patch of one colour could not happen (review 2, S5 and S6; the lead's note after
review point 2).

The plan (§2.7) kept one kind and gave a tile its colour from its place (`BloomOf`, the nearest point of a jittered
grid). But the patches are to be strewn by the rules of nature (decision 0080) as groups, and a picture may read no
further than two tiles (and the art knows nothing of groups): a group that straddled two cells of the grid would be two
colours. The owner's word of 18 December also asks that what grows be things in the grass, not part of it: a patch the
player picks, and that comes back, should come back as it was.

## Decision

- **Each colour is a kind of its own**: `flowers` (yellow, the first there was), `flowers-white`, `flowers-pink`,
  `flowers-violet`, `flowers-magenta`, `flowers-peach`, and `blue-spikes` (`Tiles.FlowerKinds`). A line of a place that
  strews a group of one letter strews a patch of one colour, exactly, with no rule in the art.
- **Each has stems of its own kind** (`Tiles.StemKinds`), all with the same picture by design: the kind is what
  remembers the colour, so a clump picked flowers again the colour it was (`Growths`: 5 to 9 minutes, as before).
- **All give the one item, `bloom`**, one or two. Blooms by colour, if dyes or the like ever want them, are a later
  decision.
- **A clump is five to seven blooms**, three or four pixels across, each lit on its upper left with a heart of another
  colour, on short leafy stems, all inside its tile: it lies flat (`ObjectArt.Flowers.cs`). It is laid by rule from a
  design number; six designs a kind. Blue spikes stand (20 by 24, three designs) and are walked through.
- **Nothing is mirrored any more** (`ObjectArt.Mirrors` is 1 for every kind): a mirrored bloom is lit from the upper
  right. Side by side, two clumps take different designs by the chessboard, as before.
- **No two kinds share a petal tone** (`Palette.Buttercup`, `Daisy`, `Rose`, `Lilac`, `Magenta`, `Peach`, `Spire`), each
  among `TerrainPainter.FlatRamps`, so a flower at a wall's foot steps down its own ramp.

## Changed in art round 24 (version 86)

The owner said their second picture "has better coloring", and it is strewn with flowers of every colour; the lab's
`bloom-share` read a screen of ours at 0.6 % against their 1.1 to 2.6. A meadow's flowers are now half as many again,
and **the rarer colours are strewn first** (pink, violet, magenta, peach, then white and yellow), each patch still two
tiles clear of another colour, so each finds its room: on the mean 23 tiles of pink, 17 of violet, 11 each of magenta and
peach, 24 of white, 19 of yellow and 12 of blue spikes, 14 % of the open grass (it was 8). Strewn last, magenta and
peach had found room for one or two tiles in some meadows. `NatureTests.FlowersStandInPatchesOfOneColour` holds 4 to 18 %.
A screen now reads 1.3 % by `bloom-share`.

## Consequences

- Twelve new kinds of tile (56 to 67). Nothing strews them until step 11, where the meadow's, the glade's and the
  grove's flowers become groups by colour (generation version 82).
- The plan's `BloomOf` and its test `LikeColoursLeanTogether` are not built: patches of one colour are held by the
  strewing's own tests at step 11.
- `flowers` is yellow now, so until step 11 the glade's and the grove's flowers are all yellow.
- Tests: `MeadowArtTests.AClumpOfFlowersIsSeveralBloomsOfOneColour`, `TakingTests.FlowersPickedComeBackTheSameColour`.
