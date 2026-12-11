# 0023: A top is seen half a tile in from every edge, in stones, and its black fades in

- **Status:** accepted; it changes parts of 0022 (the top of a block alone and of a thin wall, how wide the
  rim is) and of 0021 (what of a top is seen, and how a wall's top is lit)
- **Date:** 2026-12-11

## Context

Decision 0022 drew a top as a lit rim of stones four to six pixels wide round a black middle, gave a block
alone a small dark dimple, and a thin wall a dark crevice along its top. The owner looked at it in rounds:

- The holes in thin walls were not liked. A plain top was tried and liked at first, then the owner asked for
  the stones back, all over: "We were working with some REALLY nice top textures that I loved - around the
  black centres - those pebble likes around the edges ... I think they should cover tops of the thin walls."
- The black should not be cut straight out of the rock: "keep black, but gradient it just a tiny bit with
  dark gray".
- A thin wall showed more of its top than a thick wall did before the black: "the black should begin further
  in", so that "you can see as far 'in' on the tops of thicker walls as in thinner ones".
- Then, on a picture with a whole tile of top seen from the sides: the band above a face, half a tile deep,
  "looks PERFECT", and "from all sides it looks pretty much like what I show between the blue lines". A face
  hides the near half of the top above it, so only half a tile of top shows there; nothing hides it at the
  sides.
- And when the next step cut the black out of a block two by two and the seam out of a thin wall: "Noo- this
  was so goood! ... this seemed simple and scalable logic". That version is this decision.

How the game looks is the owner's to decide, so this departs from the references on purpose where they differ:
the references' small blocks have some dark in their tops, and their lit edge above a face is four or five
rows, not eight.

## Decision

- **One rule for what of a top is seen.** A top is seen half a tile in from the edge it shows, and beyond that
  it fades into black. The edge it shows is open ground, or the top line of a face: a wall with a face counts,
  to the tops round it, as open in its near half, which its face hides (`TerrainPainter.Far`, `Seen`). It is
  measured in a straight line to the nearest such edge within two tiles, so round the corner of a room the
  black begins in a curve, and the black in the tile north of a face's band carries on from the band.
- **Stones in two rows along every edge**, as the band above a face has them. Each stone is a flat tone, one in
  four darker, with a line of the darker tone between stones and between the rows. The inner row breaks off
  stone by stone where the black begins (`NotchInside`), so the black's edge is a row of rounded stone ends.
- **So thin walls are covered in stones.** Half a tile from each side reaches all of a wall a tile wide; where
  the stones of its two sides meet, the inner rows' ends leave a seam of the darkest tones down its middle.
  A block alone, a band above a face, is all stones.
- **A block two tiles by two keeps a little black** in the middle of its top, as every mass does more than half
  a tile from its edges.
- **The black fades in.** After a line of the wall's darkest tone come a pixel each of three very dark greys
  (`Palette.Gloom`, leaning a hair to indigo as the other darks do), then black.
- **A wall's top is lit all over by the room it borders.** A quarter of a wall with nothing open on its side
  takes the mean of all the open tiles round the wall (`LightField`), so the half tile that is seen is lit,
  and a band above a face takes the room's light. Light still never passes through a wall.
- **The top no longer turns round a corner that is behind a face.** Beside a wall with a face, the ground across
  the corner below is hidden by that face on the screen, so it no longer cuts a notch in the top.
- **The art lab.** How dark a block alone's top is, and how many rows of top show above a face, are still
  measured and shown, but not scored against the references; an owner's rule, `whole-small-top`, holds the
  first at none. The strips the lab measures a top's edge in are moved to where the black now begins.

## Consequences

- Every wall shows the same depth of top, half a tile, from every side, and the black begins where it does
  above a face. The look is one rule, which scales from a block alone to a mass of rock.
- Rooms in a generated cave are framed by half a tile of stones; walls a player builds a tile thick are stones
  all over.
- Baking a chunk reads two tiles round every wall for the distance, which is what `TerrainPainter.Reads`
  allows. A thin wall's seam and a two by two block's black come from the rule and are kept as the owner liked
  them.
- If the owner wants a thin wall without its seam, or a small block without black, that is a change to this
  rule, to be shown first.
