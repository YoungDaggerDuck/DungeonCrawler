# m12-world: review 1

Reviewer: a fresh agent (Opus), independent of the builder and of the plan's review. Branch `m12-world` at
`99704b4`, worktree `/home/claude/dc-m12-world`. The diff is read as `git diff work-process...m12-world`
(three dots): the two-dot diff also shows, reversed, what `work-process` gained after the branch was made (the
m14 brief, the board, a paragraph of `process.md`), which is not this milestone's.

## What was done

- Read CLAUDE.md, `docs/work/process.md`, the brief, the plan (with §16), the progress log, `owner.md`,
  `docs/structure.md`, decisions 0045–0051 and the older ones they change (0024, 0037), and all of the new and
  changed code and tests.
- `tools/check.sh` in full: **406 passed, 0 failed** (54.6 s). The two goldens pass, and so does the art lab.
- **CI for PR 15**: one run, `48861479546` on `99704b4`, **green**. Linux had 406 passed; Windows had 348 passed
  (plain tests, the golden worlds among them, so the hashes agree on both systems). Both packages and the
  screenshots were published. There was nothing to diagnose. (See N7: this was the only run.)
- Probes, a throwaway program under `/tmp/work/m12-world/probe/Probe` that uses the built `Game.Sim.dll`:
  - **Any order.** Six seeds (including `int.MinValue + 1`), 256 chunks round every sector border at the ring's
    outer edge, into the great wall. Each chunk was made three times, in shuffled orders, by fresh plans whose
    maps had first been asked 2,000 random tiles. Tiles and `Life.In` were compared: **0 differences**. `Make`
    against `Tile` on 9,216 tiles at the inner edge, the middle and the outer edge of every border: **0
    differences**.
  - **Zones.** 200 seeds, a ray every 64 bearing units, a sample every half tile. The band is never thinner than
    11.7 tiles. Ring tiles lie only between 108.7 and 327.8 tiles. Nothing at or past 96 is in the centre.
  - **Blend.** 60 seeds, every pair of neighbouring ring tiles: 67,097 pairs across a border. Each side names
    the other as `Other` (0 wrong). The weight is 0.5 ± 0.125 at a border. Between same-biome neighbours it never
    jumps by more than 0.145.
  - **Bearing.** 641,600 points within 400 tiles, sorted by angle: the bearing never goes back. Out of range: see
    N1.
  - **Borders.** Circles at 32 radii for 300 seeds; connected regions for 40 seeds; the middle radius for 1,000
    seeds. See S2.
  - **Life.** 19,360 chunks of 30 seeds. Every biome creature stands on open ground of its own biome, never twice
    on a tile. The shared tiles and objects the probe found are all the plan's chamber creatures (version 3's,
    not this milestone's).
  - **/go.** 100 seeds × 2 ring biomes; then played through `NewGame.Start` and `/go`. See M2.
- **Mutations** (each put back with `git checkout`; `git status` is clean):

  | Mutation | Test | Result |
  | --- | --- | --- |
  | Torch laid only where there is ground (pit wins) | `EveryPlannedTorchStands` | fails on seed 92 ✓ |
  | `Loose` ignores `Laid` | `TheStartRoomIsAsItIsWrittenAndNothingElseLiesInIt` | fails ✓ |
  | `Regions.WaitsFor` never says a held file waits | `AChunkWhoseFileIsHeldWaitsAndAskingChangesNothing` | fails ✓ |
  | `begunWith > GenVersion` instead of `!=` | `AWorldOfAnEarlierVersionIsRefusedOnTheTitle` | fails ✓ |
  | `Life` allows a tile with an object | `LifeTests.WhatLivesInABiome…` | fails ✓ |
  | `Camera.Follow` never jumps | `BiomeFilmTests` | fails (960 tiles) ✓ |
  | `Generation.Farthest` never updated | `WalkingThroughEveryBiomeAndBack…` | **passes** (M3) |
  | blend weight always 0 **and** wobble/blend without the slope | every `BiomeTests`, `LifeTests`, any-order, rules, chunk-alone | **all pass**; only the golden hash fails (S1) |

