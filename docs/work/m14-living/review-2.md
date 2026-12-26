# m14-living: review 2

Reviewer: a fresh agent (Opus), not the builder. This is the second look, after fix round 1. The branch is
`m14-living` at `0ef706a`; the round is `b7c96ad..0ef706a`, with the `m11-sound` merge `7d65e11` in it. Sound itself was
not reviewed again. Only how the merge met m14 was checked.

Nothing in the worktree was changed. Probes and mutations were made, run and reverted, and `git status` is clean. The
mutation runner is `/tmp/work/m14-living/r2/mut.sh`, and each mutation's log is `/tmp/work/m14-living/r2-mut-<name>.log`.

## Counts

- **Must fix:** 1. It is one sentence of a decision record. The rubric counts a false doc as a must.
- **Should fix:** 0
- **Nits:** 3, plus N5, which is m13's and noted only.

**The gravest:** decision 0063 still says "A dying creature is not let go". N1's fix made the code do the opposite, and a
test now checks that it does.

**Review 1's findings:**
- **Closed:** M1, S1, S2, S3, S4, N1, N2, N3 and N4, each by its fix. N6 and N7 are closed by the builder's answers, which
  are sound.
- **S5:** the numbers are right. Its prose is reopened as nit R2-N2.
- **N5:** m13's. It is not counted against m14.

## What was run

- **The full suite** (`tools/check.sh`, log `r2-full.log`): 527 passed, 0 failed, in 143 s. This matches the builder's
  count.
- **Review 1's probe A, run again:** save, load and play on with the felt lines, roaming creatures and chunks waiting
  to be made (log `r2-probeA.log`). At all 11 moments it held:
  - the same chunk set;
  - a census equal to a fresh count;
  - an equal hash at opening and on every tick after.
- **A probe of the song's cost** (log `r2-probe.log`):
  - Steady frames (the song line in `Playing.Step` with no change): 0 bytes over 240 calls.
  - The frame on which the song changes: 88 bytes.
  - In play, walking into mossdeep with a song set, the change came at frame 59. That frame made 592 bytes against its
    neighbours' 504.
- **Mutations.** Each was built and run against the tests that guard it:

| Finding | Mutation | Result |
| --- | --- | --- |
| M1 | `Crowded` counts roaming creatures only | caught (`AGuardianCountsToACrowd`) |
| M1 | the crowd is compared with `<=` (off by one) | caught (`AGuardianCountsToACrowd`) |
| S1 | `Beside` inverted | caught (`AWallBesideAndTheLightAreKept`) |
| S1 | `Beside` dropped | caught (same) |
| S1 | every line treated as Dark | caught (same, "only on a lit tile") |
| S1 | `Lit` treated as `Any` | caught (same) |
| S1 | `Any` treated as Dark | caught (same, "0 lit, 448 dark") |
| S1 | `FeltNear`'s `Array.Fill` branch dropped | caught (`WhereNothingIsFeltTheMapDecides`) |
| S1 | members' `Standable` changed to `!Body.Blocked` | caught (`NoCreatureOfAGroupComesOverABody`) |
| S1 | the leader's place not held clear of bodies (not in review 1) | caught (same) |
| N1 | `\|\| !mob.Alive` put back | caught (`ARoamingCreatureFarAwayIsLetGo`) |
| S2 | `Playing.DrawWorld` no longer sets `ShownAround` (GPU run) | caught (`ViewFilmTests.TheViewAtEveryShape`) |
| S3 | `place name` not yielded from `Layout.Parts` | caught (`LayoutTests.TheInterfaceFitsEveryWindowAndNothingOverlaps`) |
| S3 | `PlaceName` taken out of `Layout.Covers` | survives (see below) |
| S4 | `TitleDriver.Start` without `Exact = true` | caught (8 `TitleTests`, each told to add `--exact`) |
| S4 | `TestLuck.Exactly` never adds `--exact` | caught (`LuckTests`, `SaveRecoveryTests`, 6 `SavedWindowTests`) |
| Song | the song line in `Playing.Step` removed | caught (`TheSongIsTheFeltBiomes`, "after a second there") |
| Song | the song follows the felt biome at once, with no hold | caught (same, "under a second… not changed") |
| Song | a world begun plays the cave's whatever its place | caught (same, "plays it at once") |
| Song | `Music.For` always gives the cave's | caught (same) |
| Song | mossdeep names a song not in the book | caught (`EveryBiomesSongIsASongOfTheBook`) |

**Why the `Covers` mutation surviving is not a finding.**
- `CoverTests` now checks the name's band on every frame, at every size, with every window open, at all 16 windows,
  and the band never comes near the player there.
- So `Covers` naming the band is a guard for a case that does not arise.
- Review 1's S3 asked for the band among the parts and for the two windows. Both are done.

## Must fix

### M1. Decision 0063 says a dying creature is not let go. The code now lets it go.

