# 0106: The spring lies on top of its sand

- **Status:** accepted (milestone 18); amends 0105
- **Date:** 2026-12-20

## Context

The owner, on the spring laid by tiles (20 December, 16:47): "Try to not indent in into the ground! Have the water almost
look like on top of sand". The still-water painter drew a dark wet line at every bank. Under a north bank it also drew
the bank's rim and shade, as if the bank stood above the water. So the spring looked sunk.

## Decision

- **A water may lie on top of its bank** (`WaterLook.Rim`): its edge is a pale rim a pixel wide in place of the dark wet
  line, and no bank's rim nor shade is drawn under a north bank. The skywell's spring water has it (`#a6e2d6`), so its
  edge is pale all round, then its shallows, then its body.
- **The sand's rim over the water is its own body's tone** (`Edge`, `Palette.Sand[2]`), so no dark ring runs round
  the spring.
- Generation is unchanged.

## Consequences

- Still water in the caves and the meadow's sunk pool are as they were. `MeadowArtTests.OtherGroundsAreAsTheyWere`
  holds the spring's own hash afresh.
