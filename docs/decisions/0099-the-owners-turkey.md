# 0099: The owner's turkey

- Status: accepted (milestone 18)
- Date: 20 December 2026

## Context

The owner (19 December 2026, 23:55), with a sheet of a turkey's frames licensed to them: "Now we need a little wildlife!!
please add this licensed turkey to roam around!" The sheet (`docs/art/licensed/03-turkey.png`) is 32 by 32 pixels a frame:
standing, facing the camera, away, west and east, six frames each, then walking the same four ways, four frames each.

## Decision

- **Its pictures are the sheet's, pixel for pixel**, written as code by `python3 -I tools/mockups/export_turkey.py` into
  `CreatureArt.Turkey.g.cs` (never edited by hand): every frame cut to one box, the union of all (24 by 19), so the feet stand
  on its lowest row in each; its 37 colours a palette. The game's side view faces east and is mirrored for west, so the
  sheet's east rows are used. Drawn by `CreatureArt.Turkey.cs`: ten frames a facing, 0 to 5 standing, 6 to 9 walking.
- **It struts, displays and hurries off**: walking, its four steps in turn (a step 0.16 s); standing, still, but every 6.5 s
  or so (out of step by its id) its display, the six standing frames over 1.2 s. A critter of the meadow (`Creatures.Turkey`),
  slow (24), shy within 2.2 tiles, off at 70 for a second; nothing new is saved or hashed.
- **It comes to broad meadows** (`Spawns`): a line after the little creature of leaves, one or two at once, at most two to a
  place, where the grass under the sky is broad (500 tiles), as the fox and the fawn are.
- The art lab's rule against an ink outline does not ask it (`Subject.Licensed`), as it does not ask the licensed trees: its
  dark edge is the sheet's.

## Consequences

- `CritterArtTests` counts its ten frames; `CritterSpawnTests` counts eight lines of the meadow and the turkey among the
  animals of broad meadows. `PlaceFilmTests`' walk back to an animal stops off it by more than any animal's shyness.
