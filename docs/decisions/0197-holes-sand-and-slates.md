# 0197: Holes in the ground have depth; the edge of sand; slates

Status: proposed (29 December 2026; found while looking the caves over, a page of before and after sent to the owner). Changes how a pit is painted since milestone 3.

## Context

Since every wall got a front of one height and tops with a black inside (0188), a pit was the one thing left with no depth: a flat black shape with three dark rows at its far side, easily taken for rock one cannot see into, and under a wall's front for a fault. The owner, 28 December: "make it easier to see and understand depth and height perception".

## Decision

One looks down into a hole from the south, as one looks at everything (`docs/art/view.md`). So its **far side is seen**, eleven rows of the ground's own stuff in the ground's own tones, in lumps wedged in one another, their light on the upper left, a pale edge along the brim; it goes into the dark in six steps, slowly at first (a side that is dark from its brim on looks like a roll lying there). Of its **sides** four pixels show, dark; of its **near side** nothing. `TerrainPainter.Holes.cs`, by the tile and the pixel's place alone; it reads one tile each way.

Tried and dropped: courses (masonry), upright blocks (planks), a side as deep as the tile (a hole one tile deep had no dark in it, and looked like a log).

**Sand has no blades.** Where the desert's and the shore's sand laps over a lower ground its edge was toothed by the pixel, as grass is; now it goes out in soft tongues, by a slow field along the edge (`TerrainPainter.Autotile.cs`, `Reach`). **What lies loose in the slate** was a flat slab, grey since the slate itself turned blue (0188): now it is two to four leaves of slate lying on one another, each with its light on top and a dark side before it, as the slate's walls are (`caveforms.py`, `slates`).

## Consequences

- A hole's picture is still the ground's: no light falls on it by the way it faces.
- Where pits are and what they do is unchanged.
