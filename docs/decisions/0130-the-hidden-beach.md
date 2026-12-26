# 0130: The hidden beach

Status: accepted. Date: 23 December 2026.

## Context

The owner asked for "a hidden beach with fossil", then "We can make both better!", then for edges that follow the tiles, and then: "implement".

## Decision

- One stamp in two maps (`BeachPlan`, written by `tools/mockups/export_beach.py`), two to a world: one in the mossdeep, one in the cinderways. `/go beach`.
- **The sea** (`sea-water`) is an `OpenWater` with `Surf`. Its shore follows the tiles within about three pixels. A wave comes up the sand in two seconds, about a tile at the most, and runs back in four; wet sand dries from the top; lines of foam roll in. Feet go by the tiles still: the thin of a wave is only seen.
- **The whale** lies on its back. Its ribs stand up in two rows, each a thing of its own with a foot of its own, so one walks in between them. Its skull is three pieces side by side, lit from one place; the bones of its back lie flat, a tile each. Which piece lies on which tile is `StructureKind.Marks`, written as the tile's state. The shade of the whole is shared out, so none falls twice.
- A crab, and three small turtles that make for the water the first time somebody comes near, are the client's (`Scene.Beach.cs`), as the birds are (0101).

## Consequences

The beach is a place of its own (`beach`), told from the oasis by its own sand (`beach-sand`). It gives nothing yet but itself.
