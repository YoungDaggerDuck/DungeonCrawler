# 0199: What one stands behind is seen through

Status: accepted (29 December 2026; the owner: "I want trees etc. to just have regular transparency when behind them instead of this pixel stuff"; "Also transparent trunk - just whole tree - looks better"). Replaces 0082.

## Context

A crown thinned while the player was behind it: every other pixel of it was dropped (0082), since everything that stands is drawn in any order and a pixel of it is there or not, or what lies behind could not be told from what lies before. It looked like a net.

## Decision

What the player stands behind is left out of the pass of what stands, and drawn after all of it, **the farthest first, hidden by what stands before it and hiding nothing** (`DepthMode.Read`), at two fifths of itself (`Look.SeenThrough`), the whole of it, its trunk too (`WorldRenderer.SeeThrough.cs`). Its light from a side and its glow go down with it. Its shade on the ground stays.

It is **whatever is taller than they are**, not trees alone: a crag, a pillar, a stand of basalt, a stone tree, a tent; no door, nothing that hangs on a wall, nothing too narrow to hide anybody (`HidesThem`). A part of a thing over several tiles is as clear as all of it. It fades as they go in behind it, by how many pixels they are in, over seven; nothing is kept for it.

## Consequences

- For the player alone, as before: a critter behind a tree is hidden still.
- A picture no longer says how much of it is crown, and none is made thinned.
- Two things one stands behind at once are both clear, and one is seen through the other.
- `WorldRendererTests.AFigureBehindACrownIsSeenThroughIt` holds that every pixel of a tree is two fifths of its own and three of what lies behind; `Look.SeesThrough` turns it off.
