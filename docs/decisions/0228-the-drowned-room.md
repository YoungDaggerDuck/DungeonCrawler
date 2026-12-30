# 0228 The drowned room: water that goes out, and comes back

- Status: accepted (the place is the owner's choice: picture 115, "Pull the plug. The water sinks, ring by ring, and what lay under it is dry"; how it plays is ours)
- Date: 30 December 2026

## Context

A hall under water, and a chain. The owner chose the picture. As drawn it was one pull and a dry floor. A place to come back to wants a reason to hurry, something worth looking at under the water, and something to be careful of.

## Decision

- **Water by a number for each pixel.** `DrownedPlan.Order` says of every pixel of the basin how full it is when that pixel falls dry: from the rim in to the drain, by no straight line. The simulation asks it for the middle of a tile (ground that is water, an edge, or a floor), the client for every pixel. So what is seen sinks and rises by no step, and feet and eye agree to half a tile.
- **The floor is one picture** (`DrownedFloor.g.cs`, `tools/mockups/drowned.py`): a mosaic of two fish that swim round the drain, fourteen tiles by nine. It is painted the same dry and under water; the water is a picture of its own laid over it before the light (`DrownedWater`), by the slopes of the same water every pool has, seen through, the deeper the bluer.
- **It comes back.** The stone sinks into the drain again after 25 seconds; four seconds before, it is told (it gurgles, the floor shakes). The water rises from the middle out in seven seconds, slower than one runs. Whoever is still down there is carried to the ledge, and loses a heart and a little.
- **What is down there**: coins, once; four fish left without water, once a day; six pots; a chest where it falls dry last, whose lid has to be heaved at three times; and two puddles that are puddle slimes, among some that are none. What stands there is there while its tile is dry; a pot broken stays broken, a slime slain stays slain. What floats is carried to the ledge.
- One may pull the chain as often as one likes.

## Consequences

- Whoever draws the world with a renderer of their own hands it the scene's `DrownedPool`.
- `Mob.OfWater` marks a creature that belongs to such a water: it goes with it. It is saved and hashed.
- Another basin of this kind is a plan with an order and a floor.
