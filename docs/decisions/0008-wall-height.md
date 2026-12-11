# 0008: A wall is drawn 10 art pixels high

- **Status:** replaced by 0012, after the owner's references: a wall is no longer raised, so there is no `WallH`
- **Date:** 2026-12-10

## Context

The guide (§5.1) says to settle a wall height `WallH` with a mock-up before any art is drawn, starting from 12,
and to look at a corridor one tile wide, because a wall hides `WallH` art pixels of the floor north of it. The
model's own wall height was not found out.

This is a digging game: the player makes corridors one tile wide all the time, and stands in them. In a corridor
that runs east to west, the wall south of it hides the south part of the corridor's floor, and the lower part of
whoever stands there.

`tools/mockups/wall-height.py` draws the same small scene in flat colours for heights 8, 10, 12, 14 and 16
(`docs/shots/m3/wall-height-mockup.png`). A body is a box 8 pixels deep centred on the feet, so in a corridor
the feet are between 4 and 12 pixels south of its north edge, and the mock-up stands its figures at both ends of
that.

| WallH | Floor seen in a corridor | A figure in mid-corridor | A figure pressed to the south wall |
| --- | --- | --- | --- |
| 8 | 8 pixels | whole | boots hidden |
| 10 | 6 pixels | boots hidden | hidden to the waist |
| 12 | 4 pixels | legs hidden | only head and shoulders show |
| 14, 16 | 2 or none | head and shoulders | only the head |

## Decision

`WallH = 10` (`Game.Art.Look.WallH`).

At 12 the corridor is all but closed and a figure at its south side is a head. At 8 the walls read as kerbs. At
10 a wall still has a face worth painting, a corridor keeps a strip of floor, and a figure in one always shows
head, arms and tunic.

## Consequences

- The wall painter takes its height from the one constant, so another height is a change of one number and a
  look at the review sheet, not a repainting by hand.
- Things lying on the floor in the south part of an east-to-west corridor are partly hidden. Drops will sit a
  little north of where they fall, or hover a pixel or two, when they arrive (milestone 5).
- A figure is 22 pixels tall with a large head, so that what shows above a wall is the part that tells who it is
  and which way it faces.
- If the owner wants taller walls, the price in the table above is what to weigh. A see-through outline of a
  figure where a wall hides it would soften it, and needs no shader, only a fourth depth state.
