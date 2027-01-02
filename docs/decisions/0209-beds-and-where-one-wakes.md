# 0209: Beds, and where one wakes

Date: 29 December 2026. Status: the owner's choice ("All six"), built in the look he led it to. Adds to 0141 (the world's hours), 0145 (sleeping at the tavern) and 0205 (what a compass points to).

## Context

Step 6 of the plan: "A bed that sets where you wake." Six were drawn to choose from, and he took all. On seeing them in the game: the iron one's blanket was too short for its open foot, the log bed and the leaf bed could be better, the bedroll wider, and all as long and as wide as the patchwork one; every blanket was to have the light on its left edge that the patchwork's has; and "When in bed, raise the blanket a bit more realistic!"

## Decision

**Six beds, a line each in `Content/Beds.cs`**: moss, straw, patchwork, logs, iron, and a bedroll a tile broad to take along. Two are made by hand, from the first things one finds.

**E at one, and the player lies in it** (`Sim/Rest`). A little later the light goes, and they get up with all their hearts and their Glow. The world's hours go on to the next turn of the day: whoever lies down by day gets up of an evening, by night of a morning. That time is kept as seconds slept (`Rest.Slept`), which the tavern's clock adds, so everything that goes by the hour does.

**Nobody lies down with something after them**, or who was struck a moment ago; whoever is struck in bed, or loses it, is up at once.

**From then on they wake there when they fall**, for as long as it stands: the last bed slept in counts, and a compass points to it. If something was set down where they stood, they get up at the nearest place that is free. If the bed is gone, they wake where they began, and are told.

**It is seen.** A bed with somebody in it says so in its tiles' own bits, and is drawn with its blanket raised over them: broad at the shoulders, narrower to the feet, its pattern bent as cloth bends, light on the left and shade on the right, and two frames for a breath. Whoever fell is seen to lie there as the light comes back.

**Every cover lies in the same place and is as long and as broad** (`cover` in `tools/mockups/beds.py`), with a column of light along its left edge and its right side in the shade.

## Consequences

- A new bed is a frame and a cover in `beds.py`, a line in `BEDS`, one in `HELD` for the bag, a line in `Beds.cs`, and a run of `export_home.py`.
- Whoever lies or sits on something is before it: the pass that sees through what the player stands behind goes by the line they are drawn on.
- What the beds take to make is proposed, the owner's to judge.
