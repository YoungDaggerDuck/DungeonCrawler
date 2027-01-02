# 0277: Lava: an amber pool with stones and bubbles in it, kept in squares

- **Status:** accepted; its colour and the horned skull beside it are not to be changed (the owner)
- **Date:** 2 January 2027
- **Adds to:** 0081, 0128 and 0272

## Context

The owner, 1 January 2027: "Magma needs heavy redesign from scratch! This vivbe doesnt fit our game". Of five new ones he took the third: "I like this color - but add some stones in the lava, lava bubbles, etc. and then its good", and the sword in it was to be drawn anew, with lava going
up it.

## Decision

- **Calm amber, few tones, slow** (`TerrainLooks.Magma.cs`): a thick water (`LivingLook.Thick`) whose folds wander slowly, a darker rim where it cools at its bank, tongues of light in it, a bubble now and then that swells and breaks, and dark stones standing in it. It gives light
  (`ChunkBaker.WaterLights`).
- **It goes on and on, so it is kept in squares** (`LivingLook.Vast`, `OpenWater.Square`, 24 tiles): any other water is one body, known whole; a lake of lava here and a river there are all one, and no body of it is ever known whole. Each square knows so many tiles round itself as its look
  reads, and paints only its own.
- **It can be crossed.** A lake of lava that is as broad as it likes shuts in what lies behind it: on one isle a hill could be reached by nobody. So a neck of land goes through it, in one out of forty tiles or so (`GroundPatch.Within`), as one goes through the
  marsh's water and the ruined city's.
- What a water is painted with and keeps nothing in is one set of sheets for all of them (`WaterScratch`), as large as the largest yet painted.

## Consequences

- Where two squares meet nothing is to be seen: `VastWaterTests` paints a lake across four of them, and beside it the same lake in the middle of one, and compares them.
- Of the isle of fire some 93 tiles in a hundred are walked to from its beach, and 99 if one digs (`ReachTests` walks four whole islands out past their shores).
- Frames beside many waters are some five times cheaper to make ready than they were, at the oases too.
- A water that may be endless later (a river through a land) says `Vast`, and nothing else changes.
