# Review of `docs/work/m12-world/plan.md` (the plan, before building)

Reviewer: Opus, read only. Read: CLAUDE.md, `docs/work/process.md`, both briefs, the plan, `docs/structure.md`, guide §2,
§8 and §11, decisions 0019, 0024–0026 and 0036–0037, `src/Game.Sim/Gen/*`, `Worlds/*`, `Saves/` (ChunkRecord,
RegionNames, WorldJson, SavedGame, the recode path in Regions and Saving), `Sim/Generation.cs`, `Sim/Keeping.cs`,
`Sim/GameSession.cs`, `Sim/Commands*.cs`, `Art/Terrain/*`, `tests/Game/GenTests.cs`, `LayersTests`, the art rule test
in `TerrainTests`, and m11-sound's diff to `Content` (read from the branch, not its worktree).

**Counts: must 1, should 13, nit 12.**

## Probes (throwaway, `/tmp/work/m12-world/probe/gen/`, compiling today's `Engine.Core/Core`, `Content`, `Worlds`, `Gen`)

| Probe | Result |
| --- | --- |
| A torch that v3 keeps on a tile that is open by noise and not planned, where the pit noise is over 0.74 | 26 of 4,001 seeds. In 1..2000: 92 (0, 52), 145 (−36, −36), 181 (29, −55), 295, 343, 409, 415, 461, 934, 1096, 1158 and 1657. **None of the 12 golden seeds, and not seed 1 or 42.** `ChunkGen.Tile` confirms that v3 puts a torch there. |
| Torches in total; on tiles v3 leaves closed (so v3 puts no torch) | 19,995; 1,300 (6.5 %). |
| The pseudo-bearing, `min·8192/max` by octant | Worst error 4.08°. It never goes back over 2,000,000 points sorted by `atan2`. A quarter turn adds exactly 16,384 (200,000 points), so a quarter of the bearings is exactly 90° whatever the turn, and the game's four sectors are exact. A sixth of the bearings (three biomes, two rounds) spans 53.1° to 67.4°. Units per radian: 10,430 at an axis and 20,861 at a diagonal. |
| The warp: `Fbm` of 2 octaves at 64, scaled to ±8 on each axis | Seen from 0.004 to 0.995 (±7.94 on an axis). Over 400 seeds the radius moved by up to 9.21 tiles, and the rim was 12.45 tiles thick at its thinnest. By construction the bound is 8·√2 = 11.31, so the rim could be as thin as 8.69 and a ring tile as far out as 331.3. |
| The reach of generation from the farthest open ground | From 328: 412.9 tiles. From 331.3: 420.0 tiles. 63 per axis, as the plan says. |
| How far a version-3 world can have made rimstone | 181.0 tiles from the centre (player at (−66, −65)), and 143/−144 along an axis. |
| Chambers and passages per v3 plan | Exactly 23 for every one of 1,001 seeds. The wander is within ±1.1, as the index assumes. |
| v3 salts overlapping through `Fbm`'s `salt + i·1013` | None for seeds 0..2²⁰. |
| The art rule as test 17 words it: an earth wall against slate ground (the darkest slate tone is 93.4) | Shade 71.7, where under 70.0 is needed. RimLight 94.3, where under 93.4 is needed. Mid 82.3, where under 74.7 is needed. **All three checks fail.** |

**What holds (checked, no finding).**
- Opening by "any feature" and slate by "any slate chamber" give the same answer in any order, so an index in list order keeps the bits.
- `threshold − field > 0` has the same sign as `field < threshold` for finite doubles, and with w = 0 the blend is `marginA` exactly.
- Life by chunk does what the spawn dictionary did. That includes chunks that opening brings back through `Keeping.BringBack` directly, and chunks remade after a lost region.
- `Mobs.Spawn` draws no chance.
- Old region files are recoded to today's names without loss (`Regions.cs:201`, `Saving.cs:221–230`).
- Plots computed from the seed alone, a cache that is never iterated, and a chunk that reads others only through plan data: no chunk depends on another having been made.
- The 63-per-axis arithmetic is right.
- Layering holds. `Rendering` does not name `Ui`, and `Program` may.
- No new static changes after start-up.
- Names go by string, as the tables already do.

