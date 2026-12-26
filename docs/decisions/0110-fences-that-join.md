# 0110. Fences that join: a post alone, a run by its neighbours, as high as the walls let them be

Status: accepted (the owner's choice, 22 December 2026). Replaces the look of the one fence (0019, 0037).

## Context

The owner: "they should be able to connect to other fences, etc. to look nice! Just one fence in the world looks like a
'pole'." Of eight drawn (`tools/mockups/look_fences.py`): "I love braided, white, and the one with x's - but there is a
see-through line from the vertical artwork for the x one - remove that. Also, for the fences, please compare to regular
world walls/block etc. to make sure the top-down angle is similarly high".

Measured on the game's own blocks, a tile's depth is 16 pixels and a wall a tile high shows a face of 16 pixels under 8 of
its top. The first fences were 17 to 21 pixels tall: taller than a wall.

## Decision

- **Three kinds**: the ranch fence (`fence`, kept by that name so that saves stand), the picket fence and the wattle fence.
  Drawn again at 12 to 13 pixels, their posts 16, in the same view (`tools/mockups/look_fences2.py`, whose `angle.png` sets
  them beside the game's blocks). The ranch's boards running away are one solid plank from post to post: no gap.
- **A fence joins what stands beside it to a side**: any fence (`TileKind.Joins`) and any wall. A run goes without posts where
  it can: a straight run across the screen has one every other tile, and away from it likewise. A tile alone is a post.
- **Its shape is a number of 256** (`FenceShape`), worked out as a chunk is baked and kept with what stands there
  (`StandingTile.Shape`); it reads two tiles out, as every terrain pixel does. Nothing of it is in the simulation. Pictures are
  put together from parts exported as code (`FenceParts`, `ObjectArt.Fences.g.cs`).
- **Its shadow is painted into the ground** (`TerrainPainter.Fences.cs`), the whole run's at once. Cast by each fence apart,
  as other things' shadows are, they would lie doubled wherever two meet.

## Consequences

There is no gate yet: a way through is a gap. Four fences of stone and a split rail are drawn and not built. A fence blocks
feet on its whole tile, as before, though it is drawn thin.
