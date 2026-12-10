# 0022: Rock is rounded and made of stones, and stands off the ground it is on

- **Status:** accepted; it changes parts of 0021 (how a top's outline and rim are drawn), 0013 (the edge field
  has no grit; a wall's edge is not the ground's) and 0012 (the ragged outline). Changed in part by 0023: a
  top is seen half a tile in from every edge, in two rows of stones, so a thin wall and a block alone are
  stones all over, and the black of a top fades in
- **Date:** 2026-12-10

## Context

Decision 0021 made walls blocks. The owner saw them and said:

- a block standing alone looks "more rectangular" than the references' blocks, which are "more square";
- edges want to be "more dynamic, round/fluid, and connecting", also "between different block types";
- then, on the first rounded blocks: the corners where a face ends against the next wall "need the softer
  smoothing too", and the suggestion was to "blend in some of that block"; there were "weird dirt pixels"
  high on the side of a pillar; and "the rock on rock block is too difficult to see as a block vs. the ground".

The references were gone through again for how edges run (`docs/art/walls.md`, "How edges run"). What they
show, and what ours did:

- A reference block alone is as tall as ours (1.56 to 1.63 tiles). It reads as square because its top is a
  different surface from its face, darker or lighter, with a line of light where the two meet: the lit front
  is 16 by 17. Ours had a top in the tones of its face with a hard black slit across it, and read as one tall
  rectangle.
- A reference edge runs level for three pixels or so and has a bump every six or seven: it is a row of
  stones. Ours was a straight line roughened pixel by pixel. Measured with the lab's new edge measures, 18 to
  29 in 100 of the pixels of our edges stood alone, out of line with both the pixels beside them; of the
  references', 3 to 13.
- Outer corners of rock are round, and the dark inside a top is rounder still.
- Two kinds of wall met at a straight seam on the tiles' edge.
- The slate wall's top was painted in the slate floor's own tones.

## Decision

**The shape of rock** is in one place, `TerrainPainter.Shape.cs`, and tops, faces and the ground under a wall
all ask it:

- `Depth`: how far inside a mass of walls a pixel is, from an outline that follows the tiles' open sides with
  its **outer corners rounded** by a radius: 4 for the outline, 8 for the dark inside a top.
- `Wobble.Sway`: how far the outline stands back from the tile's edge, up to a pixel and an eighth, turning
  over a tile or so. **None of the edge fields has grit** any more; `Wobble.Bulge`, which the ground's edges
  follow, lost its own.
- **Stones** (`StoneOfRow`): along an edge the rock is a row of stones 5 to 9 pixels long. At a stone's end
  the outline draws in, and each stone reaches a little more or less far into the dark. That is all the
  roughness an edge has.
- **A wall with a face is open in its near half** to the top beside it, because its own top stops at its
  face. So at the corner of a room the side wall's rim runs up beside the end of the face and turns into the
  lip above it.
- `Tidy`: a pixel of a wall's outline with nothing of the wall on three sides is taken away, and a single
  pixel missing from inside is filled.

**A top** (`TerrainPainter.Tops.cs`) is flat tones in bands, with nothing mixed pixel by pixel: from the open
ground inwards a line of the wall's shade, its brightest tone, its light tone, its darker tone, a line of its
darkest tone, and the dark. The lip above a face is the same, brightest along the face.

**A small top**, one with a face under it and open ground beyond it too, is a lit surface and not a rim: round
shoulders, straight sides, a line of shade all round, a bright front edge. A block alone has a small round
dimple in it, a little off the middle and different on every block; a thin wall has a crevice down its
middle.

**A face** (`TerrainPainter.Faces.cs`) has straight sides and rounded lower corners where it has a free end,
ends in its shade tone along its foot and down a free end, and is in shade for a pixel or two more on the side
away from the light. A lump of a face has its middle on a face of its row of walls, so the end of a wall is
whole lumps.

**Kinds of wall share their shapes.** Every kind is laid on the same lumps and the same stones, and a lump or
a stone is of the kind of wall its middle is in. `WallLook` holds tones only.

**Rock stands off its ground.**
- No tone of a wall is a tone of the ground of its own rock, and a wall's top and face are darker than that
  ground's darkest tone. The slate wall was darkened to make it so. A test holds it for every pair.
- The ground has **shadows** (`TerrainPainter.Ground.cs`, `Shadow`; `GroundLook.Shadow`, `DeepShadow`): at the
  foot of a face and east of a wall, on its far side from the light, which comes from the upper left (guide
  §6); west of a wall only a thin line. A shadow's edge thins out by single pixels: the one place where tones
  are mixed.
- Under a wall, along its open sides, the ground's picture is the floor run on and in shadow, since rock no
  longer reaches the edges of its tiles.

**The art lab** measures the edge of a rim (`edge-run`, `edge-bumps`, `edge-alone`) on strips of ours and of
the references, and has two more reference rims.

## What of the guide is kept

A pixel still depends on tiles no more than two away, a place still comes out the same whatever is painted
with it, and every pixel of a wall is still wholly there or wholly not. Light comes from the upper left.
Nothing has an ink outline: a wall ends in a darker shade of its own colour, which is the guide's rule.

## Consequences

- An edge of a top now steps every 2.7 pixels (it was 1.7 to 2.3; the references' is 2.6 to 4.4), and 5 to 8
  in 100 of its pixels stand alone (18 to 29; 3 to 13). Terrain scores 0.98 against the references with the
  new measures in; round 3 would have scored 0.91.
- A block is up to a pixel narrower than its tile where its outline sways, and its corners are cut by 4. The
  pointer and the simulation still take the whole tile: the difference is under what a hand can aim.
- Baking a chunk takes about 4.8 ms where it took 3.6, measured the same way on the first area of seed 1: the
  rounded shape and the shadows cost a third more. What is painted in one frame while walking is a strip of
  four rows, a quarter of that.
- A wall's shadow is part of the ground's picture, so it is lit and dimmed with the floor it lies on, and a
  change to a wall repaints it with the tiles round it, as before.
- A new kind of wall is tones in `TerrainLooks`. One that wants its own lumps (strata, planks, brick) will
  need the shape to carry a pattern for each kind, and a rule for where two patterns meet.
- Our top is a little brighter than its face where the references' is a little darker. It is listed in
  `docs/art/walls.md` with what else is not matched.
