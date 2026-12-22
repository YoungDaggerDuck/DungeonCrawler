# The view: how a thing is seen

*22 December 2026, after the owner on the first drawings of the ruins: "A lot of the art doesn't fully match/play into our semi-3D visual design as well as
the tile setup. ... statues, arches, etc. can span multiple tiles and have more 'fluid' shapes, but we for sure need to keep the top down and semi 3d (look
rather than actual 3d) in mind!"*

Everything in the game is seen from high up and a little from the south. Walls have kept to that since decision 0021. These are the same rules for everything
else that stands: measured from the owner's references and from our own walls, and followed by every piece in `tools/mockups/stonework.py`.

## What was measured

| | how deep its top is drawn, to its width |
|---|---|
| Reference 02, the tall carved pillar | 0.84 |
| Reference 07, the short pillars | 0.73 |
| Reference 02, the urn's mouth | 0.65 |
| Reference 08, a platform of many tiles | 1.0, with an edge seen on all four sides |
| Our own walls (decision 0021) | 16 of face for a tile, the top 8 up the screen |

The first drawings of our arch, well and statue had tops of 0.2 to 0.35: they were seen from the front. That is what was wrong with them.

## The rules

1. **What lies on the ground is true to the ground.** A round thing on the floor is round, a square one square. Never an ellipse.
2. **Height goes straight up the screen**, a pixel for a pixel. Nothing leans away and nothing narrows with distance.
3. **What stands shows its top**, about 0.8 as deep as it is wide. A thing three tiles across or more lies true on its tiles.
4. **Its foot is whole tiles**: one, two by two, three by three, four by one for an arch. It can rise as high as it likes, and its shape can flow, but it stands
   on tiles and hides what is behind it by its height alone.
5. **A pale line runs round every top**, and its front begins with a lip. So a top is told from a front at a glance, in any light.
6. **The light is from the upper left.** Tops are brightest, then west sides; fronts are in the middle; east sides are darkest.
7. **What is round has a curved foot**; what is hollow shows its far inner side (the shaft of a well, the mouth of a pot, the coals in a bowl).
8. **A figure is all head.** A statue has the proportions of the game's own people: half of it is its hood, seen from above, the face low in it.
9. **Faces are drawn by hand.** Under about twenty pixels a face worked out from a solid is mud. The block it stands on is worked out; the face is not.
10. **Nothing that matters lies hidden behind a tall thing.** No chest or door within three tiles north of an arch.

## How it is done in a mock-up

`tools/mockups/view.py` holds a small tool: solids (boxes, drums, turned shapes, tubes for roots) are set down in real lengths and painted by these rules, each
pixel asking which way its surface faces and taking a tone of its own stone. Texture (courses, joints, bark, drums) lies on the solid, so it turns with it.
`stonework.py` has the pieces, `mother.py` the Moss Mother, who is made of the same solids and so can move.

When a piece goes into the game it is painted in C# as everything is. The mock-up is the picture to match, not code to carry over.

## The stress test

`tools/mockups/ruin_rules.py` lays ruins by rule: rooms walled as they were built, then fallen in from one side, course by course; a second way in always; every
thing on tiles of its own; everything worth reaching reached. `look_stress.py` lays a thousand and checks each, then draws a dozen in four kinds of rock. What it
found, and what was done:

- floors too dark beside bright ground: the flags are a step lighter than the walls' faces are dark;
- statues that stood in their own light: a fire's light is in front of its bowl, not in it;
- the fallen giant's head read as an egg from afar: its hood has a point, folds and pieces gone from its rim;
- the broken post of an arch had a blank top: it shows the rough heart of the stone, as a broken wall does;
- one ruin in twenty had a single way in: the weakest two tiles of a wall now fall;
- a chest hidden behind an arch: rule 10.
