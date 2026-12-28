# 0176: The warm lagoon, and springs that are blocks

Status: accepted (the owner, 27 December 2026: "Like where we landed for silver and lagoon"); its name, Warmwater, is his to say. Adds to 0071, 0081 and 0128.

## Context

The third thing of that border. The owner, of its first mock-up, where a fall ran down over the rock from far above: "waterfall wont work imagine player wants to mine that block etc... Although I love the look of it? Can we figure something out? Also waterfall looks too dragged out on top".

## Decision

**Water comes out of the rock by the block.** A spring (`spring-wall`) is a kind of rock, as hard as mossrock. From a cleft under the edge of its top the water falls down its own front, a tile high, and breaks at its foot. Springs side by side run together into one broad fall, and one alone is a thin one. So:

- One takes it with a pick as any rock (`spring-stone`), and that part of the fall is gone with it.
- One sets it into a wall wherever one likes, and warm water comes out of it there: into a pool if there is one at its foot, else into a puddle of its own.
- Nothing of the fall is a picture of a fall across several blocks. It is worked out from which tiles are springs (`Art/SpringArt.cs`, `Scene.Springs.cs`).

**The lagoon** is grown in rings: warm water, milky and blue-green, on black sand ground off basalt; an outcrop of mossy rock at its north bank with springs in it, and at the place's edge a small rock with one spring of its own, whose water makes a puddle, so that one sees what a single block does; a small island with a great stone; boulders with moss over some of them, in the water and out of it; reeds, ferns, and gold ferns on the side of the ash. Steam comes off it in soft puffs. It is open to a dim sky (`Daylight.AtLagoon`), and its water shines a little by itself.

**The beasts of both lands bathe in it**, side by side, up to their bellies, and do nothing to anybody: they breathe, look up now and then, and turn. They are the client's alone, as gulls and crabs are: which of them lie where is told by the lagoon's own place. What the water does round them follows their pictures.

## Consequences

- The water is an `OpenWater` as the pond's is (decision 0128), with rings round what stands in it. It is an edge: feet stop at it.
- A letter of a structure may stand rock on a ground that is open to the sky, if the letter says so (`K`, `Y`): the outcrop stands under the same sky as the sand.
- `pour.spring` is heard near a spring, one tape running into the next.
- The lagoon's part of a frame takes 0.45 ms and makes nothing new (`BorderCostTests`). `SpringTests` takes springs out and sets them down.
- `/go warmwater`. Bathing in it, or drinking at a spring, is for the owner to ask for.