- Looked at `docs/shots/world/*`, `docs/shots/now/border.png`, and `build/artlab/{biomes,terrain,creatures}.png`
  with `report.md`. The committed pictures are byte-identical in size to those the run made.

## Summary

| Severity | Count |
| --- | --- |
| must fix | 3 |
| should fix | 5 |
| nit | 9 |

The gravest: `/go cinderways` (and now and then `/go mossdeep`) can stand the player in a sealed cell of one to a
few tiles. Seeds 3 and 32 do it every time. `/go` is the owner's way to see the biomes (M2).

---

## Must fix

### M1. Basalt is said to be beyond a stone pick; a stone pick breaks it

- **Where:** `src/Game.Sim/Content/Tiles.cs:66` ("Hard black rock: more than a stone pick can strike.") and
  `CHANGELOG.md:35` ("basalt is harder than it can strike").
- **What is wrong:** basalt's `Threshold` is 110 and the stone pick's `Harm` is 140 (`Items.cs:52`).
  `Digging.Strike` refuses only when `harm <= kind.Threshold`. So a stone pick does 30 a strike, and basalt's 600
  health goes in 20 strikes (about 7 s). Two docs say the opposite of what the game does. Which picks open which
  biome is something the owner will play by.
- **Scenario:** `/give stone-pick`, `/go cinderways` (seed 1), strike a basalt wall 20 times: it breaks.
- **Fix:** decide which is meant, and record it.
  - If basalt is to be beyond the stone pick, raise its `Threshold` to 140 or more. This is not a change to
    generation, so no version raise. Add a digging test: a stone pick rings off basalt, mossrock breaks in 4.
  - Otherwise correct both sentences, and add the same test with the other result.

### M2. `/go` can stand the player in a sealed cell

- **Where:** `src/Game.Sim/Sim/Commands.Go.cs:64`; `ChunkGen.OpenNear`, `src/Game.Sim/Gen/ChunkGen.cs:65`.
- **What is wrong:** `OpenNear` takes the nearest tile that generation makes open. It never asks whether
  anything can be walked to from there. Cinderways' narrow ways are cut by its pits and rock, so that nearest tile
  can be a pocket of one tile, closed in by basalt and pits. `Landing` then stands the player on it, and the reply
  says "You are in Cinderways".
- **Scenario,** played through `NewGame.Start` and `Commands.Run`:
  - `/go cinderways` on seed 3 lands at (42, −214), and on seed 32 at (1, 219): **one tile to walk on** in each.
  - `/go mossdeep` on seed 33 gives **3 tiles**.
  - Of 200 targets (seeds 1–100, both ring biomes), 9 lie in a pocket of under 400 tiles, and 3 of those are a
    single tile.
  - The target is deterministic, so asking again lands in the same cell.
  - The roadmap's "how to try it" is "start a new world … `/go mossdeep`, then `/go cinderways`". The owner will
    meet this about once in thirty worlds.
- **Fix:** have `OpenNear` (or a `/go` wrapper around it) take a tile only if a bounded flood over generation's
  tiles from it reaches at least N tiles. For example, flood within `GoSeeks` and require 64 tiles, using the
  `Tile` it already calls. Otherwise go on outward. Add a test over 100 seeds × 2 biomes: the landing has at least
  N tiles to walk to. The art lab's screens use `OpenNear` too, and gain from the same rule.

### M3. The walk's reach bound cannot fail on a broken counter

- **Where:** `tests/Game/WorldWalkTests.cs:170`; `Generation.Farthest`, `src/Game.Sim/Sim/Generation.cs:105-110`.
- **What is wrong:** the walk checks only `farthest <= Reach(...)`. With the counter never updated (mutation
  above), the run printed "farthest chunk made 0.0 tiles out" and the test **passed**. Decision 0051 and the plan
  (test 26) say generation's reach is counted and held. As written, the check holds nothing. That is a test that
  cannot fail on what it claims.
