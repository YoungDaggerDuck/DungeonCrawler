# Walls: what the references show, and what we draw

The owner asked for walls that read as blocks and not as flat faces, about a tile and a half tall with a top
that can be seen, and for every reference picture that shows a wall to be gone through case by case. This is
that reading. On seeing the first blocks the owner asked for two things more: a block alone to look less like a
tall box, and edges that are "more dynamic, round/fluid, and connecting", also where two kinds of block meet.
So the pictures were gone through a second time, for how edges run. Decisions 0021 (walls are blocks) and
0022 (rock is rounded and made of stones) are what the two readings led to, and `style.md` has the short form.

All numbers are in art pixels: a tile is 16. A reference is measured at its own scale (screen pixels to an art
pixel) and divided down. A scale marked "about" is the picture's width over a screen of 480 art pixels, and
what is measured from it is good to a pixel or so; the others were found from the picture's own tiles.

## Picture by picture

Every picture in `references/` was looked at. These are the ones that show a wall.

| Picture | Scale | What it shows of walls | Measured |
|---|---:|---|---|
| `cohesive/01-cave-room` | 4.0 | A lit room in clay: its north wall with its face, its east, west and south walls seen from above | North wall, top to foot: 20.5. Of that the face is 16 and a lit band of top above it 4.5; above that, black. East and west walls: a lit rim 4 to 5 wide, then black. South wall: a rim 3 to 5, then black |
| `cohesive/03-shore-house` | 4.0 | A house of built walls, seen from outside and inside | South wall from outside: a dark top 7.5 over a face of 18. North wall from inside: a dark top about 9 over its face. Walls running north to south: a tile wide, dark, with a thin rim down each side |
| `cohesive/04-dark-forest` | about 1.7 | Rock round a dark clearing | Tops black. Edges step by whole tiles. Faces show only where a wall has open ground south of it |
| `cohesive/05-lit-meadow` | about 2.5 | Rock round a brightly lit clearing | Tops stay black beside bright ground: a top is not lit as the floor is |
| `cohesive/06-cave-dim` | about 3.3 | Plank and brick walls in dim light, and a block of rock several tiles across in the middle of the floor | Faces a tile high or more, tops black above them. The picture is too blurred to measure closely |
| `cohesive/07-statue-dark` | about 1.9 | Two built walls of brick, each two tiles wide and two deep | Top 26 deep: black, with a pale rim a pixel or two wide all round and a lit edge 4 deep above the face. Face 15. (Ours, for a block two deep: 24 and 16) |
| `cohesive/08-base-farm` | about 2.1 | The north wall of a base, and the walls south and east of it from above | North wall, top to foot: about 19, a face and a lit edge above it. South and east: black tops that step by whole tiles |
| `terrain/20-dug-tunnel` | 4.33 | A tunnel dug one tile wide, east to west and then north | East to west: a lit band of top 4.8, the north wall's face 15.5, then floor 7.4, then the south wall's edge. North to south: floor 16 across with a rim about 3.5 on each side, and no face |
| `terrain/21-placed-block` | 8.66 | One block set on a floor | 16 wide, 26 tall: 1.62 tiles |
| `terrain/22-pink-room` | 4.33 | A lit room: north wall, east and south walls from above, a block that juts in | North wall, top to foot: 20.8 (face 16, lit top 4.8). East wall: its top lit for half a tile from its edge, more near the light, then black. The jutting block shows a face under its top |
| `terrain/23-sand-blocks` | about 4.3 | Groups of blocks on open ground in dim light | Each group: a black top with a soft edge over a face about 18. A stepped group shows a face at every step |
| `terrain/24-torch-and-south-edge` | 8.66 | A figure with a torch at the south edge of a floor | The south wall's top is a lit band about 6 deep, then black. The figure stands right at it |
| `terrain/25-four-blocks` | 13.03 | Four blocks of different stone, each alone | Each 16 wide and 25.2 tall (1.58 tiles): a top 8.4 over a face 16.8. The top has a lit rim and a dark middle: 6 to 21 parts in 100 of it are dark |

