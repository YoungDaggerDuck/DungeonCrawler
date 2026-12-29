# 0193: A pick's stroke

Status: proposed, the owner's to judge (28 December 2026: "something with the pickaxe swing animation looks off?"). Changes 0113 and 0116 for picks.

## Context

A tool turned once round the hand, from behind to in front, and began again: struck twice, a pick leapt from the end of one swing to the beginning of the next, thirty pixels in a frame. And to the west every tool had been mirrored twice since the explorer was carved anew (0144), so that it pointed into whoever held it.

## Decision

- A pick comes down in four frames, stays on what it strikes for a moment, and is lifted again; with the button held it goes up and down and never leaps. Struck once, it is put away from where it is.
- To a side it goes round the hand, from over the shoulder to before them, its broad side to us, as the owner drew it. **Up and down the screen it goes over the head, in one hand, its narrow side to us** (the owner, 29 December: "Can picking/hacking up and down not be more that direction pickaxes instead of sideways pickaxe? Like overhead?", "I just wanted narrow side and that angle you know?"): five places from lifted to struck, for which the explorer has poses of their own (`FigurePose.Chop`), and the pick is made as the round thing it is, of the measures it was drawn with, and seen from where everything is seen from (`tools/mockups/chop.py`, `ToolArt.Chops.g.cs`), in the colours of each pick.
- It strikes as the button is pressed, as before: what is struck is struck at once, and the picture follows.
- As it bites, whoever digs leans a pixel into it.
- Dug toward us, the pick is seen over the block it strikes.
- To the west every tool is what it is to the east, the other way about.

## Consequences

- The sword keeps its swing; to the west it is right now too.
- `StrokeTests` holds the reach in all four directions, that nothing leaps, and that west is east the other way about.

What of a pick is seen beside a wall is decision 0201.
