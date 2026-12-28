# 0193: A pick's stroke

Status: proposed, the owner's to judge (28 December 2026: "something with the pickaxe swing animation looks off?"). Changes 0113 and 0116 for picks.

## Context

A tool turned once round the hand, from behind to in front, and began again: struck twice, a pick leapt from the end of one swing to the beginning of the next, thirty pixels in a frame. And to the west every tool had been mirrored twice since the explorer was carved anew (0144), so that it pointed into whoever held it.

## Decision

- A pick comes down in four frames, stays on what it strikes for a moment, and is lifted again; with the button held it goes up and down and never leaps. Struck once, it is put away from where it is.
- It strikes as the button is pressed, as before: what is struck is struck at once, and the picture follows.
- As it bites, whoever digs leans a pixel into it.
- Dug toward us, the pick is seen over the block it strikes.
- To the west every tool is what it is to the east, the other way about.

## Consequences

- The sword keeps its swing; to the west it is right now too.
- `StrokeTests` holds the reach in all four directions, that nothing leaps, and that west is east the other way about.