The other pictures have no walls. `02-forest-ruins` has ground at two heights, water and stone pillars, which
are tall things standing on the ground and not walls. `09` to `11` are trees and `12` to `19` creatures.

## What follows from them: the block

1. **A face is a tile high and stands on the wall's own tile.** 15.5 to 18 in every picture that shows one.
2. **A top is drawn half a tile up the screen.** A block alone shows 8.4 of top above its face; a built wall
   7.5 to 9. So the tops of all walls are one plane, half a tile up, and a wall hides half a tile of whatever
   is north of it. In a tunnel one tile high, 7.4 of floor shows: the rest is behind the top of the wall south
   of it.
3. **A block alone is a little over a tile and a half tall**: 1.56 to 1.63 tiles. Ours is 1.5.
4. **A top is dark, with a lit rim where it meets open ground.** The rim is 3 to 5 wide beside a room and
   thinner on a built wall. Away from open ground a top is black, however bright the room (`05`).
5. **Above a face, the top shows a lit edge**, 4.5 to 4.8 deep on a wall with rock behind it. On a block alone
   the lit edge and the rim of the far side nearly meet, and a dark middle is left between them.
6. **Nothing but the south side of a wall is ever seen as a face.** Its east, west and north sides are edges
   of its top.

The first reading of the references (decision 0012) had the face on its own tile and a rim on a black top, and
that stands. What it missed is that tops are raised, so it drew nothing above a face but a ragged edge, and a
block alone had no top at all. That is what made a wall look like wallpaper.

## How edges run

The second reading. The lab measures the first three of these on every run (`edge-run`, `edge-bumps`,
`edge-alone`): the line where the dark ends along a rim is traced, a value to each pixel along it.

| | `01` west | `01` south | `01` north | `22` north | Ours before | Ours now |
|---|---:|---:|---:|---:|---:|---:|
| A level stretch of the line, in pixels | 4.4 | 2.6 | 3.4 | 3.4 | 1.7 to 2.3 | 2.7 to 2.8 |
| The size of its bumps, in pixels | 0.61 | 0.56 | 0.78 | 1.12 | 0.61 to 0.73 | 0.63 to 0.75 |
| Pixels that stand alone, out of line with both beside them | 8 % | 13 % | 6 % | 3 % | 18 to 29 % | 5 to 8 % |

1. **An edge runs in level stretches of three pixels or so, with a bump every six or seven.** It is a row of
   stones. `22` shows them plainly: the top edge of its north wall is a row of rounded cobbles against the
   black, and its rims are bands of stone with a scalloped side. Our first edges had bumps of the right size
   and were still wrong: they were a straight line roughened one pixel at a time, and one pixel in four or
   five stood alone. That is grit, and the eye reads it as noise.
2. **Outer corners of rock are round.** The corner of a group of blocks is cut by 4 to 5 pixels (`23`,
   brightened); the shoulders of a block alone by 2 to 3 (`21`, `25`). Only built walls, of brick and plank,
   have square corners (`03`, `07`).
3. **The dark inside a top is a soft round shape**, not a rectangle: its corners are rounder than the
   outline's own (`23`), and on a block alone it is a blot a few pixels across with a soft edge (`25`:
   6 to 21 parts in 100 of the top).
4. **A rim turns a corner in one piece.** At the corner of a room the side wall's lit rim runs up beside the
   end of the north wall's face and turns into the lit edge above it (`01`, north-west corner): the lit
   outline of a room has no notch in it anywhere.
5. **A block's top is a different surface from its face.** Row by row, the top of each block in `25` is 0.6
   to 0.9 as bright as its face, and where top meets face there is a line of light: the block's front edge
   (`21`: rows 7 to 10 are its brightest). So the lit front of a block alone is square, 16 by 17, with the
   top over it; a block whose top is the tone of its face reads as one tall rectangle.
