# 0103: The owner's trees in the meadow, and palms at the skywell

- **Status:** accepted (milestone 18); amends 0090 and 0076 (the skywell's tree)
- **Date:** 2026-12-20

## Context

The owner landed on three trees of their own (`docs/art/licensed/07-trees.png`): a jungle tree, a regular tree and a
birch, each with its own leaves and the softer outline, and all four palms of `08-palms.png`. Variants grown from them
were not chosen, and the owner may draw more. Then (20 December, 15:30): "for now just use htose approves trees! Please
with those in mind, show me the meadow and the oasis!", and "jungle trees for another biome - dont use that for now".

## Decision

- **The meadow's broadleaf is the regular tree, its birch the birch**, one design each, as `export_tree_pixels.py` gives
  them to the owner; the golden birch is the birch turned gold. The colourings by a slow field (0090) go: a tree's design
  is by a hash of its tile, ready for the owner's variants.
- **The skywell's tree is the palm**: the four palms 1:1, by a hash of the tile. The tile keeps its name (`greatfern`);
  the drawn greatfern is gone. It no longer sways. Five to seven stand round the water, where three to five greatferns
  did (generation 108).
- **Each keeps the owner's patch of darker grass at its foot**, written as its ground (`Picture.Ground`), drawn with the
  ground under all that stands. Its foot is the middle of its trunk's lowest row.
- All are written by `tools/mockups/export_trees.py` into `ObjectArt.Trees.g.cs`, drawn by
  `ObjectArt.Trees.Licensed.cs`, exempt in the lab from `no-ink-outline` as the licensed trees were.
- The jungle tree is kept for another biome, not yet used.

## Consequences

- `TenWorldsTests` paints the oasis nearest the start of six worlds (`build/shots/worlds/seed-NN-oasis.png`,
  `oases.png`) beside the ten meadows.
- The owner's variants, when they come, are more designs in the same tables.