- **Fix:** also check a lower bound that the walk must reach, such as `farthest >= 380`. The way ends beside the
  great wall at about 320, and chunks are made 48–63 tiles past the player; this run gives 394.2. Better still,
  check it against the far end of `way`: `farthest >= |way[^1]| + 3 * Chunk.Size`.

---

## Should fix

### S1. The blend and the slope correction are guarded only by the golden hashes

- **Where:** `BiomeMap.Sectors`, `src/Game.Sim/Gen/BiomeMap.cs:159` (units) and `:177-179` (weight);
  `Cave.Apply:167-173`.
- **What is wrong:** one mutation set every blend weight to 0 (no blend). Another dropped the `1 + t²` slope, so
  that a wobble and a blend are half their tiles at the diagonals. With both applied, every test of `BiomeTests`,
  `LifeTests`, `ChunksComeOutTheSameInAnyOrder`, `EveryGoldenWorldKeepsTheRulesAWorldMustKeep` and
  `AChunkMadeWholeIsItsTilesMadeOneByOne` **passed**; only `TheGoldenWorldsHaveTheHashesTheyWerePinnedAt`
  failed. Decision 0047 makes both of these its own rules. A later change that re-pins the goldens on purpose
  (m13 will, many times) could lose either without a word.
- **Fix:** add a map test, using `TestTables`:
  - at tiles next to each other across a border, each weight is 0.5 ± ε and each names the other;
  - along a line square to a border, the weight falls to 0 at `Blend` tiles, the same at a bearing near an axis
    and near a diagonal (this holds the slope);
  - `Cave`'s margin is continuous across a border (|Δmargin| of neighbours at most a bound).

### S2. "Never back and forth" holds for the four chosen seeds only

- **Where:** `tests/Game/BiomeTests.cs:174`; `docs/decisions/0047-the-biome-map.md:67`.
- **What is wrong:** the test walks the middle circle (r = 218) by `Bearing.Point` and requires exactly 4
  changes. Of seeds 1–1,000, **29 give 6**, for example 57, 59, 196, 197, 202, 216, 242, 286, 318, 409, 413 and 444.
  Over 300 seeds × 32 radii, 327 of 9,600 circles do not give 4.
  - Looked at closely (seed 57 at (−73, −205)), it is not a fold. The circle's own tile path zig-zags over one
    step of a radial border's staircase.
  - The region count shows the same thing: every seed has exactly 4 large regions, plus 0–5 regions of one or two
    tiles. These are single tiles poking across a border, such as `ABAAA` at (−38, 144) for seed 2.
  - So the map is sound. But the test passes only because of the seeds it was given. Any change to the seed list,
    the turn hash or the wobble may trip it, and the decision's sentence is stronger than the truth.
- **Fix:**
  - Count changes between runs of at least 2 tiles, or merge changes within 2 tiles along the circle. Run it over
    100 seeds and several radii.
  - Reword 0047's consequence: "changes only near its four borders".
  - Optionally clear the one-tile pokes (a tile whose four neighbours are all of the other biome takes theirs).
    That is a version raise; leave it until another raise comes.

### S3. What `Life` puts in a chunk is generation, but nothing pins it

- **Where:** `tests/Game/GenTests.cs:84` (`GoldenHash` hashes tiles only); `src/Game.Sim/Gen/Life.cs`.
- **What is wrong:** decision 0045 counts `Life` as a pass, and version 5 was raised partly for it. But the
  golden hash covers tiles alone, and so do the kept texts. A change to a life rule's `OneIn` or salt, to the
  order in `Life.In`, or to the plan's spawns moves no golden and asks for no raise. Then two builds with one
  `GenVersion` put different creatures in the chunks they make, which the version ranges of decision 0050 exist to
  prevent.
- **Fix:** fold `Life.In(plan, chunk)` of every golden chunk (creature, x, y, in order) into `GoldenHash`, and
  pin again. That is the same hashes moving once now, with no change to what is made, so pin under version 6.
  Alternatively, take 7 as the rule says.

### S4. The cost test measures the JIT for the first biome; decision 0051's figures and their reason are wrong

