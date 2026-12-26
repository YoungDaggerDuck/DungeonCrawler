# The style

What the game's art is aiming at, where that comes from, and the rules it keeps. The owner sets the direction;
the reference pictures (`references/`) show it; the art lab (`process.md`) measures how near the art is.

Everything here is about **how things are made to look**. Nothing is copied or traced from a reference: every
picture is painted in code and every design is our own.

## What the references are

Twenty-five pictures the owner gave, in three groups (`references/README.md`), and two of the owner's own (below):

- **cohesive**: eight whole screens. The owner names the cave sandbox they come from as the game ours should
  look and play most like.
- **terrain**: trees and what grows, as sheets, and six screens of walls: a dug tunnel, blocks standing alone,
  a lit room. The cohesive screens are also measured for terrain, by parts.
- **creatures**: figures and creatures, as sheets and as moving pictures.

## What they show

Measured from the parts `references/parts.json` names, at one pixel to an art pixel. The lab's report
(`build/artlab/report.md`) has every number; these are the ones the art is built on.

**The screen.** A screen is 480 by 270 art pixels, and a tile is 16. Ours is the same.

**A figure** is about 20 pixels high and 13 wide. About half of it is head. Its colours are bright and
saturated, and its edge is a darker shade of the colour beside it. It has no black outline.

**A wall** is a block about a tile and a half tall. `walls.md` has every picture's measurements and what is
drawn in each case; in short:
- Its top is drawn half a tile up the screen (7.5 to 9 pixels), so a wall hides half a tile of what is north
  of it. A block standing alone is 1.56 to 1.63 tiles tall: a top of 8 over a face of 17.
- A wall with open ground south of it shows a front face a tile high (15.5 to 18) on its own tile, and above
  the face a lit edge of its top, 4 to 5 pixels deep.
- A top is black, with a lit rim where it meets open ground: 3 to 6 pixels along the west and east of a room,
  2 to 4 along its south side. However bright the room, the top beyond the rim stays black.
- Only the south side of a wall is ever seen as a face. Its other sides are edges of its top.
- The rock of a face is a few large lumps, 12 to 18 pixels across, with dark gaps between them, each lump
  nearly flat.

**An edge of rock** runs in stones, not in grit:
- It is level for three pixels or so and has a bump every six or seven. In our first edges one pixel in four
  stood alone, out of line with both the pixels beside it; in the references' one in ten or fewer does.
- Outer corners are round: by 4 to 5 pixels on a mass of rock, 2 to 3 at the shoulders of a block alone. The
  dark inside a top is rounder still, and on a block alone it is a small soft dimple. (Ours has none: see
  our own choices.)
- A rim turns a corner in one piece. At the corner of a room the side wall's rim runs up beside the end of
  the north wall's face and into the lit edge above it.
- A block's top is a different surface from its face, with a line of light where they meet. Its sides are
  straight; only its shoulders and its foot are rounded.
- Rock is darker than the floor it stands on, and two kinds of rock meet with no straight seam.

**A cave floor** is one warm tone with a fine grain all over it, a few thin dark cracks, and no grid to be seen.

| Measured on the lit screens | Cave floor | Cave wall face |
| --- | --- | --- |
| Grain: a pixel against the four beside it | 3.8 to 4.0 % | about 9 % |
| Pixels that stand out from those round them | 32 to 33 % | |
| Pixels clearly darker than the ground round them | 0.8 to 1.6 % | about 25 % |
| Brightness of the brightest quarter, of 255 | 121 to 134 | 81 to 85 |
| How strongly coloured that quarter is | 62 to 65 % | 77 to 78 % |
| Its hue (0 red, 30 orange) | 17 to 19 degrees | about 26 degrees |
| Face against the floor at its foot | | 0.57 as bright |

**A whole screen** is mostly dark in six of the eight: 39 to 73 per cent of it is black or nearly so. (The
forest by day has none, and the shore a quarter.) What is lit has a middle brightness of 36 to 90 of 255 and
is strongly coloured (51 to 73 per cent). Very little of a screen is bright: under 7 per cent, and that is
flames, glints and floor close to a light.

**The creature sheets** are painted in 11 to 37 colours, with contrast of 96 to 168 of 255 between their dark
and light tones. Their edges are 0.42 to 0.76 as bright as their insides. Some have dark outlines: up to 13 per
cent of their edge is near black. The owner's rule for ours is stricter than that.

