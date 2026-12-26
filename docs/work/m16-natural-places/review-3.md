# m16-natural-places: review 3 (the last round)

A final, focused look at `git diff 606c809..58e3b22` (fix round 2, generation 63), read at 58e3b22 in
`/home/claude/dc-m16-review`. `git status` is clean.

**Counts: 0 must, 0 should, 0 nit.** Review 2's M1, S1, S2 and N1 to N4 are each closed.

## What was run

The logs are in `/tmp/work/m16-natural-places/`.

- **The full check** (`r3-full.log`): **610 passed, 0 failed** in 235 s. There were no timing failures to rerun. CI is
  green on 58e3b22 (Linux and Windows).
- **Mutations.** Each was put in, built, run and reverted.

  | Mutation | Result | Log |
  | --- | --- | --- |
  | `LightMargin` 3, 2 and 1 | Each fails `LightTests.ATilesLightIsTheSameWhicheverViewShowsIt` ("Expected #070604, but it was #000000"); 4 passes in the full run | `r3-mutM1-{3,2,1}.log` |
  | review 2's share count (24 tiles, any ground) | Fails `APlaceTakesNoMoreThanItsShareOfThePurse` ("8 at tick 846" on the 51-tile meadow) | `r3-mutS1.log` |
  | the full breadth without the grounds filter | Fails `CrittersAndCreaturesHaveAPurseEach` (a grove's wings would shut the meadow's line), so both halves of the fix are held | `r3-mutS1b.log` |
  | spur trimming off | Fails `ARingedPlaceIsWhole…` ("No tile of a skywell's inner band … is a spur") and both golden tests, whose hashes then return exactly to version 62's. So the only change from 62 to 63 is the trim. | `r3-mutN1.log` |

## The four points

1. **M1: closed.**
   - **The test.** It is now held by the bounce, the light that needs the margin. A torch in a nook sees corridor tile
     29 and not 26 to 28, and the test checks that first. Tile 26 is then lit only by three bounce steps, and the west
     view blends it at the east edge of its last tile, 25. The test fails at margins 1, 2 and 3 and passes at 4, as I
     ran it myself.
   - **The day's own test** is kept. It now says truthfully that the day needs no margin, and checks a field that ends
     three tiles short of the sky.
   - **The documents are true.** CLAUDE.md ("Daylight is no stamp"), decision 0072 ("Review 2: what needs the margin"),
     `WorldRenderer.LightMargin`'s comment, structure.md, CHANGELOG and PR 19 all say the same.
2. **S1: closed.**
   - **The count.** `AtPlace` counts the line's kind standing on the line's own grounds within `StructureRules.Across`
     of the place's structure: 53 for a meadow, 45 for a grove. `SpawnRules` refuses a share whose biome names no
     structure.
   - **The 51-tile meadow** keeps 6 motewings, with the band along all of it, over three lucks of ten minutes. Its
     wings range from x 43 to 87. The old count fails the test.
   - **Starve or flood.** It can only count more, never fewer, so it cannot flood.
     - Two places of the same grounds within a breadth share their count, so a grove beside a meadow may hold fewer.
       The PR names this under "unsure".
     - The purses, crowds and calm are unchanged. Standing in seed 1's mossdeep still brings 5, 5 and 2 at three places.
     - The walk-in still finds wings 176 times in 200 and mudhops 184 times in 200.
     - Mossbacks still come with the critters' purse full (test).
3. **N1 and generation 63: closed.**
   - **The re-pin follows CLAUDE.md.** `Plan.GenVersion` is 63 and `PinnedAt` 63, both in m16's range 60 to 79. The
     golden hashes are pasted, and `tests/Golden/world-{1,42}.txt` are copied. The border goldens are unchanged, as the
     trim does not touch them.
   - **`ReachTests`** walked to every glade (200), pond (2,040), skywell (1,293), grove (718) and meadow (748): 2,053,077
     tiles of natural places from their doors, none dug.
   - **Place counts.** A glade and a pond stand in all 200 first areas. Over 12 seeds a world holds 3.4 meadows, 3.8
     groves, 8.9 ponds and 6.8 skywells.
   - **Felt.** Over 30 seeds, no tile is felt wrong.
   - **Shapes.** Over 2,000 lays each, no glade, pond, meadow or grove tile is joined or given up. A skywell gives up
     about 10 tiles a lay (3 %) and joins 1 %, as the PR says. Every band is one piece.
   - **The picture.** The skywell's pool on `artlab-places.png` has no spikes now.
4. **PR 19's body, read as the owner will.**
   - It is true at 58e3b22. Its pictures are short links at that commit, and they resolve (checked).
   - Its "how to try" works, its decisions match the records, and its two review rounds are summarised honestly.
   - Its "unsure" is current: the skywell's joins and spurs, the shared count, the leaf tree at 46 %, the one-seed film.
     Only "Review 2's fixes have not been reviewed" is now out of date, which this review answers.
   - The fourteen owner's questions match `owner.md`.
   - The walk film's first frames no longer show the held item's name (N3).

## Is m16 ready for the owner?

Yes.
- The heart holds: the walk into seed 2's meadow and out is a slope of light, wind and song both ways.
- The meadow reads as open land, the skywell as an oasis, and places are round.
- `owner.md` and PR 19 put every question with its picture or sound.
- No must or should remains after the third and last round.