---

## Must fix

### M1. "Version 3 to the bit" is proved by tests that cannot see where the pass table departs from v3

**Where.** §2 "The first biome is version 3 in the table"; §4 "Seams: none in the centre"; §11 m12 steps 1–4; §12 test 13.
Also §3 "The Loose pass leaves laid tiles alone unless they are `?`, as it leaves the start room."

**What is wrong.** The proof is the 12 golden hashes while steps 1–3 run. From step 4 on, when the goldens are pinned
again, only test 13 holds the centre, and test 13 covers seeds 1 and 42 alone. The pass table leaves out a v3 precedence
that none of those seeds ever exercises:
- v3's `Rock` returns the torch before it tests for a pit (`ChunkGen.cs:123–125`). So a torch on a tile that is open by
  noise but not planned stays a torch.
- The plan's Pits pass is "never across a planned way" (it reads passes 1–3), and Ways writes "a planned torch". Built
  as written, Pits digs a pit where the torch was.

**Scenario.**
- Seed 92 has a torch at (0, 52). Seeds 145, 181, 295 and 22 others do the same in 4,001 (see the probes).
- Step 1 is built literally. All 12 golden hashes stay put, step 1 is green, and test 13 later passes.
- A world of seed 92 now has a pit where every v3 world of seed 92 has a torch. An old world of that seed meets it as a
  seam wherever that chunk was not yet made. "A test holds every tile inside 96 to the version-3 golden text, so worlds
  already begun have no seam" is false, and no test can fail on it.
- The same gap catches m13. Suppose the Loose rule for laid tiles ("unless they are `?`") is applied to the start room.
  Its `?` door tiles are open earth beside earth walls, so roots land there one time in nine. v3 puts nothing loose
  anywhere in the room's rectangle (`MayLieLoose`).
- Test 13 passes over "a tile under a laid footprint", which the start room is in m13. Every golden is pinned again.
  The first-loop tests only count roots upwards. Nothing fails.

**Fix.**
1. Write v3's precedence into the pass table:
   - a torch beats a pit;
   - a torch goes only on a tile that is open once Ways is done;
   - nothing lies loose anywhere in the start room's rectangle, `?` included;
   - the start room is never a footprint that test 13 passes over.
2. Keep a verbatim frozen copy of today's generator as `tests/Support/Version3.cs` (Plan, Rock, Litter and the start
   room's use; never edited). Make test 13 compare `ChunkGen.Make` against it, for every chunk inside 96:
   - for the 12 golden seeds whole;
   - plus the chunks that hold each torch, door stub and slate chamber of seeds 1..2000, which includes 92 and 145.

   This runs in seconds, and it holds every later step to the claim, not two seeds.
3. At step 2, while `GenVersion` is still 3, pin a "centre hash" for each of the 12 golden seeds: every layer of the
   tiles with x² + y² < 96². Never pin it again.

---

## Should fix

### S1. An m12 world opened by any earlier build is damaged for good, and loses its edge

**Where.** §4: "Nothing new is saved"; "The region format does not change, and new tile kinds are mapped by name."

**What is wrong.**
- `RegionNames` turns a name it does not know into nothing.
- `Regions.cs:201` marks every chunk from such a file as changed.
- `Saving` recodes it and writes it back.

CI publishes a build at every push (decision 0037), and the owner plays them.

**Scenario.**
1. The owner opens an m12 world in the m11 build. The world's format is 1, so the old build reads it.
2. Loam and ash become ground "none", which is a pit, so the ring is a field of pits.
3. Mossrock, basalt and deeprock walls become nothing, and glowcaps are gone. Within 45 s it is saved.
4. Back in m12, the great wall has holes in every chunk that was made. Through them the player stands near 420, and
   generation reaches about 509: past the 440 that §5's "joins every world with no seam" depends on.

**Fix.**
- In the first step that saves new tile names (step 4), raise `WorldJson.Format` to 2. Every older build then refuses
  the world as "a newer game's" and leaves it as it is, which `SavedGame.Opening` already does.
