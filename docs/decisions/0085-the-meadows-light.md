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

## A second round (the lead and review 4, S2)

The first round left the open middle flat: bare lit grass was uneven by 1.36 to 1.47 where the owner's lit ground is
1.91 to 2.50, and the shafts read as grey columns.

- **Standing shade** (`Daylight.Dapple`, 0.32, in patches some three tiles across that do not move): light falls
  through a canopy far overhead, so the open ground lies in pools of sun between soft shade. With the cloud
  (`Drift`, 0.24) bare grass is now 1.84 to 1.90, and a whole screen of ours 2.08 by the lab's new `pool-contrast`,
  between the owner's two screens (2.04 and 2.50). `Daylight.Least` is the least of the day an open tile has.
- **A wider and deeper margin**: the day is four tiles deep (`Daylight.Deep`; it was three), and the shade under the
  rim is (66, 86, 58), about a quarter of the sun.
- **Warm shafts**: a ray is a warm gold (`WorldRenderer.RayColour`), its pool brighter (peak 70 of 255, from 44), and
  the dappled shade a step deeper (150 and 95 of 255).
- **The lab sees it**: `pool-contrast` and `shade-hue` are taken from a screen and an edge of ours, the owner's
  screens and edges, and four parts cut from the study (its lit ground, its edge, a halo, its shafts), which are
  shown and never a target. Ours: a screen 2.08 and 29°, in the owner's spans (1.86 to 2.68; 22° to 40°); our edge
  2.42 and 16° against the owner's edges' 2.70 and 2.88, 31° and 41°: their shade at the edge turns bluer than ours.
- `Look.DappledShade` turns the dappled shade back to the plain oval (N3); with `Look.AmberCaps` off no light of
  theirs is laid in the client (N2).

## A third round (art round 24)

The lead, by eye: the shafts still read grey-khaki, and a whole screen was a fifth darker than the owner's (the lab's
`lit-brightness` 82 against their 87 to 103; the median green 0.41 bright against their 0.52).

- **Gold shafts**: a ray is (255, 180, 70) at a peak of 52 of 255, its pool (255, 198, 96). Added over the deep green
  under the rim, a pale gold summed to khaki; with little blue the sum stays warm.
- **Light and shade like the owner's**: the cloud's shadow lies over three fifths of the ground (`Daylight.CloudFrom`),
  not all of it, and the standing shade over two fifths (`DappleFrom`), deeper (`Dapple` 0.38). So most of the open
  ground is in full sun and the shade is darker where it lies: a screen reads 90 by `lit-brightness`, 5.4 % `bright`
  (theirs 4.9 to 5.7) and 2.16 by `pool-contrast`; bare lit grass is 1.84 to 1.93.

## A fourth round (art round 25)

The lead, by eye, against the owner's first picture: bands of shade lay over open grass where no tree stood, and read
as shadows cast by nothing; the owner's open grass is bright, and their pools of light are the gaps between trees.

- **The pools are the trees'**: the cloud's shadow takes a tenth of the day at most (`Drift` 0.1) and the standing
  shade a fifth (`Dapple` 0.2) in patches a tile or two across (`DappleTiles` 1.6) over less of the ground
  (`DappleFrom` 0.62); a tree's dappled shade is a little deeper (`ArtLibrary.ShadeDeep`, `ShadeLight`). Bare lit grass
  is 1.54 by the plan's measure; the owner's 1.91 to 2.50 is now asked of a whole lit screen of ours, trees and all
  (`ArtLabTests.TheArtKeepsItsRulesAndItsPinnedScores`: the lab's `pool-contrast`, 1.93), which is what their numbers
  were measured on. `MeadowLightTests.AMeadowsLightLiesInPools` holds bare grass under the owner's most and more uneven
  than with no shade at all.
- `Daylight.Least` is 0.72 (it was 0.47). `DaylightTests` had read a tile three deep as full day, which the looser
  least had hidden since the day became four tiles deep; it now asks two thirds of the way to the sun's.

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
