# 0011: How light is worked out and laid on

- **Status:** accepted; changed in part by 0014: walls take no light of their own, and light has a fine grid
- **Date:** 2026-12-10

## Context

The guide (§5.9, §5.10) gives the design, and marks it new: a value to a tile worked out on the CPU from stamps
along lines of sight, a bounce, a multiply over the ground, vertex colours for what stands, glow drawn after the
light, and halos. It leaves open where sources come from, how far the field reaches, and what a flame's flicker
is made of.

## Decision

- **Light is the client's.** What gives light, how far and in what colour is content (`LightKind`, a field of a
  tile kind). How bright a place is, is worked out in `Game.Client/Rendering` and the simulation never asks.
- **`LightStamp`** is one source's light: the stepped curve (1.00, 0.89, 0.52, 0 at 0, 19, 41 and 100 per cent of
  its reach), on wall tops with no shadow, and on open tiles by the share of four lines, to points just inside
  the tile's corners, that cross no wall. The walls in the stamp's square are read once, so the lines never ask
  the world.
- **`LightField`** is the frame's light over the tiles that can show, and one more all round. Stamps are added in
  their colours, each channel is capped at 1, and light bounces three steps into shadow at half strength a step.
- **Still sources** come from the baked chunks' lists, out to the furthest reach (10 tiles) past what can show.
  A still source's stamp is kept by its place and dropped when a tile changes inside its square, or when a chunk
  comes or goes. **Moving sources** are handed to `Draw` each frame, and their stamps are made afresh from the
  exact place.
- **The ground** takes the field as a picture, a pixel to a tile, where a wall's pixel is the mean of the open
  tiles beside it. It is drawn smoothed into a canvas of one dot to an art pixel and then multiplied over the
  ground at the game's scale with point sampling, so light steps in whole art pixels. A test renders at scales 1
  to 6 and checks that each is the first enlarged.
- **What stands** takes one colour a quad: a wall's top its own, its face the floor south of it, an object the
  floor at its tile's middle, a mover the floor blended at its feet.
- **Glow** is a second picture of a thing's lit pixels, drawn after everything, at its owner's depth, in the
  depth mode that tests and does not write. **A halo** is a painted disc in a few flat steps with a checked edge
  between them, added with `Lighter`, so it keeps the art's grain.
- **A flame's flicker** is drawn from the clock: its strength wanders by smooth noise of the time and a number
  from its place. Nothing is stored, and `--calm` stops the clock.
- **The player carries a small light** (`LightKind.Carried`), so the dark is never total where they stand.
- `WorldRenderer.Lit = false` shows everything at full brightness: for the overview, and for tests of shape.

## Consequences

- A frame with a few torches works out no stamp at all while nothing changes: only the adding, the bounce and one
  small upload are done each frame.
- Unlit is black, as the guide says. The art is what a thing looks like in full light, and light can only take
  away. The first art was painted too dark for that, and the lit cave is dim; the next milestone repaints it.
- **To be revisited.** The owner's reference screenshots show wall tops black, with only a thin lit rim, and walls
  drawn on their own tiles. The guide's "a wall takes its light on its top, with no shadow" lights a whole disc of
  rock round a torch in flat squares, which is not that look. The next milestone changes what a wall's top takes,
  with its own decision record.
