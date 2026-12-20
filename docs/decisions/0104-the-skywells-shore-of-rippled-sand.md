# 0104: The skywell's shore of rippled sand

- **Status:** accepted (milestone 18); amends 0103 (the palms' patch) and 0076 (the skywell); its round spring and bands
  amended by 0105
- **Date:** 2026-12-20

## Context

The owner, on the oasis (20 December, 15:59): "For the oasis we need more sandy tiles as well". Six mock-ups followed
(`tools/mockups/look_sand.py`). The owner chose (16:04): "Work with the ripples but merge better with grass tiles etc. like
we did for different grasses and dirt etc. And also the pond. Try to show how it would look in my game!"

## Decision

- **The skywell's shore is sand**: the ground `sky-silt` (its name kept, its title now Sand) is a drawn tile, as the
  owner's grass is (`TileStyle.Drawn`). Its rows come from the grass tile's own marks (`TileLook.SandRows`): a warm body,
  grains of light, specks of shade. Every four rows there is a ripple that wavers across the tile, a lit crest over a
  shaded trough. Its ramp is `Palette.Sand`. It is no longer of silt's material.
- **It merges as the meadow's earth does**: it ranks under grass (6 to grass's 8), so the grass laps over its edge with
  the same blades. At the spring the bank is wet sand, a step darker (its look's `Shadow`), never a cut of earth.
- **The spring's shore is round** (`WaterLook.Round`, decision 0081): it no longer follows the tiles' steps. Feet still go
  by tiles.
- **The shore is three tiles wide** (generation 109). The place's lobes are 10 to 11 tiles, where they were 8 to 9. Its
  bands are grass 2, sky grass 1, sand 3, then the spring.
- **The palms stand on the sand**, five to seven, without their patch of grass. Fanleaves and reeds grow only at the
  water.

## Consequences

- `TenWorldsTests.SixWorldsHaveOases` paints six oases.
- `MeadowArtTests.OtherGroundsAreAsTheyWere` and `NatureTests`' skywell shapes are pinned again. The golden text
  writes a palm on sand as `W`.
