# 0272: Isles out at sea, each a land of its own

- **Status:** accepted; how each looks is the owner's yes (341 to 344, 365, 366)
- **Date:** 2 January 2027
- **Adds to:** 0160 to 0163 and 0271

## Context

The owner, 31 December 2026: "Maybe have some more unique "lands" on islands. One being like its own unique ruin land biome, one being more tropical, one being more lava island etc. And some are more chill as main land." On 26 December: "I dont want a sailing game and 2) want it to be more
open world than limited".

## Decision

- **An isle is a line** (`Content/IsleShape.cs`, `IslandShape.Isles`): the land it is, how broad, how many in a world, its beach. A world has **five**: the isle of ruins (460 tiles across), the isle of fire (400), the palm isle (380) and two quiet isles (230 each).
- **Each lies as near to the great island as leaves it its sea**: some 150 tiles of water at the least, so that from one shore the other is not seen, and the way over is a minute in a boat and no voyage. Ten ways out are drawn for each, and the nearest with room is taken.
- Its shore, beach, shallows and every kind of sea after them are told as the great island's are, over the same coarse field. An isle may have a beach and shallows of its own: corals off the palm isle, black sand round the isle of fire (0280).
- **The isle of ruins is a city** (`Gen/City.cs`): streets in rows and files, no two as far apart as the next, and lots between them, each told by its place: a great house with a floor of small stones, lesser houses, a garden, a court with columns, a square with a basin, a great face in
  the grass. How much still stands goes by a field, most in the middle, less toward the shore. It is worked out tile by tile; nothing of it is kept.
- **What an isle has a number of** (a lighthouse, a giant's sword, five waterfalls) is chosen from the seed for the whole isle (`StructureSite.OnIsle`, `Gen/IsleMarks.cs`), a try a tick once somebody is near.
- The quiet isles mean nobody harm by day.

## Consequences

- There is no boat yet. Until there is, one comes there by `/go isle-of-ruins` and the like. A boat's look goes to the owner first.
- `OpenSea` keeps its chunks as before; an isle costs nothing until one is near it.
- More isles are lines: the people of the sea (the owner: "Some islands can be home to - naga-like people") are drawn to be judged, and would be the sixth.