- **Where:** `tests/Game/GenCostTests.cs:22` (a warm-up of 20 chunks);
  `docs/decisions/0051-what-generation-may-cost.md:19-20`; `docs/work/m12-world/progress.md:85`.
- **What is wrong:**
  - In the full suite the medians are hollows 0.12 ms, ring 0.15 ms here, and 0.08 / 0.10 ms on CI.
  - Run alone (`tools/check.sh AChunkCostsAboutTheSame`), hollows is 0.80–0.84 ms and rimstone 0.42 ms. The first
    biomes measured are still running tier-0 code.
  - 0051 says "about 0.7 ms in the first area (its 23 chambers and passages are asked of every tile), 0.2 ms in
    the ring". The cost is not the chambers, and the first area is no dearer than the ring.
  - It does not flake: under two busy loops on two cores it stays under 0.9 ms. But it measures the wrong thing,
    and the record gives a false cause.
- **Fix:**
  - Warm up over every biome, for example two passes of the measured windows with the first thrown away, or 200
    chunks spread over the biomes.
  - Correct 0051's figures and drop the cause.

### S5. The art: cinderways reads as the first area in shadow under a torch; one sheet screen shows nothing of its biome

- **Where:** `src/Game.Client/Art/Terrain/TerrainLooks.cs` (ash, basalt); `tools/ArtLab/Subjects.Biomes.cs:38`.
  The pictures are `docs/shots/world/artlab-biomes.png` and `artlab-terrain.png`.
- **What is wrong:** all of this is the owner's to judge. I say what I see so the question is put well.
  - **Cinderways under a torch.** The biome sheet's "Cinderways: its middle" is ash at about RGB (122, 97, 70)
    and basalt faces at about (59, 44, 33): a khaki-tan floor and brown walls. Clay's floor is (190, 101, 62) and
    its earth faces (114, 61, 27). So under the game's warm light, cinderways reads as a dim brown copy of the
    first area, not as "pale grey and charcoal" (`owner.md` asks exactly that). The cool look shows only in the
    neutral light of the `borders` scene.
    - In play it is black but for the player's light (`border-3-cinderways.png`). The one picture the owner will
      see of it lit is the tan one.
    - Suggest moving ash and basalt toward blue-grey (as rimstone's teal survives the torch), then showing both
      sheets.
  - **"Rimstone: its inner border"** (the second screen) shows no rimstone at all. Its right half is the black of
    unseen tops, and its rock faces are the first area's (the 3-tile closing edge is earth and stone). The band's
    look is visible only in "Rimstone into the ring". Choose the screen at the band's *outer* edge for the band, or
    say so in its title.
  - **Mossdeep's earth patches.** I agree with the builder's open question. On the olive loam they are saturated
    orange slabs with near-straight sides, bigger than the glowcaps' pools of light. On the sheet and in
    `map-1.png` they read as holes cut into another biome. A patch ground of mossdeep's own (a darker mould, a moss
    carpet), or patches at a higher threshold, would keep the biome whole.
- **Fix:** put these three as questions in `owner.md` with the pictures. For the first two, do a round in the lab
  before the owner looks.

---

## Nits

- **N1.** `Bearing.Of` gives **65536** for points with |x| > 8192·|y| in the fourth quadrant: (8193, −1),
  (100000, −1) and (20000, −2) all give 65536, against its summary's "0 to 65535" (`src/Game.Sim/Gen/Bearing.cs:24`).
  `BiomeMap` masks it, and the world never reaches 8,192 tiles, but `/go 100000 -1` and any later caller do.
  Fix: `return (quadrant * Quarter + (int)within) & (Turn - 1);`, plus a case in `TheBearingIsWholeNumbers…`.
- **N2.** The same rule (nearest by squares growing outwards, ties to the lower row then the column further west)
  is written four times: `ChunkGen.OpenNear`, `BiomeMap.NearestOf`/`Better`, `Commands.Landing` and `/find`'s own.
  That is a second way of doing what the code already does. One helper that takes a predicate would do. Also,
  `OpenNear` returns the Euclidean-nearest *within the first square that has one*, which is not always the
  nearest: a corner of ring r is farther than a side of ring r + 1.
