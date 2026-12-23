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

## What makes it look deep

The owner of the third round, which was rich and drawn freely: "I like it a lot.. But a lot of the foliage and addons deviate too much from our standard
tile-structure and trees, etc. ... let's start with a simpler layour and a simpler boss design! And really work on getting that 2.5D feel with shading etc."
So depth comes from light on plain shapes, and not from more things:

11. **Four planes, four tones.** The top is lightest, the front next, the east side darkest; a front deepens toward its foot. A shape with these reads as solid
    with no detail on it at all, so they are laid first, and detail only where it says what the thing is.
12. **What is above shades what is below.** Under every lip, cap, hood and hand there is a line or two of dark on the part beneath it.
13. **Everything that stands casts the game's own shadow**, down and to the right (`ObjectArt.Cast`, decision 0091): a pixel at height h falls at 0.6 h to the
    east and 0.32 h to the south of its foot, darkest at the foot, green on grass and plum on stone. Things that touch throw one shadow between them.
14. **The ground is flat.** No stairs, no raised floors, no level above another (the owner, of the simple temple's stair: "Don't use stairs please - don't work with
    height like that"). A floor is ground like any other, and the grass laps over its edge. Depth is what stands on it and the shadows that throws.

## What grows round a place is the game's own

Trees, plants, rocks, grass and their shadows are never drawn again for a place. They are what stands everywhere else, on their tiles, and only what is built
is new. The game's grass is not laid indoors as an overgrown floor, though ("instead of reusing grass tiles have some broken tiles/moss etc.", the owner). What time
does to a built floor is two numbers to a tile (`tools/mockups/overgrowth.py`):

- **How broken**: whole, cracked, in pieces, pieces missing, nearly gone. Under a missing piece is the game's bare earth indoors and its grass out of doors; the slab's
  thickness shows at the gap's north edge.
- **How mossy**: first in the joints and corners, then in cushions round them, at last over all. A cushion is a low dome lit on its upper left, so moss is soft where
  grass is blades, and it hangs in tongues over the edge of a wall or a cap. A carpet of it is calm: its domes sink into it.

Both are read from the place alone, so they can grow and draw back in play: the boss's moss is the same moss.

## A plan is not a square

"And then not just a square!" (the owner). A temple is rooms that meet: a head that steps inward, wings, a way up to the door. One side of it is whole and one has come
down, so that no two halves are the same. The middle, where a fight is, stays open and clean; what is old and broken lies along the edges.

## How it is done in a mock-up

`tools/mockups/view.py` holds a small tool: solids (boxes, drums, turned shapes, tubes for roots) are set down in real lengths and painted by these rules, each
pixel asking which way its surface faces and taking a tone of its own stone. Texture (courses, joints, bark, drums) lies on the solid, so it turns with it.
`stonework.py` has the pieces, `mother.py` the Moss Mother as she was first filmed, who is made of the same solids and so can move.

A place is staged among the game's own things. `tools/mockups/stages/glade.layers` is two maps, the ground and what stands on it, and `StageShots.StagesInLayers`
has the game paint them apart: ground, trees, flowers, rocks, shadows, daylight. `glade.py` set the simple temple down among them and puts everything in order from
north to south. `sanctuary.py` is the temple as it is now, on `sanctuary.layers`, its stonework in `masonry.py`; `look_sanctuary.py` draws the pictures. Delete `build/shots/stages/<name>` after changing its map, or things that were taken out stay.

When a piece goes into the game it is painted in C# as everything is. The mock-up is the picture to match, not code to carry over.

## Things built of cubes

*23 December 2026. The owner, of the Blushgrove's second round: "think more top-down and 3D look for everything! Also, think cozy, lively, warm interiors! Think nice tiles and blocks! ... Stress test everything!" `tools/mockups/block.py`; the pieces in `tearoom.py`, `teahouse.py` and `garden.py`; the stress test in `blushgrove_stress.py`.*

Things drawn as pictures had crept back to being seen from the front. Since then a thing is **built**: of little cubes, one to a pixel, as many as it takes (a table is a board on legs, a jar is a turned pot with a lid), and the tool looks at it
by the rules on this page. It finds the top and the front, what stands in what's light, how closely a corner is hemmed in, the pale line round a top, the shade under whatever hangs over, and the shadow on the ground. What is left to decide is the shape, the colours and
what it is made of. What was learnt:

- **A pattern has to differ by a whole tone**, or it is lost when tones are rounded; calm things (cloth, a roof, a parasol) have their small steps switched off (`edge`).
- **Faces are still drawn by hand** and set on the solid (rule 9): the old man's, Hazel's, the capybaras'.
- **Somebody behind a counter** is seen to the chest when the counter's foot is about 25 pixels south of theirs. Nothing tall stands on the counter before their face.
- **What stands against the near wall** loses its lowest eight pixels behind the wall's top: put low things (shoes) half a tile further in.
- **A window looks one way**: into a room it shines by day, out of doors by night. A lattice is one grid over all the panes that stand side by side.
- **A lamp lights what is below its cap.** The cap itself stays in the evening, or the lamp reads as a white hat.
- **Indoors in the evening the blue goes**, and the fire is what one sees by; out of doors it stays.
- **No crown hides what one comes for.** The places that must be seen are a list (`KEEP`), and a tree whose crown would lie over one, or over a way, is not planted.
- **One mask of shadows for a whole place**, laid down once, so that two shadows on one another are no darker than one.
- **Flat things have a thickness**: a stepping stone is a hand high, with a near side and a little shade; water lies lower than the grass, and on its far side one sees the bank go down.

## What grew, and what lives

*23 December 2026, evening. The owner, of the third round: "A few things seem like they went a little too fast! E.g., the fox, e.g., the trunk of the main tree - make it not many shapes - ONE COHERENT NICE TWISTED TRUNK." `tools/mockups/solid.py`; the trunk in `trunk.py`, the fox in `fox.py`.*

Cubes are right for what was made with a saw. A trunk or a fox has no parts and no edges, and built of parts it looks like parts. So it is one **skin**: a function that says of every place how far it lies from the thing's surface, limbs running into one another. The same rules look at it: the ground true, a height
straight up the screen, the light from the upper left, a few flat tones, no lone pixels. What was learnt:

- **One idea, carried from the ground to the top.** The old cherry's trunk is five strands wrung round one another once: the roots run out the way it turns, the boughs leave it the way it turns, the bark's lines go with it. Nothing is set on it: no rope, no hollow, no moss.
- **A small animal is drawn from the side.** Head on, a fox twenty pixels high is a post with ears; from the side it is a fox at once. It walks from side to side on the screen where it can, and its feet cover the ground it moves by.
- **What is in the foreground is lighter than what it sits on**: the stone fox a tone or two over its block.
- **Moss is not a patch of green on a stone.** It lies on the whole back of a boulder, or it is not there. A stone in the grass is set into it by blades of that same grass, lapping over its near side.
- **A roof is flat pieces**: four sides, each one tone, a pale line where two meet. Leaves (a tea hedge) are laid leaf by leaf, as the bushes' are; noise is never a leaf.

## Bushes and stones one looks down on

*The owner, of the fourth round: "Pebbles near river - better 3D and quality art" and "Bushes - I LOVE THE LEAVES - but better 3D near top". `tools/mockups/leafy.py`; `garden.stone`, `blushgrove.strew`.*

- **The leaves stay, what they lie on is new.** A bush is a shape first (`solid.py`): a broad back in the light, a side that falls into its own shade, a dark narrow foot. The leaves are laid on it from the back to the front, all alike, each keeping its lit upper edge, and then the whole, leaves and what lies between them, is lit as the shape is. Shade put on leaf by leaf made rings and noise.
- **Along its back stand the tips of leaves**, never a dark rim: the far edge of a top is in the light.
- **A hedge is bushes side by side**, a tile each, dark where two meet, so one sees which one one picks.
- **A stone is cut by planes**: a broad top, a front, two sides, one or two slants, no more. The pale ridge runs only where the top turns over into the front, as in the owner's own rock; a pebble has three tones and no ridge.
- **Stones lie as a river leaves them**: a great one now and then, two or three middling ones against it, pebbles about its feet on the grass and in the water, and then a stretch with none. All of one size in a row reads as beads on a string. The great ones stand and are walked behind; the rest lie in the ground's picture, grass over their near side, a thin broken line of foam round what is in the water.
- **A thing one comes for is worth an hour**: the chest is a shape with a round lid that truly turns on its hinges, in three materials, with a blossom for its sign, nails, a lining, and light in it.

## What is worn, and what is given

Decision 0136 has the rules for armour. **A gift is held up**: it goes from whoever gives it in an arc to over the explorer's head, both arms go up to it, light turns behind it for two seconds, it is put on, and a card says what it is and what it does, in the interface's own frame (`tools/mockups/gifts.py`).

## Petals, and whatever else is small and loose

*The owner: "too many cherry blossom leaves fly up when walking around even where they are not. Reduce this animation, make sure we get it right so it doesnt appear above eg arch etc. And scatter more and not as big lumps where they are now."*

- **Each petal is known.** They lie singly and in handfuls of three to six over the whole place, more under a tree, always with grass between, never as a carpet; the list of them is what is drawn, so only what truly lies somewhere is stirred there, and it is gone from where it lay.
- **Few move**: one in three of those under the feet, six in the air at the most, as high as a knee, down again within a second and a half. One at a time comes off a crown, some more off the old one.
- **What is in the air stands somewhere.** It is sorted by its place on the ground like all else, and never drawn over anything that was built.

## What one is about to use

Nothing in a place happens of itself. What the player stands before, or points at, has a thin line of light round it and the key over it, which goes down as it is pressed; `E` uses the nearest thing one faces, a click uses the thing under the pointer, and both do the same.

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

## Fire, giant caps, and how bright a place may be

*23 December 2026. The owner, watching the wonders being drawn: "Started out amazing, art slowly becoming worse! Be strict with yourself, iterate, and perfect the artstyle in line with our game".* The first lake of
fire was noise from edge to edge and the first giant caps were shiny balls in three sweet colours. What put them right, and holds for whatever comes next:

- **Begin from the game's own nearest thing.** Fire is painted as the pond is (a bank with a face, a line where it meets the surface, a flat body, short glints a pixel high), a giant cap as the small mushroom and the
  glowcap are (few flat tones, light side and dark side parted by a clean line). What the game has already (its grass, ferns, bushes, flowers, slabs) is used and not drawn again.
- **A thing that glows is itself dark.** The ground round it is what is bright. A cap's light comes from under it and falls on its stalk and the grass; its top has four dark tones and some paler spots.
- **Hardly anything on a screen is bright**: of our references under 7 % of a screen is over 200 of 255, and what is lit lies in the middle, 36 to 90. Measure it; a place over 10 % is glaring. Haze round lights
  (bloom) stays under a third of what first looks good.
- **Large flat shapes of several sizes, no grain**: plates of one size read as paving, one tone cut by a field's contour reads as marble. What drifts goes by whole pixels and keeps its shape.
- **Put it beside a reference and beside the game before showing it**, each time, and not only the first of a set.

## Water, and a large living thing

*23 December 2026. The owner: "better water physics/ripple effect. See core keeper. And better whale 2.5 (almost 3d) look! Especially when jumping". `tools/mockups/water.py` and `whale.py`.*

- **Water is dark, and what moves on it is thin lines.** In the reference nothing on the water is a thick glowing ring: one sees through it, the bank goes on down under it, lights lie in it upside down, and a ripple is a
  broken line a pixel wide where the slope turns to a light. Ours is a height for every two pixels, a wave that runs, is thrown back by the shore and dies; it is drawn by its slope alone.
- **What lies under water is seen through that slope**, moved by whole pixels: the stars, the bottom, a body, whoever stands in it upside down.
- **Still water is still.** A breath of air here and there, a few glints; not dashes all over.
- **A splash is strands**, each with a way of its own, large drops at the foot and small at the tip, over white water that opens, comes apart in holes and is gone. A wall of water all round reads as a cup, or as ice.
- **A large body is modelled round, then drawn flat**: a surface in three directions along a spine, every point knowing which way it faces, lit from the upper left into eight tones and no more. When it turns over, its
  pale belly comes into the light by itself. In a leap it is wrung a little: the head turns more than the tail, and the fins hang.
- **What leaves the water is cut at the surface**: what is out is drawn over everything, what is in is drawn with the water, paler the deeper.
- **The shore is round, the tiles are not**: a line where water meets sand is taken from the distance to the tiles' edge, blurred, never from the tiles.

## A place that is not bare

*23 December 2026. The owner, with two pictures of the reference game: "Make my forest, oasis, etc. AS LIVELY, INTERESTING, and less bare! Not overcrowded, but interesting and engaging!" `tools/mockups/lively.py`, `forest.py`, `cove.py`, `oasis.py`, `fossil.py`.*

- **The ground carries the place, not the things on it.** Sand has the wind's long curves, strong here and gone there; a path is light where feet go and dark at its sides. Then a few small things, by handfuls: shells, stones, driftwood, leaves.
- **Light lies in pools, with cool dark between**, and a crown throws one flat ragged shade; a palm's has the shape of its fronds.
- **Plants stand in groups of three to five of two or three kinds**, with empty ground between the groups. Trees come in kinds, light, dark and a few gone gold, each kind to its part.
- **One thing on every screen to walk over to**: bones to stand between, a camp and a landing, old stones that light.
- **Something small goes about its own life**: a crab, turtles that make for the water, rabbits, birds that had come to drink.
- **Bones, and whatever stands high, are round bodies put together point by point and drawn in seven tones** (`fossil.Solid`), and each rib is a thing with a foot of its own, so one walks between them.
- **Waves are waves**: the sea is the sum of many lengths, each at its own speed; the foam is a lip that runs up, a lace that opens behind it, and wet sand that dries.

## What grows low

*23 December 2026. Measured at their own pixels in the pictures the owner gave of the reference game (`references/`: 02 and 03 of `cohesive`, 29 and 30 of `terrain`), for proportions alone. `tools/mockups/greenery.py`; decision 0133.*

- **One tile wide, never more.** A low clump is about 14 across and 13 high, a tall plant 15 across and 22 to 26 high.
- **A narrow dark foot**, half a tile across: the lowest third is dark, and its stalks are told apart by darker gaps.
- **Leaves go up and out, and bend over at their tips.** Seven to eleven of them, two or three pixels broad, dark between each two; the outline is open at the top.
- **Four strong tones, the brightest at the tips.**
- **A round bush is made of a dozen or more small leaves**, each light with dark round it, and its edge is those leaves.
- **The shade is small**, a patch under the foot.
- **No dark rim** (the owner's choice): a leaf's edge is a step deeper than the leaf, as our flowers' are; the greens a little deeper than the grass keep it from being lost.