6. **A block's sides are straight.** Only its shoulders and its foot are rounded (`21`, `25`).
7. **Rock is darker than the floor it stands on**, top and face both: a face is 0.58 to 0.65 as bright as the
   floor at its foot, and a rim less. A wall is a dark mass on a lighter ground, and that is what shows where
   it is even when rock and floor are the same stone.
8. **Two kinds of block side by side keep their own texture, and meet with no gap and no straight seam**
   (`25`: four kinds in a row; `22`: a pale block in a pink wall). The line between them wanders by a pixel
   or two.

## Case by case: what we draw

`Look.TopRise` is 8. A wall's picture is 16 wide and 24 high, drawn 8 above its tile. The lab's sheet has a
scene with every one of these cases in it (`build/artlab/terrain.png`, "walls"), and a test draws the same
scene under torches and checks each case (`tests/Game/WallCasesTests.cs`, `build/shots/walls/cases-lit.png`).

| Case | What shows |
|---|---|
| **A room's north wall**, seen from inside | Its face, on its own tile. Above the face the lip: a row of lit stones 4 to 5 deep, each a different height, brightest along the face; then dark, where the top runs on into the rock |
| **A room's south wall** | Only its top, drawn over the near half of the floor's last row: a rim of stones about 3 deep, then dark. No face: that side faces away |
| **A room's east or west wall** | Only its top: a rim of stones 4 to 6 wide down the edge, then dark. The whole edge sits half a tile up |
| **The corner of a room** | The side wall's rim runs up beside the end of the north wall's face and curves into the lip above it |
| **A corner that juts into a room** | Rounded, by 4 pixels. The wall at the corner has open ground south of it, so it has a face, with its top's rim round two sides |
| **A tunnel east to west, one tile high** | The north wall's face and lip; half a tile of floor, the far part of it in the wall's shadow; then the rim of the south wall's top. A figure in it is hidden to the shins when it walks along the south side |
| **A tunnel north to south, one tile wide** | The whole floor, with a rim down each side. A face only at its north end |
| **A block alone** | A lit top with round shoulders and a small dark dimple, a bright front edge, and a square face with straight sides and rounded lower corners: 24 high. It hides half a tile of the floor behind it |
| **Two blocks side by side** | One top and one face, twice as wide, with no join between them; a crevice down the middle of the top, rounded off at each end |
| **A thin wall running north to south** | A top a tile wide: a rim down each side and a dark line between, a round end, and a face at its south end |
| **A thin wall running east to west** | Each wall has a face; above the faces the top is lit along both edges with a crevice between that widens and narrows |
| **A thick block** | Rim round the outside, a dark middle with round corners, faces along the south side |
| **Two kinds of wall side by side** | No seam. A lump of a face, and a stone of a rim, is of the kind of wall its middle is in: the stones of the one lie among the stones of the other |
| **A wall beside a pit** | As beside open ground: the pit's side counts as open |
| **A wall at the edge of the world** | All dark, no rim and no face: what is beyond is not known to be open |
| **Something north of a wall** (a figure, a torch, a drop) | Hidden as far up as the top is drawn: 8 pixels. South of a wall it is drawn over the face |
| **The ground beside a wall** | In its shadow: at the foot of a face, and east of a wall, on its far side from the light. West of a wall only a thin line. Under the rock's own rounded corners the floor runs on |
| **The pointer** | Finds a wall by its top or its face, wherever those are drawn (`View.TileAt`) |
| **A wall being dug** | Cracks go on its face, or on its top if it has no face. The mark of what is aimed at goes round all of it that shows |

## How the shapes are made

`src/Game.Client/Art/Terrain/TerrainPainter.Shape.cs` holds the three things every edge of rock is made from.
Tops, faces and the ground under a wall all ask it, so their edges agree.

