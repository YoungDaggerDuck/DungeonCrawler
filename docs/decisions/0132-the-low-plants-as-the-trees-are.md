# 0132: The low plants, painted as the trees are

Status: accepted. Date: 23 December 2026. Replaces the drawing of 0127; what grows where is as it says there.

## Context

The owner, of the plants of 0127: "these new foliage things can be improved drastically. Angle, shading, etc. looks off and they blend too much with the grass behind them ... I would really like another ULTRATHOUGHT iterative spin on all of them".

They were worked out leaf by leaf in three directions. So each came out as a star seen from straight above, brightest at its lower right, its light tones the grass's own yellow, with no edge at all.

## Decision

All eight kinds are drawn again (`tools/mockups/greenery.py`, five rounds), measured by the owner's tree and palm, which stand well in the same grass:

- A plant stands on one small dark foot and fans up and out from it: tall at the back, arching at its sides, short in front.
- It has a few large leaves, each one plain shape: a patch of light along its upper middle, dark where it comes out, and a line of dark on whatever lies behind it.
- A rim of its own deepest tone goes all round it, as round the owner's tree. It is never near black (the lab's 38), so it is no ink outline.
- Its greens are cooler and deeper than the grass, and none of them is one of the grass's.
- A bush is a tree's crown on the ground: small leaves in rows, lumps told by their light alone.
- Its shade is a leafy patch under it, longest to the lower right and darkest at its foot (`@` in a design's shade).

## Consequences

A new low plant is drawn there, by the same rules, and exported by `export_plants.py`. `plants.py` stays for the older mock-ups that use it.
