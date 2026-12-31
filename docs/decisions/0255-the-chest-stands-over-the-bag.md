# 0255: A chest's window stands over the bag, and the hearts make room for it

- **Status:** accepted
- **Date:** 31 December 2026
- **Amends:** 0169 (where a chest's window is)

## Context

The owner, looking at the window of an open chest: "First: center chest opening ui above inventory ui."

It stood over the bag's own columns only where there was room for it beside the hearts, and at 1280 by 720, and in every window of that shape, there was not: it went some twenty pixels to the right of the bag, and looked like a mistake.

## Decision

- **The window of a chest is always in the middle, over the bag's own columns**, slot over slot.
- **Where the hearts would lie under it, they make room.** While such a window is open, hearts and droplets go in rows of five beside it (`Layout.InARow`), or in rows of as many as there is room for, three at the least; if there is no room for three, the interface goes a step
  smaller (`Layout.FitsChest`). What a meal still does is said under them then, one line for each. With nothing open, with the bag alone, and in every window that has the room, all of it is where it was.

## Consequences

- There is one more thing a layout made for a chest decides, and it decides it once: whoever draws a heart or a droplet asks for its place (`HeartCell`, `DropletCell`), never works it out from the row.
- `ChestWindowTests.TheWindowStandsOverTheBagAtEverySize` holds it at every size of a window and with up to twenty-four hearts.
