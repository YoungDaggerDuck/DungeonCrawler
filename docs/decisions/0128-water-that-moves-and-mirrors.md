# 0128: Water that moves and mirrors, and sand of dunes

Status: accepted. Date: 23 December 2026. Amends 0089, 0107 and 0108.

## Context

The owner: "For the water in the oasis etc. I LOVE the new look of it though, so keep that! Add physics so it reflects a tad (like it does a little on the bridge) just better", and: "I think it needs to follow tiles a little closer, so e.g., the game always can track and tell... WATER TILE, SAND TILE, etc."

## Decision

- A water whose look has a `LivingLook` is drawn by `OpenWater`, one to each connected body of it near the player: found by its tiles, made a row at a time, let go when it is far. Its surface is the Starwell's deep water (`WaterSurface`, decision 0125).
- Its shore is the terrain painter's own, by the tiles (`RoundWater`, `SunkenWater`). What is water to the eye is water to the feet; a test asks it of every tile (`LivelyPlacesTests`).
- A clear one is painted from its bottom up: sand, weed, shells, the tone of so much water, in bands. Any other (the meadow's pond) keeps the picture the terrain painter gives it, and only moves.
- What stands by it lies in it upside down, from its own picture; so does whoever walks by. It is pulled about by the slopes of the waves and gone where one leans hard. A flame shines in it.
- A few fish, a drop now and then. All of it is the client's: nothing is saved or hashed.
- Only the rows of a sheet that something has touched are worked out, for fourteen seconds after.
- The oasis's sand has the wind's long curves (`TileStyle.Dunes`), and handfuls of shells, stones and driftwood. A palm's shade has the shape of its fronds.

## Consequences

`Ripples` draws only on clear water no `OpenWater` covers. A new water that is to move needs a `Living` and nothing else.
