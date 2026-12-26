# 0100: The owner's water lotus

- Status: accepted (milestone 18)
- Date: 20 December 2026
- Amends: 0089 (the lily pads' sixth design, the pink water lily)

## Context

The owner (19 December 2026, 23:55), with a picture of a water lotus: "have the water lotus look like this 1:1". The
picture bears a repeating mark across its ground like a stock picture's; asked, the owner: "Lotus licensed as well". It is
`docs/art/licensed/04-lotus.png`, fifteen screen pixels to a pixel: a pink lotus open over its pads, two buds on stems.

## Decision

- **The lotus is the picture, pixel for pixel**, written as code by `python3 -I tools/mockups/export_lotus.py` into
  `ObjectArt.Lotus.g.cs` (never edited by hand): each pixel the commonest colour of its middle, the white ground round it
  nothing, and a colour found in fewer than three pixels (the mark's tint) taken for its nearest found in more. 31 by 27.
- **It is the lily pads' sixth design** (`ObjectArt.LotusDesign`), where the pink water lily was, so generation is untouched:
  the same tiles hold it. Too big to lie inside its tile, it **stands** though the pads lie flat (`ObjectArt.Stands`): its
  tile is in the list of what stands (`ChunkBaker`) and nothing of it is painted with the ground (`ObjectArt.FlatPicture`).
  It stands in the middle of its tile, its lowest pads three pixels past its foot, and casts no shadow.

## Consequences

- `MeadowArtTests.TheLotusIsTheOwnersAndStands`; the flat pictures' test reads `FlatPicture`.
