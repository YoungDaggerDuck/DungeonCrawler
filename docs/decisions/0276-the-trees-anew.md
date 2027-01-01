# 0276: The trees anew

- **Status:** accepted
- **Date:** 1 January 2027
- **Amends:** 0078, 0090, 0103 and 0135 (how the trees look; where they stand and what they give is as it was)

## Context

The owner: "our original old trees need a rework! They need to match our new no outline more 3d look better! Give me before after suggestions". Four rounds followed.

1. New leaves, small and large. "For others, I think our old leaf art was better … the palms i purposely want those thick rounded leaves. The pines are the best of the bunch".
2. The old leaves in new crowns. "Maybe needs a tad more top down? And better trunks I think?"
3. Seen from high up, on trunks of strands as the great old cherry of the Blushgrove has. "Palms are really good! But the bananas and coconuts are above the leaves when they should be below! The cherry blossom and regular have very nice trunks! But their leaves can get closer to original … just beed better shading and 3d feel! Burch trunk and leaves need improvement".
4. What is here.

## Decision

- **A broadleaf's and a cherry's crown is the old one itself**, leaf for leaf and in its own few tones: two or three of the old crowns and some of their bunches laid over each other, the far ones first. The dark line that went round them is gone, its pixels given to the leaves beside them. New is the light alone: a leaf is as light as the place of the whole crown it lies on is turned to the light; it is deep where one bunch goes under the next, and deepest along the lower right.
- **A birch's crown is airier**: bunches of the old birch's own large leaves, each by itself and round, the middle one nearest. Its bark is white with thin dark marks from one edge or the other, and its foot is another bark, dark and rough, that goes up into the white in points. The golden birch is the same tree.
- **Trunks are strands that twist round one another** and run out into roots toward us (`stems.py`): one skin, looked at from our angle.
- **Everything is seen from high up**: a crown is a round cushion that hides the top of its trunk, which is short.
- **A palm is a star of thick round leaves about its heart**, on a stem of cups. Dates and coconuts hang under every leaf, in their shade.
- **The spruces are those of the first round**, which the owner chose, on roots like the others'.
- The bare cherry is the same tree without its blossom, tile for tile, as the golden birch is the birch.
- Young trees are made of a few of the same bunches.

## Consequences

- `tools/mockups/oldleaf_trees.py`, `stems.py` and `crowns.py` draw them; `export_trees.py` writes `ObjectArt.Trees.g.cs` and `ObjectArt.Blossom.g.cs`. The old tables are kept in `tools/mockups/before/`, since the leaves are read from them. The old painters of crowns and spruces are gone from the game.
- Crowns are some 60 to 65 pixels broad where they were 48, so a place with many trees is fuller, and its shades a little broader (`ObjectArt.CrownShade`).
- The amber, deep, gold and silver trees are the same pictures in other colours.
- Generation is as it was: worlds open.
- `TreeArtTests` holds how large each is, that none has a line round it, that each is light above and deep below, and that the bare tree is the same tree. The art lab's score beside the owner's own pictures went from 0.61 to 0.64.
