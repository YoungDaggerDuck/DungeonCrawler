# m16-natural-places: answers to review 2

Each finding of `review-2.md` and what was done. Generation is version 63, the goldens pinned again. Full check: 610
passed, 0 failed.

## Must fix

- **M1. The light-margin test could not fail (reopened).**
  - **What needs the margin.** Not the day. Since review 1, the day round an opening is laid from the sky after the
    bounce, and the sky is read `Daylight.Deep` past the field whatever the field is. What needs the margin is the
    bounce: `Finish` carries the light on any open floor three steps at a half, whatever lit it. A torch's light that
    reaches a shown tile only round a corner comes from a tile three steps on, and that tile must be in the field. One
    tile for the blend and three for the bounce: 4.
  - **The test that holds it** is `LightTests.ATilesLightIsTheSameWhicheverViewShowsIt`.
    - A corridor runs east along row 6 to tile 30, and a torch stands in a nook south of its end.
    - The torch's stamp sees tile 29 and not 28, 27 nor 26; the test checks that first.
    - So tile 26, which the west view blends at the east edge of its last tile (25), is lit only by the bounce from 29.
    - The test compares what is shown, and what a thing standing there is lit by, in both views.
  - **Tried myself.** With `LightMargin` 3, 2 and 1 it fails each time ("The light shown at the east edge of tile
    (25, 4) is the same in both views. Expected #070604, but it was #000000"). At 4 it passes.
  - **The day's test** (`DaylightTests.ATilesDaylightIsTheSameWhicheverViewShowsIt`) is kept, with its comment saying it
    needs no margin. It now also checks that a field ending three tiles short of the sky has the day round it.
  - The margin stays 4. These now say so: CLAUDE.md, decision 0072 (a new "Review 2: what needs the margin"),
    `WorldRenderer.LightMargin`'s comment, structure.md, CHANGELOG and PR 19.

## Should fix

- **S1. A full-size meadow took the whole purse.**
  - **Counted over the place.** Each line with a `PlaceMost` now has its own `PlaceReach`: the most tiles the structure
    its biome is named for may be laid across (`StructureRules.Across`: 53 for a meadow, 45 for a grove), worked out
    once by `SpawnRules`. `SpawnRules` refuses such a line whose biome names no structure.
  - **What is counted.** `AtPlace` counts the line's kind standing on the line's own grounds within that reach. So every
    wing on a meadow counts, wherever the try falls.
  - **Why the grounds.** A grove's wings on its petalfall nearby do not count for the meadow. Without the grounds,
    `CrittersAndCreaturesHaveAPurseEach` failed: eight wings in the grove shut the meadow's line.
  - `Spawning.PlaceReach` (24) is gone.
  - **The test** is `CritterSpawnTests.APlaceTakesNoMoreThanItsShareOfThePurse`.
    - A meadow 51 tiles across (`Across` less its ring) and 32 down.
    - The player stands 36 tiles north of its middle, so the band lies along all of it.
    - Ten minutes in each of three lucks: 6 wings at most, seen from x 43 to 87.
    - With the old 24-tile count it fails: 8 at tick 846. I put the old count back to check, then removed it.
  - The walk-in stands: 176 of 200 walks see wings (3.3 at once), 184 see mudhops.
  - Decision 0074 has a "Review 2"; CLAUDE.md, `Spawns.cs`, `SpawnRule.PlaceMost` and `owner.md` say "over the whole
    of it".
- **S2. PR 19's body.** Rewritten to be final. It has what was built, how to try it, and pictures as short links at the
  final commit. It also has the decisions, the two review rounds in brief, what is unsure and the owner's questions. It
  is still a draft.

## Nits

- **N1. Spurs.** Fixed (generation version 63).
  - After the corner joins, a spur gives itself up to the band outside it. A spur is a tile of an inner band with no
    more than one of its four sides on that band or deeper. This runs from the deepest band out, until none is left.
  - A tile given up so has three sides outside its band, so no corner-only meeting is made and the band stays one piece.
  - Over 2,000 lays it takes about ten tiles of a skywell, and none of the other places'.
  - `PlaceTests` allows such a tile, counts it, and checks that no inner tile is a spur. The skywell's pool on
    `artlab-places.png` has no spikes now.
  - I found no one-tile sky spikes in the glade by this rule (0 over 2,000 lays). What shows at its lobe tips may be
    wider than a tile.
- **N2. CHANGELOG.** The line under version 61 now says "62 after review 1, 63 after review 2" and "in every first area
  of 200 seeds".
- **N3. The walk film's first frames.** Frames are saved only once the name of what is held has faded. The walk's timing
  is as it was, so its wind and light measures stand: the wind is first heard at 4.5 s with the sky off the screen.
  Standing longer instead moved the wind's first start into the stand, and the wind test failed.
- **N4. `tree-leaf-3` at 46 % against the 60 % bound.** Noted: a redraw of the leaf trees will be read against it.
