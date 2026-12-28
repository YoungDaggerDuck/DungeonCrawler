# 0191: What one walks through stands on the foot of its tile

Status: accepted (the owner, 28 December 2026: "we need to make sure foliage always is at the very bottom of its tile - if it is standing tall at least? There is this issue now where character is both further down (feet) yet still behind"). Adds to 0068 and 0134.

## Context

Whoever has their feet lower on the screen is in front: that is all there is to who hides whom, and for a tile it is told from its south side. But the pictures of grass, ferns and flowers ended one to four pixels over that side. So somebody whose feet were lower than a fern's foot, by a pixel or three, was still drawn behind it.

## Decision

The lowest pixel of every picture of what grows, stands, and is walked through is on the bottom row of its tile (`ObjectArt.Foot.cs`): grass, ferns, reeds, flowers, mushrooms, moss in clumps, stubs, and the small crystals and stone flowers of the hollows. It is worked out from the picture, for every kind there is and will be; nothing is written down beside one.

What lies about (roots, pebbles, sherds, a bottle, a shell, pearls) stays where it lies in its tile, and is told by where one sees it end (`Picture.Back`).

## Consequences

- Plants stand one to four pixels lower than they did. No picture is another.
- `PlantFeetTests` holds it for every kind, and that somebody whose feet are lower is wholly in front.
