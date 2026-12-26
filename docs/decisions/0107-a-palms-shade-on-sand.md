# 0107: A palm's shade on sand

- **Status:** accepted (milestone 18); amends 0103 and 0085 for the palm
- **Date:** 2026-12-20

## Context

The owner (20 December, 16:59): "there is something weird going on where the trees meet the sand? Please fix". A palm
left the meadow's dappled shade (decision 0085) on the sand. That shade is a deep green made for grass, holed with
flecks of sun and laid to the lower right. On sand it read as a patch of moss with holes in it beside the trunk.

## Decision

- **A palm's shadow is a soft oval of warm shade under its foot** (`ObjectArt.SandShade`, `#6b4a2a`), 24 by 7 pixels,
  as any plain shadow is drawn (`ArtLibrary.Shadow`). It is not dappled.
- The meadow's trees keep their dappled green shade on grass.

## Consequences

- None for generation or saves.
