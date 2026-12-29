# Milestone 25: rock in layers, and picks

The third step of the plan for the whole game (the owner's doc "The whole game: content plan", stage 1, step 3): "Every mass of rock lies in layers: the land's own rock outside, then rimstone, then slate, then deeprock at its core. Each needs a better pick." Say **layers** to the owner, never shells.

Branch `m25-shells` from `main`. Generation versions 240 to 259. Decision records from 0180.

## What the owner has said of it

All of it, in order, is in `progress.md`; the looks are chosen. The words that everything here is held to:

- "generally play towards our tile setup"; "Remember tile based and detail level and uniqueness"; a rock's 3D "should only be very subtle"; top and front of one piece, the edge between them uneven by the rock's own pieces, and always clear which is which.
- "not every room needs a 'treasure' point in middle": most hollows have nothing special in them.
- Of what grows in rimstone: its own cool mint, colour only from a few flowers, nothing dense against a wall, nothing over a wall.
- Of marble: "large pretty white slabs, some sheen, veins"; no line between tiles, no shading, no stripes of light.
- "This is so fucking good! Now proceed!" (28 December, 11:54): everything below.

## What is built

1. **The rock**: slate, deeprock, sandstone, white, rose and navy marble as walls, floors and blocks one can carry home; rimstone, which was there, can be broken now. From `deepwall.py`, `slatewall.py`, `stonefloors.stone_plates`, `marblecaves.py`, `shells.py`.
2. **Masses of rock in all sizes** (number 3 of the map picture): a small one is rimstone through and through, a middling one has a heart of slate, a great one of deeprock. Off the coast, the valleys and home, and round every broad place, which is there first; never so that anything is closed off. Hollows in them.
3. **The hollows**, each by its layer: small level pools and mint plants in rimstone; fossils as reliefs in slate; geodes, crystals and opals in deeprock. In a rare one a stone forest (slate) or a stone garden (deeprock). `rare-rooms.md` has the rest, for later.
4. **Marble caves**: a mass whose heart is marble: one white and one rose near home in every world; navy a rare third far out. The floor polished: what stands on it is seen in it faintly, a flame better, and glints come and go.
5. **Sandstone round the oasis**: walls of it, its plates bare along them and wherever a block is dug out, sand in the open.
6. **The torch**: the branch, burning in eight pictures.
7. **Picks**: copper (breaks rimstone), bronze (slate), iron (deeprock). One too weak rings off. Until there are veins, a furnace and an anvil (the next step) ore comes by luck out of the rock that will hold it, and the workbench makes the picks.

Ten worlds looked at, a film of digging in through every layer, tests, records, notes, a pull request, a build to play.
