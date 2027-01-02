# 0276: The trees anew

- **Status:** accepted
- **Date:** 1 January 2027
- **Amends:** 0078, 0090, 0103 and 0135 (how the trees look; where they stand and what they give is as it was)

## Context

The owner: "our original old trees need a rework! They need to match our new no outline more 3d look better! Give me before after suggestions". Six rounds followed.

1. New leaves, small and large. "For others, I think our old leaf art was better … the palms i purposely want those thick rounded leaves. The pines are the best of the bunch".
2. The old leaves in new crowns. "Maybe needs a tad more top down? And better trunks I think?"
3. Seen from high up, on trunks of strands as the great old cherry of the Blushgrove has. "Palms are really good! But the bananas and coconuts are above the leaves when they should be below! The cherry blossom and regular have very nice trunks! But their leaves can get closer to original … just beed better shading and 3d feel! Burch trunk and leaves need improvement".
4. The old crowns with the day on the whole of them. "We are somewhat there on the trees but not quite! They look like some shapes plasted on top of each other but not as coherent lush leafy crowns! … The trunks are good now".
5. Domes, with leaves grown out of one heart; he picked three crops of one build, two domes and two small ones before them: "These are all VERY good!" Then: "ours are very dense and dont look FLUFFY and bushy", "Learn a little from that [the willow of Reedmere] … Because now they seem a
   bit too NOISY and FRIZZY", and "Maybe darken the colors of the leaves a bit? Looks a little too playdough".
6. What is here. 1 January, 20:22: "Very good!"

## Decision

- **A crown is built in space** (`tools/mockups/leafcrowns.py`, on `far/space.py`), as all else that grew is, and looked at with the game's own camera: a few rounds, one higher than the next, the small ones in front; and on each of them leaves, one over the next like shingles, all running
  the same way, from its top outward and down.
- **A leaf takes its light from the round it lies on**, so that the whole is a few calm things and no heap of small ones. It is told from the next by a line of shade under its tip, and not everywhere. At the lower edge of a round the leaves are longer and hang out: that, and no noise, is
  what makes it bushy.
- **Muted tones, no shine, no line round it**: the edge is a step deeper than what it goes round, and deepest along the lower right.
- **Three crowns to a kind**: regular tree, birch and golden birch, cherry, the three of autumn, fruit trees, the mossy one, the snowy one; four young trees.
- **Trunks are strands that twist round one another** and run out into roots toward us (`stems.py`): one skin, looked at from our angle. They are good: nobody changes them.
- **A palm is a star of thick round leaves about its heart**, on a stem of cups; dates and coconuts hang under the leaves, in their shade.
- **The spruces are those of the first round**, on roots like the others'.
- The bare cherry is the same tree without its blossom, tile for tile, as the golden birch is the birch.

## Consequences

- `export_trees.py` writes `ObjectArt.Trees.g.cs` and `ObjectArt.Blossom.g.cs`; at most 36 letters of leaves to a tree. The old painters of crowns and spruces are gone from the game; the old tables are kept in `tools/mockups/before/`.
- Crowns are some 60 to 65 pixels broad where they were 48, so a place with many trees is fuller, and its shades a little broader (`ObjectArt.CrownShade`).
- Generation is as it was: worlds open.
- `TreeArtTests` holds how large each is, that none has a line round it, that each is light above and deep below, and that the bare tree is the same tree.
- **The lesson is the style's** (`docs/art/style.md`): a crown, a shrub, a tuft are calm large surfaces of light with few tones, each leaf whole and clear; fluffy is not frizzy; and nothing is shiny.
