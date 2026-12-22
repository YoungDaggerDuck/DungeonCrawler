# 0119. Built walls as they were, and a timbered top of whole beams

Status: accepted (the owner's word, 22 December 2026). Takes back decision 0118; amends 0111's timbered wall.

## Context

Decision 0118 made a built wall's top as thick across the screen as down it, which hid a whole tile behind it. The owner asked how the model
does this (`docs/art/walls.md`, "What stands behind a wall") and was shown three ways (`tools/mockups/look_walls3.py`): that one, the model's black
tops, and thin walls. They chose none: "I prefer then go back to our thicker and thinner - just our old version! And refine top
texture of the wooden one - don't like that too much!"

The timbered top was planks four pixels wide with broken grain inside a rim of three tones. In eight pixels that reads as noise.

## Decision

- **A built wall is decision 0111's again**: eight of top where it runs across the screen, sixteen where it runs down. The code of 0118 is gone.
- **The timbered top is laid of whole beams**, half a tile broad and three tiles long (`TerrainPainter.Built.cs`, from `tools/mockups/look_walls4.py`, B
  of five): one where the wall runs across, two side by side where it runs down, so that the two thicknesses are what one would build. A
  beam across lies over the ends of those that run down, and shades them; where two meet end to end is a joint with a peg either side. Nothing
  else is on them.
- It was built without waiting for the owner to pick, since they had asked to move on. They then asked for ten to choose from
  (`tools/mockups/look_walls5.py`) and picked it, the first: "Big beams pegged - but darken it a bit more".
- **The top is an eighth darker than the front** (`Palette.BeamTop`, `BuiltLook.Top`), but for the lip over the face, which keeps the front's own light:
  the beams stand off from a wooden floor, and the edge shows how high the wall is. (A quarter was "a little too dark".)

## Consequences

The door frames, the light and the pointing are as they were before 0118. Another top from the sheet is a change to two functions.
