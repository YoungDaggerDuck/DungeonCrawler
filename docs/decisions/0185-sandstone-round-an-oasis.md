# 0185: Sandstone round an oasis

Status: accepted (the owner, 28 December 2026: "Sandstone is great!"). Adds to 0104 to 0108; amends 0052.

## Context

The owner chose sandstone for the rock round the oasis and asked how sand and stone could both be had. The answer he liked: sand is what the wind leaves, and sandstone is what lies under it.

## Decision

**A structure may have rock of its own round it** (`Girdle`, `Gen/Girdles.cs`): for five to eight tiles round an oasis the land's rock is sandstone. Nothing is opened or shut by it. Where there was a cave, sand has blown in, with the stone bare along the walls.

**In the oasis the stone lies bare in patches close to its walls**, never in the open nor by the water; and wherever one digs there is stone, for no wind ever came there.

**Sand and plates lie in each other by whole plates** (`TerrainPainter.Blown.cs`): a plate is bare, all of it, or under the sand, all of it. There is no line round a patch, no blade and no shade between the two ("should blend better with the plates").

**The shade at an oasis' edge is warm** (`Daylight.OnSand`), off the sand and the stone, not the green of leaves.

## Consequences

- Rock round a place goes no farther than twice `Plots.Reach`, so a tile asks four plots at the most.
- A valley of sand has the warm shade too, and its sand thins out at its edge as the oasis' does; its rock is the land's.
