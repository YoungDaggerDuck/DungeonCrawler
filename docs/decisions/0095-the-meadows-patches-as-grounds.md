# 0095: The meadow's darker grass and bare earth are grounds, laid as patches; its undergrowth set aside for now

- Status: accepted (milestone 18)
- Date: 19 December 2026
- Amends: 0094 (where darker grass and earth lie, and how their edges are drawn), 0080, 0091 and 0093 (what the meadow strews)

## Context

Decision 0094 painted areas of darker grass and bare earth into the grass's own picture, decided at tiles' corners and cut
straight or at forty-five degrees. The owner, with their licensed picture again (docs/art/licensed/02-grass.jpg): "for the
blend between grass and dirt, make it way closer to just the meadows edges? This does not look good! And similarly for how
light and dark grass meets!! Way closer to reference here please". In the picture the grass laps over the sand and over the
darker grass as one ground over a lower one: its own blades standing out over the edge, a darker line along it, a shade on
the lower ground under it. That is the edge the game already draws where a ground drawn as a tile meets a lower one
(decision 0088, TerrainPainter.Autotile.cs), the meadow's own edge over the cave's ground. They also asked: "Keep rocks and
trunks - remove all other foliage for now!", then "No those two flowers don't come out - rest do"; and the white flower
"way lighter", the sunburst's middle "more brown without red dots". And earlier: "Randomly generated each time - just
different tiles! We just set rules!"

## Decision

- **Two grounds of the meadow** (`Tiles.SkyDarkGrass`, `sky-dark-grass`, rank 7; `Tiles.SkyEarth`, `sky-earth`, rank 6;
  both under the sky). Grass and grass under the sky go up a rank to 8, fallen petals to 9, so the grass laps over the darker
  grass and both over the earth, by the edge every tiled ground has. The darker grass is the owner's dark tile; the earth is
  the game's earth (`Palette.Earth`), its tile made from the grass's own marks (`TileLook.EarthRows`). Ranks decide only which
  ground's edge is drawn over which.
- **Generation lays them as patches** (`RingedRule.Patches`, `RingPool.ManyLeast`, `ManyMost`; `Gen/Forms/Ringed.cs`, 4c):
  each line a run of blobs shaped as the pond is (decision 0089) and made to read whole (`Ringed.Smoothed`), so many of each
  as it draws, each from a generator of its own (`Parts.Patch`), after the pond and before anything is strewn. In the meadow:
  two to five patches of darker grass, one to three of earth (letters `*` and `Z`). Every world and every meadow differs; on
  the mean a meadow has about a hundred tiles of darker grass and twenty-five of earth (`NatureTests`).
- **The grass's picture holds neither any more**: 0094's areas at corners and the world's seed passed to the painter for
  them are gone; the grass is the owner's light tile alone.
- **The meadow's animals keep to all three grounds** (their `Keeps`, the spawn lines' `On`, the meadow's felt line).
- **For now the meadow strews only its trees, logs, stumps, boulders and pebbles, the pond's pads, and its two flowers**
  (the sunburst and the small white starbloom). Bushes, ferns, mushrooms, tall grasses, leaf clumps, reeds, sedge and amber
  caps are not strewn there; their kinds and pictures stay, for when the owner wants them back.
- **The two flowers** (`tools/mockups/look_flowers.py`, exported again): the small white starbloom's shadows nearly white;
  the sunburst's heart a soft brown, with no specks on it.
- Generation is version 106.

## Consequences

- A meadow's edges inside it are drawn as its edge to the cave is, so they look alike, as the owner asked.
- Patches are whole tiles of ground: a player standing on one stands on darker grass or earth (nothing yet differs there).
- The glade, the grove and the skywell are as they were.
