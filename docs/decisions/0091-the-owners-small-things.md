# 0091: The owner's rocks, flowers, stumps and logs, set into the turf, their shadows cast by the light

- Status: accepted (milestone 18)
- Date: 19 December 2026
- Amends: 0078 (the meadow's boulders, flowers and logs), 0084 (a short log's picture), 0086 and 0087 (flowers and pebbles
  lay flat; now they stand)

## Context

On 19 December 2026 the owner asked for "smaller foliage! Rocks, flowers, trunks! 10 versions for me to evaluate!"
(`tools/mockups/look_foliage.py`). They steered the first round: "more natural and fitting shadows and have the grass/dirt
around them feel more natural so they are breaking out a little bit … fit rocks and flowers within 1 tile (can be taller)
and trunks standing 1 and lying maybe 2", and "Shadows should leverage existing lighting system - so not be part of the
drawing but shading still can of course!" Of the second round they said "This is so fucking good! Implement in game and
show 10 random meadows".

## Decision

- **The pictures are the mock-ups.** `tools/mockups/export_foliage.py` writes the second round's thirty into
  `src/Game.Client/Art/ObjectArt.Foliage.g.cs`, and more versions of some made from moved seeds, so that a field of them
  is no row of copies: each a palette, the rows of what stands and the rows of the ground under it, over one box with its
  tile's foot in it. `ObjectArt.Foliage.cs` draws them. The kinds and their designs:
  - `boulder`: the stone, the boulder, the mossy boulder, the flat slab, the stacked stones, the warm stone, the standing
    stone, the three stones, the moss-capped stone, and three more (twelve);
  - `pebbles`: the pebbles, three ways;
  - the flowers, a colour a kind as decision 0087 keeps them: buttercups and a mixed clump (`flowers`), daisies
    (`flowers-white`), pink campion and clover (`flowers-pink`), violets, poppies (`flowers-magenta`), peach stars, each
    three or four ways; blue spikes are bluebells and lupines;
  - `tree-stump`: the five stumps; the short log (`log-short-west`, `log-short-east`): the five logs.
- **Set into the turf.** Blades of the meadow's grass grow over a thing's foot in its picture, darker on its shaded side,
  and a clod of earth lies at either end of its foot where it broke the turf: its `Picture.Ground`, drawn with the ground,
  under everything that stands and before any shadow (pass 2). The flowers and pebbles therefore stand (`Flat` no more):
  they still stop nothing, and their stems may rise over the tile north of them.
- **A trunk's edge is darker brown** (the owner: "make the edges a little darker brown (specially each end of logs) to give a
  depth perception on the grass"): a stump's or a log's outline is two steps down its own ramp where it faces down or right
  and one where it faces the light, a log's far end and the last column before its cut two steps all down, the rim of a cut
  face the bark's second tone; never the darkest, so the lab's rule against ink outlines holds (`look_foliage.darken_rim`).
- **The light casts their shadows** (`ObjectArt.Cast`, `Picture.Cast`): from the picture's own pixels, each falling from
  its height over its column's foot down and to the right (0.6 across and 0.32 down a pixel of height), deep along the
  foot, lighter beyond, frayed at its edge and rounded at its corners, in the trees' shade green. One rule for every thing;
  nothing of it is in the picture. A thing with a cast shadow has no oval.
- **Sizes.** A rock, a clump of flowers and a stump are a tile across (a pixel or two of grass more); the tall ones rise
  over the tile north. A short log lies over two tiles, cut at the line between them, picture, ground and shadow alike, so
  the pieces meet. The meadow's fallen logs are short ones now, one to three (generation 103); the log of three tiles stays
  for whatever else lays it.
- **Variance with coherence.** A boulder's design is grey, warm or mossy by a slow field over the world, as a tree's
  colouring is (decision 0090), and its shape by the tile, so the stones of a stretch are of one rock; flowers keep the
  chessboard, so two side by side differ; anything else is by the tile.

## Consequences

- Changing one of these looks is a change to the mock-up and a run of the exporter; the generated file is never edited.
- Anything else that stands may be given a ground and a cast shadow the same way.
- The flowers' item, and the stems a clump picked leaves, keep their pictures.