- Say in decision 0050 that adding tiles an older game does not know raises the format.
- From now on, also treat a chunk whose `MadeBy` is greater than `GenVersion` as newer.

### S2. The seams of an old world are larger than §4 says, and can be reached

**Where.** §4 "Seams: at the rim"; §15.

**What is wrong.**
- v3 made rimstone out to 181 tiles, not "about 160". The player could stand at (−66, −65), and Around 3 reaches the
  far corner of chunk (−9, −9). So the inner third of the ring (116–181) is squared rimstone in any direction that was
  walked.
- "Nobody reaches that seam until the next pick" is false in m12. `/go mossdeep` and a walk inwards meet chunk-square
  rimstone inside the ring.
- In m13 it is worse:
  - The gates' outer passages end 12 tiles into the ring (about 128). In an explored old world that is old rimstone, so
    every gate leads into rock.
  - The first biome's shrines (inside 88) fall in chunks an old world has almost all made, yet the plan's lists still
    name them.

**Fix.**
- Correct the number.
- In 0050, say plainly what old worlds get: no structures or gates in what they made, squared rimstone in the ring's
  inner part, and `/go` reaching it.
- See S3 for the lists.

### S3. `/go` and `/find` trust generation and the plan's lists, never the world

**Where.** §3 "The lists in the world" ("`/find` and `/go` ask these and never search tiles"); §11 m12 step 7 and m13
step 6; tests 25 and 41. Also §8's biome sheet ("for each biome of the table").

**What is wrong, by case.**

- **Bands have no open ground.**
  - `/go rim` and `/go great-wall` name biomes of the table with no open ground.
  - "The nearest open tile by `ChunkGen.Tile`" from the middle of an endless band either searches without end or stands
    the player in rock.
  - `BiomeMap.Middle` of a layer with no outer radius is undefined. The art lab's sheet has the same problem.
- **Old worlds (m13).** `/go shrine` stands the player where `Plan.Placed` says a shrine is: inside v3 earth wall. §4
  itself says "a question whose answer must be true of the tiles reads the tiles", which contradicts §3.
- **Built-over ground.** `/go start`, or `/go` to anything, may land where the player has built since. `ChunkGen.Tile`
  says what was generated, not what is there.
- **Unreadable regions.** If a target chunk comes back `Brought.Later` (its region file is held), the player stands
  where there is no chunk.

**Fix.**
- `/go` accepts only biomes that have an open rule. It refuses bands with a sentence.
- After the chunks are made or brought back, it reads the world (`Collision`) and finds the nearest open tile within a
  bound. If there is none, it refuses.
- If any of the 3 × 3 chunks is `Later`, it refuses ("that part of the world cannot be read just now").
- `/find` for listed places says when the tiles there are not what the list says.
- Tests:
  - `/go great-wall` is refused;
  - `/go` into an old world's made rock lands on open ground;
  - `/go` with a held region file is refused and changes nothing.

### S4. Version numbers fixed in advance will collide while the work is pipelined

**Where.** §4 "A version names one generator ... m12 ends at 5, m13 at 10"; §11; process.md "pipelined".

**Scenario.**
1. m13's builder starts while m12 is in review, as the process says.
2. m13's step 1 pushes `GenVersion` 6 (the shrine), and CI publishes it.
3. The m12 reviewer asks for M1's fix, which changes what is made. m12 raises to 6 too.
4. Two generators now carry one number, in published builds. That is exactly decision 0037's lesson.

**Fix.**
- Do not fix the final numbers.
- Reserve ranges: m12 takes 4–19 and m13 starts at 20. Or hand out the next number from one counter on the board at
  each push that changes generation, review fixes included.
- Have `GenTests`' failure message say so.

### S5. The old-world fixture is not a version-3 world

**Where.** §11 m12 step 6 (`tests/Support/OldWorld.cs`); tests 20–21.

**What is wrong.**
- "Walked to near the rim" with the step-5 generator makes chunks out to about 181 tiles. The ring chunks among them
  get ring life (mossbacks and cinderbacks).
- Rewriting their tiles to rimstone with `SetTile` leaves those creatures standing inside rimstone, in chunks marked
  `MadeBy` 3. v3 never made a creature there.
