# 0188: One build for every rock, and its top told from its front

Status: accepted (the owner's words of 28 December 2026, evening). Changes how rock is drawn in 0013, 0014, 0021, 0022, 0023 and 0180: which tiles have a front, and that rock is a block on its tile, stay.

## Context

The owner could not tell the top of a wall from its front ("Looks a little muddy now!"), found our walls flat beside other games' ("make the rock wall a tad more 3D"), and wanted them "a tiny bit taller ... and then the area you can see on top slightly smaller". Then, when some rock was built in one way and some in another: "Why is the height etc. suddenly messing up? We had landed on this". So there is one build, and no rock has another.

## Decision

- **Every front is as high as every other**: 18 rows (`Look.FrontRise` 2 over its tile), whatever is behind it. Over it, always, **six rows of top** (`BandHigh`); a block that stands alone has them too.
- **The top is the lighter surface.** Its own tones are lighter, and the light on it is never less than that on its front (decision 0190).
- **The black inner**: some five pixels of top in full light, then five steps of a pixel each down to black (`TerrainPainter.Tops.cs`, `Shown`). Four blocks together have a little of it; a wall one block broad only a dark seam.
- **A top is painted in the language of its front**: slabs that lie a little aslant, a worn edge. The line between the two goes in and out by the stones, and never jumps.
- **No dark line round a top**, and rock never runs together with the floor: a front's foot is uneven, and the floor is darker toward it (`TerrainPainter.Foot.cs`), nowhere else. Out in the sun rock throws a short shade to the right, in the ground's own colour for shade (`GroundLook.Sunless`); a hall of marble, a silver meadow and a lagoon have no sun.
- **Rock differs in its masses, not in its build**: tall stones and earth (`MassLook`), dripstone (`DripLook`), plates of slate, basalt's columns, rock that is one and cracks (`RockSheet`); and what lies on it: moss, ash, turf (`CoverLook`), which hangs over an edge in blades. A corner that stands free is broken off (`TerrainPainter.Corners.cs`).

## Consequences

- `ApprovedWallTests` holds each of these for every rock there is; `ReliefTests` paints them all by torchlight (`build/shots/walls/`), and `RocksFilmTests` walks past them.
- To paint a chunk's walls takes some 6 ms where it took 2 (on the machine that builds it); walking, a quarter of a chunk is painted ahead in a frame.
- Small rock is where a change to the build is seen first: look at single blocks, thin walls and the end of a wall before anything else.
