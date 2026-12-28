# 0183: Marble halls, and stone that is polished

Status: accepted (the owner, 28 December 2026: "This is so fucking good! Now proceed!"). Adds to 0072 and 0182.

## Context

Marble took the most rounds of all. What it had to be, in his words: "Large pretty white slabs, some sheen, veins, etc.!", "too much shading that we don't need", "dont show actual lines between the tiles", "a great pixel art feel"; then "a tiny bit of 'sheen' look here and there on the floor", and not as stripes of light.

## Decision

**A mass of marble has one great hall at its heart and nothing in it but the stone.** One white and one rose near home in every world; navy, the rare third, far out.

**The hall is light through and through** (`Daylight.InHall`): even, a hair less along its walls, no cloud and no rays.

**What stands on polished stone is seen in it** (`WorldRenderer.Polish.cs`, `Art/Mirror.cs`): each thing's own picture, upside down from its foot, faint and fainter the farther down; a light throws a longer glow; and a glint here and there comes and goes, a few pixels, by the place and the clock. In a wall's front the floor's light lies along its foot. Deeprock's floor is polished too, and there a reflection is soft and wide.

**It belongs to the stone, not to the hall**: marble carried home and laid as a floor, or dug bare anywhere, is polished as well.

## Consequences

- Reflections are drawn between the ground and the walls, before the light, so what is dark is dark in them too.
- Nothing is made new in a frame for it: a picture's mirror is kept with the picture.
