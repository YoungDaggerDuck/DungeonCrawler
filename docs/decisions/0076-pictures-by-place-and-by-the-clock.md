# 0076: Pictures by place and by the clock, and what comes back

- **Status:** begun (milestone 16, step 12: what stands); a flat light and petals come in step 13, what comes back in
  step 18. How the trees look, how large they are and whether their crowns sway are the owner's to judge
- **Date:** 2026-12-17

## Context

A natural place is many of a few things: a field of flowers, a grove of trees. One picture a kind would put the same
cluster on every tile and the same tree in a row, which breaks the style's rule that nothing repeats (style rule 4).
The engine guide (§5.8) notes that the model's trees sway, and §5.10 that what moves is drawn from the clock and
nothing is stored. What stands is drawn each frame from a chunk's list (decision 0021): a frame of it is another
picture of the atlas, so movement costs no repainting.

## Decision

- **Designs by place.** `ObjectArt.Designs(kind)` says how many pictures a kind has, `Mirrors(kind)` whether it is
  mirrored, `Frames(kind)` how many frames. A tile's picture is `ObjectArt.PictureAt(kind, x, y, frame)`: its design by a
  hash of its place from the half of the list that goes with its square of the chessboard (as the ground's details
  choose, `TerrainPainter.DetailOf`), so two side by side never match, and mirrored by another bit. Flowers have six
  designs and are mirrored; their stems two. Nothing is stored.
- **Trees** (`ObjectArt.Trees.cs`), measured first against references 09, 10 and 11 (`docs/art/log.md`, round K): a
  blossom tree is 34 across and 42 high in a picture of 36 by 44, its trunk's foot at the middle of the bottom, about
  twice a figure high and two figures across, its crown 70 % of it. Three designs, each drawn from a line of action
  (a trunk leaning and bending, its boughs, a crown of five uneven masses lit as spheres from the upper left, clumped
  edges, blossom in clusters), with no circles and no mirrored halves. **Trees are not mirrored**: the plan had them
  mirrored, but a mirrored tree is lit from the upper right against everything else. The bare tree is the same three
  trunks with bare boughs and buds; its design at a place is the blossom tree's, since `PictureAt` gives both the same.
- **Crowns sway.** A blossom tree and a greatfern have three frames (`ObjectArt.SwayFrames`): the crown a pixel to the
  left, in the middle and to the right over the same trunk. `WorldRenderer.ObjectFrame` takes the frame by the clock,
  a step every 0.9 s (`SwayStep`) through left, middle, right, middle, each tree out of step with the next by a hash of
  its place; a flame's frames are as they were. `Look.CrownsSway` turns it off in one line; it sets the renderer's own
  `WorldRenderer.CrownsSway`, which a test may make otherwise, so no static is written. Held still, a crown shows its
  middle frame. Swaying paints no chunk again.
- A tree is taller than a figure and hides one standing behind its crown, by the base line as everything that stands.

## Consequences

- A grove is no row of copies, and a meadow's flowers never match side by side.
- `WorldRendererTests.ACrownSwaysByTheClockAndNothingIsBakedAgain` holds the sway, the same trunk under every frame and
  that nothing is painted again; `ATreeHidesWhatIsBehindItAndIsHiddenByWhatIsInFront` the crown's place in the depth.
- A new kind with designs or frames is a line in `Designs`, `Mirrors` or `Frames` and its pictures; a kind whose frames
  are a crown's is named in `ObjectArt.Sways`.
