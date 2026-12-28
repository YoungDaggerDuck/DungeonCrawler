# 0174: The plain grounds of the caves, drawn again

Status: accepted (the owner chose each, 27 December 2026). Amends 0013 for these five.

## Context

The owner, of the ground tiles in the border's mock-ups: "A lot of the new ground tiles are also more interesting that old, so we can update old ones as well where needed. Although I believe grass/meadows, sand, and water are confirmed as is". Three rounds followed (`tools/mockups/grounds.py`). His words on the way: "RIMSTONE fx is not 'tile' enough. The others (stone, earth, ash) almost have too much variance and not coherent and 'smooth'/fluid enough like our beaches and meadows"; then "Not everything has to look like sand and grass!"; and at the end: "Love the new ash B, Earth New, and Loam new and rimstone B. Stone B works too - maybe add a TINY bit more detail! Maybe soften the moss on Loam New a tiny bit".

## Decision

Each of the five says one thing, the same all over, in steps of tone half as large as a wall's (`Terrain/PlainLook.cs`):

| | |
|---|---|
| earth | clods that have run together, a thin darker line where they part |
| loam | the same, broader and fainter, with bits of leaf and twig in it; soft moss in patches |
| stone | broad slabs worn smooth, now and then a hairline crack, a chipped corner or some grit |
| ash | fine dust the wind has laid in long curves, strong in one place and gone in the next |
| rimstone | smooth stone full of small round cups; here and there water in them |

- **A ground is a sheet that fits itself on every side**, thirty-two tiles across, made once and laid over the world. A pixel depends on its own place and nothing else, so no grid is seen and no seam.
- **In it lie patches, by the tile**: the same a shade darker or paler, and what else belongs in that ground (clay, moss, water). "Mixing patches of tiles occasionally and only in a capacity that makes sense" (the owner).
- **The edge of a patch, and of one ground on another, is a curve that keeps close to its tiles**: "some randomness and curves but needs closer to tiles" (the owner). A stone at an edge lies whole.
- Grass, sand and water stay as they are.

## Consequences

- `TerrainPainter.Plain.cs` lays them, `TerrainLooks.Plain.cs` holds their tones. A new plain ground is a `PlainHand` if it says something new, or a look with tones of its own if it does not: silver grass (0175) and black sand (0176) are looks.
- No tone of a wall is a tone of the ground of its own rock, as before.