**Where:**
- `docs/decisions/0063-roaming-creatures-are-let-go.md:23-24`: "A dying creature is not let go."
- The code is `src/Game.Sim/Sim/Spawning.LetGo.cs:38`. The guard `|| !mob.Alive` is gone (N1's fix, `22fa368`).
- `SpawningTests.ARoamingCreatureFarAwayIsLetGo` now asserts the opposite: "And one dying there."

**The scenario.**
- A later reader takes the decision record as the authority. CLAUDE.md: "the record is what the code follows".
- They put the guard back to match it.
- The roaming creature killed in the unstepped ring then counts to `Most` and its cap again until its chunk is put away.
- The record is also the only design document for letting go. Its test list does not mention the dying case.

The changelog, the file's header comment and the test all say the new behaviour. Only the decision was missed.

**Fix.** In 0063:
- Replace the sentence with what the header of `Spawning.LetGo.cs` says: one dying goes as well, since in the ring that
  is not stepped it would never end its dying, and would count to the most while it stood there.
- Add "one dying, in the ring" to its list of what the test checks.
- Mark it changed in fix round 1, as 0060 and 0064 mark theirs.

## Should fix

None.

## Nits

### R2-N1. Decision 0044's status does not say that 0060 changed it

**Where:**
- `docs/decisions/0044-songs-as-text.md:3` (status) and `:43` ("a world plays `cave`").

**What is wrong.** Decision 0060 says it changes 0044's "a world plays `cave`". The repository marks such a change on the
record changed:
- 0026: "changed in part by 0063";
- 0049: "retired by decision 0062";
- 0050: "its ranges amended by 0062".

0044 says only "accepted". A reader of 0044 is told that a world plays the cave's song.

**Fix.** Make the status "accepted; changed in part by 0060 (in a world the song is the felt biome's, the cave's where it
names none)".

### R2-N2. `owner.md` §1's prose does not match its own table (S5, partly reopened)

**Where:** `docs/work/m14-living/owner.md:30-36`.

The table matches what the test prints on this run, to the second. The sentences under it say more than the table shows:

- **"Then one every two to four minutes."** At the start, seed 1, three came at 264, 273 and 286 s: 9 and 13 s apart.
- **"Each place fills to its line's cap … within a few minutes."** At the start, seed 42, three came in ten minutes and
  one was let go. The test prints "2 roaming at the end, 1 let go", so it never held three at once.
- **"Then nothing more comes until those are killed, or the player goes far enough for them to be let go."** In four of
  the six runs a creature was let go while the player stood still: it wandered more than 48 tiles off for 20 s. Then
  another came (seed 1 start at 591 s; seed 42 cinderways at 263 s).

**Why it matters.** The owner's question rests on the last claim: "should a player who stays put meet more than the cap
once it is full?" A wandering creature already makes room now and then.

**Fix.**
- Say it as the table shows it: the first comes 1 to 2.5 minutes after the calm, then irregularly, sometimes several
  within a minute.
- Say that a place fills towards its cap.
- Say that creatures that wander more than 48 tiles off are let go and replaced even when the player stays put.
- Print the "let go" count beside the arrivals in the table, as the test already does.

### R2-N3. The new per-frame song line is outside `InterfaceCostTests`, and a change of song makes 88 bytes

**Where:**
- `src/Game.Client/Program/Playing.cs:96` (`Sound?.PlaySong(SongOf(Interface.Place.Biome))`, every frame).
- `src/Engine.Core/Audio/SongBook.cs:69`. This is m11's code: `Array.FindIndex(scores, s => s.Name == name)` captures
  `name`.
- `tests/Game/InterfaceCostTests.cs:83`. `AFrameNamingAPlaceMakesNothingNew` attaches no soundscape and calls
  `Interface.Update` alone.

**What was measured.**
- The steady line makes nothing (0 bytes over 240 frames).
- The one frame on which the song changes makes 88 bytes, a closure and its delegate.
- Before this round `PlaySong` changed song only on the title and as a world opened. Now it changes in play, at every
  biome whose song differs.
- No test would see it if `Music.For` or `SongOf` began to allocate on every frame, for example by building a default
  name.

This is negligible as a cost. It is a gap in the guard.

**Fix.**
- Give `SongBook.Named` a plain loop.
- In `AFrameNamingAPlaceMakesNothingNew`, attach a soundscape over an offline mixer to the `Hands`, and count
  `Playing.Step`'s song line too. Or add a small plain test that counts `PlaySong(Music.For(…))` over 240 frames.

### N5 (review 1's, m13's). `PlotTests.NoPlotTakesLong` is a wall-clock bound

It passed in this run. Its fix, counting work, is in m13's fix round, which is not merged into this line. It is not
counted against m14. When m13 is merged, check that the merge takes m13's counted version.

## What was checked and holds

