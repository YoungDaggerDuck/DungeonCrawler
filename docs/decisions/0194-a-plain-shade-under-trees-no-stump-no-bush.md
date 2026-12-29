# 0194: A plain shade under trees; no stump; no bush for now

Status: accepted (the owner, 29 December 2026). Replaces the dappled shade of 0085 and the patches of 0103; changes what 0086 says of felled trees; sets the bushes of 0127 aside.

## Context

After a film of walks among plants he wrote: "Some weird shadows with sharp pixels etc. under trees? They should go", with a picture: the jagged patch of dark leaves each tree brought with it, and south-east of it the flecked shade with its checked edge, lying on grass and path alike. And: "Remove trunk after felling tree"; "Berry bushes and that similar bush are outdated visually. Remove for now."

## Decision

**A tree has one plain round of shade** (`ObjectArt.Shade.cs`, `TerrainPainter.Trees.cs`): less light on the ground round its foot, in three flat steps, the outer two a pixel or two broad, a little to the right and up the screen as all shade of the day falls. It is worked into the ground's own picture, so it is that ground with less of its colour, grass or path; where crowns stand close their rounds are one, and no darker where two meet. It never moves. The patches the trees were drawn with, the flecks, the checked edges and the shade of a cherry with its spots of day are gone; a cherry keeps the petals that lie about its foot. A palm keeps the shade of its fronds on sand, and the trees of the Blushgrove what was painted with their place (0139). A bird's shadow is fainter.

**A felled tree leaves nothing**, and gives a stick more wood in its stead. Stumps that stand in a place of themselves stay.

**No bush is laid anywhere**: not in meadows, glades, ponds, valleys, by the lagoon, in the silver meadow, nor at the tavern; where a map had one, on the forest path and the hidden beach, a fern stands. The tiles stay, for when one is drawn again. The flowering bushes of the Blushgrove were drawn for it and approved with it, and stay.

## Consequences

- `ArtLibrary.Shade`, `Picture.Dappled`, `Look.DappledShade` and the stirrings of the shade are gone, and with them a quad for each tree in each frame.
- The search that proves every place can be walked never counts on felling a tree (`Reach.StandsForTheSearch`).
- What generation makes changes, within version 260, which nobody has played.
