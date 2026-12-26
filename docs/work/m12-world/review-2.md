# m12-world: review 2 (a second look at the fix round)

Reviewer: the same as review 1. This round covers `git diff 99704b4..2ce106f`: commit `0a4ec7b` (the fixes) and
`2ce106f` (the progress log and the answers). Each finding was checked against `docs/work/m12-world/answers-1.md`.
Nothing in the worktree was changed: every mutation was put back with `git checkout`, and `git status` is clean.

## What was done

- **The full suite:** `tools/check.sh` gave **412 passed, 0 failed** (59.1 s), with the art lab green.
- **CI** run `49994279393` on `2ce106f` is **green**:
  - Linux had 412 passed, Windows 354.
  - The re-pinned goldens, which now include `Life.In`, agree on both systems.
  - Both packages and the screenshots were published.
  - It is the only run since `99704b4`, because the two commits were pushed together.
- **Probes,** re-run against the new `Game.Sim.dll`:
  - **`/go` into a sealed cell.** Played through `NewGame.Start` and `/go`:
    - seed 3 `/go cinderways` → (41, −213), more than 2,000 tiles can be walked to;
    - seed 32 `/go cinderways` → (−1, 219), more than 2,000;
    - seed 33 `/go mossdeep` → (−152, 165), more than 2,000.
    - Seeds 1–1,000 × {mossdeep, cinderways, hollows}: of 3,000 targets, none was refused and none landed in a
      pocket. The slowest `OpenNear` took 14 ms.
    - 296 random `/go x y` places: 1 refused (no ground with room within 32 tiles), which is acceptable.
  - **Borders,** with the test's merging of 1–2-tile runs, over 300 seeds and 32 radii (122–310):
    - 52 of 9,600 circles do not give 4 changes, and **every one is at r = 122**. There the circle runs along the
      rimstone/ring zone edge, and my probe counted rimstone tiles: that is the probe's artefact, not a border's.
    - From 128 to 310, every circle gives 4.
    - S2's property holds well beyond the test's 3 radii.
  - **Any order, `Make` against `Tile`, the bearing (now masked) and `Life`:** all unchanged and sound. The
    probe still finds 0 differences.
  - **Cost.** Run alone, `GenCostTests` gives 0.16–0.20 ms for every biome with caves. Under two busy loops on
    two cores it gives 0.17–0.18 ms. The new three-times ratio sits at about 1.1, so it will not flake.