- **N3.** `Commands.Names.cs:77-78` completes `/find` and `/go` from the static `Biomes.All`, while the commands
  read `plan.Rules`. A session made from other tables completes names it does not have, and misses its own. Read
  the session's plan, as `BiomeNames(plan)` does.
- **N4.** On `map-1.png`, "The Great Wall" is written over mossdeep at the map's right edge. `MiddlesOf` puts it at
  336 tiles out, and the label is clamped inside the 344-tile map. Put it in a corner of the map, which is all
  wall, or leave the band unnamed.
- **N5.** Decision 0045 says `Life.In(plan, cx, cy)` (line 49), but the code is `Life.In(plan, chunk)` (0049
  changed it). 0045 also says "a pit is dug only where the cave is open by its own noise". Near a border that is
  the blended margin. A line in 0045 pointing to 0049 would do.
- **N6.** The maths allow-list misses an alias (`using M = System.Math;` then `M.Atan2`). Add a check for
  `using \w+\s*=\s*System\.(Math|MathF)` beside the `using static` one.
- **N7.** Process: PR 15 was opened at the last push (19:44:54, `99704b4`). CI (`pull_request` only) therefore ran
  once, and versions 4 and 5 were never built or published by CI. `process.md` step 4 has the lead open the draft
  at the first push. Also, six "wip" commits were pushed (noted by the builder).
- **N8.** `Program.PaintOverview` reports a missing font as "The overview could not be saved to 'path': Could not
  find file …Tiny5.ttf". Say which file could not be read.
- **N9.** The cinderback's shell edge is `#2c2428`, luminance about 38.9, against the lab's near-black 38.
  `no-ink-outline` passes by less than a step. In cinderways, which is unlit, it is a black beetle on black ground
  until it is in the player's light. That is the owner's call on the look, but one tone up would leave room.

## Checked and found sound

- **Determinism.**
  - No `GetHashCode` anywhere in `src/` but the warning in `Hash.cs`.
  - No dictionary or set is iterated to decide anything (`Plan.Torches` is only asked `Contains`).
  - `Hash.Text` is FNV-1a over UTF-16 units: its pinned values check out independently, including the non-ASCII
    one.
  - Turns, warp and wobble are drawn from named salts; `EveryPartOfGeneration…` covers octaves.
  - The goldens agree on Windows and Linux in CI.
- **Versions.**
  - Each change to what generation makes took a raise: steps 2–5 kept version 3 with the goldens untouched, then
    4 (step 6), 5 (step 7) and 6 (step 9).
  - Steps 10–12 changed no output.
  - Worlds of another format or generation, and later region files, are refused on the title and at
    `--continue`, with the sentence. The tests show the files untouched byte for byte, the lock let go and the
    settings unchanged.
  - 0050 and CLAUDE.md say the rule holds until the first release.
- **The first loop.**
  - 600 seeds for the start room's roots and stones.
  - 2,000 seeds for torches, with the pit-wins mutation caught on seed 92.
  - 600 for nothing loose in the room's rectangle, with the mutation caught.
- **Life.** It never places twice, and never off its biome's open ground. A chunk brought back gets none
  (`ACreatureOfABiomeIsPutThereOnce…`).
- **Costs.**
  - The counted bounds hold: ≤ 1 region read, ≤ 11 chunks a tick (2 seen), ≤ 64 tiles and ≤ 12 stamps a frame.
  - The timed bounds have 100–1000× margin (mean 0.005 ms against 3; p99 0.06 against 25), so they will not
    flake on two cores. They are also too loose to catch a tenfold regression, which is by design.
- **Layers and statics.**
  - `Game.Sim` names nothing above it.
  - `WorldMap` (Rendering) does not name Ui.
  - The new statics are read-only tables, and there are no caches.
- **Beyond the plan:** `/go x y`, the camera's jump past 16 tiles and the ring's own ways (version 6) are
  deterministic, tested (the film catches the camera) and recorded in 0047 and 0048.