## The meadow, from the owner's own pictures

On 17 December 2026 the owner drew the meadow they want (`references/owner/`), and said it may be followed closely
(decision 0077). The first picture (A) sets the overall look, the second (B) the colouring and the pond. Unlike every
other reference these are followed, not only studied; where they and an older reference disagree about a meadow, they
win. `docs/work/m17-meadow-art/plan.md` §1 and §2 hold every measurement; in short:

- **The scale.** Two picture pixels are one art pixel, and 32 picture pixels are a tile: the pictures are "more zoomed
  out than it will be in gameplay" (the owner). A screen of ours is 70 % of A's width, and B is a screen high.
- **What is rooted is drawn at that scale**: a broad tree is four tiles across (64 to 72 by 68 to 76), a birch 46 by
  86, a spruce 46 by 80, a bush 26 by 22, a boulder 26 by 21. **Animals are sized to the delver**, at three quarters
  of that (the owner's to judge).
- **Colour follows B**, the owner's word: warm, golden-lit yellow-greens in the light, a deep rich blue-green in
  the shade, the hue turning with the light as the guide's ramps do. **Vivid, never grey-olive**: B's middle tones
  laid flat all over read grey, so a body is its middle tones, the light is its brightest (a yellow-lime) and the
  shade its deepest, with the contrast B has between them (rounds 11 and 12). Shapes, kinds and spread follow A:
  its clover, its lumped crowns.
- **No tone is near black**, though the pictures' own outline greens are: each ramp's darkest step is lifted clear
  (rule 1).
- **Grass** (decision 0079) is B's warm, rich green (`Palette.Meadow`), mottled with small blotches of shade and of light, with A's clover in drifts: rounded clumps a tone or two lighter, side by side, with
  darker grass in the gaps between them; a little bare earth showing through in whole patches, as bright as the grass and warmer, never a dark hole, and an edge of
  blades, lit from the upper left, wherever it meets lower ground.
- **A crown** (decision 0078) is a few big round lumps of leaf, a cauliflower's, each with a cap of yellow-lime light
  on its upper left and deep green beneath, laid like shingles with dark pockets between; two fifths of it is shade.
  Its outline is gently scalloped, never spiked. Its edge is dark only where it faces down or right, and a rim
  of light where it faces up or left: never a ring. A trunk is stout and warm brown, flares into roots and forks
  into the crown. A tree's shade on the grass is a deep green, never grey.
- **The light** (decision 0085) leans into the owner's study of light and foliage: the open ground in full sun, with
  only faint small patches of shade, so the pools of light are the gaps between trees, under a dappled deep green shade;
  a deep green shade under an opening's rim, falling into the dark beyond a fringe of grass; gold shafts at a north rim,
  each into a warm pool with motes in it; warm amber caps at the cool edge. A screen is as dark under its trees as A's,
  about a quarter of it (art round 25).
- **Flowers** (decision 0087) are patches of one colour each, of every colour B has (pink, violet, magenta, peach, white,
  yellow, blue spikes), some one tile in seven of the open grass.
- **The pool** is B's: an oval of clear teal, taking a little of the grass's green at its bank, never ringed pale nor
  dark, with no stones in its bank (under a north bank, a soft bank of earth), pads and a pink lily on it and reeds at
  its edge.
- **The animals** are the owner's at three quarters of their size beside the delver, each in three facings; the
  owner's little creature of leaves has a face of bone shaped as a skull, one socket high in it, under twig antlers.
- The lab sets each thing of ours beside the owner's (`owner.png`, and `beside.png` in a glance), a screen beside
  theirs (`meadow.png`), the light beside the study (`light.png`), and grass and a tree in each of their pictures'
  colours (`colourings.png`), so the owner can say which they meant.

## The rules

The owner's, which no reference is needed for. The art lab checks each one (`process.md`).

1. **No ink outlines.** A thing ends in a darker shade of its own colour. At most a tenth of a thing's edge is
   near black.
2. **Hard edges on what stands.** Every pixel of a wall, an object or a figure is wholly there or wholly not
   (the cut-out depth mode keeps a pixel or drops it).
3. **No pure black in a thing.** The darkest tone of a thing is a dark colour. Pure black (`Palette.Void`) is
   only for what is not seen: a wall's top away from its rim, the depth of a pit.
7. **A top is seen half a tile in from every edge.** Open ground or the top line of a face: from every side
   as much of a top shows as the band above a face, in stones, and then it fades into black. So a thin wall
   is stones all over, and a mass keeps its black.
4. **Nothing repeats from tile to tile.** Terrain is painted from its place in the world; two tiles side by
   side never carry the same small detail.
5. **A figure is 28 to 36 pixels high and 18 to 28 wide**, two tiles high and half of it head (the owner's little folk, 24 December 2026, decisions 0142 and 0144; before that 18 to 22 by 11 to 15).
6. **A figure stands out from the floor it stands on**, under a torch.

From the engine guide's §6, kept: colours come from the shared ramps in `Palette.cs`, named by ramp and step;
along a ramp the hue turns warmer towards the light and towards plum in the shade; light comes from the upper
left; pictures are drawn at true size and never shrunk; art is painted as it looks in full light, because
light can only take away.

## Our own choices

- **Clay and ochre.** The cave's floor is a dusty terracotta, pinker than it is orange. A torch's light adds
  the orange, and under a torch the floor lands where the references' lit floor is. The rock of its walls is a
  deeper brown.
- **Slate** is the hard rock: violet-grey ground and walls, made the same way as clay and ochre in other tones.
- **The player is a delver** in a blue hood and tunic with a yellow scarf. Blue is furthest from the clay.
- **Things cast a small shadow** on the ground, which seats them on the floor. **Walls cast one too**: at the
  foot of a face, and on the far side of a wall from the light, which comes from the upper left.
- **A wall ends in a line of its own shade**, round its top and along the foot and the free ends of its face,
  and no tone of a wall is a tone of the ground of its own rock. That is what shows a block of slate on a
  floor of slate.
- **Every kind of wall is laid on the same stones**, and a stone is of the kind of wall its middle is in. So
  where two kinds meet, the stones of the one lie among the stones of the other.
- **One depth of top from every side** (decision 0023): half a tile, the band above a face, where the
  references show their small blocks with some dark in the top and a lit edge of four or five rows above a
  face. It is one rule for every wall, and the owner chose it: a thin wall is all stones, with a seam where
  its two sides' stones meet, and a block two by two keeps a little black.
- **The black of a top fades in.** After the line of the wall's darkest tone come three pixels of very dark
  grey, each darker than the last (`Palette.Gloom`), and then black: the owner's wish, easier on the eye
  than black cut straight out of the rock.
- **A top is stones in two rows along each edge**, flat tones with dark joints, the inner row breaking off
  stone by stone into the black: the owner's favourite of everything tried for a top.
- **Light steps in whole art pixels** (guide §5.9). The references' light is smooth to the screen pixel. This
  is one place where ours differs on purpose, and it is the owner's to change.

## The interface: our own choices

Proposed, for the owner to judge (decision 0032; the art lab's interface sheet, `build/artlab/interface.png`).
Only the references' proportions are kept: a slot of 20 by 20 art pixels every 22, along the foot of the
screen, the health bar top left, labels ringed dark, the rest of the screen left to the dark.

- **Slots are wells** sunk into the screen: dark inside, their top and left rim in shade, their bottom and right
  rim catching the light from the upper left. The slot held has a pale rim all round; the one under the pointer
  is lighter inside. The references' slots are lighter inside than ours.
- **Panels are indigo**, nearly opaque, lit along the top and left; buttons are raised the same way. They read
  against the cave's black without being black themselves.
- **Labels are pale letters ringed in Ink**, a pixel of the interface wide: the one dark outline in the game,
  and only round letters (guide §9). Replies of the console are a cooler pale; warnings are copper.
- **The gamepad's focus** is four warm corners just outside a slot, the world's target mark in a warm tone; the
  pointer is a pale arrow.
- **The interface holds none of the black and the gloom** that are only for what is not seen, and none of it is
  lit by the world's light.

## Painting a new thing

1. Say what it is in a sentence, and which reference is nearest to it.
2. Choose its ramps from `Palette.cs`. Add a ramp only if no ramp is its material.
3. Draw it as rows of letters (`Sprites.Sprite`), at true size, with its edge in a darker step of the colour
   beside it. For terrain, add a look to `TerrainLooks`.
4. Add it to the lab's subjects (`tools/ArtLab/Subjects.cs`) and run `tools/artlab.sh`.
5. Look at it on the sheet, on our floor, at the game's size first. Then read what the report says is furthest
   from the references, and decide whether that is a fault or a choice.
6. When it is good, pin the round and write it up in `log.md`.