**Review 1's fixes.**
- **M1.** `AGuardianCountsToACrowd` can fail only if guardians count. Every tile of the 11 × 17 field is within 12 of both
  pocketed guardians, across or down, so with both there nothing may come. It tried 500+ places. With one guardian let
  go, creatures came, all on the field. Two mutations caught.
- **S1.** All four conditions, and the leader's own body check, are guarded (table above).
- **S2.** `App.Draw`, `WindowShots` and `ViewFilmTests` all draw through `Playing.DrawWorld`.
- **S3.** The band is among the parts. `LayoutTests` asserts that, and both window lists hold 3840 × 1080 and 1920 × 620.
- **S4.** `App.Open` and `Running` take the entropy with no default.
  - `Entropy.Fresh` is named in code only at `App.cs:87` (`NoTestDrawsTheOperatingSystemsLuck` greps `src`, `tests` and
    `tools`).
  - Every test path gives `TestLuck.Never` with `--exact`, or `--seed`, or (in `LuckTests` only) explicit numbers.
  - The game run as a process gets `--exact` through `TestLuck.Exactly`.
  - Every other source of chance a test uses is seeded: `newSeed` is given everywhere, and so are the soundscapes'
    seeds. Stopwatch bounds are printed, or bounded with wide headroom.
- **The window draws fresh luck everywhere it should:**
  - `App` gives `Entropy.Fresh` to `Running`.
  - Continue → `App.Open` → `SavedGame.Continue` → `Open` (and its `Instead`) or `Begin`, each passing the stir.
  - New world → `SavedGame.Begin` with `StirFor`.
  - `--stir` is cleared on leaving for the title, and kept through a failed first opening, as it should be.
  - `--seed` is exact.
  - The restart for a missing driver happens in FNA's base constructor, before `Running` opens anything.
  - The other restart is after `NoSuitableGraphicsDeviceException` in `app.Run()`, and comes after the opening. It
    leaves a `luck.txt` line for an opening that never played a tick, and the run started again adds its own line after
    it. The later line is the one played. This is a remark, not a finding: it is unchanged since step 10, the case is
    rare, and both lines are of the same save and tick.
- **S5.** The numbers in `owner.md` match `HowOftenTheyComeToAPlayerStandingStill` on this run, to the second. See
  R2-N2 for the prose.
- **N1.**
  - A dying roaming creature is let go, and the test catches the guard put back.
  - Its drop was already burst at its first dying step, or it was never stepped and would drop nothing anyway.
  - The soundscape keeps no state for each creature, so one taken out leaves nothing behind.
- **N2–N4.**
  - The sentence is fixed.
  - `32x9-bag-open.png` is the full 3840 × 1080 frame. The dark's straight edge is there for the owner, and `owner.md`
    §5 asks about it.
  - Every frame of the arrival film now says the time, the distance and whether the creature is off the window, on it
    in the dark, or in the carried light. "62 s: a mossback came 32 tiles off, off the window" reads well.
  - The caption covers the hotbar, which is fine for a test's film.
- **The committed shots** (`arrive-film.png`, `views.png`, `32x9-bag-open.png`) are byte-identical to what this run
  drew. All three were opened and looked at. `docs/shots/sound/pause-volumes.png` matches the run's `08-paused.png`;
  only the help line in the chat has grown, with `/go` and `/felt`.

**The song by felt biome (`756c066`).**
- It is client-only, derived each frame from the felt biome, which is deterministic. It decides nothing and needs
  nothing saved or hashed.
- It changes only as the name settles (1 s hold), and a world begun plays its place's song at once.
- Every biome in `Biomes.cs` names no song, so every biome plays the cave's. `Music.For` gives the cave's for "" and for
  none.
- Both `MusicTests` fail under the mutations above.

**The merge (`7d65e11`).**
- The resolved hunks are these:
  - `GameSession` makes both `Spawning` and `Sounds`.
  - `Play` is quiet, and hears `Sounds.Heard`.
  - `Interface.Update` resets `VolumeChanged` and frames the place name.
  - `Running` holds both the entropy and the soundscape. `LeaveToTitle` clears `Stir` and restores a `--seed` world's
    volumes.
- Both sides are kept.
- The pause menu's seven buttons are among `Layout.Parts` and pass `LayoutTests` at the two windows the floor scales up.
  The place name is drawn under the pause menu, which is drawn last.
- m14 adds no tiles. Every tile and creature of m12 and m13 has a sound family (`SoundTests` reads both ways).
- The spawn band (30 to 44) lies past hearing (22 tiles), so a creature's coming is never heard. Letting one go makes no
  sound.

**The rules.**
- No layer is crossed: `Game.Sim` names no `Music`, and `BiomeKind.Song` is a string the client resolves.
- Generation is unchanged at version 40, and `GenTests` passes.
- The determinism probe above holds.

**The docs.**
- CLAUDE.md, `structure.md`, the roadmap, the changelog and decisions 0060, 0062 and 0064 are true to the code, apart
  from M1 and R2-N1.
- Every commit's name says what its diff holds.
