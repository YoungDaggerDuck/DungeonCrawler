# 0135: The cherry

Status: accepted. Date: 23 December 2026. Amends 0076 (the blossom tree, how it looks and that it sways).

## Context

The grove's trees were smooth pink lumps on a stick, the oldest art in it. Ten blossom trees were drawn for the owner to choose from (`tools/mockups/blossoms.py`, `docs/shots/m20/blossom-trees-ten.png`). The owner: "Actually stick with 1, but soften the edge just a little bit!" (their own tree in bloom); then "Maybe we make the trunk just a little different from existing tree? And VERY minor changes to leaf structure?"; then "I approve A, but fix some of those random very dark pixel jitters ... I also want a C tree type, but where the crown differs a little more from A to fit the trunk in C".

## Decision

- **The crown is the owner's own**, read from the tree the meadow has, its greens turned to blossom, its clumps nudged a pixel or two, single flowers on it. Its dark rim is taken off before anything is moved (`unrimmed`), or it lies inside the crown as stray dark pixels; its edge is then a step deeper than the leaves at the most.
- **The trunk is a cherry's**: redder, banded across, with a foot of its own.
- **There are two**: A stands upright and forks; C leans, with a low bough on one side, and its crown leans over with it, higher on the right, with a clump hanging low over the bough. Where moving its clumps apart left a bare spot, leaves were laid (`mend`). Each is in flower two ways. The tile says which stands there, and a bare tree is the same tree without its blossom.
- It stands still, as the owner's trees do; its petals fall as before, from a wider crown, and lie round its foot.
- Its shade is a flat round of leaves (`CrownShade`), a cast like a palm's.

## Consequences

The old painter of the blossom tree is gone. `export_blossom.py` writes `ObjectArt.Blossom.g.cs`. The art lab holds it to the rules and shows it, but does not score it against other trees: its soft edge is the owner's word. Generation is as it was, so worlds open. The grove it stands in is to be made cosier; that is not decided here.
