# 0190: Light that has a direction, and walls that know which way they face

Status: accepted (the owner, 28 December 2026, of the walk past the rocks: "The video looks real good", "I like first try the most still"; that evening: "Amazing! This is great!"). Changes 0014 (light on walls) and the light of the engine guide's §5.9.

## Context

A wall was one flat picture with its light painted in, from the upper left; a torch made all of it brighter. The owner asked for "dynamic 3d lighting" and whether blocks should be understood as solid, and then: "efficient and optimal", "scalable, robust and can also work with other mechanics later", "keeping it simple".

Looked at: a true 3D engine seen from above; solid blocks lit in 3D and cut to pixels; and pictures whose pixels say which way they face. The first two cost what the game is (tiles one can dig, art by rule, no shaders of ours), and he liked the third best, flat steps and all.

## Decision

**A pixel of a wall has a word beside its colour** (`Relief`): which way it faces, how much light it takes, and whether it is part of a front. The painter writes both. The floor, what grows and what lives stay as they are painted.

**The light has four points to a tile each way** (`LightField.Points.cs`), each with how much there is and where it comes from. A lamp's stamp is worked out in as fine (`LightStamp.Fine.cs`): a flame has a breadth, so a shadow is sharp by the rock that throws it and soft farther off, and no edge in a cave is hard.

**Each frame the two are put together** (`ReliefLight`), eight pixels at a time, on the walls that can be seen, in flat steps:

- a front takes the light at its foot, and much of that of all the floor before it, running evenly from one block to the next;
- a top takes the light of the brightest floor within a tile of it, whichever side that is on, ending softly and round at one and a half, so the far edge of rock two tiles broad stays dark (the owner, 28 December: "sometimes you can see tops of walls behind the current wall? Even when you shouldn't be able to see that room?"); over a front it has at the least that front's light, less and less toward its far side;
- what is built is lit whole, as it was (0111).

**In a cave there is more light by a flame than a floor is painted for**: pictures of light say half of it and are laid with `BlendMode.Overlight`; what is pale does not burn out (`Knee`); the air about a flame is a little blue. Where any daylight falls, light is as it was before: it only takes away.

**What stands is lit from the side its light is on** (`Art/LitSides.cs`), and throws one soft shade away from it (`Art/ThrownShade.cs`), from pictures kept by kind and by way.

## Consequences

- No shader of ours, nothing new in the simulation, in what is saved, or in how a world is made.
- A frame's light costs some two milliseconds more than it did, on a machine with two slow cores and no graphics card. Nothing is made anew in a frame (`InterfaceCostTests`, `PlaceCostTests`).
- What walls look like by a torch is no longer in their pictures: look at them in `build/shots/walls/`, or play.
- **A torch in hand that lights the way** is built, for the light is at its best when it moves (`Look.TorchInHand`), and is off until the owner has said so.
- The way light comes from is there for whatever wants it: water that glints toward a flame, snow that lies on one side.
