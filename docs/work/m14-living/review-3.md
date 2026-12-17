# m14-living: review 3 (the last round)

Reviewer: the same fresh agent as review 2 (Opus), not the builder. The branch is `m14-living` at `8520654`; this round
is `0ef706a..8520654`:
- `a8ef84d`: review 2's must and nits;
- `b1b165c`: the merge of `m13-structures` at its final `48fde40`, generation 41;
- `8520654`: the answers and the progress log.

m13 itself was not reviewed again. Only how the merge was resolved was checked. Nothing in the worktree was changed:
mutations were made, run and reverted, and `git status` is clean. Logs are `/tmp/work/m14-living/r3-full.log` and
`r2-mut-r3-*.log`.

## Counts

- **Must fix:** 0
- **Should fix:** 0
- **Nits:** 1 (a caption clipped in the arrival film)

**Review 2's findings are all closed:**
- **M1:** decision 0063 now says a dying creature is let go.
- **R2-N1:** 0044 is marked as changed by 0060.
- **R2-N2:** `owner.md` §1's prose now matches its table.
- **R2-N3:** the song is counted by two cost tests, and `SongBook.Named` is a plain loop.
- **N5 (m13's):** closed by the merge. `PlotTests.NoPlotDoesMuchWork` counts work.

**m14 is ready for the owner.**

## What was run

**The full suite** (`tools/check.sh`): 532 passed, 0 failed, in 255 s, with the load average at 6 to 12 from other
agents. Nothing failed, so nothing timing-sensitive needed a rerun.

**Mutations:**

| What | Mutation | Result |
| --- | --- | --- |
| R2-N3 | `SongBook.Named` back to `Array.FindIndex` with a capturing lambda | caught: `InterfaceCostTests.ChangingTheSongMakesNothingNew` |
| R2-N3 | `Playing.FollowSong` allocates each frame (`ToUpperInvariant().ToLowerInvariant()`) | caught: `AFrameNamingAPlaceMakesNothingNew`, 15,360 bytes over 240 frames |
| The merge's `LifeTests` | `Life.In` also puts a guardian one tile east of each place for one | caught: `WhatAStructureHoldsIsPutThereOnce` at the rewritten check ("stands on a structure's place for one"), and `GenerationPutsOnlyWhatAPlaceIsBuiltToHold` |

**The merge's sides, file by file** (merge base `daf206c`):
- Every file only m13 changed is m13's byte for byte after the merge. The only exceptions are the re-taken shots.
- Every file only m14 changed is m14's byte for byte. The only exceptions are decision 0062's version-41 note,
  `owner.md` and the arrival film.
- Only nine files were changed on both sides:
  - `Plan.cs`, `GenTests.cs`, `LifeTests.cs` and `WorldWalkTests.cs`;
  - CLAUDE.md, the roadmap, `structure.md`, the changelog and decision 0052.
  - Each keeps both sides.

## Must fix

None.

## Should fix

None.

## Nits

### R3-N1. The last two captions of the arrival film run off the frame

**Where:**
- `docs/shots/living/arrive-film.png`, frames 7 and 8;
- the caption text is `tests/Game/SpawnFilmTests.cs`, `Where()`.

"128 s: the mossback is 3 tiles off, in the light the player carries" is cut at the frame's right edge ("carrie"). The
time is now three digits, since the mossback comes at 113 s, not 62. The owner looks at this film (`owner.md` §4).

**Fix:** a shorter phrase, such as "in the carried light", or the caption at the interface's scale rather than twice it.

## What was checked and holds

**1. The must, and the decisions are true.**
- **0063:** its status, its decision ("One dying goes as well", and why) and its list of tests all say what
  `Spawning.LetGo.cs:38` and `ARoamingCreatureFarAwayIsLetGo` do.
- **0062:**
  - it says a creature comes "only where fewer than its crowd stand", as `Holds` does;
  - its test list includes round 1's tests;
  - the merge added version 41 under the ranges rule.
- **0060:** it names the band in both `Layout.Covers` and `Layout.Parts`.
- **0044:** marked "changed in part by 0060".
- The changelog and the progress log say all of this.

**2. The two cost tests can fail** (mutations above).
- `AFrameNamingAPlaceMakesNothingNew` first checks that mossdeep's song is playing. It then counts `FollowSong` on each
  of 240 frames.
- `ChangingTheSongMakesNothingNew` counts 240 changes of song.

**3. The merge.**
- **`LifeTests`' rewritten check is a real check.** In four ring structures' chunks, every creature `Life.In` puts must
  stand on a place for one of a structure nearby, and there must be at least one. It fails when a creature is put
  off a place (above).
  - m13's teeming rules no longer exist, so their "rules pass over a place" cannot be tested.
  - What it guarded, one creature at each place for one, is still checked by m13's own line just above.
  - The in-play barrow part is quiet, so roaming creatures are not counted.
- **The re-pin is done as CLAUDE.md says:**
  - `Plan.GenVersion` is 41, with its history line.
  - `GenTests.PinnedAt` is 41 and the twelve hashes were pasted. `TheGoldenWorldsHaveTheHashesTheyWerePinnedAt` and
    the `LifeHash` checks pass.
  - All four `tests/Golden/*.txt` are byte-identical to the `build/golden/*.txt` this run wrote.
  - CLAUDE.md ("Generation is version 41"), the roadmap, the changelog and 0062 all say 41.
- **m14's tests that lean on generation still mean what they say:**
  - **The felt maps:** seeds 1, 42 and 7, and the band felt as rimstone at 119, 119 and 117 of 120 places. These are
    identical to before the merge.
  - **The game's lines with rolls of 1:** 43, 47 and 34 creatures, each where its line says.
  - **Groups, homes and crowds:** unchanged counts.
  - **`SpawnCostTests` beside a barrow:** 378 tried, 70 flooded, 103 came. The structure line still plans plots after
    an opening (0, then 3; the assertion is "more than at opening").
  - **The walk:**
    - every creature came in the band;
    - no chunk planned a plot in its own turn (m13's check, kept);
    - 87 plots were planned.
  - **The standing-still measures:** the table in `owner.md` matches this run to the second. Its prose matches the
    table:
    - three runs had one let go;
    - in two of them another came after.
  - **The barrow's guardians:** put once and kept.
  - **`/go` and the song test:** both pass.
  - **The arrival film:** the mossback now comes 44 tiles off at 113 s, at the band's far edge, off the window. The
    walk to it ends with it, and a second mossback of its group, in the carried light. `owner.md` §4 says "44 tiles …
    after nearly two minutes".
- **The re-taken pictures** were opened and looked at, and each is byte-identical to what this run drew:
  - `arrive-film.png`;
  - `gate-film.png`, `gate-1/2/3`, `now/gate.png` (the same file as `gate-1-hall.png`);
  - `warren-film.png`, `warren-1-door.png`, `warren-2-in.png`.
- **What the pictures show:**
  - The tiles are m13's.
  - Against m13's own `warren-1-door.png`, the only changes are the "Cinderways" name at the top and a wandering
    creature's glint gone, as the answers say.
  - The gate film reads "Rimstone" through the band's way and "Cinderways" past it.
  - The views sheet and the 32:9 frame are unchanged.
