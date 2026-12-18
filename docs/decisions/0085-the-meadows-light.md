# 0085: The meadow's light, after the owner's study

Status: accepted
Date: 2026-12-18

## Context

With their two pictures of a meadow the owner sent a third, another game's screenshot (kept as
`docs/art/references/cohesive/04-dark-forest.webp`, for study only): "for lighting and foliage design really learn from
and lean into this look! I want you to include that in the strategy." What it shows (the plan's §1.3): shafts of light
through the canopy; warm pools where they land; shade that is a deep green, not a blue or a grey; warm orange lights
with halos against the cool dark; motes in the air; leaf tops catching light; ground cover of leafy clumps.

The rules stand: no shader of our own; what is soft lies on the ground or is added in the light's own passes; what
stands has hard edges; a frame makes nothing new.

## Decision

Principles are taken, nothing is copied. Each is a line that can be turned back (`Look`).

- **Shade is a deep green** (`Daylight.Shade` (84, 104, 75), the sun times 0.33, 0.42 and 0.33; it was a sky blue).
  The rim of every opening and its fringe dim towards green. `Look.GreenShade`.
- **The day lies in pools that pass**: the cloud's shadow takes up to 22 % of the day (it was 14) in pools six tiles
  across (they were nine).
- **A tree's shade is dappled** (`Picture.Dappled`, `ArtLibrary.Shade`): in place of its oval shadow, a shade of the
  same size to the lower right of its foot, a deep green at two strengths, lumpy at its edge, one cell in six of 3 by
  2 pixels a fleck of sun. It has three stirrings and is drawn by the crown's sway, so the shade stirs as the crown
  does. Pass 2, on the ground; one quad a tree, as before.
- **Shafts**: the rays at an opening's north rim are longer and broader (48 to 80 pixels long, 14 to 20 wide) and
  stand on one rim tile in two (it was one in three).
- **Each lands in a warm pool** (`ArtLibrary.Pool`): a soft oval two to three tiles across in a warm sun colour, a tile
  into the opening, added in pass 7 with the ray and breathing with it. Two quads a ray.
- **Motes** drift in the rays: an art pixel each of a warm white, added; two a ray and twenty a screen at the most,
  each rising and drifting east through a loop of five to eight seconds and hidden for its last third, placed by the
  clock and a hash of its ray's place alone. `Look.Motes`.
- **Amber caps** (`amber-caps`, flat, on the fringe of a meadow or a glade): mushrooms whose caps glow, a light of
  reach 3 in a warm orange with a halo of its own colour. Two to four a meadow, eight apart; one a glade. Picked by
  hand for mushrooms, they leave `amber-spawn` and fruit again (decision 0086). `Look.AmberCaps` turns their picture
  and halo to plain mushrooms'; the tile and its light in the simulation stay, so nothing generated moves with it.
- **Leaf tops catch light**: the crown painter's rule (decision 0078), unchanged.

## Consequences

- Generation version 84 (the amber caps' lines).
- The grove, the skywell and the glade change with the day's shade and pools; the dark pond does not.
- Amber caps light the fringe for the simulation too (`Census.Lit`), which only keeps the cave's creatures, that come
  in the dark and on no grass, a little further from a meadow's edge.
- A meadow's bare lit grass is uneven by 1.36 to 1.47 (90th centile of brightness over the 10th), where the owner's
  screens, with their trees, shade and flowers, show 1.91 to 2.50. The plan asked for that span on bare ground; it is
  not met and is not chased, since the lead asked for cleaner grass (round 21). The lab's `broad-light` holds a whole
  screen of ours within the owner's two.
- The lab's lit screen has the shade, the rays and their pools; `light.png` sets three screens of ours beside the
  study. The plan's `shade-hue` measure and the study's five parts are not built: the study is measured in the plan
  and shown on the sheet, and never matched (`ArtLabTests.NoMatchAgainstAStudyReference`).
- Tests: `MeadowLightTests` (pools, green shade, dappled shade, motes and nothing made, amber caps to the eye and to
  the census), `WorldRendererTests.FramesWithAThinnedCrownMakeNothingNew`, `DaylightTests`.