- So "saved, loaded and played on equals played straight through" plays creatures stuck in walls on both sides, and
  passes without proving anything about a real v3 world.

**Fix.**
- Build the fixture from M1's frozen `Version3` generator: its chunks, and its plan's spawns put in as v3's
  `Generation` put them. Then save it. No rewriting.
- Then test 21's "chunks with `MadeBy` 3 are as the version-3 text has them" holds by construction, out to 181.

### S6. The warp's bound is said three ways, and two tests rest on the wrong one

**Where.** §2 table ("outer moved by the warp, up to 8 tiles"), §2 point 2 ("never thinner than about 9"), §5 ("320 + 8
... about 418"); tests 11, 12 and 22.

**What is wrong.**
- Per-axis ±8 moves a point by up to 8·√2 = 11.3 tiles.
- With "up to 8", test 22's arithmetic gives 413. The true bound is 420 (probe).
- Test 12's "within 16 tiles of an unmoved border" ignores the warp, which moves sector borders as well. Warp (up to
  11.3 across) plus wobble (16) is up to about 27.

**Fix.**
- Clamp the warp vector's length to `WorldShape.Warp` (`Sqrt` is allowed), so that "up to 8" is true. Or use 8·√2
  everywhere.
- Make test 12's bound warp plus wobble.
- Have test 22 read the same constant the code uses.

### S7. Test 17's wording fails today's owner-approved art

**Where.** §8 "pairs from `Biomes` (each wall over every ground it stands on in its biome)"; §12 test 17.

**What is wrong.** Read as "every ground beside it", hollows pairs earth walls with slate patches. All three brightness
checks of `AWallStandsOffTheGroundOfItsOwnRock` then fail (the numbers are in the probes table). Step 4 could not end
green without changing clay walls or slate ground, which are pinned art and the owner's look.

**Fix.**
- Word it as CLAUDE.md does: each wall over its own ground (the ground under it), and each seam over its own.
- If a rule between neighbours is wanted, make it a new and weaker one (no shared tone), and mark it for the owner.

### S8. The feature index is premature in m12, and its bound cannot fail

**Where.** §1 "The index"; §6 "consult at most 32 indexed features"; §11 m12 step 1; tests 5 and 24.

**What is wrong.**
- Every v3 plan has exactly 23 chambers and passages, so "at most 32 for any chunk" holds with no index at all.
- Test 5 checks that the index is correct, not that it prunes. An index that lists every feature for every chunk passes
  both tests.
- m12 does not need it: a ring tile can skip the centre's features by its radius.
- It also adds a third risky change to the step that must keep every bit.

**Fix.**
- Keep step 1 a pure split into passes plus Life by chunk.
- Bring `FeatureIndex` in with plots (m13 step 2). Then test that a chunk outside the centre consults no centre feature,
  and that a centre chunk consults few (for example 8 or fewer).
- Count plot features apart from the plan's.

### S9. "Plan at most 4 plots a tick" is counted but not enforced (m13)

**Where.** §6 "plan at most 4 plots, counted"; risk 2; §3 `PlacedIn`.

**Scenario.**
- On entering a chunk, the 3 × 3 made at once and two queued chunks at distance 2–3 can each be first to ask four
  plots.
- A diagonal step's leading L of the 7 × 7 can touch five plots never planned.
- `/find shrine` through `PlacedIn` over a wide rectangle plans dozens in one tick.
- The plan has no mechanism that keeps the count at 4. The test either fails by geometry, or the bound is loosened
  until it means nothing.

**Fix.**
- Enforce a budget. A queued chunk whose plots are not planned waits its turn, while plots are planned a few a tick,
  ahead of the queue. Only the 3 × 3 at once may exceed the budget.
- Bound each form's work: tries per door in Joined, steps in Grown.
- Test the slowest plot over many seeds, not the median.

### S10. The trigonometry scan of test 6 is a deny-list with holes

**Where.** §12 test 6 (`Math.Sin|Cos|Tan|Atan|Pow|Exp|Log` and `StableMath`).

