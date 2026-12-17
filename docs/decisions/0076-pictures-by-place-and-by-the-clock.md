# 0076: Pictures by place and by the clock, and what comes back

- **Status:** begun (milestone 16, steps 12 and 13: what stands, a flat light, petals); what comes back in step 18. How the trees look, how large they are and whether their crowns sway are the owner's to judge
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
- **A flat light is a light.** `ChunkBaker.Bake` lists a light in the chunk's `Lights` whether it stands or lies flat,
  and lists a flat one in no list of what stands: the pale lily lights the pond round it with its stamp, as the
  simulation's census already counted it. Its halo is drawn in the halo pass where its picture's `GlowCentre` falls when
  the picture is laid in its tile (`ObjectArt.FlatSpot`). `ObjectArt.Halo(kind)` gives a light's halo, its radius and
  colour: a flame's as before (15, warm), a lily's 9 and its own pale blue-green.
- **Petals in the air** are the client's alone, nothing stored. `ObjectArt.Sheds(kind)` gives a blossom tree three. A
  petal is a hard-edged picture of 2 by 2 or 3 by 2 pixels in two of the blossom's tones (`ArtLibrary.Petal`, painted
  once). Where it is (`ObjectArt.PetalAt`) is a function of the clock and the tree's place: it falls from the crown with
  a sway from side to side, in a loop of four to six seconds, out of step with the next by a hash, and is hidden for the
  last part of the loop, lying on the grass among the petals painted there. It goes into the standing pass on the base
  line of where it will land, so it is in front of what is north of that and behind what is south, lit as the ground
  there is. At most three quads a tree in view (`WorldRenderer.PetalsDrawn`); nothing is made a frame. A tree held
  still (`CrownsSway` off) sheds none.

## Consequences

- A grove is no row of copies, and a meadow's flowers never match side by side.
- `WorldRendererTests.ACrownSwaysByTheClockAndNothingIsBakedAgain` holds the sway, the same trunk under every frame and
  that nothing is painted again; `ATreeHidesWhatIsBehindItAndIsHiddenByWhatIsInFront` the crown's place in the depth.
- A new kind with designs or frames is a line in `Designs`, `Mirrors` or `Frames` and its pictures; a kind whose frames
  are a crown's is named in `ObjectArt.Sways`; a new flat light needs nothing more; a kind that sheds is a line in
  `Sheds`.
- `PlaceLightTests` holds the lily's light, its listing and its halo, and the petals' count, their fall and that a grove
  of them makes nothing in 240 frames.