- **Mutations.** Each new test fails without its fix:

  | Fix | Mutation | Test | Result |
  | --- | --- | --- | --- |
  | M1 | basalt threshold 140 | `RingRockTests.AStonePickBreaksMossrockInFourAndBasaltInTwenty` | fails ✓ |
  | M2 | `OpenNear`'s room check off | `CommandTests.GoNeverLandsInAPocketOfRock` | fails (seed 3, 1 tile) ✓ |
  | M3 | `Generation.Farthest` never updated | `WorldWalkTests.WalkingThroughEveryBiome…` | fails (0.0 against 318.9 + 48) ✓ |
  | S1 | blend weight always 0 | `BiomeTests.TheBlendIsAHalfAtABorderAndReachesItsTiles` | fails (0.0 tiles a radius) ✓ |
  | S1 | units without the `1 + t²` slope in `BiomeMap` | the same | fails (10.3 at a diagonal) ✓ |
  | S3 | mossback one in 400 (a life rule alone) | `GenTests.TheGoldenWorldsHaveTheHashesTheyWerePinnedAt` | fails ✓ |
  | S5 | ash's first tone back to `#6e6866` | `TerrainTests.UnderATorchTheCinderwaysAreGreyAndNotClay` | fails (0.58) ✓ |
  | S5 | a band seen only from its inner border | `ArtLabTests.TheBiomeSheetShows…` | fails (rimstone, 0 faces) ✓ |
  | N1 | no mask in `Bearing.Of` | `BiomeTests.TheBearingIsWholeNumbers…` | fails (65536) ✓ |
  | N2 | `Nearest.Tile` stops at the first square that holds one | `NumTests.TheNearestTileIsTrulyTheNearest…` | fails ((13, 13) for (14, 10)) ✓ |
  | N3 | completions from `Biomes.All` again | `CommandTests.ALineIsCompletedWithWhatItsCommandTakes` | fails ✓ |
  | N4 | the great wall's name back at its "middle" | `OverviewTests.TheMapShowsEveryBiome` | fails ✓ |

  N6 (the alias scan) and N8 (the font's message) are held by checks on sample code and on the fontless copy.
  Both are plain and need no mutation.
- **Pictures.** I looked at `docs/shots/world/artlab-biomes.png`, `artlab-terrain.png` (the `borders` scene),
  `map-1.png` and `border-3-cinderways.png`.

## The findings of review 1

| Finding | Verdict | Notes |
| --- | --- | --- |
| **M1** basalt's words | **closed** | Numbers kept, words corrected in `Tiles.cs`, the CHANGELOG and `owner.md`. Checked by hand: stone takes 445 / (140 − 81) → 8 strikes, mossrock 4, basalt 20, and a wooden pick rings off both. The new test pins it. Whether basalt should wait for the next pick is now the owner's question. |
| **M2** `/go` into a sealed cell | **closed** | `OpenNear(…, room)` floods generation's tiles. A whole component is learned at once, joined or sealed, so the flood is correct and cheap. `/go`, the art lab and the film all ask for 400. Probed as above. |
| **M3** reach with `Farthest` stuck | **closed** | Lower bound: \|far end\| + 48. Geometrically sound: the chunk three away on both axes toward the end lies at least 48 further on each axis, and L1 ≥ L2 gives the rest. It is deterministic, and the run has 27 tiles to spare (394.2 against 366.9). |
| **S1** blend and slope untested | **closed** | Two tests. Both mutations are caught, each by the band count; the blend-off one also by the half at a border. `Cave.Margin` was split out unchanged, and the goldens did not move. |
| **S2** "never back and forth" seed-fragile | **closed** | Short runs are merged. 100 seeds × 3 radii in the test, 300 × 32 in my probe. 0047 is reworded. |
| **S3** `Life` not pinned | **closed** | `Life.In` is folded into `GoldenHash` and re-pinned at 6. That is right: no tile or creature changed, only what the hash covers. The kept texts did not change. CLAUDE.md and structure.md say so. |
| **S4** cost test measured the JIT | **closed** | Interleaved and timed on a second pass, with the ratio check added. 0051's figures and wording are corrected, and match what CI and I measure. |
| **S5** art | **closed** | See "The look" below. |
| **N1–N6, N8, N9** | **closed** | N2 is partly closed: see N10. N9's darkest tone is now about 48 luminance, against the near-black 38. |
| **N7** (the lead's) | **open, the lead's** | It does not hold up the milestone. |

## The look (round G)

- **Ash and basalt** are now cool. Under the torch, cinderways reads as pale grey ash with blue-charcoal walls.
  It is its own place, no longer a dim copy of clay.
  - In the `borders` scene, ash (steel grey) and cinderways' slate patches (violet) are told apart.
  - Basalt is darker and bluer than the violet stone of its seams.
  - Whether the slate patches still show enough is rightly in `owner.md`.
- **The band screens** now show what they name:
  - Rimstone's teal faces stand over cinderways' ash.
  - The great wall's oxblood faces stand over mossdeep's loam.
- **The map** has "The Great Wall" in its lower-right corner, over the wall alone.
- **In play** (`border-3-cinderways.png`) the frames are as before: dark but for the player's light. The owner
  is asked about it.
- **Nothing breaks an art rule.** No wall tone is a tone of its own ground: the test passes, and basalt is
  darker throughout than the ash under it. There are no outlines, and no near-black edges (the cinderback moved
  up a step).

## New findings

**Must fix: none. Should fix: none.**

### Nits

- **N10.** The docs say every nearest-tile search is `Engine.Nearest`'s rule, "truly the nearest".
  - **Where:** CLAUDE.md ("The nearest tile to a place is always `Engine.Nearest`'s, one rule"), structure.md
    ("Whatever looks for the nearest tile … in squares growing outwards until no further one can hold a nearer
    tile"), the header of `src/Engine.Core/Core/Nearest.cs` ("Used by … the biome map's search
    (`BiomeMap.NearestOf`)") and the CHANGELOG ("truly the nearest").
  - **What is wrong:** `BiomeMap.NearestOf` (`/find` of a biome) uses only `Nearest.Before`. It keeps its coarse
    stride and returns at the first square that holds one. Answer N2 says so, but the docs do not.
  - **Scenario:** from the start, `/find` of a ring biome is not the nearest tile in 111 of 120 cases (seeds 1–60
    × mossdeep and cinderways). The worst is seed 26, `/find cinderways`: it names a tile 116.7 away where the
    nearest is 110.0. It is off by a few tiles, never wrong by much.
  - **Fix:** either give `NearestOf` the same stop as `Nearest.Tile`, with the stride, that is go on while
    (r − stride)² ≤ best and refine the best found; or say in the three docs that `/find` of a biome is nearest
    to within its stride.
- **N11.** `RingRockTests` counts strikes by the session's sound names ("dig-stone", "break-stone").
  - **What is wrong:** milestone 11 renames sounds into cues by family. When m12 is rebased onto m11, this test
    may count zero.
  - **Fix:** count by what the strike did (`Digging.Strike`'s `Sim.Strike`, or `HealthLeft` before and after)
    rather than by its sound.

## Summary

| Severity | Open |
| --- | --- |
| must fix | 0 |
| should fix | 0 |
| nit | 2 new (N10, N11), and N7 left with the lead |

Every must and should of review 1 is closed, each with a test that fails without its fix. No must-fix remains,
so by `process.md` the loop ends here.
