# 0014: Light has a fine grid, and a wall is lit from the floor beside it

- **Status:** accepted; it changes parts of 0011. Changed in part by 0021: walls take the same light picture
  as the ground, composed as the screen shows the world, and no longer four strips to a face. The fine grid
  and what a wall's values are stand.
- **Date:** 2026-12-10

## Context

Decision 0011 gave every wall top the light that reached it, with no shadow, and blended the ground's light
between the middles of tiles, a wall counting as the mean of the open tiles beside it. Two things changed.

- Wall tops are now black, with only a rim (decision 0012). A top needs no light of its own.
- That blend let light through a wall one tile thick. The wall took the mean of a lit room and a dark one, and
  the floor right behind it was drawn part of the way towards that. With the old raised walls it was mostly
  hidden. Now it shows, and "the floor behind a wall stays dark" is one of the things the first playable is for.

## Decision

- **A stamp gives walls nothing.** `LightStamp.Share` is 0 on a wall.
- **`LightField` makes a fine grid**, four values to a tile, at its quarter points, and everything is lit from it.
  - An open tile's four are its own light blended a quarter of the way towards the open tiles on that side.
    Between tiles this gives the same smooth run as before.
  - A wall's four are each the mean of the open tiles on that side of it, or dark if there are none. So the
    west side of a wall takes the light of the room west of it and the east side that of the room east of it.
- **The ground** takes the fine grid as a picture drawn smoothed, as before, into the canvas of one dot to an
  art pixel that keeps the grain.
- **What stands** is tinted with `LightField.FloorAt`, which blends the same fine values. A thing is lit as the
  ground under it is; a test checks the two agree.
- **A wall's face** takes the light of the floor at its foot, in four upright strips, each with the light at
  its own place, so light runs along a row of walls as smoothly as along the floor in front of it.

## Consequences

- Light never passes through a wall. `LightTests.LightDoesNotPassThroughAWallIntoTheNextRoom` holds it.
- The rim of a wall's top is lit by the room it borders, through the same picture as the floor.
- The light picture is four times the pixels (still a few thousand) and is worked out each frame as before.
- A face costs four quads when lit and one when not.
- `LightField.TopOf` is gone.
