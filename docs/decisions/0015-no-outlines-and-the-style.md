# 0015: Nothing has an outline; the style in a page

- **Status:** accepted; the owner's direction, with our own choices marked
- **Date:** 2026-12-10

## Context

The first art gave every figure a tinted outline and every icon an ink one, in dark ramps, as the guide's §6
describes. The owner then wrote: "Generally we work with no 'black' outlines, but still relevant shading", and
gave reference pictures to take the style from. `docs/art/style.md` says what those show, with numbers.

## Decision

The owner's:

- **No ink outlines.** A thing ends in a darker shade of its own colour, drawn as part of it. `Sprites` has no
  outline tools any more. The art lab holds it: at most a tenth of a thing's edge may be near black.
- **Proportions from the references.** A figure is about 20 pixels high and 12 wide, half of it head.
- **Bright, saturated art**, painted as it looks in full light. Light can only take away (guide §5.9).

Ours, within that:

- **`Palette.Void`** is pure black: the top of a wall away from its rim, the depth of a pit. It is the one pure
  black and is never part of a thing. `Palette.Ink` stays the darkest colour a picture may hold.
- **Clay and ochre.** The cave's floor is a dusty terracotta (`Clay`), pinker than it is orange, because a
  torch's light adds the orange: under a torch it lands where the references' lit floor is. The rock of its
  walls is a deeper brown (`Ochre`), a little over half as bright as the floor at its foot.
- **The player is a delver in a blue hood with a yellow scarf.** Blue is the colour furthest from the clay, so
  the figure is never lost against the floor, and the scarf marks the front. It is our own design: nothing of
  the references' figures is copied. The lab holds a figure to standing out from the floor under a torch.
- **Things cast a small shadow on the ground** (`Picture.ShadowWidth`), which seats them on the floor now that
  no outline does.

## Consequences

- The guide's §6 outline rules (`AddOutline`, `AddTintedOutline`) are not followed. Its other rules are.
- Without an outline, a thing's own edge tones carry its shape, so they are chosen with the floor in mind. The
  lab measures a thing on our own floor, under a torch, not on a flat colour.
- If the owner wants another look for the player, it is a palette in `FigureLook`, and the parts in `FigureArt`.
