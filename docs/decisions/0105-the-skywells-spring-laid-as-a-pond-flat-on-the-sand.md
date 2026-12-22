# 0105: The skywell's spring laid as a pond is, flat on the sand

- **Status:** accepted (milestone 18); amends 0104
- **Date:** 2026-12-20

## Context

On the round spring of decision 0104 the owner said (20 December, 16:24): "The water should be more tile based here as
well please! See and learn from rest of our game! I do like the water, however, being a little on top of sand with
lighter color where they meet!" And then: "This water shouldn't be deep like the other though - so no "side of wall
down". But still tiled instead of this round shape we have now. Too round".

## Decision

- **The spring's tiles are laid as the meadow's pond's are** (generation 110). A `RingPool` lies in the sand
  (`RingedRule.Pool`, decision 0089): a run of two or three blobs, each 7 tiles across and 3 to 5 down. Its shape is
  then made one that reads as water. It lies at least two tiles in from the sand's edge, and holds 20 tiles at least.
  The sand is the place's middle now, not a band round the water. The place's lobes are 12 to 13 tiles.
- **It is painted flat, not sunk.** The spring water keeps its own look, with the pale line where it meets the sand.
  Its edge follows the tiles; the round shore of 0104 is gone. It has no bank face and no wall going down, which the
  meadow's pond keeps.
- **The palms stand round it**: within three tiles of the water, never at its very edge.

## Consequences

- `TenWorldsTests.SixWorldsHaveOases` checks that each oasis holds its spring (20 tiles at least) and its palms.
- A pool may lie off the middle of the place, leaving sand on one side, as the meadow's pond does in its grass.