**What is wrong.** It misses all of these:
- `double.Sin`, `double.Pow`, `double.Atan2`, `double.Hypot`, `double.Cbrt` and `double.RootN`;
- `MathF.*`;
- `Math.Asin`, `Math.Acos` and `Math.Cbrt`;
- `Math.ReciprocalSqrtEstimate` and `Math.ReciprocalEstimate`, which are documented to differ by platform.

Today `Gen` uses only `Math.Sqrt`, `Abs` and `Max`.

**Fix.** Use an allow-list. In `Gen` (and in `Content`'s rules), any member of `Math`, `MathF`, `double` or `float`
other than `Sqrt`, `Abs`, `Min`, `Max`, `Floor`, `Clamp` and `Sign` fails.

### S11. Steps too big to end green in about an hour

**Where.** §11.

**What is wrong.**
- **m12 step 4** holds a great deal:
  - five terrain kinds with looks held to every art rule;
  - `TextMap` letters and golden letters;
  - three table lines and v4;
  - the golden area growing to 16 × 16 with border windows and their texts;
  - the rules test, any order across borders, and the identity test.
- **m12 step 7**: `/go`, `/find`, the whole walk with saves and reopening, the cost test, and decision 0051.
- **m12 step 9**: five looks tuned in rounds, the border scene, the biome sheet and a GPU film.
- **m13 step 2**: plots, their cache, hollows, edge doors, joining, `PlacedIn`, Ways reading plots and a structure.

A step cut off by the usage limit loses the most.

**Fix.**
- Split step 4:
  - 4a: the five kinds, their looks, letters and art rules, with no change to generation;
  - 4b: the ring and the wall in the table, v4, and the goldens.
- Split step 7 into `/go` and `/find`, then the walk and the cost.
- Split m13 step 2:
  - plots with hollows, doors and joining, and no structures;
  - then structures in plots;
  - each step with its own version.

### S12. The walk test stands the player where play never can

**Where.** §12 test 23 ("out through the rim into mossdeep, round into cinderways, out into the wall, home"); §5.

**What is wrong.** `StandAt` into deeprock makes chunks up to 63·√2 past a place no player can stand. That breaks the
very bound §5 relies on, and the test asserts nothing about it.

**Fix.**
- Walk only to open ground: the farthest open ring tile on the route.
- Assert that no chunk was made past the §5 bound. `Generation` can keep the farthest chunk it made, as a counter.

### S13. For the lead: branching, and the sound families

**Where.** The brief ("Branch m12-world from work-process"); plan risk 7.

**What is wrong.**
- CLAUDE.md: "If the last pull request is still open, branch from it." m11-sound's pull request is open.
- Branching from work-process leaves the new tiles' sound families untested until a rebase. m11's `TileSounds.ByFamily`
  has earth, stone and wood, and the glowcap's family is not named in §7.
- Both milestones edit `CreatureKind.cs` (m11's `Family`, m12's `Body`), `GameSession.cs`, `tests/Support/Hands.cs`
  and `Play.cs`.

**Fix.**
- Branch m12 from m11-sound, or record why not.
- Name the glowcap's family in §7: "wood", say, or "" for silence.

---

## Nits

1. **§2 "Loose ... the first match winning".** Say "the first rule whose condition and roll both pass". That is v3's
   `Litter`. Reading it as "the first rule whose condition holds, then its roll" changes common tiles. The goldens would
   catch it, but it costs a round.
2. **§2 the hollows line.** Say the formulas are copied verbatim:
   - divide by the scale (`x / 17.0`), never multiply by its inverse;
   - keep `W / 2.0 + 0.35 + wander * 0.3` and `(VNoise − 0.5) * 2.2` as written.
3. **§1 salts.** "Where none is given, the salt is `Hash.Text(name)`": a `NoiseRule` has no name, so a biome's four
   rules would share one salt.
   - Name them `biome.role` (for example `mossdeep.open`).
   - Say whether `Hash.Text` hashes UTF-16 code units or UTF-8 bytes, and pin three values in a test.
   - Draw each ring's turn from `Hash.Mix(seed, Hash.Text(layer))` rather than in sequence from part 5, so a layer added
     before it later moves nothing.
4. **§2 point 3.** The pseudo-bearing gives 10,430 units per radian at an axis and 20,861 at a diagonal. "16 tiles" of
   wobble and `Blend` 10, converted with a constant 2π/65536, are 8–16 and 5–10 tiles round the ring. Say so, or scale
   by the local slope (1 + t², exact). The game's four sectors are exact quarters, and risk 3's ±10 % applies only to
   shares that are not quarters.
5. **§11 step 7 / §6.** `Generation.Jumped()` is a second way beside `EnsureAround`. And opening makes 7 × 7 (49)
   chunks at once when the 3 × 3 is not whole (`SavedGame.cs:250`), as `NewGame` does; it does not make the 3 × 3.
6. **§8 / §3 letters.** `TextMap`'s new `l` (loam) is `Letters`' `l` (the biome's light), and `#`, `.` and `,` are fixed
   in one table and relative to the biome in the other. Choose `TextMap` letters that mean the same in both, or make one
   table with a mode relative to the biome.
7. **Names.**
   - `CreatureKind.Body` (the name of a figure) sits beside the `Body` struct of every mob (`mob.Body.X`): call it
     `Figure`.
   - `WorldLayer` sits beside `TileLayer` and the collision `Layers`.
   - "rim" already means the first area's closing edge (`ChunkGen.Rock`) and a top's edge (`WallLook.RimDark`).
8. **§7 deeprock on rimstone ground.** To stand off rimstone ground and differ from the rimstone wall (whose crack is
   `#132225`), deeprock is pushed towards near-black, which the art lab fails at an edge. Give it a hue of its own, or a
   ground of its own that is never seen.
9. **Risk 7.** m11 does not touch `Tiles.cs`. It adds `TileSounds`, `SoundNames`, `BodySounds`, `Cues` and
   `CreatureKind.Family`.
10. **§11 step 8.** Letters on the map by `Program` keep the layers. But a map with titles is interface: a
    `Ui/WorldMapView` could join Rendering's `WorldMap` and `Lettering`, for `Program` and a later map in play.
    `--overview` will then need the font beside the executable.
11. **§6 light.** A mossdeep screen thick with glowcaps remakes several light stamps a frame as chunks arrive. Bound
    `StampsMade` in the border film (test 28).
12. **§2 shares.** With uneven shares (2:1), two slots of one biome lie side by side. The blend must not treat that seam
    as a border. And a ring hollow's `Slate` (m13) should mean the biome's patch, not stone ground.

## Answers to the brief's questions, in a line each

1. **Determinism.** Sound by construction (integers, `+ − × ÷`, `Sqrt`, `Floor`; pure plots; nothing iterated decides
   anything), except where the pass table departs from v3 (M1) and where test 6's scan has holes (S10).
2. **Bit for bit.** Achievable. Iteration order is free and the float expressions can be copied. But the proof is too
   weak, and the table departs from v3 at the torch (M1).
3. **Reach.** No chunk depends on another having been made. The apron is right, and structures reach only through data.
4. **Saving.** Old worlds open and play on, and old region files are recoded without loss. But see the seams' size and
   reach (S2), the lists (S3), the fixture (S5) and the downgrade (S1).
5. **The edge.** The arithmetic is right per axis. The true bound is 420, not 418 (S6). Past the wall only through
   `/go` (S3), a downgrade (S1) or the test's own route (S12).
6. **Costs.** Realistic for chunks. The plot budget is not enforced (S9); light is uncounted (nit 11).
7. **Fit.** Layers kept, no changing statics, one type to a file, names by string. A few second ways (nits 5, 6) and an
   m11 overlap (S13).
8. **Split.** Right in its cut. Some steps are too big (S11). The index belongs in m13 (S8).
9. **Tests.** M1, S5, S6, S8, S10 and S12 as above. Missing: `/go` refusals, a bound on the farthest chunk made, and
   `Hash.Text` pinned.
10. **Content and the owner.** It fits the rules. Test 17's wording would force a change to approved art (S7), and the
    deeprock palette is tight (nit 8). The owner's choices are honestly marked in §15.