- **Depth**: how far inside the mass a pixel is, from an outline that follows the tiles' open sides with its
  outer corners rounded by a radius. The outline uses a radius of 4, and the dark inside a top one of 8, so
  the dark is rounder than the outline and the rim is widest at a corner.
- **Sway**: how far the outline stands back from the tile's edge, up to a pixel and an eighth. It turns over
  a tile or so and has no grit in it.
- **Stones**: along an edge the rock is a row of stones 5 to 9 pixels long. At each stone's end the outline
  draws in a pixel or two, and each stone reaches a little more or less far into the dark. That is all the
  roughness an edge has.

A wall with a face is open, to the top beside it, in its near half: its own top stops at its face. That one
rule is what carries a side wall's rim up beside a face and round into the lip.

A pixel of a wall's outline that stands alone is taken away, and a single pixel missing from inside is filled
(`Tidy`): no pixel of rock is noise.

## How a wall is lit

- **A face** takes the light on the floor at its foot, the same from top to bottom.
- **A rim** takes the light of the open ground on that side of the wall. So the rim of a wall between two
  rooms is lit on the lit room's side only, and no light is seen through a wall.
- **The lip above a face** takes half the light at the face's foot. All of it would make a lit room glow over
  the top of its wall onto the floor behind.
- **The middle of a top** is painted black, so no light shows there whatever falls on it.

One picture of light is made each frame as the screen shows the world, with a top's light where a top is
drawn, and laid over ground and walls together.

## What the lab checks

`tools/artlab.sh` measures ours and the references with the same code (`tools/ArtLab/Measures.Block.cs`,
`Measures.Edge.cs`):

| Measure | Ours | The references |
|---|---:|---|
| `block-height`: a block alone, in tiles | 1.50 | 1.56 to 1.63 |
| `top-share`: how much of its height is top | 33% | 32% |
| `top-dark`: how much of its top is dark | 12% | 6 to 21% |
| `lip-rows`: lit rows of top above a face | 5 | 4 to 5 |
| `face-to-floor`: a face's brightness against the floor at its foot | 0.57 | 0.58 to 0.65 |
| `edge-run`: a level stretch of a rim's edge, in pixels | 2.7 to 2.8 | 2.6 to 4.4 |
| `edge-bumps`: the size of the edge's bumps, in pixels | 0.63 to 0.75 | 0.56 to 1.12 |
| `edge-alone`: pixels of the edge that stand alone | 5 to 8% | 3 to 13% |

Tests hold what no measure does (`tests/Game/TerrainTests.cs`): a block alone is rounded and its sides are
straight; no pixel of an outline stands alone; two kinds of wall meet among each other's stones; the rim of a
side wall turns into the lip at the corner of a room; and no tone of a wall is a tone of the ground of its
own rock.

## What is not matched yet

- **Our level stretches are at the short end** of what the references show (2.7 against 2.6 to 4.4).
  Longer stones would lengthen them and make a wall of a room look built.
- **Our top is a little brighter than its face** (about 1.1 times); the references' is a little darker (0.6
  to 0.9). Ours reads as a top more plainly that way, and the line of shade round it does the work their
  darker top does. It is the owner's to turn.
- **A top's rim is flat tones.** Where the light is strong the references show the grain of the stones of a
  top, seen from above (`22`). Ours has the stones' outlines and no grain.
- **Every wall of ours is rock in lumps.** The references have strata (`23`, `25`), planks and brick (`03`,
  `06`). Those are new kinds of wall: content. They will want their own lumps, which the shape allows: only
  the tones are per kind today.
- **Our block is 1.5 tiles tall and theirs 1.58.** A rise of 9 would match, at the cost of a top that no
  longer sits on the half-tile grid the light is worked out on. The owner asked for about 1.5.
- **The outline of a wide mass still steps by whole tiles** where the cave is made in steps: each step is
  rounded, but a diagonal run is a staircase. That is the cave's shape, which generation makes, not the art.
- **A fence has one picture**, drawn the same whichever way it runs.
