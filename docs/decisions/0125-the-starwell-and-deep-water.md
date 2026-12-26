# 0125: The Starwell, its whale, and water that moves as deep water does

Status: accepted. Date: 23 December 2026.

## Context

The owner chose the Starwell from the mock-ups of wonders ("I like 1 and 2. Keep those!"), asked that it give a spell, and of its water: "much slower ripples - more aesthetic", then "Work on actual ripple physics and like not just circles. See core keeper pls".

## Decision

- **The place** is a stamp (`StarwellPlan`, `Structures.Starwell.cs`), one in the mossdeep and one in the cinderways of every world (`StructureSite.InWorld`, decision 0120). Its water is a hand deep: feet walk on it (`star-water`), nothing is built on it, and nothing comes there of itself.
- **What is done there** is a system (`Sim/Starwell`): stand still and a whale comes up; she follows ripples. Led over the five sleeping stars, she has her calf again, and the well gives the Breach wand (decision 0124), once. What is done for good is kept in tiles (`woken-star`, `star-heart-given`); what is under way is saved (`starwell` in `world.json`) and hashed.
- **The water is deep water** (`Art/DeepWater.cs`). A height to every two art pixels, thirty steps a second, pulled level by the root of minus the Laplacian, as one kernel of thirteen by thirteen (Tessendorf's way). Long waves outrun short ones, so a touch falls apart into a train of waves, whatever moves leaves a wake, and a shore throws waves back. **Nothing draws a ring or a wake.**
- **It is seen as glints**: lines a pixel wide where a wave, with a little chop always there, leans to the light, in the colour of the light that falls there. What lies under it is moved by whole pixels.
- The whale is one body modelled round (`StarWhale`), drawn flat in eight tones, and cut at the surface.
- The pool is painted a row of tiles a frame when first seen, so no frame waits for it.

## Consequences

Drawing it costs about 5 ms a painted frame on two slow cores and makes nothing new; only what is in view is painted. Ponds and springs keep their own water for now (decisions 0089 and 0108). A wave's strength is one number (`Pull`): raised, all of it is quicker.
