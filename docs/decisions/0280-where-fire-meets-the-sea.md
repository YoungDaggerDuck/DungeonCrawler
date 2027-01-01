# 0280: Where fire meets the sea, and how grass runs out into sand

- **Status:** accepted; black or red sand, and the name of the shore, are the owner's to judge (picture 363)
- **Date:** 1 January 2027
- **Adds to:** 0160 to 0168, 0271 and 0278

## Context

The owner, 1 January 2027, after the films of the far lands: "Can you confirm if fire biome goes out into water any places/can happen? If so maybe we have a blend biome there too?", and "Blend marsh grass and sand better". The isle of fire ends in the sea all the way round, and had the
island's warm yellow sand there. And where the grass of the marsh, or any grass, met that sand, it ended in a line of leaves that hung over it, as it hangs over bare earth, along a beach's back as straight as a beach is broad.

## Decision

- An isle may have a beach and shallows of its own (`IsleShape.Strand`, `Shallows`), as a far land may. The isle of fire's are the **Cinderstrand**: black sand with glass in it; tongues of lava that go on over it and thin out toward the water (`GroundPatch.Goes`, `Thins`: a land's own patch goes on by the same
  field, so a tongue is one thing on both sides of the line); the coast's own boulders and crags in the isle's black, pumice by handfuls, a burnt tree now and then; and in the sea a third bed and row of tones (`SeaCoast`, `SeaLook.Coasts`): black sand under petrol blue.
- **Where lava comes to the water it steams** (`Scene.Seafire.cs`): found from the tiles, by the clock, decided by nothing.
- **The back of every beach goes in and out by lobes** of some seven tiles (`BiomeMap.Lobed`, asked with `BackOf`), and so does how far the coast's sand goes into a land that is open to the sky. No beach ends in a line.
- **Grass thins out over sand**: between grass and a coast's sand there are no leaves that hang over, but tongues and islets of it, one ground through the other by a field both share (`TerrainPainter.GrassOnSand`).

## Consequences

- The simulation counts the new shore as coast (`Tiles.IsCoast`, `IsFireShore`): gulls, crabs, fish and the day's light go by that. What is found in the sand there is the island's.
- Black or red is one row of tones in `TerrainLooks.CinderSand`.
- A pool a structure or a grotto laid is never taken for what is left of a land's own pond (`Puddles.MayBe`): on the palm isle a grotto's water was filled with grass.
