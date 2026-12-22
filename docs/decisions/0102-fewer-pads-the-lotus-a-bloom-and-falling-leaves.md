# 0102: Fewer pads, the lotus a bloom on a little pad, and falling leaves

- **Status:** accepted (milestone 18); amends 0089 and 0100 and extends 0101. The numbers of the leaves are a first try, the
  owner's to judge
- **Date:** 2026-12-20

## Context

The owner, on the film of a meadow (20 December, 00:31): "less things on the water in the pond! And remove stalks etc.
from the lotus. Just the flower and a mini green pad below! Maybe even tiny bit smaller flower, but almost identical!
Next up, can we make some leaf falling particle effects? There is not s lot of wind, so very few! Then maybe a few more
when birds fly away from a tree!"

## Decision

- **Fewer pads** (generation 107). A meadow's pool now gets one group of pads, two or three tiles, where it had up to two
  groups of two to four. A pond in the caves gets one pad tile, where it had two. The lotus is still one design of a
  pad tile, chosen by its place. Of ten worlds' meadows, the lotus shows on three.
- **The lotus is its bloom alone** (`tools/mockups/export_lotus.py`, `bloom`):
  - Kept: the owner's pink, white and gold round the gold heart, and the green between the petals, on the band of pad
    under the bloom. The band is no wider than the bloom and a pixel. Each end is the pad's darkest green, and its lowest
    row is a pixel in at each end.
  - Gone: the buds, the stalks and the side leaves.
  - Size: drawn at 91 % by taking each pixel's nearest, which drops two columns and two rows. It is 20 by 15, the
    petals as they were.
- **Falling leaves are the client's**, as the birds are (`Game.Client/Life/Leaves`), and decide nothing.
  - Where they fall from: the birds' trees near the player. Each lets a leaf go once in 50 s on the mean, from a green
    pixel of its crown (`Roost.Leaves`, found from the picture). With eight trees near, that is about eight a minute in
    all.
  - What birds shake loose: a bird leaving a perch shakes one leaf three times in ten (`Flock.TookOff`), and two to four
    if it went in fright. No more than 12 leaves are about at once.
  - How a leaf falls: 8 to 12 pixels a second, slower as it turns flat. It swings 2.5 to 4.5 pixels either way, and is
    drawn flat one way, edge on, then flat the other. A faint wind carries it 1 to 4 pixels a second, one way a world,
    slowly varying.
  - Where it lies: on the grass just south of its tree's foot, for 3 to 6 s, then it is gone.
  - How it looks: four pixels by two, the crown's tone in shade and lighter toward a pale yellow-green in the sun, so it
    shows against the crown and the grass. Its shadow is two pixels, cast off by its height as a bird's is.

## Consequences

- `BirdTests.AFewLeavesFallFromTheCrownsAndLieAWhile`: a few leaves fall of themselves in a minute, never a shower, never
  more than 12 at once, from high in a crown. `BirdsSitOnTheMeadowsCrownsAndTakeFrightWhenWalkedUpTo` sees birds that
  took fright shake leaves. The meadow's film logs where the falling leaves are (`build/shots/film/meadow/leaves.txt`).
- Leaves might later fall from other trees (spruces do not shed; a blossom tree has its own petals, decision 0076).
